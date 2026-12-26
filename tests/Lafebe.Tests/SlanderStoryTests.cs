using Lafebe.Village;
using static Lafebe.Village.BreadStory;
using static Lafebe.Village.SlanderStory;
using static Lafebe.Village.VillageData;

namespace Lafebe.Tests;

/// <summary>
/// The slander story played to the end with many seeds. Rules hold in every run. What depends on chance is counted
/// and compared with a wide margin around the counts in docs/dev/Koy.md.
/// </summary>
public class SlanderStoryTests : IClassFixture<SlanderStoryTests.Runs>
{
    private const int RunCount = 1000;

    /// <summary>One finished run and what was seen on the way.</summary>
    public sealed class Run
    {
        public Run(int seed)
        {
            Story = new SlanderStory(seed);
            Look();
            for (int day = 1; day <= VillageStory.Length; day++)
            {
                Tellings.AddRange(Story.AdvanceDay());
                Look();
                if (day == ProofDay)
                    AfterProof = World.WhatWouldSay(Rustem, HalilSteals);
            }
        }

        public SlanderStory Story { get; }
        public KnowledgeWorld World => Story.World;
        public List<Telling> Tellings { get; } = new();
        public Speech AfterProof { get; private set; } = null!;

        /// <summary>What everybody thought of the slander at the end of each day, and whether they would defend Halil.</summary>
        public List<(int Day, string Person, Stance Stance, bool Defends)> Views { get; } = new();

        public IEnumerable<Telling> SlanderTo(string person) =>
            Tellings.Where(telling => telling.ListenerId == person && telling.ClaimId == HalilSteals);

        public bool Heard(string person) => World.GetBelief(person, HalilSteals).Hearings.Count > 0;

        private void Look()
        {
            foreach (Villager person in People)
            {
                Views.Add((Story.Day, person.Id, World.GetBelief(person.Id, HalilSteals).Stance,
                    World.WouldDefend(person.Id, HalilSteals)));
            }
        }
    }

    public sealed class Runs
    {
        public List<Run> All { get; } = Enumerable.Range(0, RunCount).Select(seed => new Run(seed)).ToList();
    }

    private readonly List<Run> _runs;

    public SlanderStoryTests(Runs runs) => _runs = runs.All;

    private int Count(Func<Run, bool> happened) => _runs.Count(happened);

    // In every run
    [Theory]
    [InlineData(Zeynep)]
    [InlineData(Idris)]
    public void Those_who_love_Halil_reject_the_slander_and_defend_Halil(string person)
    {
        var views = _runs.SelectMany(run => run.Views).Where(view => view.Person == person && view.Stance != Stance.Unaware).ToList();

        Assert.NotEmpty(views);
        Assert.All(views, view => Assert.Equal((Stance.Disbelieves, true), (view.Stance, view.Defends)));
    }

    [Fact]
    public void Veli_does_not_care_and_tells_nobody()
    {
        Assert.All(_runs, run =>
        {
            Assert.All(run.SlanderTo(Veli), telling => Assert.Equal(Stance.Indifferent, telling.Reaction.Stance));
            Assert.DoesNotContain(run.Tellings, telling => telling.SpeakerId == Veli);
        });
    }

    [Theory]
    [InlineData(Cemal)]
    [InlineData(Halil)]
    [InlineData(Duran)]
    public void Those_who_want_proof_or_know_better_never_believe_the_slander(string person)
    {
        Assert.Contains(_runs, run => run.SlanderTo(person).Any());
        Assert.DoesNotContain(_runs.SelectMany(run => run.Tellings), telling =>
            telling.ListenerId == person && telling.ClaimId == HalilSteals && telling.Reaction.Stance == Stance.Believes);
    }

    [Fact]
    public void Nobody_hears_that_Halil_is_honest_before_they_know_the_slander_and_nobody_tells_Halil()
    {
        Assert.All(_runs, run =>
        {
            var aware = new HashSet<string> { Nazli };
            foreach (Telling telling in run.Tellings)
            {
                if (telling.ClaimId == HalilSteals || telling.DeniedClaimId == HalilSteals)
                    aware.Add(telling.ListenerId);
                Assert.True(aware.Contains(telling.ListenerId), $"{telling.ListenerId} did not know why.");
                Assert.False(telling.ListenerId == Halil && telling.ClaimId == HalilIsHonest);
            }
        });
        Assert.Contains(_runs.SelectMany(run => run.Tellings), telling => telling.DeniedClaimId != null);
    }

    [Fact]
    public void Rustem_keeps_up_the_slander_after_the_proof_if_it_ever_reached_them()
    {
        Assert.All(_runs, run =>
        {
            bool heardByProof = run.World.GetBelief(Rustem, HalilSteals).Hearings.Any(hearing => hearing.Day <= ProofDay);
            bool spreadByProof = run.Tellings.Any(telling =>
                telling.SpeakerId == Rustem && telling.ClaimId == HalilSteals && telling.Day <= ProofDay);
            LieMotive motive = !heardByProof ? LieMotive.None : spreadByProof ? LieMotive.SavePride : LieMotive.Anger;

            Assert.Equal(heardByProof ? SpeechKind.Lie : SpeechKind.Silence, run.AfterProof.Kind);
            Assert.Equal(motive, run.AfterProof.Motive);
            Assert.Equal(run.Heard(Rustem) ? SpeechKind.Lie : SpeechKind.Silence,
                run.World.WhatWouldSay(Rustem, HalilSteals).Kind);
        });
    }

