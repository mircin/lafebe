using Lafebe.Demo;
using Lafebe.Village;

namespace Lafebe.Tests;

public class RelationshipSheetTests
{
    private static KnowledgeWorld World(string text)
    {
        var world = new KnowledgeWorld(new EngineSettings { TalkChance = 100 });
        foreach (string id in new[] { "greta", "tom", "finn" })
            world.AddPerson(id, new Traits { Talkativeness = 100 });
        RelationshipSheet.Parse(text).ApplyTo(world);
        return world;
    }

    private static (int Trust, int Affection) Feeling(KnowledgeWorld world, string from, string to) =>
        (world.GetTrust(from, to), world.GetAffection(from, to));

    [Fact]
    public void Two_people_who_talk_can_feel_differently()
    {
        KnowledgeWorld world = World("greta <-> tom: Trust = 60/90, Affection = 20");

        Assert.Equal((60, 20), Feeling(world, "greta", "tom"));
        Assert.Equal((90, 20), Feeling(world, "tom", "greta"));
    }

    [Fact]
    public void Only_a_line_for_both_makes_them_talk()
    {
        KnowledgeWorld world = World("greta <-> tom\ngreta -> finn: Friend");
        world.AddClaim("news", "news");
        world.Tell("finn", "greta", "news", 0);

        var listeners = Enumerable.Range(1, 5).SelectMany(day => world.AdvanceDay(day)).Select(telling => telling.ListenerId).ToHashSet();

        Assert.Equal(new[] { "tom" }, listeners);
        Assert.Equal((70, 70), Feeling(world, "greta", "finn"));
        Assert.Equal((50, 50), Feeling(world, "finn", "greta"));
    }

    [Fact]
    public void Every_preset_is_a_type_from_the_start()
    {
        foreach (AttitudePreset preset in Enum.GetValues<AttitudePreset>())
        {
            var expected = World("");
            expected.SetAttitude("greta", "tom", preset);
            Assert.Equal(Feeling(expected, "greta", "tom"), Feeling(World($"greta -> tom: {preset}"), "greta", "tom"));
        }
    }

    [Theory]
    [InlineData("greta -> tom: Trust = 5\ngreta <-> tom: Friend")]
    [InlineData("greta <-> tom: Friend\ngreta -> tom: Trust = 5")]
    public void What_one_of_them_feels_counts_more_than_the_line_for_both(string text)
    {
        KnowledgeWorld world = World(text);

        Assert.Equal((5, 70), Feeling(world, "greta", "tom"));
        Assert.Equal((70, 70), Feeling(world, "tom", "greta"));
    }

    [Fact]
    public void Types_of_your_own_and_topics_can_be_used()
    {
        RelationshipSheet sheet = RelationshipSheet.Parse("\uFEFFGreta the Old -> Tom: Grudge, Trust = 1 # old story\r\ntype Grudge: Trust = 20, Affection = 5\r\nTom: horse = 80, inn = 0\r\n");

        SheetFeeling feeling = Assert.Single(sheet.Feelings);
        Assert.Equal((1, "Greta the Old", "Tom", 1, 5), (feeling.Line, feeling.From, feeling.To, feeling.Trust, feeling.Affection));
        Assert.Equal(new[] { (3, "Tom", "horse", 80), (3, "Tom", "inn", 0) },
            sheet.Importance.Select(one => (one.Line, one.Person, one.Topic, one.Importance)));
        Assert.Empty(sheet.Talks);
    }

