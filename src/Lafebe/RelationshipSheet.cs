using System;
using System.Collections.Generic;

namespace Lafebe
{
    /// <summary>
    /// Who talks to whom, what they feel for each other and what matters to them, read from a text that anybody can edit.
    /// <code>
    /// type Grudge: Trust = 20, Affection = 5
    /// Greta &lt;-&gt; Tom: Trust = 60/90
    /// Greta -&gt; Finn: Grudge
    /// Greta: horse = 80
    /// </code>
    /// With <c>&lt;-&gt;</c> two people talk to each other, and what follows counts for both; of two numbers with a slash
    /// the first is what the first feels for the second. With <c>-&gt;</c> it is only what the first feels for the other;
    /// that counts more than a line for both, and the two do not talk because of it. Without an arrow a line says how much topics
    /// matter to somebody. The names of <see cref="AttitudePreset"/> are types from the start. Everything after a # is ignored.
    /// </summary>
    public sealed class RelationshipSheet
    {
        private const string Both = "<->", OneWay = "->", Form = "Greta <-> Tom: Friend, Trust = 70 or Greta -> Tom: Trust = 70 or Greta: horse = 70";
        private const string Trust = nameof(Trust), Affection = nameof(Affection);

        private readonly List<SheetTie> _talks = new List<SheetTie>();
        private readonly List<SheetFeeling> _feelings = new List<SheetFeeling>();
        private readonly List<SheetImportance> _importance = new List<SheetImportance>();

        private RelationshipSheet()
        {
        }

        /// <summary>Who talks to whom, every pair once.</summary>
        public IReadOnlyList<SheetTie> Talks => _talks;

        /// <summary>What one person feels for another, every direction once.</summary>
        public IReadOnlyList<SheetFeeling> Feelings => _feelings;

        /// <summary>How much topics matter to people.</summary>
        public IReadOnlyList<SheetImportance> Importance => _importance;

        /// <summary>Reads the text.</summary>
        /// <exception cref="FormatException">A line is wrong. The message says which one and why.</exception>
        public static RelationshipSheet Parse(string text)
        {
            if (text == null)
                throw new ArgumentNullException(nameof(text));

            var types = new SheetTypes("feeling", Affection, Trust);
            foreach (AttitudePreset preset in Enum.GetValues(typeof(AttitudePreset)))
            {
                var (trust, affection) = KnowledgeWorld.NumbersOf(preset);
                types.Add(preset.ToString(), new Dictionary<int, int> { [0] = affection, [1] = trust });
            }

            var lines = new List<(int Number, string Who, string Content, string Line)>();
            foreach (var (number, line) in EngineSettings.LinesOf(text))
            {
                int colon = line.IndexOf(':');
                string who = (colon < 0 ? line : line.Substring(0, colon)).Trim(), content = colon < 0 ? "" : line.Substring(colon + 1).Trim();
                if (!types.ReadType(number, who, content))
                    lines.Add((number, who, content, line));
            }

            var sheet = new RelationshipSheet();
            var both = new List<(int Line, string From, string To, Dictionary<int, int> Numbers)>();
            var alone = new Dictionary<(string From, string To), (int Line, Dictionary<int, int> Numbers)>();
            var talking = new HashSet<(string, string)>();
            var topics = new HashSet<(string, string)>();
            foreach (var (number, who, content, line) in lines)
            {
                string? arrow = who.Contains(Both) ? Both : who.Contains(OneWay) ? OneWay : null;
                if (arrow == null)
                {
                    sheet.ReadImportance(number, who, content, line, topics);
                    continue;
                }

                int at = who.IndexOf(arrow, StringComparison.Ordinal);
                string first = who.Substring(0, at).Trim(), second = who.Substring(at + arrow.Length).Trim();
                if (!IsName(first) || !IsName(second) || (arrow == OneWay && content.Length == 0))
                    throw EngineSettings.Wrong(number, $"'{line}' is not of the form {Form}.");
                if (first == second)
                    throw EngineSettings.Wrong(number, $"'{first}' cannot have a relationship with themselves.");

                if (arrow == OneWay)
                {
                    if (!alone.TryAdd((first, second), (number, types.Read(number, content))))
                        throw EngineSettings.Wrong(number, $"what '{first}' feels for '{second}' was already described further up.");
                    continue;
                }
                if (talking.Contains((second, first)) || !talking.Add((first, second)))
                    throw EngineSettings.Wrong(number, $"'{first}' and '{second}' were already connected further up.");
                sheet._talks.Add(new SheetTie(number, first, second));
                both.Add((number, first, second, types.Read(number, SideOf(number, content, 0))));
                both.Add((number, second, first, types.Read(number, SideOf(number, content, 1))));
            }

            foreach (var (line, from, to, numbers) in both)
            {
                if (alone.Remove((from, to), out var more))
                {
                    foreach (var set in more.Numbers)
                        numbers[set.Key] = set.Value;
                    sheet.AddFeeling(more.Line, from, to, numbers);
                }
                else
                    sheet.AddFeeling(line, from, to, numbers);
            }
            var rest = new List<(int Line, string From, string To, Dictionary<int, int> Numbers)>();
            foreach (var one in alone)
                rest.Add((one.Value.Line, one.Key.From, one.Key.To, one.Value.Numbers));
            rest.Sort((one, other) => one.Line.CompareTo(other.Line));
            foreach (var (line, from, to, numbers) in rest)
                sheet.AddFeeling(line, from, to, numbers);
            return sheet;
        }

