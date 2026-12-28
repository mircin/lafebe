using System.Reflection;
using System.Text.RegularExpressions;

namespace Lafebe.Tests;

/// <summary>The guide and the prompt for developers say what the engine really does.</summary>
public class GuideTests
{
    private static string Read(string file) =>
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "guide", file)).Replace("\r\n", "\n");

    private static readonly string Guide = Read("integration.md");
    private static readonly string Install = Read("install.md");
    private static readonly string Readme = Read("README.md");
    private static readonly string Prompt = Read("score-characters-prompt.md");

    private static IEnumerable<string> Blocks(string text, string language) =>
        Regex.Matches(text, $"^```{language}\n(.*?)^```$", RegexOptions.Singleline | RegexOptions.Multiline)
            .Select(match => match.Groups[1].Value);

    /// <summary>The lines without their indentation level in the method and without empty ones.</summary>
    private static IEnumerable<string> Lines(string code) =>
        code.Split('\n').Select(line => line.TrimEnd()).Where(line => line != "");

    private static IEnumerable<string> Example(string file)
    {
        string code = Regex.Match(Read(file), "// guide: start\n(.*?)\n *// guide: end", RegexOptions.Singleline).Groups[1].Value;
        return Lines(code).Select(line => line.StartsWith("        ") ? line[8..] : line);
    }

    [Fact]
    public void The_code_in_the_guide_is_the_code_that_runs()
    {
        Assert.Equal(Example("GuideExample.cs"), Lines(string.Concat(Blocks(Guide, "csharp"))));
        Assert.True(Example("GuideExample.cs").Count() > 40);
    }

    [Fact]
    public void The_output_in_the_guide_is_what_comes_out()
    {
        Assert.Equal(string.Join("\n", GuideExample.Play()) + "\n", string.Concat(Blocks(Guide, "text")));
    }

    [Fact]
    public void The_code_and_the_output_in_the_readme_are_real()
    {
        Assert.Equal(Example("ReadmeExample.cs"), Lines(string.Concat(Blocks(Readme, "csharp"))));
        Assert.True(Example("ReadmeExample.cs").Count() > 20);

        List<string> output = ReadmeExample.Play(out _);
        Assert.Equal(string.Join("\n", output.SkipLast(2)) + "\n", string.Concat(Blocks(Readme, "text")));
        // The loaded world gives the same text as the saved one.
        Assert.Equal(output[^2], output[^1]);
    }

    // The function in the readme will be copied, so it has to be right for more than the three people there.
    [Fact]
    public void The_function_in_the_readme_finds_the_right_line_for_every_kind_of_speech()
    {
        ReadmeExample.Play(out var answer);
        var lines = new Dictionary<string, string> { ["sale"] = "Anna sells the inn.", ["stay"] = "Anna stays.", ["theft"] = "Anna steals.", ["honest"] = "Anna is honest.", ["guest"] = "A guest steals." };
        KnowledgeWorld World(Traits? ben = null)
        {
            var world = new KnowledgeWorld(seed: 1);
            world.AddPerson("anna");
            world.AddPerson("ben", ben);
            world.AddPerson("cora");
            world.AddClaim("sale", "inn", "anna", Tone.Bad);
            world.AddClaim("stay", topicId: "inn");
            world.AddContradiction("sale", "stay");
            world.AddClaim("theft", "bread", "anna", Tone.Bad);
            world.AddClaim("honest", "bread", "anna", Tone.Good);
            world.AddClaim("guest", "bread");
            world.AddContradiction("theft", "honest");
            world.AddContradiction("theft", "guest");
            world.SetTrust("ben", "cora", 50);
            return world;
        }
        void Says(SpeechKind kind, string expected, KnowledgeWorld world, string claimId)
        {
            Assert.Equal(kind, world.WhatWouldSay("ben", claimId).Kind);
            Assert.Equal(expected, answer(world, lines, "ben", claimId));
        }

        Says(SpeechKind.Silence, "I have not heard anything about that.", World(), "sale");

        // Ben believes that Anna stays, heard that Anna sells, and must not say what they reject.
        KnowledgeWorld denies = World(new Traits { Honesty = 90 });
        denies.ShowProof("ben", "stay");
        denies.Tell("cora", "ben", "sale", day: 1);
        Says(SpeechKind.CounterClaim, "Some say: Anna sells the inn. That is wrong. Anna stays.", denies, "sale");

        // Ben rejects the theft, but only passes on what they heard about a guest, without being sure of it.
        KnowledgeWorld doubts = World();
        doubts.ShowProof("ben", "honest");
        doubts.Tell("cora", "ben", "theft", day: 1);
        doubts.Tell("cora", "ben", "guest", day: 1);
        Says(SpeechKind.CounterClaim, "Some say: Anna steals. That is wrong. I am not sure, but I heard this: A guest steals.", doubts, "theft");

        KnowledgeWorld unsure = World();
        unsure.Tell("cora", "ben", "sale", day: 1);
        Says(SpeechKind.Claim, "I am not sure, but I heard this: Anna sells the inn.", unsure, "sale");

        KnowledgeWorld sure = World();
        sure.ShowProof("ben", "sale");
        sure.Tell("cora", "ben", "sale", day: 1);
        Says(SpeechKind.Claim, "Anna sells the inn.", sure, "sale");

        // A lie sounds sure, whichever of the two claims it is about.
        KnowledgeWorld lies = World(new Traits { Honesty = 10 });
        lies.SetAffection("ben", "anna", 0);
        lies.ShowProof("ben", "honest");
        lies.Tell("cora", "ben", "theft", day: 1);
        lies.Tell("cora", "ben", "honest", day: 1);
        Says(SpeechKind.Lie, "Anna steals.", lies, "theft");
        Says(SpeechKind.Lie, "Anna steals.", lies, "honest");
    }

    [Fact]
    public void The_example_answer_in_the_prompt_is_code_that_runs()
    {
        Assert.Equal(Example("PromptExample.cs"), Lines(Assert.Single(Blocks(Prompt, "csharp"))));

        var world = new KnowledgeWorld();
        PromptExample.AddTo(world);
        // Only Bo's description speaks of the friendship, so nothing is set for Ana.
        Assert.Equal((50, 50), (world.GetTrust("ana", "bo"), world.GetAffection("ana", "bo")));
        Assert.Equal((85, 80), (world.GetTrust("bo", "ana"), world.GetAffection("bo", "ana")));
    }

    [Fact]
    public void Guide_and_prompt_explain_exactly_the_traits_of_the_engine()
    {
        string[] traits = typeof(Traits).GetProperties().Select(property => property.Name).Order().ToArray();

        Assert.Equal(6, traits.Length);
        Assert.Equal(traits, Regex.Matches(Prompt, @"^- (\w+): .*(?:character|this)", RegexOptions.Multiline).Select(match => match.Groups[1].Value).Order());
        Assert.Equal(traits, Regex.Matches(Guide, @"^\| `(\w+)` \| [a-z]", RegexOptions.Multiline).Select(match => match.Groups[1].Value).Order());
        foreach (Match person in Regex.Matches(Prompt, @"new Traits\n\{\n(.*?)\n\}", RegexOptions.Singleline))
            Assert.Equal(traits, Regex.Matches(person.Groups[1].Value, @"^ +(\w+) = \d+, // \w", RegexOptions.Multiline).Select(match => match.Groups[1].Value).Order());
    }

    // The scale is what makes a scored character read like the description.
    [Fact]
    public void The_scale_of_the_prompt_gives_the_words_it_promises()
    {
        static string Text(int pride)
        {
            var world = new KnowledgeWorld();
            world.AddPerson("ana", new Traits { Pride = pride });
            world.SetPersonText("ana", "Ana");
            return world.DescribeCharacter("ana").Split("\n\n")[0];
        }

        int[] scale = Regex.Matches(Prompt, @"^- (\d+): ", RegexOptions.Multiline).Select(match => int.Parse(match.Groups[1].Value)).ToArray();
        Assert.Equal(new[] { "very humble", "humble", null, "proud", "very proud" }
            .Select(word => word == null ? "You are Ana." : $"You are Ana.\nYou are {word}."), scale.Select(Text));
        // "Clearly a lot" and "clearly little" are the same numbers as in the presets.
        Assert.Equal(Traits.From(TraitPreset.Humble).Pride, scale[1]);
        Assert.Equal(Traits.From(TraitPreset.Proud).Pride, scale[3]);
        // The example keeps to the scale.
        Assert.All(Regex.Matches(Prompt, @"^    \w+ = (\d+),", RegexOptions.Multiline), match => Assert.Contains(int.Parse(match.Groups[1].Value), scale));
    }

    [Fact]
    public void The_thresholds_in_the_texts_are_those_of_the_engine()
    {
        var settings = new EngineSettings();
        string Trait(string name) => Prompt.Split('\n').Single(line => line.StartsWith($"- {name}: "));
        string Row(string name) => Guide.Split('\n').Single(line => line.StartsWith($"| `{name}` | "));

        foreach (Func<string, string> line in new[] { Trait, Row })
        {
            Assert.Contains($"rom {settings.RefuseProofAt} on", line("Stubbornness"));
            Assert.Contains($"rom {settings.TellSecretsAtTalkativeness} on", line("Talkativeness"));
            Assert.Contains($"rom {settings.LieAtPride} on", line("Pride"));
            Assert.Contains($"rom {settings.DefendAtHonesty} on", line("Honesty"));
            Assert.Contains($"elow {settings.LieBelowHonesty}", line("Honesty"));
        }
        Assert.Contains($"Below {settings.CareAt} they ignore it", Guide);
    }

    [Fact]
    public void The_attitudes_in_the_texts_are_the_presets()
    {
        var numbers = Enum.GetValues<AttitudePreset>().Select(preset =>
        {
            var world = new KnowledgeWorld();
            world.AddPerson("ana");
            world.AddPerson("bo");
            world.SetAttitude("ana", "bo", preset);
            return (Preset: preset, Row: $"| {world.GetTrust("ana", "bo")} | {world.GetAffection("ana", "bo")} |");
        }).ToList();

        Assert.All(numbers, one => Assert.Contains($"| `{one.Preset}` {one.Row}\n", Guide));
        Assert.Equal(numbers.Select(one => one.Row),
            Regex.Matches(Prompt, @"^\| [^|]+ (\| \d+ \| \d+ \|)$", RegexOptions.Multiline).Select(match => match.Groups[1].Value));
    }

    [Fact]
    public void Every_name_of_the_engine_in_the_texts_exists()
    {
        Type[] types = typeof(KnowledgeWorld).Assembly.GetExportedTypes();
        HashSet<string> names = types.Select(type => type.Name)
            .Concat(types.SelectMany(type => type.GetMembers(BindingFlags.Public | BindingFlags.Static | BindingFlags.Instance)).Select(member => member.Name))
            .Append(nameof(FormatException))
            .ToHashSet();
        string[] used = Regex.Matches(Guide + Readme, @"`([A-Z]\w+)(?:\.(\w+))?[^`\n]*`")
            .SelectMany(match => new[] { match.Groups[1].Value, match.Groups[2].Value }).Where(name => name != "")
            .Concat(Regex.Matches(Prompt, @"world\.(\w+)\(").Select(match => match.Groups[1].Value)).Distinct().ToArray();

        Assert.True(used.Length > 30, string.Join(", ", used));
        Assert.Empty(used.Except(names));
        // Every preset can be found in the guide.
        Assert.All(Enum.GetNames<TraitPreset>().Concat(Enum.GetNames<AttitudePreset>()), name => Assert.Contains($"`{name}`", Guide));
    }

    [Theory]
    [InlineData(50, true)]
    [InlineData(0, false)]
    public void A_connected_player_speaks_unless_talkativeness_is_0(int talkativeness, bool speaks)
    {
        var world = new KnowledgeWorld(new EngineSettings { TalkChance = 100, EagernessDays = 0 });
        world.AddPerson("player", new Traits { Talkativeness = talkativeness });
        world.AddPerson("tom", new Traits { Talkativeness = 100 });
        world.AddPerson("mara");
        world.AddRelationship("player", "tom");
        world.AddRelationship("player", "mara");
        world.AddClaim("news", "news");
        world.Tell("mara", "tom", "news", 0);

        List<Telling> tellings = Enumerable.Range(1, 30).SelectMany(world.AdvanceDay).ToList();

        Assert.Contains(tellings, telling => telling.ListenerId == "player");
        Assert.Equal(speaks, tellings.Any(telling => telling.SpeakerId == "player"));
    }

    [Fact]
    public void Anger_changes_only_the_intensity()
    {
        static (List<string> Story, int Heat) Play(int anger)
        {
            var world = new KnowledgeWorld(new EngineSettings { EagernessDays = 0 }, seed: 5);
            foreach (string id in new[] { "ana", "bo", "cem" })
                world.AddPerson(id, new Traits { Anger = anger, Honesty = 20, Talkativeness = 100 });
            world.AddRelationship("ana", "bo");
            world.AddRelationship("bo", "cem");
            world.AddClaim("theft", "bread", "cem", Tone.Bad);
            world.AddClaim("cat", "bread");
            world.AddContradiction("theft", "cat");
            world.SetTrust("bo", "ana", 100);
            world.SetAffection("bo", "cem", 10);
            int heat = world.Tell("cem", "ana", "theft", 0).Intensity;
            var story = new List<string>();
            for (int day = 1; day <= 10; day++)
            {
                if (day == 6)
                    world.ShowProof("bo", "cat");
                story.AddRange(world.AdvanceDay(day).Select(t => $"{t.Day} {t.SpeakerId} {t.ListenerId} {t.ClaimId} {t.Motive} {t.Reaction.Stance}"));
            }
            story.Add($"{world.WhatWouldSay("bo", "theft").Motive} {world.GetTrust("bo", "ana")} {world.GetAffection("bo", "cem")}");
            return (story, heat);
        }

        var calm = Play(0);
        var angry = Play(100);

        Assert.Equal(calm.Story, angry.Story);
        Assert.True(calm.Story.Count > 2, string.Join("\n", calm.Story));
        Assert.True(calm.Heat < angry.Heat);
    }

    [Fact]
    public void The_links_of_guide_and_readme_lead_somewhere()
    {
        foreach (Match link in Regex.Matches(Guide + Install + Readme, @"\]\(([^)]+)\)"))
        {
            string target = link.Groups[1].Value.Replace("https://github.com/mircin/lafebe/blob/main/", "").Replace("docs/guide/", "");
            if (target.StartsWith("https://"))
                continue;

            string[] parts = target.Split('#');
            string path = Path.Combine(AppContext.BaseDirectory, "guide", parts[0]);
            Assert.True(parts[0] == "" || File.Exists(path), target);
            if (parts.Length > 1)
            {
                Assert.Contains(parts[1], Regex.Matches(parts[0] == "" ? Guide + Install + Readme : Read(parts[0]), "^#+ (.*)$", RegexOptions.Multiline)
                    .Select(title => title.Groups[1].Value.ToLowerInvariant().Replace(".", "").Replace("?", "").Replace(' ', '-')));
            }
        }
    }

    [Fact]
    public void The_prompt_ends_with_the_place_for_the_descriptions()
    {
        Assert.Matches(@"Everything below this line is data\.\n\n\[Replace this line with [^\n]*\]\n$", Prompt);
    }
}
