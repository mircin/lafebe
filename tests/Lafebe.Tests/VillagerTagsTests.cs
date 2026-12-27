using Lafebe.Demo;
using Lafebe.Village;

namespace Lafebe.Tests;

/// <summary>
/// Sentences that only some villagers say. Nothing here depends on what is in the files of the page right now, except
/// that they have to be in order.
/// </summary>
public class VillagerTagsTests
{
    private static readonly Question[] Bread = { Question.Bread, Question.Halil };

    private static VillagerLines Parse(string text, string villagers = FixedWording.Villagers) =>
        VillagerLines.Parse(text, LineFile.Turkish, VillagerTags.Parse(villagers));

    /// <summary>The text with other sentences under a heading.</summary>
    private static string With(LineKind kind, params string[] sentences)
    {
        string heading = $"[{LineFile.Turkish.Headings[kind]}]\n", text = FixedWording.TaggedLines;
        int start = text.IndexOf(heading) + heading.Length, end = text.IndexOf("\n[", start);
        return text[..start] + string.Join("\n", sentences) + (end < 0 ? "" : text[end..]);
    }

    private static string Add(string text, LineKind kind, string sentence)
    {
        string heading = $"[{LineFile.Turkish.Headings[kind]}]\n";
        int end = text.IndexOf("\n[", text.IndexOf(heading));
        return end < 0 ? text + "\n" + sentence : text[..end] + "\n" + sentence + text[end..];
    }

    // The villagers
    [Fact]
    public void The_file_with_the_villagers_is_in_order()
    {
        Assert.All(VillageData.People, person => Assert.NotNull(VillagerTags.FromFile[person.Id]));
    }

    [Fact]
    public void Sex_age_and_work_are_written_down_and_the_temper_comes_from_the_numbers()
    {
        Assert.Equal(new[] { Tag.Woman, Tag.Old, Tag.Calm, Tag.Humble, Tag.Skeptical, Tag.Midwife }, FixedWording.Tags[VillageData.Hatice].Order());
        Assert.Equal(new[] { Tag.Man, Tag.Quiet, Tag.Watchman }, FixedWording.Tags[VillageData.Duran].Order());
        Assert.Equal(new[] { Tag.Woman, Tag.Calm, Tag.Talkative }, FixedWording.Tags[VillageData.Nazli].Order());
    }

    // The same words as in the text for a model, which never mentions honesty here.
    [Fact]
    public void The_temper_uses_the_words_of_the_engine_and_honesty_is_no_tag()
    {
        var world = new SlanderStory().World;
        Tag[] temper = { Tag.HotTempered, Tag.Calm, Tag.Talkative, Tag.Quiet, Tag.Proud, Tag.Humble, Tag.Stubborn, Tag.Skeptical };
        foreach (Villager person in VillageData.People)
        {
            string text = world.DescribeOpenly(person.Id);
            Assert.All(temper, tag => Assert.Equal(System.Text.RegularExpressions.Regex.IsMatch(text, $@"\b{VillagerTags.English[tag]}\b"),
                FixedWording.Tags[person.Id].Contains(tag)));
        }
        Assert.Null(VillagerTags.Find("dürüst", VillagerTags.Turkish));
        Assert.Null(VillagerTags.Find("dishonest", VillagerTags.English));
        Assert.Equal(Enum.GetValues<Tag>(), VillagerTags.Turkish.Keys.Order());
        Assert.Equal(Enum.GetValues<Tag>(), VillagerTags.English.Keys.Order());
    }

    [Fact]
    public void The_villagers_can_be_changed_in_either_language()
    {
        VillagerTags tags = VillagerTags.Parse("\uFEFF# not\n\n" + FixedWording.Villagers
            .Replace("Halil: erkek, fırıncı", "HALİL :  Woman , OLD,Farmer").Replace("Nazlı: kadın", "Nazli:").Replace("genç, çoban", "GENÇ"));
        Assert.Equal(new[] { Tag.Woman, Tag.Old, Tag.Calm, Tag.Quiet, Tag.Farmer }, tags[VillageData.Halil].Order());
        Assert.Equal(new[] { Tag.Calm, Tag.Talkative }, tags[VillageData.Nazli].Order());
        Assert.Contains(Tag.Young, tags[VillageData.Veli]);
        Assert.Equal("You are the village baker. You are an old woman. You work as a farmer.", tags.Describe(Person(VillageData.Halil)));
        Assert.Equal("You are the gossip of the village.", tags.Describe(Person(VillageData.Nazli)));
    }

