using Lafebe.Demo;
using Lafebe.Village;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

namespace Lafebe.Tests;

/// <summary>What the demo page shows, without the page itself.</summary>
public class DemoTests
{
    private static readonly Wording English = FixedWording.English;

    private static StoryPlayer Played(StoryKind kind, int days, int run = StoryPlayer.FirstRun)
    {
        var player = new StoryPlayer(kind, run);
        for (int i = 0; i < days; i++)
            player.NextDay();
        return player;
    }

    private static string Describe(DaySnapshot day) => string.Join("\n",
        day.Talks.Select(talk => talk.ToString()).Concat(day.Proofs.Select(proof => proof.ToString()))
            .Concat(day.Villagers.Select(villager => $"{villager.Rumor} {villager.SaysId} {villager.Text}")));

    // Days
    [Fact]
    public void The_story_ends_on_day_10()
    {
        var player = Played(StoryKind.Slander, 9);
        Assert.False(player.IsOver);

        player.NextDay();
        Assert.True(player.IsOver);

        player.NextDay();
        Assert.Equal((10, 10), (player.Day, player.LastPlayedDay));
    }

    [Fact]
    public void Old_days_stay_as_they_were_and_can_be_played_on_from()
    {
        var player = Played(StoryKind.Slander, 2);
        string second = Describe(player.Today);
        player.NextDay();
        string third = Describe(player.Today);

        player.GoTo(2);
        Assert.Equal(2, player.Day);
        Assert.Equal(second, Describe(player.Today));

        player.NextDay();
        Assert.Equal((3, 3), (player.Day, player.LastPlayedDay));
        Assert.Equal(third, Describe(player.Today));
        Assert.Throws<ArgumentOutOfRangeException>(() => player.GoTo(4));
        Assert.Throws<ArgumentOutOfRangeException>(() => player.GoTo(-1));
    }

    [Fact]
    public void Restart_plays_the_same_run_and_new_run_another_one()
    {
        var player = Played(StoryKind.Slander, 3);
        string first = Describe(player.Today);

        player.Restart();
        Assert.Equal((0, 0), (player.Day, player.LastPlayedDay));
        for (int i = 0; i < 3; i++)
            player.NextDay();
        Assert.Equal(first, Describe(player.Today));

        player.NewRun();
        Assert.Equal(0, player.Day);
        for (int i = 0; i < 3; i++)
            player.NextDay();
        Assert.NotEqual(first, Describe(player.Today));
    }

    [Fact]
    public void Choosing_a_story_starts_it()
    {
        var player = Played(StoryKind.Slander, 3);
        string slander = player.Today.RumorId;

        player.Choose(StoryKind.Secret);

        Assert.Equal((StoryKind.Secret, 0, 0), (player.Kind, player.Day, player.LastPlayedDay));
        Assert.NotEqual(slander, player.Today.RumorId);
    }

    [Fact]
    public void The_chosen_villager_stays_chosen_while_days_pass()
    {
        var player = Played(StoryKind.Slander, 0);
        player.Select(VillageData.Idris);
        player.NextDay();
        player.Restart();

        Assert.Equal(VillageData.Idris, player.Selected.Person.Id);
        Assert.Throws<InvalidOperationException>(() => player.Select("nobody"));
        Assert.Equal(VillageData.Idris, player.SelectedId);
    }

    [Fact]
    public void Choosing_the_story_that_is_already_shown_changes_nothing()
    {
        var player = Played(StoryKind.Slander, 3);
        player.Select(VillageData.Idris);
        player.GoTo(2);

        player.Choose(StoryKind.Slander);

        Assert.Equal((2, 3, VillageData.Idris), (player.Day, player.LastPlayedDay, player.SelectedId));
    }

    [Fact]
    public void The_story_is_not_over_while_an_old_day_is_shown()
    {
        var player = Played(StoryKind.Slander, 10);
        player.GoTo(4);
        Assert.False(player.IsOver);

        player.NextDay();
        Assert.Equal(5, player.Day);
    }

