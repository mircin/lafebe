using Lafebe.Village;

namespace Lafebe.Demo;

/// <summary>The page in everyday Turkish.</summary>
public sealed class TurkishWording : Wording
{
    // Written out instead of worked out: a rule for the endings gets words like Cemal wrong.
    private static readonly Dictionary<string, (string Name, string To, string Of)> Names = new()
    {
        [VillageData.Halil] = ("Halil", "Halil'e", "Halil'in"),
        [VillageData.Zeynep] = ("Zeynep", "Zeynep'e", "Zeynep'in"),
        [VillageData.Rustem] = ("Rüstem", "Rüstem'e", "Rüstem'in"),
        [VillageData.Nazli] = ("Nazlı", "Nazlı'ya", "Nazlı'nın"),
        [VillageData.Cemal] = ("Cemal", "Cemal'e", "Cemal'in"),
        [VillageData.Duran] = ("Duran", "Duran'a", "Duran'ın"),
        [VillageData.Asiye] = ("Asiye", "Asiye'ye", "Asiye'nin"),
        [VillageData.Idris] = ("İdris", "İdris'e", "İdris'in"),
        [VillageData.Veli] = ("Veli", "Veli'ye", "Veli'nin"),
        [VillageData.Hatice] = ("Hatice", "Hatice'ye", "Hatice'nin"),
        [VillageData.Player] = ("yabancı", "yabancıya", "yabancının")
    };

    public override string Code => "tr";
    public override string LanguageName => "Türkçe";

    /// <summary>The small i with a dot keeps its dot, and the one without gets none.</summary>
    public override string Capital(string words) => words[0] switch
    {
        'i' => 'İ',
        'ı' => 'I',
        char other => char.ToUpperInvariant(other)
    } + words[1..];

    public override string LanguageLabel => "Dil";
    public override string StoryLabel => "Hikâye";
    public override string VillageLabel => "Köy";
    public override string FollowLabel => "İzlenecek söz";
    public override string Follow => "İzlenen";
    public override string WhisperLabel => "Fısılda";
    public override string DaysLabel => "Günler";
    public override string KeyLabel => "İşaretler";
    public override string EventsLabel => "Olanlar";
    public override string VillagerLabel => "Köylü";
    public override string NextDay => "Sonraki gün";
    public override string StoryOver => "Hikâye bitti";
    public override string Restart => "Baştan al";
    public override string NewRun => "Yeni deneme";
    public override string BelievesTitle => "Neye inanıyor?";
    public override string BelievesNothing => "Bu konuda henüz bir şeye inanmıyor.";
    public override string WouldSayTitle => "Sorulsa ne der?";
    public override string You => "sen";
    public override string WouldLie => "yalan söyler";
    public override string WouldLieInKey => "sorulsa yalan söyler";
    public override string ToldInKey => "o gün anlattı";
    public override string DeniedInKey => "o gün karşı çıktı";
    public override string ProofMark => "kanıt";

    public override string Title(StoryKind kind) => kind switch
    {
        StoryKind.Slander => "İftira",
        StoryKind.Secret => "Sır",
        _ => "Senin fısıltın"
    };

    public override string Introduction(StoryKind kind) => kind switch
    {
        StoryKind.Slander => "Köyün ambarından ekmek eksiliyor. Bir yabancı, Nazlı'ya ekmeği Halil'in çaldığını söylüyor. "
            + $"Asıl hırsız Duran. Rüstem bunu {SlanderStory.ProofDay}. gün kendi gözüyle görecek.",
        StoryKind.Secret => "Asiye hanı satmayı düşünüyor ve bunu yalnız Hatice'ye söyledi. "
            + "Bir yabancı da bunu öğrenmiş, Nazlı'ya anlatıyor.",
        _ => "Köyün ambarından ekmek eksiliyor. Kimin çaldığını yalnız hırsızın kendisi, yani Duran biliyor. "
            + "Bir köylü seç, kulağına bir şey fısılda ve lafın nereye gittiğini izle."
    };

