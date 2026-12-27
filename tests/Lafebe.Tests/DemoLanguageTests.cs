using System.Net;
using System.Text.RegularExpressions;
using Lafebe.Demo;
using Lafebe.Village;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.JSInterop;

namespace Lafebe.Tests;

/// <summary>The whole demo page in its two languages.</summary>
public class DemoLanguageTests
{
    private static readonly Wording Turkish = FixedWording.Turkish;
    private static readonly Wording English = FixedWording.English;

    // The page only tells the browser something after it was drawn, which does not happen here.
    private sealed class NoBrowser : IJSRuntime
    {
        public ValueTask<T> InvokeAsync<T>(string identifier, object?[]? args) => throw new NotSupportedException();
        public ValueTask<T> InvokeAsync<T>(string identifier, CancellationToken token, object?[]? args) => throw new NotSupportedException();
    }

    private static async Task<List<string>> Render(IEnumerable<StoryPlayer> states, Wording? words)
    {
        await using var services = new ServiceCollection().AddSingleton<IJSRuntime, NoBrowser>().BuildServiceProvider();
        await using var renderer = new HtmlRenderer(services, NullLoggerFactory.Instance);
        return await renderer.Dispatcher.InvokeAsync(async () =>
        {
            var pages = new List<string>();
            foreach (StoryPlayer player in states)
            {
                pages.Add((await renderer.RenderComponentAsync<App>(ParameterView.FromDictionary(
                    new Dictionary<string, object?> { ["Player"] = player, ["Words"] = words }))).ToHtmlString());
            }
            return pages;
        });
    }

    /// <summary>The page in every situation that has words of its own. The player is the same one, moved on each time.</summary>
    private static IEnumerable<StoryPlayer> States()
    {
        foreach (StoryKind kind in new[] { StoryKind.Slander, StoryKind.Secret })
        {
            var player = new StoryPlayer(kind);
            for (int day = 0; day <= VillageStory.Length; day++, player.NextDay())
            {
                // Nobody is asked on the first day.
                if (day > 0)
                    player.Ask(player.Questions[day % 2]);
                foreach (Villager person in VillageData.People)
                {
                    player.Select(person.Id);
                    yield return player;
                }
            }
        }

        // Whispers about everything to different people, some of them twice.
        foreach (string first in new[] { BreadStory.HalilSteals, BreadStory.DuranSteals, BreadStory.HalilIsHonest })
        {
            var player = new StoryPlayer(StoryKind.Whisper);
            foreach (string listener in new[]
                { VillageData.Nazli, VillageData.Nazli, VillageData.Zeynep, VillageData.Asiye, VillageData.Veli,
                  VillageData.Rustem, VillageData.Duran, VillageData.Cemal, VillageData.Hatice, VillageData.Idris })
            {
                player.Select(listener);
                player.Ask(player.Questions[player.Day % 2]);
                yield return player;
                player.Whisper(listener == VillageData.Veli ? BreadStory.DuranSteals : first);
                foreach (string followed in player.Claims)
                {
                    player.Follow(followed);
                    yield return player;
                }
                player.NextDay();
            }
            foreach (Villager person in VillageData.People)
            {
                player.Select(person.Id);
                yield return player;
            }
            player.GoTo(2);
            yield return player;
        }
    }

    private static string WithoutModelText(string page) => Regex.Replace(page, "<pre.*?</pre>", "", RegexOptions.Singleline);

    private static string ModelText(string page) => Regex.Match(page, "<pre.*?</pre>", RegexOptions.Singleline).Value;

    /// <summary>Everything that can be seen or read aloud, except the model text and the buttons for the languages.</summary>
    private static string Words(string page)
    {
        page = Regex.Replace(WithoutModelText(page), "<div class=\"languages\".*?</div>", "", RegexOptions.Singleline);
        IEnumerable<string> spoken = Regex.Matches(page, "(?:aria-label|title|alt|placeholder)=\"([^\"]*)\"").Select(match => match.Groups[1].Value);
        return WebUtility.HtmlDecode(Regex.Replace(page, "<[^>]*>", "\n") + "\n" + string.Join("\n", spoken));
    }

