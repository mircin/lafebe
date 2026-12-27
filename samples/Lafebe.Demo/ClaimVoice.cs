using System.Text;
using System.Text.RegularExpressions;
using Lafebe.Village;

namespace Lafebe.Demo;

/// <summary>
/// Everything that the words of an answer depend on. Two answers with the same key are the same answer.
/// </summary>
public sealed record AnswerKey(string VillagerId, Question Question, Answer Answer, Wording Words);

/// <summary>
/// Lets a model put into words what a villager says about a claim. The code has decided what they say and how sure they
/// are of it. The model gets the claim, that attitude, the temper of the villager and a few examples, and nothing about
/// what they know, believe or hide: a liar looks here like somebody who means it.
/// </summary>
public static class ClaimVoice
{
    /// <summary>
    /// Whether a model may word this answer. Never when somebody has heard nothing or stays out of it, because whoever
    /// hides something says the same; nor when they talk about themselves or call something a lie.
    /// </summary>
    public static bool CanWord(string villagerId, Answer answer) =>
        answer is { Kind: AnswerKind.Sure or AnswerKind.Unsure or AnswerKind.Impossible, ClaimId: string claimId, DeniedId: null }
        && (OwnRumor.TryRead(claimId, out _, out string? about, out bool isDenial)
            ? !isDenial && about != villagerId
            : claimId switch
            {
                BreadStory.HalilSteals or BreadStory.HalilIsHonest => villagerId != VillageData.Halil,
                BreadStory.DuranSteals => villagerId != VillageData.Duran,
                SecretStory.AsiyeLeaves => villagerId != VillageData.Asiye,
                _ => false
            });

    /// <summary>Asks the model, and once more if its first answer cannot be shown; a small model often gets it right then.</summary>
    /// <exception cref="ModelException">No answer, or none that can be shown.</exception>
    public static async Task<string> Speak(IChatModel model, AnswerKey key, CancellationToken cancel)
    {
        async Task<string?> Try() => Clean(await model.Complete(Instructions(key), Message(key), cancel), key);
        return await Try() ?? await Try() ?? throw new ModelException(ModelTrouble.Nonsense);
    }

    private static VoiceWords WordsOf(AnswerKey key) => VoiceWords.Of(key.Words);

    private static string ClaimOf(AnswerKey key) => Wording.WithoutStop(key.Words.Sentence(key.Answer.ClaimId!));

    /// <summary>What the model is told to do, in the language it has to speak.</summary>
    public static string Instructions(AnswerKey key)
    {
        VoiceWords voice = WordsOf(key);
        IReadOnlySet<Tag> tags = VillagerTags.FromFile[key.VillagerId];
        string? address = AddressFor(tags, voice);

        var text = new StringBuilder(string.Format(voice.Who, key.Words.Name(key.VillagerId)));
        List<string> temper = tags.Where(voice.Temper.ContainsKey).Order().Select(tag => voice.Temper[tag]).ToList();
        if (temper.Count > 0)
            text.Append(' ').AppendFormat(voice.Tempered, string.Join(", ", temper));
        if (address != null)
            text.Append(' ').AppendFormat(voice.Addresses, address);
        var (claim, examples) = Examples(key);
        text.Append('\n').Append(voice.Rules).Append("\n\n").AppendFormat(voice.ExamplesTitle, claim);
        foreach (var (kind, example) in examples)
            text.Append("\n- ").Append(voice.Attitudes[kind]).Append(": ").Append(example);
        return text.ToString();
    }

    /// <summary>What it has to say now. The sentence of the visitor is not in it, only the question it comes down to.</summary>
    public static string Message(AnswerKey key) =>
        string.Format(WordsOf(key).Request, ClaimOf(key), WordsOf(key).Attitudes[key.Answer.Kind], key.Words.Ask(key.Question, key.VillagerId));

    private static string? AddressFor(IReadOnlySet<Tag> tags, VoiceWords voice) =>
        tags.Contains(Tag.Woman) ? voice.FromWomen : tags.Contains(Tag.Man) ? voice.FromMen : null;

    /// <summary>
    /// Two examples for the attitude and one for each of the others. They differ from villager to villager, so that not
    /// all of them say the same, and are about something else than the claim.
    /// </summary>
    public static (string Claim, IReadOnlyList<(AnswerKind Kind, string Text)> Examples) Examples(AnswerKey key)
    {
        VoiceWords voice = WordsOf(key);
        IReadOnlySet<Tag> tags = VillagerTags.FromFile[key.VillagerId];
        string claim = OwnRumor.Letters(ClaimOf(key));
        ExampleTopic topic = voice.Topics.FirstOrDefault(one => !one.Stems.Any(claim.Contains)) ?? voice.Topics[^1];
        int number = VillageData.People.TakeWhile(person => person.Id != key.VillagerId).Count();
        string address = AddressFor(tags, voice) is string word ? voice.BeforeAddress + word : "";

        var examples = new List<(AnswerKind, string)>();
        foreach (AnswerKind kind in voice.Attitudes.Keys.OrderBy(kind => kind != key.Answer.Kind))
        {
            void Add(IReadOnlyList<ExampleLine> lines) => examples.Add((kind, lines[number % lines.Count].Text
                .Replace("{a}", address).Replace("{x}", topic.Small).Replace("{X}", topic.Capital)));
            List<ExampleLine> own = voice.Examples[kind].Where(line => line.Tag is Tag tag && tags.Contains(tag)).ToList();
            if (own.Count > 0)
                Add(own);
            if (own.Count == 0 || kind == key.Answer.Kind)
                Add(voice.Examples[kind].Where(line => line.Tag == null).ToList());
        }
        return (topic.Capital, examples);
    }