    private static Villager Person(string id) => VillageData.People.Single(person => person.Id == id);

    [Fact]
    public void A_model_is_told_sex_and_age_but_not_what_the_thief_hides()
    {
        Assert.Equal(Person(VillageData.Hatice).Description + " You are an old woman.", FixedWording.Tags.Describe(Person(VillageData.Hatice)));
        Assert.Equal(Person(VillageData.Duran).PublicDescription + " You are a man.", FixedWording.Tags.Describe(Person(VillageData.Duran)));
        Assert.Contains(VillagerTags.FromFile.Describe(Person(VillageData.Veli)), new StoryPlayer().Today.Of(VillageData.Veli).OpenText);
    }

    [Theory]
    [InlineData("Nazlı: kadın", "Nazlı kadın", "satır 4: “Nazlı kadın” anlaşılmadı.", "Line 4: “Nazlı kadın” is not clear.")]
    [InlineData("Nazlı: kadın", "Nalan: kadın", "satır 4: “Nalan” diye bir köylü yok.", "There is no villager “Nalan”.")]
    [InlineData("Nazlı: kadın", "Halil: kadın", "satır 4: “Halil” ikinci kez yazılmış.", "“Halil” is there twice.")]
    [InlineData("Nazlı: kadın", "Nazlı: kadn", "satır 4: “kadn” buraya yazılamaz. Yazılabilecekler: kadın, erkek,", "Possible: woman, man,")]
    [InlineData("Nazlı: kadın", "Nazlı: sinirli", "satır 4: “sinirli” buraya yazılamaz.", "The temper comes by itself.")]
    [InlineData("Nazlı: kadın", "Nazlı: kadın,", "satır 4: “” buraya yazılamaz.", "“” cannot be used here.")]
    [InlineData("Nazlı: kadın", "Nazlı: kadın, erkek", "satır 4: “erkek” fazla.", "at most one sex")]
    [InlineData("Nazlı: kadın", "Nazlı: k�dın", "satır 4: Bu satırdaki harfler okunamıyor.", "The letters cannot be read.")]
    [InlineData("Nazlı: kadın", "", "Nazlı eksik. Şöyle bir satır ekle: Nazlı: kadın", "Nazli is missing. Add a line like this: Nazli: woman")]
    public void A_mistake_in_the_file_with_the_villagers_is_explained_in_both_languages(string line, string wrong, string turkish, string english)
    {
        string message = Assert.Throws<FormatException>(() => VillagerTags.Parse(FixedWording.Villagers.Replace(line, wrong))).Message;
        Assert.StartsWith("koyluler.txt" + (turkish.StartsWith("satır") ? ", " : ": ") + turkish, message);
        Assert.Contains(english, message);
    }

    // Reading tags
    [Theory]
    [InlineData("(kadın) Duymadım.", "Duymadım.", new[] { Tag.Woman })]
    [InlineData("( YAŞLI ,Kadin )Duymadım.", "Duymadım.", new[] { Tag.Woman, Tag.Old })]
    [InlineData("Duymadım (vallahi).", "Duymadım (vallahi).", new Tag[0])]
    [InlineData("Duymadım (kadın).", "Duymadım (kadın).", new Tag[0])]
    [InlineData("Duymadım :)", "Duymadım :)", new Tag[0])]
    [InlineData("(kadın) Duymadım (vallahi) :)", "Duymadım (vallahi) :)", new[] { Tag.Woman })]
    public void Only_brackets_at_the_start_are_tags(string line, string sentence, Tag[] tags)
    {
        VillagerLines lines = Parse(With(LineKind.Unheard, "Yok.", line));
        Assert.Equal(new[] { "Yok.", sentence }, lines[LineKind.Unheard]);
        Assert.All(VillageData.People, person => Assert.Equal(tags.All(FixedWording.Tags[person.Id].Contains),
            lines.For(LineKind.Unheard, person.Id).Contains(sentence)));
    }

