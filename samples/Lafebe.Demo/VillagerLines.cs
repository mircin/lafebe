using System.Text;

namespace Lafebe.Demo;

/// <summary>The situations for which there are prepared sentences.</summary>
public enum LineKind
{
    Unheard,
    StaysOut,
    UnsureHalilSteals,
    SureHalilSteals,
    UnsureHalilIsHonest,
    SureHalilIsHonest,
    UnsureDuranSteals,
    SureDuranSteals,
    UnsureAsiyeLeaves,
    SureAsiyeLeaves,

    /// <summary>Halil about Halil.</summary>
    OwnHonesty,

    // Said before one of the others by somebody who mentions an accusation and calls it a lie.
    HalilIsAccusedWrongly,
    DuranIsAccusedWrongly,

    /// <summary>The accused about the accusation.</summary>
    AccusedWronglyThemselves
}

/// <summary>
/// A file with prepared sentences: its name, its headings and the words for what is wrong with it, all in the language
/// of the file, because whoever writes sentences does not have to know any code.
/// </summary>
public sealed class LineFile
{
    public static readonly LineFile Turkish = new("turkce.txt", new()
    {
        [LineKind.Unheard] = "Bir şey duymadım",
        [LineKind.StaysOut] = "Duydum ama karışmam",
        [LineKind.UnsureHalilSteals] = "Halil çalıyormuş, emin değilim",
        [LineKind.SureHalilSteals] = "Halil çalıyor, eminim",
        [LineKind.UnsureHalilIsHonest] = "Halil dürüstmüş, emin değilim",
        [LineKind.SureHalilIsHonest] = "Halil dürüst, eminim",
        [LineKind.UnsureDuranSteals] = "Duran çalıyormuş, emin değilim",
        [LineKind.SureDuranSteals] = "Duran çalıyor, eminim",
        [LineKind.UnsureAsiyeLeaves] = "Asiye gidiyormuş, emin değilim",
        [LineKind.SureAsiyeLeaves] = "Asiye gidiyor, eminim",
        [LineKind.OwnHonesty] = "Halil konuşuyor: ben dürüstüm",
        [LineKind.HalilIsAccusedWrongly] = "Halil'e hırsız diyorlar, yalan",
        [LineKind.DuranIsAccusedWrongly] = "Duran'a hırsız diyorlar, yalan",
        [LineKind.AccusedWronglyThemselves] = "Halil konuşuyor: bana hırsız diyorlar, yalan"
    })
    {
        AtLine = "satır {0}",
        UnknownHeading = "“{0}” diye bir başlık yok. Olabilecek başlıklar: {1}",
        RepeatedHeading = "“{0}” başlığı ikinci kez yazılmış. Cümleleri ilkinin altında topla.",
        EmptyHeading = "“{0}” başlığının altında hiç cümle yok. En az bir cümle yaz.",
        MissingHeading = "“{0}” başlığı eksik. Başlığı köşeli parantez içinde geri yaz, altına en az bir cümle ekle.",
        NoHeadingYet = "Bu cümle hiçbir başlığın altında değil: “{0}”"
    };

    public static readonly LineFile English = new("english.txt", new()
    {
        [LineKind.Unheard] = "I have not heard anything",
        [LineKind.StaysOut] = "I heard something but stay out of it",
        [LineKind.UnsureHalilSteals] = "They say Halil steals, I am not sure",
        [LineKind.SureHalilSteals] = "Halil steals, I am sure",
        [LineKind.UnsureHalilIsHonest] = "They say Halil is honest, I am not sure",
        [LineKind.SureHalilIsHonest] = "Halil is honest, I am sure",
        [LineKind.UnsureDuranSteals] = "They say Duran steals, I am not sure",
        [LineKind.SureDuranSteals] = "Duran steals, I am sure",
        [LineKind.UnsureAsiyeLeaves] = "They say Asiye is leaving, I am not sure",
        [LineKind.SureAsiyeLeaves] = "Asiye is leaving, I am sure",
        [LineKind.OwnHonesty] = "Halil speaking: I am honest",
        [LineKind.HalilIsAccusedWrongly] = "They call Halil a thief, that is a lie",
        [LineKind.DuranIsAccusedWrongly] = "They call Duran a thief, that is a lie",
        [LineKind.AccusedWronglyThemselves] = "Halil speaking: they call me a thief, that is a lie"
    })
    {
        AtLine = "line {0}",
        UnknownHeading = "There is no heading “{0}”. Possible headings: {1}",
        RepeatedHeading = "The heading “{0}” is there twice. Put all its sentences under the first one.",
        EmptyHeading = "There is no sentence under the heading “{0}”. Write at least one.",
        MissingHeading = "The heading “{0}” is missing. Put it back in square brackets with at least one sentence under it.",
        NoHeadingYet = "This sentence is not under any heading: “{0}”"
    };

