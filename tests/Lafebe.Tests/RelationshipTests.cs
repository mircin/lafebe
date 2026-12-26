namespace Lafebe.Tests;

public class RelationshipTests
{
    private const string Theft = "theft";
    private const string Stole = "baker-stole";
    private const string Innocent = "baker-innocent";

    /// <summary>
    /// A listener with affection 55 for and trust 70 in the baker. With importance 50 the drop is 30.
    /// The tellers t0, t1... are fully trusted.
    /// </summary>
    private static KnowledgeWorld Village(int importance = 50, int affection = 55, int trust = 70, int stubbornness = 50,
        EngineSettings? settings = null)
    {
        var world = new KnowledgeWorld(settings);
        world.AddPerson("baker", new Traits { Skepticism = 0 });
        world.AddPerson("listener", new Traits { Skepticism = 0, Stubbornness = stubbornness });
        world.AddClaim(Stole, Theft, "baker", Tone.Bad);
        world.AddClaim(Innocent, Theft, "baker", Tone.Good);
        world.AddContradiction(Stole, Innocent);
        world.SetImportance("listener", Theft, importance);
        world.SetAffection("listener", "baker", affection);
        world.SetTrust("listener", "baker", trust);
        for (int i = 0; i < 20; i++)
        {
            world.AddPerson("t" + i);
            world.SetTrust("listener", "t" + i, 100);
        }
        return world;
    }

    /// <summary>New people keep telling the listener the claim until the stance is reached.</summary>
    private static void TellUntil(KnowledgeWorld world, string claim, string watched, Stance stance)
    {
        for (int i = 0; i < 20; i++)
        {
            if (world.GetBelief("listener", watched).Stance == stance)
                return;
            world.Tell("t" + i, "listener", claim, 1);
        }
        Assert.Fail($"{watched} never became {stance}.");
    }

    private static void AssertRelationship(KnowledgeWorld world, int affection, int trust)
    {
        Assert.Equal(affection, world.GetAffection("listener", "baker"));
        Assert.Equal(trust, world.GetTrust("listener", "baker"));
    }

    // The game can read the current numbers.
    [Fact]
    public void Affection_and_trust_can_be_read_with_defaults_for_what_was_never_set()
    {
        var world = Village();

        AssertRelationship(world, 55, 70);
        Assert.Equal(50, world.GetAffection("baker", "listener"));
        Assert.Equal(50, world.GetTrust("baker", "listener"));
        Assert.Equal(100, world.GetAffection("baker", "baker"));
    }

    // Believing something bad
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Believing_something_bad_about_a_person_lowers_affection_and_trust(bool byProof)
    {
        var world = Village();

        Reaction reaction = byProof
            ? world.ShowProof("listener", Stole)
            : world.Tell("t0", "listener", Stole, 1);

        Assert.Equal(Stance.Believes, reaction.Stance);
        AssertRelationship(world, 25, 40);
        // Nobody else is involved.
        Assert.Equal(50, world.GetAffection("baker", "listener"));
        Assert.Equal(50, world.GetAffection("t0", "baker"));
        Assert.Equal(100, world.GetTrust("listener", "t0"));
    }

    [Theory]
    [InlineData(Stance.Undecided)]
    [InlineData(Stance.Disbelieves)]
    [InlineData(Stance.Indifferent)]
    public void Those_who_do_not_believe_it_keep_their_relationship(Stance stance)
    {
        var world = Village(importance: stance == Stance.Indifferent ? 5 : 50);
        if (stance == Stance.Undecided)
            world.SetTrust("listener", "t0", 20);
        if (stance == Stance.Disbelieves)
            world.SetBelief("listener", Innocent, 100);

        Assert.Equal(stance, world.Tell("t0", "listener", Stole, 1).Stance);

        AssertRelationship(world, 55, 70);
    }

    [Fact]
    public void Someone_who_does_not_care_keeps_the_relationship_even_after_proof()
    {
        var world = Village(importance: 5);

        world.ShowProof("listener", Stole);

        AssertRelationship(world, 55, 70);
    }

    [Fact]
    public void Believing_something_good_or_about_nobody_changes_no_relationship()
    {
        var world = Village();
        world.AddClaim("bread-is-gone", Theft);

        Assert.Equal(Stance.Believes, world.Tell("t0", "listener", Innocent, 1).Stance);
        Assert.Equal(Stance.Believes, world.Tell("t0", "listener", "bread-is-gone", 1).Stance);

        AssertRelationship(world, 55, 70);
    }

    [Fact]
    public void Believing_something_bad_about_oneself_does_not_change_self_affection()
    {
        var world = Village();
        int trust = world.GetTrust("baker", "baker");

        Assert.Equal(Stance.Believes, world.ShowProof("baker", Stole).Stance);

        Assert.Equal(100, world.GetAffection("baker", "baker"));
        Assert.Equal(trust, world.GetTrust("baker", "baker"));
    }

