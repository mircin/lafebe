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

/// <summary>The village of a thousand people in the demo.</summary>
public class BigVillageTests
{
    private static readonly BigVillage Village = new();
    private static readonly Wording Turkish = FixedWording.Turkish;
    private static readonly Wording English = FixedWording.English;

    private static string Look(BigVillage village) => string.Join("\n",
        village.People.Select(one => $"{village.NameOf(one.Index)} {one.Age} {one.IsWoman} {one.Importance} {one.Traits.Skepticism} {one.Traits.Honesty} {village.X[one.Index]:R} {village.Y[one.Index]:R}")
            .Concat(village.Ties.Select(tie => tie.ToString())).Concat(village.Feelings.Select(feeling => feeling.ToString())));

    private static BigPlayer Played(int days, BigPlayer? player = null)
    {
        player ??= new BigPlayer(Village);
        while (player.Day < days)
            player.NextDay();
        return player;
    }

    // The village
    [Fact]
    public void The_same_number_makes_the_same_village_and_the_same_story()
    {
        Assert.Equal(Look(Village), Look(new BigVillage()));
        Assert.NotEqual(Look(Village), Look(new BigVillage(8)));
        BigPlayer one = Played(BigPlayer.Length), other = Played(BigPlayer.Length, new BigPlayer(new BigVillage()));
        for (int day = 0; day <= BigPlayer.Length; day++)
        {
            one.GoTo(day);
            other.GoTo(day);
            Assert.Equal(one.Today.Stances, other.Today.Stances);
            Assert.Equal(one.Today.News, other.Today.News);
        }
    }

    // These numbers were measured before there was a page and before rumors got old: a thousand people, a neighbour tells
    // the first one.
    [Theory]
    [InlineData(0, 906)]
    [InlineData(40, 769)]
    [InlineData(75, 301)]
    public void It_is_the_village_that_was_tried_out_first(int exaggeration, int believers)
    {
        Assert.Equal(3614, Village.Ties.Count);
        KnowledgeWorld world = Village.NewWorld(new EngineSettings { EagernessDays = 0, EagernessDropPerTeller = 0 });
        world.AddClaim("claim", "topic", Village.People[BigVillage.Headman].Id, Tone.Bad, exaggeration);
        foreach (BigVillager person in Village.People)
            world.SetImportance(person.Id, "topic", person.Importance);
        world.Tell(Village.People[13].Id, Village.People[12].Id, "claim", 0);
        for (int day = 1; day <= 40; day++)
            world.AdvanceDay(day);
        Assert.Equal(believers, Village.People.Count(person => world.GetBelief(person.Id, "claim").Stance == Stance.Believes));
    }

    [Theory]
    [InlineData(7)]
    [InlineData(8)]
    [InlineData(1234)]
    public void Everybody_has_a_name_of_their_own_and_a_family_that_makes_sense(int seed)
    {
        var village = new BigVillage(seed);
        Assert.Equal(1000, village.People.Count);
        Assert.Equal(1000, village.People.Select(person => village.NameOf(person.Index)).Distinct().Count());
        Assert.Equal(250, village.People.Select(person => village.HouseholdOf(person.Index)).Distinct().Count());
        Assert.InRange(village.People.Count(person => person.IsWoman), 400, 600);
        Assert.InRange(village.People[BigVillage.Headman].Age, 30, 80);

        foreach (BigVillager person in village.People)
        {
            Assert.InRange(person.Age, 14, 90);
            var family = village.FamilyOf(person.Index);
            Assert.Equal(3, family.Count);
            Assert.True(family.Count(one => one.Kin == Kin.Spouse) <= 1);
            foreach (var (other, kin) in family)
            {
                BigVillager one = village.People[other];
                Kin back = village.FamilyOf(other).Single(two => two.Person == person.Index).Kin;
                switch (kin)
                {
                    case Kin.Spouse:
                        Assert.Equal((Kin.Spouse, !person.IsWoman), (back, one.IsWoman));
                        Assert.InRange(Math.Min(one.Age, person.Age), 18, 90);
                        break;
                    case Kin.Parent:
                        Assert.Equal(Kin.Child, back);
                        Assert.InRange(one.Age - person.Age, 17, 45);
                        break;
                    case Kin.Grandparent:
                        Assert.Equal(Kin.Grandchild, back);
                        Assert.True(one.Age - person.Age >= 35);
                        break;
                    case Kin.Sibling:
                        Assert.Equal(Kin.Sibling, back);
                        break;
                    case Kin.ParentInLaw:
                        Assert.Equal(Kin.ChildInLaw, back);
                        break;
                }
            }
        }
    }

