using System.Collections;
using System.Globalization;
using System.Reflection;
using Lafebe.Village;

namespace Lafebe.Tests;

/// <summary>A saved and loaded world goes on like one that was never closed, and a damaged text never becomes a world.</summary>
public class SavingTests
{
    // Continuing

    /// <summary>
    /// The village stories in steps, so that a world can be saved between the conversations of a day and what the
    /// game does after them. The last step belongs to day <see cref="VillageStory.Length"/>.
    /// </summary>
    private static string Step(string story, int seed, KnowledgeWorld world, int step)
    {
        int day = step / 2 + 1;
        if (step % 2 == 0)
            return string.Join("\n", world.AdvanceDay(day).Select(Line));
        if (story == "slander" && day == SlanderStory.ProofDay)
            return Line(world.ShowProof(VillageData.Rustem, BreadStory.DuranSteals));
        if (story == "whisper" && day < VillageStory.Length)
        {
            string[] claims = { BreadStory.HalilSteals, BreadStory.HalilIsHonest, BreadStory.DuranSteals };
            Villager listener = VillageData.People[(seed * 7 + day * 3) % VillageData.People.Count];
            return Line(world.Tell(VillageData.Player, listener.Id, claims[(seed + day) % 3], day));
        }
        return "";
    }

    private const int Steps = 2 * VillageStory.Length;

    private static VillageStory Start(string story, int seed) => story switch
    {
        "slander" => new SlanderStory(seed),
        "whisper" => new WhisperStory(seed),
        _ => new SecretStory(seed)
    };

    private static string Line(Telling t) =>
        $"{t.Day} {t.SpeakerId} {t.ListenerId} {t.ClaimId} {t.DeniedClaimId} {t.Motive} {Line(t.Reaction)}";

    private static string Line(Reaction reaction) => $"{reaction.Stance} {reaction.Intensity} {reaction.IsNew}";

    /// <summary>Everything the public methods tell about the village.</summary>
    private static string Look(VillageStory story, KnowledgeWorld world) => string.Join("\n", VillageData.People.SelectMany(person =>
        story.Claims.Select(claim =>
        {
            Speech speech = world.WhatWouldSay(person.Id, claim);
            return $"{speech.Kind} {speech.ClaimId} {speech.DeniedClaimId} {speech.Motive} {world.WouldDefend(person.Id, claim)}";
        }).Append(world.DescribeCharacter(person.Id))));

    [Theory]
    [InlineData("slander")]
    [InlineData("whisper")]
    [InlineData("secret")]
    public void A_village_saved_at_any_moment_goes_on_as_if_never_closed(string name)
    {
        for (int seed = 0; seed < 40; seed++)
        {
            VillageStory story = Start(name, seed);
            KnowledgeWorld world = story.World;
            var saves = new List<string>();
            var events = new List<string>();
            for (int step = 0; step < Steps; step++)
            {
                saves.Add(world.Save());
                events.Add(Step(name, seed, world, step));
            }
            saves.Add(world.Save());
            string end = Look(story, world);

            for (int from = 0; from <= Steps; from++)
            {
                KnowledgeWorld loaded = KnowledgeWorld.Load(saves[from]);
                Assert.Equal(saves[from], loaded.Save());
                for (int step = from; step < Steps; step++)
                    Assert.Equal(events[step], Step(name, seed, loaded, step));
                Assert.Equal(saves[Steps], loaded.Save());
                Assert.Equal(end, Look(story, loaded));
            }
        }
    }

    [Theory]
    [InlineData("slander")]
    [InlineData("whisper")]
    [InlineData("secret")]
    public void A_village_reloaded_at_every_moment_goes_on_as_if_never_closed(string name)
    {
        for (int seed = 40; seed < 120; seed++)
        {
            VillageStory story = Start(name, seed);
            KnowledgeWorld reloaded = Start(name, seed).World;
            for (int step = 0; step < Steps; step++)
            {
                reloaded = KnowledgeWorld.Load(reloaded.Save());
                Assert.Equal(Step(name, seed, story.World, step), Step(name, seed, reloaded, step));
            }
            Assert.Equal(story.World.Save(), reloaded.Save());
            Assert.Equal(Look(story, story.World), Look(story, reloaded));
        }
    }

