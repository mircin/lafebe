using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Lafebe
{
    /// <summary>
    /// Every tunable number of the engine. Strengths, trust, affection, importance and traits are all 0-100.
    /// So is every setting: a value outside that range is rejected, because it could push beliefs out of theirs.
    /// </summary>
    public sealed class EngineSettings
    {
        private int _fullImpact = 100;
        private int _skepticismEffect = 80;
        private int _affectionEffect = 60;
        private int _stubbornnessEffect = 60;
        private int _maxWearPerHearing = 30;
        private int _believeAt = 50;
        private int _careAt = 20;
        private int _refuseProofAt = 70;
        private int _calmIntensity = 50;
        private int _defendAtAffection = 60;
        private int _defendAtHonesty = 70;
        private int _lieBelowHonesty = 40;
        private int _lieAtPride = 70;
        private int _lieAtAffection = 25;
        private int _tellSecretsAtTalkativeness = 60;
        private int _talkChance = 50;
        private int _relationshipDrop = 60;
        private int _relationshipRecovery = 67;
        private int _mistakenTrustDrop = 15;
        private int _liarTrustDrop = 60;
        private int _defaultTrust = 50;
        private int _defaultAffection = 50;
        private int _defaultSelfAffection = 100;
        private int _defaultImportance = 50;
        private int _rejectAt = 100;
        private int _eagernessDays = 3;
        private int _eagernessDropPerTeller = 20;

        /// <summary>
        /// Reads settings from a text, for example from a file next to your game. Every line names one of them, such as
        /// <c>EagernessDays = 5</c>. What the text does not name keeps its default. Empty lines and everything after a #
        /// are ignored.
        /// </summary>
        /// <exception cref="FormatException">A line is wrong. The message says which one and why.</exception>
        public static EngineSettings Parse(string text)
        {
            if (text == null)
                throw new ArgumentNullException(nameof(text));

            var settings = new EngineSettings();
            var named = new HashSet<string>();
            foreach (var (number, line) in LinesOf(text))
            {
                int equals = line.IndexOf('=');
                if (equals < 0)
                    throw Wrong(number, $"'{line}' is not of the form Name = 50.");
                string name = line.Substring(0, equals).Trim();

                int known = Array.FindIndex(KnowledgeWorld.SavedSettings, setting => setting.Name == name);
                if (known < 0)
                    throw Wrong(number, $"there is no setting '{name}'.");
                if (!named.Add(name))
                    throw Wrong(number, $"{name} was already set further up.");
                KnowledgeWorld.SavedSettings[known].Set(settings, ReadPercent(number, name, line.Substring(equals + 1).Trim()));
            }
            return settings;
        }

        /// <summary>The lines of a text for people to edit, with their numbers and without comments and empty ones.</summary>
        internal static IEnumerable<(int Number, string Line)> LinesOf(string text)
        {
            string[] lines = text.TrimStart('\uFEFF').Split('\n');
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Split('#')[0].Trim();
                if (line.Length > 0)
                    yield return (i + 1, line);
            }
        }

        internal static int ReadPercent(int lineNumber, string name, string value)
        {
            if (!int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out int number) || number > 100)
                throw Wrong(lineNumber, $"{name} must be a whole number from 0 to 100, not '{value}'.");
            return number;
        }

        internal static FormatException Wrong(int lineNumber, string why) => new FormatException($"Line {lineNumber}: {why}");

        /// <summary>All settings as a text that <see cref="Parse"/> can read, one in each line.</summary>
        public string ToText()
        {
            var text = new StringBuilder();
            foreach (var setting in KnowledgeWorld.SavedSettings)
                text.Append(setting.Name).Append(" = ").Append(setting.Get(this).ToString(CultureInfo.InvariantCulture)).Append('\n');
            return text.ToString();
        }

        /// <summary>Impact of a claim told by a fully trusted person to someone with no skepticism.</summary>
        public int FullImpact
        {
            get => _fullImpact;
            set => _fullImpact = Guard.Percent(value, nameof(FullImpact));
        }

        /// <summary>Percent of the impact lost when skepticism is 100.</summary>
        public int SkepticismEffect
        {
            get => _skepticismEffect;
            set => _skepticismEffect = Guard.Percent(value, nameof(SkepticismEffect));
        }

        /// <summary>
        /// Percent added to or taken from the impact when the listener loves (100) or hates (0) the person the claim is about.
        /// </summary>
        public int AffectionEffect
        {
            get => _affectionEffect;
            set => _affectionEffect = Guard.Percent(value, nameof(AffectionEffect));
        }

        /// <summary>Percent of the wear on an old belief that is prevented when stubbornness is 100.</summary>
        public int StubbornnessEffect
        {
            get => _stubbornnessEffect;
            set => _stubbornnessEffect = Guard.Percent(value, nameof(StubbornnessEffect));
        }

        /// <summary>The most an old belief can lose from a single hearing.</summary>
        public int MaxWearPerHearing
        {
            get => _maxWearPerHearing;
            set => _maxWearPerHearing = Guard.Percent(value, nameof(MaxWearPerHearing));
        }

        /// <summary>A person believes a claim when its strength is at least this.</summary>
        public int BelieveAt
        {
            get => _believeAt;
            set => _believeAt = Guard.Percent(value, nameof(BelieveAt));
        }

        /// <summary>A person ignores what they hear about topics less important to them than this.</summary>
        public int CareAt
        {
            get => _careAt;
            set => _careAt = Guard.Percent(value, nameof(CareAt));
        }

        /// <summary>
        /// A person who does not believe a claim rejects it, instead of being undecided, when its exaggeration and their
        /// skepticism add up to at least this. Never happens with a claim of exaggeration 0 or one they saw proof of.
        /// </summary>
        public int RejectAt
        {
            get => _rejectAt;
            set => _rejectAt = Guard.Percent(value, nameof(RejectAt));
        }

        /// <summary>
        /// A person at least this stubborn drops an old belief on first seeing proof against it,
        /// but accepts the new one only on seeing the proof again.
        /// </summary>
        public int RefuseProofAt
        {
            get => _refuseProofAt;
            set => _refuseProofAt = Guard.Percent(value, nameof(RefuseProofAt));
        }

        /// <summary>Percent of the reaction intensity that remains when anger is 0.</summary>
        public int CalmIntensity
        {
            get => _calmIntensity;
            set => _calmIntensity = Guard.Percent(value, nameof(CalmIntensity));
        }

        /// <summary>A person defends someone they like at least this much.</summary>
        public int DefendAtAffection
        {
            get => _defendAtAffection;
            set => _defendAtAffection = Guard.Percent(value, nameof(DefendAtAffection));
        }

        /// <summary>A person at least this honest defends anyone, liked or not.</summary>
        public int DefendAtHonesty
        {
            get => _defendAtHonesty;
            set => _defendAtHonesty = Guard.Percent(value, nameof(DefendAtHonesty));
        }

        /// <summary>Only a person less honest than this lies.</summary>
        public int LieBelowHonesty
        {
            get => _lieBelowHonesty;
            set => _lieBelowHonesty = Guard.Percent(value, nameof(LieBelowHonesty));
        }

        /// <summary>A person at least this proud would rather lie than take back what they spread.</summary>
        public int LieAtPride
        {
            get => _lieAtPride;
            set => _lieAtPride = Guard.Percent(value, nameof(LieAtPride));
        }

        /// <summary>A person lies out of anger about someone they like at most this much.</summary>
        public int LieAtAffection
        {
            get => _lieAtAffection;
            set => _lieAtAffection = Guard.Percent(value, nameof(LieAtAffection));
        }

        /// <summary>A person at least this talkative cannot keep a secret that its owner told them.</summary>
        public int TellSecretsAtTalkativeness
        {
            get => _tellSecretsAtTalkativeness;
            set => _tellSecretsAtTalkativeness = Guard.Percent(value, nameof(TellSecretsAtTalkativeness));
        }

        /// <summary>
        /// Percent chance that a person with talkativeness 100 tells one claim to one person they know in one day.
        /// </summary>
        public int TalkChance
        {
            get => _talkChance;
            set => _talkChance = Guard.Percent(value, nameof(TalkChance));
        }

        /// <summary>
        /// Days until a person has no wish left to tell a claim by themselves. Until then their chance to tell it sinks
        /// evenly. The days count from the first day on which they could tell it, and anew if they come to believe it later.
        /// This number is for an interest of 50, and twice the interest lasts twice as long. Interest is the importance of
        /// the topic to the person plus the exaggeration of the claim. 0 means that claims never get old.
        /// What people answer when asked stays the same, and whoever defends themselves or lies for a reason does not tire.
        /// </summary>
        public int EagernessDays
        {
            get => _eagernessDays;
            set => _eagernessDays = Guard.Percent(value, nameof(EagernessDays));
        }

        /// <summary>
        /// Percent of the wish to tell a claim that a person loses for every further person they hear it from:
        /// everybody seems to know it already. People they heard it from before they came to believe it or saw proof do not
        /// count. 0 means that this makes no difference.
        /// </summary>
        public int EagernessDropPerTeller
        {
            get => _eagernessDropPerTeller;
            set => _eagernessDropPerTeller = Guard.Percent(value, nameof(EagernessDropPerTeller));
        }

        /// <summary>
        /// Affection and trust a person loses in the eyes of someone who starts to believe a bad claim about them,
        /// when the topic has importance 100.
        /// </summary>
        public int RelationshipDrop
        {
            get => _relationshipDrop;
            set => _relationshipDrop = Guard.Percent(value, nameof(RelationshipDrop));
        }

        /// <summary>Percent of that loss that comes back when the believer accepts the opposite.</summary>
        public int RelationshipRecovery
        {
            get => _relationshipRecovery;
            set => _relationshipRecovery = Guard.Percent(value, nameof(RelationshipRecovery));
        }

        /// <summary>Trust a teller loses when the listener comes to think they were mistaken, at importance 100.</summary>
        public int MistakenTrustDrop
        {
            get => _mistakenTrustDrop;
            set => _mistakenTrustDrop = Guard.Percent(value, nameof(MistakenTrustDrop));
        }

        /// <summary>Trust a teller loses in total when the listener finds out they lied, at importance 100.</summary>
        public int LiarTrustDrop
        {
            get => _liarTrustDrop;
            set => _liarTrustDrop = Guard.Percent(value, nameof(LiarTrustDrop));
        }

        /// <summary>Trust between two people when the game did not set it.</summary>
        public int DefaultTrust
        {
            get => _defaultTrust;
            set => _defaultTrust = Guard.Percent(value, nameof(DefaultTrust));
        }

        /// <summary>Affection between two people when the game did not set it. 50 is neutral.</summary>
        public int DefaultAffection
        {
            get => _defaultAffection;
            set => _defaultAffection = Guard.Percent(value, nameof(DefaultAffection));
        }

        /// <summary>Affection of a person for themselves when the game did not set it.</summary>
        public int DefaultSelfAffection
        {
            get => _defaultSelfAffection;
            set => _defaultSelfAffection = Guard.Percent(value, nameof(DefaultSelfAffection));
        }

        /// <summary>Importance of a topic to a person when the game did not set it.</summary>
        public int DefaultImportance
        {
            get => _defaultImportance;
            set => _defaultImportance = Guard.Percent(value, nameof(DefaultImportance));
        }
    }
}
