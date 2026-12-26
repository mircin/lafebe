namespace Lafebe.Tests;

public class TellerTrustTests
{
    private const string Theft = "theft";
    private const string Stole = "baker-stole";
    private const string Innocent = "baker-innocent";
    private const string DuranStole = "duran-stole";

    /// <summary>
    /// Asiye trusts everyone at 80 and the theft matters to her fully: a mistake costs 15, a lie 60.
    /// Believing something bad about a person costs nothing by itself here, unless the settings say so.
    /// </summary>
    private static KnowledgeWorld Village(int importance = 100, EngineSettings? settings = null, int stubbornness = 50)
    {
        var world = new KnowledgeWorld(settings ?? new EngineSettings { RelationshipDrop = 0 });
        world.AddPerson("asiye", new Traits { Skepticism = 0, Stubbornness = stubbornness });
        foreach (string person in new[] { "baker", "duran", "ali", "veli", "witness" })
        {
            world.AddPerson(person, new Traits { Talkativeness = 100, Honesty = 10 });
            world.SetTrust("asiye", person, 80);
        }
        world.AddClaim(Stole, Theft, "baker", Tone.Bad);
        world.AddClaim(Innocent, Theft, "baker", Tone.Good);
        world.AddClaim(DuranStole, Theft, "duran", Tone.Bad);
        world.AddContradiction(Stole, Innocent);
        world.AddContradiction(Stole, DuranStole);
        world.SetImportance("asiye", Theft, importance);
        return world;
    }

    private static void AssertTrust(KnowledgeWorld world, string person, int expected) =>
        Assert.Equal(expected, world.GetTrust("asiye", person));

    // A mistake
    [Fact]
    public void Everyone_who_told_it_loses_a_little_trust_when_the_opposite_is_believed()
    {
        var world = Village();
        world.Tell("ali", "asiye", Stole, 1);
        world.Tell("veli", "asiye", Stole, 1);
        AssertTrust(world, "ali", 80);

        world.ShowProof("asiye", Innocent);

        AssertTrust(world, "ali", 65);
        AssertTrust(world, "veli", 65);
        AssertTrust(world, "witness", 80); // told her nothing
        AssertTrust(world, "baker", 80);
        Assert.Equal(50, world.GetAffection("asiye", "ali"));
        Assert.Equal(50, world.GetTrust("veli", "ali"));
    }

    [Fact]
    public void Being_convinced_by_words_counts_and_that_hearing_still_uses_the_old_trust()
    {
        var world = Village();
        world.SetTrust("asiye", "ali", 10);
        world.Tell("ali", "asiye", Stole, 1);
        world.SetTrust("asiye", "ali", 80);

        // Ali corrects himself: 80 minus the old belief of 10.
        Assert.Equal(Stance.Believes, world.Tell("ali", "asiye", Innocent, 2).Stance);

        Assert.Equal(70, world.GetBelief("asiye", Innocent).Strength);
        AssertTrust(world, "ali", 65);
    }

    [Theory]
    [InlineData(100, 65, 20)]
    [InlineData(50, 73, 50)]
    [InlineData(20, 77, 68)]
    [InlineData(19, 80, 80)] // does not care
    public void The_loss_grows_with_importance(int importance, int afterMistake, int afterLie)
    {
        var world = Village();
        world.Tell("ali", "asiye", Stole, 1);
        world.Tell("veli", "asiye", Stole, 1);
        world.SetImportance("asiye", Theft, importance);

        world.ExposeLie("asiye", "veli", Stole);
        world.ShowProof("asiye", Innocent);

        AssertTrust(world, "ali", afterMistake);
        AssertTrust(world, "veli", afterLie);
    }

    [Theory]
    [InlineData(60, 80, 0)]
    [InlineData(10, 40, 30)] // leaning towards the opposite, but not yet believing it
    public void Becoming_undecided_costs_the_teller_nothing(int aliTrust, int witnessTrust, int innocentStrength)
    {
        var world = Village();
        world.SetTrust("asiye", "ali", aliTrust);
        world.SetTrust("asiye", "witness", witnessTrust);
        world.Tell("ali", "asiye", Stole, 1);
        world.Tell("witness", "asiye", Innocent, 1);
        Assert.Equal(Stance.Undecided, world.GetBelief("asiye", Stole).Stance);
        Assert.Equal(innocentStrength, world.GetBelief("asiye", Innocent).Strength);

        AssertTrust(world, "ali", aliTrust);
    }

