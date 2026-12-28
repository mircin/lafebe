using System.Globalization;
using System.Reflection;
using System.Text.RegularExpressions;

namespace Lafebe.Tests;

public class StatSheetTests
{
    private const string Rules = """
        # An example
        Stubbornness = willpower 1..20
        Anger = patience 1..20 reversed   # impatient people are angry
        Honesty = karma -100..100
        class Thief: Dishonest, Quiet
        class Priest, Night Watchman: Honest, Pride = 30
        job Judge: Grump
        type Grump: Pride = 80, Talkativeness = 10
        """;

    private static string Look(Traits traits) =>
        string.Join(" ", typeof(Traits).GetProperties().Select(property => $"{property.Name}={property.GetValue(traits)}"));

    private static Traits Of(string rules, int willpower = 1, int patience = 20, int karma = 0, string @class = "none", string job = "none") =>
        StatSheet.Parse(rules).TraitsOf(new Dictionary<string, int> { ["willpower"] = willpower, ["patience"] = patience, ["karma"] = karma, ["strength"] = 7 },
            new Dictionary<string, string> { ["class"] = @class, ["job"] = job, ["guild"] = "none" });

    [Theory]
    [InlineData(1, 20, -100, 0, 0, 0)]
    [InlineData(20, 1, 100, 100, 100, 100)]
    [InlineData(10, 3, 0, 47, 89, 50)]
    public void Traits_come_from_stats_in_their_own_range(int willpower, int patience, int karma, int stubbornness, int anger, int honesty)
    {
        Assert.Equal(Look(new Traits { Stubbornness = stubbornness, Anger = anger, Honesty = honesty }), Look(Of(Rules, willpower, patience, karma)));
        Assert.Equal(StatConverter.ToPercent(patience, 1, 20, inverted: true), anger);
    }

    [Fact]
    public void Groups_give_types_and_numbers_but_a_stat_counts_more()
    {
        // Karma decides about the honesty, also of a thief.
        Assert.Equal(Look(new Traits { Stubbornness = 0, Anger = 0, Honesty = 50, Talkativeness = 25 }), Look(Of(Rules, @class: "Thief")));
        Assert.Equal(25, Of("class Thief: Dishonest", @class: "Thief").Honesty);
        Assert.Equal(30, Of(Rules, @class: "Night Watchman").Pride);
        Assert.Equal(30, Of(Rules, @class: "Priest").Pride);
        Assert.Equal(30, Of(Rules, @class: "priest").Pride);
        Assert.Equal(30, Of("Class  night   watchman : Pride = 30", @class: "Night Watchman").Pride);
        Assert.Equal(50, Of(Rules, @class: "Knight").Pride);
    }

    [Theory]
    [InlineData("class Priest: Pride = 30\njob Judge: Pride = 80", 80)]
    [InlineData("job Judge: Pride = 80\nclass Priest: Pride = 30", 30)]
    public void Of_two_groups_the_one_further_down_counts_more(string rules, int pride)
    {
        Assert.Equal(pride, Of(rules, @class: "Priest", job: "Judge").Pride);
    }

    [Fact]
    public void Capital_letters_do_not_matter_in_any_language()
    {
        CultureInfo before = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = new CultureInfo("tr-TR");
        try
        {
            StatSheet sheet = StatSheet.Parse("Pride = Wit 0..10\nAnger = wit 0..10\nCLASS THIEF: Quiet\nclass Monk: Calm");

            Assert.Equal(new[] { "Wit" }, sheet.Stats);
            Assert.Equal(new[] { "CLASS" }, sheet.Groups);
            Assert.Equal(Look(new Traits { Pride = 20, Anger = 20, Talkativeness = 25 }),
                Look(sheet.TraitsOf(new Dictionary<string, int> { ["WIT"] = 2 }, new Dictionary<string, string> { ["class"] = "thief" })));
        }
        finally
        {
            CultureInfo.CurrentCulture = before;
        }
    }

    [Fact]
    public void One_stat_can_decide_about_several_traits_and_have_spaces_in_its_name()
    {
        StatSheet sheet = StatSheet.Parse("\uFEFFPride = iron will 0..10\r\nSkepticism=iron will 0 .. 10 reversed\r\n");

        Assert.Equal(new[] { "iron will" }, sheet.Stats);
        Assert.Empty(sheet.Groups);
        Assert.Equal(Look(new Traits { Pride = 20, Skepticism = 80 }), Look(sheet.TraitsOf(new Dictionary<string, int> { ["iron will"] = 2 })));
    }

