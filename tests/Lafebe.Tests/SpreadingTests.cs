namespace Lafebe.Tests;

public class SpreadingTests
{
    private const string Theft = "theft";
    private const string Stole = "baker-stole";
    private const string Innocent = "baker-innocent";

    /// <summary>
    /// Everyone tells everything to everyone they know, so that a test sees the rules and not the dice.
    /// "source" gives people news from outside and knows nobody.
    /// </summary>
    private static KnowledgeWorld Village(params string[] people) => SeededVillage(0, people);

    private static KnowledgeWorld SeededVillage(int seed, params string[] people)
    {
        var world = new KnowledgeWorld(new EngineSettings { TalkChance = 100 }, seed);
        world.AddPerson("baker", new Traits { Talkativeness = 0 });
        world.AddPerson("source");
        world.AddClaim(Stole, Theft, "baker", Tone.Bad);
        world.AddClaim(Innocent, Theft, "baker", Tone.Good);
        world.AddContradiction(Stole, Innocent);
        foreach (string person in people)
            AddTalker(world, person);
        return world;
    }

    private static void AddTalker(KnowledgeWorld world, string person, int talkativeness = 100, int honesty = 0)
    {
        world.AddPerson(person, new Traits { Skepticism = 0, Talkativeness = talkativeness, Honesty = honesty });
    }

    /// <summary>Sorted, because the order within a day is random.</summary>
    private static string[] Describe(IEnumerable<Telling> tellings) =>
        tellings.Select(t => $"{t.SpeakerId}>{t.ListenerId}:{t.ClaimId}").OrderBy(t => t, StringComparer.Ordinal).ToArray();

    // 1. The game sees who told what to whom, and the reaction.
    [Fact]
    public void Advancing_a_day_reports_every_telling_with_the_reaction()
    {
        var world = Village("ali", "veli", "ayse");
        world.AddRelationship("ali", "veli");
        world.AddRelationship("ali", "ayse");
        world.SetTrust("veli", "ali", 100);
        world.SetTrust("ayse", "ali", 10);
        world.Tell("source", "ali", Stole, 1);

        IReadOnlyList<Telling> day = world.AdvanceDay(2);

        Assert.Equal(new[] { "ali>ayse:" + Stole, "ali>veli:" + Stole }, Describe(day));
        Assert.All(day, telling => Assert.Equal(2, telling.Day));
        Reaction veli = day.Single(telling => telling.ListenerId == "veli").Reaction;
        Reaction ayse = day.Single(telling => telling.ListenerId == "ayse").Reaction;
        Assert.Equal(Stance.Believes, veli.Stance);
        Assert.Equal(Stance.Undecided, ayse.Stance);
        Assert.True(veli.Intensity > 0);
        Assert.Equal(Stance.Believes, world.GetBelief("veli", Stole).Stance);
        Hearing hearing = Assert.Single(world.GetBelief("veli", Stole).Hearings);
        Assert.Equal(("ali", 2), (hearing.FromId, hearing.Day));
    }

    [Fact]
    public void Tellings_are_reported_in_the_order_they_happened()
    {
        for (int seed = 0; seed < 20; seed++)
        {
            var world = SeededVillage(seed, "ali", "veli", "ayse", "listener");
            foreach (string speaker in new[] { "ali", "veli", "ayse" })
            {
                world.AddRelationship(speaker, "listener");
                world.Tell("source", speaker, Stole, 1);
            }

            IEnumerable<string> reported = world.AdvanceDay(2).Select(telling => telling.SpeakerId);

            Assert.Equal(world.GetBelief("listener", Stole).Hearings.Select(hearing => hearing.FromId), reported);
        }
    }

    [Fact]
    public void The_same_day_cannot_pass_twice()
    {
        var world = Village();
        world.AdvanceDay(2);

        Assert.Throws<ArgumentOutOfRangeException>(() => world.AdvanceDay(2));
        Assert.Throws<ArgumentOutOfRangeException>(() => world.AdvanceDay(1));
    }

    // 2. Relationships
    [Fact]
    public void Only_people_with_a_relationship_talk_and_it_works_both_ways()
    {
        var world = Village("ali", "veli", "stranger");
        world.AddRelationship("veli", "ali");
        world.SetTrust("stranger", "ali", 100);
        world.SetTrust("ali", "stranger", 100);
        world.SetAffection("ali", "stranger", 100);
        world.Tell("source", "ali", Stole, 1);

        Assert.Equal(new[] { "ali>veli:" + Stole }, Describe(world.AdvanceDay(2)));
    }

