namespace Lafebe.Tests;

public class AffectionTests
{
    private const string Theft = "theft";
    private const string Stole = "baker-stole";
    private const string Innocent = "baker-innocent";
    private const string Rain = "rain-is-coming";

    // Trust 80 and skepticism 50 with the default settings, no affection involved.
    private const int NeutralStrength = 48;

    /// <summary>The listener trusts "teller" at 80. Affection for the baker is left unset when null.</summary>
    private static KnowledgeWorld Village(int? affection = null, int honesty = 50, int stubbornness = 50)
    {
        var world = new KnowledgeWorld();
        world.AddPerson("baker");
        world.AddPerson("teller");
        world.AddPerson("listener", new Traits { Honesty = honesty, Stubbornness = stubbornness });
        world.AddClaim(Stole, Theft, "baker", Tone.Bad);
        world.AddClaim(Innocent, Theft, "baker", Tone.Good);
        world.AddClaim(Rain, "weather");
        world.AddContradiction(Stole, Innocent);
        world.SetTrust("listener", "teller", 80);
        if (affection.HasValue)
            world.SetAffection("listener", "baker", affection.Value);
        return world;
    }

    private static Belief Hear(KnowledgeWorld world, string claim, string listener = "listener")
    {
        world.Tell("teller", listener, claim, 1);
        return world.GetBelief(listener, claim);
    }

    // 1. A claim can be about a person, and its tone matters.
    [Fact]
    public void The_same_affection_works_in_opposite_ways_for_good_and_bad_claims()
    {
        Assert.True(Hear(Village(affection: 90), Innocent).Strength > NeutralStrength);
        Assert.True(Hear(Village(affection: 90), Stole).Strength < NeutralStrength);
    }

    [Fact]
    public void A_claim_cannot_be_about_an_unknown_person()
    {
        Assert.Throws<ArgumentException>(() => Village().AddClaim("x", Theft, "nobody", Tone.Bad));
    }

    [Fact]
    public void A_claim_with_an_undefined_tone_is_rejected()
    {
        var world = Village();

        Assert.Throws<ArgumentOutOfRangeException>(() => world.AddClaim("x", Theft, "baker", (Tone)7));
        Assert.Throws<ArgumentException>(() => world.GetBelief("listener", "x"));
    }

    // 2. Bad words
    [Fact]
    public void Bad_words_convince_a_hater_more_easily_and_a_friend_less_easily()
    {
        Belief hater = Hear(Village(affection: 0), Stole);
        Belief neutral = Hear(Village(affection: 50), Stole);
        Belief friend = Hear(Village(affection: 100), Stole);

        Assert.True(hater.Strength > neutral.Strength);
        Assert.True(neutral.Strength > friend.Strength);
        Assert.Equal(Stance.Believes, hater.Stance);
        Assert.Equal(Stance.Undecided, neutral.Stance);
    }

    // 3. Good words
    [Fact]
    public void Good_words_convince_a_friend_more_easily_and_a_hater_less_easily()
    {
        Belief hater = Hear(Village(affection: 0), Innocent);
        Belief neutral = Hear(Village(affection: 50), Innocent);
        Belief friend = Hear(Village(affection: 100), Innocent);

        Assert.True(friend.Strength > neutral.Strength);
        Assert.True(neutral.Strength > hater.Strength);
        Assert.Equal(Stance.Believes, friend.Stance);
        Assert.Equal(Stance.Undecided, neutral.Stance);
    }

    // Calculated by hand: 48 without affection, changed by at most 60 percent, rounded down.
    [Theory]
    [InlineData(Stole, 0, 76)]
    [InlineData(Stole, 25, 62)]
    [InlineData(Stole, 75, 33)]
    [InlineData(Stole, 100, 19)]
    [InlineData(Innocent, 0, 19)]
    [InlineData(Innocent, 25, 33)]
    [InlineData(Innocent, 75, 62)]
    [InlineData(Innocent, 100, 76)]
    public void Affection_changes_the_effect_of_words_by_up_to_60_percent(string claim, int affection, int expected)
    {
        Assert.Equal(expected, Hear(Village(affection), claim).Strength);
    }

    // Calculated by hand: trust 40 gives an impact of 24; affection makes it 38, 24 or 9;
    // stubbornness 50 then leaves a wear of 26, 16 or 6.
    [Theory]
    [InlineData(0, 64)]
    [InlineData(50, 74)]
    [InlineData(100, 84)]
    public void Affection_changes_how_fast_an_opposing_old_belief_wears_away(int affection, int expected)
    {
        var world = Village(affection);
        world.SetTrust("listener", "teller", 40);
        world.SetBelief("listener", Innocent, 90);

        Hear(world, Stole);

        Assert.Equal(expected, world.GetBelief("listener", Innocent).Strength);
    }

    [Fact]
    public void Even_hatred_cannot_wear_more_than_30_in_one_hearing()
    {
        var world = Village(affection: 0);
        world.SetBelief("listener", Innocent, 90);

        Hear(world, Stole);

        Assert.Equal(60, world.GetBelief("listener", Innocent).Strength);
    }