    // Good or bad words make no difference, because the engine does not know the truth.
    [Theory]
    [InlineData(Innocent, Stole)]
    [InlineData(Stole, Innocent)]
    public void Telling_someone_the_opposite_of_what_they_go_on_believing_costs_a_little_once(string believed, string told)
    {
        var world = Village();
        world.SetBelief("asiye", believed, 100);

        world.Tell("ali", "asiye", told, 1);
        Assert.Equal(Stance.Disbelieves, world.GetBelief("asiye", told).Stance);
        AssertTrust(world, "ali", 65);

        world.Tell("ali", "asiye", told, 2);
        world.Tell("witness", "asiye", believed, 2);
        world.ShowProof("asiye", believed);
        AssertTrust(world, "ali", 65);
        AssertTrust(world, "witness", 80);

        world.ExposeLie("asiye", "ali", told);
        AssertTrust(world, "ali", 20);
        Assert.Equal(50, world.GetAffection("asiye", "ali"));
    }

    [Theory]
    [InlineData(80, 65)] // 80 - 30 is still a belief
    [InlineData(79, 80)] // 79 - 30 is not
    public void Words_that_leave_the_listener_undecided_cost_nothing(int oldBelief, int expectedTrust)
    {
        var world = Village();
        world.SetBelief("asiye", Innocent, oldBelief);

        world.Tell("ali", "asiye", Stole, 1);

        AssertTrust(world, "ali", expectedTrust);
    }

    [Fact]
    public void Words_rejected_from_the_start_are_still_heard_with_the_old_trust()
    {
        var world = Village();
        world.SetBelief("asiye", Innocent, 100);
        world.SetTrust("asiye", "ali", 30);

        world.Tell("ali", "asiye", Stole, 1);

        // 70 percent of 30 is 21; with the new trust of 15 it would be 10.
        Assert.Equal(79, world.GetBelief("asiye", Innocent).Strength);
        AssertTrust(world, "ali", 15);
    }

    [Fact]
    public void Someone_who_does_not_care_does_not_mind_hearing_the_opposite()
    {
        var world = Village(importance: 19);
        world.SetBelief("asiye", Innocent, 100);

        world.Tell("ali", "asiye", Stole, 1);

        AssertTrust(world, "ali", 80);
    }

    [Fact]
    public void Only_the_one_who_speaks_against_a_set_belief_loses_trust()
    {
        var world = Village();
        world.Tell("ali", "asiye", Stole, 1);
        world.SetBelief("asiye", Innocent, 100);

        world.Tell("veli", "asiye", Stole, 2);

        AssertTrust(world, "ali", 80); // she did not believe the opposite when he spoke, nor learn it since
        AssertTrust(world, "veli", 65);

        // Hearing her own belief again teaches her nothing new.
        world.Tell("witness", "asiye", Innocent, 3);
        AssertTrust(world, "ali", 80);
    }

    [Fact]
    public void The_engine_does_not_know_the_truth_so_a_truthful_teller_can_lose_trust_too()
    {
        var world = Village();
        world.ShowProof("ali", Innocent);
        world.Tell("ali", "asiye", Innocent, 1);

        world.ShowProof("asiye", Stole);

        AssertTrust(world, "ali", 65);
    }

    [Fact]
    public void Moving_from_one_accusation_to_another_means_the_first_was_wrong()
    {
        var world = Village();
        world.AddClaim("baker-stole-money", Theft, "baker", Tone.Bad);
        world.AddContradiction(Stole, "baker-stole-money");
        world.Tell("ali", "asiye", Stole, 1);

        world.ShowProof("asiye", "baker-stole-money");

        AssertTrust(world, "ali", 65);
    }

    [Fact]
    public void A_mistake_costs_trust_only_once()
    {
        var world = Village();
        world.SetTrust("asiye", "ali", 10);
        world.Tell("ali", "asiye", Stole, 1);
        world.ShowProof("asiye", Innocent);
        AssertTrust(world, "ali", 0);

        world.SetTrust("asiye", "ali", 80);
        world.ShowProof("asiye", Stole);
        world.ShowProof("asiye", Innocent);

        AssertTrust(world, "ali", 80);
    }

