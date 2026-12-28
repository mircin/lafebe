namespace Lafebe.Tests;

/// <summary>
/// How long people go on telling something by themselves. Ali knows four hundred people and is as talkative as can be, so
/// the share of them who are told in one day is how much Ali still wants to tell it.
/// </summary>
public class EagernessTests
{
    private const string Topic = "bread";
    private const string Stole = "baker-stole";
    private const string Innocent = "baker-innocent";
    private const int Listeners = 400;

    private static EngineSettings Fading(int days = 0, int perTeller = 0) =>
        new() { TalkChance = 100, EagernessDays = days, EagernessDropPerTeller = perTeller };

    private static KnowledgeWorld Village(EngineSettings settings, int exaggeration = 0, int honesty = 100, string speaker = "ali")
    {
        var world = new KnowledgeWorld(settings, seed: 1);
        foreach (string person in new[] { "ali", "baker" })
        {
            world.AddPerson(person, new Traits { Talkativeness = 100, Honesty = honesty, Skepticism = 0 });
            world.SetPersonText(person, person);
        }
        for (int i = 1; i <= 6; i++)
        {
            world.AddPerson("source" + i);
            world.SetPersonText("source" + i, "Source " + i);
        }
        for (int i = 0; i < Listeners; i++)
        {
            world.AddPerson("listener" + i);
            world.SetPersonText("listener" + i, "Listener " + i);
            world.AddRelationship(speaker, "listener" + i);
        }
        world.AddClaim(Stole, Topic, "baker", Tone.Bad, exaggeration);
        world.AddClaim(Innocent, Topic, "baker", Tone.Good);
        world.AddContradiction(Stole, Innocent);
        return world;
    }

    /// <summary>Percent of the listeners who are told the claim that day.</summary>
    private static int Share(KnowledgeWorld world, int day, string claim = Stole) =>
        world.AdvanceDay(day).Count(telling => telling.ClaimId == claim) * 100 / Listeners;

    private static void AssertAbout(int expected, int share)
    {
        if (expected is 0 or 100)
            Assert.Equal(expected, share);
        else
            Assert.InRange(share, expected - 8, expected + 8);
    }

    // Getting old
    [Theory]
    [InlineData(2, 100)]
    [InlineData(3, 75)]
    [InlineData(4, 50)]
    [InlineData(5, 25)]
    [InlineData(6, 0)]
    [InlineData(int.MaxValue, 0)]
    public void The_wish_to_tell_sinks_evenly_from_the_first_day_on(int day, int expected)
    {
        KnowledgeWorld world = Village(Fading(days: 4));
        world.Tell("source1", "ali", Stole, 1);
        AssertAbout(expected, Share(world, day));
    }

    [Theory]
    [InlineData(2, 100)]
    [InlineData(3, 67)]
    [InlineData(4, 34)]
    [InlineData(5, 0)]
    public void Without_settings_something_ordinary_is_told_for_three_days(int day, int expected)
    {
        KnowledgeWorld world = Village(new EngineSettings { TalkChance = 100 });
        world.Tell("source1", "ali", Stole, 1);
        AssertAbout(expected, Share(world, day));
    }

    [Theory]
    [InlineData(25, 0, 3, 50)]
    [InlineData(25, 0, 4, 0)]
    [InlineData(50, 0, 4, 50)]
    [InlineData(100, 0, 4, 75)]
    [InlineData(100, 0, 6, 50)]
    [InlineData(50, 50, 6, 50)]
    [InlineData(100, 100, 10, 50)]
    [InlineData(100, 100, 18, 0)]
    public void What_matters_to_them_or_is_astonishing_lives_longer(int importance, int exaggeration, int day, int expected)
    {
        KnowledgeWorld world = Village(Fading(days: 4), exaggeration);
        world.SetImportance("ali", Topic, importance);
        world.Tell("source1", "ali", Stole, 1);
        AssertAbout(expected, Share(world, day));
    }

    [Fact]
    public void What_does_not_interest_them_at_all_is_told_for_one_day_at_most()
    {
        foreach (int day in new[] { 2, 3 })
        {
            EngineSettings settings = Fading(days: 4);
            settings.CareAt = 0;
            KnowledgeWorld world = Village(settings);
            world.SetImportance("ali", Topic, 0);
            world.Tell("source1", "ali", Stole, 1);
            Assert.Equal(day == 2 ? 100 : 0, Share(world, day));
        }
    }