    private LineFile(string name, Dictionary<LineKind, string> headings)
    {
        Name = name;
        Headings = headings;
    }

    public string Name { get; }

    public IReadOnlyDictionary<LineKind, string> Headings { get; }

    internal string AtLine { get; private init; } = "";
    internal string UnknownHeading { get; private init; } = "";
    internal string RepeatedHeading { get; private init; } = "";
    internal string EmptyHeading { get; private init; } = "";
    internal string MissingHeading { get; private init; } = "";
    internal string NoHeadingYet { get; private init; } = "";

    /// <summary>The text of the file. It is part of the program, so nothing has to be loaded for it.</summary>
    public string Read()
    {
        using Stream stream = typeof(LineFile).Assembly.GetManifestResourceStream(Name)
            ?? throw new InvalidOperationException($"{Name} is not part of the program.");
        using var reader = new StreamReader(stream, Encoding.UTF8);
        return reader.ReadToEnd();
    }
}

/// <summary>The prepared sentences of the villagers in one language; at least one for every situation.</summary>
public sealed class VillagerLines
{
    private readonly Dictionary<LineKind, List<string>> _lines;

    private VillagerLines(Dictionary<LineKind, List<string>> lines) => _lines = lines;

    public IReadOnlyList<string> this[LineKind kind] => _lines[kind];

    /// <summary>
    /// Reads headings in square brackets with one sentence per line under them. Empty lines and lines that start with
    /// # do not count.
    /// </summary>
    /// <exception cref="FormatException">Something is wrong; the message names the file and the line.</exception>
    public static VillagerLines Parse(string text, LineFile file)
    {
        FormatException Wrong(int? line, string problem, params object[] details) => new(
            file.Name + (line == null ? "" : ", " + string.Format(file.AtLine, line)) + ": " + string.Format(problem, details));

        var lines = new Dictionary<LineKind, List<string>>();
        var headingAt = new Dictionary<LineKind, int>();
        LineKind? current = null;
        int number = 0;
        foreach (string raw in text.Split('\n'))
        {
            number++;
            string line = raw.Trim().Trim('\uFEFF');
            if (line == "" || line[0] == '#')
                continue;
            if (line[0] == '[' && line[^1] == ']')
            {
                string heading = line[1..^1].Trim();
                if (!file.Headings.Any(one => one.Value == heading))
                    throw Wrong(number, file.UnknownHeading, heading, string.Join(" ", file.Headings.Values.Select(one => $"[{one}]")));
                current = file.Headings.First(one => one.Value == heading).Key;
                if (!lines.TryAdd(current.Value, new()))
                    throw Wrong(number, file.RepeatedHeading, heading);
                headingAt[current.Value] = number;
            }
            else if (current is LineKind kind)
                lines[kind].Add(line);
            else
                throw Wrong(number, file.NoHeadingYet, line);
        }

        foreach (LineKind kind in Enum.GetValues<LineKind>())
        {
            if (!lines.TryGetValue(kind, out List<string>? sentences))
                throw Wrong(null, file.MissingHeading, file.Headings[kind]);
            if (sentences.Count == 0)
                throw Wrong(headingAt[kind], file.EmptyHeading, file.Headings[kind]);
        }
        return new VillagerLines(lines);
    }
}
