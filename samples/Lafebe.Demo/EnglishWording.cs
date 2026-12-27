using Lafebe.Village;

namespace Lafebe.Demo;

/// <summary>The page in English. Names and sentences are those of the stories.</summary>
public sealed class EnglishWording : Wording
{
    /// <param name="lines">What the villagers say; the sentences of the file english.txt when omitted.</param>
    public EnglishWording(VillagerLines? lines = null) : base(LineFile.English, lines)
    {
    }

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
        ? "You are the stranger here. You can whisper once a day, also something you make up yourself. From the next day on, the villager may pass it on, or not. Asking is free and spreads nothing."
        : "Everyone knows only what they have heard. Choose a villager to see what they think, or ask them something.";

    protected override string IsALie(string text) => $"People say ‘{text}’. That is a lie.";

    protected override string StorySentence(string claimId) => Stories.First(story => story.Claims.Contains(claimId)).SentenceOf(claimId);

    protected override string StoryShort(string claimId) => claimId switch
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
    public override string OwnWords => "Your own words…";
    public override string CardTitle(string villagerId) => $"Tell {Name(villagerId)} something of your own";
    public override string CardText => "What you tell";
    public override string CardByModel => "The model works out whom it is about, whether it is good or bad and how hard it is to believe.";
    public override string CardTextNote => "A full sentence with the name in it, such as: Cemal keeps the money of the village.";
    public override string CardAbout => "Whom is it about?";
    public override string CardChoose => "Choose";
    public override string CardNobody => "Nobody";
    public override string CardTone => "Is it good or bad for them?";
    public override string CardGood => "Good";
    public override string CardBad => "Bad";
    public override string CardLevel => "How hard is it to believe?";
    public override string Level(RumorLevel level) => level switch
    {
        RumorLevel.Ordinary => "Ordinary",
        RumorLevel.Surprising => "Surprising",
        _ => "Unbelievable"
    };
    public override string CardFilled => "The model filled this in. Correct what is wrong.";
    public override string CardNotFilled => "The model could not fill this in completely. Please do the rest.";
    public override string CardOriginal => "Your sentence:";
    public override string CardRewritten => "The model wrote the name instead of “you”. Check whether it is right.";
    public override string CardShortened => "Your sentence was too long, so its end is missing. Please check it.";
    public override string CardTell => "Whisper it";
    public override string CardCancel => "Cancel";
    public override string Explain(RumorMistake mistake) => mistake switch
    {
        RumorMistake.NoText => "Write what you want to tell.",
        RumorMistake.NoPerson => "Choose whom it is about, or “Nobody”.",
        _ => "Choose whether it is good or bad."
    };

    public override string LookingBack => "You are looking at an earlier day. You can whisper only on the latest one.";
    public override string GoToDay(int day) => $"Go to day {day}";
    public override string AfterWhisper => "Go to the next day to see whether it travels.";
    public override string AlreadyWhispered => "You have whispered today. You can spread one thing a day.";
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
        SpeechKind.Silence => !villager.HasMetIt ? "Nothing. Nobody has told them." : "They do not tell what they know.",
        SpeechKind.Lie => villager.Motive switch
        {
            LieMotive.HideGuilt => "A lie, to hide what they did.",
            LieMotive.SavePride => "A lie, because they spread it and are too proud to take it back.",
            _ => "A lie, out of anger."
        },
        SpeechKind.CounterClaim => "They speak up against the rumor.",
        _ => villager.Rumor switch
        {
            Stance.Undecided => "They pass it on without being sure.",
            Stance.Disbelieves => "They talk about it, but say that it cannot be true.",
            _ => "They pass it on."
        }
    };

    public override string AskTitle(string villagerId) => $"Ask {Name(villagerId)}";

    protected override string AskWhoTakesBread => "Bread is missing. Who takes it?";
    protected override string AskAboutInn => "Have you heard anything about the inn?";
    protected override string AskForNews => "What is the talk of the village?";
    protected override string AskAboutYou => "What do people say about you?";
    protected override string AskAbout(string personId) => $"What do people say about {Name(personId)}?";

    public override string EnglishLanguageName => "English";

    public override string TalkTitle => "Talk in your own words";
    public override string TalkNeedsModel => "This needs a language model. Until you connect one, nothing is sent anywhere.";
    public override string TalkLabel(string villagerId) => $"Say something to {Name(villagerId)}";
    public override string Say => "Say it";
    public override string Spread => "Spread as gossip";
    public override string Waiting(string villagerId) => $"{Name(villagerId)} is thinking…";
    public override string StopWaiting => "Never mind";
    public override string Understood(string villagerId) => $"Are you telling {Name(villagerId)} this:";
    public override string ConfirmNote => "If you confirm, this is your whisper for today, and it can spread in the village.";
    public override string Confirm => "Yes, tell them";
    public override string OnlyAsking => "No, I am only asking";
    public override string SomethingElse => "No, something else";

    public override string Explain(NotTold reason) => reason switch
    {
        NotTold.FixedStory => "This story runs by itself, so what you tell does not spread. To spread something, go to “Your whisper”.",
        NotTold.NotNow => "This did not spread. You can whisper once a day, only on the latest day you played, and not on the last day of the story.",
        _ => ""
    };

    public override string Explain(ModelTrouble trouble) => trouble switch
    {
        ModelTrouble.NoConnection => "The model could not be reached. Check that it is running, that the address is right and that it accepts requests from this page.",
        ModelTrouble.KeyRejected => "The key was rejected. Enter it again in the settings.",
        ModelTrouble.NoSuchModel => "There is no such model at this address. Check its name and the address in the settings.",
        ModelTrouble.TooSlow => "The model took too long.",
        ModelTrouble.Refused => "The service turned the request down. Your quota may be used up.",
        _ => "The model gave no useful answer."
    };

    public override string PreparedInstead => "The answer above is a prepared one.";
    public override string NoReplyNow => "You can try again or use the questions above.";
    public override string ModelUnderstood => "The model understood:";
    public override string Correct => "That is wrong, correct it";
    public override string SpreadWithoutModel => "To let it travel through the village, press “Spread as gossip”. That needs no model.";

    public override string ConnectModel => "Connect a model";
    public override string ModelSettings => "Model settings";
    public override string AddressLabel => "Address";
    public override string AddressNote => "The one filled in is Ollama on this computer. Any other address that works like OpenAI's is fine too. What you write and the open text of the villager are sent there.";
    public override string ModelLabel => "Name of the model";
    public override string ServiceKeyLabel => "Key (if needed)";
    public override string KeyNote => "Sent only to the address above. It is not saved: you type it again for another address, and it is gone when you close the page.";
    public override string Connect => "Connect";
    public override string Disconnect => "Disconnect";

    public override string Explain(ConnectionMistake mistake) => mistake switch
    {
        ConnectionMistake.NoAddress => "This address does not work. It must start with http:// or https:// and contain no key or question mark.",
        ConnectionMistake.NoModel => "Enter the name of the model.",
        ConnectionMistake.BadKey => "The key contains a character that does not belong there. Copy it again.",
        ConnectionMistake.KeyWithoutEncryption => "The key is not sent to another computer without encryption. Use an address that starts with https://.",
        _ => ""
    };

    public override string ModelTextTitle(string villagerId) => $"What a language model is told to play {Name(villagerId)}";
    public override string? ModelTextNote => null;
    public override string OpenTextTitle => "What it is told while you talk";
    public override string OpenTextNote => "Only what the villager would say openly. The model is not told what the villager hides or that they lie.";
}
