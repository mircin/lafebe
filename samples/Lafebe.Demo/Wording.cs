using Lafebe.Village;

namespace Lafebe.Demo;

/// <summary>
/// Every word of the page in one language, except the text for the language model, which is always the same.
/// What the villagers answer is in the files of the folder Lines.
/// A new language is a new class like <see cref="EnglishWording"/> and <see cref="TurkishWording"/>.
/// </summary>
public abstract class Wording
{
    private readonly LineFile _file;
    private readonly Lazy<VillagerLines> _lines;

    /// <param name="file">Where the sentences of the villagers are.</param>
    /// <param name="lines">Other sentences to use instead; null for those of the file.</param>
    protected Wording(LineFile file, VillagerLines? lines)
    {
        _file = file;
        _lines = new(() => lines ?? VillagerLines.Parse(file.Read(), file));
    }

    public static readonly Wording Turkish = new TurkishWording();
    public static readonly Wording English = new EnglishWording();

    /// <summary>The languages of the page; it opens in the first one.</summary>
    public static readonly IReadOnlyList<Wording> All = new[] { Turkish, English };

    public static readonly IReadOnlyList<Stance> Stances =
        new[] { Stance.Unaware, Stance.Indifferent, Stance.Undecided, Stance.Disbelieves, Stance.Believes };

    /// <summary>The look of something that was said, on the map, in the key and in the list.</summary>
    public static string Style(Bearing bearing) => bearing switch
    {
        Bearing.Same => "rumor",
        Bearing.Against => "answer",
        _ => "aside"
    };

    /// <summary>
    /// Reads the sentences of the villagers now, so that a mistake in the file shows at once and not in the middle of a
    /// talk. Null if the file is in order, otherwise what is wrong with it.
    /// </summary>
    public string? MistakeInLines()
    {
        try
        {
            _ = _lines.Value;
            return null;
        }
        catch (FormatException mistake)
        {
            return mistake.Message;
        }
    }

    // The language itself
    /// <summary>The code of the language for the browser, such as "tr".</summary>
    public abstract string Code { get; }

    /// <summary>The name of the language in that language.</summary>
    public abstract string LanguageName { get; }

    /// <summary>The first letter as a capital, by the rules of the language.</summary>
    public abstract string Capital(string words);

    // Labels that never change
    public abstract string LanguageLabel { get; }
    public abstract string StoryLabel { get; }
    public abstract string VillageLabel { get; }
    public abstract string FollowLabel { get; }
    public abstract string Follow { get; }
    public abstract string WhisperLabel { get; }
    public abstract string DaysLabel { get; }
    public abstract string KeyLabel { get; }
    public abstract string EventsLabel { get; }
    public abstract string VillagerLabel { get; }
    public abstract string NextDay { get; }
    public abstract string StoryOver { get; }
    public abstract string Restart { get; }
    public abstract string NewRun { get; }
    public abstract string BelievesTitle { get; }
    public abstract string BelievesNothing { get; }
    public abstract string WouldSayTitle { get; }

    /// <summary>On the map, where the arrow of a whisper starts.</summary>
    public abstract string You { get; }

    /// <summary>On the map and in the key: this villager would lie.</summary>
    public abstract string WouldLie { get; }
    public abstract string WouldLieInKey { get; }
    public abstract string ToldInKey { get; }
    public abstract string DeniedInKey { get; }

    /// <summary>Under a day on which somebody saw proof.</summary>
    public abstract string ProofMark { get; }

    // Stories
    public abstract string Title(StoryKind kind);

    /// <summary>A few sentences that introduce a story.</summary>
    public abstract string Introduction(StoryKind kind);

    /// <summary>What else is good to know before starting.</summary>
    public abstract string Hint(StoryKind kind);

    /// <summary>What somebody says when they tell a claim. What the visitor made up is never translated.</summary>
    public string Sentence(string claimId) => !OwnRumor.TryRead(claimId, out string text, out _, out bool isDenial) ? StorySentence(claimId)
        : isDenial ? IsALie(WithoutStop(text)) : text;

    /// <summary>What somebody says who calls a rumor a lie.</summary>
    public string Deny(string rumor) => IsALie(WithoutStop(rumor));

