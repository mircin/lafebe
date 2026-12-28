namespace Lafebe.Demo;

/// <summary>The words that only the big village needs, in one language.</summary>
public abstract class BigWording
{
    public static BigWording Of(Wording words) => words.Code == "tr" ? Turkish : English;

    public static readonly BigWording Turkish = new InTurkish();
    public static readonly BigWording English = new InEnglish();

    public abstract string Title { get; }
    public abstract string Introduction { get; }
    public abstract string Hint { get; }
    public abstract string Building { get; }
    public abstract string MapLabel { get; }
    public abstract string Play { get; }
    public abstract string Pause { get; }
    public abstract string DayLabel { get; }
    public abstract string NewVillage { get; }
    public abstract string VillageNumber(int seed);

    /// <summary>How far the rumor has come, for the eyes and for a screen reader.</summary>
    public abstract string Heard(int heard, int all);

    /// <summary>What is known of the denial below the map.</summary>
    public abstract string CannotDefend { get; }
    public abstract string DenialReached(int people);

    /// <summary>The rumor has died out.</summary>
    /// <param name="days">For how many days nobody new has heard it.</param>
    /// <param name="spread">Whether the first to hear it told anybody.</param>
    public abstract string Faded(int days, bool spread);

    public abstract string RumorTitle { get; }
    public abstract string Ready(RumorLevel level);
    public abstract string OwnRumor { get; }
    public abstract string OwnRumorHint { get; }
    public abstract string SubjectMark { get; }
    public abstract string ListenerMark { get; }
    public abstract string HeardThatDay { get; }

    public abstract string SearchLabel { get; }
    public abstract string SearchHint { get; }
    public abstract string NobodyFound { get; }
    public abstract string More(int count);

    public abstract string Headman { get; }
    public abstract string About(bool isWoman, int age, int neighbourhood);
    public abstract string Temper { get; }
    public abstract string NoTemper { get; }
    public abstract string TemperOf(Tag tag);
    public abstract string IsSubject { get; }
    public abstract string HasNotHeardOfIt { get; }
    public abstract string SaysAboutIt { get; }
    public abstract string HeardFrom { get; }
    public abstract string DeniedBy { get; }
    public abstract string AsLie { get; }
    public abstract string You { get; }
    public abstract string On(int day);
    public abstract string NotHeard { get; }
    public abstract string Acquaintances { get; }
    public abstract string Believing(int believers, int all);
    public abstract string Household(string name);
    public abstract string KinOf(Kin kin, bool isWoman);

    public abstract string TellAbout { get; }
    public abstract string TellFirst { get; }
    public abstract string IsListener { get; }
    public abstract string CardTitle(string name);
    public abstract string CardTextNote(string name);
    public abstract string ConfirmNote { get; }
    public abstract string Tell { get; }