    // What is shown is what the engine says
    [Theory]
    [InlineData(StoryKind.Slander)]
    [InlineData(StoryKind.Secret)]
    public void Every_day_shows_exactly_what_the_engine_says(StoryKind kind)
    {
        for (int run = 1; run <= 20; run++)
        {
            VillageStory story = kind == StoryKind.Slander ? new SlanderStory(run) : new SecretStory(run);
            var player = new StoryPlayer(kind, run);
            for (int day = 1; day <= VillageStory.Length; day++)
            {
                var tellings = story.AdvanceDay();
                player.NextDay();

                Assert.Equal(
                    tellings.Select(t => (t.SpeakerId, t.ListenerId, story.SentenceOf(t.ClaimId), t.ClaimId == story.Rumor ? Bearing.Same : Bearing.Against, t.Motive, t.Reaction.Stance,
                        t.DeniedClaimId == null ? null : story.SentenceOf(t.DeniedClaimId))),
                    player.Today.Talks.Select(t => (t.SpeakerId, t.ListenerId, English.Sentence(t.ClaimId), t.Bearing, t.Motive, t.Reaction,
                        t.DeniedId == null ? null : English.Sentence(t.DeniedId))));
                foreach (Villager person in VillageData.People)
                {
                    VillagerSnapshot shown = player.Today.Of(person.Id);
                    Speech speech = story.World.WhatWouldSay(person.Id, story.Rumor);
                    Assert.Equal(story.World.GetBelief(person.Id, story.Rumor).Stance, shown.Rumor);
                    Assert.Equal(speech.Kind == SpeechKind.Lie, shown.WouldLie);
                    Assert.Equal(speech.Motive, shown.Motive);
                    Assert.Equal(speech.ClaimId, shown.SaysId);
                    Assert.Equal(speech.DeniedClaimId, shown.DeniesId);
                    Assert.Equal(story.World.GetKnown(person.Id).Where(b => b.Stance == Stance.Believes)
                        .Select(b => b.ClaimId), shown.Beliefs);
                    Assert.Equal(story.World.DescribeCharacter(person.Id), shown.Text);
                }
            }
        }
    }

    [Fact]
    public void The_start_shows_who_was_told_before_the_first_day()
    {
        static IEnumerable<string> Start(StoryKind kind) =>
            new StoryPlayer(kind).Today.Talks.Select(talk => $"{talk.SpeakerId} {talk.ListenerId} {talk.Bearing}");

        Assert.Equal(new[] { "player nazli Same" }, Start(StoryKind.Slander));
        Assert.Equal(new[] { "player nazli Same", "asiye hatice Same" }, Start(StoryKind.Secret));
    }

    [Fact]
    public void Rustem_sees_the_proof_on_day_5_and_nobody_else_does()
    {
        var player = Played(StoryKind.Slander, 10);

        Assert.Equal(new[] { SlanderStory.ProofDay }, player.ProofDays);
        player.GoTo(SlanderStory.ProofDay);
        Proof proof = Assert.Single(player.Today.Proofs);
        Assert.Equal((VillageData.Rustem, "Duran is stealing the bread from the village storehouse."),
            (proof.VillagerId, English.Sentence(proof.ClaimId)));
        Assert.Empty(Played(StoryKind.Secret, 10).ProofDays);
    }

    [Fact]
    public void The_first_run_shows_the_point_of_the_story()
    {
        var player = Played(StoryKind.Slander, SlanderStory.ProofDay - 1);
        Assert.Equal((VillageData.Rustem, Stance.Believes), (player.SelectedId, player.Selected.Rumor));

        player.NextDay();
        Assert.True(player.Selected.WouldLie);
        Assert.DoesNotContain(player.Selected.SaysId, player.Selected.Beliefs);

        player.NextDay();
        Assert.Contains(player.Today.Talks, talk => talk.SpeakerId == VillageData.Rustem && talk.Motive != LieMotive.None);
    }

