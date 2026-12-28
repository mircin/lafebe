namespace Lafebe.Tests;

/// <summary>Who defends somebody also mentions the accusation, and nobody is told how good they are.</summary>
public class DefendingTests
{
    private const string Theft = "theft";
    private const string Stole = "baker-stole";
    private const string Honest = "baker-honest";
    private const string GuardStole = "guard-stole";

    /// <summary>
    /// Everybody tells everything they are willing to tell. Zeynep loves the baker and heard from outside that the
    /// baker stole. They talk to Idris, who thinks nothing yet, and to the baker.
    /// </summary>
    private static KnowledgeWorld Village(int idrisTrust = 100, int zeynepTalkativeness = 100)
    {
        var world = new KnowledgeWorld(new EngineSettings { TalkChance = 100, EagernessDays = 0 });
        world.AddPerson("baker", new Traits { Talkativeness = 0 });
        world.AddPerson("guard", new Traits { Talkativeness = 0 });
        world.AddPerson("source");
        world.AddPerson("zeynep", new Traits { Talkativeness = zeynepTalkativeness, Honesty = 60 });
        world.AddPerson("idris", new Traits { Talkativeness = 100, Skepticism = 0, Honesty = 60 });
        world.AddPerson("cemal", new Traits { Talkativeness = 100, Skepticism = 0, Honesty = 60 });
        world.AddClaim(Stole, Theft, "baker", Tone.Bad);
        world.AddClaim(Honest, Theft, "baker", Tone.Good);
        world.AddClaim(GuardStole, Theft, "guard", Tone.Bad);
        world.AddContradiction(Stole, Honest);
        world.AddContradiction(Stole, GuardStole);
        world.AddRelationship("zeynep", "idris");
        world.AddRelationship("zeynep", "baker");
        world.AddRelationship("idris", "cemal");
        world.SetTrust("idris", "zeynep", idrisTrust);
        world.SetTrust("cemal", "idris", 100);
        world.SetAffection("zeynep", "baker", 100);
        world.SetBelief("zeynep", Honest, 100);
        world.Tell("source", "zeynep", Stole, 1);
        foreach (string name in new[] { "Baker", "Guard", "Source", "Zeynep", "Idris", "Cemal" })
            world.SetPersonText(name.ToLowerInvariant(), name);
        world.SetClaimText(Stole, "The baker stole.");
        world.SetClaimText(Honest, "The baker is honest.");
        world.SetClaimText(GuardStole, "The guard stole.");
        return world;
    }

    private static string[] Describe(IEnumerable<Telling> tellings) =>
        tellings.Select(t => $"{t.SpeakerId}>{t.ListenerId}:{t.ClaimId}/{t.DeniedClaimId}").OrderBy(t => t, StringComparer.Ordinal).ToArray();

    // Praise
    [Fact]
    public void Nobody_brings_people_praise_about_themselves()
    {
        var world = Village();

        for (int day = 2; day <= 10; day++)
            Assert.DoesNotContain(world.AdvanceDay(day), telling => telling.ListenerId == "baker");
        Assert.Equal(Stance.Unaware, world.GetBelief("baker", Stole).Stance);
        Assert.Equal(Stance.Unaware, world.GetBelief("baker", Honest).Stance);
    }

    [Fact]
    public void People_do_hear_what_they_are_accused_of()
    {
        var world = Village();
        world.AddRelationship("cemal", "baker");
        world.Tell("source", "cemal", Stole, 1);

        Assert.Contains("cemal>baker:baker-stole/", Describe(world.AdvanceDay(2)));
    }

    [Fact]
    public void The_game_can_still_tell_people_praise_about_themselves()
    {
        Assert.True(Village().Tell("zeynep", "baker", Honest, 1).IsNew);
    }

