using System.Reflection;

namespace Lafebe.Tests;

public class CharacterTextTests
{
    private const string Theft = "theft";
    private const string Stole = "claim_s";
    private const string Innocent = "claim_i";
    private const string MillerStole = "claim_m";

    private const string StoleText = "Halil took the bread.";
    private const string InnocentText = "Halil is an honest man.";
    private const string MillerStoleText = "Rustem emptied the storehouse.";

    private const string Avoids = "you avoid the subject";
    private const string Lies = "you lie";

    /// <summary>Asiye is the character under test. She talks to nobody and knows nothing at first.</summary>
    private static KnowledgeWorld Village(Traits? asiye = null)
    {
        var world = new KnowledgeWorld();
        world.AddPerson("id_asiye", asiye ?? new Traits { Skepticism = 0 });
        world.SetPersonText("id_asiye", "Asiye", "You run the inn.");
        foreach (string name in new[] { "Halil", "Rustem", "Nazli", "Duran" })
        {
            world.AddPerson("id_" + name.ToLowerInvariant());
            world.SetPersonText("id_" + name.ToLowerInvariant(), name, $"Secret of {name}.");
        }
        world.AddClaim(Stole, Theft, "id_halil", Tone.Bad);
        world.AddClaim(Innocent, Theft, "id_halil", Tone.Good);
        world.AddClaim(MillerStole, Theft, "id_rustem", Tone.Bad);
        world.AddContradiction(Stole, Innocent);
        world.AddContradiction(Stole, MillerStole);
        world.SetClaimText(Stole, StoleText);
        world.SetClaimText(Innocent, InnocentText);
        world.SetClaimText(MillerStole, MillerStoleText);
        world.SetTrust("id_asiye", "id_nazli", 100);
        return world;
    }

    private static string Text(KnowledgeWorld world) => world.DescribeCharacter("id_asiye");

    /// <summary>What the text says about one claim.</summary>
    private static string About(KnowledgeWorld world, string sentence)
    {
        string[] lines = Text(world).Split('\n');
        int title = Array.IndexOf(lines, $"- \"{sentence}\"");
        Assert.True(title >= 0, $"'{sentence}' is not in the text.");
        return lines[title + 1];
    }

    // The whole text
    [Fact]
    public void The_text_puts_everything_together()
    {
        var world = Village(new Traits { Skepticism = 10, Pride = 75, Honesty = 65 });
        world.AddRelationship("id_asiye", "id_nazli");
        world.SetAffection("id_asiye", "id_halil", 30);
        world.SetTrust("id_asiye", "id_halil", 10);
        world.SetBelief("id_asiye", Innocent, 100);
        world.SetTrust("id_asiye", "id_duran", 0);
        world.Tell("id_duran", "id_asiye", Stole, 1);

        string expected = string.Join("\n",
            "You are Asiye. You run the inn.",
            "You are very easily convinced, proud and honest.",
            "",
            "People:",
            "- Nazli: A close friend. You trust them completely.",
            "- Halil: You dislike them. You do not trust them at all.",
            "- Duran: You do not trust them at all.",
            "",
            "What you know:",
            "- \"Halil is an honest man.\"",
            "  Nobody has talked to you about this. You believe it.",
            "- \"Halil took the bread.\"",
            "  You heard this from Duran. You do not believe it. If this comes up, you avoid the subject.",
            "",
            "You know only what is written here. If you are asked about anything else, say that you have not heard about it.");

        Assert.Equal(expected, Text(world));
        Assert.Equal(expected, Text(world));
    }

    [Fact]
    public void Someone_who_knows_nothing_gets_no_hint_that_there_is_something_to_know()
    {
        Assert.Equal(
            "You are Asiye. You run the inn.\n\n" +
            "You know only what is written here. If you are asked about anything else, say that you have not heard about it.",
            Village(new Traits()).DescribeCharacter("id_asiye"));
    }

    // Numbers into words
    [Theory]
    [InlineData(0, "very humble")]
    [InlineData(19, "very humble")]
    [InlineData(20, "humble")]
    [InlineData(39, "humble")]
    [InlineData(40, null)]
    [InlineData(59, null)]
    [InlineData(60, "proud")]
    [InlineData(79, "proud")]
    [InlineData(80, "very proud")]
    [InlineData(100, "very proud")]
    public void Only_traits_that_stand_out_are_mentioned(int pride, string? word)
    {
        string text = Text(Village(new Traits { Pride = pride }));

        if (word == null)
            Assert.Single(text.Split('\n'), line => line.StartsWith("You are"));
        else
            Assert.Contains($"\nYou are {word}.\n", text);
    }

    [Fact]
    public void Every_trait_has_a_word_for_both_ends()
    {
        string high = Text(Village(new Traits
            { Skepticism = 70, Stubbornness = 70, Anger = 70, Talkativeness = 70, Pride = 70, Honesty = 70 }));
        string low = Text(Village(new Traits
            { Skepticism = 30, Stubbornness = 30, Anger = 30, Talkativeness = 30, Pride = 30, Honesty = 30 }));

        Assert.Contains("You are skeptical, stubborn, hot-tempered, talkative, proud and honest.", high);
        Assert.Contains("You are easily convinced, quick to change your mind, calm, quiet, humble and dishonest.", low);
    }