    // Whispering
    private static StoryPlayer Whispered(string villagerId, string claimId, int days = 0, int run = StoryPlayer.FirstRun)
    {
        var player = new StoryPlayer(StoryKind.Whisper, run);
        player.Select(villagerId);
        player.Whisper(claimId);
        for (int i = 0; i < days; i++)
            player.NextDay();
        return player;
    }

    [Fact]
    public void Nothing_happens_in_the_village_until_the_visitor_whispers()
    {
        var player = Played(StoryKind.Whisper, 0);
        for (int day = 0; day <= 10; day++)
        {
            Assert.Empty(player.Today.Talks);
            Assert.Empty(player.Today.Proofs);
            player.NextDay();
        }
        Assert.All(player.Today.Villagers, villager => Assert.Equal(Stance.Unaware, villager.Rumor));
    }

    [Fact]
    public void The_village_starts_out_as_in_the_slander_story()
    {
        KnowledgeWorld whisper = new WhisperStory(1).World, slander = new SlanderStory(1).World;

        // Nazli has already heard the slander there.
        foreach (Villager person in VillageData.People.Where(person => person.Id != VillageData.Nazli))
            Assert.Equal(slander.DescribeCharacter(person.Id), whisper.DescribeCharacter(person.Id));
    }

    [Fact]
    public void Whispering_the_slander_to_Nazli_plays_the_slander_story_until_the_proof()
    {
        var whispered = Whispered(VillageData.Nazli, BreadStory.HalilSteals, SlanderStory.ProofDay - 1);
        var slander = Played(StoryKind.Slander, SlanderStory.ProofDay - 1);

        Assert.Equal(Describe(slander.Today), Describe(whispered.Today));
    }

    [Theory]
    [InlineData(VillageData.Rustem, BreadStory.DuranSteals, "Rustem is not sure.")]
    [InlineData(VillageData.Halil, BreadStory.HalilSteals, "Halil does not believe it.")]
    [InlineData(VillageData.Zeynep, BreadStory.HalilIsHonest, "Zeynep believes it.")]
    [InlineData(VillageData.Veli, BreadStory.HalilSteals, "Veli does not care.")]
    public void The_reaction_shows_at_once(string villager, string claimId, string reaction)
    {
        var player = Whispered(villager, claimId);

        Talk whisper = Assert.IsType<Talk>(player.Today.Whisper);
        Assert.Equal(reaction, English.Reaction(whisper));
        Assert.Equal(whisper.Reaction, player.Selected.Rumor);
        Assert.Equal((villager, Bearing.Same), (whisper.ListenerId, whisper.Bearing));
        Assert.Contains("You heard this from the stranger.", player.Selected.Text);
    }

    [Fact]
    public void A_whisper_comes_after_the_talks_of_the_day_and_travels_the_next_day()
    {
        var player = Whispered(VillageData.Nazli, BreadStory.HalilSteals, 2);
        int talks = player.Today.Talks.Count;
        player.Whisper(BreadStory.DuranSteals);

        Assert.Equal(talks + 1, player.Today.Talks.Count);
        Assert.True(player.Today.Talks[^1].IsWhisper);

        // Among many runs, never on the same day, but soon after.
        var first = Enumerable.Range(1, 50).Select(run =>
        {
            var other = Whispered(VillageData.Nazli, BreadStory.DuranSteals, run: run);
            Assert.All(other.Today.Talks, talk => Assert.True(talk.IsWhisper));
            other.NextDay();
            return other.Today.Talks.Count;
        });
        Assert.Contains(first, count => count > 0);
    }

    [Fact]
    public void One_whisper_a_day_and_none_on_the_last_day()
    {
        var player = Whispered(VillageData.Nazli, BreadStory.HalilSteals);
        Assert.False(player.CanWhisper);
        Assert.Throws<InvalidOperationException>(() => player.Whisper(BreadStory.DuranSteals));

        for (int day = 1; day < 10; day++)
        {
            player.NextDay();
            Assert.True(player.CanWhisper);
        }
        player.NextDay();
        Assert.False(player.CanWhisper);
        Assert.Throws<InvalidOperationException>(() => player.Whisper(BreadStory.DuranSteals));

        var story = new WhisperStory();
        story.Whisper(VillageData.Nazli, BreadStory.HalilSteals);
        Assert.Throws<InvalidOperationException>(() => story.Whisper(VillageData.Rustem, BreadStory.HalilSteals));
    }