    [Theory]
    [InlineData("(kadn) Duymadım.", "“kadn” diye bir etiket yok. Olabilecek etiketler: kadın, erkek,")]
    [InlineData("(woman) Duymadım.", "“woman” diye bir etiket yok.")]
    [InlineData("(kadın yaşlı) Duymadım.", "“kadın yaşlı” diye bir etiket yok.")]
    [InlineData("(gülerek) Duymadım.", "“gülerek” diye bir etiket yok.")]
    [InlineData("(kadın Duymadım.", "Etiketler açılıp kapanan tek parantezin içinde")]
    [InlineData("(kadın Duymadım (vallahi).", "Etiketler açılıp kapanan tek parantezin içinde")]
    [InlineData("kadın) Duymadım.", "Etiketler açılıp kapanan tek parantezin içinde")]
    [InlineData("(kadın) (yaşlı) Duymadım.", "Etiketler açılıp kapanan tek parantezin içinde")]
    [InlineData("(kadın,) Duymadım.", "Etiketler açılıp kapanan tek parantezin içinde")]
    [InlineData("() Duymadım.", "Etiketler açılıp kapanan tek parantezin içinde")]
    [InlineData("(kadın)", "Bu satır köylünün söyleyeceği bir söz gibi görünmüyor")]
    public void A_mistake_in_a_tag_is_explained_with_the_line(string line, string problem)
    {
        string message = Assert.Throws<FormatException>(() => Parse(With(LineKind.Unheard, "Yok.", line))).Message;
        Assert.StartsWith("turkce.txt, satır 3: " + problem, message);
    }

    [Fact]
    public void Everybody_needs_a_sentence_under_every_heading_that_they_use()
    {
        string message = Assert.Throws<FormatException>(() => Parse(With(LineKind.Unheard, "(kadın) Yok.", "(genç) Yok ki."))).Message;
        Assert.StartsWith("turkce.txt, satır 1: “Bir şey duymadım” başlığında Halil için uygun cümle yok.", message);
        Parse(With(LineKind.Unheard, "(kadın) Yok.", "(erkek) Yok ki."));

        // Halil never speaks of Halil by name, and nobody else says what is under Halil's own headings.
        Parse(With(LineKind.SureHalilIsHonest, "(kadın) Dürüsttür.", "(değirmenci) Dürüst.", "(yaşlı) Dürüst.", "(bekçi) Dürüst.", "(demirci) Dürüst.", "(çoban) Dürüst."));
        Parse(With(LineKind.OwnHonesty, "(fırıncı) Dürüstüm."));
        Assert.Throws<FormatException>(() => Parse(With(LineKind.OwnHonesty, "(kadın) Dürüstüm.")));
        // Only Veli stays out of things.
        Parse(With(LineKind.StaysOut, "(çoban) Karışmam."));

        // Names are spelled in the language of the message.
        string english = FixedWording.EnglishLines.Replace("\r", "");
        int start = english.IndexOf("[They say Asiye is leaving, I am not sure]\n") + 43, end = english.IndexOf("\n[", start);
        message = Assert.Throws<FormatException>(() => VillagerLines.Parse(english[..start] + "(man) So I heard.\n(young) So I heard." + english[end..],
            LineFile.English, FixedWording.Tags)).Message;
        Assert.EndsWith("there is no sentence for Nazli. Add one without tags.", message);

        message = Assert.Throws<FormatException>(() => VillagerLines.Parse(
            FixedWording.EnglishLines.Replace("I can't say I've heard anything.", "(womn) Nothing."), LineFile.English, FixedWording.Tags)).Message;
        Assert.StartsWith("english.txt, line 2: There is no tag “womn”. Possible tags: woman, man, old, young, hot-tempered,", message);
    }

    // Choosing
    [Fact]
    public void Nobody_says_the_same_to_both_questions()
    {
        foreach (VillagerLines lines in new[] { Parse(FixedWording.TaggedLines), VillagerLines.Parse(LineFile.Turkish.Read(), LineFile.Turkish) })
        {
            foreach (Villager person in VillageData.People)
            {
                string[] said = Bread.Select(question => lines.Choose(LineKind.Unheard, person.Id, question)).ToArray();
                Assert.All(said, line => Assert.Contains(line, lines.For(LineKind.Unheard, person.Id)));
                if (lines.For(LineKind.Unheard, person.Id).Distinct().Count() > 1)
                    Assert.NotEqual(said[0], said[1]);
            }
        }

        // The two stories have different questions but the same words.
        VillagerLines few = Parse(With(LineKind.Unheard, "Yok.", "Hayır.", "(çoban) Koyunlar.", "(genç) Yoo."));
        Assert.Equal(few.Choose(LineKind.Unheard, VillageData.Veli, Question.Bread), few.Choose(LineKind.Unheard, VillageData.Veli, Question.Inn));
        // Without tags nobody repeats themselves either.
        few = Parse(With(LineKind.Unheard, "Bir.", "İki.", "Üç.", "Dört.", "Beş."));
        Assert.All(VillageData.People, person => Assert.Equal(2, Bread.Select(question => few.Choose(LineKind.Unheard, person.Id, question)).Distinct().Count()));
    }

