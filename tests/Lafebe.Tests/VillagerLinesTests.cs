using Lafebe.Demo;
using Lafebe.Village;

namespace Lafebe.Tests;

/// <summary>
/// The files with the prepared sentences. Nothing here depends on a certain sentence or on how many there are: whoever
/// adds a good line breaks no test.
/// </summary>
public class VillagerLinesTests
{
    public static TheoryData<string> Files => new() { "tr", "en" };

    private static LineFile FileOf(string language) => language == "tr" ? LineFile.Turkish : LineFile.English;

    private static Wording WordsFrom(string language, string text) => language == "tr"
        ? new TurkishWording(VillagerLines.Parse(text, LineFile.Turkish)) : new EnglishWording(VillagerLines.Parse(text, LineFile.English));

    [Theory]
    [MemberData(nameof(Files))]
    public void The_file_is_in_order(string language)
    {
        VillagerLines.Parse(FileOf(language).Read(), FileOf(language));
    }

    private static readonly Dictionary<LineKind, string> Subjects = new()
    {
        [LineKind.UnsureHalilSteals] = VillageData.Halil, [LineKind.SureHalilSteals] = VillageData.Halil,
        [LineKind.UnsureHalilIsHonest] = VillageData.Halil, [LineKind.SureHalilIsHonest] = VillageData.Halil,
        [LineKind.UnsureDuranSteals] = VillageData.Duran, [LineKind.SureDuranSteals] = VillageData.Duran,
        [LineKind.UnsureAsiyeLeaves] = VillageData.Asiye, [LineKind.SureAsiyeLeaves] = VillageData.Asiye,
        [LineKind.HalilIsAccusedWrongly] = VillageData.Halil, [LineKind.DuranIsAccusedWrongly] = VillageData.Duran
    };

    /// <summary>The sentences that name somebody else than the one their heading is about.</summary>
    private static List<string> WrongNames(string text, LineFile file)
    {
        VillagerLines lines = VillagerLines.Parse(text, file);
        return (
            from kind in Enum.GetValues<LineKind>()
            from line in lines[kind]
            where VillagerVoice.NamesIn(line).Any(id => id != Subjects.GetValueOrDefault(kind))
            select $"{file.Name}, [{file.Headings[kind]}]: {line}").ToList();
    }

    [Theory]
    [MemberData(nameof(Files))]
    public void No_sentence_names_the_wrong_person(string language)
    {
        Assert.Empty(WrongNames(FileOf(language).Read(), FileOf(language)));
    }

    [Theory]
    [InlineData(LineKind.SureHalilSteals, "Ekmeği Duran çalıyor.")]
    [InlineData(LineKind.UnsureHalilIsHonest, "Duran'ın dediğine göre Halil dürüstmüş.")]
    [InlineData(LineKind.Unheard, "Rüstem'e sor.")]
    [InlineData(LineKind.OwnHonesty, "Ben Halil, kimseden çalmam.")]
    public void A_wrong_name_is_noticed(LineKind kind, string sentence)
    {
        Assert.Equal($"turkce.txt, [{LineFile.Turkish.Headings[kind]}]: {sentence}",
            Assert.Single(WrongNames(With(FixedWording.TurkishLines, LineFile.Turkish, kind, sentence), LineFile.Turkish)));
    }

    /// <summary>The text with one more sentence at the end of a section.</summary>
    private static string With(string text, LineFile file, LineKind kind, string sentence)
    {
        string heading = $"[{file.Headings[kind]}]";
        Assert.Contains(heading, text);
        int next = text.IndexOf("\n[", text.IndexOf(heading) + 1);
        return next < 0 ? text + "\n" + sentence : text[..next] + "\n" + sentence + text[next..];
    }

    [Theory]
    [MemberData(nameof(Files))]
    public void An_added_sentence_is_used_by_somebody(string language)
    {
        foreach (var (kind, answer) in new[]
        {
            (LineKind.Unheard, Answer.Unheard), (LineKind.StaysOut, Answer.StaysOut),
            (LineKind.SureHalilSteals, new Answer(AnswerKind.Sure, BreadStory.HalilSteals)),
            (LineKind.UnsureAsiyeLeaves, new Answer(AnswerKind.Unsure, SecretStory.AsiyeLeaves))
        })
        {
            const string added = "Zzz.";
            string text = With(FixedWording.TurkishLines, LineFile.Turkish, kind, added);
            if (language == "en")
                text = With(FixedWording.EnglishLines, LineFile.English, kind, added);
            Wording words = WordsFrom(language, text);
            Question[] questions = kind == LineKind.UnsureAsiyeLeaves
                ? new[] { Question.Inn, Question.Asiye } : new[] { Question.Bread, Question.Halil };
            Assert.Contains(added, VillageData.People.SelectMany(person => questions.Select(question => words.Reply(person.Id, question, answer))));
        }
    }