    // 4. Neutral affection or no subject: as if affection did not exist.
    [Fact]
    public void Neutral_affection_changes_nothing()
    {
        Assert.Equal(NeutralStrength, Hear(Village(affection: 50), Stole).Strength);
        Assert.Equal(NeutralStrength, Hear(Village(affection: 50), Innocent).Strength);
        Assert.Equal(NeutralStrength, Hear(Village(affection: null), Stole).Strength);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(100)]
    public void Affection_does_not_matter_for_a_claim_about_nobody(int affection)
    {
        var world = Village();
        foreach (string person in new[] { "baker", "teller", "listener" })
            world.SetAffection("listener", person, affection);

        Assert.Equal(NeutralStrength, Hear(world, Rain).Strength);
    }

    // 5. Affection is for the subject, trust is for the speaker.
    [Theory]
    [InlineData(0)]
    [InlineData(100)]
    public void Liking_the_speaker_or_trusting_the_subject_changes_nothing(int value)
    {
        var likesSpeaker = Village();
        likesSpeaker.SetAffection("listener", "teller", value);
        var trustsSubject = Village();
        trustsSubject.SetTrust("listener", "baker", value);

        Assert.Equal(NeutralStrength, Hear(likesSpeaker, Stole).Strength);
        Assert.Equal(NeutralStrength, Hear(trustsSubject, Stole).Strength);
    }

    [Fact]
    public void Setting_affection_leaves_trust_in_the_same_person_alone()
    {
        var world = Village();
        world.SetTrust("listener", "baker", 80);
        world.SetAffection("listener", "baker", 0);

        world.Tell("baker", "listener", Rain, 1);

        Assert.Equal(NeutralStrength, world.GetBelief("listener", Rain).Strength);
    }

    [Fact]
    public void Affection_is_one_way()
    {
        var world = Village();
        world.SetAffection("baker", "listener", 0);

        Assert.Equal(NeutralStrength, Hear(world, Stole).Strength);
    }

    // 6. Proof
    [Theory]
    [InlineData(0, 50, Stance.Believes)]
    [InlineData(100, 50, Stance.Believes)]
    [InlineData(0, 95, Stance.Undecided)]
    [InlineData(100, 95, Stance.Undecided)]
    public void Affection_does_not_change_what_proof_does(int affection, int stubbornness, Stance expected)
    {
        var world = Village(affection, stubbornness: stubbornness);
        world.SetBelief("listener", Innocent, 90);

        world.ShowProof("listener", Stole);

        Assert.Equal(expected, world.GetBelief("listener", Stole).Stance);
        Assert.Equal(expected == Stance.Believes ? 100 : 0, world.GetBelief("listener", Stole).Strength);
        Assert.Equal(0, world.GetBelief("listener", Innocent).Strength);
    }

    // 7. Who defends
    [Theory]
    [InlineData(90, 10, true)]
    [InlineData(10, 90, true)]
    [InlineData(10, 10, false)]
    [InlineData(50, 50, false)]
    [InlineData(59, 69, false)]
    [InlineData(60, 69, true)]
    [InlineData(59, 70, true)]
    public void A_disbeliever_defends_out_of_affection_or_honesty(int affection, int honesty, bool expected)
    {
        var world = Village(affection, honesty);
        world.SetBelief("listener", Innocent, 90);

        Assert.Equal(Stance.Disbelieves, Hear(world, Stole).Stance);
        Assert.Equal(expected, world.WouldDefend("listener", Stole));
    }

    [Fact]
    public void Rejecting_good_words_is_not_a_defence()
    {
        var world = Village(affection: 100, honesty: 100);
        world.SetBelief("listener", Stole, 100);

        Assert.Equal(Stance.Disbelieves, Hear(world, Innocent).Stance);
        Assert.False(world.WouldDefend("listener", Innocent));
    }

    [Fact]
    public void There_is_nobody_to_defend_when_the_claim_is_about_nobody()
    {
        var world = Village(affection: 100, honesty: 100);
        world.AddClaim("dry-week", "weather");
        world.AddContradiction(Rain, "dry-week");
        world.SetBelief("listener", "dry-week", 90);

        Assert.Equal(Stance.Disbelieves, Hear(world, Rain).Stance);
        Assert.False(world.WouldDefend("listener", Rain));
    }

    // 8. Everyone who does not reject the claim stays out of it, however loving and honest.
    [Theory]
    [InlineData(Stance.Unaware)]
    [InlineData(Stance.Indifferent)]
    [InlineData(Stance.Undecided)]
    [InlineData(Stance.Believes)]
    public void Only_a_disbeliever_defends(Stance stance)
    {
        var world = Village(affection: 100, honesty: 100);
        if (stance == Stance.Indifferent)
        {
            world.SetImportance("listener", Theft, 5);
            world.SetBelief("listener", Innocent, 90);
        }
        if (stance != Stance.Unaware)
            Hear(world, Stole);
        if (stance == Stance.Believes)
            world.ShowProof("listener", Stole);

        Assert.Equal(stance, world.GetBelief("listener", Stole).Stance);
        Assert.False(world.WouldDefend("listener", Stole));
    }

    // Claims about the listener: people are on their own side.
    [Fact]
    public void People_resist_bad_words_about_themselves_and_defend_themselves()
    {
        var world = Village();
        world.SetTrust("baker", "teller", 80);
        Assert.True(Hear(world, Stole, "baker").Strength < NeutralStrength);

        world.SetBelief("baker", Innocent, 100);

        Assert.True(world.WouldDefend("baker", Stole));
    }
}