    [Fact]
    public void Nothing_can_be_whispered_on_an_old_day_or_in_the_other_stories()
    {
        var player = Played(StoryKind.Whisper, 3);
        player.GoTo(1);
        Assert.True(player.IsLookingBack);
        Assert.False(player.CanWhisper);
        Assert.Throws<InvalidOperationException>(() => player.Whisper(BreadStory.HalilSteals));

        player.GoTo(player.LastPlayedDay);
        Assert.False(player.IsLookingBack);
        Assert.True(player.CanWhisper);
        Assert.False(Played(StoryKind.Slander, 1).CanWhisper);
        Assert.False(Played(StoryKind.Secret, 1).CanWhisper);
    }

    [Fact]
    public void Old_days_keep_their_whisper()
    {
        var player = Whispered(VillageData.Nazli, BreadStory.HalilSteals, 1);
        player.Select(VillageData.Asiye);
        player.Whisper(BreadStory.DuranSteals);
        player.NextDay();
        Assert.Null(player.Today.Whisper);

        player.GoTo(0);
        Assert.Equal(VillageData.Nazli, player.Today.Whisper!.ListenerId);
        player.GoTo(1);
        Assert.Equal(VillageData.Asiye, player.Today.Whisper!.ListenerId);
    }

    [Fact]
    public void Repeating_a_whisper_changes_nothing_and_says_so()
    {
        var player = Whispered(VillageData.Zeynep, BreadStory.HalilSteals, 1);
        string before = player.Selected.Text;
        player.Whisper(BreadStory.HalilSteals);

        Assert.Equal(before, player.Selected.Text);
        Assert.Equal("Zeynep does not believe it. You told them before, so nothing changes.", English.Reaction(player.Today.Whisper!));
    }

    [Fact]
    public void The_reaction_names_the_whispered_sentence_while_another_one_is_followed()
    {
        var player = Whispered(VillageData.Nazli, BreadStory.HalilIsHonest);
        Assert.Equal("Nazli believes it.", English.Reaction(player.Today.Whisper!));

        player.Follow(BreadStory.HalilSteals);
        Assert.Equal("“Halil is honest.” Nazli believes it.", English.Reaction(player.Today.Whisper!));
    }

    [Fact]
    public void Restart_forgets_the_whispers_and_the_same_whispers_play_the_same()
    {
        var player = Whispered(VillageData.Hatice, BreadStory.DuranSteals, 5);
        string first = Describe(player.Today);
        Assert.Equal(first, Describe(Whispered(VillageData.Hatice, BreadStory.DuranSteals, 5).Today));

        player.Restart();
        Assert.Equal((0, 0, BreadStory.HalilSteals), (player.Day, player.LastPlayedDay, player.FollowedId));
        Assert.Empty(player.Today.Talks);
        Assert.True(player.CanWhisper);

        player.Whisper(BreadStory.DuranSteals);
        for (int i = 0; i < 5; i++)
            player.NextDay();
        Assert.Equal(first, Describe(player.Today));
    }

