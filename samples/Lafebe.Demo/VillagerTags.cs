using System.Text;
using System.Text.RegularExpressions;
using Lafebe.Village;

namespace Lafebe.Demo;

/// <summary>
/// What the way a villager speaks can depend on. Honesty is left out on purpose: a sentence that only dishonest people
/// say would give them away.
/// </summary>
public enum Tag
{
    Woman, Man,
    Old, Young,
    HotTempered, Calm, Talkative, Quiet, Proud, Humble, Stubborn, Skeptical,
    Baker, Miller, Blacksmith, Shepherd, Headman, Innkeeper, Midwife, Watchman, Farmer, Fisher, Carpenter, Tailor
}

/// <summary>
/// The tags of the villagers. Sex, age and work come from the file koyluler.txt, the temper from the numbers of the
/// engine. They never change during a story, so they say nothing about what somebody knows or hides.
/// </summary>
public sealed class VillagerTags
{
    public const string FileName = "koyluler.txt";

    public static readonly IReadOnlyDictionary<Tag, string> Turkish = new Dictionary<Tag, string>
    {
        [Tag.Woman] = "kadın", [Tag.Man] = "erkek", [Tag.Old] = "yaşlı", [Tag.Young] = "genç",
        [Tag.HotTempered] = "sinirli", [Tag.Calm] = "sakin", [Tag.Talkative] = "geveze", [Tag.Quiet] = "sessiz",
        [Tag.Proud] = "gururlu", [Tag.Humble] = "alçakgönüllü", [Tag.Stubborn] = "inatçı", [Tag.Skeptical] = "şüpheci",
        [Tag.Baker] = "fırıncı", [Tag.Miller] = "değirmenci", [Tag.Blacksmith] = "demirci", [Tag.Shepherd] = "çoban",
        [Tag.Headman] = "muhtar", [Tag.Innkeeper] = "hancı", [Tag.Midwife] = "ebe", [Tag.Watchman] = "bekçi",
        [Tag.Farmer] = "çiftçi", [Tag.Fisher] = "balıkçı", [Tag.Carpenter] = "marangoz", [Tag.Tailor] = "terzi"
    };

    public static readonly IReadOnlyDictionary<Tag, string> English = new Dictionary<Tag, string>
    {
        [Tag.Woman] = "woman", [Tag.Man] = "man", [Tag.Old] = "old", [Tag.Young] = "young",
        [Tag.HotTempered] = "hot-tempered", [Tag.Calm] = "calm", [Tag.Talkative] = "talkative", [Tag.Quiet] = "quiet",
        [Tag.Proud] = "proud", [Tag.Humble] = "humble", [Tag.Stubborn] = "stubborn", [Tag.Skeptical] = "skeptical",
        [Tag.Baker] = "baker", [Tag.Miller] = "miller", [Tag.Blacksmith] = "blacksmith", [Tag.Shepherd] = "shepherd",
        [Tag.Headman] = "headman", [Tag.Innkeeper] = "innkeeper", [Tag.Midwife] = "midwife", [Tag.Watchman] = "watchman",
        [Tag.Farmer] = "farmer", [Tag.Fisher] = "fisher", [Tag.Carpenter] = "carpenter", [Tag.Tailor] = "tailor"
    };

    private static readonly Lazy<VillagerTags> File = new(() => Parse(PlainText.Read(FileName)));

    private readonly Dictionary<string, HashSet<Tag>> _tags;

    private VillagerTags(Dictionary<string, HashSet<Tag>> tags) => _tags = tags;

    /// <summary>Those of the file.</summary>
    /// <exception cref="FormatException">The file is not in order.</exception>
    public static VillagerTags FromFile => File.Value;

    public IReadOnlySet<Tag> this[string villagerId] => _tags[villagerId];

    /// <summary>The tag with this name; null if there is none. Capitals do not matter.</summary>
    public static Tag? Find(string name, IReadOnlyDictionary<Tag, string> names)
    {
        foreach (var (tag, own) in names)
        {
            if (Plain(own) == Plain(name))
                return tag;
        }
        return null;
    }

    // "KADIN" and "Kadin" are "kadın" too.
    private static string Plain(string name) =>
        name.Trim().Replace('İ', 'i').Replace('I', 'i').Replace('ı', 'i').ToLowerInvariant();

    /// <summary>The id of the villager with this name, written in Turkish or English; null if there is none.</summary>
    public static string? IdOf(string name) =>
        VillageData.People.FirstOrDefault(one => one.Id == Plain(name).Replace('ü', 'u'))?.Id;

    /// <summary>Reads one line for each villager, such as "Hatice: kadın, yaşlı, ebe". English tags are fine too.</summary>
    public static VillagerTags Parse(string text) => Parse(Encoding.UTF8.GetBytes(text));