    public override string Hint(StoryKind kind) => kind == StoryKind.Whisper
        ? "Buradaki yabancı sensin. Günde bir kez fısıldayabilirsin. Köylü bunu ertesi günden itibaren başkalarına anlatabilir, anlatmayabilir de. Soru sormak ise serbest, laf yaymaz."
        : "Herkes yalnız duyduğunu bilir. Bir köylü seç, ne düşündüğüne bak ya da ona bir soru sor.";

    public override string Sentence(string claimId) => claimId switch
    {
        BreadStory.HalilSteals => "Ambardaki ekmeği Halil çalıyor.",
        BreadStory.HalilIsHonest => "Halil dürüst adamdır.",
        BreadStory.DuranSteals => "Ambardaki ekmeği Duran çalıyor.",
        SecretStory.AsiyeLeaves => "Asiye hanı satıp köyden gitmeyi düşünüyor.",
        _ => throw new ArgumentException($"Unknown claim '{claimId}'.", nameof(claimId))
    };

    public override string Short(string claimId) => claimId switch
    {
        BreadStory.HalilSteals => "Halil hırsız",
        BreadStory.HalilIsHonest => "Halil dürüst",
        BreadStory.DuranSteals => "Duran hırsız",
        _ => throw new ArgumentException($"Unknown claim '{claimId}'.", nameof(claimId))
    };

    public override string Name(string personId) => Names[personId].Name;

    /// <summary>The name with the ending for "to": Rüstem'e, Nazlı'ya.</summary>
    public string To(string personId) => Names[personId].To;

    /// <summary>The name with the ending for "of": Rüstem'in, Nazlı'nın.</summary>
    public string Of(string personId) => Names[personId].Of;

    public override string Role(string villagerId) => villagerId switch
    {
        VillageData.Halil => "fırıncı",
        VillageData.Zeynep => $"{Of(VillageData.Halil)} kardeşi",
        VillageData.Rustem => "değirmenci",
        VillageData.Nazli => "köyün dedikoducusu",
        VillageData.Cemal => "muhtar",
        VillageData.Duran => "gece bekçisi",
        VillageData.Asiye => "hancı",
        VillageData.Idris => "demirci",
        VillageData.Veli => "çoban",
        VillageData.Hatice => "ebe",
        _ => throw new ArgumentException($"Unknown villager '{villagerId}'.", nameof(villagerId))
    };

    public override string Day(int day) => day == 0 ? "İlk günden önce" : $"{day}. gün";
    public override string DayButton(int day, bool proofSeen) => $"{day}. gün{(proofSeen ? ", kanıt görüldü" : "")}";

    public override (string Before, string Villager, string After) WhisperTo(string villagerId) => ("", To(villagerId), " fısılda");
    public override string LookingBack => "Geçmiş bir güne bakıyorsun. Yalnız en son günde fısıldayabilirsin.";
    public override string GoToDay(int day) => $"{day}. güne git";
    public override string AfterWhisper => "Sonraki güne geç, laf yayılıyor mu gör.";
    public override string LastDay => "Bu son gün. Yeniden fısıldamak için hikâyeyi baştan al.";
    public override string YouWhispered(string villagerId) => $"{To(villagerId)} fısıldadın:";

    protected override string ReactionOnly(Talk whisper) => $"{Name(whisper.ListenerId)} {Reacted(whisper.Reaction)}."
        + (whisper.IsRepeat ? " Bunu daha önce de söylemiştin, bir şey değişmedi." : "");

    public override string Label(Stance stance) => stance switch
    {
        Stance.Unaware => "haberi yok",
        Stance.Indifferent => "umursamıyor",
        Stance.Undecided => "emin değil",
        Stance.Disbelieves => "inanmıyor",
        _ => "inanıyor"
    };

