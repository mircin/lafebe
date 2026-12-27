using Lafebe.Demo;
using Lafebe.Village;

namespace Lafebe.Tests;

/// <summary>How people take what sounds too far-fetched: the skeptical wave it aside, the gullible may believe it.</summary>
public class FarFetchedTests
{
    private const string Prophet = "prophet";
    private const string Shepherd = "shepherd";

    private static KnowledgeWorld Village(int skepticism, int exaggeration, int trust = 80, int honesty = 50,
        EngineSettings? settings = null, Tone tone = Tone.Good)
    {
        var world = new KnowledgeWorld(settings ?? new EngineSettings { TalkChance = 100 });
        world.AddPerson("veli");
        world.AddPerson("teller");
        world.AddPerson("listener", new Traits { Skepticism = skepticism, Honesty = honesty, Talkativeness = 100, Pride = 100 });
        world.AddPerson("friend");
        foreach (string person in new[] { "veli", "teller", "listener", "friend" })
            world.SetPersonText(person, char.ToUpperInvariant(person[0]) + person[1..]);
        world.AddRelationship("listener", "friend");
        world.SetTrust("listener", "teller", trust);
        world.AddClaim(Prophet, "wonders", "veli", tone, exaggeration);
        world.AddClaim(Shepherd, "wonders", "veli", tone == Tone.Good ? Tone.Bad : Tone.Good);
        world.SetClaimText(Prophet, "Veli has become a prophet.");
        world.SetClaimText(Shepherd, "Veli is an ordinary shepherd.");
        return world;
    }

    private static Belief Hear(KnowledgeWorld world)
    {
        world.Tell("teller", "listener", Prophet, 1);
        return world.GetBelief("listener", Prophet);
    }

    // Exaggeration and skepticism together: from 100 on it is rejected.
    [Theory]
    [InlineData(75, 24, Stance.Undecided)]
    [InlineData(75, 25, Stance.Disbelieves)]
    [InlineData(75, 100, Stance.Disbelieves)]
    [InlineData(40, 59, Stance.Undecided)]
    [InlineData(40, 60, Stance.Disbelieves)]
    [InlineData(1, 98, Stance.Undecided)]
    [InlineData(1, 99, Stance.Disbelieves)]
    [InlineData(100, 0, Stance.Disbelieves)]
    public void The_skeptical_reject_what_the_gullible_wonder_about(int exaggeration, int skepticism, Stance expected)
    {
        KnowledgeWorld world = Village(skepticism, exaggeration, trust: 40);
        Reaction reaction = world.Tell("teller", "listener", Prophet, 1);
        Assert.Equal(expected, reaction.Stance);
        Assert.Equal(expected, world.GetBelief("listener", Prophet).Stance);
        Assert.True(reaction.Intensity > 0);
    }

    // By hand: trust 100 leaves 100, less 80 percent of the skepticism; the exaggeration counts for 50 + skepticism percent,
    // at most 100, rounded down.
    [Theory]
    [InlineData(0, 75, 63)] // 100, 37 off
    [InlineData(20, 75, 40)] // 84, 52 off
    [InlineData(50, 75, 15)] // 60, 75 off
    [InlineData(80, 75, 9)] // 36, 75 off
    [InlineData(0, 100, 50)]
    [InlineData(50, 100, 0)]
    public void Gullible_people_notice_less_of_the_exaggeration(int skepticism, int exaggeration, int expected)
    {
        Belief belief = Hear(Village(skepticism, exaggeration, trust: 100));
        Assert.Equal(expected, belief.Strength);
        Assert.Equal(expected >= 50 ? Stance.Believes : belief.Stance, belief.Stance);
    }

    [Fact]
    public void Nobody_rejects_an_ordinary_claim_for_how_it_sounds()
    {
        for (int skepticism = 0; skepticism <= 100; skepticism += 10)
        {
            // Not even if the game lets people reject as much as possible.
            Belief belief = Hear(Village(skepticism, 0, settings: new EngineSettings { RejectAt = 0 }));
            Assert.Equal(80 * (100 - skepticism * 80 / 100) / 100, belief.Strength);
            Assert.Equal(belief.Strength >= 50 ? Stance.Believes : Stance.Undecided, belief.Stance);
        }
    }