    [Fact]
    public void The_village_is_shown_from_the_side_of_the_followed_sentence()
    {
        var player = Whispered(VillageData.Nazli, BreadStory.DuranSteals);
        Assert.Equal(BreadStory.DuranSteals, player.FollowedId);

        for (int run = 1; run <= 10; run++)
        {
            player = Whispered(VillageData.Nazli, BreadStory.HalilSteals, run: run);
            var story = new WhisperStory(run);
            story.Whisper(VillageData.Nazli, BreadStory.HalilSteals);
            for (int day = 1; day <= 6; day++)
            {
                player.NextDay();
                var tellings = story.AdvanceDay();
                foreach (string claimId in story.Claims)
                {
                    player.Follow(claimId);
                    Assert.Equal(claimId, player.Today.RumorId);
                    Assert.Equal(story.SentenceOf(claimId), English.Sentence(claimId));
                    Assert.All(player.Today.Villagers, shown =>
                    {
                        Speech speech = story.World.WhatWouldSay(shown.Person.Id, claimId);
                        Assert.Equal(story.World.GetBelief(shown.Person.Id, claimId).Stance, shown.Rumor);
                        Assert.Equal((speech.Kind, speech.Motive), (shown.Speech, shown.Motive));
                    });
                    Assert.Equal(tellings.Select(telling => telling.ClaimId == claimId ? Bearing.Same
                            : telling.ClaimId != BreadStory.HalilSteals && claimId != BreadStory.HalilSteals ? Bearing.Beside
                            : Bearing.Against),
                        player.Today.Talks.Select(talk => talk.Bearing));
                }
            }
        }
        Assert.Throws<ArgumentException>(() => player.Follow("nothing"));
    }

    [Fact]
    public void Those_who_were_never_told_have_nothing_to_say()
    {
        var player = Played(StoryKind.Whisper, 0);
        player.Follow(BreadStory.HalilIsHonest);

        Assert.Equal(Stance.Believes, player.Today.Of(VillageData.Zeynep).Rumor);
        Assert.Equal("Nothing. Nobody has told them.", English.Explain(player.Today.Of(VillageData.Zeynep)));
        player.Follow(BreadStory.DuranSteals);
        Assert.Equal("They do not tell what they know.", English.Explain(player.Today.Of(VillageData.Duran)));
    }

    [Fact]
    public async Task The_whisper_is_listed_after_what_was_said_that_day()
    {
        var player = Whispered(VillageData.Nazli, BreadStory.HalilSteals, 1);
        Assert.NotEmpty(player.Today.Talks);
        player.Whisper(BreadStory.HalilIsHonest);
        string page = await Render(player.Today);

        Assert.True(page.LastIndexOf("<li>") < page.IndexOf("You whispered to Nazli:"), page);
        Assert.DoesNotContain("The stranger told", page);
    }

    [Fact]
    public void Only_what_is_for_or_against_the_followed_sentence_is_on_the_map()
    {
        Talk Says(Bearing bearing) => new(VillageData.Nazli, VillageData.Asiye, "", bearing, LieMotive.None, Stance.Believes);

        Assert.Equal(new[] { Bearing.Same, Bearing.Against }, VillageMap.Arrows(new[]
            { Says(Bearing.Same), Says(Bearing.Beside), Says(Bearing.Against) }).Select(arrow => arrow.Talk.Bearing));
    }

    [Theory]
    [InlineData(BreadStory.HalilSteals, 1)]
    [InlineData(BreadStory.HalilIsHonest, 1)]
    [InlineData(BreadStory.DuranSteals, 0)]
    public void The_visitor_is_on_the_map_whenever_the_arrow_of_the_whisper_is(string followedId, int expected)
    {
        var player = Whispered(VillageData.Nazli, BreadStory.HalilIsHonest);
        player.Follow(followedId);

        Assert.Equal(expected, VillageMap.Arrows(player.Today.Talks).Count);
        Assert.Equal(expected, VillageMap.StrangerTalks(player.Today.Talks).Count());
    }

    [Fact]
    public void Only_the_stranger_gets_a_label_at_the_start_of_an_arrow()
    {
        Assert.Equal(VillageData.Nazli, Assert.Single(
            VillageMap.StrangerTalks(Played(StoryKind.Secret, 0).Today.Talks)).ListenerId);
    }

    // Words
    [Theory]
    [InlineData(BreadStory.HalilSteals, "Halil steals", "Halil is stealing the bread from the village storehouse.")]
    [InlineData(BreadStory.HalilIsHonest, "Halil is honest", "Halil is honest.")]
    [InlineData(BreadStory.DuranSteals, "Duran steals", "Duran is stealing the bread from the village storehouse.")]
    public void The_button_says_what_is_whispered(string claimId, string button, string whispered)
    {
        Assert.Equal(button, English.Short(claimId));
        Assert.Equal(whispered, English.Sentence(Whispered(VillageData.Nazli, claimId).Today.Whisper!.ClaimId));
    }

