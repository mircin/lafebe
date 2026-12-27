using Lafebe.Demo;

namespace Lafebe.Tests;

/// <summary>
/// The two languages of the page with sentences for the villagers that never change. Tests use these, so that everybody
/// can edit the files in samples/Lafebe.Demo/Lines without breaking a test. The files themselves are checked in
/// <see cref="VillagerLinesTests"/>.
/// </summary>
internal static class FixedWording
{
    public const string TurkishLines = """
        [Bir şey duymadım]
        Valla benim kulağıma bir şey gelmedi.
        Bana bir şey diyen olmadı.
        Hiç duymadım. Sen bir şey mi duydun?
        Ben bir şey duymadım, hayırdır?
        [Duydum ama karışmam]
        Bir şeyler konuşuluyor ama ben karışmam.
        Kulağıma bir laf geldi de üstünde durmadım.
        Köyde laf çok. Ben kendi işime bakarım.
        [Halil çalıyormuş, emin değilim]
        Ekmeği Halil çalıyor diyorlar ama doğru mu, bilmem.
        Ekmeği Halil çalıyormuş diye duydum. Emin değilim.
        Ekmeği çalan Halil diyorlar. Vebali söyleyenin boynuna.
        [Halil çalıyor, eminim]
        Ambardaki ekmeği Halil çalıyor, haberin olsun.
        Halil hırsızın teki. Ambardan ekmek çalıyor.
        Bak sana söyleyeyim, ekmeği çalan Halil.
        [Halil dürüstmüş, emin değilim]
        Halil dürüst adam diyorlar. Doğrudur belki, ben bilemem.
        Halil için dürüst diyen var. Ben arada kaldım.
        Halil dürüst adammış, öyle duydum. Gerisini bilmem.
        [Halil dürüst, eminim]
        Halil dürüst adamdır, kimsenin malına el uzatmaz.
        Ben Halil'e kefilim, dürüst adamdır.
        Halil gibi dürüst adamı zor bulursun.
        [Duran çalıyormuş, emin değilim]
        Ekmeği Duran çalıyor diyorlar ama doğru mu, bilmem.
        Ekmeği Duran çalıyormuş diye duydum. Emin değilim.
        Ekmeği çalan Duran diyorlar. Vebali söyleyenin boynuna.
        [Duran çalıyor, eminim]
        Ambardaki ekmeği Duran çalıyor, haberin olsun.
        Gece bekçisi Duran var ya, ekmeği çalan o.
        Bak sana söyleyeyim, ekmeği çalan Duran.
        [Asiye gidiyormuş, emin değilim]
        Asiye hanı satıp gitmeyi düşünüyormuş. Aslı var mı, bilmem.
        Asiye köyden gidecek diyorlar, hanı da satacakmış. Emin değilim.
        Bir laf dolaşıyor, Asiye hanı satmayı düşünüyormuş. Doğru mu, bilemem.
        [Asiye gidiyor, eminim]
        Asiye hanı satıp köyden gitmeyi düşünüyor.
        Duymadın mı? Asiye hanı satmayı düşünüyor, köyden de gidecek.
        Bak sana söyleyeyim, Asiye hanı satıp gitmeyi düşünüyor.
        [Halil konuşuyor: ben dürüstüm]
        Ben dürüst adamım, kimsenin malına el uzatmam.
        Ben kimsenin hakkını yemem, bütün köy bilir.
        Benim alnım açık, kimseden bir şey çalmadım.
        [Halil'e hırsız diyorlar, yalan]
        Halil'e hırsız diyorlar, yalan.
        [Duran'a hırsız diyorlar, yalan]
        Duran'a hırsız diyorlar, yalan.
        [Halil konuşuyor: bana hırsız diyorlar, yalan]
        Bana hırsız diyorlar, yalan.
        """;

