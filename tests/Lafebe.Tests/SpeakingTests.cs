namespace Lafebe.Tests;

public class SpeakingTests
{
    private const string Theft = "theft";
    private const string Stole = "baker-stole";
    private const string Innocent = "baker-innocent";
    private const string OwnGuilt = "ali-stole";

    /// <summary>
    /// Ali tells everything he has to say to everyone he knows, which is only Veli at first.
    /// By default he is dishonest but has no motive to lie. "source" brings news from outside.
    /// </summary>
    private static KnowledgeWorld Village(int honesty = 10, int pride = 50, int affection = 50,
        EngineSettings? settings = null, int seed = 0)
    {
        settings ??= new EngineSettings();
        settings.TalkChance = 100;
        var world = new KnowledgeWorld(settings, seed);
        world.AddPerson("baker");
        world.AddPerson("source");
        world.AddPerson("ali", new Traits { Skepticism = 0, Talkativeness = 100, Honesty = honesty, Pride = pride });
        world.AddPerson("veli", new Traits { Skepticism = 0, Talkativeness = 0 });
        world.AddPerson("ayse", new Traits { Skepticism = 0, Talkativeness = 0 });
        world.AddClaim(Stole, Theft, "baker", Tone.Bad);
        world.AddClaim(Innocent, Theft, "baker", Tone.Good);
        world.AddClaim(OwnGuilt, Theft, "ali", Tone.Bad);
        world.AddContradiction(Stole, Innocent);
        world.AddContradiction(Stole, OwnGuilt);
        world.SetAffection("ali", "baker", affection);
        world.AddRelationship("ali", "veli");
        return world;
    }

    /// <summary>Ali has seen that the baker did not steal, then hears that he did.</summary>
    private static void HearsAndKnowsBetter(KnowledgeWorld world, string truth = Innocent)
    {
        world.ShowProof("ali", truth);
        world.Tell("source", "ali", Stole, 1);
        Assert.Equal(Stance.Disbelieves, world.GetBelief("ali", Stole).Stance);
    }

    private static void AssertSays(KnowledgeWorld world, SpeechKind kind, string? claim, LieMotive motive = LieMotive.None)
    {
        Speech speech = world.WhatWouldSay("ali", Stole);
        Assert.Equal((kind, claim, motive), (speech.Kind, speech.ClaimId, speech.Motive));
    }

    // The three motives
    [Fact]
    public void A_guilty_person_blames_someone_else()
    {
        var world = Village();
        HearsAndKnowsBetter(world, truth: OwnGuilt);

        AssertSays(world, SpeechKind.Lie, Stole, LieMotive.HideGuilt);
        Telling telling = Assert.Single(world.AdvanceDay(2));

        Assert.Equal(("ali", "veli", Stole), (telling.SpeakerId, telling.ListenerId, telling.ClaimId));
        Assert.True(telling.IsLie);
        Assert.Equal(LieMotive.HideGuilt, telling.Motive);
    }

    [Fact]
    public void Knowing_that_someone_else_is_guilty_is_not_a_motive()
    {
        var world = Village();
        world.AddPerson("miller");
        world.AddClaim("miller-stole", Theft, "miller", Tone.Bad);
        world.AddContradiction(Stole, "miller-stole");
        HearsAndKnowsBetter(world, truth: "miller-stole");

        AssertSays(world, SpeechKind.Silence, null);
    }

