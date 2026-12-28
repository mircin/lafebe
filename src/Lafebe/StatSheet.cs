using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Lafebe
{
    /// <summary>
    /// Rules that turn the stats of your own game into traits, read from a text that anybody can edit. You write them once,
    /// and they work for every character.
    /// <code>
    /// Stubbornness = willpower 1..20
    /// Anger = patience 1..20 reversed
    /// class Thief: Dishonest, Quiet
    /// class Priest, Monk: Honest, Pride = 30
    /// </code>
    /// The first kind of line takes a trait from a stat and names the lowest and the highest value the stat can have. With
    /// <c>reversed</c> the lowest value gives 100. The second kind is for what is not a number: a word of your own such as
    /// class, job or faction, then one or more values, and behind the colon types and single numbers as in a
    /// <see cref="TraitSheet"/>. Lines that begin with <c>type</c> describe types, as there.
    /// A stat counts more than such a group, and of two groups that both fit the line further down counts more. A trait that
    /// no rule speaks of stays 50. Capital letters do not matter in the names of stats, groups and their values. Everything
    /// after a # is ignored.
    /// </summary>
    public sealed class StatSheet
    {
        private const string Form = "Stubbornness = willpower 1..20 or class Thief: Dishonest, Pride = 70";

        private static readonly Regex Range = new Regex(@"^(?<stat>.*\S)\s+(?<min>-?[0-9]+)\s*\.\.\s*(?<max>-?[0-9]+)(?<reversed>\s+reversed)?$",
            RegexOptions.CultureInvariant);

        private readonly List<(int Trait, string Stat, int Min, int Max, bool Reversed)> _rules = new List<(int, string, int, int, bool)>();
        private readonly List<(string Group, string Value, Dictionary<int, int> Numbers)> _groupRules = new List<(string, string, Dictionary<int, int>)>();
        private readonly List<string> _stats = new List<string>(), _groups = new List<string>();
        // The line that names a stat or a group first, for messages.
        private readonly Dictionary<string, int> _statLines = NewLines(), _groupLines = NewLines();

        private StatSheet()
        {
        }

        /// <summary>The names of all stats that the rules need, in the order of the text.</summary>
        public IReadOnlyList<string> Stats => _stats;

        /// <summary>The names of all groups that the rules need, such as "class", in the order of the text.</summary>
        public IReadOnlyList<string> Groups => _groups;

        /// <summary>
        /// The values that the rules know for one of the <see cref="Groups"/>, such as "Thief" for "class". Compare them with
        /// those of your game: a value that is spelled differently changes nothing, and the engine cannot tell you.
        /// </summary>
        /// <exception cref="KeyNotFoundException">The rules have no such group.</exception>
        public IReadOnlyList<string> ValuesOf(string group)
        {
            if (group == null)
                throw new ArgumentNullException(nameof(group));
            if (!_groupLines.ContainsKey(group))
                throw new KeyNotFoundException($"The rules have no group '{group}'.");
            return _groupRules.FindAll(rule => IsSame(rule.Group, group)).ConvertAll(rule => rule.Value);
        }

        private static Dictionary<string, int> NewLines() => new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        private static bool IsSame(string one, string other) => one.Equals(other, StringComparison.OrdinalIgnoreCase);

        /// <summary>What the game says about a name, whatever its capital letters.</summary>
        private static bool Find<T>(IReadOnlyDictionary<string, T> given, string name, out T value)
        {
            if (given.TryGetValue(name, out value!))
                return true;
            foreach (var one in given)
            {
                if (IsSame(one.Key, name))
                {
                    value = one.Value;
                    return true;
                }
            }
            return false;
        }

        // With one space where there are several.
        private static string Plain(string words) => string.Join(" ", words.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

        /// <summary>Reads the text.</summary>
        /// <exception cref="FormatException">A line is wrong. The message says which one and why.</exception>
        public static StatSheet Parse(string text)
        {
            if (text == null)
                throw new ArgumentNullException(nameof(text));

            SheetTypes types = TraitSheet.NewTypes();
            var sheet = new StatSheet();
            var groupLines = new List<(int Number, string Group, string Values, string Content)>();
            foreach (var (number, line) in EngineSettings.LinesOf(text))
            {
                int colon = line.IndexOf(':');
                if (colon < 0)
                {
                    sheet.ReadStat(number, line);
                    continue;
                }

                string who = line.Substring(0, colon).Trim(), content = line.Substring(colon + 1);
                if (types.ReadType(number, who, content))
                    continue;
                string group = who.Split((char[]?)null)[0], values = who.Substring(group.Length).Trim();
                if (values.Length == 0 || who.Contains("=") || content.Trim().Length == 0)
                    throw EngineSettings.Wrong(number, $"'{line}' is not of the form {Form}.");
                groupLines.Add((number, group, values, content));
            }

            var known = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var (number, group, values, content) in groupLines)
            {
                Dictionary<int, int> numbers = types.Read(number, content);
                if (values.IndexOf(';') >= 0)
                    throw EngineSettings.Wrong(number, $"put commas between several values, not a semicolon as in '{values}'.");
                foreach (string part in values.Split(','))
                {
                    string value = Plain(part);
                    if (value.Length == 0)
                        throw EngineSettings.Wrong(number, $"there is nothing between two commas behind '{group}'.");
                    if (!known.Add(group + " " + value))
                        throw EngineSettings.Wrong(number, $"'{group} {value}' was already described further up.");
                    sheet._groupRules.Add((group, value, numbers));
                }
                if (sheet._groupLines.TryAdd(group, number))
                    sheet._groups.Add(group);
            }
            return sheet;
        }

        /// <summary>The traits of a character with these stats.</summary>
        /// <param name="stats">The stats by name. Those that no rule needs are ignored.</param>
        /// <param name="groups">
        /// What the character is, such as "Thief" for "class". A value that no rule speaks of changes nothing. Not needed if
        /// the text has no such rules.
        /// </param>
        /// <exception cref="ArgumentException">Something is missing that a rule needs, or a stat is outside its range.</exception>
        public Traits TraitsOf(IReadOnlyDictionary<string, int> stats, IReadOnlyDictionary<string, string>? groups = null)
        {
            if (stats == null)
                throw new ArgumentNullException(nameof(stats));
            var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (string group in _groups)
            {
                if (groups == null || !Find(groups, group, out string value) || value == null)
                    throw new ArgumentException($"The rules need to know the '{group}' of the character, because of line {_groupLines[group]}.", nameof(groups));
                values.Add(group, Plain(value));
            }

            var traits = new Traits();
            foreach (var (group, value, numbers) in _groupRules)
            {
                if (!IsSame(values[group], value))
                    continue;
                foreach (var set in numbers)
                    TraitSheet.AllTraits[set.Key].Set(traits, set.Value);
            }
            foreach (var (trait, stat, min, max, reversed) in _rules)
            {
                if (!Find(stats, stat, out int value))
                    throw new ArgumentException($"The rules need the stat '{stat}', because of line {_statLines[stat]}.", nameof(stats));
                if (value < min || value > max)
                    throw new ArgumentOutOfRangeException(nameof(stats), value, $"The stat '{stat}' must be between {min} and {max}, as the rules say.");
                TraitSheet.AllTraits[trait].Set(traits, StatConverter.ToPercent(value, min, max, reversed));
            }
            return traits;
        }

        private void ReadStat(int number, string line)
        {
            int equals = line.IndexOf('=');
            Match range = Range.Match(equals < 0 ? "" : line.Substring(equals + 1).Trim());
            if (!range.Success)
                throw EngineSettings.Wrong(number, $"'{line}' is not of the form {Form}.");

            string name = line.Substring(0, equals).Trim(), stat = Plain(range.Groups["stat"].Value);
            if (stat.Contains("..") || stat.IndexOfAny(new[] { ',', ';', '=' }) >= 0)
                throw EngineSettings.Wrong(number, $"'{line}' has more than one range. Every trait has a line of its own.");
            int trait = Array.FindIndex(TraitSheet.AllTraits, one => one.Name == name);
            if (trait < 0)
                throw EngineSettings.Wrong(number, $"there is no trait '{name}'. The traits are {string.Join(", ", Array.ConvertAll(TraitSheet.AllTraits, one => one.Name))}.");
            if (_rules.Exists(rule => rule.Trait == trait))
                throw EngineSettings.Wrong(number, $"{name} already comes from a stat further up.");
            if (!int.TryParse(range.Groups["min"].Value, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int min)
                || !int.TryParse(range.Groups["max"].Value, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int max))
                throw EngineSettings.Wrong(number, $"a number in '{line}' is too large.");
            if (min >= max)
                throw EngineSettings.Wrong(number, $"the lower number comes first. If a high {stat} means little {name}, write 'reversed' at the end.");

            _rules.Add((trait, stat, min, max, range.Groups["reversed"].Success));
            if (_statLines.TryAdd(stat, number))
                _stats.Add(stat);
        }
    }
}
