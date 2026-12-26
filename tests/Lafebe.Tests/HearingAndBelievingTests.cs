using System.Text;

namespace Lafebe.Tests;

public class HearingAndBelievingTests
{
    private const string Theft = "theft";
    private const string BakerStole = "baker-stole";
    private const string BakerInnocent = "baker-innocent";
    private const string MillerStole = "miller-stole";

    /// <summary>Four neighbours who can talk, and a listener with the given personality.</summary>
    private static KnowledgeWorld Village(Traits? listener = null, int trust = 80, int importance = 80)
    {
        var world = new KnowledgeWorld();
        world.AddClaim(BakerStole, Theft);
        world.AddClaim(BakerInnocent, Theft);
        world.AddClaim(MillerStole, Theft);
        world.AddContradiction(BakerStole, BakerInnocent);
        world.AddContradiction(BakerStole, MillerStole);

        world.AddPerson("listener", listener);
        world.SetImportance("listener", Theft, importance);
        foreach (string neighbour in new[] { "ali", "veli", "ayse", "fatma" })
        {
            world.AddPerson(neighbour);
            world.SetTrust("listener", neighbour, trust);
        }
        return world;
    }

    private static string Describe(KnowledgeWorld world, params string[] people)
    {
        var text = new StringBuilder();
        foreach (string person in people)
        {
            foreach (Belief b in world.GetKnown(person))
            {
                text.Append($"{person}:{b.ClaimId}={b.Stance}/{b.Strength}/{b.SawProof}");
                foreach (Hearing h in b.Hearings)
                    text.Append($",{h.FromId}@{h.Day}/{h.Ignored}");
                text.Append(';');
            }
        }
        return text.ToString();
    }

    // 1. A claim reaches only the person who was told.
    [Fact]
    public void Only_the_listener_learns_the_claim()
    {
        var world = Village();

        world.Tell("ali", "listener", BakerStole, day: 3);

        Belief belief = world.GetBelief("listener", BakerStole);
        Assert.NotEqual(Stance.Unaware, belief.Stance);
        Hearing hearing = Assert.Single(belief.Hearings);
        Assert.Equal("ali", hearing.FromId);
        Assert.Equal(3, hearing.Day);
        foreach (string other in new[] { "ali", "veli", "ayse", "fatma" })
            Assert.Equal(Stance.Unaware, world.GetBelief(other, BakerStole).Stance);
    }

    // 2. Trust
    [Fact]
    public void News_from_a_trusted_person_has_more_effect()
    {
        var trusting = Village(trust: 90);
        var wary = Village(trust: 20);

        trusting.Tell("ali", "listener", BakerStole, 1);
        wary.Tell("ali", "listener", BakerStole, 1);

        Assert.True(trusting.GetBelief("listener", BakerStole).Strength
            > wary.GetBelief("listener", BakerStole).Strength);
    }

    // 3. Skepticism
    [Fact]
    public void A_skeptic_is_affected_less()
    {
        var naive = Village(new Traits { Skepticism = 10 });
        var skeptic = Village(new Traits { Skepticism = 90 });

        Reaction naiveReaction = naive.Tell("ali", "listener", BakerStole, 1);
        Reaction skepticReaction = skeptic.Tell("ali", "listener", BakerStole, 1);

        Assert.True(naive.GetBelief("listener", BakerStole).Strength
            > skeptic.GetBelief("listener", BakerStole).Strength);
        Assert.Equal(Stance.Believes, naiveReaction.Stance);
        Assert.Equal(Stance.Undecided, skepticReaction.Stance);
    }

    // 4. Not caring is not the same as not believing.
    [Fact]
    public void Not_caring_and_not_believing_are_different()
    {
        var uninterested = Village(importance: 5);
        var unconvinced = Village(importance: 80, trust: 10);

        Reaction shrug = uninterested.Tell("ali", "listener", BakerStole, 1);
        Reaction denial = unconvinced.Tell("ali", "listener", BakerStole, 1);

        Assert.Equal(Stance.Indifferent, shrug.Stance);
        Assert.Equal(0, shrug.Intensity);
        Assert.Equal(0, uninterested.GetBelief("listener", BakerStole).Strength);
        Assert.Equal(Stance.Undecided, denial.Stance);
        Assert.True(denial.Intensity > 0);
    }

