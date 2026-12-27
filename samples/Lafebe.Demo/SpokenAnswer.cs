namespace Lafebe.Demo;

/// <summary>
/// The answer to the question that the visitor chose with a button. Without a model it is the prepared sentence at once.
/// With one, the model puts it into words where that is allowed; if it fails, the prepared sentence is shown after all.
/// The answers are kept, also for talking freely, so that nobody is asked twice for the same.
/// </summary>
public sealed class SpokenAnswer
{
    private readonly StoryPlayer _player;
    private readonly TimeSpan _patience, _pause;
    private readonly Dictionary<AnswerKey, string> _said = new();
    private IChatModel? _model;
    private Request? _running;
    private (AnswerKey Key, object Moment)? _failed;

    private sealed record Request(AnswerKey Key, object Moment, CancellationTokenSource Cancel);

    /// <param name="pause">
    /// How long to wait before the model is asked although nobody pressed a question, because another villager or day was
    /// chosen: whoever goes through the villagers quickly should not start a request for each.
    /// </param>
    public SpokenAnswer(StoryPlayer player, TimeSpan patience, TimeSpan? pause = null)
    {
        _player = player;
        _patience = patience;
        _pause = pause ?? TimeSpan.FromMilliseconds(400);
    }

    /// <summary>Uses this model from now on, or none. What another one said is forgotten.</summary>
    internal void Use(IChatModel? model)
    {
        Stop();
        _said.Clear();
        _failed = null;
        _model = model;
    }

    /// <summary>Gives up the request that is going on.</summary>
    public void Stop()
    {
        Request? running = _running;
        _running = null;
        running?.Cancel.Cancel();
    }

    /// <summary>The answer the page asks for now; null if nothing was asked.</summary>
    private AnswerKey? Current(Wording words) => _player.Asked is Question asked && _player.Answer is Answer answer
        ? new AnswerKey(_player.SelectedId, asked, answer, words) : null;

    /// <summary>What to show now; null while the model is thinking, or if nothing was asked.</summary>
    public string? Reply(Wording words)
    {
        if (Current(words) is not AnswerKey key)
            return null;
        return NeedsModel(key) ? null : _said.GetValueOrDefault(key) ?? Prepared(key);
    }

    private static string Prepared(AnswerKey key) => key.Words.Reply(key.VillagerId, key.Question, key.Answer);

    private bool NeedsModel(AnswerKey key) => _model != null && ClaimVoice.CanWord(key.VillagerId, key.Answer)
        && !_said.ContainsKey(key) && _failed != (key, _player.Moment);

    /// <summary>
    /// Asks the model if that is needed for what the page shows now, and gives up what belongs to something else. To be
    /// called whenever the page was drawn. Ends when there is something new to show.
    /// </summary>
    /// <param name="isPressed">The visitor has just pressed the question: then a model that failed gets another try.</param>
    public async Task Update(Wording words, bool isPressed = false)
    {
        AnswerKey? key = Current(words);
        object moment = _player.Moment;
        if (_running != null && _running.Key == key && _running.Moment == moment)
            return;
        Stop();
        if (isPressed)
            _failed = null;
        if (key == null || !NeedsModel(key))
            return;

        var request = _running = new Request(key, moment, new CancellationTokenSource());
        try
        {
            if (!isPressed && _pause > TimeSpan.Zero)
                await Task.Delay(_pause, request.Cancel.Token);
            await Say(key, request.Cancel.Token);
        }
        catch (ModelException)
        {
            if (_running == request)
                _failed = (key, moment);
        }
        catch (OperationCanceledException)
        {
        }
        finally
        {
            if (_running == request)
                _running = null;
        }
    }

    /// <summary>The answer in the words of the model, or as it was said before.</summary>
    /// <exception cref="ModelException">No answer, or one that cannot be shown.</exception>
    internal async Task<string> Say(AnswerKey key, CancellationToken cancel)
    {
        if (_said.TryGetValue(key, out string? before))
            return before;
        IChatModel model = _model!;
        string said = await FreeTalk.Patiently(_patience, cancel, token => ClaimVoice.Speak(model, key, token));
        // Given up just when the answer arrived: it may be from a model that is no longer connected.
        cancel.ThrowIfCancellationRequested();
        return _said[key] = said;
    }
}