    private sealed class InTurkish : BigWording
    {
        public override string Title => "Büyük köy";
        public override string Introduction => "Burada 1000 kişi yaşıyor. Birine bir laf söylüyorsun, 40 günde nereye kadar yayıldığını ve kimin inandığını izliyorsun. İlgi çeken laf uzun yaşar, sıradan laf bazen yayılmadan söner.";
        public override string Hint => "Haritada her nokta bir kişi, her küme bir hane. Bir noktaya bas ya da adını ara: kim olduğunu ve lafı kimden duyduğunu gör. İstersen onun hakkında kendi lafını çıkar.";
        public override string Building => "Köy kuruluyor…";
        public override string MapLabel => "Köyün haritası. Aynı bilgiye ad arayarak da ulaşabilirsin.";
        public override string Play => "Oynat";
        public override string Pause => "Durdur";
        public override string DayLabel => "Gün";
        public override string NewVillage => "Yeni köy";
        public override string VillageNumber(int seed) => $"Köy no: {seed}";
        public override string Heard(int heard, int all) => $"{all} kişiden {heard} kişi duydu";
        public override string CannotDefend => "Hakkında konuşulan kişinin bundan henüz haberi yok";
        public override string DenialReached(int people) => "Hakkında konuşulan kişi “yalan” diyor, " + (people == 0 ? "bunu henüz kimse duymadı" : $"bunu {people} kişi duydu");
        public override string Faded(int days, bool spread) => spread
            ? $"Laf söndü, {days} gündür kimse yeni duymadı"
            : "Laf yayılmadan söndü, ilk duyan kimseye anlatmadı";
        public override string RumorTitle => "Yayılan laf";
        public override string Ready(RumorLevel level) => level switch
        {
            RumorLevel.Ordinary => "Muhtar köyün parasını yiyor",
            RumorLevel.Surprising => "Muhtar gece büyü yapıyor",
            _ => "Muhtar uçarak kasabaya gidiyor"
        };
        public override string OwnRumor => "Senin lafın";
        public override string OwnRumorHint => "Kendi lafın için haritadan ya da aramayla birini seç, sonra “Hakkında laf çıkar”a bas.";
        public override string SubjectMark => "Laf onun hakkında";
        public override string ListenerMark => "İlk duyan";
        public override string HeardThatDay => "o gün ilk kez duydu";
        public override string SearchLabel => "Köyde birini ara";
        public override string SearchHint => "Örnek: Halil, Demircinin, muhtar";
        public override string NobodyFound => "Bu adda kimse yok.";
        public override string More(int count) => $"{count} kişi daha var. Aramayı daralt.";
        public override string Headman => "muhtar";
        public override string About(bool isWoman, int age, int neighbourhood) => $"{(isWoman ? "Kadın" : "Erkek")}, {age} yaşında, {neighbourhood}. mahalle";
        public override string Temper => "Huyu";
        public override string NoTemper => "belirgin bir huyu yok";
        public override string TemperOf(Tag tag) => VillagerTags.Turkish[tag];
        public override string IsSubject => "Laf onun hakkında. Doğru mu, kendisi bilir.";
        public override string HasNotHeardOfIt => "Laf onun hakkında ama henüz haberi yok.";
        public override string SaysAboutIt => "Laf onun hakkında. Şöyle diyor:";
        public override string HeardFrom => "Kimden duydu";
        public override string DeniedBy => "Yalan diyen";
        public override string AsLie => "yalan diye duydu";
        public override string You => "senden";
        public override string On(int day) => day == 0 ? "ilk günden önce" : $"{day}. gün";
        public override string NotHeard => "Henüz duymadı";
        public override string Acquaintances => "Tanıdıkları";
        public override string Believing(int believers, int all) => $"{all} kişi, {believers} kişi inanıyor";
        public override string Household(string name) => $"Hanesi: {name}";
        public override string KinOf(Kin kin, bool isWoman) => (kin, isWoman) switch
        {
            (Kin.Spouse, _) => "eşi",
            (Kin.Parent, true) => "annesi",
            (Kin.Parent, false) => "babası",
            (Kin.Child, true) => "kızı",
            (Kin.Child, false) => "oğlu",
            (Kin.Sibling, _) => "kardeşi",
            (Kin.Grandparent, true) => "ninesi",
            (Kin.Grandparent, false) => "dedesi",
            (Kin.Grandchild, _) => "torunu",
            (Kin.ParentInLaw, true) => "kayınvalidesi",
            (Kin.ParentInLaw, false) => "kayınpederi",
            (_, true) => "gelini",
            _ => "damadı"
        };
        public override string TellAbout => "Hakkında laf çıkar";
        public override string TellFirst => "Lafı ilk ona söyle";
        public override string IsListener => "Lafı ilk ona söyledin.";
        public override string CardTitle(string name) => $"{name} hakkında laf çıkar";
        public override string CardTextNote(string name) => $"Adını yazarak tam bir cümle kur. Örnek: {name} define bulmuş.";
        public override string ConfirmNote => "Köy aynı kalır, günler baştan başlar.";
        public override string Tell => "Lafı sal";
    }