    // The steps above are the real story, not something like it.
    [Fact]
    public void The_steps_play_the_story_of_the_village()
    {
        foreach (string name in new[] { "slander", "secret" })
        {
            VillageStory story = Start(name, 7);
            KnowledgeWorld world = Start(name, 7).World;
            for (int day = 1; day <= VillageStory.Length; day++)
            {
                Assert.Equal(string.Join("\n", story.AdvanceDay().Select(Line)), Step(name, 7, world, 2 * day - 2));
                Step(name, 7, world, 2 * day - 1);
            }
            Assert.Equal(story.World.Save(), world.Save());
        }
    }

    /// <summary>
    /// Uses every method that changes a world, in an order that depends on the seed, with settings and traits all over
    /// the range. Odd people and claims make cases the village does not have.
    /// </summary>
    private sealed class Chaos
    {
        private static readonly string[] People = { "ana", "bo", "cem", "dila", "ela", "\"ö\\\nğ" };
        private static readonly string[] Claims = { "a1", "b1", "a2", "b2", "praise", "news", "tale 😀" };
        private readonly Random _random;
        private int _day;

        public Chaos(int seed)
        {
            _random = new Random(seed);
            var settings = new EngineSettings();
            if (seed % 3 != 0)
                Randomize(settings);
            World = new KnowledgeWorld(settings, seed);
            foreach (string person in People.Take(4 + seed % 3))
            {
                var traits = new Traits();
                Randomize(traits);
                World.AddPerson(person, traits);
                _people.Add(person);
            }
            World.AddClaim("a1", "x", "ana", Tone.Bad, 5, 30);
            World.AddClaim("a2", "x", "ana", Tone.Bad);
            World.AddClaim("b1", "x", "bo", Tone.Bad);
            World.AddClaim("b2", "y", "bo", Tone.Bad, believability: 80);
            World.AddClaim("praise", "x", "ana", Tone.Good);
            World.AddClaim("news", "z");
            World.AddClaim("tale 😀", "z", exaggeration: 40);
            World.AddContradiction("praise", "a1");
            World.AddContradiction("a1", "b1");
            World.AddContradiction("a2", "a1");
            World.AddContradiction("news", "tale 😀");
            if (seed % 2 == 0)
                World.AddClaim("extra", "z");
            for (int i = 0; i < 12; i++)
                Act();
        }

        private readonly List<string> _people = new();

        public KnowledgeWorld World { get; set; }

        private void Randomize(object target)
        {
            foreach (PropertyInfo property in target.GetType().GetProperties())
                property.SetValue(target, _random.Next(101));
        }

        private string Person() => _people[_random.Next(_people.Count)];
        private string Claim() => Claims[_random.Next(Claims.Length)];

        private (string, string) Two()
        {
            string one = Person();
            string other = Person();
            return one == other ? Two() : (one, other);
        }

        public string Act()
        {
            var (one, other) = Two();
            string claim = Claim();
            int number = _random.Next(101);
            switch (_random.Next(16))
            {
                case 0: World.SetTrust(one, other, number); break;
                case 1: World.SetAffection(one, number % 9 == 0 ? one : other, number); break;
                case 2: World.SetImportance(one, new[] { "x", "y", "z" }[number % 3], number); break;
                case 3: World.SetBelief(one, claim, number % 4 == 0 ? 0 : number); break;
                case 4: World.SetSecret(claim, one); break;
                case 5: World.SetPersonText(one, "Name " + number, number % 2 == 0 ? "" : "Someone.\n\"Ş\" \\ 😀"); break;
                case 6: World.SetClaimText(claim, $"Sentence {number}."); break;
                case 7 or 8: World.AddRelationship(one, other); break;
                case 9: return Line(World.ShowProof(one, claim));
                case 10: World.ExposeLie(one, other, claim); break;
                case 11 or 12: return string.Join("\n", World.AdvanceDay(++_day).Select(Line));
                default: return Line(World.Tell(one, other, claim, _day));
            }
            return "";
        }
    }