    [Fact]
    public void No_id_gets_into_the_words()
    {
        foreach (StoryKind kind in Enum.GetValues<StoryKind>())
        {
            var player = Played(kind, 10);
            for (int day = 0; day <= 10; day++)
            {
                player.GoTo(day);
                var words = player.Today.Talks.Select(English.Describe)
                    .Concat(player.Today.Proofs.Select(English.Describe))
                    .Concat(player.Today.Villagers.SelectMany(v => new[] { English.Describe(v), English.Explain(v) }));
                Assert.All(words.Concat(player.Claims.Where(_ => kind != StoryKind.Secret).Select(English.Short)), text =>
                {
                    Assert.DoesNotContain("_", text);
                    Assert.All(VillageData.People, person => Assert.DoesNotContain(person.Id, text));
                    Assert.DoesNotContain(VillageData.Player, text);
                });
            }
        }
    }

    [Fact]
    public void Every_stance_has_its_own_words()
    {
        Assert.Equal(Enum.GetValues<Stance>().Order(), Wording.Stances.Order());
        Assert.Equal(Wording.Stances.Count, Wording.Stances.Select(English.Label).Distinct().Count());
    }

    [Fact]
    public void A_lie_is_told_as_a_lie()
    {
        var lie = new Talk(VillageData.Rustem, VillageData.Asiye, "", Bearing.Same, LieMotive.SavePride, Stance.Undecided);

        Assert.Equal("Rustem lied to Asiye, who is not sure.", English.Describe(lie));
        Assert.Equal("Rustem told Asiye, who is not sure.", English.Describe(lie with { Motive = LieMotive.None }));
        Assert.Equal("The stranger told Nazli, who believes it.", English.Describe(
            new Talk(VillageData.Player, VillageData.Nazli, "", Bearing.Same, LieMotive.None, Stance.Believes)));
    }

    [Theory]
    [InlineData(LieMotive.HideGuilt, "A lie, to hide what they did.")]
    [InlineData(LieMotive.SavePride, "A lie, because they spread it and are too proud to take it back.")]
    [InlineData(LieMotive.Anger, "A lie, out of anger.")]
    public void Every_lie_is_explained_by_its_motive(LieMotive motive, string explanation)
    {
        Assert.Equal(explanation, English.Explain(Villager(Stance.Disbelieves, SpeechKind.Lie, motive)));
    }

    [Theory]
    [InlineData(Stance.Disbelieves, SpeechKind.CounterClaim, "They speak up against the rumor.")]
    [InlineData(Stance.Believes, SpeechKind.Claim, "They pass it on.")]
    [InlineData(Stance.Undecided, SpeechKind.Claim, "They pass it on without being sure.")]
    [InlineData(Stance.Undecided, SpeechKind.Silence, "They do not tell what they know.")]
    [InlineData(Stance.Unaware, SpeechKind.Silence, "Nothing. Nobody has told them.")]
    public void Every_other_answer_is_explained_too(Stance stance, SpeechKind speech, string explanation)
    {
        Assert.Equal(explanation, English.Explain(Villager(stance, speech, LieMotive.None)));
    }

    private static VillagerSnapshot Villager(Stance rumor, SpeechKind speech, LieMotive motive) =>
        new(VillageData.People[0], rumor, rumor != Stance.Unaware, Array.Empty<string>(), speech, null, null, motive, false, "");