    private static HashSet<string> Vocabulary(IEnumerable<string> pages) =>
        pages.SelectMany(page => Regex.Matches(Words(page), @"\p{L}+(?:'\p{L}+)?").Select(match => match.Value)).ToHashSet();

    [Fact]
    public async Task No_English_word_is_left_on_the_Turkish_page()
    {
        HashSet<string> turkish = Vocabulary(await Render(States(), Turkish)), english = Vocabulary(await Render(States(), English));

        // Names that are spelled the same in both languages, and nothing else.
        Assert.Equal(new[] { "Asiye", "Cemal", "Duran", "Halil", "Hatice", "Lafebe", "Veli", "Zeynep" }, turkish.Intersect(english).Order());
        // There was enough to compare.
        Assert.True(turkish.Count > 100 && english.Count > 100, $"{turkish.Count} {english.Count}");
    }

    [Fact]
    public async Task No_id_gets_onto_the_Turkish_page()
    {
        List<string> pages = await Render(States(), Turkish);

        Assert.Empty(Vocabulary(pages).Intersect(VillageData.People.Select(person => person.Id).Append(VillageData.Player)));
        Assert.All(pages, page => Assert.DoesNotContain("_", Words(page)));
    }

    // More than the page happens to show: every question and every answer there is.
    [Fact]
    public void The_conversation_shares_no_word_between_the_languages_and_shows_no_id()
    {
        static HashSet<string> Said(Wording words) => (
            from person in VillageData.People
            from question in Enum.GetValues<Question>()
            from claimId in new[] { BreadStory.HalilSteals, BreadStory.HalilIsHonest, BreadStory.DuranSteals, SecretStory.AsiyeLeaves }
            from kind in Enum.GetValues<AnswerKind>()
            from text in words.Lines(new Answer(kind, claimId), person.Id).Append(words.Ask(question, person.Id))
                .Append(words.Reply(person.Id, question, new Answer(kind, claimId, BreadStory.HalilSteals)))
            from Match match in Regex.Matches(text, @"[\p{L}_]+(?:'\p{L}+)?")
            select match.Value).ToHashSet();

        HashSet<string> turkish = Said(Turkish), english = Said(English);

        // Names that are spelled the same in both languages.
        Assert.Equal(new[] { "Asiye", "Cemal", "Duran", "Halil", "Hatice", "Veli", "Zeynep" }, turkish.Intersect(english).Order());
        Assert.All(turkish.Concat(english), word => Assert.DoesNotContain("_", word));
        Assert.Empty(turkish.Concat(english).Intersect(VillageData.People.Select(person => person.Id)));
    }

    [Fact]
    public async Task The_answer_is_read_aloud_and_the_asked_question_is_marked()
    {
        var player = new StoryPlayer(StoryKind.Slander);
        player.Select(VillageData.Nazli);
        string before = WebUtility.HtmlDecode(Assert.Single(await Render(new[] { player }, English)));
        // The place for the answer is there before the answer, or a screen reader would not notice it.
        Assert.Matches("<div class=\"reply\" aria-live=\"polite\">\\s*</div>", before);

        player.Ask(Question.Bread);
        string after = WebUtility.HtmlDecode(Assert.Single(await Render(new[] { player }, English)));

        Assert.Matches("aria-live=\"polite\"><p><span>Nazli:</span> <q>Halil is the bread thief, they say. Don't take my word for it.</q></p>", after);
        Assert.Matches("aria-pressed=\"true\"[^>]*>Bread is missing. Who takes it\\?</button>", after);
        Assert.Matches("aria-pressed=\"false\"[^>]*>What do people say about Halil\\?</button>", after);
    }

    /// <summary>A model that always gives the same answer.</summary>
    private sealed class OneAnswer : IChatModel
    {
        private readonly Func<string, string> _answer;
        public OneAnswer(Func<string, string> answer) => _answer = answer;
        public Task<string> Complete(string instructions, string message, CancellationToken cancel) =>
            Task.FromResult(_answer(instructions));
    }

    private static async Task<string> RenderTalk(StoryPlayer player, FreeTalk talk, Wording words, bool settings = true)
    {
        await using var services = new ServiceCollection().BuildServiceProvider();
        await using var renderer = new HtmlRenderer(services, NullLoggerFactory.Instance);
        return await renderer.Dispatcher.InvokeAsync(async () => (await renderer.RenderComponentAsync<TalkPanel>(
            ParameterView.FromDictionary(new Dictionary<string, object?>
            {
                ["Talk"] = talk, ["Words"] = words, ["VillagerId"] = player.SelectedId, ["ShowSettings"] = settings
            }))).ToHtmlString());
    }

