using Lafebe.Demo;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
using var site = new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) };
var (settings, mistakeInSettings) = await SettingsFile.Load(site);
string[] mistakes = Wording.All.Select(words => words.MistakeInLines()).Append(mistakeInSettings).OfType<string>().Distinct().ToArray();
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