    [Fact]
    public void The_owner_of_the_secret_does_not_believe_it_but_knows_it()
    {
        var player = Played(StoryKind.Secret, 10);
        Assert.Equal("Asiye, the innkeeper: knows it, because it is their own secret",
            English.Describe(player.Today.Of(VillageData.Asiye)));
        Assert.Equal("Rustem, the miller: believes it", English.Describe(player.Today.Of(VillageData.Rustem)));

        var talks = Enumerable.Range(0, 11).SelectMany(day =>
        {
            player.GoTo(day);
            return player.Today.Talks;
        }).ToList();
        Assert.Contains(talks, talk => talk.ListenerId == VillageData.Asiye);
        Assert.All(talks, talk => Assert.Equal(talk.ListenerId == VillageData.Asiye,
            English.Describe(talk).EndsWith("told Asiye, whose own secret it is.")));
    }

    [Fact]
    public void Nobody_owns_the_slander()
    {
        var player = Played(StoryKind.Slander, 10, run: 693);

        Assert.DoesNotContain(player.Today.Villagers, villager => villager.OwnsRumor);
        Assert.Equal("Asiye, the innkeeper: is not sure", English.Describe(player.Today.Of(VillageData.Asiye)));
    }

    // In this run Rustem spreads the slander in good faith on the very day they see the proof.
    [Fact]
    public async Task The_proof_is_listed_after_what_was_said_that_day()
    {
        var player = Played(StoryKind.Slander, SlanderStory.ProofDay, run: 35);
        string page = await Render(player.Today);

        int told = page.LastIndexOf("Rustem told ");
        int saw = page.IndexOf("Later that day, Rustem saw it with their own eyes:");
        Assert.True(told >= 0 && saw > told, page);
        Assert.DoesNotContain("<li>", page[saw..]);
    }

    private static async Task<string> Render(DaySnapshot day)
    {
        await using var services = new ServiceCollection().BuildServiceProvider();
        await using var renderer = new HtmlRenderer(services, NullLoggerFactory.Instance);
        return await renderer.Dispatcher.InvokeAsync(async () => (await renderer.RenderComponentAsync<DayEvents>(
            ParameterView.FromDictionary(new Dictionary<string, object?> { ["Day"] = day, ["Words"] = English }))).ToHtmlString());
    }

    [Fact]
    public async Task A_defence_is_shown_together_with_the_accusation()
    {
        // On this day of this run Zeynep defends Halil in front of Nazli.
        var player = Played(StoryKind.Slander, 3, run: 693);
        Talk defence = player.Today.Talks.First(talk => talk.SpeakerId == VillageData.Zeynep);
        const string quote = "People say: Halil is stealing the bread from the village storehouse. That is a lie. Halil is honest.";

        Assert.Equal(quote, English.Quote(defence));
        Assert.Contains(quote, await Render(player.Today));
        Assert.Equal("Halil is honest.", English.Quote(defence with { DeniedId = null }));

        // Nazli does not defend Halil out of affection or honesty, but passes on what Zeynep said.
        foreach (string id in new[] { VillageData.Zeynep, VillageData.Nazli })
        {
            VillagerSnapshot shown = player.Today.Of(id);
            Assert.Equal(quote, English.Quote(shown.SaysId!, shown.DeniesId));
        }
    }

    // The map
    [Fact]
    public void No_two_lines_of_the_map_cross_and_nobody_stands_on_a_line()
    {
        static double Side(VillageMap.Point a, VillageMap.Point b, VillageMap.Point c) =>
            (b.X - a.X) * (c.Y - a.Y) - (b.Y - a.Y) * (c.X - a.X);
        var lines = VillageData.Ties.Select(tie => (tie.FirstId, tie.SecondId)).ToList();
        var whispers = VillageData.People.Select(person => (VillageData.Player, person.Id));

        foreach (var (a, b) in lines.Concat(whispers))
        {
            VillageMap.Point from = a == VillageData.Player ? VillageMap.StrangerBeside(b) : VillageMap.PlaceOf(a), to = VillageMap.PlaceOf(b);
            foreach (var (c, d) in lines.Where(line => !new[] { line.Item1, line.Item2 }.Intersect(new[] { a, b }).Any()))
            {
                VillageMap.Point start = VillageMap.PlaceOf(c), end = VillageMap.PlaceOf(d);
                Assert.False(Side(from, to, start) * Side(from, to, end) < 0 && Side(start, end, from) * Side(start, end, to) < 0,
                    $"{a}-{b} crosses {c}-{d}.");
            }
            double length = Math.Sqrt(Math.Pow(to.X - from.X, 2) + Math.Pow(to.Y - from.Y, 2));
            foreach (string id in VillageData.People.Select(person => person.Id).Where(id => id != a && id != b))
            {
                VillageMap.Point place = VillageMap.PlaceOf(id);
                double along = ((place.X - from.X) * (to.X - from.X) + (place.Y - from.Y) * (to.Y - from.Y)) / length;
                Assert.False(along > 0 && along < length && Math.Abs(Side(from, to, place)) / length < 40, $"{id} stands on {a}-{b}.");
            }
        }
    }