    [Fact]
    public async Task Talking_freely_has_its_own_words_in_every_language()
    {
        async Task<HashSet<string>> Said(Wording words)
        {
            var pages = new List<string>();
            foreach (StoryKind kind in new[] { StoryKind.Slander, StoryKind.Whisper })
            {
                var player = new StoryPlayer(kind);
                player.Select(VillageData.Zeynep);
                var talk = new FreeTalk(player);
                pages.Add(await RenderTalk(player, talk, words));
                talk.Connect(new OneAnswer(_ => "{\"act\":\"tell\",\"about\":\"A\"}"));
                await talk.Say("123", words);
                pages.Add(await RenderTalk(player, talk, words));
                talk.Confirm();
                pages.Add(await RenderTalk(player, talk, words));
                await talk.Say("123", words);
                pages.Add(await RenderTalk(player, talk, words));
                talk.Connect(new OneAnswer(_ => throw new ModelException(ModelTrouble.NoConnection)));
                await talk.Say("123", words);
                pages.Add(await RenderTalk(player, talk, words));
            }
            Assert.Contains(pages, page => WebUtility.HtmlDecode(page).Contains(words.Confirm));
            Assert.Contains(pages, page => WebUtility.HtmlDecode(page).Contains(words.Explain(NotTold.FixedStory)));
            Assert.Contains(pages, page => WebUtility.HtmlDecode(page).Contains(words.Explain(NotTold.NotNow)));
            pages.AddRange(Enum.GetValues<ModelTrouble>().Select(words.Explain));
            pages.AddRange(Enum.GetValues<ConnectionMistake>().Select(words.Explain));
            pages.AddRange(new[] { words.PreparedInstead, words.OpenTextTitle, words.OpenTextNote, words.Waiting(VillageData.Halil) });
            Assert.All(pages, page => Assert.DoesNotContain("_", Words(page)));
            return Vocabulary(pages);
        }

        // Besides names only the beginning of an address and a word that both languages have.
        Assert.Equal(new[] { "Halil", "Zeynep", "http", "https", "model" },
            (await Said(Turkish)).Intersect(await Said(English)).Order(StringComparer.Ordinal));
        foreach (Wording words in FixedWording.All)
        {
            Assert.Equal(Enum.GetValues<ModelTrouble>().Length, Enum.GetValues<ModelTrouble>().Select(words.Explain).Distinct().Count());
            Assert.Equal(Enum.GetValues<ConnectionMistake>().Length, Enum.GetValues<ConnectionMistake>().Select(words.Explain).Distinct().Count());
        }
    }

    [Fact]
    public async Task The_page_talks_to_no_model_until_one_is_connected()
    {
        var player = new StoryPlayer(StoryKind.Slander);
        string page = Assert.Single(await Render(new[] { player }, English));
        Assert.Contains(English.TalkNeedsModel, page);
        Assert.DoesNotContain("<input", page);
        Assert.DoesNotContain(English.OpenTextTitle, page);

        var talk = new FreeTalk(player);
        talk.Connect(new OneAnswer(_ => ""));
        string panel = await RenderTalk(player, talk, English, settings: false);
        Assert.Single(Regex.Matches(panel, "<input"));
        Assert.Contains("type=\"password\"", await RenderTalk(player, talk, English));
        // The place for the answer is there before the answer, or a screen reader would not notice it.
        Assert.Matches("<div class=\"exchange\" aria-live=\"polite\">\\s*</div>", panel);
    }

    // Written here by hand, apart from the page. Cemal takes -e although its last vowel is an a.
    [Fact]
    public async Task Every_name_has_the_right_ending()
    {
        var right = new HashSet<string>
        {
            "Halil'e", "Halil'in", "Zeynep'e", "Rüstem'e", "Nazlı'ya", "Cemal'e", "Duran'a", "Asiye'ye", "Asiye'nin",
            "İdris'e", "Veli'ye", "Hatice'ye"
        };
        var used = (await Render(States(), Turkish)).SelectMany(page => Regex.Matches(Words(page), @"\p{L}+['’]\p{L}*")
            .Select(match => match.Value)).ToHashSet();

        Assert.Equal(right.Order(StringComparer.Ordinal), used.Order(StringComparer.Ordinal));
    }