    [Fact]
    public void What_the_rules_need_can_be_asked_for()
    {
        StatSheet sheet = StatSheet.Parse(Rules);

        Assert.Equal(new[] { "willpower", "patience", "karma" }, sheet.Stats);
        Assert.Equal(new[] { "class", "job" }, sheet.Groups);
        Assert.Equal(new[] { "Thief", "Priest", "Night Watchman" }, sheet.ValuesOf("class"));
        Assert.Equal(new[] { "Judge" }, sheet.ValuesOf("Job"));
        Assert.Throws<KeyNotFoundException>(() => sheet.ValuesOf("guild"));
        Assert.Equal(Look(new Traits()), Look(StatSheet.Parse("").TraitsOf(new Dictionary<string, int>())));
    }

    [Fact]
    public void Something_missing_or_out_of_range_is_not_passed_over()
    {
        StatSheet stats = StatSheet.Parse("Pride = fame 0..10"), groups = StatSheet.Parse("class Thief: Quiet");
        var none = new Dictionary<string, int>();

        Assert.StartsWith("The rules need the stat 'fame', because of line 1.", Assert.Throws<ArgumentException>(() => stats.TraitsOf(none)).Message);
        Assert.StartsWith("The rules need to know the 'class' of the character, because of line 1.", Assert.Throws<ArgumentException>(() => groups.TraitsOf(none)).Message);
        Assert.StartsWith("The stat 'fame' must be between 0 and 10, as the rules say.",
            Assert.Throws<ArgumentOutOfRangeException>(() => stats.TraitsOf(new Dictionary<string, int> { ["fame"] = 11 })).Message);
    }

    [Theory]
    [InlineData("\nPride", "Line 2: 'Pride' is not of the form ")]
    [InlineData("Pride = fame", "Line 1: 'Pride = fame' is not of the form ")]
    [InlineData("Pride = 0..10", "Line 1: 'Pride = 0..10' is not of the form ")]
    [InlineData("Pride = fame 0..10 inverted", "Line 1: 'Pride = fame 0..10 inverted' is not of the form ")]
    [InlineData("Pride = fame 0..1.5", "Line 1: 'Pride = fame 0..1.5' is not of the form ")]
    [InlineData("Pride = fame 0-10", "Line 1: 'Pride = fame 0-10' is not of the form ")]
    [InlineData("Prid = fame 0..10", "Line 1: there is no trait 'Prid'. The traits are ")]
    [InlineData("Pride = fame 0..10\nPride = charm 0..10", "Line 2: Pride already comes from a stat further up.")]
    [InlineData("Pride = fame 10..0", "Line 1: the lower number comes first. If a high fame means little Pride, write 'reversed' at the end.")]
    [InlineData("Pride = fame 0..99999999999", "Line 1: a number in 'Pride = fame 0..99999999999' is too large.")]
    [InlineData("Anger = x 1..5, Pride = y 1..5", "Line 1: 'Anger = x 1..5, Pride = y 1..5' has more than one range.")]
    [InlineData("Anger = x 1..5 to 1..20", "Line 1: 'Anger = x 1..5 to 1..20' has more than one range.")]
    [InlineData("class Thief; Monk: Quiet", "Line 1: put commas between several values, not a semicolon as in 'Thief; Monk'.")]
    [InlineData("class Thief: Quiet\nClass thief: Calm", "Line 2: 'Class thief' was already described further up.")]
    [InlineData("Thief: Quiet", "Line 1: 'Thief: Quiet' is not of the form ")]
    [InlineData("class Thief:", "Line 1: 'class Thief:' is not of the form ")]
    [InlineData("class = Thief: Quiet", "Line 1: 'class = Thief: Quiet' is not of the form ")]
    [InlineData("class Thief: Quit", "Line 1: there is no type 'Quit'.")]
    [InlineData("class Thief: Proud, Humble", "Line 1: Proud and Humble do not go together: both set Pride.")]
    [InlineData("class Thief,: Quiet", "Line 1: there is nothing between two commas behind 'class'.")]
    [InlineData("class Thief: Quiet\nclass Monk, Thief: Calm", "Line 2: 'class Thief' was already described further up.")]
    public void A_wrong_line_is_named(string text, string message)
    {
        Assert.StartsWith(message, Assert.Throws<FormatException>(() => StatSheet.Parse(text)).Message);
    }

    // What the guide shows has to work as the guide says.
    [Fact]
    public void The_rules_in_the_guide_can_be_read()
    {
        string guide = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "guide", "integration.md")).Replace("\r\n", "\n");
        string rules = Regex.Matches(guide, "```ini\n(.*?)```", RegexOptions.Singleline).Select(match => match.Groups[1].Value).Single(text => text.Contains(".."));

        Traits thief = StatSheet.Parse(rules).TraitsOf(new Dictionary<string, int> { ["willpower"] = 14, ["patience"] = 3, ["karma"] = -60 },
            new Dictionary<string, string> { ["class"] = "Thief", ["faction"] = "Free Folk" });

        Assert.Equal(Look(new Traits { Stubbornness = 68, Anger = 89, Honesty = 20, Talkativeness = 25, Skepticism = 75 }), Look(thief));
    }
}
