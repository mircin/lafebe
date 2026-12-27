using Lafebe.Demo;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
string[] mistakes = Wording.All.Select(words => words.MistakeInLines()).OfType<string>().Distinct().ToArray();
if (mistakes.Length == 0)
    builder.RootComponents.Add<App>("#app");
else
{
    builder.RootComponents.Add(typeof(BrokenLines), "#app", ParameterView.FromDictionary(
        new Dictionary<string, object?> { [nameof(BrokenLines.Mistakes)] = mistakes }));
}
await builder.Build().RunAsync();
