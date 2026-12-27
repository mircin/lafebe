using Lafebe.Village;

namespace Lafebe.Demo;

/// <summary>Why something the visitor told did not become part of the story.</summary>
public enum NotTold
{
    /// <summary>Nothing was told, or it did become part.</summary>
    No,

    /// <summary>The story runs by itself; only in "your whisper" the visitor can tell something.</summary>
    FixedStory,

    /// <summary>The whisper of the day is used up, it is an old day, or the last one.</summary>
    NotNow
}

/// <summary>One sentence of the visitor and what came of it.</summary>
/// <param name="IsWaiting">Whether the model is still busy with it.</param>
/// <param name="Reply">What the villager says; null if nothing (yet).</param>
/// <param name="Trouble">What went wrong with the model; null if nothing.</param>
/// <param name="ToConfirm">What the model understood and the visitor has to confirm before the villager hears it.</param>
/// <param name="Whispered">The villager heard it; how they took it.</param>
/// <param name="Draft">Something of the visitor's own, which they have to complete before the villager hears it.</param>
/// <param name="Reading">How the model read what was whispered at once; the visitor can still correct it.</param>
public sealed record Exchange(
    string Sentence, bool IsWaiting = false, string? Reply = null, ModelTrouble? Trouble = null,
    NotTold NotTold = NotTold.No, Meaning? ToConfirm = null, Talk? Whispered = null,
    RumorDraft? Draft = null, RumorDraft? Reading = null);

/// <summary>
/// Talking to the chosen villager in the visitor's own words. A model reads the sentence and speaks for the villager;
/// what the villager answers comes from <see cref="Conversation"/>, and nobody hears anything without the visitor
/// confirming it. Without a model it does nothing at all.
/// </summary>
public sealed class FreeTalk
{
    /// <summary>The longest sentence that is sent.</summary>
    public const int LongestSentence = 300;

    /// <summary>How long one request may take; a model on a home computer first has to be loaded.</summary>
    public static readonly TimeSpan Patience = TimeSpan.FromSeconds(60);

    private readonly StoryPlayer _player;
    private readonly TimeSpan _patience;
    private IChatModel? _model;
    private Turn? _turn;

    /// <summary>Where and in which language a sentence was said. An answer that comes later belongs only there.</summary>
    private sealed record Turn(object Moment, string VillagerId, Wording Words, CancellationTokenSource Cancel);

    public FreeTalk(StoryPlayer player, TimeSpan? patience = null, TimeSpan? pause = null)
    {
        _player = player;
        _patience = patience ?? Patience;
        Asked = new SpokenAnswer(player, _patience, pause);
    }

    public bool IsConnected => _model != null;

    /// <summary>The answer to the question chosen with a button, in the words of the same model.</summary>
    public SpokenAnswer Asked { get; }

    /// <summary>The last sentence and what came of it; null if there is nothing to show.</summary>
    public Exchange? Exchange { get; private set; }

    /// <summary>Uses a model from now on. Nothing is sent yet.</summary>
    public void Connect(IChatModel model)
    {
        Stop();
        _model = model;
        Asked.Use(model);
    }

    /// <summary>Forgets the model and its key.</summary>
    public void Disconnect()
    {
        Stop();
        _model = null;
        Asked.Use(null);
    }

    /// <summary>Gives up what is going on and shows nothing.</summary>
    public void Stop()
    {
        Turn? turn = _turn;
        _turn = null;
        Exchange = null;
        turn?.Cancel.Cancel();
    }

    /// <summary>
    /// Gives up what belongs to another villager, day, story or language than the one shown now. To be called whenever
    /// the page is drawn.
    /// </summary>
    public void Refresh(Wording words)
    {
        if (_turn != null && !(IsStillThere(_turn) && _turn.Words == words))
            Stop();
    }

    private bool IsStillThere(Turn turn) => turn.Moment == _player.Moment && turn.VillagerId == _player.SelectedId;

    /// <summary>The village that is talked with.</summary>
    public StoryPlayer Player => _player;