    [Theory]
    [InlineData(10, 10, "You hate them. You do not trust them at all.")]
    [InlineData(30, 30, "You dislike them. You do not trust them much.")]
    [InlineData(50, 50, "You are not sure how far to trust them.")]
    [InlineData(70, 70, "You like them. You trust them.")]
    [InlineData(90, 70, "You love them. You trust them.")]
    [InlineData(50, 90, "A close friend. You trust them completely.")]
    [InlineData(39, 90, "You dislike them. You trust them completely.")]
    public void Relationships_are_put_into_words(int affection, int trust, string expected)
    {
        var world = Village();
        world.AddRelationship("id_asiye", "id_halil");
        world.SetAffection("id_asiye", "id_halil", affection);
        world.SetTrust("id_asiye", "id_halil", trust);

        Assert.Contains($"- Halil: {expected}\n", Text(world));
    }

    // Who is mentioned
    [Fact]
    public void Only_people_she_talks_to_heard_from_or_knows_something_about_are_mentioned()
    {
        var world = Village();
        world.SetAffection("id_asiye", "id_duran", 0);
        world.Tell("id_duran", "id_nazli", MillerStole, 1);
        world.Tell("id_nazli", "id_asiye", Stole, 1);

        string text = Text(world);

        Assert.Contains("- Nazli:", text); // told her
        Assert.Contains("- Halil:", text); // is what it is about
        Assert.DoesNotContain("Rustem", text);
        Assert.DoesNotContain("Duran", text);

        world.AddRelationship("id_asiye", "id_duran");
        Assert.Contains("- Duran: You hate them.", Text(world));
        Assert.DoesNotContain("- Asiye", Text(world));
    }

    [Fact]
    public void The_description_of_others_stays_out()
    {
        var world = Village();
        world.AddRelationship("id_asiye", "id_halil");

        Assert.DoesNotContain("Secret", Text(world));
        Assert.Contains("Secret of Halil.", world.DescribeCharacter("id_halil"));
    }

    // Heard, believed, seen
    [Fact]
    public void Everyone_who_told_it_is_named_once()
    {
        var world = Village();
        world.SetImportance("id_asiye", Theft, 5);
        world.Tell("id_nazli", "id_asiye", Stole, 1);
        world.SetImportance("id_asiye", Theft, 50);
        world.Tell("id_nazli", "id_asiye", Stole, 2);
        world.Tell("id_duran", "id_asiye", Stole, 2);

        Assert.StartsWith("  You heard this from Nazli and Duran. You believe it.", About(world, StoleText));
    }

    [Fact]
    public void Believing_rejecting_undecided_and_not_caring_read_differently()
    {
        var believes = Village();
        believes.Tell("id_nazli", "id_asiye", Stole, 1);
        var rejects = Village();
        rejects.SetBelief("id_asiye", Innocent, 100);
        rejects.Tell("id_nazli", "id_asiye", Stole, 1);
        var undecided = Village();
        undecided.SetTrust("id_asiye", "id_nazli", 20);
        undecided.Tell("id_nazli", "id_asiye", Stole, 1);
        var indifferent = Village();
        indifferent.SetImportance("id_asiye", Theft, 5);
        indifferent.Tell("id_nazli", "id_asiye", Stole, 1);
        var believesWithoutCaring = Village();
        believesWithoutCaring.SetImportance("id_asiye", Theft, 5);
        believesWithoutCaring.SetBelief("id_asiye", Stole, 90);

        Assert.Contains("You believe it. If this comes up, you say that it is true.", About(believes, StoleText));
        Assert.Contains("You do not believe it.", About(rejects, StoleText));
        Assert.Contains("You do not know whether to believe it. If this comes up, you say that you heard it.",
            About(undecided, StoleText));
        Assert.Contains("You do not care about it. If this comes up, " + Avoids, About(indifferent, StoleText));
        Assert.Contains("You believe it, but you do not care about it.", About(believesWithoutCaring, StoleText));
    }

    [Theory]
    [InlineData(50, "You believe it.")]
    [InlineData(95, "Still, you cannot accept it yet and do not know what to believe.")]
    public void Having_seen_proof_is_mentioned(int stubbornness, string opinion)
    {
        var world = Village(new Traits { Stubbornness = stubbornness });
        world.SetBelief("id_asiye", Stole, 100);
        Assert.DoesNotContain("your own eyes", Text(world));

        world.ShowProof("id_asiye", Innocent);

        Assert.Contains("You saw proof of this with your own eyes. " + opinion, About(world, InnocentText));
        Assert.DoesNotContain("your own eyes", About(world, StoleText));
    }

