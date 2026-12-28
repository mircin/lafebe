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
    /// no rule speaks of stays 50. Everything after a # is ignored.
    /// </summary>
    public sealed class StatSheet
    {
        private const string Form = "Stubbornness = willpower 1..20 or class Thief: Dishonest, Pride = 70";

        private static readonly Regex Range = new Regex(@"^(?<stat>.*\S)\s+(?<min>-?[0-9]+)\s*\.\.\s*(?<max>-?[0-9]+)(?<reversed>\s+reversed)?$",
            RegexOptions.CultureInvariant);

        private readonly List<(int Trait, string Stat, int Min, int Max, bool Reversed)> _rules = new List<(int, string, int, int, bool)>();
        private readonly List<(string Group, string Value, Dictionary<int, int> Numbers)> _groupRules = new List<(string, string, Dictionary<int, int>)>();
        private readonly List<string> _stats = new List<string>(), _groups = new List<string>();

        private StatSheet()
        {
        }

        /// <summary>The names of all stats that the rules need, in the order of the text.</summary>
        public IReadOnlyList<string> Stats => _stats;

        /// <summary>The names of all groups that the rules need, such as "class", in the order of the text.</summary>
        public IReadOnlyList<string> Groups => _groups;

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

            var known = new HashSet<(string, string)>();
            foreach (var (number, group, values, content) in groupLines)
            {
                Dictionary<int, int> numbers = types.Read(number, content);
                foreach (string part in values.Split(','))
                {
                    string value = part.Trim();
                    if (value.Length == 0)
                        throw EngineSettings.Wrong(number, $"there is nothing between two commas behind '{group}'.");
                    if (!known.Add((group, value)))
                        throw EngineSettings.Wrong(number, $"'{group} {value}' was already described further up.");
                    sheet._groupRules.Add((group, value, numbers));
                }
                if (!sheet._groups.Contains(group))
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
            foreach (string group in _groups)
            {
                if (groups == null || !groups.ContainsKey(group))
                    throw new ArgumentException($"The rules need to know the {group}.", nameof(groups));
            }

            var traits = new Traits();
            foreach (var (group, value, numbers) in _groupRules)
            {
                if (groups![group] != value)
                    continue;
                foreach (var set in numbers)
                    TraitSheet.AllTraits[set.Key].Set(traits, set.Value);
            }
            foreach (var (trait, stat, min, max, reversed) in _rules)
            {
                if (!stats.TryGetValue(stat, out int value))
                    throw new ArgumentException($"The rules need the stat '{stat}'.", nameof(stats));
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

            string name = line.Substring(0, equals).Trim(), stat = range.Groups["stat"].Value;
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
            if (!_stats.Contains(stat))
                _stats.Add(stat);
        }
    }
}