    /// <summary>The same for the bytes of a file.</summary>
    /// <exception cref="FormatException">Something is wrong; the message names the file and the line in both languages.</exception>
    public static VillagerTags Parse(byte[] content)
    {
        FormatException Wrong(int? line, string turkish, string english) => new(line == null
            ? $"{FileName}: {turkish} / {english}"
            : $"{FileName}, satır {line}: {turkish} / Line {line}: {english}");

        var tags = new Dictionary<string, HashSet<Tag>>();
        foreach (var (number, line) in PlainText.Lines(content, number => Wrong(number,
            "Bu satırdaki harfler okunamıyor. Dosyayı UTF-8 olarak kaydet, bozulan harfleri düzelt.",
            "The letters cannot be read. Save the file as UTF-8 and correct the broken letters.")))
        {
            string[] parts = line.Split(':');
            if (parts.Length != 2)
            {
                throw Wrong(number, $"“{line}” anlaşılmadı. Şöyle yaz: Hatice: kadın, yaşlı, ebe",
                    $"“{line}” is not clear. Write it like this: Hatice: woman, old, midwife");
            }
            string name = parts[0].Trim();
            Villager? person = VillageData.People.FirstOrDefault(one => one.Id == IdOf(name));
            if (person == null)
                throw Wrong(number, $"“{name}” diye bir köylü yok.", $"There is no villager “{name}”.");
            if (tags.ContainsKey(person.Id))
                throw Wrong(number, $"“{name}” ikinci kez yazılmış.", $"“{name}” is there twice.");

            HashSet<Tag> own = TemperOf(person.Anger, person.Talkativeness, person.Pride, person.Stubbornness, person.Skepticism);
            foreach (string word in parts[1].Split(',').Select(word => word.Trim()))
            {
                if (word == "" && parts[1].Trim() == "")
                    break;
                Tag? found = Find(word, Turkish) ?? Find(word, English);
                if (found is not Tag tag || KindOf(tag) == TagKind.Temper)
                {
                    string List(IReadOnlyDictionary<Tag, string> names) =>
                        string.Join(", ", names.Where(one => KindOf(one.Key) != TagKind.Temper).Select(one => one.Value));
                    throw Wrong(number, $"“{word}” buraya yazılamaz. Yazılabilecekler: {List(Turkish)}. Huy kendiliğinden gelir.",
                        $"“{word}” cannot be used here. Possible: {List(English)}. The temper comes by itself.");
                }
                if (own.Any(other => KindOf(other) == KindOf(tag)))
                {
                    throw Wrong(number, $"“{word}” fazla. Bir köylüye en çok bir cinsiyet, bir yaş ve bir meslek yazılır.",
                        $"“{word}” is too much. A villager has at most one sex, one age and one kind of work.");
                }
                own.Add(tag);
            }
            tags.Add(person.Id, own);
        }

        Villager? missing = VillageData.People.FirstOrDefault(person => !tags.ContainsKey(person.Id));
        if (missing != null)
        {
            string turkish = Wording.Turkish.Name(missing.Id), english = Wording.English.Name(missing.Id);
            throw Wrong(null, $"{turkish} eksik. Şöyle bir satır ekle: {turkish}: kadın",
                $"{english} is missing. Add a line like this: {english}: woman");
        }
        return new VillagerTags(tags);
    }

    private enum TagKind { Sex, Age, Temper, Work }

    private static TagKind KindOf(Tag tag) =>
        tag <= Tag.Man ? TagKind.Sex : tag <= Tag.Young ? TagKind.Age : tag <= Tag.Skeptical ? TagKind.Temper : TagKind.Work;

    /// <summary>The temper of somebody with these traits.</summary>
    public static IReadOnlyList<Tag> TemperOf(Traits traits) =>
        TemperOf(traits.Anger, traits.Talkativeness, traits.Pride, traits.Stubbornness, traits.Skepticism).Order().ToList();

    // Where the engine starts to say "hot-tempered" (60) or "calm" (below 40) in a character text.
    private static HashSet<Tag> TemperOf(int anger, int talkativeness, int pride, int stubbornness, int skepticism)
    {
        var tags = new HashSet<Tag>();
        void Add(int value, Tag? low, Tag high)
        {
            if (value >= 60)
                tags.Add(high);
            else if (value < 40 && low is Tag tag)
                tags.Add(tag);
        }
        Add(anger, Tag.Calm, Tag.HotTempered);
        Add(talkativeness, Tag.Quiet, Tag.Talkative);
        Add(pride, Tag.Humble, Tag.Proud);
        Add(stubbornness, null, Tag.Stubborn);
        Add(skepticism, null, Tag.Skeptical);
        return tags;
    }

    /// <summary>
    /// Who somebody is as the whole village knows it, for a model that speaks for them: with sex and age, and with their
    /// work if the description does not say it already. The engine adds the temper itself.
    /// </summary>
    public string Describe(Villager person)
    {
        IReadOnlySet<Tag> tags = this[person.Id];
        string? Of(TagKind kind) => tags.Where(tag => KindOf(tag) == kind).Select(tag => English[tag]).SingleOrDefault();
        static string A(string words) => ("aeiou".Contains(words[0]) ? "an " : "a ") + words;

        string? sex = Of(TagKind.Sex), age = Of(TagKind.Age), work = Of(TagKind.Work);
        string description = person.PublicDescription;
        if (sex != null || age != null)
            description += $" You are {A($"{age} {sex ?? "person"}".Trim())}.";
        if (work != null && !Regex.IsMatch(person.PublicDescription, $@"^You are (the|an?) [a-z ]*\b{work}\b"))
            description += $" You work as {A(work)}.";
        return description;
    }
}
