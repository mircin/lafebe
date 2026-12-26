using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace Lafebe.Tests;

/// <summary>
/// The folder src/Lafebe is also a Unity package. Unity itself does not run here; these tests keep the files complete
/// that Unity needs.
/// </summary>
public class PackageTests
{
    private static readonly string Folder = Path.Combine(AppContext.BaseDirectory, "package");
    private static readonly string[] Files = Directory.GetFiles(Folder).Select(file => Path.GetFileName(file)!).ToArray();

    private static string Read(string file) => File.ReadAllText(Path.Combine(Folder, file)).Replace("\r\n", "\n");

    private static JsonElement Json(string file) => JsonDocument.Parse(Read(file)).RootElement;

    // Without one, Unity ignores the file, because it cannot write to an installed package.
    [Fact]
    public void Every_file_has_a_meta_file_and_no_meta_file_is_left_over()
    {
        string[] assets = Files.Where(file => !file.EndsWith(".meta")).ToArray();

        Assert.Contains("KnowledgeWorld.cs", assets);
        Assert.Equal(assets.Select(file => file + ".meta").Order(), Files.Where(file => file.EndsWith(".meta")).Order());
    }

    [Fact]
    public void Every_meta_file_has_an_id_of_its_own()
    {
        string[] ids = Files.Where(file => file.EndsWith(".meta"))
            .Select(file => Regex.Match(Read(file), "^fileFormatVersion: 2\nguid: ([0-9a-f]{32})\n[A-Za-z]+Importer:\n").Groups[1].Value).ToArray();

        Assert.DoesNotContain("", ids);
        Assert.Equal(ids.Length, ids.Distinct().Count());
    }

    [Fact]
    public void Unity_and_NuGet_get_the_same_version_and_description()
    {
        JsonElement unity = Json("package.json");
        XElement nuget = XDocument.Parse(Read("Lafebe.csproj")).Root!;

        Assert.Equal("com.mircin.lafebe", unity.GetProperty("name").GetString());
        Assert.Equal(nuget.Descendants("Version").Single().Value, unity.GetProperty("version").GetString());
        Assert.Equal(nuget.Descendants("Description").Single().Value, unity.GetProperty("description").GetString());
        Assert.Equal(nuget.Descendants("PackageLicenseExpression").Single().Value, unity.GetProperty("license").GetString());
    }

    [Fact]
    public void Unity_compiles_with_the_same_rules()
    {
        JsonElement assembly = Json("Lafebe.asmdef");

        Assert.Equal("Lafebe", assembly.GetProperty("name").GetString());
        Assert.True(assembly.GetProperty("noEngineReferences").GetBoolean());
        Assert.Equal("-nullable:enable", Read("csc.rsp").Trim());
    }

    [Fact]
    public void The_package_carries_the_license()
    {
        Assert.Equal(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "guide", "LICENSE")).Replace("\r\n", "\n"), Read("LICENSE.md"));
    }
}
