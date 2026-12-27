using Lafebe.Demo;
using Lafebe.Village;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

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

    /// <summary>
    /// The sentences about one of the claims that name somebody, but not the one their heading is about: they would
    /// accuse or praise the wrong person.
    /// </summary>
    private static List<string> WrongNames(string text, LineFile file)
    {
        VillagerLines lines = VillagerLines.Parse(text, file);
        return (
            from kind in Enum.GetValues<LineKind>()
            from line in lines[kind]
            where Subjects.ContainsKey(kind)
            let names = VillagerVoice.NamesIn(line)
            where names.Count > 0 && !names.Contains(Subjects[kind])
            select $"{file.Name}, [{file.Headings[kind]}]: {line}").ToList();
    }

    [Theory]
    [MemberData(nameof(Files))]
    public void No_sentence_names_the_wrong_person(string language)
    {
        Assert.Empty(WrongNames(System.Text.Encoding.UTF8.GetString(FileOf(language).Read()), FileOf(language)));
    }

    [Theory]
    [InlineData(LineKind.SureHalilSteals, "Ekmeği Duran çalıyor.")]
    [InlineData(LineKind.UnsureHalilIsHonest, "Durana dürüst diyorlar.")]
    [InlineData(LineKind.UnsureAsiyeLeaves, "Nazlı hanı satıyormuş.")]
    [InlineData(LineKind.DuranIsAccusedWrongly, "Halil'e hırsız diyorlar, yalan.")]
    public void A_wrong_name_is_noticed(LineKind kind, string sentence)
    {
        Assert.Equal($"turkce.txt, [{LineFile.Turkish.Headings[kind]}]: {sentence}",
            Assert.Single(WrongNames(With(FixedWording.TurkishLines, LineFile.Turkish, kind, sentence), LineFile.Turkish)));
    }

    [Theory]
    [InlineData(LineKind.Unheard, "Ben bilmem, Hatice'ye sor.")]
    [InlineData(LineKind.StaysOut, "Velinimetim olsa söylerim, ama karışmam.")]
    [InlineData(LineKind.OwnHonesty, "Ben Halil, kimseden çalmam. İdris'e de sorabilirsin.")]
    [InlineData(LineKind.SureHalilSteals, "Çalan o, gözümle gördüm.")]
    [InlineData(LineKind.SureHalilSteals, "Velinimetimiz ambar boşaldı, çalan belli.")]
    [InlineData(LineKind.SureDuranSteals, "Halil'in günahını almayın, çalan Duran.")]
    [InlineData(LineKind.UnsureAsiyeLeaves, "Nazlı söyledi, Asiyenin hanı satılıkmış (vallahi)!")]
    public void Natural_sentences_are_fine(LineKind kind, string sentence)
    {
        Assert.Empty(WrongNames(With(FixedWording.TurkishLines, LineFile.Turkish, kind, sentence), LineFile.Turkish));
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
            Assert.All(VillageData.People, person =>
            {
                Assert.Equal(lines.For(LineKind.Unheard, person.Id), words.Lines(Answer.Unheard, person.Id));
                Assert.Contains(words.Reply(person.Id, Question.Bread, Answer.Unheard), lines[LineKind.Unheard]);
            });
            Assert.Equal(lines.For(LineKind.OwnHonesty, VillageData.Halil), words.Lines(new Answer(AnswerKind.Sure, BreadStory.HalilIsHonest), VillageData.Halil));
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

    [Theory]
    [InlineData("[Bir şey duymadım", "“[Bir şey duymadım” satırı [ ile başlıyor ama ] ile bitmiyor.")]
    [InlineData("[gülerek] Duymadım.", "“[gülerek] Duymadım.” satırı [ ile başlıyor ama ] ile bitmiyor.")]
    [InlineData("Duymadım * vallahi.", "Bu cümlede kullanılamayan bir işaret var (*): “Duymadım * vallahi.”")]
    [InlineData("Duymadım <b>.", "Bu cümlede kullanılamayan bir işaret var (<)")]
    [InlineData("Привет.", "Bu cümlede kullanılamayan bir işaret var (П)")]
    [InlineData("...", "Bu satır köylünün söyleyeceği bir söz gibi görünmüyor: “...”")]
    [InlineData("(güler)", "Bu satır köylünün söyleyeceği bir söz gibi görünmüyor")]
    [InlineData("Ben bir yapay zekâyım.", "Bu satır köylünün söyleyeceği bir söz gibi görünmüyor")]
    [InlineData("I have heard nothing.", "Bu cümle başka bir dilde görünüyor, bu dosyaya yalnız Türkçe cümle yaz")]
    [InlineData("Bozuk � harf.", "Bu satırdaki harfler okunamıyor. Dosyayı UTF-8 olarak kaydet")]
    public void A_sentence_that_cannot_be_spoken_is_refused_with_its_line(string line, string problem)
    {
        string text = With(FixedWording.TurkishLines, LineFile.Turkish, LineKind.Unheard, line);
        int number = text.Split('\n').ToList().FindIndex(one => one.Trim() == line) + 1;
        Assert.StartsWith($"turkce.txt, satır {number}: {problem}", Mistake(text, LineFile.Turkish));
    }

    [Fact]
    public void The_longest_sentences_still_fit_together_into_a_reply()
    {
        string longest = string.Concat(Enumerable.Repeat("uzun ", 100))[..(VillagerLines.LongestSentence - 6)] + " Halil";
        string Text(string line) => With(FixedWording.TurkishLines, LineFile.Turkish, LineKind.Unheard, line);
        VillagerLines.Parse(Text(longest), LineFile.Turkish);
        Assert.Contains($"en çok {VillagerLines.LongestSentence} karakter", Mistake(Text(longest + "x"), LineFile.Turkish));
        Assert.True(longest.Length * 2 + 1 <= VillagerVoice.LongestReply);
    }

    // Windows-1254, the old Turkish encoding: ş is FE, ı is FD, ğ is F0.
    [Fact]
    public void A_file_in_an_old_encoding_is_noticed_with_the_line()
    {
        byte[] Old(string text) => text.Select(sign => sign switch
        {
            'ş' => (byte)0xFE, 'ı' => (byte)0xFD, 'ğ' => (byte)0xF0, 'ü' => (byte)0xFC, 'ç' => (byte)0xE7, _ => (byte)sign
        }).ToArray();
        string Problem(byte[] content) =>
            Assert.Throws<FormatException>(() => VillagerLines.Parse(content, LineFile.Turkish)).Message;

        Assert.StartsWith("turkce.txt, satır 2: Bu satırdaki harfler okunamıyor. Dosyayı UTF-8 olarak kaydet", Problem(Old("# Not\n[Bir şey duymadım]\nYok.")));
        Assert.StartsWith("turkce.txt, satır 1: Bu satırdaki harfler okunamıyor.", Problem(
            System.Text.Encoding.Unicode.GetPreamble().Concat(System.Text.Encoding.Unicode.GetBytes("# Not\n")).ToArray()));
        Assert.StartsWith("turkce.txt, satır 1: Bu satırdaki harfler okunamıyor.", Problem(System.Text.Encoding.Unicode.GetBytes("# Not\n")));
    }

    [Fact]
    public async Task The_page_for_mistakes_shows_every_one_of_them()
    {
        Assert.All(Wording.All, words => Assert.Null(words.MistakeInLines()));

        await using var services = new ServiceCollection().BuildServiceProvider();
        await using var renderer = new HtmlRenderer(services, NullLoggerFactory.Instance);
        string page = await renderer.Dispatcher.InvokeAsync(async () => (await renderer.RenderComponentAsync<BrokenLines>(
            ParameterView.FromDictionary(new Dictionary<string, object?>
            {
                [nameof(BrokenLines.Mistakes)] = new[] { "turkce.txt: <b>", "english.txt: two" }
            }))).ToHtmlString());
        Assert.Contains("<p>turkce.txt: &lt;b&gt;</p>", page);
        Assert.Contains("<p>english.txt: two</p>", page);
    }

    // What a model repeats word for word has to pass, now and after the files were edited.
    [Theory]
    [MemberData(nameof(Files))]
    public void Every_sentence_of_the_file_can_be_shown(string language)
    {
        Wording words = Wording.All.Single(one => one.Code == language);
        VillagerSnapshot nazli = new StoryPlayer().Today.Of(VillageData.Nazli);
        VillagerLines lines = VillagerLines.Parse(FileOf(language).Read(), FileOf(language));
        foreach (LineKind kind in Enum.GetValues<LineKind>())
        {
            // What the visitor made up stands where the file has its placeholder.
            List<string> shown = lines[kind].Select(line => line.Replace(FileOf(language).Placeholder, "Cemal")).ToList();
            Assert.All(shown, line => Assert.NotNull(VillagerVoice.Clean(line, nazli, words, line)));
            Assert.All(lines[LineKind.HalilIsAccusedWrongly], denial => Assert.All(shown,
                line => Assert.NotNull(VillagerVoice.Clean($"{denial} {line}", nazli, words, $"{denial} {line}"))));
        }
    }

    [Fact]
    public void A_name_in_brackets_does_not_get_a_sentence_refused()
    {
        VillagerSnapshot nazli = new StoryPlayer().Today.Of(VillageData.Nazli);
        const string line = "Muhtar (Cemal) bilir, ona sor.";
        Assert.Equal("Muhtar bilir, ona sor.", VillagerVoice.Clean(line, nazli, Wording.Turkish, line));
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
