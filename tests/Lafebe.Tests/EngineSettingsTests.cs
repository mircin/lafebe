using System.Reflection;

namespace Lafebe.Tests;

public class EngineSettingsTests
{
    public static TheoryData<string> SettingNames()
    {
        var names = new TheoryData<string>();
        foreach (PropertyInfo property in typeof(EngineSettings).GetProperties())
            names.Add(property.Name);
        return names;
    }

    [Theory]
    [MemberData(nameof(SettingNames))]
    public void Every_setting_accepts_only_0_to_100(string name)
    {
        PropertyInfo property = typeof(EngineSettings).GetProperty(name)!;
        var settings = new EngineSettings();

        foreach (int valid in new[] { 0, 100 })
        {
            property.SetValue(settings, valid);
            Assert.Equal(valid, property.GetValue(settings));
        }
        foreach (int invalid in new[] { -1, 101 })
        {
            var error = Assert.Throws<TargetInvocationException>(() => property.SetValue(settings, invalid));
            Assert.IsType<ArgumentOutOfRangeException>(error.InnerException);
        }
    }

    [Theory]
    [InlineData(0)]
    [InlineData(100)]
    public void Beliefs_stay_between_0_and_100_with_the_most_extreme_settings(int effect)
    {
        foreach (int affection in new[] { 0, 100 })
        foreach (int oldBelief in new[] { 0, 10, 90 })
        {
            var world = new KnowledgeWorld(new EngineSettings
            {
                AffectionEffect = effect,
                SkepticismEffect = effect,
                StubbornnessEffect = effect,
                MaxWearPerHearing = 100
            });
            world.AddPerson("baker");
            world.AddPerson("listener", new Traits { Skepticism = 10, Stubbornness = 10 });
            world.AddClaim("stole", "theft", "baker", Tone.Bad);
            world.AddClaim("innocent", "theft", "baker", Tone.Good);
            world.AddContradiction("stole", "innocent");
            world.SetAffection("listener", "baker", affection);
            world.SetBelief("listener", "innocent", oldBelief);

            foreach (string teller in new[] { "ali", "veli", "ayse" })
            {
                world.AddPerson(teller);
                world.SetTrust("listener", teller, 100);
                world.Tell(teller, "listener", "stole", 1);
                Assert.InRange(world.GetBelief("listener", "stole").Strength, 0, 100);
                Assert.InRange(world.GetBelief("listener", "innocent").Strength, 0, 100);
            }
        }
    }
}