    // Her own conclusions, not what the engine knows
    [Fact]
    public void A_lie_is_mentioned_only_when_she_saw_through_it()
    {
        KnowledgeWorld Told(bool rustemKnowsBetter)
        {
            var world = Village();
            if (rustemKnowsBetter)
                world.ShowProof("id_rustem", MillerStole);
            world.Tell("id_rustem", "id_asiye", Stole, 1);
            world.Tell("id_nazli", "id_asiye", Stole, 1);
            return world;
        }
        var lied = Told(rustemKnowsBetter: true);
        Assert.Equal(Text(Told(rustemKnowsBetter: false)), Text(lied));

        lied.ShowProof("id_asiye", Innocent);
        Assert.DoesNotContain("lied", Text(lied));

        lied.ShowProof("id_asiye", MillerStole);
        Assert.Contains("You are convinced that Rustem lied to you about this.", About(lied, StoleText));

        // She takes that back once she thinks he was right.
        lied.ShowProof("id_asiye", Stole);
        Assert.DoesNotContain("lied", Text(lied));
    }

    [Theory]
    [InlineData(true, 50)]
    [InlineData(false, 50)]
    [InlineData(true, 5)] // does not care, but was shown it all the same
    public void A_lie_the_game_exposed_is_mentioned_whatever_she_believes(bool believes, int importance)
    {
        var world = Village();
        world.SetTrust("id_asiye", "id_duran", 100);
        world.SetBelief("id_asiye", believes ? Stole : Innocent, 100);
        world.SetImportance("id_asiye", Theft, importance);
        world.Tell("id_duran", "id_asiye", Stole, 1);
        world.Tell("id_nazli", "id_asiye", Stole, 1);
        Assert.Equal(believes, world.GetBelief("id_asiye", Stole).Stance == Stance.Believes);

        world.ExposeLie("id_asiye", "id_duran", Stole);

        Assert.Contains("You are convinced that Duran lied to you about this.", About(world, StoleText));
    }

    [Fact]
    public void Her_own_conclusion_goes_away_with_its_reason_but_the_trust_does_not_come_back()
    {
        var world = Village();
        world.AddClaim("claim_d", Theft, "id_duran", Tone.Bad);
        world.AddClaim("claim_n", Theft);
        world.SetClaimText("claim_d", "Duran took it.");
        world.SetClaimText("claim_n", "Nothing is missing.");
        world.AddContradiction("claim_d", Stole);
        world.AddContradiction("claim_d", "claim_n");
        world.Tell("id_duran", "id_asiye", Stole, 1);
        world.ShowProof("id_asiye", "claim_d");
        Assert.Contains("Duran lied", About(world, StoleText));
        int trust = world.GetTrust("id_asiye", "id_duran");

        world.ShowProof("id_asiye", "claim_n");
        Assert.Contains("You do not believe it.", About(world, "Duran took it."));
        Assert.DoesNotContain("lied", Text(world));
        // Only the loss for the theft itself is made good, by at most 67 percent of 30.
        Assert.InRange(world.GetTrust("id_asiye", "id_duran"), trust, trust + 20);

        // Revealed by the game, it no longer depends on who did it.
        world.ExposeLie("id_asiye", "id_duran", Stole);
        Assert.Contains("Duran lied", About(world, StoleText));
    }

    // What she never knew
    [Fact]
    public void A_claim_the_game_only_set_to_zero_is_not_in_the_text()
    {
        var world = Village(new Traits());
        string before = Text(world);

        world.SetBelief("id_asiye", Stole, 0);
        Assert.Equal(before, Text(world));

        world.SetTrust("id_asiye", "id_nazli", 0);
        world.Tell("id_nazli", "id_asiye", Stole, 1);
        Assert.Contains(StoleText, Text(world));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(80)]
    public void A_belief_that_fell_to_zero_stays_in_the_text(int strength)
    {
        var world = Village();
        world.SetBelief("id_asiye", Stole, strength);
        world.SetBelief("id_asiye", Stole, 0);

        Assert.Contains("You do not know whether to believe it.", About(world, StoleText));
        Assert.Contains("- Halil:", Text(world));
    }

    [Fact]
    public void Proof_that_was_never_accepted_and_then_disproved_stays_in_the_text()
    {
        var world = Village(new Traits { Stubbornness = 95 });
        world.SetBelief("id_asiye", Stole, 100);
        world.ShowProof("id_asiye", Innocent); // refused
        world.ShowProof("id_asiye", Stole);
        Assert.Equal((0, false), (world.GetBelief("id_asiye", Innocent).Strength, world.GetBelief("id_asiye", Innocent).SawProof));

        Assert.Contains("You do not believe it.", About(world, InnocentText));
    }

    // What she will say: the same as WhatWouldSay
    [Fact]
    public void A_defender_says_the_opposite()
    {
        var world = Village();
        world.SetAffection("id_asiye", "id_halil", 100);
        world.SetBelief("id_asiye", Innocent, 100);
        world.Tell("id_nazli", "id_asiye", Stole, 1);

        Assert.EndsWith($"You do not believe it. If this comes up, you deny it and say: \"{InnocentText}\"",
            About(world, StoleText));
        // Nobody asked about his honesty as such; the text does not tell her to be silent about it.
        Assert.EndsWith("Nobody has talked to you about this. You believe it.", About(world, InnocentText));
    }

