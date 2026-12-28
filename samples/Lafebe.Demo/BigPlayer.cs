using Lafebe.Village;

namespace Lafebe.Demo;

/// <summary>What is told in the big village: one of the ready rumors about the headman, or something of the visitor's own.</summary>
/// <param name="Ready">Which ready one it is, by how hard it is to believe; null for one of the visitor's own.</param>
/// <param name="Text">The words of the visitor; empty for a ready one, which has its words in every language.</param>
public sealed record BigRumor(RumorLevel? Ready, string Text, int Subject, Tone Tone, int Exaggeration)
{
    public static BigRumor OfReady(RumorLevel level) => new(level, "", BigVillage.Headman, Tone.Bad, RumorDraft.ExaggerationOf(level));

    public static BigRumor Of(OwnRumor rumor, int subject) => new(null, rumor.Text, subject, rumor.Tone, rumor.Exaggeration);
}

/// <summary>The big village at the end of one day.</summary>
/// <param name="Stances">What everybody thinks of the rumor, one digit for each person: the number of the <see cref="Stance"/>.</param>
/// <param name="News">Who heard it for the first time that day, and from whom; the visitor is no person of the village and left out.</param>
/// <param name="Defends">Whether the one it is about would say that it is a lie. Never before they have heard it.</param>
/// <param name="IsAlive">
/// Whether somebody new heard it that day or anybody might still bring it up by themselves. If not, nothing changes on any later day.
/// </param>
public sealed record BigDay(string Stances, IReadOnlyList<BigTie> News, bool Defends, bool IsAlive)
{
    public Stance Of(int person) => (Stance)(Stances[person] - '0');
}

/// <summary>When and from whom somebody heard the rumor, or that it is a lie, for the first time.</summary>
/// <param name="From">Null for the visitor.</param>
/// <param name="AsLie">Whether they were told right away that it is a lie.</param>
public readonly record struct FirstHearing(int Day, int? From, bool AsLie = false);

/// <summary>
/// Plays forty days in the big village. Days are worked out one by one when they are needed and then kept, so going back
/// shows them as they were.
/// </summary>
public sealed class BigPlayer
{
    public const int Length = 40;

    private const string Topic = "topic", Visitor = "visitor";

    private readonly List<BigDay> _days = new();
    private readonly FirstHearing?[] _heard = new FirstHearing?[BigVillage.Size], _denied = new FirstHearing?[BigVillage.Size];
    private readonly Dictionary<string, int> _numbers;
    private KnowledgeWorld _world = null!;
    private OwnRumor _told = null!;
    private CancellationTokenSource? _running;

    private readonly EngineSettings? _settings;

    /// <param name="settings">The rules of the engine; the usual ones when omitted.</param>
    public BigPlayer(BigVillage? village = null, EngineSettings? settings = null)
    {
        _settings = settings;
        Village = village ?? new BigVillage();
        _numbers = Village.People.ToDictionary(person => person.Id, person => person.Index);
        Selected = BigVillage.Headman;
        Start(BigRumor.OfReady(RumorLevel.Ordinary));
    }

    public BigVillage Village { get; }

    public BigRumor Rumor { get; private set; } = null!;

    /// <summary>Whom the visitor told it.</summary>
    public int Listener { get; private set; }

    public int Day { get; private set; }

    /// <summary>The last day that has been worked out.</summary>
    public int LastPlayedDay => _days.Count - 1;

    public BigDay Today => _days[Day];

    /// <summary>The person the visitor looks at.</summary>
    public int Selected { get; private set; }

    /// <summary>The card for a rumor about the selected person; null while it is closed.</summary>
    public RumorDraft? Card { get; private set; }

    /// <summary>Whether days are passing by themselves.</summary>
    public bool IsPlaying { get; private set; }

    /// <summary>The day it is on the way to; null if it is not on the way.</summary>
    public int? Target { get; private set; }

    /// <summary>Starts over in the same village with this rumor.</summary>
    /// <param name="listener">Whom the visitor tells it; the same person as before when omitted, or the usual one.</param>
    /// <exception cref="ArgumentException">The rumor would be told to the one it is about.</exception>
    public void Start(BigRumor rumor, int? listener = null)
    {
        if (listener == rumor.Subject)
            throw new ArgumentException("Nobody is told a rumor about themselves first.", nameof(listener));
        Stop();
        Listener = listener ?? (Rumor != null && Listener != rumor.Subject ? Listener : BigVillage.ListenerFor(rumor.Subject));
        Rumor = rumor;
        Card = null;

        _world = Village.NewWorld(_settings);
        _world.AddPerson(Visitor);
        foreach (BigVillager person in Village.People)
            _world.SetImportance(person.Id, Topic, person.Importance);
        // A ready rumor has other words in every language, but is the same rumor.
        string subject = Village.People[rumor.Subject].Id;
        _told = new OwnRumor(rumor.Ready?.ToString() ?? rumor.Text, subject, rumor.Tone, rumor.Exaggeration, new[] { subject });
        _told.AddTo(_world, Topic);

        Day = 0;
        _days.Clear();
        Array.Clear(_heard);
        Array.Clear(_denied);
        _world.Tell(Visitor, Village.People[Listener].Id, _told.ClaimId, day: 0);
        _heard[Listener] = new FirstHearing(0, null);
        _days.Add(new BigDay(Stances(), Array.Empty<BigTie>(), Defends: false, IsAlive()));
    }