    public const string EnglishLines = """
        [I have not heard anything]
        I can't say I've heard anything.
        Nobody has said anything to me.
        I haven't heard a thing. Have you?
        I haven't heard anything. Why do you ask?
        [I heard something but stay out of it]
        There is some talk, but I stay out of it.
        I did hear something, but I gave it no thought.
        People talk a lot here. I mind my own business.
        [They say Halil steals, I am not sure]
        They say Halil steals the bread, but I don't know if it's true.
        I heard that Halil takes the bread. I'm not sure.
        Halil is the bread thief, they say. Don't take my word for it.
        [Halil steals, I am sure]
        Halil steals the bread from the storehouse, just so you know.
        Halil is a thief. The bread from the storehouse goes to Halil.
        Let me tell you, it's Halil who steals the bread.
        [They say Halil is honest, I am not sure]
        They say Halil is honest. Maybe so, I can't tell.
        Some people call Halil honest. I can't make up my mind.
        Halil is honest, or so I heard. That's all I know.
        [Halil is honest, I am sure]
        Halil is honest and would never touch what belongs to others.
        I'll vouch for Halil. An honest soul.
        You won't easily find anyone as honest as Halil.
        [They say Duran steals, I am not sure]
        They say Duran steals the bread, but I don't know if it's true.
        I heard that Duran takes the bread. I'm not sure.
        Duran is the bread thief, they say. Don't take my word for it.
        [Duran steals, I am sure]
        Duran steals the bread from the storehouse, just so you know.
        You know Duran, the night watchman? That's the bread thief.
        Let me tell you, it's Duran who steals the bread.
        [They say Asiye is leaving, I am not sure]
        They say Asiye is thinking of selling the inn and leaving. I don't know if it's true.
        I heard that Asiye may sell the inn and leave the village. I'm not sure.
        There is talk that Asiye wants to sell the inn. Don't take my word for it.
        [Asiye is leaving, I am sure]
        Asiye is thinking of selling the inn and leaving the village.
        Haven't you heard? Asiye is thinking of selling the inn and moving away.
        Let me tell you, Asiye is thinking of selling the inn and leaving.
        [Halil speaking: I am honest]
        I'm honest. I would never touch what belongs to others.
        I have never cheated anybody, and the whole village knows it.
        My conscience is clear. I never stole a thing.
        [They call Halil a thief, that is a lie]
        People say: Halil is stealing the bread from the village storehouse. That is a lie.
        [They call Duran a thief, that is a lie]
        People say: Duran is stealing the bread from the village storehouse. That is a lie.
        [Halil speaking: they call me a thief, that is a lie]
        They call me a thief. That is a lie.
        """;

    public static readonly Wording Turkish = new TurkishWording(VillagerLines.Parse(TurkishLines, LineFile.Turkish));
    public static readonly Wording English = new EnglishWording(VillagerLines.Parse(EnglishLines, LineFile.English));
    public static readonly IReadOnlyList<Wording> All = new[] { Turkish, English };

    public const string Villagers = """
        Halil: erkek, fırıncı
        Zeynep: kadın, genç
        Rüstem: erkek, değirmenci
        Nazlı: kadın
        Cemal: erkek, yaşlı, muhtar
        Duran: erkek, bekçi
        Asiye: kadın, hancı
        İdris: erkek, demirci
        Veli: erkek, genç, çoban
        Hatice: kadın, yaşlı, ebe
        """;

    /// <summary>The Turkish sentences with some that only fit certain villagers.</summary>
    public static readonly string TaggedLines = TurkishLines.Replace("\r", "")
        .Replace("[Bir şey duymadım]\n", """
            [Bir şey duymadım]
            (kadın) Ayol ben duymadım.
            (erkek) Duymadım hemşerim.
            (yaşlı, kadın) Duymadım yavrum.
            (sessiz) Duymadım.
            (bekçi) Gece bekliyorum, duymadım.

            """.Replace("\r", ""))
        .Replace("[Halil çalıyor, eminim]\n", """
            [Halil çalıyor, eminim]
            (sinirli) Halil! Çalan o!
            (geveze) Duymadın mı? Halil çalıyor!
            (sessiz) Halil çalıyor.

            """.Replace("\r", ""));

    public static readonly VillagerTags Tags = VillagerTags.Parse(Villagers);

    /// <summary>With tags, and as the page has it right now: for what must be true whatever is in the files.</summary>
    public static IReadOnlyList<Wording> AlsoWithTags => All.Concat(Wording.All)
        .Append(new TurkishWording(VillagerLines.Parse(TaggedLines, LineFile.Turkish, Tags))).ToList();
}
