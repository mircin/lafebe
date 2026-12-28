using System;
using System.Collections.Generic;

namespace Lafebe
{
    /// <summary>
    /// The part that <see cref="TraitSheet"/> and <see cref="RelationshipSheet"/> have in common: a list such as
    /// "Grump, Pride = 70" of types and single numbers, and the lines that describe a type. The numbers have a fixed set of
    /// names and are given back by the place of their name.
    /// </summary>
    internal sealed class SheetTypes
    {
        private const string TypeWord = "type";

        private readonly string _kind;
        private readonly string[] _names;
        private readonly Dictionary<string, Dictionary<int, int>> _types = new Dictionary<string, Dictionary<int, int>>();
        private readonly HashSet<string> _own = new HashSet<string>();

        /// <param name="kind">What a number is called in messages, such as "trait".</param>
        /// <param name="names">The names of the numbers.</param>
        public SheetTypes(string kind, params string[] names)
        {
            _kind = kind;
            _names = names;
        }

        /// <summary>Adds a type that needs no line.</summary>
        public void Add(string type, Dictionary<int, int> numbers) => _types.Add(type, numbers);

        /// <summary>Reads the line if it describes a type.</summary>
        /// <param name="lineNumber">The number of the line.</param>
        /// <param name="name">What stands before the colon.</param>
        /// <param name="content">What stands behind it.</param>
        public bool ReadType(int lineNumber, string name, string content)
        {
            // Also "Type" or with a tab, or a slip of the pen would silently become a person.
            if (name.Length <= TypeWord.Length || !char.IsWhiteSpace(name[TypeWord.Length])
                || !name.StartsWith(TypeWord, StringComparison.OrdinalIgnoreCase))
                return false;

            name = name.Substring(TypeWord.Length).Trim();
            if (name.IndexOfAny(new[] { ',', '=' }) >= 0)
                throw EngineSettings.Wrong(lineNumber, $"the name of a type cannot contain a comma or an equals sign, as '{name}' does.");
            if (!_own.Add(name))
                throw EngineSettings.Wrong(lineNumber, $"the type '{name}' was already described further up.");
            _types[name] = Read(lineNumber, content, isType: true);
            return true;
        }

        /// <summary>The numbers of a list. Call it when all types are known. A single number counts more than a type.</summary>
        public Dictionary<int, int> Read(int lineNumber, string content) => Read(lineNumber, content, isType: false);

        private Dictionary<int, int> Read(int lineNumber, string content, bool isType)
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
                    int place = Array.IndexOf(_names, name);
                    if (place < 0)
                        throw EngineSettings.Wrong(lineNumber, $"there is no {_kind} '{name}'. The {_kind}s are {string.Join(", ", _names)}.");
                    if (!own.TryAdd(place, EngineSettings.ReadPercent(lineNumber, name, part.Substring(equals + 1).Trim())))
                        throw EngineSettings.Wrong(lineNumber, $"{name} is there twice.");
                    continue;
                }

                if (isType)
                    throw EngineSettings.Wrong(lineNumber, $"a type is made of numbers such as {_names[_names.Length - 1]} = 70, not of '{name}'.");
                if (!_types.TryGetValue(name, out Dictionary<int, int>? type))
                    throw EngineSettings.Wrong(lineNumber, $"there is no type '{name}'.");
                foreach (var set in type)
                {
                    if (fromTypes.TryGetValue(set.Key, out var other) && other.Value != set.Value)
                        throw EngineSettings.Wrong(lineNumber, $"{other.Type} and {name} do not go together: both set {_names[set.Key]}.");
                    fromTypes[set.Key] = (set.Value, name);
                }
            }

            foreach (var set in fromTypes)
                own.TryAdd(set.Key, set.Value.Value);
            return own;
        }
    }
}