    // A lie nobody noticed
    [Fact]
    public void A_real_lie_costs_no_more_than_a_mistake_while_the_listener_does_not_notice()
    {
        var world = Village(settings: new EngineSettings { RelationshipDrop = 0, TalkChance = 100 });
        world.AddRelationship("ali", "asiye");
        world.SetAffection("ali", "baker", 0);
        world.ShowProof("ali", Innocent);
        world.Tell("witness", "ali", Stole, 1);
        Assert.True(Assert.Single(world.AdvanceDay(2)).IsLie);

        world.ShowProof("asiye", Innocent);

        AssertTrust(world, "ali", 65);
    }

    // The guilty one is the teller
    [Fact]
    public void Believing_that_the_teller_did_it_reveals_the_lie()
    {
        var world = Village();
        world.Tell("duran", "asiye", Stole, 1);
        world.Tell("ali", "asiye", Stole, 1);

        world.ShowProof("asiye", DuranStole);

        AssertTrust(world, "duran", 20);
        AssertTrust(world, "ali", 65);
    }

    [Fact]
    public void Someone_already_known_as_guilty_is_caught_as_soon_as_they_speak()
    {
        var world = Village();
        world.SetBelief("asiye", DuranStole, 100);
        world.SetTrust("asiye", "duran", 65);
        AssertTrust(world, "duran", 65);

        world.Tell("duran", "asiye", Stole, 1);
        AssertTrust(world, "duran", 5);
        // The words themselves had their effect with the old trust: at most 30.
        Assert.Equal(70, world.GetBelief("asiye", DuranStole).Strength);

        // Ali is not the thief, so to her he is only mistaken.
        world.SetBelief("asiye", DuranStole, 100);
        world.Tell("ali", "asiye", Stole, 1);
        AssertTrust(world, "ali", 65);
    }

    [Theory]
    [InlineData(Innocent, DuranStole)]
    [InlineData(DuranStole, Innocent)]
    public void One_of_several_known_truths_is_enough_to_catch_the_liar(string first, string second)
    {
        var world = Village();
        world.ShowProof("asiye", first);
        world.ShowProof("asiye", second);

        world.Tell("duran", "asiye", Stole, 1);

        AssertTrust(world, "duran", 20);
    }

    [Fact]
    public void Someone_talked_out_of_their_suspicion_does_not_notice_the_lie()
    {
        var world = Village();
        world.SetBelief("asiye", DuranStole, 60);

        Assert.Equal(Stance.Undecided, world.Tell("duran", "asiye", Stole, 1).Stance);

        AssertTrust(world, "duran", 80);
    }

    [Fact]
    public void Denying_ones_own_guilt_is_a_lie_as_well()
    {
        var world = Village();
        world.AddClaim("duran-innocent", Theft, "duran", Tone.Good);
        world.AddContradiction("duran-innocent", DuranStole);
        world.Tell("duran", "asiye", "duran-innocent", 1);

        world.ShowProof("asiye", DuranStole);

        AssertTrust(world, "duran", 20);
    }

    // The game reveals the lie
    [Fact]
    public void An_exposed_lie_costs_a_lot_of_trust_once_and_nothing_else()
    {
        var world = Village();
        world.Tell("ali", "asiye", Stole, 1);
        world.Tell("veli", "asiye", Stole, 1);
        int strength = world.GetBelief("asiye", Stole).Strength;

        world.SetTrust("asiye", "ali", 50);
        world.ExposeLie("asiye", "ali", Stole);
        AssertTrust(world, "ali", 0);
        world.SetTrust("asiye", "ali", 70);
        world.ExposeLie("asiye", "ali", Stole);

        AssertTrust(world, "ali", 70);
        AssertTrust(world, "veli", 80);
        Assert.Equal(50, world.GetAffection("asiye", "ali"));
        Assert.Equal(strength, world.GetBelief("asiye", Stole).Strength);
    }

    [Fact]
    public void Exposing_a_lie_the_person_was_not_told_changes_nothing()
    {
        var world = Village();
        world.ExposeLie("asiye", "ali", Stole);
        Assert.Equal(Stance.Unaware, world.GetBelief("asiye", Stole).Stance);

        world.Tell("ali", "asiye", Innocent, 1);
        world.Tell("veli", "asiye", Stole, 1);
        world.ExposeLie("asiye", "ali", Stole);

        AssertTrust(world, "ali", 80);
        Assert.Throws<ArgumentException>(() => world.ExposeLie("asiye", "nobody", Stole));
    }