        /// <summary>Tells a world all of it. The names in the text have to be the ids of people who were added before.</summary>
        /// <exception cref="ArgumentException">The world does not know somebody. The message says in which line, and nothing was changed.</exception>
        public void ApplyTo(KnowledgeWorld world)
        {
            if (world == null)
                throw new ArgumentNullException(nameof(world));

            void Check(int line, string name)
            {
                if (!world.Knows(name))
                    throw new ArgumentException($"Line {line}: nobody in the world has the id '{name}'.", nameof(world));
            }
            foreach (SheetTie tie in _talks)
            {
                Check(tie.Line, tie.First);
                Check(tie.Line, tie.Second);
            }
            foreach (SheetFeeling feeling in _feelings)
            {
                Check(feeling.Line, feeling.From);
                Check(feeling.Line, feeling.To);
            }
            foreach (SheetImportance one in _importance)
                Check(one.Line, one.Person);

            foreach (SheetTie tie in _talks)
                world.AddRelationship(tie.First, tie.Second);
            foreach (SheetFeeling feeling in _feelings)
            {
                if (feeling.Trust is int trust)
                    world.SetTrust(feeling.From, feeling.To, trust);
                if (feeling.Affection is int affection)
                    world.SetAffection(feeling.From, feeling.To, affection);
            }
            foreach (SheetImportance one in _importance)
                world.SetImportance(one.Person, one.Topic, one.Importance);
        }

        // A mistyped arrow, such as --> or a missing part of one, must not become part of a name.
        private static bool IsName(string name) =>
            name.Length > 0 && name.IndexOfAny(new[] { '<', '>' }) < 0 && name[0] != '-' && name[name.Length - 1] != '-';

        private void AddFeeling(int line, string from, string to, Dictionary<int, int> numbers)
        {
            if (numbers.Count == 0)
                return;
            int? Of(int place) => numbers.TryGetValue(place, out int value) ? value : (int?)null;
            _feelings.Add(new SheetFeeling(line, from, to, Of(1), Of(0)));
        }

        private void ReadImportance(int number, string person, string content, string line, HashSet<(string, string)> known)
        {
            if (!IsName(person) || content.Length == 0)
                throw EngineSettings.Wrong(number, $"'{line}' is not of the form {Form}.");
            foreach (string part in content.Split(','))
            {
                int equals = part.IndexOf('=');
                string topic = (equals < 0 ? part : part.Substring(0, equals)).Trim();
                // Most likely an arrow is missing.
                foreach (string feeling in new[] { Trust, Affection })
                {
                    if (topic.Equals(feeling, StringComparison.OrdinalIgnoreCase))
                        throw EngineSettings.Wrong(number, $"{feeling} needs two people, such as Greta -> Tom: {feeling} = 70.");
                }
                if (equals < 0 || topic.Length == 0)
                    throw EngineSettings.Wrong(number, $"'{part.Trim()}' is not of the form topic = 70.");
                if (!known.Add((person, topic)))
                    throw EngineSettings.Wrong(number, $"how much '{topic}' matters to '{person}' was already described.");
                _importance.Add(new SheetImportance(number, person, topic, EngineSettings.ReadPercent(number, topic, part.Substring(equals + 1).Trim())));
            }
        }

        /// <summary>The list for one of the two, with their half of the numbers with a slash.</summary>
        private static string SideOf(int number, string content, int side)
        {
            string[] parts = content.Split(',');
            for (int i = 0; i < parts.Length; i++)
            {
                int equals = parts[i].IndexOf('=');
                if (equals < 0 || parts[i].IndexOf('/') < 0)
                    continue;
                string[] halves = parts[i].Substring(equals + 1).Split('/');
                if (halves.Length != 2)
                    throw EngineSettings.Wrong(number, $"'{parts[i].Trim()}' has more than two numbers.");
                parts[i] = parts[i].Substring(0, equals + 1) + halves[side];
            }
            return string.Join(",", parts);
        }
    }

    /// <summary>Two people of a <see cref="RelationshipSheet"/> who talk to each other.</summary>
    public sealed class SheetTie
    {
        internal SheetTie(int line, string first, string second)
        {
            Line = line;
            First = first;
            Second = second;
        }

        /// <summary>The number of the line in the text.</summary>
        public int Line { get; }

        /// <summary>One of the two.</summary>
        public string First { get; }

        /// <summary>The other one.</summary>
        public string Second { get; }
    }

    /// <summary>What one person of a <see cref="RelationshipSheet"/> feels for another.</summary>
    public sealed class SheetFeeling
    {
        internal SheetFeeling(int line, string from, string to, int? trust, int? affection)
        {
            Line = line;
            From = from;
            To = to;
            Trust = trust;
            Affection = affection;
        }

        /// <summary>The number of the line in the text; the one that speaks of this direction alone, if there is one.</summary>
        public int Line { get; }

        /// <summary>Who feels it.</summary>
        public string From { get; }

        /// <summary>Whom they feel it for.</summary>
        public string To { get; }

        /// <summary>How much they trust them; null if the text does not say it.</summary>
        public int? Trust { get; }

        /// <summary>How much they like them; null if the text does not say it.</summary>
        public int? Affection { get; }
    }

    /// <summary>How much a topic matters to somebody in a <see cref="RelationshipSheet"/>.</summary>
    public sealed class SheetImportance
    {
        internal SheetImportance(int line, string person, string topic, int importance)
        {
            Line = line;
            Person = person;
            Topic = topic;
            Importance = importance;
        }

        /// <summary>The number of the line in the text.</summary>
        public int Line { get; }

        /// <summary>To whom it matters.</summary>
        public string Person { get; }

        /// <summary>The topic.</summary>
        public string Topic { get; }

        /// <summary>How much, 0-100.</summary>
        public int Importance { get; }
    }
}