    /// <summary>What somebody did when they heard it.</summary>
    private static string Reacted(Stance stance) => stance switch
    {
        Stance.Indifferent => "umursamadı",
        Stance.Undecided => "emin olamadı",
        Stance.Disbelieves => "inanmadı",
        Stance.Believes => "inandı",
        _ => throw new ArgumentOutOfRangeException(nameof(stance), stance, "Whoever was told has heard it.")
    };

    protected override string KnowsOwnSecret => "biliyor, çünkü kendi sırrı";
    protected override string WouldLieInWords => "sorulsa yalan söyler";

    public override string NobodyTalked => "Bu konuda kimse konuşmadı.";

    public override string Describe(Talk talk) =>
        $"{Capital(Name(talk.SpeakerId))}, {To(talk.ListenerId)} {(talk.Motive == LieMotive.None ? "anlattı" : "yalan söyledi")}. "
        + (talk.IsOwnSecret ? $"Bu zaten {Of(talk.ListenerId)} kendi sırrı." : $"{Name(talk.ListenerId)} {Reacted(talk.Reaction)}.");

    protected override string Denial(string claimId) => claimId switch
    {
        BreadStory.HalilSteals => $"{To(VillageData.Halil)} hırsız diyorlar, yalan.",
        BreadStory.DuranSteals => $"{To(VillageData.Duran)} hırsız diyorlar, yalan.",
        _ => throw new ArgumentException($"'{claimId}' accuses nobody.", nameof(claimId))
    };

    public override string Describe(Proof proof) => $"Günün sonunda {Name(proof.VillagerId)} kendi gözüyle gördü:";

    public override string Explain(VillagerSnapshot villager) => villager.Speech switch
    {
        SpeechKind.Silence => !villager.HasMetIt ? "Hiçbir şey. Kimse ona bundan söz etmedi." : "Bildiğini anlatmaz.",
        SpeechKind.Lie => villager.Motive switch
        {
            LieMotive.HideGuilt => "Yalan. Kendi suçunu gizlemek için söyler.",
            LieMotive.SavePride => "Yalan. Bu lafı kendisi yaydı, geri almayı gururuna yediremez.",
            _ => "Yalan. Kızgın olduğu için söyler."
        },
        SpeechKind.CounterClaim => "Söylentiye karşı çıkar.",
        _ => villager.Rumor == Stance.Undecided ? "Emin değil ama yine de anlatır." : "Duyduğunu anlatır."
    };

    public override string AskTitle(string villagerId) => $"{To(villagerId)} sor";

    public override string Ask(Question question, string villagerId) => question switch
    {
        Question.Bread => "Ambardan ekmek eksiliyormuş. Kim alıyor?",
        Question.Halil => villagerId == VillageData.Halil ? "Senin için ne diyorlar?" : "Halil için ne diyorlar?",
        Question.Inn => "Han için bir şey duydun mu?",
        _ => villagerId == VillageData.Asiye ? "Senin için ne diyorlar?" : "Asiye için ne diyorlar?"
    };

    protected override IReadOnlyList<string> Unheard { get; } = new[]
    {
        "Valla benim kulağıma bir şey gelmedi.",
        "Bana bir şey diyen olmadı.",
        "Hiç duymadım. Sen bir şey mi duydun?",
        "Ben bir şey duymadım, hayırdır?"
    };

    protected override IReadOnlyList<string> StaysOut { get; } = new[]
    {
        "Bir şeyler konuşuluyor ama ben karışmam.",
        "Kulağıma bir laf geldi de üstünde durmadım.",
        "Köyde laf çok. Ben kendi işime bakarım."
    };