    [Fact]
    public void Someone_who_is_undecided_does_not_bring_praise_to_those_who_never_heard_the_accusation()
    {
        var world = Village();
        world.SetTrust("cemal", "source", 10);
        world.Tell("source", "cemal", Stole, 1);
        world.Tell("source", "cemal", Honest, 1);
        Assert.Equal(SpeechKind.Claim, world.WhatWouldSay("cemal", Honest).Kind);

        // Idris learns of the accusation first; from then on the praise means something.
        Assert.Equal(new[] { "cemal>idris:baker-stole/" },
            Describe(world.AdvanceDay(2).Where(telling => telling.SpeakerId == "cemal")));
        Assert.Contains("cemal>idris:baker-honest/", Describe(world.AdvanceDay(3)));
    }

    [Theory]
    [InlineData(Stole)]
    [InlineData("baker-lied")]
    public void Knowing_one_of_two_accusations_is_enough_to_understand_the_praise(string known)
    {
        var world = Village();
        world.AddClaim("baker-lied", Theft, "baker", Tone.Bad);
        world.AddContradiction("baker-lied", Honest);
        world.SetTrust("cemal", "source", 10);
        foreach (string claim in new[] { Stole, "baker-lied", Honest })
            world.Tell("source", "cemal", claim, 1);
        world.Tell("source", "idris", known, 1);

        Assert.Contains("cemal>idris:baker-honest/", Describe(world.AdvanceDay(2)));
    }

    [Fact]
    public void Praise_travels_alone_where_nobody_knows_an_accusation()
    {
        var world = Village();
        world.Tell("source", "cemal", Honest, 1);

        Assert.Contains("cemal>idris:baker-honest/", Describe(world.AdvanceDay(2)));
    }

    // The accusation comes along
    [Fact]
    public void Of_several_accusations_the_first_learned_one_is_mentioned()
    {
        var world = Village();
        world.AddClaim("baker-lied", Theft, "baker", Tone.Bad);
        // Declared after the contradiction with the theft, but learned before the theft.
        world.AddContradiction("baker-lied", Honest);
        world.SetBelief("cemal", Honest, 100);
        world.SetTrust("cemal", "source", 10); // so that the accusations do not change what Cemal believes
        foreach (string claim in new[] { Honest, "baker-lied", Stole })
            world.Tell("source", "cemal", claim, 1);

        Speech speech = world.WhatWouldSay("cemal", Honest);

        Assert.Equal((SpeechKind.Claim, Honest, "baker-lied"), (speech.Kind, speech.ClaimId, speech.DeniedClaimId));
    }

    [Fact]
    public void A_defender_mentions_the_accusation()
    {
        var world = Village();
        Speech speech = world.WhatWouldSay("zeynep", Stole);
        Assert.Equal((SpeechKind.CounterClaim, Honest, Stole), (speech.Kind, speech.ClaimId, speech.DeniedClaimId));

        Assert.Equal(new[] { "zeynep>idris:baker-honest/baker-stole" }, Describe(world.AdvanceDay(2)));

        Hearing hearing = Assert.Single(world.GetBelief("idris", Stole).Hearings);
        Assert.Equal(("zeynep", 2, true), (hearing.FromId, hearing.Day, hearing.Denied));
        Assert.False(Assert.Single(world.GetBelief("idris", Honest).Hearings).Denied);
    }

    [Fact]
    public void Someone_who_passes_the_defence_on_mentions_the_accusation_too()
    {
        var world = Village();
        world.AdvanceDay(2);
        Speech speech = world.WhatWouldSay("idris", Honest);
        Assert.Equal((SpeechKind.Claim, Honest, Stole), (speech.Kind, speech.ClaimId, speech.DeniedClaimId));

        Assert.Equal(new[] { "idris>cemal:baker-honest/baker-stole" }, Describe(world.AdvanceDay(3)));
    }

    // The same answer when asked
    [Fact]
    public void Someone_who_passes_the_defence_on_gives_the_same_answer_when_asked_about_the_accusation()
    {
        var world = Village();
        world.AdvanceDay(2);
        Assert.False(world.WouldDefend("idris", Stole));

        Speech speech = world.WhatWouldSay("idris", Stole);

        Assert.Equal((SpeechKind.CounterClaim, Honest, Stole), (speech.Kind, speech.ClaimId, speech.DeniedClaimId));
        string text = world.DescribeCharacter("idris");
        Assert.Contains("If this comes up, you deny it and say: \"The baker is honest.\"", text);
        Assert.DoesNotContain("you avoid the subject", text);
    }

