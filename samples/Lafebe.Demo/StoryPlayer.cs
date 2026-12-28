using Lafebe.Village;

namespace Lafebe.Demo;

/// <summary>The stories the page can show.</summary>
public enum StoryKind
{
    Slander,
    Secret,
    Whisper
}

/// <summary>
/// What the page is showing: which story, which run of it, which day, which villager
/// and, if there are several, which claim. Days that were played are
/// kept, so that the visitor can look back. Everything about the villagers comes from the engine.
/// </summary>
public sealed class StoryPlayer
{
    /// <summary>A run in which much of what can happen does happen.</summary>
    public const int FirstRun = 954;

    // For every played day, how it looks from the side of each claim.
    private readonly List<IReadOnlyDictionary<string, DaySnapshot>> _days = new();
    private List<Said> _saidLast = new();
    private VillageStory _story = null!;

    // What the visitor whispered, to play it again without the last one.
    private readonly List<(int Day, string ListenerId, string ClaimId, OwnRumor? Rumor)> _whispers = new();

    private readonly EngineSettings? _settings;

    /// <param name="settings">The rules of the engine; the usual ones when omitted.</param>
    public StoryPlayer(StoryKind kind = StoryKind.Slander, int run = FirstRun, EngineSettings? settings = null)
    {
        _settings = settings;
        Run = run;
        Start(kind);
    }

    public StoryKind Kind { get; private set; }

    /// <summary>The seed. The same run of a story is always the same.</summary>
    public int Run { get; private set; }

    /// <summary>The day being looked at.</summary>
    public int Day { get; private set; }

    /// <summary>The last day that was played; the days up to here can be looked at.</summary>
    public int LastPlayedDay => _days.Count - 1;

    public bool IsOver => Day == VillageStory.Length;

    public DaySnapshot Today => _days[Day][FollowedId];

    /// <summary>
    /// Stands for the state of the village being looked at. Another object after every change to that state and on every
    /// other day, but not when another villager or claim is chosen.
    /// </summary>
    public object Moment => _days[Day];

    /// <summary>Another object whenever a story begins, also when the same one begins again.</summary>
    public object Playthrough => _story;

    /// <summary>The claims that can be followed and whispered. What the visitor told themselves comes after the others.</summary>
    public IReadOnlyList<string> Claims => _story.Claims;

    /// <summary>What the visitor made up and told, in that order.</summary>
    public IReadOnlyList<string> OwnClaims => Claims.Where(OwnRumor.IsOwn).ToList();

    /// <summary>The claim whose way through the village is shown.</summary>
    public string FollowedId { get; private set; } = "";

    /// <summary>Whether a later day than the one being looked at was already played.</summary>
    public bool IsLookingBack => Day < LastPlayedDay;

    /// <summary>Whether the visitor can whisper something now.</summary>
    public bool CanWhisper => !IsLookingBack && _story is WhisperStory { CanWhisper: true };

    /// <summary>The played days on which somebody saw proof.</summary>
    public IEnumerable<int> ProofDays => _days.Select(day => day[FollowedId])
        .Where(day => day.Proofs.Count > 0).Select(day => day.Day);

    public string SelectedId { get; private set; } = "";

    public VillagerSnapshot Selected => Today.Of(SelectedId);

    /// <summary>What the visitor can ask in this story.</summary>
    public IReadOnlyList<Question> Questions => Conversation.QuestionsFor(_story);

    /// <summary>
    /// The question the visitor asked; null if none yet. It stays when another villager or day is chosen, so that the
    /// answers can be compared.
    /// </summary>
    public Question? Asked { get; private set; }

    /// <summary>What the chosen villager answers on the day being looked at; null if nothing was asked.</summary>
    public Answer? Answer => Asked is Question asked ? Today.Ask(SelectedId, asked) : null;

    /// <summary>Switches to the other story and starts it from the beginning. Does nothing if it is already shown.</summary>
    public void Choose(StoryKind kind)
    {
        if (kind != Kind)
            Start(kind);
    }

    private void Start(StoryKind kind)
    {
        Kind = kind;
        Asked = null;
        SelectedId = kind == StoryKind.Slander ? VillageData.Rustem : VillageData.Nazli;
        Restart();
    }

    /// <summary>The same run from the beginning.</summary>
    public void Restart()
    {
        _story = Kind switch
        {
            StoryKind.Slander => new SlanderStory(Run, _settings),
            StoryKind.Secret => new SecretStory(Run, _settings),
            _ => new WhisperStory(Run, _settings)
        };
        FollowedId = _story.Rumor;
        _whispers.Clear();
        _saidLast = DaySnapshot.SaidBefore(_story);
        _days.Clear();
        _days.Add(DaySnapshot.Take(_story, _saidLast, null));
        Day = 0;
    }

