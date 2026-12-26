namespace Lafebe.Tests;

public class UndecidedTests
{
    private const string Theft = "theft";
    private const string BakerStole = "baker-stole";
    private const string BakerInnocent = "baker-innocent";

    /// <summary>The listener cares about the theft, trusts "friend" fully and "stranger" not at all.</summary>
    private static KnowledgeWorld Village(int stubbornness = 0)
    {
        var world = new KnowledgeWorld();
        world.AddClaim(BakerStole, Theft);
        world.AddClaim(BakerInnocent, Theft);
        world.AddContradiction(BakerStole, BakerInnocent);

        world.AddPerson("listener", new Traits { Skepticism = 0, Stubbornness = stubbornness });
        world.AddPerson("friend");
        world.AddPerson("stranger");
        world.SetImportance("listener", Theft, 80);
        world.SetTrust("listener", "friend", 100);
        world.SetTrust("listener", "stranger", 0);
        return world;
    }

    // 1. Heard it, cares, but believes neither side.
    [Theory]
    [InlineData(0)]
    [InlineData(49)]
    public void Someone_who_believes_neither_side_is_undecided(int oldBelief)
    {
        var world = Village();
        if (oldBelief > 0)
            world.SetBelief("listener", BakerInnocent, oldBelief);

        Reaction reaction = world.Tell("stranger", "listener", BakerStole, 1);

        Assert.Equal(Stance.Undecided, reaction.Stance);
        Assert.Equal(Stance.Undecided, world.GetBelief("listener", BakerStole).Stance);
    }

    // 2. Believes something that contradicts it.
    [Fact]
    public void Someone_who_believes_the_opposite_disbelieves()
    {
        var world = Village();
        world.SetBelief("listener", BakerInnocent, 50);

        Reaction reaction = world.Tell("stranger", "listener", BakerStole, 1);

        Assert.Equal(Stance.Disbelieves, reaction.Stance);
        Assert.Equal(Stance.Believes, world.GetBelief("listener", BakerInnocent).Stance);
    }

    // 3. One reliable hearing can settle it either way.
    [Theory]
    [InlineData(BakerStole, Stance.Believes)]
    [InlineData(BakerInnocent, Stance.Disbelieves)]
    public void A_trusted_voice_can_move_an_undecided_person_to_either_side(string friendSays, Stance expected)
    {
        var world = Village();
        world.Tell("stranger", "listener", BakerStole, 1);
        Assert.Equal(Stance.Undecided, world.GetBelief("listener", BakerStole).Stance);

        world.Tell("friend", "listener", friendSays, 2);

        Assert.Equal(expected, world.GetBelief("listener", BakerStole).Stance);
    }

    // 4. Proof took the old belief away and the new one is not accepted yet.
    [Fact]
    public void Someone_who_lost_the_old_belief_but_refuses_the_proof_is_undecided_about_both()
    {
        var world = Village(stubbornness: 95);
        world.SetBelief("listener", BakerStole, 100);

        world.ShowProof("listener", BakerInnocent);

        Assert.Equal(Stance.Undecided, world.GetBelief("listener", BakerStole).Stance);
        Assert.Equal(Stance.Undecided, world.GetBelief("listener", BakerInnocent).Stance);
    }

    // 5. The three ways of not having an opinion.
    [Fact]
    public void Unaware_indifferent_and_undecided_people_can_be_told_apart()
    {
        var unaware = Village();
        var undecided = Village();
        var indifferent = Village();
        indifferent.SetImportance("listener", Theft, 5);
        undecided.Tell("stranger", "listener", BakerStole, 1);
        indifferent.Tell("stranger", "listener", BakerStole, 1);

        Assert.Equal(Stance.Unaware, unaware.GetBelief("listener", BakerStole).Stance);
        Assert.Equal(Stance.Undecided, undecided.GetBelief("listener", BakerStole).Stance);
        Assert.Equal(Stance.Indifferent, indifferent.GetBelief("listener", BakerStole).Stance);
    }

    [Fact]
    public void Someone_who_does_not_care_is_indifferent_even_when_they_believe_the_opposite()
    {
        var world = Village();
        world.SetImportance("listener", Theft, 5);
        world.SetBelief("listener", BakerInnocent, 90);

        Assert.Equal(Stance.Indifferent, world.Tell("friend", "listener", BakerStole, 1).Stance);
    }
}
