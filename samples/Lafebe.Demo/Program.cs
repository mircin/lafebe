using Lafebe.Demo;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

foreach (Wording words in Wording.All)
    words.CheckLines();

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
await builder.Build().RunAsync();