    [Theory]
    [InlineData(LieMotive.SavePride, "because you have told others and are too proud to take it back")]
    [InlineData(LieMotive.Anger, "because you are angry with Halil")]
    public void A_liar_knows_the_truth_the_lie_and_the_reason(LieMotive motive, string reason)
    {
        var world = Village(new Traits { Honesty = 10, Pride = motive == LieMotive.SavePride ? 100 : 50 });
        if (motive == LieMotive.Anger)
            world.SetAffection("id_asiye", "id_halil", 0);
        world.ShowProof("id_asiye", Innocent);
        world.Tell("id_nazli", "id_asiye", Stole, 1);
        if (motive == LieMotive.SavePride)
            world.Tell("id_asiye", "id_duran", Stole, 1);
        Assert.Equal(motive, world.WhatWouldSay("id_asiye", Stole).Motive);

        Assert.EndsWith($"You do not believe it. If this comes up, you lie {reason}. You say: \"{StoleText}\"",
            About(world, StoleText));
        // The truth she knows but keeps to herself, first unasked, then asked.
        Assert.EndsWith("You believe it. If this comes up, " + Avoids + ".", About(world, InnocentText));
        world.Tell("id_nazli", "id_asiye", Innocent, 1);
        Assert.EndsWith($"You believe it. If this comes up, you lie {reason}. You say: \"{StoleText}\"",
            About(world, InnocentText));
    }

    [Fact]
    public void A_guilty_person_hides_what_they_did()
    {
        var world = Village();
        world.AddPerson("id_thief", new Traits { Honesty = 10 });
        world.SetPersonText("id_thief", "Kemal");
        world.AddClaim("claim_t", Theft, "id_thief", Tone.Bad);
        world.SetClaimText("claim_t", "Kemal did it.");
        world.AddContradiction("claim_t", Stole);
        world.ShowProof("id_thief", "claim_t");
        Assert.Contains("You believe it. If this comes up, " + Avoids, world.DescribeCharacter("id_thief"));

        world.Tell("id_nazli", "id_thief", Stole, 1);

        Assert.Contains($"you lie to hide what you did yourself. You say: \"{StoleText}\"",
            world.DescribeCharacter("id_thief"));
    }

    [Fact]
    public void Someone_who_rejects_it_without_defending_avoids_the_subject()
    {
        var world = Village();
        world.SetBelief("id_asiye", Innocent, 100);
        world.Tell("id_nazli", "id_asiye", Stole, 1);

        Assert.EndsWith("You do not believe it. If this comes up, " + Avoids + ".", About(world, StoleText));
    }

    // Missing texts
    [Fact]
    public void A_missing_name_or_sentence_is_an_error_and_not_a_leaked_id()
    {
        var world = Village();
        world.AddPerson("id_new");
        Assert.Contains("id_new", Assert.Throws<InvalidOperationException>(() => world.DescribeCharacter("id_new")).Message);

        world.AddClaim("claim_new", Theft);
        Text(world); // she does not know it, so nothing is missing
        world.Tell("id_nazli", "id_asiye", "claim_new", 1);
        Assert.Contains("claim_new", Assert.Throws<InvalidOperationException>(() => Text(world)).Message);

        Assert.Throws<ArgumentException>(() => world.SetPersonText("id_new", " "));
        Assert.Throws<ArgumentException>(() => world.SetClaimText("claim_new", ""));
    }

    [Fact]
    public void A_description_is_optional()
    {
        var world = Village(new Traits());
        world.SetPersonText("id_asiye", "Asiye");

        Assert.StartsWith("You are Asiye.\n", Text(world));
    }

    // Other languages
    /// <summary>Replaces every phrase; only the texts of the game are left as they are.</summary>
    private sealed class Marks : CharacterPhrases
    {
        public override string Introduction(string name, string description) => $"~{name}{description}";
        public override string Personality(IReadOnlyList<string> traits) => Join(traits);
        public override string Trait(TraitKind trait, Degree degree) => "~";
        public override string TalksTo(IReadOnlyList<string> names) => Join(names);
        public override string PeopleTitle => "~";
        public override string Attitude(string name, Degree affection, Degree trust) => "~" + name;
        public override string KnowledgeTitle => "~";
        public override string Claim(string sentence) => "~" + sentence;
        public override string ToldBy(IReadOnlyList<string> names) => Join(names);
        public override string DeniedBy(IReadOnlyList<string> names) => Join(names);
        public override string NobodyToldThis => "~";
        public override string SawProof => "~";
        public override string Opinion(Stance stance, bool cares, bool sawProof) => "~";
        public override string ConcludedTheyLied(IReadOnlyList<string> names) => Join(names);
        public override string OwnSecret => "~";
        public override string ToldInSecret(string ownerName) => "~" + ownerName;
        public override string SaysIt(Stance stance) => "~";
        public override string FindsItImpossible => "~";
        public override string SaysItIsImpossible => "~";
        public override string DeniesToo(string sentence) => "~" + sentence;
        public override string SaysOpposite(string sentence) => "~" + sentence;
        public override string Lies(string sentence, LieMotive motive, string aboutName) => "~" + sentence + aboutName;
        public override string AvoidsIt => "~";
        public override string OnlyKnowsThis => "~";
        protected override string Join(IReadOnlyList<string> words) => string.Join("~", words);
    }

