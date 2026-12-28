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
        internal static readonly (string Name, Func<Traits, int> Get, Action<Traits, int> Set)[] AllTraits =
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

            SheetTypes types = NewTypes();

            var people = new List<(int Line, string Name, string Content)>();
            foreach (var (number, line) in EngineSettings.LinesOf(text))
            {
                int colon = line.IndexOf(':');
                string name = colon < 0 ? "" : line.Substring(0, colon).Trim();
                if (name.Length == 0)
                    throw EngineSettings.Wrong(number, $"'{line}' is not of the form Name: Gossip, Pride = 70.");
                string content = line.Substring(colon + 1);
                if (!types.ReadType(number, name, content))
                    people.Add((number, name, content));
            }

            var sheet = new TraitSheet();
            foreach (var (number, name, content) in people)
            {
                var traits = new Traits();
                foreach (var trait in types.Read(number, content))
                    AllTraits[trait.Key].Set(traits, trait.Value);
                if (!sheet._people.TryAdd(name, traits))
                    throw EngineSettings.Wrong(number, $"'{name}' was already described further up.");
                sheet._names.Add(name);
            }
            return sheet;
        }

        /// <summary>The presets as types. The numbers are the traits by their place in <see cref="AllTraits"/>.</summary>
        internal static SheetTypes NewTypes()
        {
            var types = new SheetTypes("trait", Array.ConvertAll(AllTraits, trait => trait.Name));
            foreach (TraitPreset preset in Enum.GetValues(typeof(TraitPreset)))
                types.Add(preset.ToString(), WhatIsSetBy(preset));
            return types;
        }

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
    }
}