    [Fact]
    public void Ignored_news_counts_when_told_again_after_the_topic_starts_to_matter()
    {
        var world = Village(new Traits { Skepticism = 0 }, importance: 5);
        world.Tell("ali", "listener", BakerStole, 1);

        world.SetImportance("listener", Theft, 80);
        Reaction reaction = world.Tell("ali", "listener", BakerStole, 2);

        Assert.True(reaction.IsNew);
        Assert.Equal(Stance.Believes, reaction.Stance);
    }

    // 5. Old beliefs wear away gradually.
    [Fact]
    public void A_strong_old_belief_wears_away_as_different_trusted_people_speak()
    {
        var world = Village(new Traits { Skepticism = 20, Stubbornness = 20 });
        world.SetBelief("listener", BakerInnocent, 90);

        var strengths = new List<int> { 90 };
        foreach (string neighbour in new[] { "ali", "veli", "ayse", "fatma" })
        {
            world.Tell(neighbour, "listener", BakerStole, 1);
            strengths.Add(world.GetBelief("listener", BakerInnocent).Strength);

            if (neighbour == "ali")
            {
                Assert.Equal(Stance.Believes, world.GetBelief("listener", BakerInnocent).Stance);
                Assert.Equal(Stance.Disbelieves, world.GetBelief("listener", BakerStole).Stance);
            }
        }

        for (int i = 1; i < strengths.Count; i++)
            Assert.True(strengths[i] < strengths[i - 1] || strengths[i] == 0);
        Assert.True(strengths[2] > 0, "The belief should not collapse after two hearings.");
        Assert.Equal(0, strengths[^1]);
        Assert.Equal(Stance.Believes, world.GetBelief("listener", BakerStole).Stance);
    }

    [Fact]
    public void Even_the_most_easily_moved_person_keeps_a_strong_belief_after_one_hearing()
    {
        var world = Village(new Traits { Skepticism = 0, Stubbornness = 0 }, trust: 100, importance: 100);
        world.SetBelief("listener", BakerInnocent, 80);

        world.Tell("ali", "listener", BakerStole, 1);

        Assert.Equal(Stance.Believes, world.GetBelief("listener", BakerInnocent).Stance);
    }

    [Fact]
    public void A_stubborn_person_holds_on_to_the_old_belief_longer()
    {
        var flexible = Village(new Traits { Skepticism = 50, Stubbornness = 0 }, trust: 40);
        var stubborn = Village(new Traits { Skepticism = 50, Stubbornness = 100 }, trust: 40);
        foreach (var world in new[] { flexible, stubborn })
        {
            world.SetBelief("listener", BakerInnocent, 80);
            world.Tell("ali", "listener", BakerStole, 1);
        }

        Assert.True(stubborn.GetBelief("listener", BakerInnocent).Strength
            > flexible.GetBelief("listener", BakerInnocent).Strength);
    }

    // 6. Repeats
    [Theory]
    [InlineData(80)]
    [InlineData(5)]
    public void Ten_repeats_by_the_same_person_equal_one(int importance)
    {
        var once = Village(importance: importance);
        var tenTimes = Village(importance: importance);
        once.SetBelief("listener", BakerInnocent, 60);
        tenTimes.SetBelief("listener", BakerInnocent, 60);

        once.Tell("ali", "listener", BakerStole, 1);
        for (int day = 1; day <= 10; day++)
            Assert.Equal(day == 1, tenTimes.Tell("ali", "listener", BakerStole, day).IsNew);

        Assert.Equal(Describe(once, "listener"), Describe(tenTimes, "listener"));
    }

    // 7. Proof
    [Fact]
    public void Seeing_proof_breaks_the_old_belief_at_once()
    {
        var world = Village(new Traits { Stubbornness = 30 });
        world.SetBelief("listener", BakerStole, 100);

        Reaction reaction = world.ShowProof("listener", MillerStole);

        Assert.Equal(Stance.Believes, reaction.Stance);
        Assert.Equal(0, world.GetBelief("listener", BakerStole).Strength);
        Assert.Equal(Stance.Disbelieves, world.GetBelief("listener", BakerStole).Stance);
        Assert.True(world.GetBelief("listener", MillerStole).SawProof);
    }