    // Only once
    [Fact]
    public void Going_on_believing_does_not_lower_it_again()
    {
        var world = Village();
        world.Tell("t0", "listener", Stole, 1);

        world.Tell("t0", "listener", Stole, 2);
        world.Tell("t1", "listener", Stole, 2);
        world.ShowProof("listener", Stole);

        AssertRelationship(world, 25, 40);
    }

    // The more it matters, the bigger the drop: 60 * importance / 100.
    [Theory]
    [InlineData(20, 12)]
    [InlineData(50, 30)]
    [InlineData(75, 45)]
    [InlineData(100, 60)]
    public void The_drop_grows_with_importance(int importance, int drop)
    {
        var world = Village(importance, affection: 90, trust: 80);

        world.ShowProof("listener", Stole);

        AssertRelationship(world, 90 - drop, 80 - drop);
    }

    // Making up: 67 percent of 30 is 20.
    [Fact]
    public void Words_that_convince_of_the_opposite_bring_most_of_it_back_once()
    {
        var world = Village();
        world.Tell("t19", "listener", Stole, 1);

        TellUntil(world, Innocent, watched: Innocent, Stance.Believes);
        AssertRelationship(world, 45, 60);

        world.Tell("t18", "listener", Innocent, 2);
        world.ShowProof("listener", Innocent);
        AssertRelationship(world, 45, 60);
    }

    [Fact]
    public void Proof_of_the_opposite_brings_most_of_it_back()
    {
        var world = Village();
        world.Tell("t0", "listener", Stole, 1);

        world.ShowProof("listener", Innocent);

        AssertRelationship(world, 45, 60);
    }

    [Fact]
    public void Only_what_was_really_lost_can_come_back()
    {
        // The drop is 45, but affection had only 10 to lose. 67 percent of 10 is 6, of 45 is 30.
        var world = Village(importance: 75, affection: 10, trust: 100);
        world.Tell("t0", "listener", Stole, 1);
        AssertRelationship(world, 0, 55);

        world.ShowProof("listener", Innocent);

        AssertRelationship(world, 6, 85);
    }

    [Theory]
    [InlineData(70, 50, 90, 70)]
    [InlineData(95, 90, 100, 100)]
    public void What_the_game_set_in_the_meantime_is_kept(int affection, int trust, int affectionAfter, int trustAfter)
    {
        var world = Village();
        world.Tell("t0", "listener", Stole, 1);
        world.SetAffection("listener", "baker", affection);
        world.SetTrust("listener", "baker", trust);

        world.ShowProof("listener", Innocent);

        AssertRelationship(world, affectionAfter, trustAfter);
    }

    [Fact]
    public void Each_claim_has_its_own_loss()
    {
        var world = Village(affection: 100, trust: 100);
        world.AddClaim("baker-lied", Theft, "baker", Tone.Bad);
        world.ShowProof("listener", Stole);
        world.ShowProof("listener", "baker-lied");
        AssertRelationship(world, 40, 40);

        world.ShowProof("listener", Innocent);

        AssertRelationship(world, 60, 60);
    }

    [Fact]
    public void One_claim_can_clear_a_person_of_several_accusations()
    {
        var world = Village(affection: 100, trust: 100);
        world.AddClaim("baker-lied", Theft, "baker", Tone.Bad);
        world.AddContradiction("baker-lied", Innocent);
        world.ShowProof("listener", Stole);
        world.ShowProof("listener", "baker-lied");
        AssertRelationship(world, 40, 40);

        world.ShowProof("listener", Innocent);

        AssertRelationship(world, 80, 80);
    }

    [Fact]
    public void The_settings_decide_the_drop_and_the_recovery()
    {
        var world = Village(settings: new EngineSettings { RelationshipDrop = 40, RelationshipRecovery = 50 });

        world.ShowProof("listener", Stole);
        AssertRelationship(world, 35, 50);

        world.ShowProof("listener", Innocent);
        AssertRelationship(world, 45, 60);
    }

    // One accusation replacing another
    private static KnowledgeWorld VillageWithTwoContradictingAccusations()
    {
        var world = Village();
        world.AddClaim("baker-stole-money", Theft, "baker", Tone.Bad);
        world.AddContradiction(Stole, "baker-stole-money");
        world.AddContradiction(Innocent, "baker-stole-money");
        return world;
    }

    [Fact]
    public void Switching_between_contradicting_accusations_neither_repairs_nor_costs_more()
    {
        var world = VillageWithTwoContradictingAccusations();

        foreach (string accusation in new[] { Stole, "baker-stole-money", Stole, "baker-stole-money" })
        {
            Assert.Equal(Stance.Believes, world.ShowProof("listener", accusation).Stance);
            AssertRelationship(world, 25, 40);
        }

        world.ShowProof("listener", Innocent);
        AssertRelationship(world, 45, 60);
    }

    [Fact]
    public void Being_talked_into_another_accusation_keeps_the_first_loss_too()
    {
        var world = VillageWithTwoContradictingAccusations();
        world.Tell("t19", "listener", Stole, 1);

        TellUntil(world, "baker-stole-money", watched: "baker-stole-money", Stance.Believes);
        AssertRelationship(world, 25, 40);

        TellUntil(world, Innocent, watched: Innocent, Stance.Believes);
        AssertRelationship(world, 45, 60);
    }

