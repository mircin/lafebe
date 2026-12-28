using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lafebe.Village
{
    /// <summary>
    /// Something the visitor made up and tells in the village. The ids of its claims carry its words, so that a page can
    /// show them without looking anything up. The same words about the same person always have the same ids.
    /// </summary>
    public sealed class OwnRumor
    {
        /// <summary>The longest text, in characters.</summary>
        public const int LongestText = 120;

        private const string Said = "own", Denied = "not";

        /// <summary>Creates a rumor after bringing the text into one plain line.</summary>
        /// <param name="text">A full sentence.</param>
        /// <param name="aboutId">The villager it is about; null if it is about nobody.</param>
        /// <param name="tone">Whether it speaks well or badly of that villager; does not matter without one.</param>
        /// <param name="exaggeration">How far-fetched it sounds, 0-100, as in the engine.</param>
        /// <param name="people">The ids of those it can be about; the ten of <see cref="VillageData"/> when omitted.</param>
        public OwnRumor(string text, string? aboutId = null, Tone tone = Tone.Good, int exaggeration = 0,
            IEnumerable<string>? people = null)
        {
            Text = Plain(text);
            if (!Text.Any(char.IsLetter))
                throw new ArgumentException("There is nothing to tell.", nameof(text));
            if (Text.Length > LongestText)
                throw new ArgumentException($"The text is longer than {LongestText} characters.", nameof(text));
            if (aboutId != null && !(people ?? VillageData.People.Select(person => person.Id)).Contains(aboutId))
                throw new ArgumentException($"There is no villager '{aboutId}'.", nameof(aboutId));
            if (tone != Tone.Good && tone != Tone.Bad)
                throw new ArgumentOutOfRangeException(nameof(tone), tone, "Unknown tone.");
            if (exaggeration < 0 || exaggeration > 100)
                throw new ArgumentOutOfRangeException(nameof(exaggeration), exaggeration, "Must be between 0 and 100.");
            AboutId = aboutId;
            Tone = tone;
            Exaggeration = exaggeration;
        }

        /// <summary>The sentence in one line, without double quotation marks, so that it cannot end a quotation around it.</summary>
        public string Text { get; }

        /// <summary>The villager it is about; null if it is about nobody.</summary>
        public string? AboutId { get; }

        /// <summary>Whether it speaks well or badly of that villager.</summary>
        public Tone Tone { get; }

        /// <summary>How far-fetched it sounds, 0-100.</summary>
        public int Exaggeration { get; }

        /// <summary>Whether somebody will say that it is a lie.</summary>
        public bool IsAccusation => AboutId != null && Tone == Tone.Bad;

        /// <summary>The id of the claim.</summary>
        public string ClaimId => $"{Said}|{AboutId}|{Text}";

        /// <summary>The id of the claim that this one is a lie.</summary>
        public string DenialId => DenialOf(ClaimId);

        /// <summary>
        /// Adds it to the engine, where nobody knows it yet. It matters a lot to the one it is about. Whoever is accused
        /// knows better and says so when they hear it, like Halil in the story of the bread.
        /// </summary>
        /// <param name="world">The engine, with everybody in it.</param>
        /// <param name="topic">A topic of its own, because it matters more to one person than to the others.</param>
        public void AddTo(KnowledgeWorld world, string topic)
        {
            if (AboutId == null)
            {
                world.AddClaim(ClaimId, topic, Exaggeration);
                return;
            }
            world.SetImportance(AboutId, topic, 100);
            world.AddClaim(ClaimId, topic, AboutId, Tone, Exaggeration);
            if (!IsAccusation)
                return;
            world.AddClaim(DenialId, topic, AboutId, Tone.Good);
            world.AddContradiction(ClaimId, DenialId);
            world.ShowProof(AboutId, DenialId);
        }

        /// <summary>The id of the claim that a rumor of the visitor is a lie.</summary>
        public static string DenialOf(string claimId) => Denied + claimId.Substring(Said.Length);

        /// <summary>
        /// The words behind the id of a claim: the text, the villager it is about (null if nobody), and whether the claim
        /// says that the text is a lie. False if the claim does not come from the visitor.
        /// </summary>
        public static bool TryRead(string? claimId, out string text, out string? aboutId, out bool isDenial)
        {
            string[] parts = (claimId ?? "").Split(new[] { '|' }, 3);
            bool own = parts.Length == 3 && (parts[0] == Said || parts[0] == Denied);
            text = own ? parts[2] : "";
            aboutId = own && parts[1] != "" ? parts[1] : null;
            isDenial = own && parts[0] == Denied;
            return own;
        }

        /// <summary>Whether a claim comes from the visitor or says that something of theirs is a lie.</summary>
        public static bool IsOwn(string? claimId) => TryRead(claimId, out _, out _, out _);

        /// <summary>
        /// One line without control characters, invisible signs, backslashes and double quotation marks, and without
        /// "they say" around it. Every rumor comes through here, however it was entered.
        /// </summary>
        public static string Plain(string text)
        {
            var plain = new StringBuilder();
            foreach (char sign in text ?? "")
            {
                if (char.IsWhiteSpace(sign) || char.IsControl(sign))
                {
                    if (plain.Length > 0 && plain[plain.Length - 1] != ' ')
                        plain.Append(' ');
                }
                else if ("\"“”„‟«»＂".IndexOf(sign) >= 0)
                    plain.Append('\'');
                else if (sign != '\\' && char.GetUnicodeCategory(sign) != System.Globalization.UnicodeCategory.Format)
                    plain.Append(sign);
            }
            return Hearsay.Without(plain.ToString().Trim());
        }

        /// <summary>
        /// Whether two texts say the same apart from capitals, punctuation, spaces and the special letters of Turkish.
        /// </summary>
        public static bool IsSame(string text, string other) => Letters(text) == Letters(other);

        /// <summary>Only the letters and digits, small and without the special letters of Turkish.</summary>
        public static string Letters(string text)
        {
            const string special = "ıİIüÜöÖşŞçÇğĞâÂîÎûÛ", simple = "iiiuuoossccggaaiiuu";
            var letters = new StringBuilder();
            foreach (char sign in text)
            {
                int at = special.IndexOf(sign);
                if (char.IsLetterOrDigit(sign))
                    letters.Append(at >= 0 ? simple[at] : char.ToLowerInvariant(sign));
            }
            return letters.ToString();
        }
    }
}