    /// <summary>
    /// The visitor wants the village to talk about this. What the model understands goes to the engine at once, and
    /// <see cref="Correct"/> takes it back. Only what it leaves open is asked on the card. Does nothing when nothing can
    /// be whispered.
    /// </summary>
    public Task Spread(string sentence, Wording words) => _player.CanWhisper ? Say(sentence, words, asGossip: true) : Task.CompletedTask;

    /// <summary>Says something to the chosen villager. Ends when the answer is there or it is clear that none comes.</summary>
    public Task Say(string sentence, Wording words) => Say(sentence, words, asGossip: false);

    private async Task Say(string sentence, Wording words, bool asGossip)
    {
        sentence = new string(sentence.Select(sign => char.IsControl(sign) ? ' ' : sign).ToArray()).Trim();
        if (sentence.Length > LongestSentence)
            sentence = sentence[..LongestSentence];
        if (_model == null || sentence == "")
            return;

        Turn turn = Begin(words);
        Exchange = new Exchange(sentence, IsWaiting: true);
        await Follow(turn, async () =>
        {
            Meaning meaning;
            // Whoever cannot be reached for the first request is not asked a second time.
            bool canAskAgain = true;
            try
            {
                meaning = await Patiently(turn, cancel => Understanding.Read(
                    _model, _player.Kind, turn.VillagerId, sentence, cancel, _player.OwnClaims, asGossip));
            }
            catch (ModelException problem) when (asGossip)
            {
                meaning = Meaning.SmallTalk;
                canAskAgain = problem.Trouble == ModelTrouble.Nonsense;
            }
            if (!IsCurrent(turn))
                return;
            // Nobody confirms it here, so the model alone is not enough: it takes any gossip about Halil for the theft.
            if (asGossip && meaning.ToldId is string told && !Understanding.Mentions(sentence, told))
                meaning = Meaning.SmallTalk;
            if (meaning.ToldId != null && _player.CanWhisper)
            {
                if (asGossip)
                {
                    _player.Whisper(meaning.ToldId);
                    ShowWhispered(sentence, RumorReading.Empty(sentence, isFromModel: false));
                    return;
                }
                Exchange = new Exchange(sentence, ToConfirm: meaning);
                return;
            }
            if ((meaning.IsNew || asGossip) && _player.CanWhisper)
            {
                RumorDraft draft = RumorReading.Empty(sentence, isFromModel: true);
                try
                {
                    if (canAskAgain)
                        draft = await Patiently(turn, cancel => RumorReading.Read(_model, turn.VillagerId, sentence, cancel));
                }
                catch (ModelException)
                {
                    // The card is there without the model too.
                }
                if (!IsCurrent(turn))
                    return;
                if (asGossip && draft.IsFilled && draft.Finish() is OwnRumor rumor)
                {
                    _player.Whisper(rumor);
                    ShowWhispered(sentence, draft);
                }
                else
                    Exchange = new Exchange(sentence, Draft: draft);
                return;
            }
            await Answer(turn, meaning.ToldId == null && !meaning.IsNew ? NotTold.No
                : _player.Kind == StoryKind.Whisper ? NotTold.NotNow : NotTold.FixedStory, meaning);
        });
    }

    private void ShowWhispered(string sentence, RumorDraft reading)
    {
        _turn = _turn! with { Moment = _player.Moment };
        Exchange = new Exchange(sentence, Whispered: _player.Today.Whisper, Reading: reading);
    }

    /// <summary>The model got it wrong: the villager has not heard it, and the visitor puts it right on the card.</summary>
    public void Correct()
    {
        if (_turn == null || !IsStillThere(_turn) || Exchange?.Reading is not RumorDraft reading || !_player.CanTakeBack)
            return;
        _player.TakeBack();
        _turn = _turn with { Moment = _player.Moment };
        Exchange = new Exchange(Exchange.Sentence, Draft: reading);
    }

    /// <summary>The visitor confirms: the villager hears it, and it can spread from tomorrow on.</summary>
    public void Confirm()
    {
        if (_turn == null || !IsStillThere(_turn) || Exchange?.ToConfirm?.ToldId is not string claimId || !_player.CanWhisper)
            return;
        _player.Whisper(claimId);
        _turn = _turn with { Moment = _player.Moment };
        Exchange = new Exchange(Exchange.Sentence, Whispered: _player.Today.Whisper);
    }