    private string Stances() => string.Create(BigVillage.Size, this, static (signs, player) =>
    {
        for (int i = 0; i < signs.Length; i++)
            signs[i] = player._heard[i] == null ? '0' : (char)('0' + (int)player._world.GetBelief(player.Village.People[i].Id, player._told.ClaimId).Stance);
    });

    // About the day that comes next. The one it is about counts too: whoever hears from them that it is a lie may pass that on.
    private bool IsAlive() => Village.People.Any(person => _world.MightTalk(person.Id, _days.Count + 1));

    /// <summary>Goes to the next day, and works it out if nobody has been there yet.</summary>
    public void NextDay()
    {
        if (Day == Length)
            return;
        if (Day == LastPlayedDay)
        {
            int day = Day + 1;
            var news = new List<BigTie>();
            foreach (Telling telling in _world.AdvanceDay(day))
            {
                int from = _numbers[telling.SpeakerId], to = _numbers[telling.ListenerId];
                bool isDenial = telling.ClaimId == _told.DenialId;
                if (isDenial)
                    _denied[to] ??= new FirstHearing(day, from, AsLie: true);
                if (_heard[to] != null)
                    continue;
                _heard[to] = new FirstHearing(day, from, isDenial);
                news.Add(new BigTie(from, to));
            }
            _days.Add(new BigDay(Stances(), news,
                Defends: _world.WhatWouldSay(Village.People[Rumor.Subject].Id, _told.ClaimId).Kind == SpeechKind.CounterClaim, news.Count > 0 || (_days[^1].IsAlive && IsAlive())));
        }
        Day++;
    }

    /// <summary>
    /// Goes to a day. A day that was there before is shown at once; otherwise the days on the way pass one after the
    /// other, with a pause after each in which the page can draw and listen.
    /// </summary>
    /// <param name="changed">Called after every step.</param>
    public Task GoTo(int day, Action? changed = null)
    {
        if (day < 0 || day > Length)
            throw new ArgumentOutOfRangeException(nameof(day));
        Stop();
        Day = Math.Min(day, LastPlayedDay);
        return Run(day, TimeSpan.FromMilliseconds(1), changed);
    }

    /// <summary>Lets the days pass until the last one, from the start if that one is shown.</summary>
    public Task Play(TimeSpan pause, Action? changed = null)
    {
        Stop();
        if (Day == Length)
            Day = 0;
        IsPlaying = true;
        return Run(Length, pause, changed);
    }

    private async Task Run(int target, TimeSpan pause, Action? changed)
    {
        var running = _running = new CancellationTokenSource();
        Target = target;
        changed?.Invoke();
        while (Day < target)
        {
            try
            {
                await Task.Delay(pause, running.Token);
            }
            catch (OperationCanceledException)
            {
                return;
            }
            if (_running != running)
                return;
            NextDay();
            if (Day == target)
                Stop();
            changed?.Invoke();
        }
        if (_running == running)
            Stop();
    }

    /// <summary>Stays at the day that is shown.</summary>
    public void Stop()
    {
        _running?.Cancel();
        _running = null;
        Target = null;
        IsPlaying = false;
    }

    /// <summary>Looks at somebody else. An open card belonged to the one before.</summary>
    public void Select(int person)
    {
        if (person < 0 || person >= BigVillage.Size)
            throw new ArgumentOutOfRangeException(nameof(person));
        if (person != Selected)
            Card = null;
        Selected = person;
    }

    /// <summary>Opens a card for a rumor about the selected person, or closes it.</summary>
    public void ToggleCard()
    {
        string id = Village.People[Selected].Id;
        Card = Card == null ? new RumorDraft { About = id, People = new[] { id } } : null;
    }

    /// <summary>Tells what is on the card. False, and nothing happens, while something is missing.</summary>
    public bool Tell()
    {
        if (Card?.Finish() is not { } rumor)
            return false;
        Start(BigRumor.Of(rumor, Selected));
        return true;
    }

    /// <summary>When and from whom somebody heard it first, as far as that has happened by the day that is shown.</summary>
    public FirstHearing? HeardBy(int person) => ByToday(_heard[person]);

    /// <summary>The same for hearing that it is a lie.</summary>
    public FirstHearing? DenialHeardBy(int person) => ByToday(_denied[person]);

    private FirstHearing? ByToday(FirstHearing? first) => first?.Day <= Day ? first : null;

    /// <summary>How many people have heard by now that it is a lie, without the one it is about.</summary>
    public int DenialReached => Enumerable.Range(0, BigVillage.Size).Count(person => person != Rumor.Subject && DenialHeardBy(person) != null);

    /// <summary>
    /// For how many days nobody new has heard the rumor, once it has died out.
    /// Null while it is alive, and on the day on which somebody was the last to hear it.
    /// </summary>
    public int? FadedFor
    {
        get
        {
            if (Today.IsAlive)
                return null;
            int last = Day;
            while (last > 0 && _days[last].News.Count == 0)
                last--;
            return Day - last;
        }
    }

    /// <summary>
    /// How many people think this of the rumor. The one it is about is not counted: they know themselves whether it is true.
    /// </summary>
    public int Count(Stance stance)
    {
        int count = 0;
        for (int i = 0; i < BigVillage.Size; i++)
            count += i != Rumor.Subject && Today.Of(i) == stance ? 1 : 0;
        return count;
    }

    /// <summary>How many of the people somebody talks to believe it, without the one it is about.</summary>
    public int BelieversAround(int person) =>
        Village.Acquaintances(person).Count(other => other != Rumor.Subject && Today.Of(other) == Stance.Believes);
}
