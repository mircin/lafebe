namespace Lafebe.Tests;

/// <summary>How readily a claim is accepted, and what people say when they give away their own secret.</summary>
public class BelievabilityTests
{
    private const string Sale = "inn-for-sale";
    private const string Kept = "inn-stays";

    private static KnowledgeWorld Village(int trust = 50, int skepticism = 50)
    {
        var world = new KnowledgeWorld();
        world.AddPerson("owner");
        world.AddPerson("teller");
        world.AddPerson("listener", new Traits { Skepticism = skepticism });
        world.SetTrust("listener", "owner", trust);
        world.SetTrust("listener", "teller", trust);
        return world;
    }

    private static Belief Hear(KnowledgeWorld world, string teller = "teller", string claim = Sale)
    {
        world.Tell(teller, "listener", claim, 1);
        return world.GetBelief("listener", claim);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public void Believability_outside_0_to_100_is_rejected(int believability)
    {
        var world = Village();

        Assert.Throws<ArgumentOutOfRangeException>(() => world.AddClaim(Sale, "inn", believability: believability));
        Assert.Throws<ArgumentOutOfRangeException>(
            () => world.AddClaim(Sale, "inn", "owner", Tone.Good, believability: believability));
    }

    // By hand, trust 80 and skepticism 50: the skepticism that is left is 50 * (100 - believability) / 100,
    // and 80 percent of it is held back from 80.
    [Theory]
    [InlineData(0, 48)]
    [InlineData(50, 64)]
    [InlineData(60, 67)]
    [InlineData(100, 80)]
    public void The_more_believable_a_claim_is_the_less_skepticism_matters(int believability, int expected)
    {
        var aboutNobody = Village(trust: 80);
        aboutNobody.AddClaim(Sale, "inn", believability: believability);
        var aboutOwner = Village(trust: 80);
        aboutOwner.AddClaim(Sale, "inn", "owner", Tone.Bad, believability: believability);

        Assert.Equal(expected, Hear(aboutNobody).Strength);
        Assert.Equal(expected, Hear(aboutOwner).Strength);
    }

    [Fact]
    public void Without_a_believability_a_claim_is_heard_as_if_it_were_0()
    {
        var world = Village(trust: 80);
        world.AddClaim(Sale, "inn");

        Assert.Equal(48, Hear(world).Strength);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(50)]
    [InlineData(100)]
    public void One_hearing_of_the_most_believable_claim_from_someone_trusted_halfway_is_enough(int skepticism)
    {
        var world = Village(trust: 50, skepticism);
        world.AddClaim(Sale, "inn", believability: 100);

        Assert.Equal(Stance.Believes, Hear(world).Stance);
    }

    [Fact]
    public void Believability_does_not_replace_trust()
    {
        var world = Village(trust: 0, skepticism: 0);
        world.AddClaim(Sale, "inn", believability: 100);

        Assert.Equal((Stance.Undecided, 0), (Hear(world).Stance, Hear(world).Strength));
    }

    [Fact]
    public void Exaggeration_still_makes_a_believable_claim_harder_to_believe()
    {
        var world = Village(trust: 80);
        world.AddClaim(Sale, "inn", exaggeration: 50, believability: 100);

        Assert.Equal(40, Hear(world).Strength);
    }

    // First hand
    [Theory]
    [InlineData(50, 0, Stance.Believes)]
    [InlineData(50, 100, Stance.Believes)]
    [InlineData(100, 100, Stance.Believes)]
    [InlineData(30, 0, Stance.Undecided)]
    [InlineData(0, 0, Stance.Undecided)]
    public void Those_who_give_away_their_own_secret_are_believed_by_everyone_who_trusts_them_halfway(
        int trust, int skepticism, Stance expected)
    {
        var world = Village(trust, skepticism);
        world.AddClaim(Sale, "inn");
        world.SetSecret(Sale, "owner");

        Assert.Equal(expected, Hear(world, "owner").Stance);
    }

    [Fact]
    public void Nobody_else_is_believed_more_because_it_is_a_secret()
    {
        var world = Village(trust: 80);
        world.AddClaim(Sale, "inn");
        world.SetSecret(Sale, "owner");

        Assert.Equal(48, Hear(world).Strength);
    }

    [Fact]
    public void What_someone_says_is_not_their_secret_only_because_they_say_it()
    {
        var world = Village(trust: 80);
        world.AddClaim(Sale, "inn");

        Assert.Equal(48, Hear(world, "owner").Strength);
    }

    // Loving them makes bad words hard to believe, but not when they say it themselves. Hating them still helps.
    [Theory]
    [InlineData(100, 50)]
    [InlineData(50, 50)]
    [InlineData(0, 80)]
    public void Affection_does_not_stand_in_the_way_of_a_confession(int affection, int expected)
    {
        var world = Village(trust: 50, skepticism: 100);
        world.AddClaim(Sale, "inn", "owner", Tone.Bad);
        world.SetSecret(Sale, "owner");
        world.SetAffection("listener", "owner", affection);

        world.Tell("owner", "listener", Sale, 1);

        Assert.Equal(expected, world.GetBelief("listener", Sale).Strength);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Praising_oneself_is_not_giving_away_a_secret(bool isSecret)
    {
        var world = Village(trust: 80);
        world.AddClaim(Kept, "inn", "owner", Tone.Good);
        if (isSecret)
            world.SetSecret(Kept, "owner");

        Assert.Equal(48, Hear(world, "owner", Kept).Strength);
    }
}