    [Theory]
    [InlineData(VillageData.Halil, "Halil", "Halil'e", "Halil'in")]
    [InlineData(VillageData.Zeynep, "Zeynep", "Zeynep'e", "Zeynep'in")]
    [InlineData(VillageData.Rustem, "Rüstem", "Rüstem'e", "Rüstem'in")]
    [InlineData(VillageData.Nazli, "Nazlı", "Nazlı'ya", "Nazlı'nın")]
    [InlineData(VillageData.Cemal, "Cemal", "Cemal'e", "Cemal'in")]
    [InlineData(VillageData.Duran, "Duran", "Duran'a", "Duran'ın")]
    [InlineData(VillageData.Asiye, "Asiye", "Asiye'ye", "Asiye'nin")]
    [InlineData(VillageData.Idris, "İdris", "İdris'e", "İdris'in")]
    [InlineData(VillageData.Veli, "Veli", "Veli'ye", "Veli'nin")]
    [InlineData(VillageData.Hatice, "Hatice", "Hatice'ye", "Hatice'nin")]
    [InlineData(VillageData.Player, "yabancı", "yabancıya", "yabancının")]
    public void Names_are_spelled_and_bent_as_in_Turkish(string id, string name, string to, string of)
    {
        var words = new TurkishWording();

        Assert.Equal((name, to, of), (words.Name(id), words.To(id), words.Of(id)));
    }

    [Theory]
    [InlineData("inanıyor", "İnanıyor")]
    [InlineData("ısrar ediyor", "Israr ediyor")]
    [InlineData("umursamıyor", "Umursamıyor")]
    [InlineData("çoban", "Çoban")]
    public void Turkish_capitals_keep_the_dot(string words, string expected)
    {
        Assert.Equal(expected, Turkish.Capital(words));
    }

    [Fact]
    public async Task The_model_text_is_the_same_English_in_both_languages()
    {
        List<string> turkish = await Render(States(), Turkish), english = await Render(States(), English);

        Assert.Equal(english.Select(ModelText), turkish.Select(ModelText));
        Assert.All(turkish, page =>
        {
            Assert.Contains("<pre lang=\"en\">You are ", page);
            Assert.Contains(Turkish.ModelTextNote!, WebUtility.HtmlDecode(page));
        });
        Assert.All(new[] { new StoryPlayer(StoryKind.Slander), new StoryPlayer(StoryKind.Secret) }, player =>
            Assert.Contains($"You are {player.Selected.Person.Name}.", player.Selected.Text));
    }

    [Fact]
    public async Task The_page_opens_in_Turkish()
    {
        var player = new StoryPlayer();

        Assert.Equal(await Render(new[] { player }, Wording.Turkish), await Render(new[] { player }, null));
        Assert.Equal("tr", Wording.All[0].Code);
    }

    [Fact]
    public async Task Showing_the_other_language_changes_nothing_in_the_story()
    {
        var player = new StoryPlayer(StoryKind.Whisper);
        player.Whisper(BreadStory.HalilSteals);
        player.NextDay();
        player.Select(VillageData.Zeynep);
        player.Whisper(BreadStory.DuranSteals);
        player.Follow(BreadStory.HalilIsHonest);

        string before = Assert.Single(await Render(new[] { player }, Turkish));
        string english = Assert.Single(await Render(new[] { player }, English));

        Assert.Equal(before, Assert.Single(await Render(new[] { player }, Turkish)));
        Assert.Contains("<h2>Day 1</h2>", english);
        Assert.Contains("<h2>1. g&#xFC;n</h2>", before);
        Assert.Equal((1, VillageData.Zeynep, BreadStory.HalilIsHonest), (player.Day, player.SelectedId, player.FollowedId));
    }