    [Fact]
    public void Every_fixed_word_can_be_replaced_in_one_place()
    {
        foreach (MethodInfo phrase in typeof(CharacterPhrases).GetMethods(
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly))
        {
            Assert.True(typeof(Marks).GetMethod(phrase.Name, BindingFlags.Instance | BindingFlags.Public
                | BindingFlags.NonPublic | BindingFlags.DeclaredOnly) != null, $"{phrase.Name} cannot be replaced.");
        }

        foreach (int seed in new[] { 1, 2, 3 })
        {
            var village = new BigVillage(seed);
            for (int day = 2; day <= 6; day++)
                village.LiveOneDay(day);
            foreach (string person in village.People)
            {
                string rest = village.World.DescribeCharacter(person, new Marks())
                    + village.World.DescribeOpenly(person, "", new Marks());
                foreach (string gameText in village.GameTexts)
                    rest = rest.Replace(gameText, "");
                Assert.DoesNotContain(rest, char.IsLetterOrDigit);
            }
        }
    }

    /// <summary>Rebuilt from the answers of WhatWouldSay, sentence by sentence; nothing else may be in the text.</summary>
    [Fact]
    public void The_open_text_contains_what_they_would_say_and_nothing_else()
    {
        var phrases = new CharacterPhrases();
        int lies = 0, silences = 0, rejected = 0;
        foreach (int seed in Enumerable.Range(1, 10))
        {
            var village = new BigVillage(seed);
            for (int day = 2; day <= 6; day++)
                village.LiveOneDay(day);
            KnowledgeWorld world = village.World;
            foreach (string person in village.People)
            {
                var speeches = world.GetKnown(person).Select(belief => world.WhatWouldSay(person, belief.ClaimId)).ToList();
                lies += speeches.Count(speech => speech.Kind == SpeechKind.Lie);
                silences += speeches.Count(speech => speech.Kind == SpeechKind.Silence);

                Traits t = village.TraitsOf[person];
                string[] traits = new[]
                    {
                        (TraitKind.Skepticism, t.Skepticism), (TraitKind.Stubbornness, t.Stubbornness),
                        (TraitKind.Anger, t.Anger), (TraitKind.Talkativeness, t.Talkativeness), (TraitKind.Pride, t.Pride)
                    }
                    .Where(trait => DegreeOf(trait.Item2) != Degree.Middle)
                    .Select(trait => phrases.Trait(trait.Item1, DegreeOf(trait.Item2))).ToArray();
                var expected = new List<string> { phrases.Introduction(BigVillage.Name(person), "Known to all.") };
                if (traits.Length > 0)
                    expected.Add(phrases.Personality(traits));
                var said = speeches.Where(speech => speech.ClaimId != null).GroupBy(speech => speech.ClaimId!).ToList();
                if (said.Count > 0)
                    expected.Add(phrases.KnowledgeTitle);
                foreach (var claim in said)
                {
                    Stance stance = world.GetBelief(person, claim.Key).Stance;
                    bool impossible = stance == Stance.Disbelieves && claim.All(speech => speech.Kind == SpeechKind.Claim);
                    if (impossible)
                        rejected++;
                    expected.Add("- " + phrases.Claim(BigVillage.Sentence(claim.Key)));
                    expected.Add("  " + string.Join(" ", claim.Select(speech => speech.DeniedClaimId).OfType<string>().Distinct()
                        .Select(denied => phrases.DeniesToo(BigVillage.Sentence(denied)))
                        .Prepend(impossible ? phrases.SaysItIsImpossible
                            : phrases.SaysIt(stance == Stance.Undecided ? Stance.Undecided : Stance.Believes))));
                }
                expected.Add(phrases.OnlyKnowsThis);

                var lines = world.DescribeOpenly(person, " Known to all. ").Split('\n').Where(line => line != "").ToList();
                string? talksTo = lines.Find(line => line.StartsWith("You often talk to "));
                Assert.Equal(village.Relationships.Any(pair => pair.Item1 == person), talksTo != null);
                foreach (string other in village.People.Where(other => talksTo != null && other != person))
                    Assert.Equal(village.Relationships.Contains((person, other)), talksTo!.Contains(BigVillage.Name(other)));
                lines.Remove(talksTo!);
                Assert.Equal(expected, lines);
            }
        }
        Assert.True(lies > 10 && silences > 50 && rejected > 0, $"{lies} {silences} {rejected}");
    }

    [Fact]
    public void The_open_text_changes_nothing_and_never_uses_the_private_description()
    {
        var village = new BigVillage(4);
        string before = village.World.Save();

        Assert.All(village.People, person => Assert.DoesNotContain("Private", village.World.DescribeOpenly(person)));
        Assert.Equal(before, village.World.Save());
    }

