namespace Lafebe.Tests;

/// <summary>Ready-made traits and attitudes, and stats of a game as numbers of the engine.</summary>
public class PresetTests
{
    private static int[] Values(Traits t) =>
        new[] { t.Skepticism, t.Stubbornness, t.Anger, t.Talkativeness, t.Pride, t.Honesty };

    private static KnowledgeWorld World(Traits? traits = null)
    {
        var world = new KnowledgeWorld();
        world.AddPerson("ana", traits);
        world.AddPerson("bo");
        world.SetPersonText("ana", "Ana");
        world.SetPersonText("bo", "Bo");
        return world;
    }

    // Traits
    [Theory]
    [InlineData(TraitPreset.Skeptical, 75, 50, 50, 50, 50, 50, "skeptical")]
    [InlineData(TraitPreset.Gullible, 25, 50, 50, 50, 50, 50, "easily convinced")]
    [InlineData(TraitPreset.Stubborn, 50, 75, 50, 50, 50, 50, "stubborn")]
    [InlineData(TraitPreset.OpenMinded, 50, 25, 50, 50, 50, 50, "quick to change your mind")]
    [InlineData(TraitPreset.HotTempered, 50, 50, 75, 50, 50, 50, "hot-tempered")]
    [InlineData(TraitPreset.Calm, 50, 50, 25, 50, 50, 50, "calm")]
    [InlineData(TraitPreset.Gossip, 50, 50, 50, 75, 50, 50, "talkative")]
    [InlineData(TraitPreset.Quiet, 50, 50, 50, 25, 50, 50, "quiet")]
    [InlineData(TraitPreset.Proud, 50, 50, 50, 50, 75, 50, "proud")]
    [InlineData(TraitPreset.Humble, 50, 50, 50, 50, 25, 50, "humble")]
    [InlineData(TraitPreset.Honest, 50, 50, 50, 50, 50, 75, "honest")]
    [InlineData(TraitPreset.Dishonest, 50, 50, 50, 50, 50, 25, "dishonest")]
    public void A_preset_sets_one_trait_and_the_character_text_says_so(
        TraitPreset preset, int skepticism, int stubbornness, int anger, int talkativeness, int pride, int honesty, string word)
    {
        Traits traits = Traits.From(preset);

        Assert.Equal(new[] { skepticism, stubbornness, anger, talkativeness, pride, honesty }, Values(traits));
        Assert.StartsWith($"You are Ana.\nYou are {word}.\n", World(traits).DescribeCharacter("ana"));
    }

    [Fact]
    public void Presets_add_up_in_any_order()
    {
        var expected = new[] { 50, 50, 50, 75, 75, 25 };

        Assert.Equal(expected, Values(Traits.From(TraitPreset.Gossip, TraitPreset.Proud, TraitPreset.Dishonest)));
        Assert.Equal(expected, Values(Traits.From(TraitPreset.Dishonest, TraitPreset.Gossip, TraitPreset.Proud)));
        Assert.Equal(expected, Values(Traits.From(TraitPreset.Proud, TraitPreset.Dishonest, TraitPreset.Gossip, TraitPreset.Proud)));
        Assert.Equal(Values(new Traits()), Values(Traits.From()));
    }

    [Fact]
    public void Exactly_the_opposites_exclude_each_other()
    {
        TraitPreset[] all = Enum.GetValues<TraitPreset>();
        foreach (TraitPreset one in all)
        {
            foreach (TraitPreset other in all.Where(other => other != one))
            {
                // Opposites speak of the same trait.
                bool opposite = Values(Traits.From(one)).Zip(Values(Traits.From(other))).Any(pair => pair.First != 50 && pair.Second != 50);
                if (opposite)
                    Assert.Throws<ArgumentException>(() => Traits.From(one, TraitPresetOnAnotherTrait(one), other));
                else
                    Assert.Equal(2, Values(Traits.From(one, other)).Count(value => value != 50));
            }
        }
    }

    private static TraitPreset TraitPresetOnAnotherTrait(TraitPreset preset) =>
        preset is TraitPreset.Honest or TraitPreset.Dishonest ? TraitPreset.Calm : TraitPreset.Honest;

    [Fact]
    public void Every_value_can_be_changed_afterwards_without_touching_the_next_one()
    {
        Traits traits = Traits.From(TraitPreset.Honest);
        traits.Honesty = 95;
        traits.Pride = 10;

        Assert.Equal(new[] { 50, 50, 50, 50, 10, 95 }, Values(traits));
        Assert.Equal(75, Traits.From(TraitPreset.Honest).Honesty);
    }

