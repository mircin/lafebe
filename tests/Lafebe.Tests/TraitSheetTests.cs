using System.Reflection;
using Lafebe.Demo;
using Lafebe.Village;

namespace Lafebe.Tests;

public class TraitSheetTests
{
    private static readonly PropertyInfo[] Properties = typeof(Traits).GetProperties();

    private static string Look(Traits traits) => string.Join(" ", Properties.Select(property => $"{property.Name}={property.GetValue(traits)}"));

    private static Traits Greta(string text) => TraitSheet.Parse(text)["Greta"];

    [Fact]
    public void Every_trait_can_be_given_as_a_number()
    {
        var expected = new Traits();
        for (int i = 0; i < Properties.Length; i++)
            Properties[i].SetValue(expected, i);

        Assert.Equal(6, Properties.Length);
        Assert.Equal(Look(expected), Look(Greta("Greta: " + string.Join(", ", Properties.Select((property, i) => $"{property.Name} = {i}")))));
    }

    [Fact]
    public void Every_preset_is_a_type_from_the_start()
    {
        foreach (TraitPreset preset in Enum.GetValues<TraitPreset>())
            Assert.Equal(Look(Traits.From(preset)), Look(Greta($"Greta: {preset}")));
        Assert.Equal(Look(Traits.From(TraitPreset.Gossip, TraitPreset.Humble)), Look(Greta("Greta: Gossip, Humble")));
    }

    [Fact]
    public void A_type_can_be_added_or_changed_anywhere_in_the_text()
    {
        const string text = "Greta: Grump, Gossip\r\ntype Grump: Anger = 80, Pride = 70 # bad mood\r\ntype Gossip: Talkativeness = 99";

        Assert.Equal(Look(new Traits { Anger = 80, Pride = 70, Talkativeness = 99 }), Look(Greta(text)));
    }

    [Theory]
    [InlineData("Type Grump: Anger = 80")]
    [InlineData("type\tGrump: Anger = 80")]
    public void A_type_is_never_taken_for_a_person(string type)
    {
        TraitSheet sheet = TraitSheet.Parse(type + "\ntypewriter: Grump");

        Assert.Equal(new[] { "typewriter" }, sheet.Names);
        Assert.Equal(80, sheet["typewriter"].Anger);
    }

    [Theory]
    [InlineData("Greta: Proud, Pride = 50")]
    [InlineData("Greta: Pride = 50, Proud")]
    [InlineData("Greta:")]
    public void A_number_of_the_person_counts_more_than_a_type(string text) => Assert.Equal(Look(new Traits()), Look(Greta(text)));

    [Fact]
    public void Names_keep_their_order_and_may_have_spaces()
    {
        TraitSheet sheet = TraitSheet.Parse("\uFEFF# all\n\nTom the Tall : Calm\nAnna: Proud");

        Assert.Equal(new[] { "Tom the Tall", "Anna" }, sheet.Names);
        sheet["Anna"].Pride = 1;
        Assert.Equal(75, sheet["Anna"].Pride);
        Assert.Throws<KeyNotFoundException>(() => sheet["Finn"]);
    }

    [Theory]
    [InlineData("\nGreta Proud", "Line 2: 'Greta Proud' is not of the form Name: Gossip, Pride = 70.")]
    [InlineData(": Proud", "Line 1: ': Proud' is not of the form Name: Gossip, Pride = 70.")]
    [InlineData("Greta: Prud", "Line 1: there is no type 'Prud'.")]
    [InlineData("Greta: Proud,", "Line 1: there is no type ''.")]
    [InlineData("Greta: Prid = 5", "Line 1: there is no trait 'Prid'. The traits are Skepticism, Stubbornness, Anger, Honesty, Talkativeness, Pride.")]
    [InlineData("Greta: Pride = 101", "Line 1: Pride must be a whole number from 0 to 100, not '101'.")]
    [InlineData("Greta: Pride = 5, Pride = 5", "Line 1: Pride is there twice.")]
    [InlineData("Greta: Proud, Humble", "Line 1: Proud and Humble do not go together: both set Pride.")]
    [InlineData("Greta: Calm\nGreta: Calm", "Line 2: 'Greta' was already described further up.")]
    [InlineData("type Grump: Proud", "Line 1: a type is made of numbers such as Pride = 70, not of 'Proud'.")]
    [InlineData("type Grump:\ntype Grump:", "Line 2: the type 'Grump' was already described further up.")]
    [InlineData("type A, B: Pride = 5", "Line 1: the name of a type cannot contain a comma or an equals sign, as 'A, B' does.")]
    public void A_wrong_line_is_named(string text, string message)
    {
        Assert.Equal(message, Assert.Throws<FormatException>(() => TraitSheet.Parse(text)).Message);
    }

    // Whoever tries the demo may change what is in there, so only whether it can be read is checked.
    [Fact]
    public void The_file_of_the_demo_can_be_read()
    {
        EditableFile.ReadTraits(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "guide/samples/Lafebe.Demo/wwwroot/traits.txt")));
    }

    [Fact]
    public void Villagers_are_found_by_their_turkish_and_english_names()
    {
        var traits = EditableFile.ReadTraits("Rüstem: Pride = 1\nNazli: Pride = 2\nİdris: Pride = 3");

        Assert.Equal(new[] { VillageData.Idris, VillageData.Nazli, VillageData.Rustem }, traits.Keys.Order());
        Assert.Equal(1, traits[VillageData.Rustem].Pride);
        Assert.Contains("Line 2: “Greta” does not live", Assert.Throws<FormatException>(() => EditableFile.ReadTraits("Veli: Calm\nGreta: Calm")).Message);
        Assert.Contains("Line 2: “Rustem” is there twice", Assert.Throws<FormatException>(() => EditableFile.ReadTraits("Rüstem: Calm\nRustem: Calm")).Message);
    }
}
