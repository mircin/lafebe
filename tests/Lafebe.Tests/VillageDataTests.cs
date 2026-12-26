using Lafebe.Village;

namespace Lafebe.Tests;

/// <summary>The village in code is the one in docs/dev/Koy.md, and the stories hand those numbers to the engine.</summary>
public class VillageDataTests
{
    private static readonly string[] Lines = File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "Koy.md"));

    // Reading the document
    private static List<string[]> Table(string header)
    {
        int start = Array.IndexOf(Lines, header);
        Assert.True(start >= 0, $"Koy.md has no table '{header}'.");
        return Lines.Skip(start + 2).TakeWhile(line => line.StartsWith('|'))
            .Select(line => line.Trim('|').Split('|').Select(cell => cell.Trim()).ToArray()).ToList();
    }

    /// <summary>A line such as "Başlangıç inançları: Zeynep 95, İdris 80." below the given title.</summary>
    private static Dictionary<string, int> Scores(string title, string start)
    {
        string line = Lines.SkipWhile(line => line != title).First(line => line.StartsWith(start));
        return line[(line.IndexOf(':') + 1)..].TrimEnd('.').Split(',').Select(entry => entry.Trim().Split(' '))
            .ToDictionary(entry => Id(entry[0]), entry => int.Parse(entry[1]));
    }

    /// <summary>The code spells the names without Turkish letters.</summary>
    private static string Spelled(string name) => name
        .Replace('İ', 'I').Replace('ı', 'i').Replace('ü', 'u').Replace('ş', 's').Replace('ö', 'o').Replace('ç', 'c').Replace('ğ', 'g');

    private static string Id(string name) => Spelled(name).ToLowerInvariant();

    private const string Slander = "## Hikâye 1: iftira";
    private const string Secret = "## Hikâye 2: sır";

    private static Dictionary<string, int> Listed(Func<Villager, int?> score) => VillageData.People
        .Where(person => score(person) != null).ToDictionary(person => person.Id, person => score(person)!.Value);

    // Koy.md, story 1, step 4: Rustem sees the thief at the end of day 5.
    [Fact]
    public void Rustem_sees_the_proof_on_the_day_the_document_says()
    {
        Assert.Equal(5, SlanderStory.ProofDay);
    }

    [Fact]
    public void People_have_the_traits_in_the_document()
    {
        var expected = Table("| Kişi | Kim? | Şüphecilik | İnatçılık | Öfke | Boşboğazlık | Gurur | Dürüstlük |")
            .Select(row => string.Join(" ", new[] { Id(row[0]), Spelled(row[0]) }.Concat(row.Skip(2))));
        var actual = VillageData.People.Select(p =>
            $"{p.Id} {p.Name} {p.Skepticism} {p.Stubbornness} {p.Anger} {p.Talkativeness} {p.Pride} {p.Honesty}");

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void People_talk_to_and_trust_those_in_the_document()
    {
        var expected = Table("| A | B | A→B | B→A |").Select(row => $"{Id(row[0])} {Id(row[1])} {row[2]} {row[3]}");
        var actual = VillageData.Ties.Select(tie =>
            $"{tie.FirstId} {tie.SecondId} {tie.FirstTrustsSecond} {tie.SecondTrustsFirst}");

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void People_start_with_the_beliefs_affections_and_importances_in_the_document()
    {
        Assert.Equal(Scores(Slander, "Başlangıç inançları"), Listed(person => person.BeliefInHalil));
        Assert.Equal(Scores(Slander, "Halil'e sevgi"), Listed(person => person.AffectionForHalil));
        Assert.Equal(Scores(Slander, "Konunun önemi"), Listed(person => person.TheftImportance));
        Assert.Equal(Scores(Secret, "Konunun önemi"), Listed(person => person.InnImportance));
        Assert.Contains(Lines, line => line.StartsWith($"Sırrın inandırıcılığı: {SecretStory.Believability}."));
        // Nazli trusts the stranger 50 and has skepticism 20; at 60 this leaves 47, at 0 it would leave 42.
        Assert.Equal(47, new SecretStory().World.GetBelief(VillageData.Nazli, SecretStory.AsiyeLeaves).Strength);
    }

    // From the data into the engine
    [Fact]
    public void The_slander_story_starts_with_the_village_data()
    {
        var world = new SlanderStory().World;

        foreach (Villager person in VillageData.People)
        {
            Belief honest = world.GetBelief(person.Id, SlanderStory.HalilIsHonest);
            Assert.Equal(person.Id == VillageData.Halil, honest.SawProof);
            // Nazli already heard the player.
            if (person.BeliefInHalil is int strength && person.Id != VillageData.Nazli)
                Assert.Equal(strength, honest.Strength);
            if (person.AffectionForHalil is int affection)
                Assert.Equal(affection, world.GetAffection(person.Id, VillageData.Halil));
            Assert.Equal(person.Id == VillageData.Duran, world.GetBelief(person.Id, SlanderStory.DuranSteals).SawProof);
        }
        foreach (VillageTie tie in VillageData.Ties)
        {
            // Hearing the player made Nazli lose no trust in a neighbour.
            Assert.Equal(tie.FirstTrustsSecond, world.GetTrust(tie.FirstId, tie.SecondId));
            Assert.Equal(tie.SecondTrustsFirst, world.GetTrust(tie.SecondId, tie.FirstId));
        }
        Hearing heard = Assert.Single(world.GetBelief(VillageData.Nazli, SlanderStory.HalilSteals).Hearings);
        Assert.Equal(VillageData.Player, heard.FromId);
    }

    [Fact]
    public void Only_Asiye_Hatice_and_Nazli_know_the_secret_at_the_start()
    {
        var world = new SecretStory().World;

        foreach (Villager person in VillageData.People)
        {
            Belief secret = world.GetBelief(person.Id, SecretStory.AsiyeLeaves);
            string? teller = person.Id == VillageData.Hatice ? VillageData.Asiye
                : person.Id == VillageData.Nazli ? VillageData.Player : null;
            Assert.Equal(teller, secret.Hearings.SingleOrDefault()?.FromId);
            Assert.Equal(person.Id == VillageData.Asiye, secret.SawProof);
            if (teller == null && person.Id != VillageData.Asiye)
                Assert.Equal(Stance.Unaware, secret.Stance);
        }
    }

    [Fact]
    public void Both_stories_give_people_their_own_anger_and_importance()
    {
        foreach (Villager person in VillageData.People)
        {
            Assert.Equal(Intensity(person.Anger, person.TheftImportance),
                new SlanderStory().World.Tell(VillageData.Player, person.Id, SlanderStory.HalilSteals, 0).Intensity);
            Assert.Equal(Intensity(person.Anger, person.InnImportance),
                new SecretStory().World.Tell(VillageData.Player, person.Id, SecretStory.AsiyeLeaves, 0).Intensity);
        }
    }

    /// <summary>How strongly someone with these numbers reacts in a world of their own.</summary>
    private static int Intensity(int anger, int importance)
    {
        var world = new KnowledgeWorld();
        world.AddPerson("a", new Traits { Anger = anger });
        world.AddPerson("b");
        world.AddClaim("c", "t");
        world.SetImportance("a", "t", importance);
        return world.Tell("b", "a", "c", 0).Intensity;
    }

    [Theory]
    [InlineData(VillageData.Zeynep, "You are skeptical, very stubborn, very hot-tempered, proud and honest.")]
    [InlineData(VillageData.Rustem, "You are easily convinced, stubborn, hot-tempered, talkative, very proud and dishonest.")]
    [InlineData(VillageData.Hatice, "You are skeptical, very calm, humble and very honest.")]
    public void People_have_their_own_personality_in_the_story(string person, string personality)
    {
        Assert.Contains(personality, new SlanderStory().World.DescribeCharacter(person));
    }

    [Fact]
    public void Everybody_can_be_described_on_every_day()
    {
        foreach (VillageStory story in new VillageStory[] { new SlanderStory(), new SecretStory() })
        {
            for (int day = 0; day <= VillageStory.Length; day++)
            {
                foreach (Villager person in VillageData.People)
                    Assert.StartsWith($"You are {person.Name}. {person.Description}", story.World.DescribeCharacter(person.Id));
                story.AdvanceDay();
            }
        }
    }
}