    protected abstract string StorySentence(string claimId);

    /// <summary>Says that people say something and that it is a lie. The page puts it into double quotation marks.</summary>
    protected abstract string IsALie(string text);

    /// <summary>A claim of the bread stories in a few words, for buttons.</summary>
    public string Short(string claimId)
    {
        const int longest = 28;
        if (!OwnRumor.TryRead(claimId, out string text, out _, out _))
            return StoryShort(claimId);
        text = WithoutStop(text);
        return text.Length <= longest ? text : text[..(longest - 1)].TrimEnd() + "…";
    }

    protected abstract string StoryShort(string claimId);

    internal static string WithoutStop(string text) => text.EndsWith('.') && !text.EndsWith("..") ? text[..^1] : text;

    // People
    public abstract string Name(string personId);

    /// <summary>The lasting role of a villager, in one or two words.</summary>
    public abstract string Role(string villagerId);

    // Days
    /// <summary>The title over what happened on a day.</summary>
    public abstract string Day(int day);

    /// <summary>For screen readers: a day that can be looked at.</summary>
    public abstract string DayButton(int day, bool proofSeen);

    // Whispering
    /// <summary>The invitation to whisper, with the part about the villager to stand out.</summary>
    public abstract (string Before, string Villager, string After) WhisperTo(string villagerId);

    // The card for something of the visitor's own
    /// <summary>On the button that opens the card.</summary>
    public abstract string OwnWords { get; }
    public abstract string CardTitle(string villagerId);
    public abstract string CardText { get; }
    public abstract string CardTextNote { get; }
    public abstract string CardByModel { get; }
    public abstract string CardAbout { get; }
    public abstract string CardChoose { get; }
    public abstract string CardNobody { get; }
    public abstract string CardTone { get; }
    public abstract string CardGood { get; }
    public abstract string CardBad { get; }
    public abstract string CardLevel { get; }
    public abstract string Level(RumorLevel level);
    public abstract string CardFilled { get; }
    public abstract string CardNotFilled { get; }
    /// <summary>Before the sentence of the visitor when the card holds something else.</summary>
    public abstract string CardOriginal { get; }
    public abstract string CardRewritten { get; }
    public abstract string CardShortened { get; }
    public abstract string CardTell { get; }
    public abstract string CardCancel { get; }
    public abstract string Explain(RumorMistake mistake);

    public abstract string LookingBack { get; }
    public abstract string GoToDay(int day);
    public abstract string AfterWhisper { get; }
    public abstract string LastDay { get; }
    public abstract string AlreadyWhispered { get; }

    /// <summary>Why nothing can be whispered now; null if it can.</summary>
    public string? WhyNoWhisper(StoryPlayer player) =>
        player.CanWhisper ? null : player.IsLookingBack ? LookingBack : player.IsOver ? LastDay : AlreadyWhispered;

    /// <summary>Stands before the whispered sentence in the list of what happened.</summary>
    public abstract string YouWhispered(string villagerId);

    /// <summary>
    /// How a villager took what the visitor whispered. Repeats the sentence while the visitor follows another one.
    /// </summary>
    public string Reaction(Talk whisper) =>
        (whisper.Bearing == Bearing.Same ? "" : $"“{Sentence(whisper.ClaimId)}” ") + ReactionOnly(whisper);

    protected abstract string ReactionOnly(Talk whisper);

    // What people think
    /// <summary>Short, for the key and for screen readers.</summary>
    public abstract string Label(Stance stance);

    /// <summary>What a villager thinks of the rumor; about their own secret there is nothing to believe.</summary>
    public string Thinks(VillagerSnapshot villager) => villager.OwnsRumor ? KnowsOwnSecret : Label(villager.Rumor);

    protected abstract string KnowsOwnSecret { get; }

    /// <summary>For screen readers: everything the mark of a villager shows.</summary>
    public string Describe(VillagerSnapshot villager) =>
        $"{Name(villager.Person.Id)}, {Role(villager.Person.Id)}: {Thinks(villager)}{(villager.WouldLie ? $", {WouldLieInWords}" : "")}";

    protected abstract string WouldLieInWords { get; }

    // What happened
    public abstract string NobodyTalked { get; }

