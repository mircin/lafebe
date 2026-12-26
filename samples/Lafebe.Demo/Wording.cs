using Lafebe.Village;

namespace Lafebe.Demo;

/// <summary>
/// Every word of the page in one language, except the text for the language model, which is always the same.
/// A new language is a new class like <see cref="EnglishWording"/> and <see cref="TurkishWording"/>.
/// </summary>
public abstract class Wording
{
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

    /// <summary>What somebody says when they tell a claim.</summary>
    public abstract string Sentence(string claimId);

    /// <summary>A claim of the bread stories in a few words, for buttons.</summary>
    public abstract string Short(string claimId);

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
    public abstract string LookingBack { get; }
    public abstract string GoToDay(int day);
    public abstract string AfterWhisper { get; }
    public abstract string LastDay { get; }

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
        deniedId == null ? Sentence(claimId) : $"{Denial(deniedId)} {Sentence(claimId)}";

    /// <summary>Mentions an accusation and calls it a lie.</summary>
    protected abstract string Denial(string claimId);

    /// <summary>Stands before the sentence that turned out to be true.</summary>
    public abstract string Describe(Proof proof);

    /// <summary>What stands in place of a sentence, or explains it, under what somebody would say.</summary>
    public abstract string Explain(VillagerSnapshot villager);

    // The text for the language model
    public abstract string ModelTextTitle(string villagerId);

    /// <summary>Why the text is in another language than the page; null if it is not.</summary>
    public abstract string? ModelTextNote { get; }
}
