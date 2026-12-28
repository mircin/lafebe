namespace Lafebe.Tests;

public class ExaggerationTests
{
    private const string Flew = "miller-flew";
    private const string Fell = "miller-fell";

    // Trust 80 and skepticism 50 with the default settings give 48 for an ordinary claim.
    private const int OrdinaryStrength = 48;

    private static KnowledgeWorld Village()
    {
        var world = new KnowledgeWorld();
        world.AddPerson("miller");
        world.AddPerson("teller");
        world.AddPerson("listener");
        world.SetTrust("listener", "teller", 80);
        return world;
    }

    private static int StrengthAfterHearing(KnowledgeWorld world, string claim)
    {
        world.Tell("teller", "listener", claim, 1);
        return world.GetBelief("listener", claim).Strength;
    }

    // Every claim has a score of 0-100.
    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public void Exaggeration_outside_0_to_100_is_rejected(int exaggeration)
    {
        var world = Village();

        Assert.Throws<ArgumentOutOfRangeException>(() => world.AddClaim(Flew, "sky", exaggeration));
        Assert.Throws<ArgumentOutOfRangeException>(() => world.AddClaim(Flew, "sky", "miller", Tone.Good, exaggeration));
        Assert.Throws<ArgumentException>(() => world.GetBelief("listener", Flew));
    }

    // More exaggeration, less conviction. Calculated by hand: 48 * (100 - exaggeration) / 100, rounded down.
    [Theory]
    [InlineData(0, 48)]
    [InlineData(1, 47)]
    [InlineData(25, 36)]
    [InlineData(50, 24)]
    [InlineData(75, 12)]
    [InlineData(100, 0)]
    public void The_more_exaggerated_a_claim_is_the_less_one_telling_convinces(int exaggeration, int expected)
    {
        var aboutNobody = Village();
        aboutNobody.AddClaim(Flew, "sky", exaggeration);
        var aboutMiller = Village();
        aboutMiller.AddClaim(Flew, "sky", "miller", Tone.Good, exaggeration);

        Assert.Equal(expected, StrengthAfterHearing(aboutNobody, Flew));
        Assert.Equal(expected, StrengthAfterHearing(aboutMiller, Flew));
    }

    [Fact]
    public void A_claim_is_ordinary_unless_the_game_says_otherwise()
    {
        var world = Village();
        world.AddClaim(Flew, "sky");
        world.AddClaim(Fell, "ground", "miller", Tone.Bad);

        Assert.Equal(OrdinaryStrength, StrengthAfterHearing(world, Flew));
        Assert.Equal(OrdinaryStrength, StrengthAfterHearing(world, Fell));
    }

    // Hatred makes 48 into 76 and love into 19; half of each remains.
    [Theory]
    [InlineData(0, 38)]
    [InlineData(100, 9)]
    public void Exaggeration_and_affection_work_together(int affection, int expected)
    {
        var world = Village();
        world.AddClaim(Flew, "sky", "miller", Tone.Bad, exaggeration: 50);
        world.SetAffection("listener", "miller", affection);

        Assert.Equal(expected, StrengthAfterHearing(world, Flew));
    }

    // Stubbornness 50 leaves 70 percent of the impact as wear, at most 30.
    [Theory]
    [InlineData(0, 60)]
    [InlineData(50, 74)]
    [InlineData(100, 90)]
    public void An_exaggerated_claim_wears_an_opposing_old_belief_less(int exaggeration, int expected)
    {
        var world = Village();
        world.AddClaim(Flew, "sky", exaggeration);
        world.AddClaim(Fell, "sky");
        world.AddContradiction(Flew, Fell);
        world.SetBelief("listener", Fell, 90);

        StrengthAfterHearing(world, Flew);

        Assert.Equal(expected, world.GetBelief("listener", Fell).Strength);
    }

    // Exaggeration is about how a claim sounds, not whether it is true. Proof ignores it.
    [Theory]
    [InlineData(0, 100)]
    [InlineData(100, 0)]
    public void Either_claim_can_turn_out_true_whatever_their_exaggeration(int flewExaggeration, int fellExaggeration)
    {
        foreach (var (truth, lie) in new[] { (Flew, Fell), (Fell, Flew) })
        {
            var world = Village();
            world.AddClaim(Flew, "sky", flewExaggeration);
            world.AddClaim(Fell, "sky", fellExaggeration);
            world.AddContradiction(Flew, Fell);
            world.SetBelief("listener", lie, 90);

            Reaction reaction = world.ShowProof("listener", truth);

            Assert.Equal(Stance.Believes, reaction.Stance);
            Assert.Equal(100, world.GetBelief("listener", truth).Strength);
            Assert.Equal(0, world.GetBelief("listener", lie).Strength);
        }
    }

    // Importance 50 and anger 50 leave three quarters of 50, rounded down.
    [Theory]
    [InlineData(0)]
    [InlineData(50)]
    [InlineData(100)]
    public void Exaggeration_does_not_change_how_strongly_people_react(int exaggeration)
    {
        var world = Village();
        world.AddClaim(Flew, "sky", exaggeration);

        Assert.Equal(37, world.Tell("teller", "listener", Flew, 1).Intensity);
    }

    // Exaggeration does not change how fast a claim travels; how long people go on telling it is in EagernessTests.
    [Fact]
    public void An_exaggerated_claim_travels_exactly_like_an_ordinary_one()
    {
        string[] Travel(int seed, int exaggeration)
        {
            const int people = 15;
            var world = new KnowledgeWorld(new EngineSettings { EagernessDays = 0, EagernessDropPerTeller = 0 }, seed);
            world.AddClaim(Flew, "sky", exaggeration);
            for (int i = 0; i < people; i++)
                world.AddPerson("p" + i, new Traits { Talkativeness = 60 });
            for (int i = 0; i < people; i++)
            {
                world.AddRelationship("p" + i, "p" + (i + 1) % people);
                world.AddRelationship("p" + i, "p" + (i + 4) % people);
            }
            world.Tell("p1", "p0", Flew, 1);

            var tellings = new List<Telling>();
            for (int day = 2; day <= 8; day++)
                tellings.AddRange(world.AdvanceDay(day));
            return tellings.Select(t => $"{t.Day}:{t.SpeakerId}>{t.ListenerId}").ToArray();
        }

        for (int seed = 0; seed < 10; seed++)
        {
            string[] ordinary = Travel(seed, exaggeration: 0);
            Assert.NotEmpty(ordinary);
            Assert.Equal(ordinary, Travel(seed, exaggeration: 50));
            Assert.Equal(ordinary, Travel(seed, exaggeration: 100));
        }
    }
}
