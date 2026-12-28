using System;
using System.Collections.Generic;

namespace Lafebe
{
    /// <summary>
    /// The traits of many people, read from a text that anybody can edit, for example from a file next to your game.
    /// <code>
    /// type Grump: Anger = 80, Pride = 70
    /// Greta: Grump, Honesty = 20
    /// Tom: Gossip, Gullible
    /// </code>
    /// A line gives somebody types and single numbers. The names of <see cref="TraitPreset"/> are types from the start; a
    /// line that begins with <c>type</c> adds another one or changes one of them, wherever in the text it stands. A number
    /// of the person counts more than their types. What neither speaks of stays 50. Everything after a # is ignored.
    /// </summary>
    public sealed class TraitSheet
    {
        private const string TypeWord = "type";

        private static readonly (string Name, Func<Traits, int> Get, Action<Traits, int> Set)[] AllTraits =
        {
            (nameof(Traits.Skepticism), t => t.Skepticism, (t, value) => t.Skepticism = value),
            (nameof(Traits.Stubbornness), t => t.Stubbornness, (t, value) => t.Stubbornness = value),
            (nameof(Traits.Anger), t => t.Anger, (t, value) => t.Anger = value),
            (nameof(Traits.Honesty), t => t.Honesty, (t, value) => t.Honesty = value),
            (nameof(Traits.Talkativeness), t => t.Talkativeness, (t, value) => t.Talkativeness = value),
            (nameof(Traits.Pride), t => t.Pride, (t, value) => t.Pride = value)
        };

        private readonly Dictionary<string, Traits> _people = new Dictionary<string, Traits>();
        private readonly List<string> _names = new List<string>();

        private TraitSheet()
        {
        }

        /// <summary>Everybody in the text, in its order.</summary>
        public IReadOnlyList<string> Names => _names;

        /// <summary>The traits of somebody in the text. Changing them does not change the sheet.</summary>
        /// <exception cref="KeyNotFoundException">Nobody in the text has this name.</exception>
        public Traits this[string name] =>
            _people.TryGetValue(name, out Traits? traits) ? traits.Copy() : throw new KeyNotFoundException($"Nobody is called '{name}'.");

        /// <summary>Reads the text.</summary>
        /// <exception cref="FormatException">A line is wrong. The message says which one and why.</exception>
        public static TraitSheet Parse(string text)
        {
            if (text == null)
                throw new ArgumentNullException(nameof(text));

            var types = new Dictionary<string, Dictionary<int, int>>();
            foreach (TraitPreset preset in Enum.GetValues(typeof(TraitPreset)))
                types.Add(preset.ToString(), WhatIsSetBy(preset));

            var ownTypes = new HashSet<string>();
            var people = new List<(int Line, string Name, string Content)>();
            foreach (var (number, line) in EngineSettings.LinesOf(text))
            {
                int colon = line.IndexOf(':');
                string name = colon < 0 ? "" : line.Substring(0, colon).Trim();
                if (name.Length == 0)
                    throw EngineSettings.Wrong(number, $"'{line}' is not of the form Name: Gossip, Pride = 70.");
                string content = line.Substring(colon + 1);
                if (!IsType(name))
                {
                    people.Add((number, name, content));
                    continue;
                }

                name = name.Substring(TypeWord.Length).Trim();
                if (name.IndexOfAny(new[] { ',', '=' }) >= 0)
                    throw EngineSettings.Wrong(number, $"the name of a type cannot contain a comma or an equals sign, as '{name}' does.");
                if (!ownTypes.Add(name))
                    throw EngineSettings.Wrong(number, $"the type '{name}' was already described further up.");
                types[name] = ReadLine(number, content, null);
            }

            var sheet = new TraitSheet();
            foreach (var (number, name, content) in people)
            {
                var traits = new Traits();
                foreach (var trait in ReadLine(number, content, types))
                    AllTraits[trait.Key].Set(traits, trait.Value);
                if (!sheet._people.TryAdd(name, traits))
                    throw EngineSettings.Wrong(number, $"'{name}' was already described further up.");
                sheet._names.Add(name);
            }
            return sheet;
        }

        // Also "Type" or with a tab, or a slip of the pen would silently become a person.
        private static bool IsType(string name) => name.Length > TypeWord.Length && char.IsWhiteSpace(name[TypeWord.Length])
            && name.StartsWith(TypeWord, StringComparison.OrdinalIgnoreCase);

        private static Dictionary<int, int> WhatIsSetBy(TraitPreset preset)
        {
            Traits with = Traits.From(preset), without = new Traits();
            var set = new Dictionary<int, int>();
            for (int i = 0; i < AllTraits.Length; i++)
            {
                if (AllTraits[i].Get(with) != AllTraits[i].Get(without))
                    set.Add(i, AllTraits[i].Get(with));
            }
            return set;
        }

        // The types are those that can be used; null in the line of a type itself.
        private static Dictionary<int, int> ReadLine(int number, string content, Dictionary<string, Dictionary<int, int>>? types)
        {
            var own = new Dictionary<int, int>();
            var fromTypes = new Dictionary<int, (int Value, string Type)>();
            if (content.Trim().Length == 0)
                return own;

            foreach (string part in content.Split(','))
            {
                int equals = part.IndexOf('=');
                string name = (equals < 0 ? part : part.Substring(0, equals)).Trim();
                if (equals >= 0)
                {
                    int trait = Array.FindIndex(AllTraits, one => one.Name == name);
                    if (trait < 0)
                        throw EngineSettings.Wrong(number, $"there is no trait '{name}'. The traits are {string.Join(", ", Array.ConvertAll(AllTraits, one => one.Name))}.");
                    if (!own.TryAdd(trait, EngineSettings.ReadPercent(number, name, part.Substring(equals + 1).Trim())))
                        throw EngineSettings.Wrong(number, $"{name} is there twice.");
                    continue;
                }

                if (types == null)
                    throw EngineSettings.Wrong(number, $"a type is made of numbers such as Pride = 70, not of '{name}'.");
                if (!types.TryGetValue(name, out Dictionary<int, int>? type))
                    throw EngineSettings.Wrong(number, $"there is no type '{name}'.");
                foreach (var set in type)
                {
                    if (fromTypes.TryGetValue(set.Key, out var other) && other.Value != set.Value)
                        throw EngineSettings.Wrong(number, $"{other.Type} and {name} do not go together: both set {AllTraits[set.Key].Name}.");
                    fromTypes[set.Key] = (set.Value, name);
                }
            }

            foreach (var set in fromTypes)
                own.TryAdd(set.Key, set.Value.Value);
            return own;
        }
    }
}