    [Fact]
    public void A_very_stubborn_person_is_left_believing_neither_after_proof()
    {
        var world = Village(new Traits { Stubbornness = 95 });
        world.SetBelief("listener", BakerStole, 100);

        world.ShowProof("listener", MillerStole);

        Assert.Equal(Stance.Undecided, world.GetBelief("listener", BakerStole).Stance);
        Assert.Equal(Stance.Undecided, world.GetBelief("listener", MillerStole).Stance);
        Assert.True(world.GetBelief("listener", MillerStole).SawProof);
    }

    [Fact]
    public void A_very_stubborn_person_accepts_the_proof_on_seeing_it_again()
    {
        var world = Village(new Traits { Stubbornness = 95 });
        world.SetBelief("listener", BakerStole, 100);
        world.ShowProof("listener", MillerStole);

        Reaction second = world.ShowProof("listener", MillerStole);

        Assert.True(second.IsNew);
        Assert.Equal(Stance.Believes, second.Stance);
    }

    [Theory]
    [InlineData(0, Stance.Believes)]
    [InlineData(49, Stance.Believes)]
    [InlineData(50, Stance.Undecided)]
    public void A_stubborn_person_refuses_proof_only_to_defend_a_real_old_belief(int oldStrength, Stance expected)
    {
        var world = Village(new Traits { Stubbornness = 70 });
        if (oldStrength > 0)
            world.SetBelief("listener", BakerStole, oldStrength);

        Assert.Equal(expected, world.ShowProof("listener", MillerStole).Stance);
    }

    [Fact]
    public void Seeing_the_same_proof_again_is_not_new()
    {
        var world = Village(new Traits { Stubbornness = 30 });

        Assert.True(world.ShowProof("listener", MillerStole).IsNew);
        Assert.False(world.ShowProof("listener", MillerStole).IsNew);
    }

    [Fact]
    public void Newer_proof_replaces_older_contradicting_proof()
    {
        // Stubborn, so the newer proof leaves room for words to have a visible effect.
        var world = Village(new Traits { Skepticism = 0, Stubbornness = 95 });
        world.ShowProof("listener", MillerStole);
        world.ShowProof("listener", BakerStole);
        Assert.False(world.GetBelief("listener", MillerStole).SawProof);
        Assert.Equal(0, world.GetBelief("listener", BakerStole).Strength);

        world.Tell("ali", "listener", BakerStole, 1);

        Assert.Equal(Stance.Believes, world.GetBelief("listener", BakerStole).Stance);
    }

    [Fact]
    public void Setting_a_belief_clears_its_proof_so_words_work_again()
    {
        var world = Village(new Traits { Skepticism = 0, Stubbornness = 30 });
        world.ShowProof("listener", MillerStole);

        world.SetBelief("listener", MillerStole, 0);
        world.Tell("ali", "listener", BakerStole, 1);

        Assert.False(world.GetBelief("listener", MillerStole).SawProof);
        Assert.Equal(Stance.Believes, world.GetBelief("listener", BakerStole).Stance);
    }

    [Fact]
    public void Setting_a_belief_drops_the_contradicting_one()
    {
        var world = Village();
        world.SetBelief("listener", BakerInnocent, 90);

        world.SetBelief("listener", BakerStole, 60);

        Assert.Equal(0, world.GetBelief("listener", BakerInnocent).Strength);
        Assert.Equal(60, world.GetBelief("listener", BakerStole).Strength);
    }

    [Fact]
    public void Changing_the_traits_object_later_does_not_change_the_person()
    {
        var traits = new Traits { Skepticism = 0 };
        var world = Village(traits);

        traits.Skepticism = 100;

        Assert.Equal(Stance.Believes, world.Tell("ali", "listener", BakerStole, 1).Stance);
    }