    [Fact]
    public void Any_world_goes_on_as_if_never_closed()
    {
        for (int seed = 0; seed < 120; seed++)
        {
            var kept = new Chaos(seed);
            var reloaded = new Chaos(seed);
            for (int i = 0; i < 60; i++)
            {
                reloaded.World = KnowledgeWorld.Load(reloaded.World.Save());
                Assert.Equal(kept.Act(), reloaded.Act());
            }
            Assert.Equal(kept.World.Save(), reloaded.World.Save());
        }
    }

    // A field added to the engine later has to be saved as well.
    [Fact]
    public void Every_field_of_the_state_is_saved()
    {
        var seen = new Dictionary<FieldInfo, HashSet<string>>();
        for (int seed = 0; seed < 60; seed++)
        {
            var chaos = new Chaos(seed);
            for (int i = 0; i < 60; i++)
                chaos.Act();
            Compare(chaos.World, KnowledgeWorld.Load(chaos.World.Save()), "world", new HashSet<object>(ReferenceEqualityComparer.Instance), seen);
        }

        Assert.True(seen.Count > 60, $"{seen.Count} fields");
        // A field that never changed here proves nothing: let Chaos use it.
        Assert.Empty(seen.Where(field => field.Value.Count < 2).Select(field => $"{field.Key.DeclaringType!.Name}.{field.Key.Name}"));
    }