    [Fact]
    public void Someone_who_only_thinks_otherwise_and_passes_nothing_on_stays_silent()
    {
        var world = Village();
        world.SetBelief("cemal", Honest, 100);
        world.Tell("source", "cemal", Stole, 1);

        Assert.Equal(Stance.Disbelieves, world.GetBelief("cemal", Stole).Stance);
        Assert.Equal(SpeechKind.Silence, world.WhatWouldSay("cemal", Stole).Kind);
    }

    [Fact]
    public void An_honest_thief_answers_with_the_praise_they_pass_on_and_not_with_their_own_guilt()
    {
        var world = Village();
        world.AddPerson("thief", new Traits { Talkativeness = 100, Honesty = 100, Skepticism = 100 });
        world.AddClaim("thief-stole", Theft, "thief", Tone.Bad);
        world.AddContradiction(Stole, "thief-stole");
        world.ShowProof("thief", "thief-stole");
        world.Tell("source", "thief", Stole, 1);
        Assert.Equal(SpeechKind.Silence, world.WhatWouldSay("thief", Stole).Kind);

        world.Tell("source", "thief", Honest, 1);

        Assert.Equal((Honest, Stole), (world.WhatWouldSay("thief", Honest).ClaimId, world.WhatWouldSay("thief", Honest).DeniedClaimId));
        Speech speech = world.WhatWouldSay("thief", Stole);
        Assert.Equal((SpeechKind.CounterClaim, Honest, Stole), (speech.Kind, speech.ClaimId, speech.DeniedClaimId));
    }

    [Fact]
    public void Of_two_rejected_accusations_only_the_one_they_call_a_lie_on_their_own_gets_an_answer()
    {
        var world = Village();
        world.AddContradiction(GuardStole, Honest);
        world.Tell("source", "cemal", Stole, 1);
        world.Tell("source", "cemal", GuardStole, 1);
        world.ShowProof("cemal", Honest);

        Assert.Equal(SpeechKind.Silence, world.WhatWouldSay("cemal", Stole).Kind);
        world.Tell("source", "cemal", Honest, 1);
        Assert.Equal(Stole, world.WhatWouldSay("cemal", Honest).DeniedClaimId);
        Assert.Equal(Honest, world.WhatWouldSay("cemal", Stole).ClaimId);
        Assert.Equal(SpeechKind.Silence, world.WhatWouldSay("cemal", GuardStole).Kind);
    }

    [Fact]
    public void Someone_who_passes_on_two_defences_answers_with_the_one_they_believe_most()
    {
        var world = Village();
        world.AddClaim("baker-generous", Theft, "baker", Tone.Good);
        world.AddContradiction(Stole, "baker-generous");
        foreach (string claim in new[] { Stole, Honest, "baker-generous" })
            world.Tell("source", "cemal", claim, 1);
        world.SetBelief("cemal", Honest, 60);
        world.SetBelief("cemal", "baker-generous", 90);

        Assert.Equal("baker-generous", world.WhatWouldSay("cemal", Stole).ClaimId);
    }

    // When nothing is denied
    [Fact]
    public void Someone_who_was_talked_into_the_defence_today_does_not_deny_the_accusation_yet()
    {
        var world = Village();
        world.SetTrust("idris", "source", 10);
        world.Tell("source", "idris", Stole, 1);
        world.Tell("source", "idris", Honest, 1);
        world.Tell("source", "cemal", Stole, 1);
        Assert.Equal(Stance.Undecided, world.GetBelief("idris", Stole).Stance);
        world.Tell("zeynep", "idris", Honest, 2);
        Assert.Equal(Stance.Disbelieves, world.GetBelief("idris", Stole).Stance);

        Telling telling = Assert.Single(world.AdvanceDay(2), telling => telling.SpeakerId == "idris" && telling.ListenerId == "cemal"
            && telling.ClaimId == Honest);

        Assert.Null(telling.DeniedClaimId);
    }