    [Fact]
    public void People_are_found_by_the_beginnings_of_their_names()
    {
        BigVillager person = Village.People[12];
        string name = Village.NameOf(12);
        Assert.Equal(12, Assert.Single(Village.Find(name)));
        Assert.Equal(12, Assert.Single(Village.Find(name.ToUpperInvariant() + " ")));
        Assert.Contains(12, Village.Find(person.FirstName[..3]));
        Assert.Contains(BigVillage.Headman, Village.Find("muhtar"));
        Assert.Contains(BigVillage.Headman, Village.Find("Headman"));
        Assert.Contains(Village.Find("sukru"), one => Village.People[one].FirstName == "Şükrü");
        Assert.All(new[] { "", "  ", "-", "qqq" }, words => Assert.Empty(Village.Find(words)));
    }

    // The days
    [Fact]
    public async Task Going_back_shows_the_days_as_they_were()
    {
        var player = new BigPlayer(Village);
        var days = new List<(string, int, int, FirstHearing?)>();
        (string, int, int, FirstHearing?) See() => (player.Today.Stances, player.Count(Stance.Believes), player.BelieversAround(300), player.HeardBy(300));
        days.Add(See());
        while (player.Day < BigPlayer.Length)
        {
            player.NextDay();
            days.Add(See());
        }
        for (int day = BigPlayer.Length; day >= 0; day--)
        {
            Assert.True(player.GoTo(day).IsCompleted);
            Assert.Equal(days[day], See());
        }
        // Forward again, the kept days are shown and not played anew.
        player.NextDay();
        Assert.Equal(days[1], See());
        Assert.Equal(BigPlayer.Length, player.LastPlayedDay);
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => player.GoTo(BigPlayer.Length + 1));
    }

    [Fact]
    public void Everybody_heard_it_from_somebody_they_know_who_had_heard_it_before()
    {
        BigPlayer player = Played(BigPlayer.Length);
        Assert.Equal(new FirstHearing(0, null), player.HeardBy(player.Listener));
        int heard = 0;
        foreach (BigVillager person in Village.People.Where(person => person.Index != player.Listener))
        {
            if (player.HeardBy(person.Index) is not FirstHearing first)
            {
                Assert.Equal(Stance.Unaware, player.Today.Of(person.Index));
                continue;
            }
            heard++;
            int from = Assert.IsType<int>(first.From);
            Assert.Contains(from, Village.Acquaintances(person.Index));
            Assert.True(player.HeardBy(from)!.Value.Day < first.Day);
            player.GoTo(first.Day - 1);
            Assert.Null(player.HeardBy(person.Index));
            Assert.Equal(Stance.Unaware, player.Today.Of(person.Index));
            player.GoTo(first.Day);
            Assert.NotEqual(Stance.Unaware, player.Today.Of(person.Index));
            Assert.Contains(new BigTie(from, person.Index), player.Today.News);
            player.GoTo(BigPlayer.Length);
        }
        Assert.True(heard > 800);
    }

    // Whoever is accused
    [Theory]
    [InlineData(RumorLevel.Ordinary, 700, 0, 225, 18)]
    [InlineData(RumorLevel.Surprising, 610, 171, 189, 18)]
    [InlineData(RumorLevel.Unbelievable, 173, 773, 21, 18)]
    public void The_headman_defends_themselves_and_these_are_the_numbers(RumorLevel level, int believes, int disbelieves, int undecided, int indifferent)
    {
        var player = new BigPlayer(Village);
        player.Start(BigRumor.OfReady(level));
        Played(BigPlayer.Length, player);
        Assert.Equal((believes, disbelieves, undecided, indifferent),
            (player.Count(Stance.Believes), player.Count(Stance.Disbelieves), player.Count(Stance.Undecided), player.Count(Stance.Indifferent)));
    }

    [Fact]
    public void Nobody_can_defend_themselves_before_they_have_heard_it()
    {
        var player = new BigPlayer(Village);
        int defended = 0;
        foreach (int subject in Enumerable.Range(0, BigVillage.Size).OrderByDescending(person => Village.Acquaintances(person).Count).Take(5).Append(BigVillage.Headman))
        {
            player.Start(new BigRumor(null, "Bir laf", subject, Tone.Bad, 40));
            Assert.False(player.Today.Defends);
            while (player.Day < 25)
            {
                player.NextDay();
                FirstHearing? heard = player.HeardBy(subject);
                Assert.Equal(heard != null, player.Today.Defends);
                // On the very day they have told nobody yet.
                if (heard == null || heard.Value.Day == player.Day)
                    Assert.Equal(0, player.DenialReached);
            }
            Assert.False(player.HeardBy(subject)!.Value.AsLie);
            defended += player.DenialReached > 0 ? 1 : 0;

            foreach (int person in Enumerable.Range(0, BigVillage.Size))
            {
                // What the accused say about it themselves is only that it is a lie.
                if (player.HeardBy(person) is { } first && first.From == subject)
                    Assert.True(first.AsLie);
                if (player.DenialHeardBy(person) is not FirstHearing denial)
                    continue;
                int from = Assert.IsType<int>(denial.From);
                Assert.Contains(from, Village.Acquaintances(person));
                Assert.True((from == subject ? player.HeardBy(from) : player.DenialHeardBy(from))!.Value.Day < denial.Day);
                Assert.True(player.HeardBy(person)!.Value.Day <= denial.Day);
            }
        }
        Assert.True(defended >= 4, defended.ToString());
    }

    [Fact]
    public void Going_back_takes_the_denial_back_too()
    {
        var player = new BigPlayer(Village);
        player.Start(BigRumor.OfReady(RumorLevel.Unbelievable));
        Played(BigPlayer.Length, player);
        int reached = player.DenialReached, day = player.HeardBy(BigVillage.Headman)!.Value.Day;
        Assert.True(reached > 0);
        player.GoTo(day);
        Assert.Equal((true, 0), (player.Today.Defends, player.DenialReached));
        player.GoTo(day - 1);
        Assert.Equal((false, 0), (player.Today.Defends, player.DenialReached));
        player.GoTo(BigPlayer.Length);
        Assert.Equal(reached, player.DenialReached);
    }

    [Fact]
    public async Task Nobody_answers_praise()
    {
        var player = new BigPlayer(Village);
        player.Start(new BigRumor(null, "Bir laf", BigVillage.Headman, Tone.Good, 0));
        Played(BigPlayer.Length, player);
        Assert.Equal((false, 0), (player.Today.Defends, player.DenialReached));
        string page = await Render(player, Turkish);
        Assert.Contains(BigWording.Turkish.IsSubject, page);
        Assert.DoesNotContain(BigWording.Turkish.CannotDefend, page);
        Assert.DoesNotContain("“yalan”", page);
    }

    [Fact]
    public async Task The_page_shows_why_people_stop_believing()
    {
        var player = new BigPlayer(Village);
        player.Start(BigRumor.OfReady(RumorLevel.Unbelievable));
        foreach (Wording words in FixedWording.All)
        {
            BigWording big = BigWording.Of(words);
            await player.GoTo(0);
            player.Select(BigVillage.Headman);
            string page = await Render(player, words);
            Assert.Contains(big.CannotDefend, page);
            Assert.Contains(big.HasNotHeardOfIt, page);

            Played(30, player);
            page = await Render(player, words);
            Assert.Contains(big.DenialReached(player.DenialReached), page);
            Assert.Contains(words.Deny(big.Ready(RumorLevel.Unbelievable)), page);
            Assert.DoesNotContain(big.HasNotHeardOfIt, page);

            int person = Village.People.First(one => player.HeardBy(one.Index) is { AsLie: false } && one.Index != BigVillage.Headman
                && player.DenialHeardBy(one.Index) != null).Index;
            FirstHearing denial = player.DenialHeardBy(person)!.Value;
            player.Select(person);
            page = await Render(player, words);
            string row = page[page.IndexOf(big.DeniedBy)..];
            row = row[..row.IndexOf("</dd>")];
            Assert.Contains(Village.NameOf(denial.From!.Value), row);
            Assert.Contains(big.On(denial.Day), row);
        }
    }

    // Dying out
    [Fact]
    public async Task A_rumor_that_nobody_brings_up_any_more_has_died_out()
    {
        var player = new BigPlayer(Village);
        player.Start(BigRumor.OfReady(RumorLevel.Surprising));
        Played(BigPlayer.Length, player);
        int days = Assert.IsType<int>(player.FadedFor);
        int last = BigPlayer.Length - days;
        for (int day = 0; day <= BigPlayer.Length; day++)
        {
            await player.GoTo(day);
            bool hasNews = player.Today.News.Count > 0;
            Assert.Equal((day == last, true), (hasNews && day >= last, !hasNews || day <= last));
            if (player.FadedFor is not int since)
                continue;
            Assert.Equal(day - last, since);
            Assert.InRange(since, 1, BigPlayer.Length);
        }

        foreach (Wording words in FixedWording.All)
        {
            string line = $">{BigWording.Of(words).Faded(days, spread: true)}</p>";
            await player.GoTo(BigPlayer.Length);
            Assert.Contains(line, await Render(player, words));
            Assert.Contains(days.ToString(), line);
            await player.GoTo(last);
            Assert.DoesNotContain("class=\"heard faded\"", await Render(player, words));
        }
    }

    [Fact]
    public void Once_a_rumor_has_died_out_nobody_new_hears_it()
    {
        var player = new BigPlayer(Village);
        // Quiet people take many days to tell everybody they know that it is a lie, and whoever hears that may pass it on.
        int[] quiet = Enumerable.Range(0, BigVillage.Size).Where(person => Village.People[person].Traits.Talkativeness > 0)
            .OrderBy(person => Village.People[person].Traits.Talkativeness).Take(36).ToArray();
        int died = 0;
        foreach (int subject in quiet)
        {
            player.Start(new BigRumor(null, "Bir laf", subject, Tone.Bad, subject % 3 * 35));
            bool hasDied = false;
            while (player.Day < BigPlayer.Length)
            {
                int reached = player.DenialReached;
                player.NextDay();
                if (hasDied)
                    Assert.Equal((0, reached, true), (player.Today.News.Count, player.DenialReached, player.FadedFor > 1));
                hasDied |= player.FadedFor != null;
            }
            died += hasDied ? 1 : 0;
        }
        Assert.True(died > 2, $"{died}");
    }

    [Fact]
    public async Task A_rumor_can_die_before_it_has_spread()
    {
        var player = new BigPlayer(Village);
        bool HasNews(int listener)
        {
            player.Start(BigRumor.OfReady(RumorLevel.Ordinary), listener);
            Played(10, player);
            return Enumerable.Range(0, 11).Any(day => { player.GoTo(day); return player.Today.News.Count > 0; });
        }
        Assert.Contains(Enumerable.Range(0, 30), listener => !HasNews(listener));

        Assert.Equal((10, 10), (player.Day, player.FadedFor));
        foreach (Wording words in FixedWording.All)
            Assert.Contains($">{BigWording.Of(words).Faded(10, spread: false)}</p>", await Render(player, words));
        // Not while the first to hear it might still tell somebody.
        await player.GoTo(0);
        Assert.Null(player.FadedFor);
        Assert.Equal("The rumor has died out, nobody new has heard it for a day", BigWording.English.Faded(1, spread: true));
    }

    [Fact]
    public void The_harder_a_ready_rumor_is_to_believe_the_fewer_believe_it()
    {
        var player = new BigPlayer(Village);
        var believers = new List<int>();
        foreach (RumorLevel level in Enum.GetValues<RumorLevel>())
        {
            player.Start(BigRumor.OfReady(level));
            Assert.Equal((0, BigVillage.Headman), (player.Day, player.Rumor.Subject));
            Played(BigPlayer.Length, player);
            believers.Add(player.Count(Stance.Believes));
            Assert.Equal(BigVillage.Size - 1, Wording.Stances.Sum(player.Count));
        }
        Assert.True(believers[0] > believers[1] && believers[1] > believers[2] && believers[2] > 0, string.Join(" ", believers));
    }

    // A rumor of the visitor's own
    [Fact]
    public void The_visitor_can_let_something_of_their_own_loose_about_anybody()
    {
        BigPlayer player = Played(5);
        player.Select(500);
        player.ToggleCard();
        Assert.False(player.Tell());
        player.Card!.Text = "Halil define bulmuş diyorlar";
        Assert.Equal(RumorMistake.NoTone, player.Card.Mistake);
        Assert.False(player.Tell());
        (player.Card.Tone, player.Card.Level) = (Tone.Good, RumorLevel.Surprising);
        // The name in the text does not change whom it is about.
        player.Card.SuggestAbout();
        Assert.True(player.Tell());

        // "They say" is taken off here too.
        Assert.Equal(new BigRumor(null, "Halil define bulmuş", 500, Tone.Good, 40), player.Rumor);
        Assert.Equal((0, 0), (player.Day, player.LastPlayedDay));
        Assert.Null(player.Card);
        Played(BigPlayer.Length, player);
        Assert.True(player.Count(Stance.Unaware) < 100);
    }

    [Fact]
    public void Nobody_is_the_first_to_be_told_about_themselves()
    {
        var player = new BigPlayer(Village);
        Assert.Throws<ArgumentException>(() => player.Start(player.Rumor, player.Rumor.Subject));
        int usual = player.Listener;
        BigRumor About(int person) => new(null, "Bir laf", person, Tone.Bad, 0);
        player.Start(About(usual));
        Assert.NotEqual(usual, player.Listener);
        player.Start(About(3), listener: 77);
        player.Start(About(4));
        Assert.Equal(77, player.Listener);
        player.Start(About(77));
        Assert.NotEqual(77, player.Listener);
    }

    [Fact]
    public void A_card_belongs_to_the_person_it_was_opened_for()
    {
        var player = new BigPlayer(Village);
        player.Select(20);
        player.ToggleCard();
        player.Select(20);
        Assert.NotNull(player.Card);
        player.Select(21);
        Assert.Null(player.Card);
    }

    // Playing
    [Fact]
    public async Task Playing_passes_every_day_and_can_be_stopped()
    {
        var player = new BigPlayer(Village);
        var seen = new List<int>();
        await player.Play(TimeSpan.Zero, () => seen.Add(player.Day));
        Assert.Equal(Enumerable.Range(0, BigPlayer.Length + 1), seen);
        Assert.False(player.IsPlaying);

        // At the end it starts from the first day.
        Task playing = player.Play(TimeSpan.FromMinutes(1));
        Assert.Equal((0, true), (player.Day, player.IsPlaying));
        player.Stop();
        await playing;
        Assert.Equal((0, false), (player.Day, player.IsPlaying));
    }

    [Theory]
    [InlineData("rumor")]
    [InlineData("day")]
    [InlineData("again")]
    public async Task Something_else_ends_the_playing(string what)
    {
        var player = new BigPlayer(Village);
        int changes = 0;
        Task playing = player.Play(TimeSpan.FromMinutes(1), () => changes++);
        Task next = Task.CompletedTask;
        switch (what)
        {
            case "rumor": player.Start(BigRumor.OfReady(RumorLevel.Unbelievable)); break;
            case "day": next = player.GoTo(3); break;
            default: next = player.Play(TimeSpan.Zero); break;
        }
        await playing;
        await next;
        Assert.Equal(1, changes);
        Assert.False(player.IsPlaying);
        Assert.Equal(what == "rumor" ? 0 : what == "day" ? 3 : BigPlayer.Length, player.Day);
    }

    [Fact]
    public async Task Leaving_the_page_of_the_village_stops_it()
    {
        var player = new BigPlayer(Village);
        Task playing;
        await using (var services = Services())
        {
            await using var renderer = new HtmlRenderer(services, NullLoggerFactory.Instance);
            await renderer.Dispatcher.InvokeAsync(() => renderer.RenderComponentAsync<BigVillageView>(
                ParameterView.FromDictionary(new Dictionary<string, object?> { ["Player"] = player, ["Words"] = Turkish })));
            playing = player.Play(TimeSpan.FromMinutes(1));
            Assert.True(player.IsPlaying);
        }
        await playing;
        Assert.False(player.IsPlaying);
    }

    // The page
    private sealed class NoBrowser : IJSRuntime
    {
        public ValueTask<T> InvokeAsync<T>(string identifier, object?[]? args) => default;
        public ValueTask<T> InvokeAsync<T>(string identifier, CancellationToken cancel, object?[]? args) => default;
    }

    private static ServiceProvider Services() => new ServiceCollection().AddSingleton<IJSRuntime, NoBrowser>().BuildServiceProvider();

    private static async Task<string> Render(BigPlayer? player, Wording words)
    {
        await using ServiceProvider services = Services();
        await using var renderer = new HtmlRenderer(services, NullLoggerFactory.Instance);
        return WebUtility.HtmlDecode(await renderer.Dispatcher.InvokeAsync(async () => (await renderer.RenderComponentAsync<App>(
            ParameterView.FromDictionary(new Dictionary<string, object?> { ["BigVillage"] = player, ["Words"] = words }))).ToHtmlString()));
    }

    [Fact]
    public async Task The_fourth_button_leads_to_it_and_nothing_there_talks_to_a_model()
    {
        string story = await Render(null, Turkish);
        Assert.Matches("aria-pressed=\"false\"[^>]*>Büyük köy</button>\\s*</nav>", story);
        Assert.DoesNotContain("<canvas", story);

        string page = await Render(Played(12), Turkish);
        Assert.Matches("aria-pressed=\"true\"[^>]*>Büyük köy</button>", page);
        Assert.Single(Regex.Matches(page, "<nav.*?</nav>", RegexOptions.Singleline).SelectMany(nav => Regex.Matches(nav.Value, "aria-pressed=\"true\"")));
        Assert.Contains("<canvas", page);
        Assert.DoesNotContain(Turkish.TalkNeedsModel, page);
        Assert.DoesNotContain("<pre", page);
    }

    [Fact]
    public async Task Everything_on_the_map_is_there_in_words()
    {
        BigPlayer player = Played(12);
        int person = player.Today.News[0].Second;
        player.Select(person);
        BigVillager one = Village.People[person];
        foreach (Wording words in FixedWording.All)
        {
            BigWording big = BigWording.Of(words);
            string page = await Render(player, words);
            foreach (Stance stance in Wording.Stances)
                Assert.Matches($"{words.Label(stance)} <strong>{player.Count(stance)}</strong>", page);
            Assert.Contains(Village.NameOf(person), page);
            Assert.Contains(Village.NameOf(player.Today.News[0].First), page);
            Assert.Contains(big.On(12), page);
            Assert.Contains(big.About(one.IsWoman, one.Age, one.Neighbourhood + 1), page);
            Assert.Contains(big.Believing(player.BelieversAround(person), Village.Acquaintances(person).Count), page);
            Assert.All(VillagerTags.TemperOf(one.Traits), tag => Assert.Contains(big.TemperOf(tag), page));
            Assert.All(Village.FamilyOf(person), member => Assert.Contains(big.KinOf(member.Kin, Village.People[member.Person].IsWoman), page));
        }
    }

    [Fact]
    public async Task The_card_says_whom_it_is_about_and_asks_nobody_to_choose()
    {
        var player = new BigPlayer(Village);
        player.Select(500);
        player.ToggleCard();
        string page = await Render(player, English);
        Assert.Contains(BigWording.English.CardTitle(Village.People[500].FirstName), page);
        Assert.DoesNotContain(English.CardAbout, page);
        Assert.DoesNotContain(English.ConfirmNote, page);
        Assert.Contains(English.CardTone, page);
    }

    [Fact]
    public void Each_language_has_its_own_words_for_it()
    {
        static IEnumerable<string> All(BigWording words) => typeof(BigWording).GetProperties().Where(one => one.PropertyType == typeof(string))
            .Select(one => (string)one.GetValue(words)!).Concat(Enum.GetValues<RumorLevel>().Select(words.Ready));
        Assert.Empty(All(BigWording.Turkish).Intersect(All(BigWording.English)));
        foreach (BigWording words in new[] { BigWording.Turkish, BigWording.English })
            Assert.All(Enum.GetValues<Kin>(), kin => Assert.NotEqual("", words.KinOf(kin, true)));
        Assert.Equal("ninesi", BigWording.Turkish.KinOf(Kin.Grandparent, true));
        Assert.Equal("son-in-law", BigWording.English.KinOf(Kin.ChildInLaw, false));
    }
}
