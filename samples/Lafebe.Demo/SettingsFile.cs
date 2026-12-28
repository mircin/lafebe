using Microsoft.AspNetCore.Components.WebAssembly.Http;

namespace Lafebe.Demo;

/// <summary>
/// The file with the settings of the engine. It lies beside the page and not inside the program, so whoever changes it
/// only has to reload the page.
/// </summary>
internal static class SettingsFile
{
    public const string Name = "settings.txt";

    /// <summary>The settings, or what is wrong with the file.</summary>
    public static async Task<(EngineSettings? Settings, string? Mistake)> Load(HttpClient site)
    {
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, Name);
            // Otherwise the browser could go on with the file as it was before the change.
            request.SetBrowserRequestCache(BrowserRequestCache.NoCache);
            using HttpResponseMessage response = await site.SendAsync(request);
            response.EnsureSuccessStatusCode();
            return (EngineSettings.Parse(await response.Content.ReadAsStringAsync()), null);
        }
        catch (Exception error) when (error is FormatException or HttpRequestException)
        {
            return (null, $"{Name}: {error.Message}");
        }
    }
}
