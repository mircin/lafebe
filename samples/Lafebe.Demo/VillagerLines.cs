using System.Text;
using Lafebe.Village;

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
    AccusedWronglyThemselves,

    // About what the visitor made up; the words of the visitor stand in the place of LineFile.Placeholder.
    UnsureOwn,
    SureOwn,
    UnsureOwnIsWrong,
    OwnIsWrong,

    /// <summary>Something bad about the speaker.</summary>
    OwnAboutSpeakerIsWrong,

    /// <summary>Something good about the speaker.</summary>
    OwnPraisesSpeaker,

    /// <summary>Too far-fetched for the speaker, whoever it is about.</summary>
    OwnIsImpossible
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
        [LineKind.AccusedWronglyThemselves] = "Halil konuşuyor: bana hırsız diyorlar, yalan",
        [LineKind.UnsureOwn] = "Senin lafın, emin değilim",
        [LineKind.SureOwn] = "Senin lafın, eminim",
        [LineKind.UnsureOwnIsWrong] = "Senin lafın yalanmış, emin değilim",
        [LineKind.OwnIsWrong] = "Senin lafın yalan, eminim",
        [LineKind.OwnAboutSpeakerIsWrong] = "Senin lafın benim hakkımda, yalan",
        [LineKind.OwnPraisesSpeaker] = "Senin lafın benim hakkımda, iyi bir laf",
        [LineKind.OwnIsImpossible] = "Senin lafın, olmaz öyle şey"
    })
    {
        Placeholder = "{laf}",
        NoPlaceholder = "Bu başlıktaki her cümlede {0} bir kez geçmeli, laf oraya yerleşir: “{1}”",
        AtLine = "satır {0}",
        UnknownHeading = "“{0}” diye bir başlık yok. Olabilecek başlıklar: {1}",
        RepeatedHeading = "“{0}” başlığı ikinci kez yazılmış. Cümleleri ilkinin altında topla.",
        EmptyHeading = "“{0}” başlığının altında hiç cümle yok. En az bir cümle yaz.",
        MissingHeading = "“{0}” başlığı eksik. Başlığı köşeli parantez içinde geri yaz, altına en az bir cümle ekle.",
        NoHeadingYet = "Bu cümle hiçbir başlığın altında değil: “{0}”",
        HalfHeading = "“{0}” satırı [ ile başlıyor ama ] ile bitmiyor. Başlıksa sonuna ] koy, cümleyse baştaki [ işaretini sil.",
        NotUtf8 = "Bu satırdaki harfler okunamıyor. Dosyayı UTF-8 olarak kaydet: Not Defteri'nde Farklı Kaydet, Kodlama: UTF-8. Bozulan harfleri düzelt.",
        TooLong = "Bu cümle çok uzun, en çok {0} karakter olabilir: “{1}”",
        BadSign = "Bu cümlede kullanılamayan bir işaret var ({0}): “{1}”",
        NotSpeech = "Bu satır köylünün söyleyeceği bir söz gibi görünmüyor: “{0}”",
        Tags = VillagerTags.Turkish,
        UnknownTag = "“{0}” diye bir etiket yok. Olabilecek etiketler: {1}. Etiket değilse cümleye parantezle başlama.",
        BrokenTags = "Etiketler açılıp kapanan tek parantezin içinde, virgülle ayrılarak yazılır, örneğin (kadın) ya da (yaşlı, sinirli): “{0}”",
        NobodyLeft = "“{0}” başlığında {1} için uygun cümle yok. Bu başlığa etiketsiz bir cümle ekle.",
        OtherLanguage = "Bu cümle başka bir dilde görünüyor, bu dosyaya yalnız Türkçe cümle yaz: “{0}”",
        ForeignWords = new HashSet<string>
        {
            "i", "i'm", "i've", "i'll", "you", "they", "the", "and", "are", "was", "have", "don't", "haven't", "can't", "that", "this",
            "what", "who", "with", "about", "but", "from", "know", "heard", "hello", "welcome", "stranger", "bread", "people", "nothing",
            "he's", "she", "she's", "it's", "doesn't", "didn't", "isn't", "my", "your", "me", "him", "his", "yes", "course", "thief",
            "good", "leave", "alone", "never", "morning", "how", "stealing", "steals"
        }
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
        [LineKind.AccusedWronglyThemselves] = "Halil speaking: they call me a thief, that is a lie",
        [LineKind.UnsureOwn] = "Your rumor, I am not sure",
        [LineKind.SureOwn] = "Your rumor, I am sure",
        [LineKind.UnsureOwnIsWrong] = "Your rumor is a lie, I am not sure",
        [LineKind.OwnIsWrong] = "Your rumor is a lie, I am sure",
        [LineKind.OwnAboutSpeakerIsWrong] = "Your rumor is about me, a lie",
        [LineKind.OwnPraisesSpeaker] = "Your rumor is about me, something good",
        [LineKind.OwnIsImpossible] = "Your rumor cannot be true"
    })
    {
        Placeholder = "{rumor}",
        NoPlaceholder = "Every sentence under this heading has to contain {0} once; the rumor goes there: “{1}”",
        AtLine = "line {0}",
        UnknownHeading = "There is no heading “{0}”. Possible headings: {1}",
        RepeatedHeading = "The heading “{0}” is there twice. Put all its sentences under the first one.",
        EmptyHeading = "There is no sentence under the heading “{0}”. Write at least one.",
        MissingHeading = "The heading “{0}” is missing. Put it back in square brackets with at least one sentence under it.",
        NoHeadingYet = "This sentence is not under any heading: “{0}”",
        HalfHeading = "The line “{0}” starts with [ but does not end with ]. Put a ] at the end of a heading, or remove the [ from a sentence.",
        NotUtf8 = "The letters in this line cannot be read. Save the file as UTF-8: in Notepad, Save as, Encoding: UTF-8. Then correct the broken letters.",
        TooLong = "This sentence is too long, {0} characters are the most: “{1}”",
        BadSign = "There is a sign in this sentence that cannot be used ({0}): “{1}”",
        NotSpeech = "This line does not look like something a villager would say: “{0}”",
        Tags = VillagerTags.English,
        UnknownTag = "There is no tag “{0}”. Possible tags: {1}. If it is not a tag, do not start the sentence with a bracket.",
        BrokenTags = "Tags stand in one pair of brackets with commas between them, like (woman) or (old, hot-tempered): “{0}”",
        NobodyLeft = "Under the heading “{0}” there is no sentence for {1}. Add one without tags.",
        OtherLanguage = "This sentence seems to be in another language; write only English ones into this file: “{0}”",
        ForeignWords = new HashSet<string>
        {
            "bir", "ve", "bu", "ben", "bana", "benim", "sen", "sana", "değil", "ne", "var", "yok", "için", "ama", "çok", "diye", "mi", "mı",
            "şey", "hiç", "evet", "hayır", "kim", "kimse", "bilmem", "duydum", "duymadım", "merhaba", "hoş", "geldin", "ekmek", "ekmeği",
            "çalıyor", "çalmıyor", "çalan", "hırsız", "dürüst", "iyi", "adam", "adamdır", "doğru", "yalan", "günaydın", "nasılsın", "köyde"
        }
    };

    private LineFile(string name, Dictionary<LineKind, string> headings)
    {
        Name = name;
        Headings = headings;
    }

    public string Name { get; }

    public IReadOnlyDictionary<LineKind, string> Headings { get; }

    /// <summary>Where the words of the visitor go in the sentences about them.</summary>
    public string Placeholder { get; private init; } = "";

    internal string NoPlaceholder { get; private init; } = "";
    internal string AtLine { get; private init; } = "";
    internal string UnknownHeading { get; private init; } = "";
    internal string RepeatedHeading { get; private init; } = "";
    internal string EmptyHeading { get; private init; } = "";
    internal string MissingHeading { get; private init; } = "";
    internal string NoHeadingYet { get; private init; } = "";
    internal string HalfHeading { get; private init; } = "";
    internal string NotUtf8 { get; private init; } = "";
    internal string TooLong { get; private init; } = "";
    internal string BadSign { get; private init; } = "";
    internal string NotSpeech { get; private init; } = "";
    internal string OtherLanguage { get; private init; } = "";

    internal string UnknownTag { get; private init; } = "";
    internal string BrokenTags { get; private init; } = "";
    internal string NobodyLeft { get; private init; } = "";

    /// <summary>The names of the tags in the language of the file.</summary>
    public IReadOnlyDictionary<Tag, string> Tags { get; private init; } = new Dictionary<Tag, string>();

    /// <summary>Common words of the other language, in small letters. None of them is a word of this one.</summary>
    public IReadOnlySet<string> ForeignWords { get; private init; } = new HashSet<string>();

    /// <summary>The content of the file.</summary>
    public byte[] Read() => PlainText.Read(Name);
}