    [Fact]
    public void A_person_cannot_have_a_relationship_with_themselves()
    {
        var world = Village("ali");

        Assert.Throws<ArgumentException>(() => world.AddRelationship("ali", "ali"));
    }

    [Fact]
    public void Adding_a_relationship_again_changes_nothing()
    {
        Assert.Equal(ToldWithSeed(42), ToldWithSeed(42, addRelationshipsAgain: true));
    }

    // 3. Talkativeness
    [Fact]
    public void Talkative_people_tell_more_often_and_silent_people_never()
    {
        int CountTold(int talkativeness)
        {
            var world = new KnowledgeWorld(seed: 7);
            world.AddClaim(Stole, Theft);
            world.AddPerson("source");
            AddTalker(world, "ali", talkativeness);
            for (int i = 0; i < 300; i++)
            {
                AddTalker(world, "listener" + i, talkativeness: 0);
                world.AddRelationship("ali", "listener" + i);
            }
            world.Tell("source", "ali", Stole, 1);
            return world.AdvanceDay(2).Count;
        }

        int gossip = CountTold(90);
        int quiet = CountTold(20);

        Assert.True(gossip > 2 * quiet, $"{gossip} should be far more than {quiet}.");
        Assert.True(quiet > 0);
        Assert.Equal(0, CountTold(0));
    }

    [Fact]
    public void Even_the_least_talkative_person_talks_sometimes()
    {
        var world = new KnowledgeWorld(seed: 7);
        world.AddClaim(Stole, Theft);
        world.AddPerson("source");
        AddTalker(world, "ali", talkativeness: 1);
        for (int i = 0; i < 2000; i++)
        {
            AddTalker(world, "listener" + i, talkativeness: 0);
            world.AddRelationship("ali", "listener" + i);
        }
        world.Tell("source", "ali", Stole, 1);

        // Half a percent of 2000 is 10.
        Assert.InRange(world.AdvanceDay(2).Count, 1, 25);
    }

    // 4. Believers and undecided people pass it on.
    [Theory]
    [InlineData(100, Stance.Believes)]
    [InlineData(10, Stance.Undecided)]
    public void Believers_and_undecided_people_tell_what_they_heard(int trust, Stance stance)
    {
        var world = Village("ali", "veli");
        world.AddRelationship("ali", "veli");
        world.SetTrust("ali", "source", trust);
        Assert.Equal(stance, world.Tell("source", "ali", Stole, 1).Stance);

        Assert.Equal(new[] { "ali>veli:" + Stole }, Describe(world.AdvanceDay(2)));
    }

    // 5. Defenders spread the opposite.
    [Fact]
    public void A_defender_tells_the_opposite_even_to_the_person_who_told_them()
    {
        var world = Village("ali", "veli", "gossip");
        world.AddRelationship("ali", "gossip");
        world.AddRelationship("ali", "veli");
        world.SetAffection("ali", "baker", 100);
        world.SetBelief("ali", Innocent, 100);
        world.Tell("gossip", "ali", Stole, 1);
        Assert.True(world.WouldDefend("ali", Stole));

        Assert.Equal(new[] { "ali>gossip:" + Innocent, "ali>veli:" + Innocent }, Describe(world.AdvanceDay(2)));
    }

    [Fact]
    public void A_defender_tells_the_opposite_claim_they_believe_most()
    {
        var world = Village("ali", "veli");
        world.AddClaim("weak-alibi", Theft);
        world.AddClaim("strong-alibi", Theft);
        world.AddContradiction(Stole, "weak-alibi");
        world.AddContradiction(Stole, "strong-alibi");
        world.AddRelationship("ali", "veli");
        world.SetAffection("ali", "baker", 100);
        world.SetBelief("ali", "weak-alibi", 80);
        world.SetBelief("ali", "strong-alibi", 95);
        world.SetBelief("ali", Innocent, 85);
        world.Tell("source", "ali", Stole, 1);

        Assert.Equal(new[] { "ali>veli:strong-alibi" }, Describe(world.AdvanceDay(2)));
    }

    // 6. Who stays silent
    [Theory]
    [InlineData(Stance.Unaware)]
    [InlineData(Stance.Indifferent)]
    [InlineData(Stance.Disbelieves)]
    public void People_who_did_not_hear_do_not_care_or_only_reject_stay_silent(Stance stance)
    {
        var world = Village("ali", "veli");
        world.AddRelationship("ali", "veli");
        world.SetAffection("ali", "baker", 40);
        if (stance == Stance.Indifferent)
            world.SetImportance("ali", Theft, 5);
        if (stance == Stance.Disbelieves)
            world.SetBelief("ali", Innocent, 100);
        if (stance != Stance.Unaware)
            world.Tell("source", "ali", Stole, 1);
        Assert.Equal(stance, world.GetBelief("ali", Stole).Stance);

        Assert.Empty(world.AdvanceDay(2));
    }