    [Fact]
    public void Twenty_sentences_are_all_used()
    {
        string text = FixedWording.TurkishLines;
        for (int i = 0; i < 16; i++)
            text = With(text, LineFile.Turkish, LineKind.Unheard, $"Cümle {i}.");
        Wording words = WordsFrom("tr", text);

        Assert.Equal(20, words.Lines(Answer.Unheard, VillageData.Nazli).Count);
        foreach (var questions in new[] { new[] { Question.Bread, Question.Halil }, new[] { Question.Inn, Question.Asiye } })
        {
            Assert.Equal(20, VillageData.People.SelectMany(person => questions.Select(question =>
                words.Reply(person.Id, question, Answer.Unheard))).Distinct().Count());
        }
    }

    [Fact]
    public void The_page_uses_the_files()
    {
        foreach (Wording words in Wording.All)
        {
            LineFile file = FileOf(words.Code);
            VillagerLines lines = VillagerLines.Parse(file.Read(), file);
            Assert.Equal(lines[LineKind.Unheard], words.Lines(Answer.Unheard, VillageData.Nazli));
            Assert.Equal(lines[LineKind.OwnHonesty], words.Lines(new Answer(AnswerKind.Sure, BreadStory.HalilIsHonest), VillageData.Halil));
            string reply = words.Reply(VillageData.Zeynep, Question.Bread, new Answer(AnswerKind.Sure, BreadStory.HalilIsHonest, BreadStory.HalilSteals));
            Assert.Contains(lines[LineKind.HalilIsAccusedWrongly], line => reply.StartsWith(line + " "));
        }
    }

    [Fact]
    public void Comments_empty_lines_and_spaces_do_not_count()
    {
        string text = "\uFEFF# Açıklama\r\n\r\n" + FixedWording.TurkishLines.Replace("\r", "").Replace("\n", "  \r\n\r\n# not\r\n  ");
        VillagerLines read = VillagerLines.Parse(text, LineFile.Turkish), plain = VillagerLines.Parse(FixedWording.TurkishLines, LineFile.Turkish);
        Assert.All(Enum.GetValues<LineKind>(), kind => Assert.Equal(plain[kind], read[kind]));
    }

    // Mistakes
    private static string Mistake(string text, LineFile file) =>
        Assert.Throws<FormatException>(() => VillagerLines.Parse(text, file)).Message;

    [Fact]
    public void A_mistake_is_explained_with_the_file_and_the_line()
    {
        string all = FixedWording.TurkishLines;
        string first = LineFile.Turkish.Headings[LineKind.Unheard], second = LineFile.Turkish.Headings[LineKind.StaysOut];

        Assert.StartsWith($"turkce.txt, satır 2: “Bir şey duymadm” diye bir başlık yok. Olabilecek başlıklar: [{first}] [{second}]",
            Mistake("# Not\n[Bir şey duymadm]\nYok.", LineFile.Turkish));
        Assert.Equal($"turkce.txt, satır 4: “{first}” başlığı ikinci kez yazılmış. Cümleleri ilkinin altında topla.",
            Mistake($"[{first}]\nYok.\n\n[{first}]\nHiç.\n" + all, LineFile.Turkish));
        Assert.Equal("turkce.txt, satır 1: Bu cümle hiçbir başlığın altında değil: “Merhaba.”", Mistake("Merhaba.\n" + all, LineFile.Turkish));

        int at = all.Split('\n').ToList().FindIndex(line => line.Trim() == $"[{second}]");
        string emptied = string.Join("\n", all.Split('\n').Where((_, i) => i <= at || i > at + 3));
        Assert.Equal($"turkce.txt, satır {at + 1}: “{second}” başlığının altında hiç cümle yok. En az bir cümle yaz.", Mistake(emptied, LineFile.Turkish));
        Assert.Equal($"turkce.txt: “{second}” başlığı eksik. Başlığı köşeli parantez içinde geri yaz, altına en az bir cümle ekle.",
            Mistake(emptied.Replace($"[{second}]", ""), LineFile.Turkish));
    }

    [Fact]
    public void Mistakes_in_the_English_file_are_explained_in_English()
    {
        string heading = LineFile.English.Headings[LineKind.Unheard];
        Assert.StartsWith("english.txt, line 1: There is no heading “Nothing”.", Mistake("[Nothing]", LineFile.English));
        Assert.StartsWith($"english.txt, line 2: The heading “{heading}” is there twice.", Mistake($"[{heading}]\n[{heading}]", LineFile.English));
        Assert.StartsWith("english.txt, line 1: This sentence is not under any heading", Mistake("Hello.", LineFile.English));
        Assert.StartsWith($"english.txt: The heading “{heading}” is missing.", Mistake("", LineFile.English));
    }
}