/// <summary>The prepared sentences of the villagers in one language; at least one for every situation.</summary>
public sealed class VillagerLines
{
    /// <summary>Two of them, one of which mentions an accusation, still fit into a reply.</summary>
    public const int LongestSentence = (VillagerVoice.LongestReply - 1) / 2;

    private sealed record Sentence(string Text, IReadOnlySet<Tag> Tags);

    private readonly Dictionary<LineKind, List<Sentence>> _lines;
    private readonly VillagerTags _villagers;

    /// <summary>What each villager says to the first (0) and the second (1) question of a story, for all who can be in the situation.</summary>
    private readonly Dictionary<(LineKind, string, int), string> _chosen = new();

    private VillagerLines(Dictionary<LineKind, List<Sentence>> lines, VillagerTags villagers)
    {
        _lines = lines;
        _villagers = villagers;
        foreach (var (kind, sentences) in lines)
        {
            string[] speakers = SpeakersOf(kind).ToArray();
            var chosen = LineChoice.Choose(
                speakers.Select(id => sentences.Select(sentence => Fits(sentence, id)).ToArray()).ToArray(),
                sentences.Select(sentence => sentence.Tags.Count).ToArray(),
                speakers.Select(id => (Speakers[kind].First.Contains(id), Speakers[kind].Second.Contains(id))).ToArray());
            for (int i = 0; i < speakers.Length; i++)
            {
                if (chosen[i].First is int first)
                    _chosen.Add((kind, speakers[i], 0), sentences[first].Text);
                if (chosen[i].Second is int second)
                    _chosen.Add((kind, speakers[i], 1), sentences[second].Text);
            }
        }
    }