    [Fact]
    public void Being_accused_without_believing_it_is_not_guilt()
    {
        var world = Village();
        world.SetTrust("ali", "source", 10);
        world.Tell("source", "ali", OwnGuilt, 1);
        HearsAndKnowsBetter(world);
        Assert.NotEqual(Stance.Believes, world.GetBelief("ali", OwnGuilt).Stance);

        AssertSays(world, SpeechKind.Silence, null);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void A_proud_person_keeps_up_what_they_spread(bool toldByGame)
    {
        var world = Village(pride: 90);
        world.Tell("source", "ali", Stole, 1);
        if (toldByGame)
            world.Tell("ali", "veli", Stole, 2);
        else
            Assert.False(Assert.Single(world.AdvanceDay(2)).IsLie);
        world.AddRelationship("ali", "ayse");

        world.ShowProof("ali", Innocent);

        AssertSays(world, SpeechKind.Lie, Stole, LieMotive.SavePride);
        Telling telling = Assert.Single(world.AdvanceDay(3));
        Assert.Equal(("ayse", Stole, LieMotive.SavePride), (telling.ListenerId, telling.ClaimId, telling.Motive));
    }

    [Fact]
    public void A_proud_person_has_nothing_to_keep_up_if_they_did_not_spread_it()
    {
        var world = Village(pride: 90);
        HearsAndKnowsBetter(world);
        world.Tell("source", "veli", Stole, 1); // others did
        world.Tell("ali", "veli", Innocent, 1); // Ali spread something else

        AssertSays(world, SpeechKind.Silence, null);
        Assert.Empty(world.AdvanceDay(2));
    }

    [Fact]
    public void An_angry_person_lies_about_someone_they_dislike()
    {
        var world = Village(affection: 10);
        HearsAndKnowsBetter(world);

        AssertSays(world, SpeechKind.Lie, Stole, LieMotive.Anger);
        Assert.Equal(LieMotive.Anger, Assert.Single(world.AdvanceDay(2)).Motive);
    }

    // Honesty and thresholds
    [Theory]
    [InlineData(39, SpeechKind.Lie)]
    [InlineData(40, SpeechKind.Silence)]
    public void Only_dishonest_people_lie(int honesty, SpeechKind expected)
    {
        var guilty = Village(honesty);
        HearsAndKnowsBetter(guilty, truth: OwnGuilt);
        var proud = Village(honesty, pride: 90);
        HearsAndKnowsBetter(proud);
        proud.Tell("ali", "veli", Stole, 1);
        var angry = Village(honesty, affection: 0);
        HearsAndKnowsBetter(angry);

        foreach (var world in new[] { guilty, proud, angry })
            Assert.Equal(expected, world.WhatWouldSay("ali", Stole).Kind);
    }

    [Theory]
    [InlineData(70, LieMotive.SavePride)]
    [InlineData(69, LieMotive.None)]
    public void Pride_matters_from_70(int pride, LieMotive expected)
    {
        var world = Village(pride: pride);
        HearsAndKnowsBetter(world);
        world.Tell("ali", "veli", Stole, 1);

        Assert.Equal(expected, world.WhatWouldSay("ali", Stole).Motive);
    }

    [Theory]
    [InlineData(25, LieMotive.Anger)]
    [InlineData(26, LieMotive.None)]
    public void Anger_matters_up_to_affection_25(int affection, LieMotive expected)
    {
        var world = Village(affection: affection);
        HearsAndKnowsBetter(world);

        Assert.Equal(expected, world.WhatWouldSay("ali", Stole).Motive);
    }

    [Fact]
    public void The_settings_decide_the_limits()
    {
        var settings = new EngineSettings { LieBelowHonesty = 60, LieAtPride = 30, LieAtAffection = 45 };
        var proud = Village(honesty: 55, pride: 35, settings: settings);
        HearsAndKnowsBetter(proud);
        proud.Tell("ali", "veli", Stole, 1);
        var angry = Village(honesty: 55, pride: 20, affection: 45, settings: settings);
        HearsAndKnowsBetter(angry);

        Assert.Equal(LieMotive.SavePride, proud.WhatWouldSay("ali", Stole).Motive);
        Assert.Equal(LieMotive.Anger, angry.WhatWouldSay("ali", Stole).Motive);
    }

    // Which motive counts
    [Fact]
    public void Guilt_comes_before_pride_and_pride_before_anger()
    {
        var all = Village(pride: 90, affection: 0);
        HearsAndKnowsBetter(all, truth: OwnGuilt);
        all.Tell("ali", "veli", Stole, 1);
        var proudAndAngry = Village(pride: 90, affection: 0);
        HearsAndKnowsBetter(proudAndAngry);
        proudAndAngry.Tell("ali", "veli", Stole, 1);

        Assert.Equal(LieMotive.HideGuilt, all.WhatWouldSay("ali", Stole).Motive);
        Assert.Equal(LieMotive.SavePride, proudAndAngry.WhatWouldSay("ali", Stole).Motive);
    }

    [Theory]
    [InlineData(LieMotive.HideGuilt)]
    [InlineData(LieMotive.SavePride)]
    public void Guilt_and_pride_are_stronger_than_affection(LieMotive motive)
    {
        var world = Village(pride: motive == LieMotive.SavePride ? 90 : 50, affection: 100);
        HearsAndKnowsBetter(world, truth: motive == LieMotive.HideGuilt ? OwnGuilt : Innocent);
        if (motive == LieMotive.SavePride)
            world.Tell("ali", "ayse", Stole, 1);

        AssertSays(world, SpeechKind.Lie, Stole, motive);
        Assert.False(world.WouldDefend("ali", Stole));
        Assert.Equal(new[] { Stole }, world.AdvanceDay(2).Select(telling => telling.ClaimId));
    }

    // No motive or honest: the older rules
    [Fact]
    public void A_dishonest_person_without_a_motive_does_not_lie()
    {
        var indifferentToBaker = Village();
        HearsAndKnowsBetter(indifferentToBaker);
        var friend = Village(affection: 90);
        HearsAndKnowsBetter(friend);

        AssertSays(indifferentToBaker, SpeechKind.Silence, null);
        Assert.Empty(indifferentToBaker.AdvanceDay(2));
        AssertSays(friend, SpeechKind.CounterClaim, Innocent);
        Assert.True(friend.WouldDefend("ali", Stole));
    }

    [Theory]
    [InlineData(90, SpeechKind.CounterClaim)]
    [InlineData(55, SpeechKind.Silence)]
    public void After_learning_the_truth_an_honest_spreader_corrects_it_and_one_in_between_is_silent(
        int honesty, SpeechKind expected)
    {
        var world = Village(honesty, pride: 90, affection: 10);
        world.Tell("source", "ali", Stole, 1);
        Assert.Equal(new[] { Stole }, world.AdvanceDay(2).Select(telling => telling.ClaimId));

        world.ShowProof("ali", Innocent);

        AssertSays(world, expected, expected == SpeechKind.Silence ? null : Innocent);
        IReadOnlyList<Telling> day = world.AdvanceDay(3);
        Assert.Equal(expected == SpeechKind.Silence ? Array.Empty<string>() : new[] { Innocent },
            day.Select(telling => telling.ClaimId));
        Assert.DoesNotContain(day, telling => telling.IsLie);
    }

    // What is not a lie
    [Theory]
    [InlineData(100, Stance.Believes)]
    [InlineData(10, Stance.Undecided)]
    public void Repeating_what_one_believes_or_cannot_decide_is_not_a_lie(int trust, Stance stance)
    {
        var world = Village(pride: 100, affection: 0);
        world.SetTrust("ali", "source", trust);
        Assert.Equal(stance, world.Tell("source", "ali", Stole, 1).Stance);

        AssertSays(world, SpeechKind.Claim, Stole);
        Assert.False(Assert.Single(world.AdvanceDay(2)).IsLie);
    }

    [Fact]
    public void Words_chosen_in_good_faith_do_not_become_a_lie_during_the_day()
    {
        for (int seed = 0; seed < 20; seed++)
        {
            // With this setting a neutral person counts as angry.
            var world = Village(settings: new EngineSettings { LieAtAffection = 50 }, seed: seed);
            world.AddPerson("witness", new Traits { Talkativeness = 100 });
            world.AddRelationship("witness", "ali");
            world.SetTrust("ali", "source", 20);
            world.SetTrust("ali", "witness", 100);
            world.Tell("source", "ali", Stole, 1);
            world.ShowProof("witness", Innocent);
            world.Tell("source", "witness", Innocent, 1);

            Telling toVeli = world.AdvanceDay(2).Single(telling => telling.ListenerId == "veli");

            Assert.Equal(Stance.Disbelieves, world.GetBelief("ali", Stole).Stance);
            Assert.False(toVeli.IsLie);
            Assert.Equal(LieMotive.Anger, world.WhatWouldSay("ali", Stole).Motive);
        }
    }

    [Fact]
    public void Only_bad_claims_about_a_person_are_lied_about()
    {
        var world = Village(pride: 100, affection: 0);
        world.AddClaim("rain", Theft);
        world.AddClaim("sun", Theft);
        world.AddContradiction("rain", "sun");
        foreach (string claim in new[] { Innocent, "rain" })
        {
            world.Tell("source", "ali", claim, 1);
            world.Tell("ali", "ayse", claim, 1);
        }

        world.ShowProof("ali", Stole);
        world.ShowProof("ali", "sun");

        Assert.Equal(SpeechKind.Silence, world.WhatWouldSay("ali", Innocent).Kind);
        Assert.Equal(SpeechKind.Silence, world.WhatWouldSay("ali", "rain").Kind);
        Assert.Empty(world.AdvanceDay(2));
    }

    // Nobody invents anything.
    [Fact]
    public void A_person_can_only_lie_with_a_claim_they_heard()
    {
        var world = Village(pride: 100, affection: 0);
        world.ShowProof("ali", OwnGuilt);
        AssertSays(world, SpeechKind.Silence, null);

        // Known, rejected, even spread by the game, but never heard from anybody.
        world.SetBelief("ali", Stole, 0);
        world.Tell("ali", "ayse", Stole, 1);

        AssertSays(world, SpeechKind.Silence, null);
        Assert.Empty(world.AdvanceDay(2));
    }

    [Fact]
    public void Someone_who_never_heard_the_claim_does_not_defend_against_it_either()
    {
        var world = Village(affection: 100);
        world.SetBelief("ali", Stole, 0);
        world.SetBelief("ali", Innocent, 100);
        Assert.Equal(Stance.Disbelieves, world.GetBelief("ali", Stole).Stance);

        AssertSays(world, SpeechKind.Silence, null);
    }

    // A liar sticks to the lie.
    [Fact]
    public void A_liar_does_not_tell_the_truth_as_well()
    {
        var world = Village(affection: 10);
        world.SetTrust("ali", "source", 100);
        world.SetTrust("ali", "baker", 100);
        world.SetTrust("ali", "ayse", 10);
        world.Tell("source", "ali", Innocent, 1);
        world.Tell("baker", "ali", Innocent, 1);
        world.Tell("ayse", "ali", Stole, 1);
        Assert.Equal(Stance.Believes, world.GetBelief("ali", Innocent).Stance);

        Speech aboutInnocence = world.WhatWouldSay("ali", Innocent);
        Telling telling = Assert.Single(world.AdvanceDay(2));

        Assert.Equal((SpeechKind.Lie, Stole, LieMotive.Anger),
            (aboutInnocence.Kind, aboutInnocence.ClaimId, aboutInnocence.Motive));
        Assert.Equal((Stole, LieMotive.Anger), (telling.ClaimId, telling.Motive));
    }

    [Fact]
    public void Of_two_contradicting_lies_only_the_first_learned_is_told()
    {
        var world = Village();
        foreach (string claim in new[] { "veli-stole", "ayse-stole" })
        {
            world.AddClaim(claim, Theft, claim.Split('-')[0], Tone.Bad);
            world.AddContradiction(claim, OwnGuilt);
        }
        world.AddContradiction(Stole, "veli-stole");
        world.AddContradiction("veli-stole", "ayse-stole");
        world.ShowProof("ali", OwnGuilt);
        foreach (string claim in new[] { Stole, "veli-stole", "ayse-stole" })
            world.Tell("source", "ali", claim, 1);

        Assert.Equal(Stole, world.WhatWouldSay("ali", "veli-stole").ClaimId);
        // The third one contradicts only the second, which he does not tell.
        Assert.Equal(new[] { "ayse-stole", Stole },
            world.AdvanceDay(2).Select(telling => telling.ClaimId).OrderBy(claim => claim, StringComparer.Ordinal));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void A_liar_does_not_defend_a_friend_with_something_that_exposes_the_lie(bool hasAnotherAnswer)
    {
        var world = Village(affection: 0);
        world.AddClaim("ayse-lied", Theft, "ayse", Tone.Bad);
        world.AddClaim("ayse-honest", Theft, "ayse", Tone.Good);
        world.AddContradiction("ayse-lied", Innocent);
        world.AddContradiction("ayse-lied", "ayse-honest");
        world.SetAffection("ali", "ayse", 100);
        HearsAndKnowsBetter(world);
        if (hasAnotherAnswer)
            world.SetBelief("ali", "ayse-honest", 90);
        world.Tell("source", "ali", "ayse-lied", 1);
        Assert.True(world.WouldDefend("ali", "ayse-lied"));

        Assert.Equal(hasAnotherAnswer ? "ayse-honest" : null, world.WhatWouldSay("ali", "ayse-lied").ClaimId);
    }

    [Fact]
    public void A_lie_about_something_unimportant_does_not_replace_an_important_truth()
    {
        var world = Village(affection: 0);
        world.AddClaim("gossip", "small-talk", "baker", Tone.Bad);
        world.AddContradiction("gossip", Innocent);
        world.SetImportance("ali", "small-talk", 5);
        world.ShowProof("ali", Innocent);
        world.Tell("source", "ali", "gossip", 1);
        world.Tell("source", "ali", Innocent, 1);

        Assert.Equal((SpeechKind.Claim, Innocent),
            (world.WhatWouldSay("ali", Innocent).Kind, world.WhatWouldSay("ali", Innocent).ClaimId));
    }

    // What was learned today does not make a liar today.
    [Fact]
    public void Someone_talked_into_the_truth_today_lies_from_tomorrow()
    {
        var world = Village(pride: 90);
        world.AddRelationship("ali", "ayse");
        world.SetTrust("ali", "source", 20);
        world.Tell("source", "ali", Stole, 1);
        world.Tell("ali", "veli", Stole, 1);
        AssertSays(world, SpeechKind.Claim, Stole);
        world.SetTrust("ali", "source", 100);
        world.Tell("source", "ali", Innocent, 2);

        Assert.Empty(world.AdvanceDay(2));
        AssertSays(world, SpeechKind.Lie, Stole, LieMotive.SavePride);
        Assert.Equal(LieMotive.SavePride, Assert.Single(world.AdvanceDay(3)).Motive);
    }

    [Fact]
    public void Someone_talked_into_their_own_guilt_today_still_defends_today()
    {
        var world = Village(affection: 100);
        HearsAndKnowsBetter(world);
        world.SetTrust("ali", "source", 100);
        world.SetTrust("ali", "ayse", 100);
        world.Tell("source", "ali", OwnGuilt, 2);
        Assert.Equal(Stance.Believes, world.Tell("ayse", "ali", OwnGuilt, 2).Stance);

        Telling telling = Assert.Single(world.AdvanceDay(2));

        Assert.Equal((Innocent, false), (telling.ClaimId, telling.IsLie));
        AssertSays(world, SpeechKind.Lie, Stole, LieMotive.HideGuilt);
    }

    [Fact]
    public void A_claim_heard_today_does_not_keep_the_truth_back_yet()
    {
        var world = Village(affection: 0);
        world.ShowProof("ali", Innocent);
        world.Tell("source", "ali", Innocent, 1);
        world.Tell("source", "ali", Stole, 2);

        Assert.Equal(new[] { Innocent }, world.AdvanceDay(2).Select(telling => telling.ClaimId));
    }

    // Claims about oneself
    [Theory]
    [InlineData(LieMotive.HideGuilt)]
    [InlineData(LieMotive.SavePride)]
    public void No_motive_keeps_people_from_defending_themselves(LieMotive motive)
    {
        var world = Village(pride: 100);
        world.AddClaim("ali-lied", Theft, "ali", Tone.Bad);
        world.AddClaim("ali-honest", Theft, "ali", Tone.Good);
        world.AddContradiction("ali-lied", "ali-honest");
        world.AddContradiction("ali-lied", OwnGuilt);
        world.SetBelief("ali", "ali-honest", 100);
        if (motive == LieMotive.HideGuilt)
            world.SetBelief("ali", OwnGuilt, 80);
        if (motive == LieMotive.SavePride)
            world.Tell("ali", "ayse", "ali-lied", 1);
        world.Tell("source", "ali", "ali-lied", 1);

        Speech speech = world.WhatWouldSay("ali", "ali-lied");

        Assert.Equal((SpeechKind.CounterClaim, "ali-honest"), (speech.Kind, speech.ClaimId));
        Assert.True(world.WouldDefend("ali", "ali-lied"));
        Assert.Equal(new[] { "ali-honest" }, world.AdvanceDay(2).Select(telling => telling.ClaimId));
    }

    // The listener
    [Fact]
    public void A_lie_works_on_the_listener_like_any_other_words()
    {
        var lying = Village(affection: 0);
        HearsAndKnowsBetter(lying);
        var sincere = Village(affection: 0);
        sincere.Tell("source", "ali", Stole, 1);

        Telling lie = Assert.Single(lying.AdvanceDay(2));
        Telling truth = Assert.Single(sincere.AdvanceDay(2));

        Assert.True(lie.IsLie);
        Assert.False(truth.IsLie);
        Assert.Equal(Stance.Believes, lie.Reaction.Stance);
        Assert.Equal(truth.Reaction.Stance, lie.Reaction.Stance);
        Assert.Equal(truth.Reaction.Intensity, lie.Reaction.Intensity);
        Assert.Equal(sincere.GetBelief("veli", Stole).Strength, lying.GetBelief("veli", Stole).Strength);
        Assert.Equal(sincere.GetAffection("veli", "baker"), lying.GetAffection("veli", "baker"));
    }

    // The rules of spreading hold for lies as well.
    [Fact]
    public void A_lie_is_not_repeated_or_returned()
    {
        var world = Village(affection: 0);
        world.AddRelationship("ali", "ayse");
        world.Tell("veli", "ali", Stole, 1);
        world.ShowProof("ali", Innocent);

        Assert.Equal(new[] { "ayse" }, world.AdvanceDay(2).Select(telling => telling.ListenerId));
        Assert.Empty(world.AdvanceDay(3));
    }

    [Fact]
    public void A_lie_waits_for_the_day_after_the_claim_was_heard()
    {
        var world = Village(affection: 0);
        world.ShowProof("ali", Innocent);
        world.Tell("source", "ali", Stole, 2);

        Assert.Empty(world.AdvanceDay(2));
        Assert.True(Assert.Single(world.AdvanceDay(3)).IsLie);
    }

    [Fact]
    public void Someone_who_does_not_care_does_not_lie()
    {
        var world = Village(pride: 100, affection: 0);
        HearsAndKnowsBetter(world, truth: OwnGuilt);
        world.Tell("ali", "ayse", Stole, 1);
        world.SetImportance("ali", Theft, 5);

        AssertSays(world, SpeechKind.Silence, null);
        Assert.Empty(world.AdvanceDay(2));
    }

    [Fact]
    public void Nobody_speaks_badly_of_themselves_even_to_hide_something()
    {
        var world = Village(pride: 100);
        world.AddClaim("ali-lied", Theft, "ali", Tone.Bad);
        world.AddContradiction("ali-lied", OwnGuilt);
        world.Tell("source", "ali", "ali-lied", 1);
        world.Tell("source", "ali", OwnGuilt, 1);
        world.ShowProof("ali", OwnGuilt);

        Assert.Equal(SpeechKind.Silence, world.WhatWouldSay("ali", "ali-lied").Kind);
        Assert.Equal(SpeechKind.Silence, world.WhatWouldSay("ali", OwnGuilt).Kind);
        Assert.Empty(world.AdvanceDay(2));
    }

    // Asking
    [Fact]
    public void Asking_does_not_change_what_happens()
    {
        string[] Play(bool ask)
        {
            var world = Village(affection: 0, settings: new EngineSettings());
            world.AddRelationship("ali", "ayse");
            HearsAndKnowsBetter(world);
            for (int i = 0; ask && i < 5; i++)
                world.WhatWouldSay("ali", Stole);
            return world.AdvanceDay(2).Select(t => $"{t.SpeakerId}>{t.ListenerId}:{t.ClaimId}:{t.Motive}").ToArray();
        }

        Assert.Equal(2, Play(ask: false).Length);
        Assert.Equal(Play(ask: false), Play(ask: true));
    }

    // Defending against two accusations with the same words is one thing to say, not two chances to say it.
    [Fact]
    public void One_answer_to_two_accusations_is_told_as_often_as_to_one()
    {
        string[] Play(int seed, params string[] accusations)
        {
            var world = new KnowledgeWorld(seed: seed);
            world.AddPerson("baker");
            world.AddPerson("source");
            world.AddPerson("ali", new Traits { Talkativeness = 100 });
            world.AddClaim(Innocent, Theft, "baker", Tone.Good);
            foreach (string accusation in new[] { Stole, "baker-lied" })
            {
                world.AddClaim(accusation, Theft, "baker", Tone.Bad);
                world.AddContradiction(accusation, Innocent);
            }
            for (int i = 0; i < 10; i++)
            {
                world.AddPerson("listener" + i, new Traits { Talkativeness = 0 });
                world.AddRelationship("ali", "listener" + i);
            }
            world.SetAffection("ali", "baker", 100);
            world.ShowProof("ali", Innocent);
            foreach (string accusation in accusations)
                world.Tell("source", "ali", accusation, 1);
            return world.AdvanceDay(2).Select(telling => $"{telling.ListenerId}:{telling.ClaimId}").ToArray();
        }

        for (int seed = 0; seed < 20; seed++)
            Assert.Equal(Play(seed, Stole), Play(seed, Stole, "baker-lied"));
    }

    [Fact]
    public void Asking_counts_what_was_learned_today()
    {
        var world = Village(affection: 100);
        world.SetTrust("ali", "source", 20);
        world.Tell("source", "ali", Stole, 1);
        world.SetTrust("ali", "source", 100);
        world.Tell("source", "ali", Innocent, 2);

        AssertSays(world, SpeechKind.CounterClaim, Innocent);
        Assert.Empty(world.AdvanceDay(2));
    }
}
