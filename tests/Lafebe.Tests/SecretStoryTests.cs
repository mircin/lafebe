using Lafebe.Village;
using static Lafebe.Village.SecretStory;
using static Lafebe.Village.VillageData;

namespace Lafebe.Tests;

/// <summary>The secret story played to the end with many seeds; see <see cref="SlanderStoryTests"/>.</summary>
public class SecretStoryTests : IClassFixture<SecretStoryTests.Runs>
{
    private const int RunCount = 1000;

    public sealed class Run
    {
        public Run(int seed)
        {
            Story = new SecretStory(seed);
            HeardByDay.Add(HeardCount());
            for (int day = 1; day <= VillageStory.Length; day++)
            {
                Tellings.AddRange(Story.AdvanceDay());
                HeardByDay.Add(HeardCount());
            }
        }

        public SecretStory Story { get; }
        public List<Telling> Tellings { get; } = new();

        /// <summary>How many villagers other than Asiye had heard the secret at the end of each day.</summary>
        public List<int> HeardByDay { get; } = new();

        public Stance StanceOf(string person) => Story.World.GetBelief(person, AsiyeLeaves).Stance;

        /// <summary>The first time somebody tells Asiye their own secret.</summary>
        public Telling? Return => Tellings.Find(telling => telling.ListenerId == Asiye);

        private int HeardCount() => People.Count(person =>
            person.Id != Asiye && Story.World.GetBelief(person.Id, AsiyeLeaves).Hearings.Count > 0);
    }

    public sealed class Runs
    {
        public List<Run> All { get; } = Enumerable.Range(0, RunCount).Select(seed => new Run(seed)).ToList();
    }

    private readonly List<Run> _runs;

    public SecretStoryTests(Runs runs) => _runs = runs.All;

    private int Count(Func<Run, bool> happened) => _runs.Count(happened);

    // In every run
    [Fact]
    public void Everybody_who_did_not_hear_it_from_Asiye_tells_the_secret()
    {
        // Hatice heard it from Asiye and keeps it. Veli never hears it.
        Assert.Equal(new[] { Cemal, Duran, Halil, Idris, Nazli, Rustem, Zeynep },
            _runs.SelectMany(run => run.Tellings).Select(telling => telling.SpeakerId).Distinct().OrderBy(id => id));
    }

    [Fact]
    public void The_secret_never_reaches_Veli_who_talks_only_to_the_two_who_keep_it()
    {
        Assert.All(_runs, run => Assert.Equal(Stance.Unaware, run.StanceOf(Veli)));
    }

    [Fact]
    public void Hatice_believes_Asiye_from_the_start_and_never_tells()
    {
        Assert.Equal(Stance.Believes, new SecretStory().World.GetBelief(Hatice, AsiyeLeaves).Stance);
        Assert.All(_runs, run =>
        {
            Assert.Equal(Stance.Believes, run.StanceOf(Hatice));
            Assert.Equal(SpeechKind.Silence, run.Story.World.WhatWouldSay(Hatice, AsiyeLeaves).Kind);
        });
    }

    [Fact]
    public void Only_Hatice_is_told_that_it_is_a_secret()
    {
        Assert.All(_runs.Take(100), run => Assert.All(People.Where(person => person.Id != Asiye), person =>
            Assert.Equal(person.Id == Hatice, run.Story.World.DescribeCharacter(person.Id).Contains("as a secret"))));
    }

    [Fact]
    public void Asiye_keeps_it_when_it_comes_back_and_never_doubts_it()
    {
        Assert.All(_runs, run =>
        {
            Assert.Equal(SpeechKind.Silence, run.Story.World.WhatWouldSay(Asiye, AsiyeLeaves).Kind);
            Assert.Equal((Stance.Believes, true), (run.Story.World.GetBelief(Asiye, AsiyeLeaves).Stance,
                run.Story.World.GetBelief(Asiye, AsiyeLeaves).SawProof));
        });
    }

    [Fact]
    public void Everybody_heard_the_secret_on_an_earlier_day_before_passing_it_on()
    {
        Assert.All(_runs, run => Assert.All(run.Tellings, telling =>
            Assert.True(telling.SpeakerId == Nazli
                || run.Tellings.Exists(earlier => earlier.ListenerId == telling.SpeakerId && earlier.Day < telling.Day))));
    }

    [Fact]
    public void Nobody_lies_about_the_secret()
    {
        Assert.All(_runs, run => Assert.All(run.Tellings, telling => Assert.False(telling.IsLie)));
    }

    // Depending on chance: about as often as measured
    [Fact]
    public void The_secret_usually_comes_back_to_Asiye_within_three_days()
    {
        Assert.InRange(Count(run => run.Return != null), 980, 1000);
        Assert.InRange(Count(run => run.Return?.Day <= 3), 780, 970);
    }

    [Fact]
    public void Mostly_Nazli_brings_it_back_and_sometimes_Rustem()
    {
        Assert.InRange(Count(run => run.Return?.SpeakerId == Nazli), 700, 930);
        Assert.InRange(Count(run => run.Return?.SpeakerId == Rustem), 60, 270);
    }

    [Fact]
    public void The_secret_reaches_about_five_people_within_three_days_and_most_of_the_eight_it_can_reach_in_the_end()
    {
        Assert.InRange(_runs.Average(run => run.HeardByDay[3]), 4, 6);
        Assert.InRange(_runs.Average(run => run.HeardByDay[VillageStory.Length]), 6.5, 8);
    }

    [Fact]
    public void Most_people_who_trust_somebody_in_the_chain_come_to_believe_it()
    {
        Assert.InRange(Count(run => run.StanceOf(Rustem) == Stance.Believes), 970, 1000);
        Assert.InRange(Count(run => run.StanceOf(Idris) == Stance.Believes), 880, 990);
        Assert.InRange(Count(run => run.StanceOf(Halil) == Stance.Believes), 700, 910);
        Assert.InRange(Count(run => run.StanceOf(Zeynep) == Stance.Believes), 120, 330);
    }
}