    /// <summary>All sentences under a heading, without their tags.</summary>
    public IReadOnlyList<string> this[LineKind kind] => _lines[kind].Select(sentence => sentence.Text).ToList();

    /// <summary>The sentences under a heading that this villager can say.</summary>
    public IReadOnlyList<string> For(LineKind kind, string villagerId) =>
        _lines[kind].Where(sentence => Fits(sentence, villagerId)).Select(sentence => sentence.Text).ToList();

    /// <summary>
    /// The sentence that this villager uses for this question. It depends on nothing else, least of all on what they know.
    /// </summary>
    public string Choose(LineKind kind, string villagerId, Question question)
    {
        int place = (int)question % 2;
        if (_chosen.TryGetValue((kind, villagerId, place), out string? own))
            return own;

        // Not known to happen. If it does, any sentence that fits will do, but not the one for the other question.
        IReadOnlyList<string> lines = For(kind, villagerId);
        if (lines.Count == 0)
            lines = this[kind];
        _chosen.TryGetValue((kind, villagerId, 1 - place), out string? other);
        List<string> others = lines.Where(line => line != other).ToList();
        return others.Count == 0 ? lines[0] : others[place % others.Count];
    }

    /// <summary>Whether this villager can be in this situation when they are asked this question.</summary>
    public static bool CanSay(LineKind kind, string villagerId, Question question) =>
        ((int)question % 2 == 0 ? Speakers[kind].First : Speakers[kind].Second).Contains(villagerId);

    private bool Fits(Sentence sentence, string villagerId) => sentence.Tags.IsSubsetOf(_villagers[villagerId]);

    private static IEnumerable<string> SpeakersOf(LineKind kind) =>
        VillageData.People.Select(person => person.Id).Where(id => Speakers[kind].First.Contains(id) || Speakers[kind].Second.Contains(id));

    // Who was ever in which situation at the first and the second question of a story, in thousands of runs with all kinds
    // of whispers. Nobody else gets a sentence there, or it would be lost: only Veli stays out of anything.
    private static readonly IReadOnlyDictionary<LineKind, (string[] First, string[] Second)> Speakers = MeasuredSpeakers();

