using System;

namespace Lafebe
{
    /// <summary>Personality of one person. Every value is 0-100.</summary>
    public sealed class Traits
    {
        private int _skepticism = 50;
        private int _stubbornness = 50;
        private int _anger = 50;
        private int _honesty = 50;
        private int _talkativeness = 50;
        private int _pride = 50;

        /// <summary>How little a person is moved by what others say.</summary>
        public int Skepticism
        {
            get => _skepticism;
            set => _skepticism = Guard.Percent(value, nameof(Skepticism));
        }

        /// <summary>How strongly a person holds on to an old belief.</summary>
        public int Stubbornness
        {
            get => _stubbornness;
            set => _stubbornness = Guard.Percent(value, nameof(Stubbornness));
        }

        /// <summary>How strongly a person reacts to things that matter to them.</summary>
        public int Anger
        {
            get => _anger;
            set => _anger = Guard.Percent(value, nameof(Anger));
        }

        /// <summary>How much a person holds to the truth. The dishonest lie when they have a motive; the honest defend even someone they dislike.</summary>
        public int Honesty
        {
            get => _honesty;
            set => _honesty = Guard.Percent(value, nameof(Honesty));
        }

        /// <summary>How often a person passes on what they heard. At 0 they never do so on their own.</summary>
        public int Talkativeness
        {
            get => _talkativeness;
            set => _talkativeness = Guard.Percent(value, nameof(Talkativeness));
        }

        /// <summary>How hard it is for a person to admit that what they spread was wrong.</summary>
        public int Pride
        {
            get => _pride;
            set => _pride = Guard.Percent(value, nameof(Pride));
        }

        /// <summary>
        /// Traits made of ready-made characteristics. What no preset speaks of stays 50, and every value can still be
        /// changed afterwards. The order of the presets does not matter.
        /// </summary>
        /// <exception cref="ArgumentException">Two presets are opposites, such as Proud and Humble.</exception>
        public static Traits From(params TraitPreset[] presets)
        {
            if (presets == null)
                throw new ArgumentNullException(nameof(presets));

            var traits = new Traits();
            foreach (TraitPreset preset in presets)
            {
                switch (preset)
                {
                    case TraitPreset.Skeptical: traits.Skepticism = High; break;
                    case TraitPreset.Gullible: traits.Skepticism = Low; break;
                    case TraitPreset.Stubborn: traits.Stubbornness = High; break;
                    case TraitPreset.OpenMinded: traits.Stubbornness = Low; break;
                    case TraitPreset.HotTempered: traits.Anger = High; break;
                    case TraitPreset.Calm: traits.Anger = Low; break;
                    case TraitPreset.Gossip: traits.Talkativeness = High; break;
                    case TraitPreset.Quiet: traits.Talkativeness = Low; break;
                    case TraitPreset.Proud: traits.Pride = High; break;
                    case TraitPreset.Humble: traits.Pride = Low; break;
                    case TraitPreset.Honest: traits.Honesty = High; break;
                    case TraitPreset.Dishonest: traits.Honesty = Low; break;
                    default: throw new ArgumentOutOfRangeException(nameof(presets), preset, "Unknown preset.");
                }
                if (Array.IndexOf(presets, OppositeOf(preset)) >= 0)
                    throw new ArgumentException($"{preset} and {OppositeOf(preset)} are opposites.", nameof(presets));
            }
            return traits;
        }

        // Clearly on one side, and far enough to pass every threshold of the default settings that goes with the trait.
        private const int High = 75;
        private const int Low = 25;

        /// <summary>The presets are declared in pairs of opposites.</summary>
        private static TraitPreset OppositeOf(TraitPreset preset) => (TraitPreset)((int)preset ^ 1);

        internal Traits Copy()
        {
            return (Traits)MemberwiseClone();
        }
    }
}
