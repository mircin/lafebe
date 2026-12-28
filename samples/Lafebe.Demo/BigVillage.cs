using Lafebe.Village;

namespace Lafebe.Demo;

/// <summary>What somebody is to another member of their household.</summary>
public enum Kin
{
    Spouse, Parent, Child, Sibling, Grandparent, Grandchild, ParentInLaw, ChildInLaw
}

/// <summary>
/// Somebody in the big village. The number is their place in <see cref="BigVillage.People"/>; so are those of the husband
/// or wife and of the parents, as far as they live in the same household.
/// </summary>
public sealed record BigVillager(int Index, string FirstName, bool IsWoman, int Age, int? Spouse, IReadOnlyList<int> Parents,
    Traits Traits, int Importance)
{
    public int Household => Index / BigVillage.HouseholdSize;
    public int Neighbourhood => Index / BigVillage.NeighbourhoodSize;

    /// <summary>The id for the engine.</summary>
    public string Id => "k" + Index;
}

/// <summary>Two people who talk to each other.</summary>
public readonly record struct BigTie(int First, int Second);

/// <summary>What one person feels about another, 0-100.</summary>
public readonly record struct BigFeeling(int From, int To, int Trust, int Affection);

/// <summary>
/// A village of a thousand people, made from a number: the same number always makes the same village. People live in
/// households of four and in ten neighbourhoods. They know their household, some neighbours and sometimes somebody far away.
/// </summary>
public sealed class BigVillage
{
    public const int Size = 1000;
    public const int HouseholdSize = 4;
    public const int NeighbourhoodSize = 100;

    /// <summary>The village the page starts with.</summary>
    public const int FirstSeed = 7;

    // Whom the visitor talks to when they choose nobody.
    private const int UsualListener = 12;

    private readonly int[] _households;
    private readonly List<int>[] _acquaintances;

    public BigVillage(int seed = FirstSeed)
    {
        Seed = seed;
        var random = new Random(seed);
        (X, Y) = Places(random);
        List<(BigTie Tie, TieKind Kind)> ties = TiesOf(random);
        Ties = ties.Select(one => one.Tie).ToList();
        _acquaintances = Enumerable.Range(0, Size).Select(_ => new List<int>()).ToArray();
        foreach (BigTie tie in Ties)
        {
            _acquaintances[tie.First].Add(tie.Second);
            _acquaintances[tie.Second].Add(tie.First);
        }

        var traits = new Traits[Size];
        for (int i = 0; i < Size; i++)
        {
            traits[i] = new Traits
            {
                Skepticism = Around(50, 50, random), Stubbornness = Around(50, 50, random), Anger = Around(45, 45, random),
                Talkativeness = Around(50, 50, random), Pride = Around(50, 50, random), Honesty = Around(60, 40, random)
            };
        }

        var feelings = new List<BigFeeling>(2 * ties.Count);
        foreach (var (tie, kind) in ties)
        {
            BigFeeling Feeling(int from, int to)
            {
                int trust = kind switch
                {
                    TieKind.Household => Around(80, 20, random),
                    TieKind.Neighbour => Around(60, 40, random),
                    _ => Around(50, 40, random)
                };
                return new BigFeeling(from, to, trust, kind == TieKind.Household ? Around(80, 20, random) : Around(55, 45, random));
            }
            feelings.Add(Feeling(tie.First, tie.Second));
            feelings.Add(Feeling(tie.Second, tie.First));
        }
        Feelings = feelings;

        int[] importance = Enumerable.Range(0, Size).Select(_ => Around(50, 45, random)).ToArray();
        // Names have their own numbers: another list of names leaves the village as it is.
        (People, _households) = BigVillageNames.Settle(new Random(seed ^ 0x5eed), traits, importance);
    }

    public int Seed { get; }

    public IReadOnlyList<BigVillager> People { get; }

    /// <summary>Where everybody lives on a square map, from 0 to 1.</summary>
    public IReadOnlyList<double> X { get; }

