using Lafebe;

// Plays thousands of random worlds and checks three promises. Start it with -c Release.
// 1. No leak: the text of a character contains a claim only if this program saw that character learn it.
//    Who learned what is written down here, from the outside, and not asked from the engine.
// 2. Saving: a world that is saved and loaded every day goes on exactly like one that never was.
// 3. Damaged saves: a save with random damage gives a FormatException or a world that works, never another error.

const int Worlds = 5000;
const int Days = 12;
const int DamagedSavesPerWorld = 20;

long texts = 0, withheld = 0, leaks = 0, lies = 0, reloads = 0, differences = 0, damaged = 0, refused = 0, crashes = 0;

Parallel.For(0, Worlds, seed =>
{
    var random = new Random(seed);
    int people = random.Next(4, 13);
    int claims = random.Next(3, 11);
    KnowledgeWorld world = Create(random, seed, people, claims);
    KnowledgeWorld reloaded = Reload(world);
    var learned = new HashSet<(string Person, string Claim)>();

    for (int day = 0; day < Days; day++)
    {
        foreach (Telling telling in world.AdvanceDay(day))
        {
            learned.Add((telling.ListenerId, telling.ClaimId));
            if (telling.DeniedClaimId != null)
                learned.Add((telling.ListenerId, telling.DeniedClaimId));
            if (telling.IsLie)
                Interlocked.Increment(ref lies);
        }
        reloaded.AdvanceDay(day);

        // The game interferes: somebody says something, sees proof or gets a belief.
        string person = Person(random.Next(people));
        string other = Person(random.Next(people));
        string claim = Claim(random.Next(claims));
        int strength = random.Next(1, 101);
        switch (random.Next(4))
        {
            case 0 when person != other:
                world.Tell(person, other, claim, day);
                reloaded.Tell(person, other, claim, day);
                learned.Add((other, claim));
                break;
            case 1:
                world.ShowProof(person, claim);
                reloaded.ShowProof(person, claim);
                learned.Add((person, claim));
                break;
            case 2:
                world.SetBelief(person, claim, strength);
                reloaded.SetBelief(person, claim, strength);
                learned.Add((person, claim));
                break;
        }

        for (int i = 0; i < people; i++)
        {
            string text = world.DescribeCharacter(Person(i));
            Interlocked.Increment(ref texts);
            if (text != reloaded.DescribeCharacter(Person(i)))
                Interlocked.Increment(ref differences);
            for (int j = 0; j < claims; j++)
            {
                if (learned.Contains((Person(i), Claim(j))))
                    continue;
                Interlocked.Increment(ref withheld);
                if (text.Contains(Sentence(j)))
                    Interlocked.Increment(ref leaks);
            }
        }

        if (world.Save() != reloaded.Save())
            Interlocked.Increment(ref differences);
        reloaded = Reload(reloaded);
        Interlocked.Increment(ref reloads);
    }

    string saved = world.Save();
    for (int i = 0; i < DamagedSavesPerWorld; i++)
    {
        Interlocked.Increment(ref damaged);
        try
        {
            KnowledgeWorld survivor = KnowledgeWorld.Load(Damage(random, saved));
            survivor.AdvanceDay(int.MaxValue);
            Reload(survivor);
        }
        catch (FormatException)
        {
            Interlocked.Increment(ref refused);
        }
        catch (Exception error)
        {
            Interlocked.Increment(ref crashes);
            Console.Error.WriteLine($"World {seed}: {error.GetType().Name}: {error.Message}");
        }
    }
});

Console.WriteLine(FormattableString.Invariant($"""
    {Worlds:N0} random worlds of 4 to 12 people, {Days} days each, {lies:N0} lies told

    | Check | Tried | Failed |
    |---|---:|---:|
    | A character text contains something the character never learned | {texts:N0} texts, {withheld:N0} unknown claims | {leaks:N0} |
    | A world that was saved and loaded goes on differently | {reloads:N0} reloads | {differences:N0} |
    | A damaged save crashes the engine | {damaged:N0} saves, {refused:N0} refused | {crashes:N0} |
    """));
return leaks + differences + crashes == 0 ? 0 : 1;

static KnowledgeWorld Create(Random random, int seed, int people, int claims)
{
    var world = new KnowledgeWorld(seed: seed);
    for (int i = 0; i < people; i++)
    {
        world.AddPerson(Person(i), new Traits
        {
            Skepticism = random.Next(101),
            Stubbornness = random.Next(101),
            Anger = random.Next(101),
            Talkativeness = random.Next(101),
            Pride = random.Next(101),
            Honesty = random.Next(101)
        });
        world.SetPersonText(Person(i), $"Name{i}", "You live in the town.");
    }

    for (int i = 0; i < people; i++)
    {
        for (int j = 0; j < people; j++)
        {
            if (i == j)
                continue;
            if (i < j && random.Next(3) == 0)
                world.AddRelationship(Person(i), Person(j));
            world.SetTrust(Person(i), Person(j), random.Next(101));
            world.SetAffection(Person(i), Person(j), random.Next(101));
        }
    }

    for (int i = 0; i < claims; i++)
    {
        world.AddClaim(Claim(i), $"topic{i / 2}", Person(random.Next(people)), random.Next(2) == 0 ? Tone.Good : Tone.Bad,
            exaggeration: random.Next(101), believability: random.Next(101));
        world.SetClaimText(Claim(i), Sentence(i));
        if (i % 2 == 1 && random.Next(3) > 0)
            world.AddContradiction(Claim(i), Claim(i - 1));
        if (random.Next(4) == 0)
            world.SetSecret(Claim(i), Person(random.Next(people)));
        world.SetImportance(Person(random.Next(people)), $"topic{i / 2}", random.Next(101));
    }
    return world;
}

static KnowledgeWorld Reload(KnowledgeWorld world)
{
    string saved = world.Save();
    KnowledgeWorld loaded = KnowledgeWorld.Load(saved);
    return loaded.Save() == saved ? loaded : throw new InvalidOperationException("Loading changed the world.");
}

// Cuts the text off, replaces a few characters or repeats a line.
static string Damage(Random random, string saved)
{
    int at = random.Next(saved.Length);
    switch (random.Next(3))
    {
        case 0:
            return saved[..at];
        case 1:
            const string characters = "0123456789-\" \n\\uabc\0";
            return saved[..at] + characters[random.Next(characters.Length)] + saved[Math.Min(saved.Length, at + random.Next(3))..];
        default:
            List<string> lines = saved.Split('\n').ToList();
            lines.Insert(random.Next(lines.Count), lines[random.Next(lines.Count)]);
            return string.Join('\n', lines);
    }
}

static string Person(int number) => $"person{number}";

static string Claim(int number) => $"claim{number}";

static string Sentence(int number) => $"Sentence number {number}.";