    [Fact]
    public void Unknown_presets_are_rejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Traits.From((TraitPreset)12));
        Assert.Throws<ArgumentOutOfRangeException>(() => Traits.From((TraitPreset)(-1)));
        Assert.Throws<ArgumentNullException>(() => Traits.From(null!));
        Assert.Throws<ArgumentOutOfRangeException>(() => World().SetAttitude("ana", "bo", (AttitudePreset)6));
    }

    // With the default settings a preset does in the game what its name promises.
    [Fact]
    public void Presets_pass_the_thresholds_that_go_with_them()
    {
        var settings = new EngineSettings();

        Assert.True(Traits.From(TraitPreset.Stubborn).Stubbornness >= settings.RefuseProofAt);
        Assert.True(Traits.From(TraitPreset.Gossip).Talkativeness >= settings.TellSecretsAtTalkativeness);
        Assert.True(Traits.From(TraitPreset.Proud).Pride >= settings.LieAtPride);
        Assert.True(Traits.From(TraitPreset.Honest).Honesty >= settings.DefendAtHonesty);
        Assert.True(Traits.From(TraitPreset.Dishonest).Honesty < settings.LieBelowHonesty);
    }

    // Attitudes
    [Theory]
    [InlineData(AttitudePreset.Family, 75, 90, "You love them. You trust them.")]
    [InlineData(AttitudePreset.CloseFriend, 85, 80, "A close friend. You trust them completely.")]
    [InlineData(AttitudePreset.Friend, 70, 70, "You like them. You trust them.")]
    [InlineData(AttitudePreset.Acquaintance, 50, 50, "You are not sure how far to trust them.")]
    [InlineData(AttitudePreset.Rival, 30, 30, "You dislike them. You do not trust them much.")]
    [InlineData(AttitudePreset.Enemy, 10, 10, "You hate them. You do not trust them at all.")]
    public void An_attitude_sets_trust_and_affection_in_one_direction(AttitudePreset preset, int trust, int affection, string words)
    {
        var world = World();
        world.SetTrust("bo", "ana", 33);
        world.SetAffection("bo", "ana", 44);

        world.SetAttitude("ana", "bo", preset);

        Assert.Equal((trust, affection), (world.GetTrust("ana", "bo"), world.GetAffection("ana", "bo")));
        Assert.Equal((33, 44), (world.GetTrust("bo", "ana"), world.GetAffection("bo", "ana")));
        world.AddRelationship("ana", "bo");
        Assert.Contains($"- Bo: {words}\n", world.DescribeCharacter("ana"));
    }

    [Fact]
    public void An_attitude_does_not_make_people_talk()
    {
        var world = new KnowledgeWorld(new EngineSettings { TalkChance = 100, EagernessDays = 0 });
        world.AddPerson("ana", new Traits { Talkativeness = 100 });
        world.AddPerson("bo");
        world.AddClaim("news", "news");
        world.Tell("bo", "ana", "news", 0);
        world.AddPerson("cem");
        world.SetAttitude("ana", "cem", AttitudePreset.Family);
        Assert.Empty(world.AdvanceDay(1));

        world.AddRelationship("ana", "cem");
        Assert.Single(world.AdvanceDay(2));
    }

    [Fact]
    public void An_attitude_needs_two_known_people()
    {
        var world = World();

        Assert.Throws<ArgumentException>(() => world.SetAttitude("ana", "nobody", AttitudePreset.Friend));
        Assert.Throws<ArgumentException>(() => world.SetAttitude("nobody", "bo", AttitudePreset.Friend));
        Assert.Throws<ArgumentException>(() => world.SetAttitude("ana", "ana", AttitudePreset.Enemy));
        Assert.Equal(new EngineSettings().DefaultSelfAffection, world.GetAffection("ana", "ana"));
    }

    // Stats
    [Theory]
    [InlineData(1, 1, 20, 0)]
    [InlineData(20, 1, 20, 100)]
    [InlineData(10, 1, 20, 47)] // 9 / 19 = 47.4
    [InlineData(11, 1, 20, 53)] // 10 / 19 = 52.6
    [InlineData(-100, -100, 100, 0)]
    [InlineData(0, -100, 100, 50)]
    [InlineData(-99, -100, 100, 1)] // 0.5 goes up
    [InlineData(100, -100, 100, 100)]
    [InlineData(37, 0, 100, 37)]
    [InlineData(-3, -5, -1, 50)]
    [InlineData(int.MinValue, int.MinValue, int.MaxValue, 0)]
    [InlineData(int.MaxValue, int.MinValue, int.MaxValue, 100)]
    public void A_stat_keeps_its_place_in_its_range(int value, int min, int max, int expected)
    {
        Assert.Equal(expected, StatConverter.ToPercent(value, min, max));
    }

    [Theory]
    [InlineData(1, 1, 20, 100)]
    [InlineData(20, 1, 20, 0)]
    [InlineData(3, 1, 20, 89)] // 17 / 19 = 89.47
    [InlineData(0, -100, 100, 50)]
    [InlineData(int.MinValue, int.MinValue, int.MaxValue, 100)]
    public void An_inverted_stat_counts_from_the_other_end(int value, int min, int max, int expected)
    {
        Assert.Equal(expected, StatConverter.ToPercent(value, min, max, inverted: true));
    }

    [Theory]
    [InlineData(0, 1, 20, typeof(ArgumentOutOfRangeException))]
    [InlineData(21, 1, 20, typeof(ArgumentOutOfRangeException))]
    [InlineData(5, 5, 5, typeof(ArgumentException))]
    [InlineData(5, 20, 1, typeof(ArgumentException))]
    public void What_does_not_fit_the_range_is_an_error(int value, int min, int max, Type error)
    {
        Assert.Throws(error, () => StatConverter.ToPercent(value, min, max));
        Assert.Throws(error, () => StatConverter.ToPercent(value, min, max, inverted: true));
    }
}
