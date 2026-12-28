using Lafebe.Village;
using Microsoft.AspNetCore.Components.WebAssembly.Http;

namespace Lafebe.Demo;

/// <summary>What a file says about the relationships of the villagers, for <see cref="VillageData.SetRelationships"/>.</summary>
public sealed record VillageRelationships(IReadOnlyList<(string FirstId, string SecondId)> Talks, IReadOnlyList<VillageFeeling> Feelings,
    IReadOnlyDictionary<(string PersonId, string Topic), int> Importance);

/// <summary>
/// The files with numbers. They lie beside the page and not inside the program, so whoever changes one only has to
/// reload the page.
/// </summary>
public static class EditableFile
{
    public const string Settings = "settings.txt", Traits = "traits.txt", Relationships = "relationships.txt";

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
            return Mistake(line, name, turkish, english);
        }
    }

    private static FormatException Mistake(int line, string name, string turkish, string english) =>
        new($"Satır {line}: “{name}” {turkish}. / Line {line}: “{name}” {english}.");

    /// <summary>Who talks to whom, what they feel and what matters to them, all with the ids of the village.</summary>
    /// <exception cref="FormatException">A line is wrong, or speaks of somebody or something that is not in the stories.</exception>
    public static VillageRelationships ReadRelationships(string text)
    {
        RelationshipSheet sheet = RelationshipSheet.Parse(text);
        string IdOf(int line, string name) =>
            VillagerTags.IdOf(name) ?? throw Mistake(line, name, "diye bir köylü yok", "does not live in the village");
        // The engine sees two people in "Rüstem" and "Rustem".
        FormatException Twice(int line, string name) => Mistake(line, name, "ikinci kez yazılmış", "is there twice");

        var talks = new List<(string FirstId, string SecondId)>();
        foreach (SheetTie tie in sheet.Talks)
        {
            var talk = (IdOf(tie.Line, tie.First), IdOf(tie.Line, tie.Second));
            if (talks.Contains(talk) || talks.Contains((talk.Item2, talk.Item1)) || talk.Item1 == talk.Item2)
                throw Twice(tie.Line, $"{tie.First} <-> {tie.Second}");
            talks.Add(talk);
        }
        var feelings = new List<VillageFeeling>();
        foreach (SheetFeeling read in sheet.Feelings)
        {
            var feeling = new VillageFeeling(IdOf(read.Line, read.From), IdOf(read.Line, read.To), read.Trust, read.Affection);
            if (feeling.FromId == feeling.ToId || feelings.Any(one => one.FromId == feeling.FromId && one.ToId == feeling.ToId))
                throw Twice(read.Line, $"{read.From} -> {read.To}");
            feelings.Add(feeling);
        }
        var importance = new Dictionary<(string PersonId, string Topic), int>();
        foreach (SheetImportance read in sheet.Importance)
        {
            if (read.Topic is not (BreadStory.Topic or SecretStory.Topic))
                throw Mistake(read.Line, read.Topic, $"diye bir konu yok, {BreadStory.Topic} ya da {SecretStory.Topic} yaz", $"is no topic, write {BreadStory.Topic} or {SecretStory.Topic}");
            if (!importance.TryAdd((IdOf(read.Line, read.Person), read.Topic), read.Importance))
                throw Twice(read.Line, read.Person);
        }
        return new VillageRelationships(talks, feelings, importance);
    }
}