    private sealed class InEnglish : BigWording
    {
        public override string Title => "The big village";
        public override string Introduction => "A thousand people live here. You tell one of them a rumor and watch for 40 days how far it gets and who believes it. A rumor that catches the interest lives long, an ordinary one sometimes dies before it has spread.";
        public override string Hint => "On the map every dot is a person and every cluster a household. Press a dot or search for a name to see who it is and from whom they heard the rumor. You can also make up a rumor about them.";
        public override string Building => "The village is being built…";
        public override string MapLabel => "Map of the village. Searching for a name leads to the same information.";
        public override string Play => "Play";
        public override string Pause => "Pause";
        public override string DayLabel => "Day";
        public override string NewVillage => "New village";
        public override string VillageNumber(int seed) => $"Village no. {seed}";
        public override string Heard(int heard, int all) => $"{heard} of {all} people have heard it";
        public override string CannotDefend => "The one it is about does not know of it yet";
        public override string DenialReached(int people) => "The one it is about calls it a lie, and "
            + people switch { 0 => "nobody has heard that yet", 1 => "one person has heard that", _ => $"{people} people have heard that" };
        public override string Faded(int days, bool spread) => spread
            ? $"The rumor has died out, nobody new has heard it for {(days == 1 ? "a day" : $"{days} days")}"
            : "The rumor died out at once, the first to hear it told nobody";
        public override string RumorTitle => "The rumor";
        public override string Ready(RumorLevel level) => level switch
        {
            RumorLevel.Ordinary => "The headman pockets the village money",
            RumorLevel.Surprising => "The headman casts spells at night",
            _ => "The headman flies to town through the air"
        };
        public override string OwnRumor => "Your rumor";
        public override string OwnRumorHint => "For a rumor of your own, choose somebody on the map or by name, then press “Make up a rumor”.";
        public override string SubjectMark => "The rumor is about them";
        public override string ListenerMark => "First to hear";
        public override string HeardThatDay => "heard it first that day";
        public override string SearchLabel => "Search for somebody";
        public override string SearchHint => "For example: Halil, Demircinin, headman";
        public override string NobodyFound => "Nobody has that name.";
        public override string More(int count) => $"{count} more. Type more of the name.";
        public override string Headman => "headman";
        public override string About(bool isWoman, int age, int neighbourhood) => $"{(isWoman ? "Woman" : "Man")}, {age} years old, neighbourhood {neighbourhood}";
        public override string Temper => "Temper";
        public override string NoTemper => "nothing stands out";
        public override string TemperOf(Tag tag) => VillagerTags.English[tag];
        public override string IsSubject => "The rumor is about them. They know themselves whether it is true.";
        public override string HasNotHeardOfIt => "The rumor is about them, but they do not know of it yet.";
        public override string SaysAboutIt => "The rumor is about them. They say:";
        public override string HeardFrom => "Heard it from";
        public override string DeniedBy => "Called a lie by";
        public override string AsLie => "heard it as a lie";
        public override string You => "you";
        public override string On(int day) => day == 0 ? "before the first day" : $"day {day}";
        public override string NotHeard => "Has not heard it yet";
        public override string Acquaintances => "People they know";
        public override string Believing(int believers, int all) => $"{all}, of whom {believers} believe it";
        public override string Household(string name) => $"Household: {name}";
        public override string KinOf(Kin kin, bool isWoman) => (kin, isWoman) switch
        {
            (Kin.Spouse, true) => "wife",
            (Kin.Spouse, false) => "husband",
            (Kin.Parent, true) => "mother",
            (Kin.Parent, false) => "father",
            (Kin.Child, true) => "daughter",
            (Kin.Child, false) => "son",
            (Kin.Sibling, true) => "sister",
            (Kin.Sibling, false) => "brother",
            (Kin.Grandparent, true) => "grandmother",
            (Kin.Grandparent, false) => "grandfather",
            (Kin.Grandchild, true) => "granddaughter",
            (Kin.Grandchild, false) => "grandson",
            (Kin.ParentInLaw, true) => "mother-in-law",
            (Kin.ParentInLaw, false) => "father-in-law",
            (_, true) => "daughter-in-law",
            _ => "son-in-law"
        };
        public override string TellAbout => "Make up a rumor";
        public override string TellFirst => "Tell them the rumor first";
        public override string IsListener => "You told them the rumor first.";
        public override string CardTitle(string name) => $"A rumor about {name}";
        public override string CardTextNote(string name) => $"Write a full sentence with the name. Example: {name} has found a treasure.";
        public override string ConfirmNote => "The village stays the same, and the days start over.";
        public override string Tell => "Let it loose";
    }
}
