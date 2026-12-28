using System.Diagnostics;
using Lafebe;

// Measures how long a day takes and how much memory it allocates in worlds of different sizes. Start it with -c Release.
// Every person talks to about 8 others. Half of the claims accuse somebody, the other half deny one accusation each.
// Every claim starts with one person, who tells it to all their acquaintances on day 0. Then 30 days pass.
// Nobody tires of telling, so that there is much to do on every day.

const int Days = 30;
const int AcquaintancesPerPerson = 8;

Run(people: 100, claims: 50); // Lets the runtime compile and optimize the code; not shown.

Console.WriteLine($".NET {Environment.Version}, {Environment.ProcessorCount} logical processors, {Days} days");
Console.WriteLine();
Console.WriteLine("| People | Claims | Average day | Slowest day | Memory per day | Tellings per day | One character text | Save | Load | Saved text |");
Console.WriteLine("|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|");
foreach (int people in new[] { 10, 100, 300, 1000 })
{
    foreach (int claims in new[] { 5, 50 })
        Console.WriteLine(Run(people, claims));
}

static string Run(int people, int claims)
{
    KnowledgeWorld world = Create(people, claims);

    var days = new List<double>();
    int tellings = 0;
    long before = GC.GetAllocatedBytesForCurrentThread();
    for (int day = 1; day <= Days; day++)
        days.Add(Time(() => tellings += world.AdvanceDay(day).Count));
    double memory = (GC.GetAllocatedBytesForCurrentThread() - before) / Days / 1024.0 / 1024.0; // used and thrown away

    int described = Math.Min(people, 100);
    double text = Time(() =>
    {
        for (int i = 0; i < described; i++)
            world.DescribeCharacter(Person(i));
    }) / described;

    string saved = "";
    double save = Time(() => saved = world.Save());
    double load = Time(() => KnowledgeWorld.Load(saved));
    return FormattableString.Invariant(
        $"| {people} | {claims} | {days.Average():0.00} ms | {days.Max():0.00} ms | {memory:0.00} MB | {tellings / Days} | {text:0.000} ms | {save:0.0} ms | {load:0.0} ms | {saved.Length / 1024.0:0} KB |");
}

static KnowledgeWorld Create(int people, int claims)
{
    var random = new Random(1);
    var world = new KnowledgeWorld(new EngineSettings { EagernessDays = 0, EagernessDropPerTeller = 0 }, seed: 1);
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
        world.SetPersonText(Person(i), $"Person {i}", "You live in the town.");
    }

    var acquaintances = new List<string>[people];
    for (int i = 0; i < people; i++)
        acquaintances[i] = new List<string>();
    for (int i = 0; i < people * AcquaintancesPerPerson / 2; i++)
    {
        int one = random.Next(people);
        int other = random.Next(people);
        if (one == other || acquaintances[one].Contains(Person(other)))
            continue;
        acquaintances[one].Add(Person(other));
        acquaintances[other].Add(Person(one));
        world.AddRelationship(Person(one), Person(other));
        foreach (var (from, to) in new[] { (one, other), (other, one) })
        {
            world.SetTrust(Person(from), Person(to), random.Next(101));
            world.SetAffection(Person(from), Person(to), random.Next(101));
        }
    }

    for (int i = 0; i < claims; i++)
    {
        bool denies = i % 2 == 1;
        string accused = Person(i / 2 % people);
        world.AddClaim(Claim(i), $"topic{i / 2}", accused, denies ? Tone.Good : Tone.Bad);
        world.SetClaimText(Claim(i), denies ? $"Claim {i - 1} is wrong." : $"{accused} did thing number {i}.");
        if (denies)
            world.AddContradiction(Claim(i), Claim(i - 1));

        int source = random.Next(people);
        foreach (string listener in acquaintances[source])
            world.Tell(Person(source), listener, Claim(i), day: 0);
    }
    return world;
}

static double Time(Action action)
{
    long start = Stopwatch.GetTimestamp();
    action();
    return Stopwatch.GetElapsedTime(start).TotalMilliseconds;
}

static string Person(int number) => $"person{number}";

static string Claim(int number) => $"claim{number}";