    // No leaks, whatever happens
    /// <summary>
    /// 12 people and 16 claims with every kind of tone, contradiction and personality, changed by random events.
    /// The random numbers come from a fixed recipe, so a failure can be repeated.
    /// </summary>
    private sealed class BigVillage
    {
        private readonly Random _random;
        public KnowledgeWorld World { get; }
        public List<string> People { get; } = new();
        public List<string> Claims { get; } = new();
        public List<string> GameTexts { get; } = new();
        public Dictionary<string, string> SubjectOf { get; } = new();
        public HashSet<(string, string)> Relationships { get; } = new();
        public Dictionary<string, Traits> TraitsOf { get; } = new();

        /// <summary>Set to 0 by the game and nothing else since, except perhaps being told.</summary>
        public HashSet<(string, string)> OnlySetToZero { get; } = new();

        public static string Name(string person) => "Name" + person.Replace("person#", "") + "x";
        public static string Sentence(string claim) => "Sentence" + claim.Replace("claim#", "") + "x.";
        private static string Letter(int i) => ((char)('A' + i)).ToString();

        public BigVillage(int seed)
        {
            _random = new Random(seed);
            World = new KnowledgeWorld(new EngineSettings { TalkChance = 80 }, seed);
            for (int i = 0; i < 12; i++)
            {
                string person = "person#" + Letter(i);
                People.Add(person);
                TraitsOf[person] = new Traits
                {
                    Skepticism = _random.Next(60), Stubbornness = _random.Next(101), Anger = _random.Next(101),
                    Talkativeness = _random.Next(30, 101), Pride = _random.Next(101), Honesty = _random.Next(80)
                };
                World.AddPerson(person, TraitsOf[person]);
                World.SetPersonText(person, Name(person), "Private" + Letter(i) + "x.");
                GameTexts.Add(Name(person));
                GameTexts.Add("Private" + Letter(i) + "x.");
            }
            for (int i = 0; i < 16; i++)
            {
                string claim = "claim#" + Letter(i);
                Claims.Add(claim);
                if (i % 5 == 4)
                    World.AddClaim(claim, "topic#" + i % 3, _random.Next(60));
                else
                {
                    SubjectOf[claim] = Pick(People);
                    World.AddClaim(claim, "topic#" + i % 3, SubjectOf[claim], i % 3 == 0 ? Tone.Good : Tone.Bad);
                }
                World.SetClaimText(claim, Sentence(claim));
                GameTexts.Add(Sentence(claim));
                for (int j = 0; i > 0 && j < 3; j++)
                    World.AddContradiction(claim, Claims[_random.Next(i)]);
            }
            foreach (string person in People)
            {
                for (int i = 0; i < 2; i++)
                {
                    string other = Pick(People);
                    if (other == person)
                        continue;
                    World.AddRelationship(person, other);
                    Relationships.Add((person, other));
                    Relationships.Add((other, person));
                }
                foreach (string other in People)
                {
                    World.SetTrust(person, other, _random.Next(101));
                    World.SetAffection(person, other, _random.Next(101));
                }
                for (int topic = 0; topic < 3; topic++)
                    World.SetImportance(person, "topic#" + topic, _random.Next(101));
                string believed = Pick(Claims), unknown = Pick(Claims);
                World.SetBelief(person, believed, _random.Next(1, 101));
                if (unknown != believed)
                {
                    World.SetBelief(person, unknown, 0);
                    OnlySetToZero.Add((person, unknown));
                }
            }
            for (int i = 0; i < 6; i++)
                RandomEvent(day: 1);
        }

        private string Pick(List<string> items) => items[_random.Next(items.Count)];

        public void LiveOneDay(int day)
        {
            for (int i = 0; i < 4; i++)
                RandomEvent(day);
            World.AdvanceDay(day);
        }

        /// <summary>Returns the people who took part and may therefore have a different text now.</summary>
        public string[] RandomEvent(int day)
        {
            string person = Pick(People), other = Pick(People), claim = Pick(Claims);
            switch (person == other ? 0 : _random.Next(4))
            {
                case 0:
                    World.ShowProof(person, claim);
                    OnlySetToZero.Remove((person, claim));
                    return new[] { person };
                case 1:
                    World.ExposeLie(person, other, claim);
                    return new[] { person };
                default:
                    World.Tell(other, person, claim, day);
                    return new[] { person, other };
            }
        }
    }

