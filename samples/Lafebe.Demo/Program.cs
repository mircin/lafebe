using Lafebe;
using Lafebe.Demo;
using Lafebe.Village;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
using var site = new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) };
var (settings, mistakeInSettings) = await EditableFile.Load(site, EditableFile.Settings, EngineSettings.Parse);
var (traits, mistakeInTraits) = await EditableFile.Load(site, EditableFile.Traits, EditableFile.ReadTraits);
// Before the sentences are handed out, because the temper decides who says which.
if (traits != null)
    VillageData.SetTraits(traits);
var (relationships, mistakeInRelationships) = await EditableFile.Load(site, EditableFile.Relationships, EditableFile.ReadRelationships);
if (relationships != null)
    VillageData.SetRelationships(relationships.Talks, relationships.Feelings, relationships.Importance);
string[] mistakes = Wording.All.Select(words => words.MistakeInLines()).Append(mistakeInSettings).Append(mistakeInTraits).Append(mistakeInRelationships).OfType<string>().Distinct().ToArray();
if (mistakes.Length == 0)
{
    builder.RootComponents.Add(typeof(App), "#app", ParameterView.FromDictionary(
        new Dictionary<string, object?> { [nameof(App.Settings)] = settings }));
}
else
{
    builder.RootComponents.Add(typeof(BrokenLines), "#app", ParameterView.FromDictionary(
        new Dictionary<string, object?> { [nameof(BrokenLines.Mistakes)] = mistakes }));
}
await builder.Build().RunAsync();