    /// <inheritdoc cref="X"/>
    public IReadOnlyList<double> Y { get; }

    public IReadOnlyList<BigTie> Ties { get; }

    public IReadOnlyList<BigFeeling> Feelings { get; }

    /// <summary>The headman, whom the ready rumors are about.</summary>
    public const int Headman = Size - 50;

    /// <summary>Whom a rumor about somebody is told first, unless the visitor chooses: never the one it is about.</summary>
    public static int ListenerFor(int subject) => subject == UsualListener ? UsualListener + 1 : UsualListener;

    /// <summary>The people somebody talks to.</summary>
    public IReadOnlyList<int> Acquaintances(int person) => _acquaintances[person];

    /// <summary>The name with that of the household, such as "Kara Demircinin Halil". Nobody else has the same.</summary>
    public string NameOf(int person) => $"{BigVillageNames.Of(_households[People[person].Household])} {People[person].FirstName}";

    /// <summary>The name of a household, such as "Kara Demirciler".</summary>
    public string HouseholdOf(int person) => BigVillageNames.Plural(_households[People[person].Household]);

    /// <summary>The other members of the household and what they are to this one.</summary>
    public IReadOnlyList<(int Person, Kin Kin)> FamilyOf(int person)
    {
        int first = People[person].Household * HouseholdSize;
        return Enumerable.Range(first, HouseholdSize).Where(other => other != person).Select(other => (other, KinOf(person, other)))
            .OrderByDescending(one => People[one.other].Age).ToList();
    }

    private Kin KinOf(int person, int other)
    {
        BigVillager one = People[person], two = People[other];
        bool IsParent(int parent, BigVillager child) => child.Parents.Contains(parent);
        return one.Spouse == other ? Kin.Spouse
            : IsParent(other, one) ? Kin.Parent
            : IsParent(person, two) ? Kin.Child
            : one.Parents.Intersect(two.Parents).Any() ? Kin.Sibling
            : one.Parents.Any(parent => IsParent(other, People[parent])) ? Kin.Grandparent
            : two.Parents.Any(parent => IsParent(person, People[parent])) ? Kin.Grandchild
            : one.Spouse is int spouse && IsParent(other, People[spouse]) ? Kin.ParentInLaw
            : Kin.ChildInLaw;
    }

    /// <summary>
    /// Everybody whose name contains all these words, small letters and Turkish ones aside, in the order of the village.
    /// The headman is also found by that word.
    /// </summary>
    public IReadOnlyList<int> Find(string words)
    {
        string[] parts = words.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(OwnRumor.Letters).Where(part => part != "").ToArray();
        if (parts.Length == 0)
            return Array.Empty<int>();
        _searched ??= Enumerable.Range(0, Size).Select(person => (NameOf(person) + (person == Headman ? " muhtar headman" : ""))
            .Split(' ').Select(OwnRumor.Letters).ToArray()).ToArray();
        return Enumerable.Range(0, Size).Where(person => parts.All(part => _searched[person].Any(word => word.StartsWith(part, StringComparison.Ordinal))))
            .ToList();
    }

    private string[][]? _searched;

    /// <summary>The village for the engine, in which nobody has heard anything.</summary>
    public KnowledgeWorld NewWorld(EngineSettings? settings = null)
    {
        var world = new KnowledgeWorld(settings, Seed);
        foreach (BigVillager person in People)
            world.AddPerson(person.Id, person.Traits);
        foreach (BigTie tie in Ties)
            world.AddRelationship(People[tie.First].Id, People[tie.Second].Id);
        foreach (BigFeeling feeling in Feelings)
        {
            world.SetTrust(People[feeling.From].Id, People[feeling.To].Id, feeling.Trust);
            world.SetAffection(People[feeling.From].Id, People[feeling.To].Id, feeling.Affection);
        }
        return world;
    }

    private enum TieKind { Household, Neighbour, FarAway }

