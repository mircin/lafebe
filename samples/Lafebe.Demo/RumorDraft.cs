using Lafebe.Village;

namespace Lafebe.Demo;

/// <summary>How hard something is to believe, in the words of the card.</summary>
public enum RumorLevel
{
    Ordinary,
    Surprising,
    Unbelievable
}

/// <summary>What is still missing on the card.</summary>
public enum RumorMistake
{
    NoText,
    NoPerson,
    NoTone
}

/// <summary>
/// The card with something of the visitor's own, before it is told. The visitor fills it in, or a model does and the
/// visitor corrects it. Nothing of it is in the village yet.
/// </summary>
public sealed class RumorDraft
{
    /// <summary>In place of a villager, when it is about nobody.</summary>
    public const string Nobody = "nobody";

    public string Text { get; set; } = "";

    /// <summary>The ids of those it can be about, in another village than that of the stories.</summary>
    public IReadOnlyCollection<string>? People { get; init; }

    /// <summary>The id of a villager, <see cref="Nobody"/>, or empty if nothing was chosen yet.</summary>
    public string About { get; set; } = "";

    /// <summary>Null if nothing was chosen yet.</summary>
    public Tone? Tone { get; set; }

    public RumorLevel Level { get; set; }

    /// <summary>Whether a model was asked to fill it in.</summary>
    public bool IsFromModel { get; init; }

    /// <summary>Whether the model filled in everything that is needed.</summary>
    public bool IsFilled { get; set; }

    /// <summary>The sentence of the visitor if the card does not hold it word for word; otherwise null.</summary>
    public string? Original { get; init; }

    /// <summary>Whether a model wrote the text, because the sentence says "you". Otherwise it was only too long.</summary>
    public bool IsRewritten { get; init; }

    /// <summary>Whether it is about somebody, so that good or bad matters.</summary>
    public bool IsAboutSomebody => About != "" && About != Nobody;

    private string _suggested = "";

    /// <summary>Chooses the villager whom the text names, unless the visitor chose somebody themselves.</summary>
    public void SuggestAbout()
    {
        if (About != _suggested)
            return;
        string about = RumorReading.Empty(Text, isFromModel: false).About;
        About = _suggested = about == Nobody ? "" : about;
    }

    /// <summary>What is missing; null if it can be told.</summary>
    public RumorMistake? Mistake =>
        !OwnRumor.Plain(Text).Any(char.IsLetter) ? RumorMistake.NoText
        : About == "" ? RumorMistake.NoPerson
        : IsAboutSomebody && Tone == null ? RumorMistake.NoTone
        : null;

    /// <summary>What can be told; null as long as something is missing.</summary>
    public OwnRumor? Finish()
    {
        if (Mistake != null)
            return null;
        string? about = IsAboutSomebody ? About : null;
        return new OwnRumor(Cut(Text), about, about == null ? Lafebe.Tone.Good : Tone!.Value, ExaggerationOf(Level), People);
    }

    /// <summary>The text in one line, no longer than allowed.</summary>
    public static string Cut(string text)
    {
        text = OwnRumor.Plain(text);
        return text.Length <= OwnRumor.LongestText ? text : text[..OwnRumor.LongestText].TrimEnd();
    }

    /// <summary>The number of the engine: an unbelievable claim keeps a quarter of its effect.</summary>
    public static int ExaggerationOf(RumorLevel level) => level switch
    {
        RumorLevel.Ordinary => 0,
        RumorLevel.Surprising => 40,
        _ => 75
    };
}
