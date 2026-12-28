namespace Lafebe.Demo;

/// <summary>
/// Gives everybody in the big village a family, an age and a name. The names are ordinary first names together with the
/// nickname of the household, not names of real people. They are the same in every language of the page.
/// </summary>
internal static class BigVillageNames
{
    private static readonly string[] Women =
        ("Ayşe Fatma Emine Zehra Hatice Meryem Elif Zeynep Hacer Havva Sultan Hanife Şerife Gülsüm Halime Rukiye Esma Cemile Ümmü Songül "
        + "Döndü Yeter Satı Nazlı Asiye Nuriye Hamide Safiye Naciye Melek Sevim Gülizar Pembe Nergis Menekşe Feride Nesibe Saniye Remziye Makbule "
        + "Leyla Selma Nermin Perihan Türkan Münevver Hüsniye Zekiye Kadriye Fadime Dilek Sevgi Gönül Çiçek Bahar Yıldız Ceylan Reyhan İpek Sıdıka").Split(' ');

    private static readonly string[] Men =
        ("Mehmet Ahmet Ali Hasan Hüseyin Mustafa İbrahim İsmail Osman Halil Süleyman Ömer Yusuf Ramazan Recep Musa Veli Cemal Kemal Salih "
        + "Durmuş Dursun Satılmış Bekir Hamza İdris Rüstem Duran Kadir Rıza Şaban Yakup İlyas Selim Murat Niyazi Şükrü Cafer Haydar Kazım "
        + "Nuri Hayri Sabri Fikret Necati Rasim Tahir Vahit Zeki Arif Bayram Cuma Yaşar Orhan Tevfik Hilmi Nazım Sefer Tuncer Emin").Split(' ');

    // Twenty-five trades, each with these ten words in front, are exactly the 250 households.
    private static readonly string[] Words = { "", "Kara", "Sarı", "Uzun", "Koca", "Küçük", "İnce", "Kıvırcık", "Güleç", "Eski" };

    private static readonly (string Of, string Plural)[] Trades =
    {
        ("Demircinin", "Demirciler"), ("Değirmencinin", "Değirmenciler"), ("Fırıncının", "Fırıncılar"), ("Çobanın", "Çobanlar"),
        ("Terzinin", "Terziler"), ("Marangozun", "Marangozlar"), ("Balıkçının", "Balıkçılar"), ("Hancının", "Hancılar"),
        ("Nalbantın", "Nalbantlar"), ("Semercinin", "Semerciler"), ("Kalaycının", "Kalaycılar"), ("Bakırcının", "Bakırcılar"),
        ("Çömlekçinin", "Çömlekçiler"), ("Sepetçinin", "Sepetçiler"), ("Bostancının", "Bostancılar"), ("Bağcının", "Bağcılar"),
        ("Arıcının", "Arıcılar"), ("Sütçünün", "Sütçüler"), ("Kasabın", "Kasaplar"), ("Berberin", "Berberler"),
        ("Saracın", "Saraçlar"), ("Yorgancının", "Yorgancılar"), ("Oduncunun", "Oduncular"), ("Kömürcünün", "Kömürcüler"),
        ("Dokumacının", "Dokumacılar")
    };

    /// <summary>The nickname of a household, for the name of a member: "Kara Demircinin".</summary>
    public static string Of(int nickname) => With(nickname, Trades[nickname / Words.Length].Of);

    /// <summary>The nickname for all of them: "Kara Demirciler".</summary>
    public static string Plural(int nickname) => With(nickname, Trades[nickname / Words.Length].Plural);

    private static string With(int nickname, string trade) => $"{Words[nickname % Words.Length]} {trade}".TrimStart();

    /// <summary>Everybody with their family, and the nickname of each household.</summary>
    public static (IReadOnlyList<BigVillager> People, int[] Nicknames) Settle(Random random, Traits[] traits, int[] importance)
    {
        const int size = BigVillage.HouseholdSize;
        int[] nicknames = Enumerable.Range(0, Trades.Length * Words.Length).ToArray();
        random.Shuffle(nicknames);

        var people = new List<BigVillager>(traits.Length);
        for (int first = 0; first < traits.Length; first += size)
        {
            Member[] home = Home(random);
            // The headman is a grown-up: the first of a home always is.
            int[] places = Enumerable.Range(first, size).ToArray();
            if (places.Contains(BigVillage.Headman))
                (places[0], places[BigVillage.Headman - first]) = (places[BigVillage.Headman - first], places[0]);

            var used = new HashSet<string>();
            var own = new BigVillager[size];
            for (int i = 0; i < size; i++)
            {
                string[] names = home[i].IsWoman ? Women : Men;
                string name;
                do
                    name = names[random.Next(names.Length)];
                while (!used.Add(name));
                int place = places[i];
                own[place - first] = new BigVillager(place, name, home[i].IsWoman, home[i].Age, home[i].Spouse is int spouse ? places[spouse] : null,
                    home[i].Parents.Select(parent => places[parent]).ToArray(), traits[place], importance[place]);
            }
            people.AddRange(own);
        }
        return (people, nicknames);
    }

    /// <summary>A member of a household; the numbers are places in the household.</summary>
    private sealed record Member(bool IsWoman, int Age, int? Spouse, params int[] Parents);

    private static Member[] Home(Random random)
    {
        bool Either() => random.Next(2) == 0;
        // In half of the homes the wife is the first.
        bool wifeFirst = Either();
        int kind = random.Next(100);
        if (kind < 20)
        {
            // An old couple with a grown-up child and the husband or wife of that child.
            int old = random.Next(62, 79), grown = old - random.Next(22, 34);
            bool isDaughter = Either();
            return new[]
            {
                new Member(wifeFirst, old, 1), new Member(!wifeFirst, old + random.Next(-4, 4), 0),
                new Member(isDaughter, grown, 3, 0, 1), new Member(!isDaughter, grown + random.Next(-4, 5), 2)
            };
        }

        int age = random.Next(38, 56), youngest = age - 5;
        int Child() => random.Next(14, Math.Min(youngest - 18, 30) + 1);
        // One parent of one of them, or a second child.
        bool hasGrandparent = kind < 45;
        var grandparent = new Member(random.Next(3) > 0, age + random.Next(20, 31), null);
        return new[]
        {
            hasGrandparent ? new Member(wifeFirst, age, 1, 3) : new Member(wifeFirst, age, 1), new Member(!wifeFirst, age + random.Next(-5, 6), 0),
            new Member(Either(), Child(), null, 0, 1), hasGrandparent ? grandparent : new Member(Either(), Child(), null, 0, 1)
        };
    }
}