    [Fact]
    public void The_limit_is_a_setting()
    {
        Assert.Equal(Stance.Undecided, Hear(Village(30, 40)).Stance);
        Assert.Equal(Stance.Disbelieves, Hear(Village(30, 40, settings: new EngineSettings { RejectAt = 70 })).Stance);
        Assert.Equal(Stance.Undecided, Hear(Village(30, 40, settings: new EngineSettings { RejectAt = 71 })).Stance);
    }

    [Fact]
    public void Proof_and_indifference_count_more_than_how_it_sounds()
    {
        KnowledgeWorld world = Village(90, 100);
        Assert.Equal(Stance.Disbelieves, Hear(world).Stance);
        Assert.Equal(Stance.Believes, world.ShowProof("listener", Prophet).Stance);

        // A stubborn person who believed the opposite cannot accept the proof yet. They saw it, so it is not impossible.
        var stubborn = new KnowledgeWorld();
        stubborn.AddPerson("p", new Traits { Stubbornness = 100, Skepticism = 100 });
        stubborn.AddClaim("a", "t", exaggeration: 100);
        stubborn.AddClaim("b", "t");
        stubborn.AddContradiction("a", "b");
        stubborn.SetBelief("p", "b", 90);
        Assert.Equal(Stance.Undecided, stubborn.ShowProof("p", "a").Stance);

        KnowledgeWorld careless = Village(90, 100);
        careless.SetImportance("listener", "wonders", 0);
        Assert.Equal(Stance.Indifferent, Hear(careless).Stance);
    }

    // Whoever rejects it without knowing better
    [Theory]
    [InlineData(Tone.Good, 0)]
    [InlineData(Tone.Good, 100)]
    [InlineData(Tone.Bad, 0)]
    [InlineData(Tone.Bad, 100)]
    public void Who_rejects_it_denies_nothing_lies_about_nothing_and_blames_nobody(Tone tone, int honesty)
    {
        foreach (bool hasOpposite in new[] { false, true })
        {
            KnowledgeWorld world = Village(90, 75, honesty: honesty, tone: tone);
            if (hasOpposite) // there is one, but the listener does not know of it
                world.AddContradiction(Prophet, Shepherd);
            world.SetAffection("listener", "veli", honesty == 0 ? 0 : 100);
            Assert.Equal(Stance.Disbelieves, Hear(world).Stance);

            Speech speech = world.WhatWouldSay("listener", Prophet);
            Assert.Equal((SpeechKind.Claim, Prophet, null, LieMotive.None),
                (speech.Kind, speech.ClaimId, speech.DeniedClaimId, speech.Motive));
            Assert.False(world.WouldDefend("listener", Prophet));
            Assert.Equal(80, world.GetTrust("listener", "teller"));
            Assert.Equal(honesty == 0 ? 0 : 100, world.GetAffection("listener", "veli"));

            Telling telling = Assert.Single(world.AdvanceDay(2), one => one.SpeakerId == "listener");
            Assert.Equal((Prophet, null, false), (telling.ClaimId, telling.DeniedClaimId, telling.IsLie));
        }
    }

    [Fact]
    public void Who_believes_the_opposite_still_speaks_against_it()
    {
        KnowledgeWorld world = Village(90, 75, honesty: 100, tone: Tone.Bad);
        world.AddContradiction(Prophet, Shepherd);
        world.SetBelief("listener", Shepherd, 90);
        Assert.Equal(Stance.Disbelieves, Hear(world).Stance);
        Speech speech = world.WhatWouldSay("listener", Prophet);
        Assert.Equal((SpeechKind.CounterClaim, Shepherd, Prophet), (speech.Kind, speech.ClaimId, speech.DeniedClaimId));
        Assert.DoesNotContain("incredible", world.DescribeCharacter("listener"));
    }