    /// <summary>What happened between two people, without the sentence that was said.</summary>
    public abstract string Describe(Talk talk);

    /// <summary>What was said; who defends somebody also says against what.</summary>
    public string Quote(Talk talk) => Quote(talk.ClaimId, talk.DeniedId);

    /// <summary>The same words for what somebody would say.</summary>
    public string Quote(string claimId, string? deniedId) =>
        deniedId == null || OwnRumor.IsOwn(claimId) ? Sentence(claimId) : $"{Denial(deniedId)} {Sentence(claimId)}";

    /// <summary>Mentions an accusation and calls it a lie.</summary>
    protected abstract string Denial(string claimId);

    /// <summary>Stands before the sentence that turned out to be true.</summary>
    public abstract string Describe(Proof proof);

    /// <summary>What stands in place of a sentence, or explains it, under what somebody would say.</summary>
    public abstract string Explain(VillagerSnapshot villager);

    // Talking to a villager
    /// <summary>The title over the questions.</summary>
    public abstract string AskTitle(string villagerId);

    /// <summary>A question as the visitor asks it; people are asked about themselves with "you".</summary>
    public string Ask(Question question, string villagerId) => question switch
    {
        Question.Bread => AskWhoTakesBread,
        Question.Inn => AskAboutInn,
        Question.News => AskForNews,
        _ => Conversation.PersonOf(question) is string person && person != villagerId ? AskAbout(person) : AskAboutYou
    };

    protected abstract string AskWhoTakesBread { get; }
    protected abstract string AskAboutInn { get; }
    protected abstract string AskForNews { get; }
    protected abstract string AskAboutYou { get; }
    protected abstract string AskAbout(string personId);

    /// <summary>
    /// The words of an answer. The same villager always gives the same answer to the same question in the same words, and
    /// the words depend on nothing else but who they are: not on a secret, not on a lie.
    /// </summary>
    public string Reply(string villagerId, Question question, Answer answer)
    {
        VillagerLines lines = _lines.Value;
        string line = lines.Choose(KindOf(answer, villagerId), villagerId, question);
        if (OwnRumor.TryRead(answer.ClaimId, out string text, out _, out _))
        {
            text = WithoutStop(text);
            // A rumor that ends with "diyorlar" itself: rather a sentence that does not say it again.
            return new[] { line }.Concat(Lines(answer, villagerId))
                .Select(one => Fill(one, text)).FirstOrDefault(one => !SaysTwice(one)) ?? Fill(line, text);
        }
        return answer.DeniedId == null ? line : $"{lines.Choose(DenialOf(answer.DeniedId, villagerId), villagerId, question)} {line}";
    }

    private bool SaysTwice(string text)
    {
        VoiceWords voice = VoiceWords.Of(this);
        return voice.Twice.IsMatch(voice.Small(text));
    }

    /// <summary>Puts the words of the visitor in their place. No full stop follows after "!" and "?", and no sign twice.</summary>
    private string Fill(string line, string text)
    {
        int at = line.IndexOf(_file.Placeholder, StringComparison.Ordinal);
        string rest = line[(at + _file.Placeholder.Length)..];
        if (text[^1] is '!' or '?' or '.' or '…' && (rest.StartsWith('.') || rest.StartsWith(text[^1])))
            rest = rest[1..];
        return line[..at] + text + rest;
    }

    /// <summary>Every sentence with which this villager can give an answer, without the accusation they deny.</summary>
    public IReadOnlyList<string> Lines(Answer answer, string villagerId) => _lines.Value.For(KindOf(answer, villagerId), villagerId);