    [Fact]
    public void Later_news_of_the_same_does_not_make_it_young_again()
    {
        KnowledgeWorld world = Village(Fading(days: 4));
        world.SetTrust("ali", "source1", 100);
        world.Tell("source1", "ali", Stole, 1);
        world.Tell("source2", "ali", Stole, 5);
        Assert.Equal(0, Share(world, 6));
    }

    // Coming to believe it later
    [Fact]
    public void Whoever_is_convinced_later_begins_then()
    {
        KnowledgeWorld world = Village(Fading(days: 4));
        world.SetTrust("ali", "source1", 20);
        world.SetTrust("ali", "source2", 100);
        world.Tell("source1", "ali", Stole, 1);
        Assert.Equal(Stance.Undecided, world.GetBelief("ali", Stole).Stance);
        world.Tell("source2", "ali", Stole, 9);
        Assert.Equal(Stance.Believes, world.GetBelief("ali", Stole).Stance);
        AssertAbout(75, Share(world, 11));
    }

    // A game may tell somebody something with the date of a day that has not passed yet.
    [Fact]
    public void Being_convinced_on_a_later_date_does_no_harm()
    {
        KnowledgeWorld world = Village(Fading(days: 4, perTeller: 20));
        world.SetTrust("ali", "source1", 20);
        world.SetTrust("ali", "source2", 100);
        world.Tell("source1", "ali", Stole, 1);
        world.Tell("source2", "ali", Stole, int.MaxValue);
        world.Tell("source3", "ali", Stole, int.MaxValue);
        AssertAbout(80, Share(world, 5));
    }

    [Theory]
    [InlineData(Stole)]
    [InlineData(Innocent)]
    public void Whoever_sees_proof_has_something_to_tell_again(string claim)
    {
        KnowledgeWorld world = Village(Fading(days: 4));
        world.Tell("source1", "ali", Stole, 1);
        Assert.Empty(world.AdvanceDay(20));
        world.ShowProof("ali", claim);
        world = KnowledgeWorld.Load(world.Save());
        AssertAbout(75, Share(world, 22, claim));
        Assert.Empty(world.AdvanceDay(26));
    }

    [Fact]
    public void Whoever_heard_it_from_many_and_then_sees_proof_begins_anew()
    {
        foreach (string claim in new[] { Stole, Innocent })
        {
            foreach (bool dayPassed in new[] { false, true })
            {
                KnowledgeWorld world = Village(Fading(perTeller: 20));
                for (int i = 1; i <= 6; i++)
                {
                    world.SetTrust("ali", "source" + i, 0);
                    world.Tell("source" + i, "ali", Stole, 1);
                    world.Tell("source" + i, "ali", Innocent, 1);
                }
                Assert.False(world.MightTalk("ali", 2));
                if (dayPassed)
                    Assert.Empty(world.AdvanceDay(2));
                world.ShowProof("ali", claim);
                world = KnowledgeWorld.Load(world.Save());
                Assert.True(world.MightTalk("ali", 3));
                Assert.Equal(100, Share(world, 3, claim));
            }
        }
    }

    [Fact]
    public void After_the_proof_further_people_count_again()
    {
        KnowledgeWorld world = Village(Fading(perTeller: 20));
        for (int i = 1; i <= 3; i++)
            world.Tell("source" + i, "ali", Stole, 1);
        world.ShowProof("ali", Stole);
        for (int i = 4; i <= 6; i++)
            world.Tell("source" + i, "ali", Stole, 1);
        AssertAbout(60, Share(world, 2));
    }

    [Fact]
    public void Those_who_did_not_convince_them_do_not_count()
    {
        KnowledgeWorld world = Village(Fading(perTeller: 100));
        for (int i = 1; i <= 3; i++)
        {
            world.SetTrust("ali", "source" + i, 1);
            world.Tell("source" + i, "ali", Stole, 1);
        }
        Assert.False(world.MightTalk("ali", 2));
        world.SetTrust("ali", "source4", 100);
        world.Tell("source4", "ali", Stole, 1);
        Assert.Equal(Stance.Believes, world.GetBelief("ali", Stole).Stance);
        Assert.Equal(100, Share(world, 2));
    }

