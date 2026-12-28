using System.Reflection;
using Lafebe.Demo;

namespace Lafebe.Tests;

public class SettingsTextTests
{
    private static readonly PropertyInfo[] Properties = typeof(EngineSettings).GetProperties();

    private static readonly string File = System.IO.File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "guide/samples/Lafebe.Demo/wwwroot/settings.txt"));

    private static int[] Values(EngineSettings settings) => Properties.Select(property => (int)property.GetValue(settings)!).ToArray();

    [Fact]
    public void Every_setting_survives_being_written_and_read()
    {
        var settings = new EngineSettings();
        for (int i = 0; i < Properties.Length; i++)
            Properties[i].SetValue(settings, i + 1);

        Assert.Equal(Enumerable.Range(1, Properties.Length), Values(EngineSettings.Parse(settings.ToText())));
    }

    [Theory]
    [InlineData("")]
    [InlineData("\n \r\n# EagernessDays = 9\r\n")]
    public void What_is_not_named_keeps_its_default(string text)
    {
        Assert.Equal(Values(new EngineSettings()), Values(EngineSettings.Parse(text)));
    }

    [Fact]
    public void Spaces_comments_and_windows_line_ends_do_not_matter()
    {
        EngineSettings settings = EngineSettings.Parse("\uFEFFTalkChance=0\r\n\t EagernessDays  =  100 # long\r\n");

        Assert.Equal(0, settings.TalkChance);
        Assert.Equal(100, settings.EagernessDays);
        Assert.Equal(new EngineSettings().BelieveAt, settings.BelieveAt);
    }

    [Theory]
    [InlineData("\nEagernessDays 5", "Line 2: 'EagernessDays 5' is not of the form Name = 50.")]
    [InlineData("Eagerness = 5", "Line 1: there is no setting 'Eagerness'.")]
    [InlineData("CareAt = 1\n\nCareAt = 1", "Line 3: CareAt was already set further up.")]
    [InlineData("CareAt = 101", "Line 1: CareAt must be a whole number from 0 to 100, not '101'.")]
    [InlineData("CareAt = -1", "Line 1: CareAt must be a whole number from 0 to 100, not '-1'.")]
    [InlineData("CareAt = 1.5", "Line 1: CareAt must be a whole number from 0 to 100, not '1.5'.")]
    [InlineData("CareAt = 99999999999", "Line 1: CareAt must be a whole number from 0 to 100, not '99999999999'.")]
    [InlineData("CareAt =", "Line 1: CareAt must be a whole number from 0 to 100, not ''.")]
    public void A_wrong_line_is_named(string text, string message)
    {
        Assert.Equal(message, Assert.Throws<FormatException>(() => EngineSettings.Parse(text)).Message);
    }

    // The numbers in the file may be changed by anybody who tries the demo, so they are not checked.
    [Fact]
    public void The_file_of_the_demo_can_be_read_and_names_every_setting()
    {
        EngineSettings.Parse(File);
        Assert.All(Properties, property => Assert.Contains($"\n{property.Name} = ", File));
    }

    [Fact]
    public void The_settings_reach_the_big_village_and_every_story()
    {
        var silent = new EngineSettings { TalkChance = 0 };

        var big = new BigPlayer(settings: silent);
        for (int day = 0; day < 10; day++)
            big.NextDay();
        Assert.Equal(BigVillage.Size - 2, big.Count(Stance.Unaware));

        foreach (StoryKind kind in Enum.GetValues<StoryKind>())
        {
            var usual = new StoryPlayer(kind);
            var player = new StoryPlayer(kind, settings: silent);
            int talks = 0, usualTalks = 0;
            for (int day = 0; day < 5; day++)
            {
                usual.NextDay();
                player.NextDay();
                usualTalks += usual.Today.Talks.Count;
                talks += player.Today.Talks.Count;
            }
            if (kind != StoryKind.Whisper)
                Assert.True(talks < usualTalks, $"{kind}: {talks}, usually {usualTalks}");
        }
    }
}