    [Fact]
    public void An_accusation_that_replaces_two_others_keeps_both_losses()
    {
        var world = Village(affection: 100, trust: 100);
        world.AddClaim("baker-lied", Theft, "baker", Tone.Bad);
        world.AddClaim("baker-fled", Theft, "baker", Tone.Bad);
        world.AddContradiction("baker-fled", Stole);
        world.AddContradiction("baker-fled", "baker-lied");
        world.AddContradiction("baker-fled", Innocent);
        world.ShowProof("listener", Stole);
        world.ShowProof("listener", "baker-lied");

        world.ShowProof("listener", "baker-fled");
        AssertRelationship(world, 40, 40);

        // 67 percent of 60 is 40.
        world.ShowProof("listener", Innocent);
        AssertRelationship(world, 80, 80);
    }

    [Fact]
    public void Accusing_someone_else_does_clear_the_person()
    {
        var world = Village();
        world.AddPerson("miller");
        world.AddClaim("miller-stole", Theft, "miller", Tone.Bad);
        world.AddContradiction(Stole, "miller-stole");
        world.ShowProof("listener", Stole);

        world.ShowProof("listener", "miller-stole");

        AssertRelationship(world, 45, 60);
        Assert.Equal(20, world.GetAffection("listener", "miller"));
    }

    // Undecided is not enough
    [Fact]
    public void Becoming_undecided_repairs_nothing_and_believing_again_costs_nothing_more()
    {
        var world = Village();
        world.Tell("t19", "listener", Stole, 1);

        TellUntil(world, Innocent, watched: Stole, Stance.Undecided);
        AssertRelationship(world, 25, 40);

        world.Tell("t18", "listener", Stole, 2);
        Assert.Equal(Stance.Believes, world.GetBelief("listener", Stole).Stance);
        AssertRelationship(world, 25, 40);
    }

    [Fact]
    public void A_stubborn_person_makes_up_only_when_they_accept_the_proof()
    {
        var world = Village(stubbornness: 95);
        world.Tell("t0", "listener", Stole, 1);

        Assert.Equal(Stance.Undecided, world.ShowProof("listener", Innocent).Stance);
        AssertRelationship(world, 25, 40);

        Assert.Equal(Stance.Believes, world.ShowProof("listener", Innocent).Stance);
        AssertRelationship(world, 45, 60);
    }

    // Falling again
    [Fact]
    public void Believing_it_again_after_making_up_lowers_it_again()
    {
        var world = Village();
        world.ShowProof("listener", Stole);
        world.ShowProof("listener", Innocent);
        AssertRelationship(world, 45, 60);

        world.ShowProof("listener", Stole);
        AssertRelationship(world, 15, 30);
    }

    // Later hearings, by the ordinary rules
    [Fact]
    public void The_hearing_itself_uses_the_old_relationship_and_later_ones_the_new()
    {
        var world = Village();
        world.AddClaim("baker-lied", "lies", "baker", Tone.Bad);
        world.AddClaim("rain", "weather");
        world.SetTrust("listener", "t1", 40);

        world.Tell("t0", "listener", Stole, 1);
        world.Tell("baker", "listener", "rain", 1);
        world.Tell("t1", "listener", "baker-lied", 1);

        // Affection 55 takes 6 percent off 100; trust in the baker is now 40; affection 25 adds 30 percent to 40.
        Assert.Equal(94, world.GetBelief("listener", Stole).Strength);
        Assert.Equal(52, world.GetBelief("listener", "baker-lied").Strength);
        Assert.Equal(40, world.GetBelief("listener", "rain").Strength);
    }

    // SetBelief describes how things already are.
    [Fact]
    public void Setting_a_belief_does_not_touch_the_relationship()
    {
        var world = Village();

        world.SetBelief("listener", Stole, 100);
        AssertRelationship(world, 55, 70);

        // They believed it all along, so hearing it is nothing new, and there is no loss to undo.
        world.Tell("t0", "listener", Stole, 1);
        AssertRelationship(world, 55, 70);
        world.ShowProof("listener", Innocent);
        AssertRelationship(world, 55, 70);
    }

    [Fact]
    public void Proof_of_what_was_believed_from_the_start_does_not_touch_the_relationship()
    {
        var world = Village();
        world.SetBelief("listener", Stole, 80);

        Assert.True(world.ShowProof("listener", Stole).IsNew);

        AssertRelationship(world, 55, 70);
    }

    [Fact]
    public void Setting_the_opposite_belief_leaves_the_loss_until_something_confirms_it()
    {
        var world = Village();
        world.Tell("t0", "listener", Stole, 1);

        world.SetBelief("listener", Innocent, 80);
        AssertRelationship(world, 25, 40);

        world.Tell("t0", "listener", Innocent, 2);
        AssertRelationship(world, 45, 60);
    }
}