    [Fact]
    public void Asking_whether_somebody_might_talk_changes_nothing()
    {
        KnowledgeWorld world = Village(Fading(days: 4));
        world.AddPerson("silent", new Traits { Talkativeness = 0 });
        world.AddRelationship("silent", "listener0");
        world.Tell("source1", "ali", Stole, 1);
        world.Tell("source1", "silent", Stole, 1);
        string before = world.Save();
        Assert.Equal((false, true, true, false), (world.MightTalk("ali", 1), world.MightTalk("ali", 2), world.MightTalk("ali", 5), world.MightTalk("ali", 6)));
        Assert.False(world.MightTalk("silent", 2));
        Assert.False(world.MightTalk("source1", 2));
        Assert.Equal(before, world.Save());
        // Everybody they know has been told.
        Assert.Equal(100, Share(world, 2));
        Assert.False(world.MightTalk("ali", 3));
    }

    // Everybody knows
    [Theory]
    [InlineData(1, 100)]
    [InlineData(2, 80)]
    [InlineData(4, 40)]
    [InlineData(6, 0)]
    public void Each_further_person_who_tells_it_takes_a_share_away(int tellers, int expected)
    {
        KnowledgeWorld world = Village(Fading(perTeller: 20));
        for (int i = 1; i <= tellers; i++)
        {
            world.Tell("source" + i, "ali", Stole, 1);
            world.Tell("source" + i, "ali", Stole, 1);
        }
        AssertAbout(expected, Share(world, 2));
        Assert.Equal(20, new EngineSettings().EagernessDropPerTeller);
    }

    [Fact]
    public void Somebody_who_calls_it_a_lie_shows_too_that_it_is_known()
    {
        KnowledgeWorld world = Village(Fading(perTeller: 100), speaker: "baker");
        world.AddRelationship("ali", "baker");
        world.AddRelationship("ali", "listener0");
        world.SetTrust("ali", "baker", 0);
        world.ShowProof("baker", Innocent);
        world.Tell("source1", "baker", Stole, 1);
        Assert.Contains(world.AdvanceDay(2), telling => telling.ListenerId == "ali" && telling.DeniedClaimId == Stole);
        world.SetTrust("ali", "source2", 1);
        world.Tell("source2", "ali", Stole, 2);
        Assert.Equal(SpeechKind.Claim, world.WhatWouldSay("ali", Stole).Kind);
        Assert.DoesNotContain(world.AdvanceDay(3), telling => telling.SpeakerId == "ali" && telling.ClaimId == Stole);
    }

    [Fact]
    public void Age_and_tellers_add_up()
    {
        KnowledgeWorld world = Village(Fading(days: 4, perTeller: 20));
        world.Tell("source1", "ali", Stole, 1);
        world.Tell("source2", "ali", Stole, 2);
        AssertAbout(55, Share(world, 3));
    }

    // Who does not tire
    [Fact]
    public void Whoever_defends_themselves_does_not_tire_and_whoever_defends_somebody_else_does()
    {
        foreach (string person in new[] { "baker", "ali" })
        {
            KnowledgeWorld world = Village(Fading(days: 4, perTeller: 100), speaker: person);
            world.SetBelief(person, Innocent, 100);
            world.Tell("source1", person, Stole, 1);
            world.Tell("source2", person, Innocent, 1);
            world.Tell("source3", person, Innocent, 1);
            Speech speech = world.WhatWouldSay(person, Stole);
            Assert.Equal((SpeechKind.CounterClaim, Innocent), (speech.Kind, speech.ClaimId));
            Assert.Equal(person == "baker" ? 100 : 0, Share(world, 50, Innocent));
        }
    }

    [Fact]
    public void An_answer_is_as_old_as_the_accusation()
    {
        KnowledgeWorld world = Village(Fading(days: 4));
        world.SetBelief("ali", Innocent, 100);
        world.Tell("source1", "ali", Innocent, 1);
        world.Tell("source2", "ali", Stole, 30);
        AssertAbout(75, Share(world, 32, Innocent));
        Assert.Empty(world.AdvanceDay(36));
    }