    // Texts for a model
    [Fact]
    public void The_texts_say_that_it_sounds_impossible()
    {
        KnowledgeWorld skeptical = Village(90, 75), gullible = Village(20, 75, trust: 40);
        Hear(skeptical);
        Hear(gullible);

        Assert.Contains("""
            - "Veli has become a prophet."
              You heard this from Teller. It sounds far too incredible to you. You do not believe it. If this comes up, you say that people say so, but that such a thing cannot be.
            """.Replace("\r", ""), skeptical.DescribeCharacter("listener"));
        Assert.Contains("""
            - "Veli has become a prophet."
              If this comes up, you say that people say so, but that such a thing cannot be.
            """.Replace("\r", ""), skeptical.DescribeOpenly("listener"));
        Assert.All(new[] { gullible.DescribeCharacter("listener"), gullible.DescribeOpenly("listener") }, text =>
        {
            Assert.DoesNotContain("cannot be", text);
            Assert.Contains("you say that you heard it", text);
        });
    }

    // Somebody who lies about an exaggerated accusation must sound as sure as anybody.
    [Fact]
    public void The_open_text_of_a_liar_does_not_show_that_they_reject_it()
    {
        KnowledgeWorld world = Village(90, 75, honesty: 0, tone: Tone.Bad);
        world.AddContradiction(Prophet, Shepherd);
        world.SetBelief("listener", Shepherd, 90);
        world.SetAffection("listener", "veli", 0);
        Hear(world);
        Assert.Equal(SpeechKind.Lie, world.WhatWouldSay("listener", Prophet).Kind);
        Assert.Contains("you say that it is true", world.DescribeOpenly("listener"));
        Assert.DoesNotContain("cannot be", world.DescribeOpenly("listener"));
    }

    [Fact]
    public void A_secret_stays_one_however_it_sounds()
    {
        KnowledgeWorld world = Village(90, 75);
        world.SetSecret(Prophet, "teller");
        world.AddPerson("quiet", new Traits { Skepticism = 90, Talkativeness = 0 });
        world.SetPersonText("quiet", "Quiet");
        world.Tell("teller", "quiet", Prophet, 1);
        Assert.Equal(Stance.Disbelieves, world.GetBelief("quiet", Prophet).Stance);
        Assert.Equal(SpeechKind.Silence, world.WhatWouldSay("quiet", Prophet).Kind);
        Assert.DoesNotContain("prophet", world.DescribeOpenly("quiet"));
    }

    [Fact]
    public void A_saved_world_goes_on_in_the_same_way()
    {
        KnowledgeWorld world = Village(60, 40, settings: new EngineSettings { TalkChance = 50, RejectAt = 90 });
        Hear(world);
        KnowledgeWorld loaded = KnowledgeWorld.Load(world.Save());
        for (int day = 2; day < 8; day++)
        {
            Assert.Equal(world.AdvanceDay(day).Select(one => (one.SpeakerId, one.ListenerId, one.Reaction.Stance)),
                loaded.AdvanceDay(day).Select(one => (one.SpeakerId, one.ListenerId, one.Reaction.Stance)));
            Assert.Equal(world.Save(), loaded.Save());
            Assert.Equal(world.DescribeCharacter("listener"), loaded.DescribeCharacter("listener"));
        }
    }

    // The village
    [Fact]
    public void In_the_village_the_skeptical_say_that_it_cannot_be()
    {
        const string text = "Veli peygamber olmuş";
        var rumor = new OwnRumor(text, VillageData.Veli, Tone.Good, RumorDraft.ExaggerationOf(RumorLevel.Unbelievable));
        int impossible = 0;
        for (int run = 1; run <= 5; run++)
        {
            var player = new StoryPlayer(StoryKind.Whisper, run);
            player.Select(VillageData.Nazli);
            player.Whisper(rumor);
            while (!player.IsOver)
                player.NextDay();
            foreach (VillagerSnapshot villager in player.Today.Villagers.Where(one => one.HasMetIt))
            {
                string id = villager.Person.Id;
                Answer answer = player.Today.Ask(id, Question.Veli);
                Assert.Equal(villager.Rumor == Stance.Disbelieves, answer.Kind == AnswerKind.Impossible);
                if (answer.Kind != AnswerKind.Impossible)
                    continue;
                impossible++;
                foreach (Wording words in FixedWording.All)
                {
                    Assert.Contains(text, words.Reply(id, Question.Veli, answer));
                    Assert.Equal(LineKind.OwnIsImpossible, Wording.KindOf(answer, id));
                }
                Assert.Equal("Anlatır ama “olmaz öyle şey” der.", FixedWording.Turkish.Explain(villager));
            }
        }
        Assert.True(impossible > 20, $"{impossible}");
    }
}