    /// <summary>The heading under which the sentences for an answer are.</summary>
    public static LineKind KindOf(Answer answer, string villagerId) => (answer.Kind, answer.ClaimId) switch
    {
        (AnswerKind.Unheard, _) => LineKind.Unheard,
        (AnswerKind.StaysOut, _) => LineKind.StaysOut,
        (AnswerKind.Impossible, _) => LineKind.OwnIsImpossible,
        var (kind, claimId) when OwnRumor.TryRead(claimId, out _, out string? about, out bool isDenial) => isDenial
            ? about == villagerId ? LineKind.OwnAboutSpeakerIsWrong : kind == AnswerKind.Sure ? LineKind.OwnIsWrong : LineKind.UnsureOwnIsWrong
            : about == villagerId ? LineKind.OwnPraisesSpeaker : kind == AnswerKind.Sure ? LineKind.SureOwn : LineKind.UnsureOwn,
        (AnswerKind.Unsure, BreadStory.HalilSteals) => LineKind.UnsureHalilSteals,
        (AnswerKind.Unsure, BreadStory.HalilIsHonest) => LineKind.UnsureHalilIsHonest,
        (AnswerKind.Unsure, BreadStory.DuranSteals) => LineKind.UnsureDuranSteals,
        (AnswerKind.Unsure, SecretStory.AsiyeLeaves) => LineKind.UnsureAsiyeLeaves,
        (_, BreadStory.HalilSteals) => LineKind.SureHalilSteals,
        (_, BreadStory.HalilIsHonest) => villagerId == VillageData.Halil ? LineKind.OwnHonesty : LineKind.SureHalilIsHonest,
        (_, BreadStory.DuranSteals) => LineKind.SureDuranSteals,
        (_, SecretStory.AsiyeLeaves) => LineKind.SureAsiyeLeaves,
        _ => throw new ArgumentException($"Unknown claim '{answer.ClaimId}'.", nameof(answer))
    };

    /// <summary>The heading for an accusation that is mentioned and called a lie.</summary>
    public static LineKind DenialOf(string claimId, string villagerId) => claimId switch
    {
        BreadStory.HalilSteals => villagerId == VillageData.Halil ? LineKind.AccusedWronglyThemselves : LineKind.HalilIsAccusedWrongly,
        BreadStory.DuranSteals => LineKind.DuranIsAccusedWrongly,
        _ => throw new ArgumentException($"'{claimId}' accuses nobody.", nameof(claimId))
    };

    // Talking in one's own words, with a language model
    /// <summary>The name of the language in English, for the instructions of a model.</summary>
    public abstract string EnglishLanguageName { get; }

    /// <summary>Common words that show that a reply is in another language, in small letters. None of them is a word of this one.</summary>
    public IReadOnlySet<string> ForeignWords => _file.ForeignWords;

    public abstract string TalkTitle { get; }
    public abstract string TalkNeedsModel { get; }
    public abstract string TalkLabel(string villagerId);
    public abstract string Say { get; }
    public abstract string Spread { get; }
    public abstract string Waiting(string villagerId);
    public abstract string StopWaiting { get; }

    /// <summary>Stands before the claim that the visitor has to confirm.</summary>
    public abstract string Understood(string villagerId);
    public abstract string ConfirmNote { get; }
    public abstract string Confirm { get; }
    public abstract string OnlyAsking { get; }

    /// <summary>The model took what the visitor tells for something else.</summary>
    public abstract string SomethingElse { get; }
    public abstract string Explain(NotTold reason);
    public abstract string Explain(ModelTrouble trouble);
    public abstract string NoReplyNow { get; }

    /// <summary>The visitor may have wanted to tell something, and for that no model is needed.</summary>
    public abstract string SpreadWithoutModel { get; }

    /// <summary>Stands before what the model made of a sentence that was whispered at once.</summary>
    public abstract string ModelUnderstood { get; }
    public abstract string Correct { get; }

    public abstract string ConnectModel { get; }
    public abstract string ModelSettings { get; }
    public abstract string AddressLabel { get; }
    public abstract string AddressNote { get; }
    public abstract string ModelLabel { get; }
    public abstract string ServiceKeyLabel { get; }
    public abstract string KeyNote { get; }
    public abstract string Connect { get; }
    public abstract string Disconnect { get; }
    public abstract string Explain(ConnectionMistake mistake);

    // The text for the language model
    public abstract string ModelTextTitle(string villagerId);

    /// <summary>Why the text is in another language than the page; null if it is not.</summary>
    public abstract string? ModelTextNote { get; }

    /// <summary>The title and explanation of the text without secrets, which is used while the visitor talks freely.</summary>
    public abstract string OpenTextTitle { get; }
    public abstract string OpenTextNote { get; }
}