    // On a phone, where names are largest compared to the map: 343 pixels wide, marks 30 and letters about 7 pixels wide.
    // "would lie" is 58 wide there and "yalan söyler" 74.
    [Theory]
    [InlineData("en", 58)]
    [InlineData("tr", 74)]
    public void No_arrowhead_is_under_the_name_of_the_listener(string language, int lieWidth)
    {
        Wording words = FixedWording.All.Single(one => one.Code == language);
        const double pixel = VillageMap.Width / 343.0;
        var pairs = VillageData.Ties.SelectMany(tie => new[] { (tie.FirstId, tie.SecondId), (tie.SecondId, tie.FirstId) })
            .Concat(VillageData.People.Select(person => (VillageData.Player, person.Id)))
            .Where(pair => !VillageMap.HasLabelBeside(pair.Item2));

        foreach (var (speaker, listener) in pairs)
        {
            VillageMap.Point place = VillageMap.PlaceOf(listener);
            bool canLie = listener == VillageData.Duran;
            double halfWidth = (canLie ? lieWidth / 2.0 : words.Name(listener).Length * 3.5) * pixel;
            double top = place.Y + 15 * pixel, bottom = top + (canLie ? 36 : 17) * pixel;

            VillageMap.Arrow arrow = Assert.Single(VillageMap.Arrows(new[]
                { new Talk(speaker, listener, "", Bearing.Same, LieMotive.None, Stance.Believes) }));
            foreach (string corner in arrow.Head.Split(' '))
            {
                double[] point = corner.Split(',')
                    .Select(number => double.Parse(number, System.Globalization.CultureInfo.InvariantCulture)).ToArray();
                Assert.False(Math.Abs(point[0] - place.X) < halfWidth && point[1] > top && point[1] < bottom,
                    $"The arrow from {speaker} to {listener} ends under the name.");
            }
        }
    }

    [Fact]
    public void Arrows_point_from_the_speaker_to_the_listener_and_do_not_cover_each_other()
    {
        static Talk Says(string speaker, string listener) => new(speaker, listener, "", Bearing.Same, LieMotive.None, Stance.Believes);
        static double Distance(VillageMap.Point a, VillageMap.Point b) => Math.Sqrt(Math.Pow(a.X - b.X, 2) + Math.Pow(a.Y - b.Y, 2));
        var arrows = VillageMap.Arrows(new[]
        {
            Says(VillageData.Rustem, VillageData.Asiye), Says(VillageData.Asiye, VillageData.Rustem),
            Says(VillageData.Rustem, VillageData.Asiye)
        });

        foreach (VillageMap.Arrow arrow in arrows)
        {
            VillageMap.Point speaker = VillageMap.PlaceOf(arrow.Talk.SpeakerId), listener = VillageMap.PlaceOf(arrow.Talk.ListenerId);
            Assert.True(Distance(arrow.From, speaker) < Distance(arrow.From, listener));
            Assert.True(Distance(arrow.To, listener) < Distance(arrow.To, speaker));
        }
        Assert.True(Distance(arrows[0].From, arrows[1].To) > 8);
        Assert.True(Distance(arrows[0].From, arrows[2].From) > 8);
        Assert.True(Distance(arrows[2].From, arrows[1].To) > 8);
    }
}