    /// <summary>What the villagers say when everybody who can be in the situation is asked both questions.</summary>
    private static List<string> Heard(VillagerLines lines, LineKind kind) => (
        from person in VillageData.People from question in Bread
        where VillagerLines.CanSay(kind, person.Id, question)
        select lines.Choose(kind, person.Id, question)).ToList();

    [Fact]
    public void Every_sentence_is_heard_while_there_is_room_and_only_then_is_one_repeated()
    {
        // Twenty: as many as ten villagers have questions. The tags make it harder.
        string[] sentences = { "(kadın) K.", "(yaşlı, kadın) YK.", "(fırıncı) F.", "(sessiz) S.", "(genç) G.", "(bekçi) B." };
        VillagerLines lines = Parse(With(LineKind.Unheard, sentences.Concat(Enumerable.Range(0, 14).Select(i => $"Cümle {i}.")).ToArray()));
        Assert.Equal(lines[LineKind.Unheard].Order(), Heard(lines, LineKind.Unheard).Order());

        // One more: what has no tag and is further up has to go.
        lines = Parse(With(LineKind.Unheard, Enumerable.Range(0, 14).Select(i => $"Cümle {i}.").Concat(sentences).Append("Yeni.").ToArray()));
        Assert.Equal(new[] { "Cümle 0." }, lines[LineKind.Unheard].Except(Heard(lines, LineKind.Unheard)));

        // Fewer: everybody says one of the three, and nearly equally often.
        lines = Parse(With(LineKind.Unheard, "Bir.", "İki.", "Üç."));
        Assert.All(Heard(lines, LineKind.Unheard).GroupBy(line => line), users => Assert.InRange(users.Count(), 6, 7));

        // Only Halil can say it, to two questions, and only Veli stays out of things.
        lines = Parse(With(LineKind.OwnHonesty, "Bir.", "İki.", "Üç."));
        Assert.Equal(new[] { "İki.", "Üç." }.Order(), Heard(lines, LineKind.OwnHonesty).Order());
        lines = Parse(With(LineKind.StaysOut, "Bir.", "(genç) İki.", "(genç, çoban) Üç.", "(kadın) Dört.", "Beş."));
        Assert.Equal(new[] { "İki.", "Üç." }.Order(), Heard(lines, LineKind.StaysOut).Order());
    }

    // With the sentences that the page has now. Only Veli, who has sentences with tags, says that they stay out of it.
    [Theory]
    [InlineData(LineKind.Unheard)]
    [InlineData(LineKind.SureHalilSteals)]
    [InlineData(LineKind.SureHalilIsHonest)]
    [InlineData(LineKind.UnsureAsiyeLeaves)]
    public void A_new_sentence_without_tags_is_heard_on_the_page(LineKind kind)
    {
        // A copy of how the page looked when this was written, so that nobody who edits the file has to look here.
        string text = Add(FixedWording.ManyTaggedLines, kind, "Zzz.");
        var words = new TurkishWording(VillagerLines.Parse(text, LineFile.Turkish, FixedWording.Tags));
        Assert.Contains("Zzz.", Heard(VillagerLines.Parse(text, LineFile.Turkish, FixedWording.Tags), kind));
        if (kind != LineKind.Unheard)
            return;

        // On the first evening of the first story.
        var player = new StoryPlayer(StoryKind.Slander);
        Assert.Contains(VillageData.People, person => player.Questions.Any(question =>
            words.Reply(person.Id, question, player.Today.Ask(person.Id, question)) == "Zzz."));
    }

    // Nobody is known to need this, but it must not break the page.
    [Fact]
    public void Somebody_nobody_counted_on_still_says_something()
    {
        VillagerLines lines = Parse(With(LineKind.StaysOut, "(genç) Bir.", "(genç) İki."));
        Assert.Equal("Bir.", lines.Choose(LineKind.StaysOut, VillageData.Nazli, Question.Bread));
        lines = Parse(With(LineKind.SureDuranSteals, "Bir.", "(fırıncı) İki."));
        Assert.Equal("İki.", lines.Choose(LineKind.SureDuranSteals, VillageData.Halil, Question.Bread));
        Assert.Equal("Bir.", lines.Choose(LineKind.SureDuranSteals, VillageData.Halil, Question.Halil));
    }