    [Fact]
    public void Someone_who_does_not_care_stays_silent_even_about_what_they_believe()
    {
        var world = Village("ali", "veli");
        world.AddRelationship("ali", "veli");
        world.SetImportance("ali", Theft, 5);
        world.SetBelief("ali", Innocent, 90);
        world.Tell("source", "ali", Innocent, 1);

        Assert.Empty(world.AdvanceDay(2));
    }

    [Fact]
    public void Beliefs_and_proof_that_nobody_talked_about_do_not_spread()
    {
        var world = Village("ali", "veli", "ayse");
        world.AddRelationship("ali", "veli");
        world.AddRelationship("ali", "ayse");
        world.SetBelief("ali", Innocent, 100);
        world.ShowProof("veli", Stole);

        Assert.Empty(world.AdvanceDay(2));
    }

    // 7. Not before the next day
    [Fact]
    public void News_moves_one_person_per_day()
    {
        var world = Village("ali", "veli", "ayse");
        world.AddRelationship("ali", "veli");
        world.AddRelationship("veli", "ayse");
        world.Tell("source", "ali", Stole, 2);

        Assert.Empty(world.AdvanceDay(2));
        Assert.Equal(new[] { "ali>veli:" + Stole }, Describe(world.AdvanceDay(3)));
        Assert.Equal(new[] { "veli>ayse:" + Stole }, Describe(world.AdvanceDay(4)));
    }