    private static void Compare(object? one, object? other, string path, HashSet<object> visited, Dictionary<FieldInfo, HashSet<string>> seen)
    {
        if (one == null || other == null || one is string || one.GetType().IsPrimitive || one.GetType().IsEnum)
        {
            Assert.True(Equals(one, other), $"{path}: {one ?? "null"} became {other ?? "null"}");
            return;
        }
        Assert.Equal(one.GetType(), other.GetType());
        if (!visited.Add(one))
            return;
        if (one is IEnumerable)
        {
            List<object?> items = Items(one, path);
            List<object?> others = Items(other, path);
            Assert.True(items.Count == others.Count, $"{path}: {items.Count} items became {others.Count}");
            for (int i = 0; i < items.Count; i++)
                Compare(items[i], others[i], $"{path}[{i}]", visited, seen);
            return;
        }
        foreach (FieldInfo field in one.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
        {
            object? value = field.GetValue(one);
            if (one.GetType().Assembly == typeof(KnowledgeWorld).Assembly)
            {
                if (!seen.TryGetValue(field, out HashSet<string>? values))
                    seen.Add(field, values = new HashSet<string>());
                values.Add(value switch
                {
                    null => "null",
                    string or bool or int or ulong or Enum => value.ToString()!,
                    IEnumerable items => "items " + items.Cast<object>().Count(),
                    _ => "object " + System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(value)
                });
            }
            Compare(value, field.GetValue(other), $"{path}.{field.Name}", visited, seen);
        }
    }

    /// <summary>The order of dictionaries, sets and contradictions has no meaning; that of other lists does.</summary>
    private static List<object?> Items(object collection, string path)
    {
        List<object?> items = ((IEnumerable)collection).Cast<object?>().ToList();
        string Id(object? key) => key as string ?? (string)key!.GetType().GetProperty("Id")!.GetValue(key)!;
        if (path.EndsWith("<Rivals>k__BackingField") || path.EndsWith("<Told>k__BackingField"))
            return items.OrderBy(Id, StringComparer.Ordinal).ToList();
        if (collection is IDictionary dictionary)
            return dictionary.Keys.Cast<object>().OrderBy(Id, StringComparer.Ordinal).SelectMany(key => new[] { key, dictionary[key] }).ToList();
        return items;
    }

    // The text
    [Fact]
    public void Saving_changes_nothing()
    {
        var saved = new Chaos(4);
        var never = new Chaos(4);
        for (int i = 0; i < 80; i++)
        {
            Assert.Equal(saved.World.Save(), saved.World.Save());
            Assert.Equal(never.Act(), saved.Act());
        }
        Assert.Equal(never.World.Save(), saved.World.Save());
    }

    [Fact]
    public void The_form_stays_readable_for_later_versions()
    {
        var world = new KnowledgeWorld(new EngineSettings { TalkChance = 60 }, seed: -1);
        world.AddPerson("tom", new Traits { Skepticism = 1, Stubbornness = 2, Anger = 3, Talkativeness = 4, Pride = 5, Honesty = 6 });
        world.AddPerson("greta");
        world.SetPersonText("tom", "Töm", "Says \"hi\".");
        world.AddRelationship("tom", "greta");
        world.AddClaim("theft", "horse", "tom", Tone.Bad, 7, 8);
        world.AddClaim("wolves", "horse");
        world.AddContradiction("wolves", "theft");
        world.SetSecret("wolves", "tom");
        world.SetClaimText("wolves", "Wolves.");
        world.SetTrust("greta", "tom", 100);
        world.SetAffection("greta", "tom", 10);
        world.SetImportance("greta", "horse", 100);
        world.Tell("tom", "greta", "theft", -2);
        world.ExposeLie("greta", "tom", "theft");

        string text = world.Save();

        string[] settings = text.Split('\n').Where(line => line.StartsWith("setting ")).ToArray();
        Assert.Equal(typeof(EngineSettings).GetProperties().Select(p => p.Name).Order(), settings.Select(line => line.Split(' ')[1]).Order());
        Assert.Contains("setting TalkChance 60", settings);
        Assert.Equal("""
            knowledge-world 3
            day -
            random 18446744073709551615
            person "tom" 1 2 3 4 5 6 "T\u00f6m" "Says \"hi\"."
            person "greta" 50 50 50 50 50 50 - ""
            claim "theft" "horse" "tom" bad 7 8 - -
            claim "wolves" "horse" - good 0 0 "tom" "Wolves."
            contradiction "theft" "wolves"
            talks "tom" "greta"
            talks "greta" "tom"
            trust "greta" "tom" 0
            affection "greta" "tom" 0
            importance "greta" "horse" 100
            belief "greta" "theft" 87 no-proof held -2
            heard "tom" -2 told noticed
            loss 10 60
            blame "tom" 40 lie
            exposed "tom"
            end

            """.Replace("\r\n", "\n"), string.Join("\n", text.Split('\n').Except(settings)));
    }

    /// <summary>What version 0.1.2 (form 1) or 0.1.3 (form 2) wrote for the same world.</summary>
    private static string InForm(int form, string text)
    {
        List<string> lines = text.Split('\n').ToList();
        Assert.Equal("knowledge-world 3", lines[0]);
        lines[0] = "knowledge-world " + form;
        Assert.Equal(2, lines.RemoveAll(line => line.StartsWith("setting Eagerness")));
        if (form == 1)
            Assert.Equal(1, lines.RemoveAll(line => line.StartsWith("setting RejectAt ")));
        return string.Join("\n", lines);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public void A_text_from_an_older_version_still_loads(int form)
    {
        // Claims did not get old then, and in that world they never will.
        var world = new KnowledgeWorld(new EngineSettings { TalkChance = 60, EagernessDays = 0, EagernessDropPerTeller = 0 }, seed: 3);
        world.AddPerson("tom");
        world.AddPerson("greta", new Traits { Skepticism = 70 });
        world.AddRelationship("tom", "greta");
        world.AddClaim("flew", "sky", exaggeration: 40);
        world.Tell("tom", "greta", "flew", 1);

        KnowledgeWorld loaded = KnowledgeWorld.Load(InForm(form, world.Save()));

        Assert.Equal(world.Save(), loaded.Save());
        Assert.Equal(Stance.Disbelieves, loaded.GetBelief("greta", "flew").Stance);
        // Each form has exactly its own settings.
        string text = world.Save();
        foreach (int other in new[] { 1, 2, 3 }.Where(other => other != form))
            Assert.Throws<FormatException>(() => KnowledgeWorld.Load(InForm(form, text).Replace("knowledge-world " + form, "knowledge-world " + other)));
        Assert.Throws<FormatException>(() => KnowledgeWorld.Load(text.Replace("knowledge-world 3", "knowledge-world " + form)));
    }

    [Theory]
    [InlineData("tr-TR")]
    [InlineData("ar-SA")]
    [InlineData("sv-SE")]
    [InlineData("fa-IR")]
    public void The_language_of_the_machine_does_not_matter(string culture)
    {
        CultureInfo before = CultureInfo.CurrentCulture;
        string expected = new Chaos(5).World.Save();
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(culture);
            var world = new Chaos(5).World;
            world.Tell("ana", "bo", "news", -12);
            Assert.Contains(" -12 ", world.Save());
            Assert.Equal(expected, new Chaos(5).World.Save());
            Assert.Equal(world.Save(), KnowledgeWorld.Load(world.Save()).Save());
        }
        finally
        {
            CultureInfo.CurrentCulture = before;
        }
    }

    [Fact]
    public void The_order_of_setting_things_up_does_not_show()
    {
        static string Save(params string[] order)
        {
            var world = new KnowledgeWorld();
            world.AddPerson("p");
            foreach (string id in new[] { "I", "i", "ı", "Z", "a" })
                world.AddPerson(id);
            foreach (string id in order)
            {
                world.AddClaim(id, "t");
                world.SetTrust("p", id, 60);
                world.SetAffection("p", id, 60);
                world.SetImportance("p", id, 60);
            }
            foreach (string id in order.Skip(1))
                world.AddContradiction(order[0], id);
            foreach (string id in order.Skip(1))
            {
                foreach (string other in order.Skip(1).Where(other => other != id))
                    world.AddContradiction(id, other);
            }
            return world.Save();
        }

        string text = Save("I", "i", "ı", "Z", "a");
        Assert.Equal(text, Save("a", "Z", "ı", "i", "I"));
        // By character code: every language sorts these in its own way.
        Assert.Equal(new[] { "\"I\"", "\"Z\"", "\"a\"", "\"i\"", "\"\\u0131\"" },
            text.Split('\n').Where(line => line.StartsWith("claim ")).Select(line => line.Split(' ')[1]));
    }

    [Fact]
    public void Every_character_comes_back_unharmed()
    {
        string all = string.Concat(Enumerable.Range(0, 0x10000).Select(code => (char)code)) + "😀 \\u0041 \\n - \" end";
        var world = new KnowledgeWorld();
        world.AddPerson(all);
        world.AddPerson("");
        world.AddPerson("-");
        world.SetPersonText(all, "x" + all + "x", "y" + all + "y");
        world.AddClaim(all, all, all, Tone.Bad);
        world.SetClaimText(all, "z" + all + "z");
        world.SetTrust("", "-", 12);
        world.SetPersonText("-", "-");

        string text = world.Save();
        KnowledgeWorld loaded = KnowledgeWorld.Load(text);

        Assert.All(text, character => Assert.True(character == '\n' || character is >= ' ' and <= '~'));
        Assert.Equal(text, loaded.Save());
        Assert.Equal(12, loaded.GetTrust("", "-"));
        loaded.ShowProof(all, all);
        Assert.Contains("z" + all + "z", loaded.DescribeCharacter(all));
        Assert.Contains("x" + all + "x", loaded.DescribeCharacter(all));
        Assert.Contains("y" + all + "y", loaded.DescribeCharacter(all));
    }

    [Fact]
    public void A_file_with_windows_line_ends_or_without_the_last_one_still_loads()
    {
        string text = Rich();

        Assert.Equal(text, KnowledgeWorld.Load(text.Replace("\n", "\r\n")).Save());
        Assert.Equal(text, KnowledgeWorld.Load(text.TrimEnd()).Save());
    }

    [Fact]
    public void The_loaded_world_is_independent_of_the_settings_of_the_first_one()
    {
        var settings = new EngineSettings { DefaultTrust = 31 };
        var world = new KnowledgeWorld(settings);
        world.AddPerson("ana");
        world.AddPerson("bo");
        KnowledgeWorld loaded = KnowledgeWorld.Load(world.Save());
        settings.DefaultTrust = 90;

        Assert.Equal((90, 31), (world.GetTrust("ana", "bo"), loaded.GetTrust("ana", "bo")));
    }

    // Damaged texts

    /// <summary>A save in which every kind of record appears.</summary>
    private static string Rich()
    {
        string[] keywords = { "talks", "contradiction", "trust", "affection", "importance", "heard", "loss", "blame", "exposed" };
        return Enumerable.Range(0, 200).Select(seed =>
        {
            var chaos = new Chaos(seed);
            for (int i = 0; i < 60; i++)
                chaos.Act();
            return chaos.World.Save();
        }).First(text => keywords.All(keyword => text.Contains($"\n{keyword} ")));
    }

    /// <summary>Loads or fails with the right exception. A text that loads is a sound world, which can be saved and go on.</summary>
    private static bool Loads(string text)
    {
        KnowledgeWorld world;
        try
        {
            world = KnowledgeWorld.Load(text);
        }
        catch (FormatException error)
        {
            Assert.Matches("^Line [0-9]+ of the saved world: .+\\.$", error.Message);
            Assert.True(error.Message.Length < 200, error.Message);
            return false;
        }
        string saved = world.Save();
        Assert.Equal(saved, KnowledgeWorld.Load(saved).Save());
        if (!text.Contains($"day {int.MaxValue}"))
            world.AdvanceDay(int.MaxValue);
        KnowledgeWorld.Load(world.Save());
        return true;
    }

    [Fact]
    public void A_text_that_was_cut_off_is_an_error()
    {
        string text = Rich();
        Assert.True(Loads(text));
        for (int length = 0; length < text.Length - 1; length++)
            Assert.False(Loads(text[..length]), $"cut at {length}");
    }

    [Fact]
    public void Random_damage_is_an_error_or_gives_a_sound_world()
    {
        string text = Rich();
        string[] lines = text.Split('\n');
        var random = new Random(1);
        for (int i = 0; i < 4000; i++)
        {
            int at = random.Next(text.Length);
            const string characters = "0123456789-\" \n\\uabc\0ş";
            char character = characters[random.Next(characters.Length)];
            Loads(text[..at] + character + text[Math.Min(text.Length, at + random.Next(3))..]);

            var changed = lines.ToList();
            int line = random.Next(lines.Length - 1);
            changed.Insert(random.Next(lines.Length), lines[line]);
            if (random.Next(2) == 0)
                changed.RemoveAt(line);
            Loads(string.Join("\n", changed));
        }
    }

    private const string People = "person \"a\" 50 50 50 50 50 50 - \"\"\nperson \"b\" 50 50 50 50 50 50 - \"\"\n";
    private const string Claims = "claim \"c\" \"t\" \"a\" bad 0 0 - -\nclaim \"d\" \"t\" - good 0 0 - -\n";
    private const string Belief = "belief \"a\" \"d\" 60 no-proof held -\n";

    private static string With(string records)
    {
        string empty = new KnowledgeWorld().Save();
        return empty[..^"end\n".Length] + records + "end\n";
    }

    [Theory]
    [InlineData(People + Claims + Belief + "heard \"b\" 1 told noticed\nloss 1 2\nblame \"b\" 3 lie\nexposed \"b\"\n", null)]
    [InlineData(People + Claims + Belief + "heard \"b\" 1 told ignored\nheard \"b\" 2 denied noticed\nheard \"b\" 3 told noticed\n", null)]
    // Repeated
    [InlineData(People + "person \"a\" 50 50 50 50 50 50 - \"\"\n", "repeated person 'a'")]
    [InlineData(People + Claims + "claim \"c\" \"t\" - good 0 0 - -\n", "repeated claim 'c'")]
    [InlineData(People + Claims + "contradiction \"c\" \"d\"\ncontradiction \"d\" \"c\"\n", "repeated contradiction")]
    [InlineData(People + Claims + "contradiction \"c\" \"d\"\ncontradiction \"c\" \"d\"\n", "repeated contradiction")]
    [InlineData(People + "talks \"a\" \"b\"\ntalks \"a\" \"b\"\n", "repeated listener 'b'")]
    [InlineData(People + "trust \"a\" \"b\" 1\ntrust \"a\" \"b\" 1\n", "repeated trust for 'b'")]
    [InlineData(People + "importance \"a\" \"t\" 1\nimportance \"a\" \"t\" 2\n", "repeated importance for 't'")]
    [InlineData(People + Claims + Belief + Belief, "repeated belief in 'd'")]
    [InlineData(People + Claims + Belief + "blame \"b\" 3 lie\nblame \"b\" 3 lie\n", "repeated blame of 'b'")]
    [InlineData(People + Claims + Belief + "exposed \"b\"\nexposed \"b\"\n", "repeated exposed liar 'b'")]
    [InlineData(People + Claims + Belief + "heard \"b\" 1 told noticed\nanew 2\n", "from 1 to 1")]
    // Unknown
    [InlineData(People + "claim \"c\" \"t\" \"x\" bad 0 0 - -\n", "unknown person 'x'")]
    [InlineData(People + "claim \"c\" \"t\" - good 0 0 \"x\" -\n", "unknown person 'x'")]
    [InlineData(People + "talks \"a\" \"x\"\n", "unknown person 'x'")]
    [InlineData(People + "affection \"a\" \"x\" 5\n", "unknown person 'x'")]
    [InlineData(People + "importance \"x\" \"t\" 5\n", "unknown person 'x'")]
    [InlineData(People + "belief \"a\" \"d\" 60 no-proof held -\n", "unknown claim 'd'")]
    [InlineData(People + Claims + Belief + "heard \"x\" 1 told noticed\n", "unknown person 'x'")]
    [InlineData(People + Claims + Belief + "blame \"x\" 1 lie\n", "unknown person 'x'")]
    [InlineData(People + Claims + Belief + "exposed \"x\"\n", "unknown person 'x'")]
    // Out of range
    [InlineData("person \"a\" 101 50 50 50 50 50 - \"\"\n", "from 0 to 100 but found '101'")]
    [InlineData("person \"a\" -1 50 50 50 50 50 - \"\"\n", "from 0 to 100 but found '-1'")]
    [InlineData(People + "trust \"a\" \"b\" 101\n", "from 0 to 100")]
    [InlineData(People + Claims + "belief \"a\" \"d\" 101 no-proof held -\n", "from 0 to 100")]
    [InlineData(People + Claims + Belief + "heard \"b\" 2147483648 told noticed\n", "2147483648")]
    [InlineData(People + Claims + Belief + "loss 10001 0\n", "from 0 to 10000")]
    [InlineData(People + Claims + Belief + "blame \"b\" 99999999999999999999999999999999999999999999999999 lie\n", "9999...'")]
    [InlineData("person \"a\" 5.0 50 50 50 50 50 - \"\"\n", "'5.0'")]
    // Impossible
    [InlineData(People + "claim \"c\" \"t\" - bad 0 0 - -\n", "about nobody")]
    [InlineData(People + Claims + "contradiction \"c\" \"c\"\n", "contradict itself")]
    [InlineData(People + "talks \"a\" \"a\"\ntalks \"a\" \"a\"\n", "themselves")]
    [InlineData(People + "talks \"a\" \"b\"\n", "one direction")]
    [InlineData(People + Claims + "belief \"a\" \"d\" 60 no-proof never-held -\n", "never held")]
    [InlineData(People + Claims + "belief \"a\" \"d\" 0 proof never-held -\n", "never held")]
    [InlineData(People + Claims + Belief + "heard \"a\" 1 told noticed\n", "from themselves")]
    [InlineData(People + Claims + Belief + "heard \"b\" 1 told noticed\nheard \"b\" 2 told noticed\n", "hearing from")]
    [InlineData(People + Claims + Belief + "heard \"b\" 1 told ignored\nheard \"b\" 2 told ignored\n", "hearing from")]
    [InlineData(People + Claims + Belief + "heard \"b\" 1 told noticed\nheard \"b\" 2 told ignored\n", "hearing from")]
    [InlineData(People + Claims + Belief + "heard \"b\" 1 denied ignored\nheard \"b\" 2 denied noticed\n", "hearing from")]
    [InlineData("person \"a\" 50 50 50 50 50 50 \"\" \"\"\n", "empty")]
    // Form
    [InlineData("heard \"b\" 1 told noticed\n", "expected 'end' but found 'heard'")]
    [InlineData(People + Claims + "belief \"a\" \"d\" 60 maybe held -\n", "'maybe'")]
    [InlineData("person \"a\" 50 50 50 50 50 50 - \"\" 1\n", "does not end")]
    [InlineData("person \"a\" 50 50 50 50 50 50 -\n", "a value is missing")]
    [InlineData("person \"a\n\" 50 50 50 50 50 50 - \"\"\n", "closing quote")]
    [InlineData("person a 50 50 50 50 50 50 - \"\"\n", "in quotes")]
    [InlineData("person \"\\x\" 50 50 50 50 50 50 - \"\"\n", "backslash")]
    [InlineData("person \"\\u00g0\" 50 50 50 50 50 50 - \"\"\n", "backslash")]
    [InlineData("end\n", "follows the end")]
    [InlineData("end\nend\n", "follows the end")]
    public void A_wrong_record_is_named(string records, string? problem)
    {
        if (problem == null)
        {
            Assert.True(Loads(With(records)));
            return;
        }
        var error = Assert.Throws<FormatException>(() => KnowledgeWorld.Load(With(records)));
        Assert.Contains(problem, error.Message);
        Loads(With(records));
    }

    [Fact]
    public void The_message_names_the_line()
    {
        string text = With(People + "trust \"a\" \"x\" 5\n");
        int line = Array.FindIndex(text.Split('\n'), one => one.StartsWith("trust")) + 1;

        Assert.StartsWith($"Line {line} ", Assert.Throws<FormatException>(() => KnowledgeWorld.Load(text)).Message);
    }

    [Theory]
    [InlineData("", "not a saved world")]
    [InlineData("{}", "not a saved world")]
    [InlineData("knowledge-worlds 1\n", "not a saved world")]
    [InlineData("knowledge-world 4\nanything", "newer version")]
    [InlineData("knowledge-world 0\n", "from 1")]
    [InlineData("knowledge-world 1\nday -\nrandom 18446744073709551616\n", "18446744073709551616")]
    [InlineData("knowledge-world 1\nday -\nrandom -1\n", "'-1'")]
    [InlineData("knowledge-world 1\nday -\nrandom 1\nsetting Full 1\n", "FullImpact")]
    [InlineData("knowledge-world 1\nday -\nrandom 1\nsetting FullImpact 101\n", "from 0 to 100")]
    public void What_is_not_a_save_of_this_version_is_refused(string text, string problem)
    {
        Assert.Contains(problem, Assert.Throws<FormatException>(() => KnowledgeWorld.Load(text)).Message);
        Assert.Throws<ArgumentNullException>(() => KnowledgeWorld.Load(null!));
    }

    // Sums of losses must not run over in a world made by hand.
    [Fact]
    public void Huge_losses_stay_harmless()
    {
        string people = People.Replace("50 50 50 50 50 50", "0 0 0 0 0 0");
        string claims = string.Concat(Enumerable.Range(0, 50).Select(i => $"claim \"c{i}\" \"t\" \"b\" bad 0 0 - -\n"))
            + "claim \"good\" \"t\" \"b\" good 0 0 - -\n"
            + string.Concat(Enumerable.Range(1, 49).Select(i => $"contradiction \"c0\" \"c{i}\"\n")) + "contradiction \"c0\" \"good\"\n";
        string beliefs = string.Concat(Enumerable.Range(1, 49).Select(i => $"belief \"a\" \"c{i}\" 60 no-proof held -\nloss 10000 10000\n"));
        KnowledgeWorld world = KnowledgeWorld.Load(With(people + claims + beliefs));

        world.ShowProof("a", "c0");
        world = KnowledgeWorld.Load(world.Save());
        world.ShowProof("a", "good");

        Assert.Equal((100, 100), (world.GetTrust("a", "b"), world.GetAffection("a", "b")));
    }
}