    [Theory]
    [InlineData("\nGreta", "Line 2: 'Greta' is not of the form ")]
    [InlineData("Greta -> Tom", "Line 1: 'Greta -> Tom' is not of the form ")]
    [InlineData("Greta <-> : Friend", "Line 1: 'Greta <-> : Friend' is not of the form ")]
    [InlineData("Greta -> Tom -> Finn: Friend", "Line 1: 'Greta -> Tom -> Finn: Friend' is not of the form ")]
    [InlineData("Greta <--> Tom", "Line 1: 'Greta <--> Tom' is not of the form ")]
    [InlineData("Greta --> Tom: Friend", "Line 1: 'Greta --> Tom: Friend' is not of the form ")]
    [InlineData("Greta <- Tom: horse = 5", "Line 1: 'Greta <- Tom: horse = 5' is not of the form ")]
    [InlineData("Greta -> Tom <-> Finn", "Line 1: 'Greta -> Tom <-> Finn' is not of the form ")]
    [InlineData("Greta: trust = 60", "Line 1: Trust needs two people, such as Greta -> Tom: Trust = 70.")]
    [InlineData("Greta <-> Greta", "Line 1: 'Greta' cannot have a relationship with themselves.")]
    [InlineData("Greta <-> Tom\nTom <-> Greta", "Line 2: 'Tom' and 'Greta' were already connected further up.")]
    [InlineData("Greta -> Tom: Friend\nGreta -> Tom: Enemy", "Line 2: what 'Greta' feels for 'Tom' was already described further up.")]
    [InlineData("Greta <-> Tom: Trust = 1/2/3", "Line 1: 'Trust = 1/2/3' has more than two numbers.")]
    [InlineData("Greta <-> Tom: Trust = 1/", "Line 1: Trust must be a whole number from 0 to 100, not ''.")]
    [InlineData("Greta -> Tom: Trust = 1/2", "Line 1: Trust must be a whole number from 0 to 100, not '1/2'.")]
    [InlineData("Greta -> Tom: Love = 1", "Line 1: there is no feeling 'Love'. The feelings are Affection, Trust.")]
    [InlineData("Greta -> Tom: Frend", "Line 1: there is no type 'Frend'.")]
    [InlineData("Greta - Tom: Trust = 60", "Line 1: Trust needs two people, such as Greta -> Tom: Trust = 70.")]
    [InlineData("Greta: Friend", "Line 1: 'Friend' is not of the form topic = 70.")]
    [InlineData("Greta: horse = 1\nGreta: horse = 1", "Line 2: how much 'horse' matters to 'Greta' was already described.")]
    [InlineData("Greta: horse = 101", "Line 1: horse must be a whole number from 0 to 100, not '101'.")]
    public void A_wrong_line_is_named(string text, string message)
    {
        Assert.StartsWith(message, Assert.Throws<FormatException>(() => RelationshipSheet.Parse(text)).Message);
    }

    [Fact]
    public void A_world_that_does_not_know_somebody_stays_as_it_was()
    {
        var world = World("");
        string before = world.Save();

        var error = Assert.Throws<ArgumentException>(() => RelationshipSheet.Parse("greta <-> tom: Friend\nAnna-Lena -> tom: Friend").ApplyTo(world));

        Assert.StartsWith("Line 2: nobody in the world has the id 'Anna-Lena'.", error.Message);
        Assert.Equal(before, world.Save());
    }

    // Whoever tries the demo may change what is in there, so only whether it can be read is checked.
    [Fact]
    public void The_file_of_the_demo_can_be_read()
    {
        EditableFile.ReadRelationships(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "guide/samples/Lafebe.Demo/wwwroot/relationships.txt")));
    }

    [Fact]
    public void The_demo_knows_its_villagers_and_topics()
    {
        VillageRelationships read = EditableFile.ReadRelationships("Rüstem <-> Nazlı: Trust = 1/2\nIdris: bread = 3");

        Assert.Equal((VillageData.Rustem, VillageData.Nazli), Assert.Single(read.Talks));
        Assert.Equal(new int?[] { 1, 2 }, read.Feelings.Select(one => one.Trust));
        Assert.Equal(3, read.Importance[(VillageData.Idris, BreadStory.Topic)]);
    }

    [Theory]
    [InlineData("\nGreta <-> Veli", "Line 2: “Greta” does not live in the village.")]
    [InlineData("Veli: horse = 5", "Line 1: “horse” is no topic, write bread or inn.")]
    [InlineData("Rüstem <-> Veli\nVeli <-> Rustem", "Line 2: “Veli <-> Rustem” is there twice.")]
    [InlineData("Rüstem -> Veli: Friend\nRustem -> Veli: Friend", "Line 2: “Rustem -> Veli” is there twice.")]
    [InlineData("Rüstem: inn = 5\nRustem: inn = 5", "Line 2: “Rustem” is there twice.")]
    public void The_demo_names_a_wrong_line_too(string text, string message)
    {
        Assert.EndsWith(message, Assert.Throws<FormatException>(() => EditableFile.ReadRelationships(text)).Message);
    }
}