    protected override IReadOnlyList<string> Unsure(string claimId) => claimId switch
    {
        BreadStory.HalilSteals => new[]
        {
            "Ekmeği Halil çalıyor diyorlar ama doğru mu, bilmem.",
            "Ekmeği Halil çalıyormuş diye duydum. Emin değilim.",
            "Ekmeği çalan Halil diyorlar. Vebali söyleyenin boynuna."
        },
        BreadStory.HalilIsHonest => new[]
        {
            "Halil dürüst adam diyorlar. Doğrudur belki, ben bilemem.",
            "Halil için dürüst diyen var. Ben arada kaldım.",
            "Halil dürüst adammış, öyle duydum. Gerisini bilmem."
        },
        BreadStory.DuranSteals => new[]
        {
            "Ekmeği Duran çalıyor diyorlar ama doğru mu, bilmem.",
            "Ekmeği Duran çalıyormuş diye duydum. Emin değilim.",
            "Ekmeği çalan Duran diyorlar. Vebali söyleyenin boynuna."
        },
        SecretStory.AsiyeLeaves => new[]
        {
            "Asiye hanı satıp gitmeyi düşünüyormuş. Aslı var mı, bilmem.",
            "Asiye köyden gidecek diyorlar, hanı da satacakmış. Emin değilim.",
            "Bir laf dolaşıyor, Asiye hanı satmayı düşünüyormuş. Doğru mu, bilemem."
        },
        _ => throw new ArgumentException($"Unknown claim '{claimId}'.", nameof(claimId))
    };

    protected override IReadOnlyList<string> Sure(string claimId) => claimId switch
    {
        BreadStory.HalilSteals => new[]
        {
            "Ambardaki ekmeği Halil çalıyor, haberin olsun.",
            "Halil hırsızın teki. Ambardan ekmek çalıyor.",
            "Bak sana söyleyeyim, ekmeği çalan Halil."
        },
        BreadStory.HalilIsHonest => new[]
        {
            "Halil dürüst adamdır, kimsenin malına el uzatmaz.",
            "Ben Halil'e kefilim, dürüst adamdır.",
            "Halil gibi dürüst adamı zor bulursun."
        },
        BreadStory.DuranSteals => new[]
        {
            "Ambardaki ekmeği Duran çalıyor, haberin olsun.",
            "Gece bekçisi Duran var ya, ekmeği çalan o.",
            "Bak sana söyleyeyim, ekmeği çalan Duran."
        },
        SecretStory.AsiyeLeaves => new[]
        {
            "Asiye hanı satıp köyden gitmeyi düşünüyor.",
            "Duymadın mı? Asiye hanı satmayı düşünüyor, köyden de gidecek.",
            "Bak sana söyleyeyim, Asiye hanı satıp gitmeyi düşünüyor."
        },
        _ => throw new ArgumentException($"Unknown claim '{claimId}'.", nameof(claimId))
    };

    protected override IReadOnlyList<string> OwnHonesty { get; } = new[]
    {
        "Ben dürüst adamım, kimsenin malına el uzatmam.",
        "Ben kimsenin hakkını yemem, bütün köy bilir.",
        "Benim alnım açık, kimseden bir şey çalmadım."
    };

    protected override string DenialByAccused => "Bana hırsız diyorlar, yalan.";

    public override string EnglishLanguageName => "Turkish";
    public override IReadOnlySet<string> ForeignWords { get; } = new HashSet<string>
        {
            "i", "i'm", "i've", "i'll", "you", "they", "the", "and", "are", "was", "have", "don't", "haven't", "can't", "that", "this",
            "what", "who", "with", "about", "but", "from", "know", "heard", "hello", "welcome", "stranger", "bread", "people", "nothing",
            "he's", "she", "she's", "it's", "doesn't", "didn't", "isn't", "my", "your", "me", "him", "his", "yes", "course", "thief",
            "good", "leave", "alone", "never", "morning", "how", "stealing", "steals"
        };

