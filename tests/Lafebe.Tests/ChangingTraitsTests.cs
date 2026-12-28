namespace Lafebe.Tests;

public class ChangingTraitsTests
{
    /// <summary>Finn heard from Anna that Tom steals, and he talks to Anna and Ben.</summary>
    private static KnowledgeWorld World(Traits finn)
    {
        var world = new KnowledgeWorld(new EngineSettings { TalkChance = 100, EagernessDays = 0 });
        world.AddPerson("finn", finn);
        world.AddPerson("anna");
        world.AddPerson("tom");
        world.AddPerson("ben");
        world.AddRelationship("finn", "anna");
        world.AddRelationship("finn", "ben");
        world.AddClaim("steals", "theft", "tom", Tone.Bad);
        world.AddClaim("honest", "theft", "tom", Tone.Good);
        world.AddContradiction("steals", "honest");
        world.Tell("anna", "finn", "steals", 0);
        return world;
    }

    [Fact]
    public void Traits_can_be_read_and_changed_one_at_a_time()
    {
        KnowledgeWorld world = World(new Traits { Pride = 70, Honesty = 20 });

        Traits finn = world.GetTraits("finn");
        finn.Honesty = 90;
        Assert.Equal(20, world.GetTraits("finn").Honesty);

        world.SetTraits("finn", finn);
        finn.Honesty = 1;
        Assert.Equal(90, world.GetTraits("finn").Honesty);
        Assert.Equal(70, world.GetTraits("finn").Pride);
    }

    [Fact]
    public void Somebody_who_becomes_honest_stops_lying()
    {
        KnowledgeWorld world = World(new Traits { Honesty = 10 });
        world.SetAffection("finn", "tom", 0);
        world.ShowProof("finn", "honest");
        Assert.Equal(SpeechKind.Lie, world.WhatWouldSay("finn", "steals").Kind);

        world.SetTraits("finn", new Traits { Honesty = 90 });

        Assert.Equal(SpeechKind.CounterClaim, world.WhatWouldSay("finn", "steals").Kind);
    }

    [Fact]
    public void Somebody_who_falls_silent_tells_nothing_more_by_themselves()
    {
        KnowledgeWorld world = World(new Traits { Talkativeness = 100 });
        Assert.True(world.MightTalk("finn", 1));
        world.SetTraits("finn", new Traits { Talkativeness = 0 });

        Assert.False(world.MightTalk("finn", 1));
        Assert.Empty(Enumerable.Range(1, 5).SelectMany(day => world.AdvanceDay(day)));
        world.SetTraits("finn", new Traits { Talkativeness = 100 });
        Assert.NotEmpty(world.AdvanceDay(6));
    }

    [Fact]
    public void Beliefs_and_feelings_stay_and_only_what_is_heard_later_counts_differently()
    {
        KnowledgeWorld world = World(new Traits { Skepticism = 0 });
        world.SetTrust("finn", "anna", 100);
        world.Tell("anna", "finn", "steals", 1);
        Stance before = world.GetBelief("finn", "steals").Stance;
        int trust = world.GetTrust("finn", "tom"), affection = world.GetAffection("finn", "tom");
        Assert.Equal(Stance.Believes, before);

        world.SetTraits("finn", new Traits { Skepticism = 100 });

        Assert.Equal((before, trust, affection), (world.GetBelief("finn", "steals").Stance, world.GetTrust("finn", "tom"), world.GetAffection("finn", "tom")));
        world.AddClaim("fire", "fire");
        world.Tell("anna", "finn", "fire", 2);
        Assert.NotEqual(Stance.Believes, world.GetBelief("finn", "fire").Stance);
    }

    [Fact]
    public void Somebody_who_becomes_gullible_no_longer_rejects_what_sounds_impossible()
    {
        KnowledgeWorld world = World(new Traits { Skepticism = 100 });
        world.AddClaim("dragon", "dragon", exaggeration: 60);
        world.Tell("anna", "finn", "dragon", 1);
        Belief before = world.GetBelief("finn", "dragon");
        Assert.Equal(Stance.Disbelieves, before.Stance);

        world.SetTraits("finn", new Traits { Skepticism = 0 });

        Assert.Equal((Stance.Undecided, before.Strength), (world.GetBelief("finn", "dragon").Stance, world.GetBelief("finn", "dragon").Strength));
    }

    [Fact]
    public void The_change_is_in_the_character_text_and_in_the_save()
    {
        KnowledgeWorld world = World(new Traits());
        foreach (string id in new[] { "finn", "anna", "tom", "ben" })
            world.SetPersonText(id, id);
        world.SetClaimText("steals", "Tom steals.");
        world.SetClaimText("honest", "Tom is honest.");
        Assert.DoesNotContain("hot-tempered", world.DescribeCharacter("finn"));
        world.SetTraits("finn", new Traits { Anger = 80 });

        Assert.Contains("hot-tempered", world.DescribeCharacter("finn"));
        Assert.Equal(80, KnowledgeWorld.Load(world.Save()).GetTraits("finn").Anger);
    }

    [Fact]
    public void Setting_the_same_traits_changes_nothing()
    {
        KnowledgeWorld world = World(new Traits { Anger = 80 });
        string before = world.Save();
        world.SetTraits("finn", world.GetTraits("finn"));

        Assert.Equal(before, world.Save());
        Assert.Throws<ArgumentException>(() => world.GetTraits("nobody"));
        Assert.Throws<ArgumentException>(() => world.SetTraits("nobody", new Traits()));
        Assert.Throws<ArgumentNullException>(() => world.SetTraits("finn", null!));
    }
}