    // What happened, in Turkish
    [Theory]
    [InlineData(LieMotive.None, Stance.Believes, false, "Nazlı, Rüstem'e anlattı. Rüstem inandı.")]
    [InlineData(LieMotive.None, Stance.Undecided, false, "Nazlı, Rüstem'e anlattı. Rüstem emin olamadı.")]
    [InlineData(LieMotive.None, Stance.Disbelieves, false, "Nazlı, Rüstem'e anlattı. Rüstem inanmadı.")]
    [InlineData(LieMotive.None, Stance.Indifferent, false, "Nazlı, Rüstem'e anlattı. Rüstem umursamadı.")]
    [InlineData(LieMotive.Anger, Stance.Believes, false, "Nazlı, Rüstem'e yalan söyledi. Rüstem inandı.")]
    [InlineData(LieMotive.None, Stance.Believes, true, "Nazlı, Rüstem'e anlattı. Bu zaten Rüstem'in kendi sırrı.")]
    public void A_talk_is_told_in_plain_sentences(LieMotive motive, Stance reaction, bool isOwnSecret, string expected)
    {
        Assert.Equal(expected, Turkish.Describe(new Talk(
            VillageData.Nazli, VillageData.Rustem, BreadStory.HalilSteals, Bearing.Same, motive, reaction, IsOwnSecret: isOwnSecret)));
    }

    [Theory]
    [InlineData(BreadStory.HalilIsHonest, BreadStory.HalilSteals, "Halil'e hırsız diyorlar, yalan. Halil dürüst adamdır.")]
    [InlineData(BreadStory.HalilSteals, BreadStory.DuranSteals, "Duran'a hırsız diyorlar, yalan. Ambardaki ekmeği Halil çalıyor.")]
    [InlineData(BreadStory.HalilIsHonest, null, "Halil dürüst adamdır.")]
    public void A_defence_names_the_accusation(string claimId, string? deniedId, string expected)
    {
        Assert.Equal(expected, Turkish.Quote(claimId, deniedId));
    }

    [Theory]
    [InlineData(LieMotive.HideGuilt)]
    [InlineData(LieMotive.SavePride)]
    [InlineData(LieMotive.Anger)]
    public void Every_lie_has_its_own_reason_in_Turkish(LieMotive motive)
    {
        string Reason(LieMotive why) => Turkish.Explain(new VillagerSnapshot(VillageData.People[0], Stance.Disbelieves, true,
            Array.Empty<string>(), SpeechKind.Lie, BreadStory.HalilSteals, null, why, false, ""));

        Assert.StartsWith("Yalan. ", Reason(motive));
        Assert.Single(Enum.GetValues<LieMotive>().Where(other => other != LieMotive.None), other => Reason(other) == Reason(motive));
    }

    [Fact]
    public void Every_claim_has_a_sentence_in_every_language()
    {
        foreach (Wording words in FixedWording.All)
        {
            var sentences = new WhisperStory().Claims.Concat(new SecretStory().Claims).Select(words.Sentence).ToList();
            Assert.Equal(sentences.Count, sentences.Distinct().Count());
        }
    }

    [Theory]
    [InlineData(Stance.Disbelieves, SpeechKind.CounterClaim, "Söylentiye karşı çıkar.")]
    [InlineData(Stance.Believes, SpeechKind.Claim, "Duyduğunu anlatır.")]
    [InlineData(Stance.Undecided, SpeechKind.Claim, "Emin değil ama yine de anlatır.")]
    [InlineData(Stance.Undecided, SpeechKind.Silence, "Bildiğini anlatmaz.")]
    [InlineData(Stance.Unaware, SpeechKind.Silence, "Hiçbir şey. Kimse ona bundan söz etmedi.")]
    public void Turkish_explains_every_honest_answer(Stance stance, SpeechKind speech, string explanation)
    {
        Assert.Equal(explanation, Turkish.Explain(new VillagerSnapshot(VillageData.People[0], stance, stance != Stance.Unaware,
            Array.Empty<string>(), speech, null, null, LieMotive.None, false, "")));
    }

    [Fact]
    public void Turkish_says_that_the_proof_came_after_the_conversations()
    {
        var player = new StoryPlayer(StoryKind.Slander);
        for (int day = 0; day < SlanderStory.ProofDay; day++)
            player.NextDay();
        Assert.Equal("Günün sonunda Rüstem kendi gözüyle gördü:", Turkish.Describe(Assert.Single(player.Today.Proofs)));
    }
}
