using System.Globalization;
using Lafebe.Village;

namespace Lafebe.Demo;

/// <summary>Where everybody stands on the page. Chosen so that no two lines cross.</summary>
public static class VillageMap
{
    public const int Width = 900;
    public const int Height = 740;

    /// <summary>Lines end this far from the middle of a villager.</summary>
    private const double Gap = 34;

    /// <summary>Lines that come from below end before the name under the villager.</summary>
    private const double GapBelow = 110;

    /// <summary>The same for Duran, who usually has "would lie" under the name as well.</summary>
    private const double GapBelowDuran = 145;

    private const double ArrowLength = 20;
    private const double ArrowHalfWidth = 8;

    /// <summary>The distance between two talks along the same line.</summary>
    private const double Lane = 8;

    public readonly record struct Point(double X, double Y);

    /// <summary>One talk drawn beside the line between the two people.</summary>
    public sealed record Arrow(Talk Talk, Point From, Point To, string Head);

    private static readonly Dictionary<string, Point> Places = new()
    {
        [VillageData.Halil] = new(85, 55),
        [VillageData.Zeynep] = new(173, 262),
        [VillageData.Rustem] = new(689, 70),
        [VillageData.Nazli] = new(601, 271),
        [VillageData.Cemal] = new(317, 520),
        [VillageData.Duran] = new(817, 365),
        [VillageData.Asiye] = new(707, 665),
        [VillageData.Idris] = new(80, 623),
        [VillageData.Veli] = new(571, 501),
        [VillageData.Hatice] = new(387, 361)
    };

    /// <summary>Where the stranger stands to talk to somebody: close by and not on a line.</summary>
    private static readonly Dictionary<string, Point> Beside = new()
    {
        [VillageData.Halil] = new(190, 125),
        [VillageData.Zeynep] = new(255, 170),
        [VillageData.Rustem] = new(580, 140),
        [VillageData.Nazli] = new(420, 165),
        [VillageData.Cemal] = new(435, 472),
        [VillageData.Duran] = new(862, 245),
        [VillageData.Asiye] = new(832, 645),
        [VillageData.Idris] = new(185, 695),
        [VillageData.Veli] = new(448, 540),
        [VillageData.Hatice] = new(265, 402)
    };

    public static Point PlaceOf(string personId) => Places[personId];

    /// <summary>Where the stranger stands to talk to this villager.</summary>
    public static Point StrangerBeside(string villagerId) => Beside[villagerId];

    /// <summary>Whether the name stands beside the mark, because the lines leave downwards.</summary>
    public static bool HasLabelBeside(string villagerId) => villagerId == VillageData.Rustem;

    /// <summary>One arrow per talk that is for or against the claim being followed. Those between the same two people lie beside each other.</summary>
    public static IReadOnlyList<Arrow> Arrows(IEnumerable<Talk> talks)
    {
        var used = new Dictionary<(string, string), int>();
        var arrows = new List<Arrow>();
        foreach (Talk talk in talks.Where(talk => talk.Bearing != Bearing.Beside))
        {
            int before = used.GetValueOrDefault((talk.SpeakerId, talk.ListenerId));
            used[(talk.SpeakerId, talk.ListenerId)] = before + 1;

            Point to = PlaceOf(talk.ListenerId);
            Point from = talk.SpeakerId == VillageData.Player ? StrangerBeside(talk.ListenerId) : PlaceOf(talk.SpeakerId);
            double length = Math.Sqrt(Math.Pow(to.X - from.X, 2) + Math.Pow(to.Y - from.Y, 2));
            double x = (to.X - from.X) / length, y = (to.Y - from.Y) / length;

            // Always on the same side as seen by the speaker, so the two directions never meet.
            double side = Lane * (0.75 + 2 * before);
            Point At(double along, double across) =>
                new(from.X + x * along - y * (side + across), from.Y + y * along + x * (side + across));

            bool meetsName = y < -0.75 && !HasLabelBeside(talk.ListenerId);
            double end = length - (meetsName ? Math.Min(talk.ListenerId == VillageData.Duran ? GapBelowDuran : GapBelow, length * 0.55) : Gap);
            Point tip = At(end, 0);
            Point left = At(end - ArrowLength, -ArrowHalfWidth);
            Point right = At(end - ArrowLength, ArrowHalfWidth);
            arrows.Add(new Arrow(talk, At(Gap, 0), At(end - ArrowLength, 0),
                $"{Text(tip)} {Text(left)} {Text(right)}"));
        }
        return arrows;
    }

    /// <summary>What the stranger said, as far as there is an arrow for it; each needs a label where it starts.</summary>
    public static IEnumerable<Talk> StrangerTalks(IEnumerable<Talk> talks) =>
        Arrows(talks).Select(arrow => arrow.Talk).Where(talk => talk.SpeakerId == VillageData.Player);

    /// <summary>A number the browser understands in every language.</summary>
    public static string Text(double number) => number.ToString("0.#", CultureInfo.InvariantCulture);

    public static string Percent(double part, double whole) => Text(100 * part / whole) + "%";

    private static string Text(Point point) => $"{Text(point.X)},{Text(point.Y)}";
}