    [Fact]
    public void Whoever_lies_for_a_reason_does_not_tire()
    {
        KnowledgeWorld world = Village(Fading(days: 4, perTeller: 100), honesty: 0);
        world.SetAffection("ali", "baker", 0);
        world.SetBelief("ali", Innocent, 100);
        world.Tell("source1", "ali", Stole, 1);
        world.Tell("source2", "ali", Stole, 1);
        world.SetBelief("ali", Innocent, 100);
        IReadOnlyList<Telling> day = world.AdvanceDay(50);
        Assert.Equal(Listeners, day.Count);
        Assert.All(day, telling => Assert.Equal((Stole, LieMotive.Anger), (telling.ClaimId, telling.Motive)));
    }

    // What stays
    [Fact]
    public void Whoever_is_asked_still_says_it_and_nothing_else_about_them_changes()
    {
        KnowledgeWorld world = Village(new EngineSettings { TalkChance = 100 });
        world.SetClaimText(Stole, "The baker stole.");
        world.SetTrust("ali", "source1", 100);
        world.Tell("source1", "ali", Stole, 1);
        string text = world.DescribeCharacter("ali"), open = world.DescribeOpenly("ali");
        int strength = world.GetBelief("ali", Stole).Strength;

        Assert.Empty(world.AdvanceDay(50));
        Speech speech = world.WhatWouldSay("ali", Stole);
        Assert.Equal((SpeechKind.Claim, Stole), (speech.Kind, speech.ClaimId));
        Assert.Equal((text, open), (world.DescribeCharacter("ali"), world.DescribeOpenly("ali")));
        Assert.Equal((strength, 100), (world.GetBelief("ali", Stole).Strength, world.GetTrust("ali", "source1")));
    }

    [Fact]
    public void Whoever_keeps_a_secret_says_as_little_as_before_and_looks_the_same()
    {
        KnowledgeWorld world = Village(new EngineSettings { TalkChance = 100, TellSecretsAtTalkativeness = 100 });
        world.AddPerson("quiet", new Traits { Talkativeness = 90 });
        world.AddRelationship("quiet", "listener0");
        world.SetPersonText("quiet", "Quiet");
        world.AddClaim("leaves", "inn");
        world.SetClaimText("leaves", "The baker leaves.");
        world.SetSecret("leaves", "baker");
        world.Tell("baker", "quiet", "leaves", 1);
        string text = world.DescribeCharacter("quiet"), open = world.DescribeOpenly("quiet");
        for (int day = 2; day <= 20; day++)
            Assert.DoesNotContain(world.AdvanceDay(day), telling => telling.SpeakerId == "quiet");
        Assert.Equal(SpeechKind.Silence, world.WhatWouldSay("quiet", "leaves").Kind);
        Assert.Equal((text, open), (world.DescribeCharacter("quiet"), world.DescribeOpenly("quiet")));
        Assert.DoesNotContain("leaves", open);
    }

    // Switching it off
    [Fact]
    public void Switched_off_nobody_ever_tires()
    {
        KnowledgeWorld world = Village(Fading());
        for (int i = 1; i <= 6; i++)
            world.Tell("source" + i, "ali", Stole, i);
        Assert.Equal(100, Share(world, 100_000));
    }

    [Fact]
    public void A_world_that_was_saved_in_between_goes_on_the_same()
    {
        KnowledgeWorld world = Village(Fading(days: 7, perTeller: 13));
        world.Tell("source1", "ali", Stole, 1);
        world.Tell("source2", "ali", Stole, 2);
        world.AdvanceDay(3);
        KnowledgeWorld loaded = KnowledgeWorld.Load(world.Save());
        for (int day = 4; day <= 12; day++)
        {
            string[] Told(KnowledgeWorld one) => one.AdvanceDay(day).Select(telling => $"{telling.SpeakerId} {telling.ListenerId}").ToArray();
            Assert.Equal(Told(world), Told(loaded));
        }
        Assert.Contains("setting EagernessDays 7\nsetting EagernessDropPerTeller 13\n", loaded.Save());
    }
}