    [Fact]
    public void Someone_who_does_not_care_about_the_accusation_does_not_deny_it()
    {
        var world = Village();
        world.AddClaim("baker-generous", "character", "baker", Tone.Good);
        world.AddContradiction(Stole, "baker-generous");
        world.SetImportance("idris", Theft, 0);
        world.Tell("source", "idris", Stole, 1);
        world.SetBelief("idris", "baker-generous", 100);
        world.Tell("source", "idris", "baker-generous", 1);
        Assert.Equal(Stance.Indifferent, world.GetBelief("idris", Stole).Stance);

        Speech speech = world.WhatWouldSay("idris", "baker-generous");
        Assert.Equal((SpeechKind.Claim, null), (speech.Kind, speech.DeniedClaimId));
    }

    [Fact]
    public void Denying_the_same_accusation_twice_is_listed_once()
    {
        var world = Village();
        world.AddClaim("baker-generous", Theft, "baker", Tone.Good);
        world.AddContradiction(Stole, "baker-generous");
        world.Tell("source", "zeynep", "baker-generous", 1);

        Assert.Equal(new[] { "zeynep>idris:baker-generous/baker-stole", "zeynep>idris:baker-honest/baker-stole" },
            Describe(world.AdvanceDay(2)));

        Assert.Single(world.GetBelief("idris", Stole).Hearings);
    }

    [Fact]
    public void Someone_who_was_never_told_of_an_accusation_mentions_none()
    {
        var world = Village();
        world.SetBelief("cemal", Stole, 0);
        world.Tell("source", "cemal", Honest, 1);

        Assert.Null(world.WhatWouldSay("cemal", Honest).DeniedClaimId);
    }

    [Fact]
    public void An_accusation_that_is_denied_is_not_believed_for_that_reason()
    {
        var world = Village(idrisTrust: 0);
        world.SetAffection("idris", "baker", 0);
        world.AdvanceDay(2);

        Assert.Equal((Stance.Undecided, 0), (world.GetBelief("idris", Stole).Stance, world.GetBelief("idris", Stole).Strength));
        Assert.Equal(0, world.GetAffection("idris", "baker"));

        // The usual rules decide what they do with it: a gossip carries it on.
        Assert.Contains("idris>cemal:baker-stole/", Describe(world.AdvanceDay(3)));
    }

    [Fact]
    public void Hearing_an_accusation_denied_does_not_strengthen_an_old_belief_in_it()
    {
        var world = Village(idrisTrust: 0);
        world.SetBelief("idris", Stole, 70);
        world.AdvanceDay(2);

        Assert.InRange(world.GetBelief("idris", Stole).Strength, 0, 70);
    }

    // Mentioning is not spreading
    [Fact]
    public void A_defender_who_changes_their_mind_can_still_tell_the_accusation()
    {
        var world = Village(idrisTrust: 50);
        world.AdvanceDay(2);
        world.ShowProof("zeynep", Stole);

        Assert.Contains("zeynep>idris:baker-stole/", Describe(world.AdvanceDay(3)));
        Assert.Equal(new[] { true, false }, world.GetBelief("idris", Stole).Hearings.Select(hearing => hearing.Denied));
    }

    [Fact]
    public void A_mention_does_not_count_as_a_repeat_for_the_game_either()
    {
        var world = Village();
        world.AdvanceDay(2);

        Assert.True(world.Tell("zeynep", "idris", Stole, 3).IsNew);
        Assert.False(world.Tell("zeynep", "idris", Stole, 3).IsNew);
    }

    [Fact]
    public void An_accusation_is_not_returned_to_the_one_who_denied_it()
    {
        var world = Village(idrisTrust: 0);
        world.AdvanceDay(2);

        Assert.DoesNotContain(world.AdvanceDay(3), telling => telling.SpeakerId == "idris" && telling.ListenerId == "zeynep"
            && telling.ClaimId == Stole);
    }