    /// <summary>The model took it for something else: the visitor fills in the card for it.</summary>
    public void TellSomethingElse()
    {
        if (_turn != null && IsStillThere(_turn) && Exchange?.ToConfirm != null)
            Exchange = new Exchange(Exchange.Sentence, Draft: RumorReading.Empty(Exchange.Sentence, isFromModel: false));
    }

    /// <summary>The visitor confirms the card: the villager hears what is on it. Does nothing while something is missing.</summary>
    public void Tell()
    {
        if (_turn == null || !IsStillThere(_turn) || Exchange?.Draft?.Finish() is not OwnRumor rumor || !_player.CanWhisper)
            return;
        _player.Whisper(rumor);
        _turn = _turn with { Moment = _player.Moment };
        Exchange = new Exchange(rumor.Text, Whispered: _player.Today.Whisper);
    }

    /// <summary>The visitor only wanted to ask about it: the villager answers and hears nothing new.</summary>
    public async Task OnlyAsk()
    {
        if (_turn is not Turn turn || !IsStillThere(turn) || Exchange?.ToConfirm is not Meaning meaning || _model == null)
            return;
        Exchange = new Exchange(Exchange.Sentence, IsWaiting: true);
        await Follow(turn, () => Answer(turn, NotTold.No, meaning));
    }

    private Turn Begin(Wording words)
    {
        Stop();
        _player.StopAsking();
        Asked.Stop();
        return _turn = new Turn(_player.Moment, _player.SelectedId, words, new CancellationTokenSource());
    }

    private bool IsCurrent(Turn turn) =>
        _turn == turn && IsStillThere(turn) && !turn.Cancel.IsCancellationRequested;

    private async Task Answer(Turn turn, NotTold notTold, Meaning meaning)
    {
        // Everything about the villager is looked up while it is certain that the right one is shown.
        VillagerSnapshot villager = _player.Selected;
        Exchange = Exchange! with { NotTold = notTold };
        if (meaning.Question is Question asked)
        {
            Answer answer = meaning.NothingHeard ? Demo.Answer.Unheard : _player.Today.Ask(turn.VillagerId, asked);
            string said = turn.Words.Reply(turn.VillagerId, asked, answer);
            // The rest is never left to the model: it could agree with the visitor or admit that there is a secret.
            if (!meaning.Exactly && ClaimVoice.CanWord(turn.VillagerId, answer))
            {
                try
                {
                    said = await Asked.Say(new AnswerKey(turn.VillagerId, asked, answer, turn.Words), turn.Cancel.Token);
                }
                catch (ModelException)
                {
                    // The prepared sentence says the same.
                }
            }
            if (IsCurrent(turn))
                Exchange = Exchange with { IsWaiting = false, Reply = said };
            return;
        }

        string sentence = Exchange.Sentence;
        string reply = await Patiently(turn, cancel => VillagerVoice.Speak(_model!, villager, turn.Words, sentence, cancel));
        if (IsCurrent(turn))
            Exchange = Exchange with { IsWaiting = false, Reply = reply };
    }

    /// <summary>Shows trouble with the model, unless nobody waits for it any more.</summary>
    private async Task Follow(Turn turn, Func<Task> work)
    {
        try
        {
            await work();
        }
        catch (ModelException problem)
        {
            if (IsCurrent(turn))
                Exchange = Exchange! with { IsWaiting = false, Trouble = problem.Trouble };
        }
        catch (OperationCanceledException)
        {
        }
    }

    private Task<T> Patiently<T>(Turn turn, Func<CancellationToken, Task<T>> request) => Patiently(_patience, turn.Cancel.Token, request);

    /// <summary>Waits no longer than allowed, also for a model that does not listen when it is told to stop.</summary>
    internal static async Task<T> Patiently<T>(TimeSpan patience, CancellationToken cancel, Func<CancellationToken, Task<T>> request)
    {
        using var limit = CancellationTokenSource.CreateLinkedTokenSource(cancel);
        limit.CancelAfter(patience);
        try
        {
            return await request(limit.Token).WaitAsync(limit.Token);
        }
        catch (OperationCanceledException) when (!cancel.IsCancellationRequested)
        {
            throw new ModelException(ModelTrouble.TooSlow);
        }
    }
}