    private static (double[] X, double[] Y) Places(Random random)
    {
        const int neighbourhoods = Size / NeighbourhoodSize;
        double[] x = new double[Size], y = new double[Size];
        double homeX = 0, homeY = 0;
        for (int i = 0; i < Size; i++)
        {
            if (i % HouseholdSize == 0)
            {
                // One neighbourhood in the middle, the others around it.
                int neighbourhood = i / NeighbourhoodSize;
                double angle = 2 * Math.PI * neighbourhood / (neighbourhoods - 1), away = neighbourhood == neighbourhoods - 1 ? 0 : 0.36;
                double turn = random.NextDouble() * 2 * Math.PI, distance = 0.115 * Math.Sqrt(random.NextDouble());
                homeX = 0.5 + away * Math.Cos(angle) + distance * Math.Cos(turn);
                homeY = 0.5 + away * Math.Sin(angle) + distance * Math.Sin(turn);
            }
            x[i] = homeX + (random.NextDouble() - .5) * .012;
            y[i] = homeY + (random.NextDouble() - .5) * .012;
        }
        return (x, y);
    }

    private List<(BigTie, TieKind)> TiesOf(Random random)
    {
        var ties = new List<(BigTie, TieKind)>();
        var known = new HashSet<(int, int)>();
        void Add(int one, int other, TieKind kind)
        {
            var pair = (Math.Min(one, other), Math.Max(one, other));
            if (one != other && known.Add(pair))
                ties.Add((new BigTie(pair.Item1, pair.Item2), kind));
        }

        const int near = 12;
        var nearest = new int[near];
        var distances = new double[near];
        int[] byX = Enumerable.Range(0, Size).OrderBy(person => X[person]).ToArray(), placeOf = new int[Size];
        for (int place = 0; place < Size; place++)
            placeOf[byX[place]] = place;
        for (int i = 0; i < Size; i++)
        {
            for (int j = i + 1; j < (i / HouseholdSize + 1) * HouseholdSize; j++)
                Add(i, j, TieKind.Household);

            // Two of the twelve nearest people from other households.
            FindNearest(placeOf[i], byX, nearest, distances);
            foreach (int neighbour in nearest.Select(person => (person, order: random.Next())).ToArray().OrderBy(one => one.order).Take(2).Select(one => one.person))
                Add(i, neighbour, TieKind.Neighbour);
            if (random.Next(100) < 25)
                Add(i, random.Next(Size), TieKind.FarAway);
        }
        return ties;
    }

    /// <param name="byX">Everybody from left to right.</param>
    /// <param name="place">Where this person is in that row.</param>
    private void FindNearest(int place, int[] byX, int[] nearest, double[] distances)
    {
        int count = 0, person = byX[place], home = person / HouseholdSize;
        double x = X[person], y = Y[person];

        // Comparing everybody with everybody takes most of a second in a browser. False when all further on this side are too far.
        bool Try(int at)
        {
            int other = byX[at];
            double dx = x - X[other], dy = y - Y[other], distance = dx * dx + dy * dy;
            bool isFull = count == nearest.Length;
            if (isFull && dx * dx > distances[count - 1])
                return false;
            if (other / HouseholdSize == home || (isFull && distance >= distances[count - 1]))
                return true;
            int to = isFull ? count - 1 : count++;
            for (; to > 0 && distances[to - 1] > distance; to--)
                (distances[to], nearest[to]) = (distances[to - 1], nearest[to - 1]);
            (distances[to], nearest[to]) = (distance, other);
            return true;
        }

        bool goLeft = true, goRight = true;
        for (int step = 1; goLeft || goRight; step++)
        {
            goLeft = goLeft && place - step >= 0 && Try(place - step);
            goRight = goRight && place + step < Size && Try(place + step);
        }
    }

    // Most are near the middle, few at the ends.
    private static int Around(int middle, int spread, Random random) =>
        Math.Clamp((int)(middle + spread * (random.NextDouble() + random.NextDouble() + random.NextDouble() - 1.5) / 1.5), 0, 100);
}