    /// <summary>The words of the model if they say this and nothing else; otherwise null.</summary>
    public static string? Clean(string raw, AnswerKey key)
    {
        VoiceWords voice = WordsOf(key);
        string claim = ClaimOf(key);
        if (VillagerVoice.WithoutThinking(raw) is not string spoken)
            return null;
        spoken = voice.Label.Replace(Regex.Replace(spoken, "[\"“”„«»]", " ").Trim(), "");
        Villager person = VillageData.People.Single(one => one.Id == key.VillagerId);
        string? text = VillagerVoice.Clean(spoken, person, key.Words, claim, keepsNames: true, quoted: claim);
        if (text == null || !Carries(text, claim))
            return null;

        // What the claim itself says is not what the villager says about it.
        string rest = voice.Small(VillagerVoice.Without(claim, text));
        ExampleTopic? copied = voice.Topics.FirstOrDefault(topic => topic.Stems.Any(stem =>
            OwnRumor.Letters(rest).Contains(stem) && !OwnRumor.Letters(claim).Contains(stem)));
        // "Haven't you heard?" is no "not" and no doubt.
        string own = voice.AsksBack.Replace(rest, " ");
        bool asks = own.Contains('?') && !voice.AsksBack.IsMatch(rest);
        bool doubts = voice.Doubts.IsMatch(own), rejects = voice.Rejects.IsMatch(own), affirms = voice.Affirms.IsMatch(rest);
        bool isCertain = affirms || voice.Certain.IsMatch(rest);
        // "Veli gitmiş.", "Evet, Veli gitmiş.": nothing but the rumor, so they stand by it.
        bool isPlain = !asks && !voice.Fillers.Replace(own, "").Any(char.IsLetter);
        bool onlyPassesOn = !asks && !voice.Fillers.Replace(voice.PassesOn.Replace(own, ""), "").Any(char.IsLetter);
        bool isWrong = copied != null || voice.Witness.IsMatch(rest) || voice.Twice.IsMatch(voice.Small(text)) || key.Answer.Kind switch
        {
            AnswerKind.Sure => doubts || rejects || asks || voice.Questions.IsMatch(own) || voice.Unheard.IsMatch(rest)
                || Negations(text, voice) != Negations(claim, voice),
            // Refused only if they have clearly made up their mind.
            AnswerKind.Unsure => ((isCertain || rejects || isPlain) && !doubts) || voice.Unheard.IsMatch(rest) || voice.Denies.IsMatch(rest)
                || TurnsAround(voice.Asked.Replace(text, " "), claim),
            // There are countless ways to laugh at something, but few to believe it or to waver.
            _ => affirms || voice.NobodySaysSo.IsMatch(rest) || voice.Undecided.IsMatch(own) || ((isCertain || doubts) && !rejects) || onlyPassesOn
        };
        return isWrong ? null : text;
    }

    private static readonly Regex Word = new(@"\p{L}+(?:['’]\p{L}+)*");

    /// <summary>Whether it is about the claim: a third of its longer words, apart from the names, which are checked before.</summary>
    private static bool Carries(string text, string claim)
    {
        List<string> said = Letters(text), needed = Word.Matches(claim).Select(match => match.Value)
            .Where(word => VillagerVoice.NamesIn(word).Count == 0).Select(OwnRumor.Letters).Where(word => word.Length >= 4).ToList();
        return needed.Count(word => said.Any(other => VillagerVoice.SharedStart(word, other) >= 3)) * 3 >= needed.Count;
    }

    private static List<string> Letters(string text) => Word.Matches(text).Select(match => OwnRumor.Letters(match.Value)).ToList();

    /// <summary>
    /// How often a text says "not", "no" or "lie". Whoever believes a rumor says it as often as the rumor does.
    /// </summary>
    private static int Negations(string text, VoiceWords voice) => voice.No.Matches(voice.AsksBack.Replace(voice.Small(text), " ")).Count;

    /// <summary>Whether a word of the claim comes back with "not" in it: "çalıyor", "çalmıyor".</summary>
    private static bool TurnsAround(string text, string claim)
    {
        List<string> words = Word.Matches(claim).Select(match => match.Value).ToList();
        return Word.Matches(text).Select(match => match.Value).Any(said => RumorReading.Negates(said)
            && words.Any(word => VillagerVoice.SharedStart(OwnRumor.Letters(word), OwnRumor.Letters(said)) >= 3)
            && !words.Any(word => RumorReading.Negates(word)
                && VillagerVoice.SharedStart(OwnRumor.Letters(word), OwnRumor.Letters(said)) >= 3));
    }
}