    /// <summary>
    /// Takes the text apart and accounts for every sentence in it with what this one person knows.
    /// Anything left over is something the person should not have been told.
    /// </summary>
    private static void AssertNothingUnexpected(BigVillage village, string person, IReadOnlyList<Belief> known)
    {
        var phrases = new CharacterPhrases();
        KnowledgeWorld world = village.World;
        var blocks = new Queue<string>(world.DescribeCharacter(person).Split("\n\n"));

        Traits t = village.TraitsOf[person];
        string[] traits = new[]
            {
                (TraitKind.Skepticism, t.Skepticism), (TraitKind.Stubbornness, t.Stubbornness),
                (TraitKind.Anger, t.Anger), (TraitKind.Talkativeness, t.Talkativeness),
                (TraitKind.Pride, t.Pride), (TraitKind.Honesty, t.Honesty)
            }
            .Where(trait => DegreeOf(trait.Item2) != Degree.Middle)
            .Select(trait => phrases.Trait(trait.Item1, DegreeOf(trait.Item2))).ToArray();
        string self = phrases.Introduction(BigVillage.Name(person), "Private" + person.Replace("person#", "") + "x.");
        Assert.Equal(traits.Length == 0 ? self : self + "\n" + phrases.Personality(traits), blocks.Dequeue());

        string[] inMind = village.People.Where(other => other != person && (
            village.Relationships.Contains((person, other))
            || known.Any(belief => belief.Hearings.Any(hearing => hearing.FromId == other)
                || village.SubjectOf.GetValueOrDefault(belief.ClaimId) == other))).ToArray();
        if (inMind.Length > 0)
        {
            string[] lines = blocks.Dequeue().Split('\n');
            Assert.Equal(phrases.PeopleTitle, lines[0]);
            Assert.Equal(
                inMind.Select(other => "- " + phrases.Attitude(BigVillage.Name(other),
                    DegreeOf(world.GetAffection(person, other)), DegreeOf(world.GetTrust(person, other)))).OrderBy(x => x),
                lines.Skip(1).OrderBy(x => x));
        }

        if (known.Count > 0)
        {
            string[] lines = blocks.Dequeue().Split('\n');
            Assert.Equal(phrases.KnowledgeTitle, lines[0]);
            Assert.Equal(1 + 2 * known.Count, lines.Length);
            for (int i = 0; i < known.Count; i++)
            {
                Assert.Equal("- " + phrases.Claim(BigVillage.Sentence(known[i].ClaimId)), lines[1 + 2 * i]);
                AssertOnlyAbout(village, person, known[i], lines[2 + 2 * i]);
            }
        }

        Assert.Equal(phrases.OnlyKnowsThis, blocks.Dequeue());
        Assert.Empty(blocks);
    }

    private static void AssertOnlyAbout(BigVillage village, string person, Belief belief, string line)
    {
        var phrases = new CharacterPhrases();
        string rest = line;
        bool Take(string sentence)
        {
            if (!rest.StartsWith(sentence))
                return false;
            rest = rest.Substring(sentence.Length).TrimStart(' ');
            return true;
        }

        Assert.True(Take("  "), line);
        string[] tellers = Names(hearing => !hearing.Denied), deniers = Names(hearing => hearing.Denied);
        string[] Names(Func<Hearing, bool> chosen) =>
            belief.Hearings.Where(chosen).Select(hearing => BigVillage.Name(hearing.FromId)).Distinct().ToArray();
        Assert.True(tellers.Length == 0 || Take(phrases.ToldBy(tellers)), line);
        Assert.True(deniers.Length == 0 || Take(phrases.DeniedBy(deniers)), line);
        Assert.True(belief.Hearings.Count > 0 || Take(phrases.NobodyToldThis), line);
        Assert.Equal(belief.SawProof, Take(phrases.SawProof));
        Speech speech = village.World.WhatWouldSay(person, belief.ClaimId);
        // Whoever rejects a claim only for how it sounds has nothing to say against it.
        bool impossible = belief.Stance == Stance.Disbelieves && !belief.SawProof && Take(phrases.FindsItImpossible);
        if (belief.Stance == Stance.Disbelieves && speech.Kind != SpeechKind.Silence)
            Assert.Equal(speech.Kind == SpeechKind.Claim, impossible);
        Assert.True(impossible || Take(phrases.Opinion(belief.Stance, true, belief.SawProof))
            || Take(phrases.Opinion(belief.Stance, false, belief.SawProof)), line);

        // Some of the tellers may have been caught lying. Which ones is tested elsewhere.
        for (int chosen = 1; chosen < 1 << tellers.Length; chosen++)
        {
            if (Take(phrases.ConcludedTheyLied(tellers.Where((_, i) => (chosen >> i & 1) == 1).ToArray())))
                break;
        }

        bool answered = speech.Kind switch
        {
            SpeechKind.Claim => Take(impossible ? phrases.SaysItIsImpossible : phrases.SaysIt(belief.Stance))
                && (speech.DeniedClaimId == null || Take(phrases.DeniesToo(BigVillage.Sentence(speech.DeniedClaimId)))),
            SpeechKind.CounterClaim => Take(phrases.SaysOpposite(BigVillage.Sentence(speech.ClaimId!))),
            SpeechKind.Lie => Take(phrases.Lies(BigVillage.Sentence(speech.ClaimId!), speech.Motive,
                BigVillage.Name(village.SubjectOf[speech.ClaimId!]))),
            _ => Take(phrases.AvoidsIt) || belief.Hearings.Count == 0
        };
        Assert.True(answered, line);
        Assert.Equal("", rest);
    }

    private static Degree DegreeOf(int value) => (Degree)Math.Min(value / 20, 4);

