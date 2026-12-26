using Lafebe.Village;

namespace Lafebe.Demo;

/// <summary>The page in English. Names and sentences are those of the stories.</summary>
public sealed class EnglishWording : Wording
{
    private static readonly VillageStory[] Stories = { new WhisperStory(), new SecretStory() };

    public override string Code => "en";
    public override string LanguageName => "English";
    public override string Capital(string words) => char.ToUpperInvariant(words[0]) + words[1..];

    public override string LanguageLabel => "Language";
    public override string StoryLabel => "Story";
    public override string VillageLabel => "Village";
    public override string FollowLabel => "Sentence to follow";
    public override string Follow => "Follow";
    public override string WhisperLabel => "Whisper";
    public override string DaysLabel => "Days";
    public override string KeyLabel => "Key";
    public override string EventsLabel => "Events";
    public override string VillagerLabel => "Villager";
    public override string NextDay => "Next day";
    public override string StoryOver => "Story over";
    public override string Restart => "Restart";
    public override string NewRun => "New run";
    public override string BelievesTitle => "Believes";
    public override string BelievesNothing => "Nothing about this yet.";
    public override string WouldSayTitle => "Would say";
    public override string You => "you";
    public override string WouldLie => "would lie";
    public override string WouldLieInKey => "would lie about it";
    public override string ToldInKey => "told it that day";
    public override string DeniedInKey => "spoke against it that day";
    public override string ProofMark => "proof";

    public override string Title(StoryKind kind) => kind switch
    {
        StoryKind.Slander => "The slander",
        StoryKind.Secret => "The secret",
        _ => "Your whisper"
    };

    public override string Introduction(StoryKind kind) => kind switch
    {
        StoryKind.Slander => "Bread is missing, and a stranger tells Nazli that Halil steals it. "
            + $"The real thief is Duran, and on day {SlanderStory.ProofDay} Rustem sees it with their own eyes.",
        StoryKind.Secret => "Asiye thinks of selling the inn and has told only Hatice. A stranger knows it too, and tells Nazli.",
        _ => "Bread is missing, and only Duran, the thief, knows who takes it. "
            + "Choose a villager, whisper something, and watch where it goes."
    };

    public override string Hint(StoryKind kind) => kind == StoryKind.Whisper
        ? "You are the stranger here. You can whisper once a day. From the next day on, the villager may pass it on, or not."
        : "Everyone knows only what they have heard. Choose a villager to see what they think and what they would say.";

    public override string Sentence(string claimId) => Stories.First(story => story.Claims.Contains(claimId)).SentenceOf(claimId);

    public override string Short(string claimId) => claimId switch
    {
        BreadStory.HalilSteals => "Halil steals",
        BreadStory.HalilIsHonest => "Halil is honest",
        BreadStory.DuranSteals => "Duran steals",
        _ => throw new ArgumentException($"Unknown claim '{claimId}'.", nameof(claimId))
    };

    public override string Name(string personId) => personId == VillageData.Player
        ? VillageData.PlayerName
        : VillageData.People.Single(person => person.Id == personId).Name;

    public override string Role(string villagerId) => villagerId switch
    {
        VillageData.Halil => "the baker",
        VillageData.Zeynep => "Halil's sibling",
        VillageData.Rustem => "the miller",
        VillageData.Nazli => "the gossip",
        VillageData.Cemal => "the headman",
        VillageData.Duran => "the night watchman",
        VillageData.Asiye => "the innkeeper",
        VillageData.Idris => "the blacksmith",
        VillageData.Veli => "the shepherd",
        VillageData.Hatice => "the midwife",
        _ => throw new ArgumentException($"Unknown villager '{villagerId}'.", nameof(villagerId))
    };

    public override string Day(int day) => day == 0 ? "Before the first day" : $"Day {day}";
    public override string DayButton(int day, bool proofSeen) => $"Day {day}{(proofSeen ? ", proof seen" : "")}";

    public override (string Before, string Villager, string After) WhisperTo(string villagerId) => ("Whisper to ", Name(villagerId), "");
    public override string LookingBack => "You are looking at an earlier day. You can whisper only on the latest one.";
    public override string GoToDay(int day) => $"Go to day {day}";
    public override string AfterWhisper => "Go to the next day to see whether it travels.";
    public override string LastDay => "This is the last day. Restart to whisper again.";
    public override string YouWhispered(string villagerId) => $"You whispered to {Name(villagerId)}:";

    protected override string ReactionOnly(Talk whisper) => $"{Name(whisper.ListenerId)} {Label(whisper.Reaction)}."
        + (whisper.IsRepeat ? " You told them before, so nothing changes." : "");

    public override string Label(Stance stance) => stance switch
    {
        Stance.Unaware => "has not heard it",
        Stance.Indifferent => "does not care",
        Stance.Undecided => "is not sure",
        Stance.Disbelieves => "does not believe it",
        _ => "believes it"
    };

    protected override string KnowsOwnSecret => "knows it, because it is their own secret";
    protected override string WouldLieInWords => "would lie";

    public override string NobodyTalked => "Nobody talked about it.";

    public override string Describe(Talk talk) =>
        $"{Capital(Name(talk.SpeakerId))} {(talk.Motive == LieMotive.None ? "told" : "lied to")} {Name(talk.ListenerId)}, "
        + (talk.IsOwnSecret ? "whose own secret it is." : $"who {Label(talk.Reaction)}.");

    protected override string Denial(string claimId) => $"People say: {Sentence(claimId)} That is a lie.";

    public override string Describe(Proof proof) => $"Later that day, {Name(proof.VillagerId)} saw it with their own eyes:";

    public override string Explain(VillagerSnapshot villager) => villager.Speech switch
    {
        SpeechKind.Silence => !villager.HasMetIt ? "Nothing. Nobody has told them." : "Nothing. They keep quiet.",
        SpeechKind.Lie => villager.Motive switch
        {
            LieMotive.HideGuilt => "A lie, to hide what they did.",
            LieMotive.SavePride => "A lie, because they spread it and are too proud to take it back.",
            _ => "A lie, out of anger."
        },
        SpeechKind.CounterClaim => "They speak up against the rumor.",
        _ => villager.Rumor == Stance.Undecided ? "They pass it on without being sure." : "They pass it on."
    };

    public override string ModelTextTitle(string villagerId) => $"What a language model is told to play {Name(villagerId)}";
    public override string? ModelTextNote => null;
}