    /// <summary>The same story with other chances.</summary>
    public void NewRun()
    {
        Run++;
        Restart();
    }

    /// <summary>Goes to the day after the one being looked at. Does nothing at the end of the story.</summary>
    public void NextDay()
    {
        if (IsOver)
            return;
        if (Day == LastPlayedDay)
        {
            _saidLast = _story.AdvanceDay().Select(telling => new Said(
                telling.SpeakerId, telling.ListenerId, telling.ClaimId, telling.Motive, telling.Reaction.Stance,
                telling.DeniedClaimId)).ToList();
            _days.Add(DaySnapshot.Take(_story, _saidLast, _days[Day]));
        }
        Day++;
    }

    /// <summary>
    /// Whispers a claim to the chosen villager and follows it from now on. The day being looked at shows the reaction
    /// at once.
    /// </summary>
    public void Whisper(string claimId)
    {
        if (!CanWhisper)
            throw new InvalidOperationException("Nothing can be whispered now.");
        Show(claimId, ((WhisperStory)_story).Whisper(SelectedId, claimId));
        _whispers.Add((Day, SelectedId, claimId, null));
    }

    /// <summary>Whether the whisper of the day being looked at can still be undone: nothing has come of it yet.</summary>
    public bool CanTakeBack => !IsLookingBack && _whispers.Count > 0 && _whispers[^1].Day == Day;

    /// <summary>
    /// Undoes the whisper of today. The engine cannot forget, so the same run is played again without it; everything before
    /// comes out the same.
    /// </summary>
    public void TakeBack()
    {
        if (!CanTakeBack)
            throw new InvalidOperationException("There is nothing to take back.");
        int today = Day;
        string selected = SelectedId;
        var whispers = _whispers.SkipLast(1).ToList();
        Restart();
        while (true)
        {
            foreach (var (_, listenerId, claimId, rumor) in whispers.Where(whisper => whisper.Day == Day))
            {
                SelectedId = listenerId;
                if (rumor != null)
                    Whisper(rumor);
                else
                    Whisper(claimId);
            }
            if (Day == today)
                break;
            NextDay();
        }
        SelectedId = selected;
    }

    private void Show(string claimId, Reaction reaction)
    {
        _saidLast.Add(new Said(VillageData.Player, SelectedId, claimId, LieMotive.None, reaction.Stance,
            IsWhisper: true, IsRepeat: !reaction.IsNew));
        _days[Day] = DaySnapshot.Take(_story, _saidLast, Day == 0 ? null : _days[Day - 1]);
        FollowedId = claimId;
    }

    /// <summary>
    /// Whispers something of the visitor's own to the chosen villager. If the story has it already, in either language, it
    /// is that claim and nothing new begins.
    /// </summary>
    public void Whisper(OwnRumor rumor)
    {
        if (!CanWhisper)
            throw new InvalidOperationException("Nothing can be whispered now.");
        string? known = Claims.FirstOrDefault(claimId => Wording.All.Any(words =>
            OwnRumor.IsSame(words.Sentence(claimId), rumor.Text)
            // Of the visitor's own, the short form is cut off: something longer would look the same.
            || (!OwnRumor.IsOwn(claimId) && OwnRumor.IsSame(words.Short(claimId), rumor.Text))));
        if (known != null)
        {
            Whisper(known);
            return;
        }

        string listener = SelectedId;
        Reaction reaction = ((WhisperStory)_story).Whisper(listener, rumor);
        for (int day = 0; day < _days.Count; day++)
            _days[day] = DaySnapshot.With(_days[day], rumor.ClaimId);
        Show(rumor.ClaimId, reaction);
        _whispers.Add((Day, listener, rumor.ClaimId, rumor));
    }

    /// <summary>Asks the chosen villager something. Nothing in the village changes.</summary>
    public void Ask(Question question)
    {
        if (!Questions.Contains(question))
            throw new ArgumentException($"'{question}' does not fit this story.", nameof(question));
        Asked = question;
    }

    /// <summary>Takes the question back, for example because the visitor says something else.</summary>
    public void StopAsking() => Asked = null;

    /// <summary>Shows the village from the side of another claim.</summary>
    public void Follow(string claimId)
    {
        if (!Claims.Contains(claimId))
            throw new ArgumentException($"Unknown claim '{claimId}'.", nameof(claimId));
        FollowedId = claimId;
    }

    /// <summary>Looks at a day that was already played.</summary>
    public void GoTo(int day)
    {
        if (day < 0 || day > LastPlayedDay)
            throw new ArgumentOutOfRangeException(nameof(day), day, "This day was not played yet.");
        Day = day;
    }

    public void Select(string villagerId)
    {
        Today.Of(villagerId); // throws if there is no such villager
        SelectedId = villagerId;
    }
}