    // A mistake that turns out to be a lie
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Mistake_and_lie_together_cost_as_much_as_the_lie(bool mistakeFirst)
    {
        var world = Village();
        world.Tell("ali", "asiye", Stole, 1);

        if (mistakeFirst)
            world.ShowProof("asiye", Innocent);
        world.ExposeLie("asiye", "ali", Stole);
        if (!mistakeFirst)
            world.ShowProof("asiye", Innocent);

        AssertTrust(world, "ali", 20);
    }

    [Theory]
    [InlineData(80, 90, 45)] // lost 15, 45 more to go
    [InlineData(10, 80, 30)] // had only 10 to lose, 50 more to go
    [InlineData(80, 30, 0)]
    public void Trust_set_by_the_game_in_the_meantime_is_kept(int before, int set, int expected)
    {
        var world = Village();
        world.Tell("ali", "asiye", Stole, 1);
        world.SetTrust("asiye", "ali", before);
        world.ShowProof("asiye", Innocent);
        world.SetTrust("asiye", "ali", set);

        world.ExposeLie("asiye", "ali", Stole);

        AssertTrust(world, "ali", expected);
    }

    [Fact]
    public void Setting_a_belief_costs_no_trust()
    {
        var world = Village();
        world.Tell("duran", "asiye", Stole, 1);

        world.SetBelief("asiye", Innocent, 100);
        world.SetBelief("asiye", DuranStole, 100);

        AssertTrust(world, "duran", 80);
    }

    // Together with the loss for believing something bad about the teller (importance 50: 30 for each)
    [Theory]
    [InlineData(100, 40, 60)] // 30 and 30 lost, 67 percent of the first 30 back
    [InlineData(40, 0, 20)]   // 30 and 10 lost
    [InlineData(20, 0, 13)]   // 20 and 0 lost
    public void Losses_for_the_deed_and_for_the_lie_are_kept_apart(int trust, int afterProof, int afterClearing)
    {
        var world = Village(importance: 50, settings: new EngineSettings());
        world.Tell("duran", "asiye", Stole, 1);
        world.SetTrust("asiye", "duran", trust);

        world.ShowProof("asiye", DuranStole);
        AssertTrust(world, "duran", afterProof);

        // Clears Duran of the theft. The trust lost for the lie does not come back.
        world.ShowProof("asiye", Stole);
        AssertTrust(world, "duran", afterClearing);
    }

    [Fact]
    public void The_two_losses_are_also_kept_apart_when_learned_from_words()
    {
        var world = Village(importance: 50, settings: new EngineSettings());
        world.SetTrust("asiye", "duran", 10);
        world.Tell("duran", "asiye", Stole, 1);
        world.SetTrust("asiye", "duran", 40);

        Assert.Equal(Stance.Believes, world.Tell("witness", "asiye", DuranStole, 2).Stance);
        AssertTrust(world, "duran", 0);

        world.ShowProof("asiye", Stole);
        AssertTrust(world, "duran", 20);
    }

    [Fact]
    public void A_stubborn_listener_blames_the_teller_only_when_they_accept_the_proof()
    {
        var world = Village(stubbornness: 95);
        world.Tell("ali", "asiye", Stole, 1);

        Assert.Equal(Stance.Undecided, world.ShowProof("asiye", Innocent).Stance);
        AssertTrust(world, "ali", 80);

        Assert.Equal(Stance.Believes, world.ShowProof("asiye", Innocent).Stance);
        AssertTrust(world, "ali", 65);
    }

    [Fact]
    public void Guilt_set_by_the_game_reveals_an_earlier_lie_only_when_something_confirms_it()
    {
        var world = Village();
        world.Tell("duran", "asiye", Stole, 1);
        world.SetBelief("asiye", DuranStole, 100);

        world.Tell("duran", "asiye", Stole, 2); // a repeat
        world.Tell("ali", "asiye", Stole, 2); // new, but about the other claim
        AssertTrust(world, "duran", 80);

        world.Tell("witness", "asiye", DuranStole, 3);
        AssertTrust(world, "duran", 20);
    }

    [Fact]
    public void The_settings_decide_the_losses()
    {
        var world = Village(settings: new EngineSettings { MistakenTrustDrop = 5, LiarTrustDrop = 40 });
        world.Tell("ali", "asiye", Stole, 1);

        world.ShowProof("asiye", Innocent);
        AssertTrust(world, "ali", 75);

        world.ExposeLie("asiye", "ali", Stole);
        AssertTrust(world, "ali", 40);
    }
}