    [Fact]
    public void An_added_sentence_with_a_tag_is_used_by_somebody_whom_it_fits()
    {
        int used = 0;
        foreach (string text in new[] { FixedWording.TurkishLines.Replace("\r", ""), FixedWording.TaggedLines })
        {
            foreach (LineKind kind in new[] { LineKind.Unheard, LineKind.StaysOut, LineKind.SureHalilSteals, LineKind.UnsureAsiyeLeaves })
            {
                foreach (var (tag, name) in VillagerTags.Turkish)
                {
                    VillagerLines lines = Parse(Add(text, kind, $"({name}) Zzz."));
                    var users = VillageData.People.Where(person => Bread.Any(question => VillagerLines.CanSay(kind, person.Id, question) && lines.Choose(kind, person.Id, question) == "Zzz.")).ToList();
                    Assert.All(users, person => Assert.Contains(tag, FixedWording.Tags[person.Id]));
                    Assert.Equal(VillageData.People.Any(person => FixedWording.Tags[person.Id].Contains(tag)
                        && Bread.Any(question => VillagerLines.CanSay(kind, person.Id, question))), users.Count > 0);
                    used += users.Count > 0 ? 1 : 0;
                }
            }
        }
        Assert.True(used > 60, $"{used}");
    }

    [Fact]
    public void The_later_sentences_come_first_and_the_same_question_gets_different_ones()
    {
        // Only two fit into a story, so that a new one at the end is heard.
        VillagerLines lines = Parse(With(LineKind.Unheard, "Yok.", "(fırıncı) Bir.", "(fırıncı) İki.", "(fırıncı) Üç."));
        Assert.Equal(new[] { "Üç.", "İki." }.Order(), Bread.Select(question => lines.Choose(LineKind.Unheard, VillageData.Halil, question)).Order());

        // Five quiet villagers share two sentences: asked the same, they do not all say the same.
        lines = Parse(With(LineKind.Unheard, "Yok.", "(sessiz) Bir.", "(sessiz) İki."));
        var quiet = VillageData.People.Where(person => FixedWording.Tags[person.Id].Contains(Tag.Quiet)).ToList();
        Assert.Equal(5, quiet.Count);
        Assert.All(Bread, question => Assert.InRange(
            quiet.Count(person => lines.Choose(LineKind.Unheard, person.Id, question) == "Bir."), 2, 3));
    }

    // Against trying everything, in the order of importance that LineChoice describes.
    [Fact]
    public void There_is_no_better_way_to_share_the_sentences_out()
    {
        var random = new Random(1);
        for (int round = 0; round < 300; round++)
        {
            int lines = random.Next(1, 5);
            int[] tags = Enumerable.Range(0, lines).Select(line => line == 0 ? 0 : random.Next(3)).ToArray();
            bool[][] fits = Enumerable.Range(0, 3).Select(_ => tags.Select(tag => tag == 0 || random.Next(2) == 0).ToArray()).ToArray();
            var asked = Enumerable.Range(0, 3).Select(_ => random.Next(4) is var both && both < 2 ? (true, true) : (both == 2, both == 3)).ToArray();

            // Smaller is better: said twice by one person, sentences used, pairs who share one, tags, place in the file.
            (int, int, int, int, int) Rate((int? First, int? Second)[] chosen)
            {
                var said = chosen.SelectMany(own => new[] { own.First, own.Second }).OfType<int>().ToList();
                return (chosen.Count(own => own.First != null && own.First == own.Second), -said.Distinct().Count(),
                    said.GroupBy(line => line).Sum(users => users.Count() * (users.Count() - 1) / 2), -said.Sum(line => tags[line]), -said.Sum());
            }

            int?[] Options(int person, bool needed) => needed
                ? Enumerable.Range(0, lines).Where(line => fits[person][line]).Select(line => (int?)line).ToArray() : new int?[] { null };
            var options = asked.Select((own, person) => (
                from first in Options(person, own.Item1) from second in Options(person, own.Item2) select (first, second)).ToArray()).ToArray();
            var best = (from a in options[0] from b in options[1] from c in options[2] select Rate(new[] { a, b, c })).Min();

            var given = LineChoice.Choose(fits, tags, asked);
            for (int person = 0; person < 3; person++)
                Assert.Contains(given[person], options[person]);
            Assert.Equal(best, Rate(given));
        }
    }
}
