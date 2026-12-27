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
        [Senin lafın, emin değilim]
        “{laf}” diyorlar ama doğru mu, bilmem.
        Bir laf dolaşıyor: “{laf}.” Aslı var mı, bilemem.
        [Senin lafın, eminim]
        Bak sana söyleyeyim: {laf}.
        Haberin olsun: {laf}.
        [Senin lafın yalanmış, emin değilim]
        “{laf}” diyorlar, yalan diyen de var. Ben bilemem.
        “{laf}” lafı yalanmış, öyle duydum. Emin değilim.
        [Senin lafın yalan, eminim]
        “{laf}” diyorlar, yalan.
        İnanma sen, “{laf}” lafı yalan.
        [Senin lafın benim hakkımda, yalan]
        Benim için “{laf}” diyorlar, yalan.
        “{laf}” lafı yalan. Beni tanıyan bilir.
        [Senin lafın benim hakkımda, iyi bir laf]
        Benim için “{laf}” diyorlar, sağ olsunlar.
        “{laf}” diyorlarmış benim için. Ne diyeyim, eksik olmasınlar.
        [Senin lafın, olmaz öyle şey]
        Yok artık, “{laf}” diyorlar! Olmaz öyle şey.
        “{laf}” diyen var. Güldürme beni.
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
        [Your rumor, I am not sure]
        They say “{rumor}”, but I don't know if it's true.
        There is talk: “{rumor}.” If there's anything to it, I can't tell.
        [Your rumor, I am sure]
        Let me tell you: {rumor}.
        Just so you know: {rumor}.
        [Your rumor is a lie, I am not sure]
        They say “{rumor}”, and some say that's a lie. I can't tell.
        I heard that “{rumor}” is a lie. I'm not sure.
        [Your rumor is a lie, I am sure]
        They say “{rumor}”. That's a lie.
        Don't believe it when they say “{rumor}”. It's a lie.
        [Your rumor is about me, a lie]
        They say “{rumor}” about me. That's a lie.
        “{rumor}” is a lie. Anybody who knows me can tell you.
        [Your rumor is about me, something good]
        They say “{rumor}” about me. Bless them.
        “{rumor}”, they say about me. What can I say, that's kind of them.
        [Your rumor cannot be true]
        Oh come on, they say “{rumor}”! That can't be.
        Some say “{rumor}”. Don't make me laugh.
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

    /// <summary>What the Turkish file held when most of its sentences had tags.</summary>
    public static readonly string ManyTaggedLines = """
        [Bir şey duymadım]
        Valla benim kulağıma bir şey gelmedi.
        Bana bir şey diyen olmadı.
        Hiç duymadım. Sen bir şey mi duydun?
        Ben bir şey duymadım, hayırdır?
        (kadın) Ayol ben bir şey duymadım.
        (erkek) Duymadım hemşerim, hayırdır?
        (yaşlı) Bana bir şey söyleyen olmadı evladım.
        (yaşlı, kadın) Duymadım yavrum, kim ne demiş ki?
        (genç) Yoo, duymadım. Ne olmuş ki?
        (sinirli) Nereden bileyim ben? Bir şey duymadım!
        (geveze) Aa, benim kulağıma gelmedi! Ne olmuş, anlat hele.
        (sessiz) Duymadım.
        (gururlu) Bana kimse laf getirmez. Duymadım.
        (fırıncı) Sabahtan beri fırının başındayım, bir şey duymadım.
        (değirmenci) Değirmenin gürültüsünde laf mı duyulur? Bir şey duymadım.
        (demirci) Örsün sesinden laf mı duyulur? Bir şey duymadım.
        (çoban) Ben bütün gün koyunların peşindeyim, laf bana gelmez.
        (muhtar) Bana gelip bir şey diyen olmadı.
        (hancı) Handa laf çok olur ama ben bir şey duymadım.
        (ebe) Ben doğuma koşarım, lafa değil. Bir şey duymadım.
        (bekçi) Gece bekliyorum, gündüz uyuyorum. Bana laf gelmez.
        [Duydum ama karışmam]
        Bir şeyler konuşuluyor ama ben karışmam.
        Kulağıma bir laf geldi de üstünde durmadım.
        Köyde laf çok. Ben kendi işime bakarım.
        (kadın) Aman, duydum bir şeyler ama bana ne ayol.
        (erkek) Bir laf duydum ama karışmam hemşerim.
        (yaşlı) Laf çok evladım. Bu yaştan sonra karışmam.
        (genç) Bir şeyler dönüyor da ben hiç bulaşmam.
        (sinirli) Duydum, ne olmuş? Beni karıştırma!
        (sessiz) Duydum. Karışmam.
        (çoban) Benim koyunlarım var, köyün lafına karışmam.
        (muhtar) Kulağıma bir şey geldi ama lafla iş görmem ben.
        [Halil çalıyormuş, emin değilim]
        Ekmeği Halil çalıyor diyorlar ama doğru mu, bilmem.
        Ekmeği Halil çalıyormuş diye duydum. Emin değilim.
        Ekmeği çalan Halil diyorlar. Vebali söyleyenin boynuna.
        (kadın) Ekmeği Halil çalıyor diyorlar ayol, doğru mu bilmem.
        (yaşlı) Halil çalıyor diyorlar evladım. Doğru mu, bilemem.
        (geveze) Dur anlatayım, ekmeği Halil çalıyormuş! Doğru mu, orasını bilmem.
        (sessiz) Halil çalıyor diyorlar. Bilmem.
        [Halil çalıyor, eminim]
        Ambardaki ekmeği Halil çalıyor, haberin olsun.
        Halil hırsızın teki. Ambardan ekmek çalıyor.
        Bak sana söyleyeyim, ekmeği çalan Halil.
        (kadın) Ekmeği Halil çalıyor ayol, haberin yok mu?
        (sinirli) Halil var ya, ekmeği çalan o! Daha ne diyeyim!
        (geveze) Sen daha duymadın mı? Ambardaki ekmeği Halil çalıyor!
        (gururlu) Ben boşuna konuşmam. Ekmeği Halil çalıyor.
        (sessiz) Halil çalıyor.
        [Halil dürüstmüş, emin değilim]
        Halil dürüst adam diyorlar. Doğrudur belki, ben bilemem.
        Halil için dürüst diyen var. Ben arada kaldım.
        Halil dürüst adammış, öyle duydum. Gerisini bilmem.
        (yaşlı) Halil için dürüst diyorlar evladım. Ben bilemem.
        (geveze) Halil dürüst adam diyen de var, biliyor musun? Ben karar veremedim.
        (sessiz) Halil dürüst diyorlar. Bilmem.
        [Halil dürüst, eminim]
        Halil dürüst adamdır, kimsenin malına el uzatmaz.
        Ben Halil'e kefilim, dürüst adamdır.
        Halil gibi dürüst adamı zor bulursun.
        (kadın) Halil'den hırsız mı olur ayol? Dürüst adamdır.
        (yaşlı) Halil dürüsttür evladım, ona laf söyletmem.
        (genç) Halil abi dürüst adamdır, yapmaz öyle şey.
        (sinirli) Halil'e laf ettirmem! Dürüst adamdır!
        (demirci) Halil demir gibi adamdır, dürüsttür.
        (sessiz) Halil dürüsttür.
        [Duran çalıyormuş, emin değilim]
        Ekmeği Duran çalıyor diyorlar ama doğru mu, bilmem.
        Ekmeği Duran çalıyormuş diye duydum. Emin değilim.
        Ekmeği çalan Duran diyorlar. Vebali söyleyenin boynuna.
        (kadın) Ekmeği Duran çalıyor diyorlar ayol, doğru mu bilmem.
        (yaşlı) Duran çalıyor diyorlar evladım. Doğru mu, bilemem.
        (geveze) Dur anlatayım, ekmeği Duran çalıyormuş! Doğru mu, orasını bilmem.
        (sessiz) Duran çalıyor diyorlar. Bilmem.
        [Duran çalıyor, eminim]
        Ambardaki ekmeği Duran çalıyor, haberin olsun.
        Gece bekçisi Duran var ya, ekmeği çalan o.
        Bak sana söyleyeyim, ekmeği çalan Duran.
        (kadın) Ekmeği Duran çalıyor ayol, haberin yok mu?
        (sinirli) Duran var ya, ekmeği çalan o! Daha ne diyeyim!
        (geveze) Sen daha duymadın mı? Ambardaki ekmeği Duran çalıyor!
        (gururlu) Ben boşuna konuşmam. Ekmeği Duran çalıyor.
        (sessiz) Duran çalıyor.
        [Asiye gidiyormuş, emin değilim]
        Asiye hanı satıp gitmeyi düşünüyormuş. Aslı var mı, bilmem.
        Asiye köyden gidecek diyorlar, hanı da satacakmış. Emin değilim.
        Bir laf dolaşıyor, Asiye hanı satmayı düşünüyormuş. Doğru mu, bilemem.
        (kadın) Asiye hanı satıp gidecekmiş ayol, doğru mu bilmem.
        (yaşlı) Asiye hanı satıp gidecek diyorlar evladım. Ben bilemem.
        (geveze) Duydun mu, Asiye hanı satıp gitmeyi düşünüyormuş! Aslı var mı, bilmem.
        (sessiz) Asiye gidecekmiş, hanı da satacakmış. Bilmem.
        [Asiye gidiyor, eminim]
        Asiye hanı satıp köyden gitmeyi düşünüyor.
        Duymadın mı? Asiye hanı satmayı düşünüyor, köyden de gidecek.
        Bak sana söyleyeyim, Asiye hanı satıp gitmeyi düşünüyor.
        (kadın) Asiye hanı satıp gitmeyi düşünüyor ayol.
        (genç) Asiye abla hanı satıp gitmeyi düşünüyor.
        (geveze) Sana bir şey diyeyim mi? Asiye hanı satıp gitmeyi düşünüyor!
        (sessiz) Asiye gitmeyi düşünüyor. Hanı satmayı da.
        [Halil konuşuyor: ben dürüstüm]
        Ben dürüst adamım, kimsenin malına el uzatmam.
        Ben kimsenin hakkını yemem, bütün köy bilir.
        Benim alnım açık, kimseden bir şey çalmadım.
        (fırıncı) Ben alın terimle ekmek pişiririm, kimseninkini çalmam.
        [Halil'e hırsız diyorlar, yalan]
        Halil'e hırsız diyorlar, yalan.
        [Duran'a hırsız diyorlar, yalan]
        Duran'a hırsız diyorlar, yalan.
        [Halil konuşuyor: bana hırsız diyorlar, yalan]
        Bana hırsız diyorlar, yalan.
        [Senin lafın, emin değilim]
        “{laf}” diyorlar ama doğru mu, bilmem.
        Bir laf dolaşıyor: “{laf}.” Aslı var mı, bilemem.
        [Senin lafın, eminim]
        Bak sana söyleyeyim: {laf}.
        Haberin olsun: {laf}.
        [Senin lafın yalanmış, emin değilim]
        “{laf}” diyorlar, yalan diyen de var. Ben bilemem.
        “{laf}” lafı yalanmış, öyle duydum. Emin değilim.
        [Senin lafın yalan, eminim]
        “{laf}” diyorlar, yalan.
        İnanma sen, “{laf}” lafı yalan.
        [Senin lafın benim hakkımda, yalan]
        Benim için “{laf}” diyorlar, yalan.
        “{laf}” lafı yalan. Beni tanıyan bilir.
        [Senin lafın benim hakkımda, iyi bir laf]
        Benim için “{laf}” diyorlar, sağ olsunlar.
        “{laf}” diyorlarmış benim için. Ne diyeyim, eksik olmasınlar.
        [Senin lafın, olmaz öyle şey]
        Yok artık, “{laf}” diyorlar! Olmaz öyle şey.
        “{laf}” diyen var. Güldürme beni.
        """.Replace("\r", "");

    public static readonly VillagerTags Tags = VillagerTags.Parse(Villagers);

    /// <summary>With tags, and as the page has it right now: for what must be true whatever is in the files.</summary>
    public static IReadOnlyList<Wording> AlsoWithTags => All.Concat(Wording.All)
        .Append(new TurkishWording(VillagerLines.Parse(TaggedLines, LineFile.Turkish, Tags))).ToList();
}
