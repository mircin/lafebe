using Microsoft.AspNetCore.Components.WebAssembly.Http;

namespace Lafebe.Demo;

/// <summary>
/// The files with numbers. They lie beside the page and not inside the program, so whoever changes one only has to
/// reload the page.
/// </summary>
public static class EditableFile
{
    public const string Settings = "settings.txt", Traits = "traits.txt";

    /// <summary>What the file says, or what is wrong with it.</summary>
    public static async Task<(T? Content, string? Mistake)> Load<T>(HttpClient site, string name, Func<string, T> parse) where T : class
    {
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, name);
            // Otherwise the browser could go on with the file as it was before the change.
            request.SetBrowserRequestCache(BrowserRequestCache.NoCache);
            using HttpResponseMessage response = await site.SendAsync(request);
            response.EnsureSuccessStatusCode();
            return (parse(await response.Content.ReadAsStringAsync()), null);
        }
        catch (Exception error) when (error is FormatException or HttpRequestException)
        {
            return (null, $"{name}: {error.Message}");
        }
    }

    /// <summary>The traits by the id of the villager.</summary>
    /// <exception cref="FormatException">A line is wrong, or somebody does not live in the village.</exception>
    public static IReadOnlyDictionary<string, Traits> ReadTraits(string text)
    {
        TraitSheet sheet = TraitSheet.Parse(text);
        var traits = new Dictionary<string, Traits>();
        foreach (string name in sheet.Names)
        {
            string id = VillagerTags.IdOf(name) ?? throw Wrong(name, "diye bir köylü yok", "does not live in the village");
            if (!traits.TryAdd(id, sheet[name]))
                throw Wrong(name, "ikinci kez yazılmış", "is there twice");
        }
        return traits;

        FormatException Wrong(string name, string turkish, string english)
        {
            int line = Array.FindIndex(text.Split('\n'), one => one.TrimStart('\uFEFF').Split(':')[0].Trim() == name) + 1;
            return new FormatException($"Satır {line}: “{name}” {turkish}. / Line {line}: “{name}” {english}.");
        }
    }
}