    private static Dictionary<LineKind, (string[] First, string[] Second)> MeasuredSpeakers()
    {
        const string halil = VillageData.Halil, zeynep = VillageData.Zeynep, rustem = VillageData.Rustem, nazli = VillageData.Nazli,
            cemal = VillageData.Cemal, duran = VillageData.Duran, asiye = VillageData.Asiye, idris = VillageData.Idris,
            veli = VillageData.Veli, hatice = VillageData.Hatice;
        static (string[], string[]) Both(params string[] people) => (people, people);
        return new()
        {
            [LineKind.Unheard] = Both(halil, zeynep, rustem, nazli, cemal, duran, asiye, idris, veli, hatice),
            [LineKind.StaysOut] = Both(veli),
            [LineKind.UnsureHalilSteals] = Both(rustem, nazli, cemal, asiye, hatice),
            [LineKind.SureHalilSteals] = Both(rustem, nazli, duran, asiye),
            [LineKind.UnsureHalilIsHonest] = (new string[0], new[] { rustem, nazli, cemal, duran, asiye, hatice }),
            [LineKind.SureHalilIsHonest] = (new[] { zeynep, nazli, cemal, asiye, idris, hatice },
                new[] { zeynep, rustem, nazli, cemal, asiye, idris, hatice }),
            [LineKind.UnsureDuranSteals] = (new[] { halil, zeynep, rustem, nazli, cemal, asiye, idris, hatice }, new string[0]),
            [LineKind.SureDuranSteals] = (new[] { halil, zeynep, rustem, nazli, cemal, asiye, idris, hatice },
                new[] { zeynep, rustem, nazli, cemal, asiye, idris, hatice }),
            [LineKind.UnsureAsiyeLeaves] = Both(halil, zeynep, rustem, nazli, cemal, duran),
            [LineKind.SureAsiyeLeaves] = Both(halil, zeynep, rustem, nazli, idris),
            [LineKind.OwnHonesty] = Both(halil),
            [LineKind.HalilIsAccusedWrongly] = Both(zeynep, nazli, cemal, asiye, idris, hatice),
            [LineKind.DuranIsAccusedWrongly] = Both(rustem, nazli, asiye),
            [LineKind.AccusedWronglyThemselves] = Both(halil),
            [LineKind.UnsureOwn] = Both(halil, zeynep, rustem, nazli, cemal, duran, asiye, idris, hatice),
            [LineKind.SureOwn] = Both(halil, zeynep, rustem, nazli, cemal, duran, asiye, idris, hatice),
            [LineKind.UnsureOwnIsWrong] = Both(halil, zeynep, rustem, nazli, cemal, duran, asiye, idris, hatice),
            [LineKind.OwnIsWrong] = Both(halil, zeynep, rustem, nazli, cemal, duran, asiye, idris, hatice),
            [LineKind.OwnAboutSpeakerIsWrong] = Both(halil, zeynep, rustem, nazli, cemal, duran, asiye, idris, veli, hatice),
            [LineKind.OwnPraisesSpeaker] = Both(halil, zeynep, rustem, nazli, cemal, duran, asiye, idris, veli, hatice),
            [LineKind.OwnIsImpossible] = Both(halil, zeynep, rustem, nazli, cemal, duran, asiye, idris, veli, hatice)
        };
    }

    /// <summary>
    /// Reads headings in square brackets with one sentence per line under them, which may start with tags in
    /// round brackets. Empty lines and lines that start with # do not count.
    /// </summary>
    /// <param name="villagers">The tags of the villagers; null for those of the file.</param>
    /// <exception cref="FormatException">Something is wrong; the message names the file and the line.</exception>
    public static VillagerLines Parse(string text, LineFile file, VillagerTags? villagers = null) =>
        Parse(Encoding.UTF8.GetBytes(text), file, villagers);