    [Fact]
    public void A_proud_dishonest_person_who_only_mentioned_the_accusation_does_not_lie()
    {
        var world = Village();
        world.AddPerson("rustem", new Traits { Talkativeness = 100, Pride = 100, Honesty = 0, Skepticism = 0 });
        world.AddRelationship("rustem", "cemal");
        world.SetAffection("rustem", "baker", 60);
        world.SetBelief("rustem", Honest, 100);
        world.Tell("source", "rustem", Stole, 1);
        Assert.Contains("rustem>cemal:baker-honest/baker-stole", Describe(world.AdvanceDay(2)));

        Assert.Equal(SpeechKind.CounterClaim, world.WhatWouldSay("rustem", Stole).Kind);
    }

    [Fact]
    public void Denying_an_accusation_costs_no_trust_when_it_turns_out_to_be_wrong()
    {
        var world = Village(idrisTrust: 80);
        world.SetBelief("idris", Honest, 0);
        world.AdvanceDay(2);
        Assert.Equal(Stance.Disbelieves, world.GetBelief("idris", Stole).Stance);
        Assert.Equal(80, world.GetTrust("idris", "zeynep"));

        world.ShowProof("idris", GuardStole);
        world.ExposeLie("idris", "zeynep", Stole);
        Assert.Equal(80, world.GetTrust("idris", "zeynep"));
    }

    // Liars and secrets
    [Fact]
    public void A_liar_mentions_nothing()
    {
        var world = Village();
        world.AddPerson("thief", new Traits { Talkativeness = 100, Honesty = 0 });
        world.AddClaim("thief-stole", Theft, "thief", Tone.Bad);
        world.AddContradiction(Stole, "thief-stole");
        world.AddRelationship("thief", "cemal");
        world.ShowProof("thief", "thief-stole");
        world.Tell("source", "thief", Stole, 1);
        world.Tell("source", "thief", "thief-stole", 1);

        Telling lie = Assert.Single(world.AdvanceDay(2), telling => telling.SpeakerId == "thief");
        Assert.Equal((Stole, null, LieMotive.HideGuilt), (lie.ClaimId, lie.DeniedClaimId, lie.Motive));
        Assert.Equal(Stance.Unaware, world.GetBelief("cemal", "thief-stole").Stance);
    }

    [Fact]
    public void Someone_who_keeps_an_accusation_secret_does_not_mention_it()
    {
        var world = Village(zeynepTalkativeness: 59);
        world.Tell("source", "zeynep", Honest, 1);
        Assert.Equal(Stole, world.WhatWouldSay("zeynep", Honest).DeniedClaimId);

        // Only someone who heard it from the owner has to keep it.
        world.SetSecret(Stole, "guard");
        Assert.Equal(Stole, world.WhatWouldSay("zeynep", Honest).DeniedClaimId);
        world.Tell("guard", "zeynep", Stole, 1);

        Speech speech = world.WhatWouldSay("zeynep", Honest);
        Assert.Equal((Honest, null), (speech.ClaimId, speech.DeniedClaimId));
        for (int day = 2; day <= 20; day++)
            world.AdvanceDay(day);
        Assert.Equal(Stance.Unaware, world.GetBelief("idris", Stole).Stance);
        Assert.Equal(Stance.Believes, world.GetBelief("idris", Honest).Stance);
    }

    // The character text
    [Fact]
    public void The_text_keeps_those_who_deny_apart_from_those_who_tell()
    {
        var world = Village();
        world.AdvanceDay(2);
        string denied = "- \"The baker stole.\"\n  Zeynep told you that people say this, but that it is not true.";
        Assert.Contains(denied + " You do not believe it.", world.DescribeCharacter("idris"));

        world.Tell("source", "idris", Stole, 3);
        Assert.Contains("- \"The baker stole.\"\n  You heard this from Source. "
            + "Zeynep told you that people say this, but that it is not true. You", world.DescribeCharacter("idris"));
    }

    [Fact]
    public void The_text_says_that_the_person_mentions_the_accusation()
    {
        var world = Village();
        Assert.Contains("you deny it and say: \"The baker is honest.\"", world.DescribeCharacter("zeynep"));
        world.AdvanceDay(2);

        Assert.Contains("If this comes up, you say that it is true. You add that it is not true when people say: \"The baker stole.\"",
            world.DescribeCharacter("idris"));
    }
}