    [Fact]
    public void Every_sentence_of_a_text_comes_from_what_the_person_knows()
    {
        int known = 0, unknown = 0, lies = 0, caught = 0, onlySetToZero = 0;
        for (int seed = 0; seed < 40; seed++)
        {
            var village = new BigVillage(seed);
            for (int day = 2; day <= 7; day++)
            {
                village.LiveOneDay(day);
                foreach (string person in village.People)
                {
                    Belief[] all = village.World.GetKnown(person).ToArray();
                    Belief[] beliefs = all.Where(belief => belief.Hearings.Count > 0
                        || !village.OnlySetToZero.Contains((person, belief.ClaimId))).ToArray();
                    AssertNothingUnexpected(village, person, beliefs);

                    string text = village.World.DescribeCharacter(person);
                    foreach (string claim in village.Claims)
                    {
                        bool knows = beliefs.Any(belief => belief.ClaimId == claim);
                        Assert.Equal(knows, text.Contains(BigVillage.Sentence(claim)));
                        if (knows) known++; else unknown++;
                    }
                    Assert.DoesNotContain("#", text);
                    Assert.DoesNotContain(text, char.IsDigit);
                    onlySetToZero += all.Length - beliefs.Length;
                    if (text.Contains(Lies)) lies++;
                    if (text.Contains("lied to you")) caught++;
                }
            }
        }
        // The village is varied enough for the test to mean something.
        Assert.True(known > 1000 && unknown > 1000 && lies > 50 && caught > 50 && onlySetToZero > 50,
            $"{known} {unknown} {lies} {caught} {onlySetToZero}");
    }

    [Fact]
    public void What_happens_to_others_never_changes_a_persons_text()
    {
        for (int seed = 0; seed < 25; seed++)
        {
            var village = new BigVillage(seed);
            Dictionary<string, string> Texts() =>
                village.People.ToDictionary(person => person, person => village.World.DescribeCharacter(person));

            for (int i = 0; i < 40; i++)
            {
                Dictionary<string, string> before = Texts();
                string[] involved = village.RandomEvent(day: 1);
                Dictionary<string, string> after = Texts();

                foreach (string person in village.People.Except(involved))
                    Assert.Equal(before[person], after[person]);
            }
        }
    }

    [Fact]
    public void The_text_agrees_with_what_the_person_would_say()
    {
        int denied = 0;
        for (int seed = 0; seed < 25; seed++)
        {
            var village = new BigVillage(seed);
            for (int day = 2; day <= 5; day++)
                village.LiveOneDay(day);

            foreach (string person in village.People)
            {
                string[] lines = village.World.DescribeCharacter(person).Split('\n');
                foreach (Belief belief in village.World.GetKnown(person))
                {
                    if (belief.Hearings.Count == 0 && village.OnlySetToZero.Contains((person, belief.ClaimId)))
                        continue;
                    string line = lines[Array.IndexOf(lines, $"- \"{BigVillage.Sentence(belief.ClaimId)}\"") + 1];
                    Speech speech = village.World.WhatWouldSay(person, belief.ClaimId);

                    // Nobody keeps quiet about an accusation that they call a lie on their own.
                    if (speech.DeniedClaimId != null)
                    {
                        denied++;
                        Assert.NotEqual(SpeechKind.Silence, village.World.WhatWouldSay(person, speech.DeniedClaimId).Kind);
                    }
                    Assert.Equal(speech.Kind == SpeechKind.Lie, line.Contains(Lies));
                    Assert.Equal(speech.Kind == SpeechKind.CounterClaim, line.Contains("you deny it"));
                    Assert.Equal(speech.Kind == SpeechKind.Claim, line.Contains("you say that"));
                    if (speech.Kind == SpeechKind.Silence && belief.Hearings.Count > 0)
                        Assert.Contains(Avoids, line);
                    if (speech.Kind == SpeechKind.Lie || speech.Kind == SpeechKind.CounterClaim)
                        Assert.EndsWith($"\"{BigVillage.Sentence(speech.ClaimId!)}\"", line);
                }
            }
        }
        Assert.True(denied > 50, $"{denied}");
    }

    [Fact]
    public void Describing_people_changes_nothing()
    {
        string[] Play(int seed, bool describe)
        {
            var village = new BigVillage(seed);
            var log = new List<string>();
            for (int day = 2; day <= 8; day++)
            {
                if (describe)
                    village.People.ForEach(person => village.World.DescribeCharacter(person));
                log.AddRange(village.World.AdvanceDay(day).Select(
                    t => $"{t.Day}:{t.SpeakerId}>{t.ListenerId}:{t.ClaimId}:{t.Motive}:{t.Reaction.Stance}"));
            }
            log.AddRange(village.People.Select(person => village.World.DescribeCharacter(person)));
            return log.ToArray();
        }

        int events = 0;
        for (int seed = 0; seed < 10; seed++)
        {
            string[] undisturbed = Play(seed, describe: false);
            Assert.Equal(undisturbed, Play(seed, describe: true));
            events += undisturbed.Length - 12;
        }
        Assert.True(events > 100, $"{events}");
    }
}