    /// <summary>The same for the bytes of a file, which may have been saved in another encoding.</summary>
    /// <exception cref="FormatException">Something is wrong; the message names the file and the line.</exception>
    public static VillagerLines Parse(byte[] content, LineFile file, VillagerTags? villagers = null)
    {
        villagers ??= VillagerTags.FromFile;
        FormatException Wrong(int? line, string problem, params object[] details) => new(
            file.Name + (line == null ? "" : ", " + string.Format(file.AtLine, line)) + ": " + string.Format(problem, details));

        var lines = new Dictionary<LineKind, List<Sentence>>();
        var headingAt = new Dictionary<LineKind, int>();
        LineKind? current = null;
        foreach (var (number, line) in PlainText.Lines(content, number => Wrong(number, file.NotUtf8)))
        {
            if (line[0] == '[')
            {
                if (line[^1] != ']')
                    throw Wrong(number, file.HalfHeading, line);
                string heading = line[1..^1].Trim();
                if (!file.Headings.Any(one => one.Value == heading))
                    throw Wrong(number, file.UnknownHeading, heading, string.Join(" ", file.Headings.Values.Select(one => $"[{one}]")));
                current = file.Headings.First(one => one.Value == heading).Key;
                if (!lines.TryAdd(current.Value, new()))
                    throw Wrong(number, file.RepeatedHeading, heading);
                headingAt[current.Value] = number;
            }
            else if (current is LineKind kind)
            {
                var (tags, text) = Split(line, file, (problem, details) => Wrong(number, problem, details));
                // Otherwise a model that repeats the sentence correctly would be refused.
                if (text.Length > LongestSentence)
                    throw Wrong(number, file.TooLong, LongestSentence, text[..40] + "…");
                string spoken = VillagerVoice.WithoutStageDirections(text);
                if (kind >= LineKind.UnsureOwn)
                {
                    if (spoken.Split(file.Placeholder).Length != 2)
                        throw Wrong(number, file.NoPlaceholder, file.Placeholder, line);
                    // Any word will do for the checks below.
                    spoken = spoken.Replace(file.Placeholder, "Laf");
                }
                if (VillagerVoice.FindBadSign(spoken) is string sign)
                    throw Wrong(number, file.BadSign, sign, line);
                if (!VillagerVoice.IsSpeech(spoken))
                    throw Wrong(number, file.NotSpeech, line);
                if (VillagerVoice.IsForeign(spoken, file.ForeignWords))
                    throw Wrong(number, file.OtherLanguage, line);
                lines[kind].Add(new Sentence(text, tags));
            }
            else
                throw Wrong(number, file.NoHeadingYet, line);
        }

        foreach (LineKind kind in Enum.GetValues<LineKind>())
        {
            if (!lines.TryGetValue(kind, out List<Sentence>? sentences))
                throw Wrong(null, file.MissingHeading, file.Headings[kind]);
            if (sentences.Count == 0)
                throw Wrong(headingAt[kind], file.EmptyHeading, file.Headings[kind]);
            string? silent = SpeakersOf(kind).FirstOrDefault(id => !sentences.Any(sentence => sentence.Tags.IsSubsetOf(villagers[id])));
            if (silent != null)
                throw Wrong(headingAt[kind], file.NobodyLeft, file.Headings[kind],
                    file == LineFile.Turkish ? Wording.Turkish.Name(silent) : Wording.English.Name(silent));
        }
        return new VillagerLines(lines, villagers);
    }

    /// <summary>The tags at the start of a line and the sentence after them. Brackets further on belong to the sentence.</summary>
    private static (IReadOnlySet<Tag> Tags, string Text) Split(string line, LineFile file, Func<string, object[], FormatException> wrong)
    {
        int end = line.IndexOf(')');
        Tag?[] Read(string names) => names.Split(',').Select(name => VillagerTags.Find(name, file.Tags)).ToArray();
        if (line[0] != '(')
        {
            // "kadın) Ben ..." is a tag with a forgotten bracket, "Duymadım :)" is not.
            if (end >= 0 && Read(line[..end]).All(tag => tag != null))
                throw wrong(file.BrokenTags, new object[] { line });
            return (new HashSet<Tag>(), line);
        }

        string text = end < 0 ? "" : line[(end + 1)..].Trim();
        if (end < 0 || line.IndexOf('(', 1, end) >= 0 || text.StartsWith('('))
            throw wrong(file.BrokenTags, new object[] { line });
        if (text == "")
            throw wrong(file.NotSpeech, new object[] { line });
        var tags = new HashSet<Tag>();
        foreach (string name in line[1..end].Split(',').Select(name => name.Trim()))
        {
            if (name == "")
                throw wrong(file.BrokenTags, new object[] { line });
            tags.Add(VillagerTags.Find(name, file.Tags) ?? throw wrong(file.UnknownTag, new object[] { name, string.Join(", ", file.Tags.Values) }));
        }
        return (tags, text);
    }
}