    [Fact]
    public void Only_Duran_and_Rustem_lie_and_nobody_tells_the_truth_about_Duran()
    {
        var tellings = _runs.SelectMany(run => run.Tellings).ToList();
        var lies = tellings.Where(telling => telling.IsLie).ToList();
        var persuaded = _runs.SelectMany(run => run.Tellings.Where(telling => telling.IsLie && telling.SpeakerId == Rustem
            && run.Tellings.Exists(earlier => earlier.ListenerId == Rustem && earlier.ClaimId == HalilIsHonest
                && earlier.Day < telling.Day))).ToHashSet();

        Assert.Contains(lies, lie => lie.SpeakerId == Duran);
        Assert.Contains(lies, lie => lie.SpeakerId == Rustem);
        Assert.All(lies, lie =>
        {
            Assert.Equal(HalilSteals, lie.ClaimId);
            if (lie.SpeakerId == Duran)
                Assert.Equal(LieMotive.HideGuilt, lie.Motive);
            else
                Assert.True(lie.SpeakerId == Rustem && (lie.Day > ProofDay || persuaded.Contains(lie)), $"{lie.SpeakerId} lied on day {lie.Day}.");
        });
        Assert.DoesNotContain(tellings, telling => telling.ClaimId == DuranSteals);
    }

    [Theory]
    [InlineData(Duran, 0)]
    [InlineData(Rustem, ProofDay)]
    public void A_liar_never_says_anything_else_about_the_bread(string liar, int knowsTheTruthSince)
    {
        var tellings = _runs.SelectMany(run => run.Tellings.Where(telling => telling.SpeakerId == liar
            && telling.Day > knowsTheTruthSince && run.SlanderTo(liar).Any(heard => heard.Day < telling.Day))).ToList();

        Assert.NotEmpty(tellings);
        Assert.All(tellings, telling => Assert.True(telling.IsLie, $"{liar} said {telling.ClaimId}."));
    }

    [Fact]
    public void In_the_end_Rustem_knows_the_truth_and_has_the_lie_ready()
    {
        const string slander = "\"Halil is stealing the bread from the village storehouse.\"";
        const string truth = "\"Duran is stealing the bread from the village storehouse.\"";
        var heard = _runs.Where(run => run.Heard(Rustem)).ToList();

        Assert.NotEmpty(heard);
        Assert.All(heard, run =>
        {
            string text = run.World.DescribeCharacter(Rustem);

            Assert.Contains("You saw proof of this with your own eyes. You believe it.", About(text, truth));
            Assert.Contains("You do not believe it.", About(text, slander));
            Assert.Contains("you lie", About(text, slander));
            Assert.EndsWith("You say: " + slander, About(text, slander));
        });
    }

    [Fact]
    public void The_slander_is_not_in_the_text_of_Idris_until_they_hear_it()
    {
        var unaware = _runs.Where(run => !run.Heard(Idris)).ToList();
        var aware = _runs.Where(run => run.Heard(Idris)).ToList();

        Assert.NotEmpty(unaware);
        Assert.NotEmpty(aware);
        Assert.All(unaware, run => Assert.DoesNotContain("steal", run.World.DescribeCharacter(Idris)));
        Assert.All(aware, run => Assert.Contains("Halil is stealing", run.World.DescribeCharacter(Idris)));
    }

    /// <summary>What a character text says about one claim.</summary>
    private static string About(string text, string sentence)
    {
        string[] lines = text.Split('\n');
        int title = Array.IndexOf(lines, "- " + sentence);
        Assert.True(title >= 0, $"{sentence} is not in the text.");
        return lines[title + 1];
    }

    [Fact]
    public void The_same_seed_plays_the_same_story()
    {
        static IEnumerable<string> Log(Run run) => run.Tellings.Select(telling =>
            $"{telling.Day} {telling.SpeakerId} {telling.ListenerId} {telling.ClaimId} {telling.Motive} {telling.Reaction.Stance}");

        Assert.Equal(Log(_runs[7]), Log(new Run(7)));
        Assert.NotEqual(Log(_runs[7]), Log(_runs[8]));
    }

    // Depending on chance: about as often as measured
    [Fact]
    public void Rustem_usually_believes_the_slander_at_once()
    {
        Assert.InRange(Count(run => run.SlanderTo(Rustem).FirstOrDefault()?.Reaction.Stance == Stance.Believes), 700, 950);
        Assert.InRange(Count(run => run.SlanderTo(Rustem).Any(telling => telling.Reaction.Stance == Stance.Believes)), 780, 980);
    }

    [Theory]
    [InlineData(Rustem, 900, 1000)]
    [InlineData(Zeynep, 850, 1000)]
    [InlineData(Cemal, 850, 1000)]
    [InlineData(Veli, 850, 1000)]
    [InlineData(Idris, 850, 1000)]
    public void The_slander_reaches_most_people(string person, int least, int most)
    {
        Assert.InRange(Count(run => run.Heard(person)), least, most);
    }

    [Fact]
    public void Rustem_often_tells_the_lie_to_somebody_after_the_proof()
    {
        Assert.InRange(Count(run => run.Tellings.Any(telling => telling.SpeakerId == Rustem && telling.IsLie)), 300, 600);
    }
}