    public override string TalkTitle => "Kendi sözlerinle konuş";
    public override string TalkNeedsModel => "Bunun için bir yapay zekâ bağlaman gerekir. Bağlamadığın sürece hiçbir yere istek gitmez.";
    public override string TalkLabel(string villagerId) => $"{To(villagerId)} bir şey söyle";
    public override string Say => "Söyle";
    public override string Waiting(string villagerId) => $"{Name(villagerId)} düşünüyor…";
    public override string StopWaiting => "Vazgeç";
    public override string Understood(string villagerId) => $"{To(villagerId)} şunu mu söylüyorsun:";
    public override string ConfirmNote => "Onaylarsan bugünkü fısıltın bu olur ve köyde yayılabilir.";
    public override string Confirm => "Evet, söyle";
    public override string OnlyAsking => "Hayır, yalnız soruyorum";

    public override string Explain(NotTold reason) => reason switch
    {
        NotTold.FixedStory => "Bu hikâye kendi akışında ilerler, söylediğin köyde yayılmaz. Laf yaymak için “Senin fısıltın” bölümüne geç.",
        NotTold.NotNow => "Bu söz köye yayılmadı. Yalnız en son oynanan günde, günde bir kez fısıldayabilirsin. Hikâyenin son gününde fısıldanmaz.",
        _ => ""
    };

    public override string Explain(ModelTrouble trouble) => trouble switch
    {
        ModelTrouble.NoConnection => "Yapay zekâya bağlanılamadı. Program açık mı, adres doğru mu, bu sayfadan gelen isteklere izin veriyor mu, bak.",
        ModelTrouble.KeyRejected => "Anahtar reddedildi. Ayarlardan yeniden gir.",
        ModelTrouble.NoSuchModel => "Bu adreste böyle bir model bulunamadı. Ayarlardan adını ve adresi denetle.",
        ModelTrouble.TooSlow => "Yapay zekâ geç kaldı, daha fazla beklenmedi.",
        ModelTrouble.Refused => "Servis isteği geri çevirdi. Kullanım sınırın dolmuş olabilir.",
        _ => "Yapay zekâdan işe yarar bir cevap gelmedi."
    };

    public override string PreparedInstead => "Yukarıdaki hazır cevap.";
    public override string NoReplyNow => "Yeniden deneyebilir ya da yukarıdaki hazır soruları sorabilirsin.";

    public override string ConnectModel => "Yapay zekâ bağla";
    public override string ModelSettings => "Yapay zekâ ayarları";
    public override string AddressLabel => "Adres";
    public override string AddressNote => "Yazılı olan, bu bilgisayardaki Ollama'nın adresi. OpenAI uyumlu başka bir adres de olur. Yazdıkların ve köylünün açık metni bu adrese gönderilir.";
    public override string ModelLabel => "Modelin adı";
    public override string ServiceKeyLabel => "Anahtar (gerekiyorsa)";
    public override string KeyNote => "Yalnız yukarıdaki adrese gönderilir. Kaydedilmez; adresi değiştirirsen yeniden yazman gerekir, sayfa kapanınca silinir.";
    public override string Connect => "Bağlan";
    public override string Disconnect => "Bağlantıyı kes";

    public override string Explain(ConnectionMistake mistake) => mistake switch
    {
        ConnectionMistake.NoAddress => "Bu adres olmaz. http:// ya da https:// ile başlamalı, içinde anahtar ya da soru işareti bulunmamalı.",
        ConnectionMistake.NoModel => "Modelin adını yaz.",
        ConnectionMistake.BadKey => "Anahtarda olmaması gereken bir karakter var. Yeniden kopyala.",
        ConnectionMistake.KeyWithoutEncryption => "Anahtar şifresiz yolla başka bir bilgisayara gönderilmez. https:// ile başlayan bir adres yaz.",
        _ => ""
    };

    public override string ModelTextTitle(string villagerId) => $"{Name(villagerId)} için yapay zekâya verilen metin";
    public override string? ModelTextNote => "Bu metin İngilizce, çünkü yapay zekâya bu dilde veriliyor.";
    public override string OpenTextTitle => "Sen konuşurken verilen metin";
    public override string OpenTextNote => "Burada yalnız köylünün açıkça söyleyeceği şeyler var. Köylünün bir şey sakladığı ya da yalan söylediği yapay zekâya söylenmez.";
}