    [Fact]
    public void A_defender_does_not_use_an_opposite_claim_first_heard_that_day()
    {
        var world = Village("ali", "veli");
        world.AddRelationship("ali", "veli");
        world.SetAffection("ali", "baker", 100);
        world.SetTrust("ali", "source", 20);
        world.Tell("source", "ali", Stole, 1);
        world.SetTrust("ali", "source", 100);
        world.Tell("source", "ali", Innocent, 2);
        Assert.True(world.WouldDefend("ali", Stole));

        Assert.Empty(world.AdvanceDay(2));
        Assert.Equal(new[] { "ali>veli:" + Innocent }, Describe(world.AdvanceDay(3)));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void A_defender_uses_what_they_already_knew_even_if_someone_says_it_that_day(bool sawProof)
    {
        var world = Village("ali", "veli");
        world.AddRelationship("ali", "veli");
        world.SetAffection("ali", "baker", 100);
        if (sawProof)
            world.ShowProof("ali", Innocent);
        else
            world.SetBelief("ali", Innocent, 100);
        world.Tell("source", "ali", Stole, 1);
        world.Tell("source", "ali", Innocent, 2);

        Assert.Equal(new[] { "ali>veli:" + Innocent }, Describe(world.AdvanceDay(2)));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Proof_or_a_set_belief_replaces_being_talked_into_it_that_day(bool sawProof)
    {
        var world = Village("ali", "veli");
        world.AddRelationship("ali", "veli");
        world.SetAffection("ali", "baker", 100);
        world.SetTrust("ali", "source", 20);
        world.Tell("source", "ali", Stole, 1);
        world.SetTrust("ali", "source", 100);
        world.Tell("source", "ali", Innocent, 2);
        if (sawProof)
            world.ShowProof("ali", Innocent);
        else
            world.SetBelief("ali", Innocent, 90);

        Assert.Equal(new[] { "ali>veli:" + Innocent }, Describe(world.AdvanceDay(2)));
    }

    [Theory]
    [InlineData("ali", "veli")]
    [InlineData("veli", "ali")]
    public void People_say_what_they_thought_in_the_morning(string addedFirst, string addedSecond)
    {
        for (int seed = 0; seed < 20; seed++)
        {
            var world = SeededVillage(seed, addedFirst, addedSecond, "ayse");
            world.AddRelationship("ali", "veli");
            world.AddRelationship("ali", "ayse");
            world.SetTrust("ali", "source", 20);
            world.SetTrust("ali", "veli", 100);
            world.Tell("source", "ali", Stole, 1);
            world.Tell("source", "veli", Innocent, 1);

            string[] day = Describe(world.AdvanceDay(2));

            // Veli changes Ali's mind during the day, but Ali had already decided what to say.
            Assert.Equal(Stance.Disbelieves, world.GetBelief("ali", Stole).Stance);
            Assert.Equal(new[] { "ali>ayse:" + Stole, "ali>veli:" + Stole, "veli>ali:" + Innocent }, day);
        }
    }

    // The order of the conversations in a day
    [Theory]
    [InlineData("ali", "veli")]
    [InlineData("veli", "ali")]
    public void Nobody_has_the_first_word_because_they_were_added_first(string addedFirst, string addedSecond)
    {
        int convincedByAli = 0;
        for (int seed = 0; seed < 100; seed++)
        {
            var world = SeededVillage(seed, addedFirst, addedSecond, "listener");
            world.AddRelationship(addedFirst, "listener");
            world.AddRelationship(addedSecond, "listener");
            world.SetTrust("listener", "ali", 80);
            world.SetTrust("listener", "veli", 80);
            world.Tell("source", "ali", Stole, 1);
            world.Tell("source", "veli", Innocent, 1);

            Assert.Equal(2, world.AdvanceDay(2).Count);
            if (world.GetBelief("listener", Stole).Stance == Stance.Believes)
                convincedByAli++;
        }

        Assert.InRange(convincedByAli, 30, 70);
    }

    // 8. No repeats
    [Fact]
    public void Nobody_tells_the_same_claim_to_the_same_person_twice()
    {
        var world = Village("ali", "veli", "ayse");
        world.AddRelationship("ali", "veli");
        world.AddRelationship("ali", "ayse");
        world.Tell("source", "ali", Stole, 1);
        world.Tell("ali", "ayse", Stole, 1); // told by the game, counts as well

        var all = new List<Telling>();
        for (int day = 2; day <= 10; day++)
            all.AddRange(world.AdvanceDay(day));

        Assert.Equal(new[] { "ali>veli:" + Stole }, Describe(all));
    }

    [Fact]
    public void A_claim_is_not_returned_to_the_person_it_came_from()
    {
        var world = Village("ali", "veli");
        world.AddRelationship("ali", "veli");
        world.Tell("ali", "veli", Stole, 1);

        Assert.Empty(world.AdvanceDay(2));
    }

    [Theory]
    [InlineData("ali", "veli")]
    [InlineData("veli", "ali")]
    public void Two_people_do_not_tell_each_other_the_same_claim_on_the_same_day(string addedFirst, string addedSecond)
    {
        int toldByAli = 0;
        for (int seed = 0; seed < 100; seed++)
        {
            var world = SeededVillage(seed, addedFirst, addedSecond);
            world.AddRelationship("ali", "veli");
            world.Tell("source", "ali", Stole, 1);
            world.Tell("source", "veli", Stole, 1);

            Telling only = Assert.Single(world.AdvanceDay(2));
            if (only.SpeakerId == "ali")
                toldByAli++;
        }

        // Which of the two speaks does not depend on who was added first.
        Assert.InRange(toldByAli, 30, 70);
    }

    [Fact]
    public void Nobody_spreads_bad_words_about_themselves()
    {
        var world = Village("thief", "veli");
        world.AddClaim("thief-stole", Theft, "thief", Tone.Bad);
        world.AddRelationship("thief", "veli");
        world.ShowProof("thief", "thief-stole");
        world.Tell("source", "thief", "thief-stole", 1);

        Assert.Empty(world.AdvanceDay(2));
    }

    // 9. Same seed, same result on every machine
    private static string[] ToldWithSeed(int seed, bool addRelationshipsAgain = false)
    {
        var world = new KnowledgeWorld(new EngineSettings { EagernessDays = 0 }, seed);
        world.AddClaim(Stole, Theft);
        world.AddPerson("source");
        AddTalker(world, "ali");
        for (int i = 0; i < 10; i++)
        {
            AddTalker(world, i.ToString(), talkativeness: 0);
            world.AddRelationship("ali", i.ToString());
            if (addRelationshipsAgain)
            {
                world.AddRelationship("ali", i.ToString());
                world.AddRelationship(i.ToString(), "ali");
            }
        }
        world.Tell("source", "ali", Stole, 1);
        return new[] { 2, 3 }
            .Select(day => day + ":" + string.Concat(world.AdvanceDay(day).Select(t => t.ListenerId)))
            .ToArray();
    }

    // Calculated outside the engine with a separate SplitMix64, so another machine or .NET version must agree.
    [Theory]
    [InlineData(42, "2:12684", "3:570")]
    [InlineData(43, "2:98123", "3:54")]
    public void The_seed_decides_the_result(int seed, string dayTwo, string dayThree)
    {
        Assert.Equal(new[] { dayTwo, dayThree }, ToldWithSeed(seed));
        Assert.Equal(ToldWithSeed(seed), ToldWithSeed(seed));
    }

    [Fact]
    public void A_different_seed_can_give_a_different_result()
    {
        Assert.NotEqual(ToldWithSeed(42), ToldWithSeed(43));
    }
}