    [Theory]
    [InlineData(30)]
    [InlineData(95)]
    public void Words_cannot_bring_back_what_proof_broke(int stubbornness)
    {
        var world = Village(new Traits { Skepticism = 0, Stubbornness = stubbornness }, trust: 100);
        world.SetBelief("listener", BakerStole, 100);
        world.ShowProof("listener", MillerStole);
        int before = world.GetBelief("listener", MillerStole).Strength;

        foreach (string neighbour in new[] { "ali", "veli", "ayse", "fatma" })
            world.Tell(neighbour, "listener", BakerStole, 1);

        Assert.Equal(0, world.GetBelief("listener", BakerStole).Strength);
        Assert.Equal(before, world.GetBelief("listener", MillerStole).Strength);
    }

    [Fact]
    public void Proof_does_not_touch_claims_it_does_not_contradict()
    {
        var world = Village(new Traits { Stubbornness = 30 });
        world.SetBelief("listener", BakerInnocent, 70);

        world.ShowProof("listener", MillerStole);

        Assert.Equal(70, world.GetBelief("listener", BakerInnocent).Strength);
    }

    // 8. Intensity
    [Fact]
    public void Reaction_is_stronger_when_the_topic_matters_and_the_person_is_angry()
    {
        int Intensity(int importance, int anger) =>
            Village(new Traits { Anger = anger }, importance: importance)
                .Tell("ali", "listener", BakerStole, 1).Intensity;

        int both = Intensity(importance: 90, anger: 90);
        int onlyImportant = Intensity(importance: 90, anger: 10);
        int onlyAngry = Intensity(importance: 30, anger: 90);
        int neither = Intensity(importance: 30, anger: 10);

        Assert.True(both > onlyImportant && both > onlyAngry);
        Assert.True(onlyImportant > neither && onlyAngry > neither);
    }

    // 9. No leaks between people
    [Fact]
    public void Asking_what_a_person_knows_never_returns_what_others_know()
    {
        var world = Village();
        world.Tell("ali", "listener", BakerStole, 1);
        world.Tell("ali", "veli", BakerInnocent, 1);
        world.ShowProof("ayse", MillerStole);

        Assert.Equal(new[] { BakerStole }, world.GetKnown("listener").Select(b => b.ClaimId));
        Assert.Equal(new[] { BakerInnocent }, world.GetKnown("veli").Select(b => b.ClaimId));
        Assert.Equal(new[] { MillerStole }, world.GetKnown("ayse").Select(b => b.ClaimId));
        Assert.Empty(world.GetKnown("ali"));
    }

    // 10. Determinism
    [Fact]
    public void The_same_events_always_give_the_same_result()
    {
        string Play()
        {
            var world = Village(new Traits { Skepticism = 35, Stubbornness = 45, Anger = 70 }, trust: 73);
            world.SetBelief("listener", BakerInnocent, 65);
            var reactions = new StringBuilder();
            void Note(Reaction r) => reactions.Append($"{r.Stance}/{r.Intensity}/{r.IsNew};");
            Note(world.Tell("ali", "listener", BakerStole, 1));
            Note(world.Tell("ali", "veli", BakerStole, 1));
            Note(world.Tell("ayse", "listener", BakerStole, 2));
            Note(world.Tell("fatma", "listener", BakerStole, 2));
            Note(world.Tell("ali", "listener", BakerStole, 3));
            Note(world.ShowProof("veli", MillerStole));
            return reactions + Describe(world, "listener", "ali", "veli", "ayse", "fatma");
        }

        string first = Play();

        Assert.Equal(first, Play());
        // Written out so that a different machine or runtime must also agree.
        Assert.Equal(Expected, first);
    }

    // Calculated by hand from the default settings, not copied from the output.
    private const string Expected =
        "Undecided/68/True;Undecided/37/True;Undecided/68/True;Undecided/68/True;" +
        "Undecided/68/False;Believes/37/True;" +
        "listener:baker-innocent=Undecided/0/False;" +
        "listener:baker-stole=Undecided/47/False,ali@1/False,ayse@2/False,fatma@2/False;" +
        "veli:baker-stole=Disbelieves/0/False,ali@1/False;" +
        "veli:miller-stole=Believes/100/True;";
}
