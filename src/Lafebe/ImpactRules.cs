using System;

namespace Lafebe
{
    /// <summary>
    /// The arithmetic behind hearing and reacting. Whole numbers only, so every machine gets the same result.
    /// </summary>
    internal static class ImpactRules
    {
        /// <summary>
        /// Trust lets the words in, skepticism holds part of them back; the more believable the claim, the smaller part.
        /// </summary>
        public static int Impact(EngineSettings settings, int trust, int skepticism, int believability)
        {
            skepticism = skepticism * (100 - believability) / 100;
            int impact = settings.FullImpact * trust / 100;
            return Reduce(impact, skepticism, settings.SkepticismEffect);
        }

        /// <summary>
        /// People easily accept bad words about those they hate and good words about those they love, and resist the rest.
        /// Neutral affection (50) leaves the impact as it is.
        /// </summary>
        public static int Lean(EngineSettings settings, int impact, int affection, Tone tone)
        {
            int liking = affection - 50;
            int agreement = tone == Tone.Good ? liking : -liking;
            int changePercent = agreement * settings.AffectionEffect / 50;
            return impact * (100 + changePercent) / 100;
        }

        /// <summary>
        /// The more far-fetched a claim sounds, the less any telling of it convinces. Gullible people notice it less: at
        /// skepticism 0 it counts half, from 50 on in full.
        /// </summary>
        public static int Doubt(int impact, int exaggeration, int skepticism)
        {
            int noticed = exaggeration * (50 + Math.Min(skepticism, 50)) / 100;
            return impact * (100 - noticed) / 100;
        }

        /// <summary>Whether somebody waves a claim aside because of how it sounds. An ordinary one never.</summary>
        public static bool SoundsImpossible(EngineSettings settings, int exaggeration, int skepticism)
        {
            return exaggeration > 0 && exaggeration + skepticism >= settings.RejectAt;
        }

        /// <summary>How much an opposing old belief loses. Stubbornness protects it, and one hearing can only do so much.</summary>
        public static int Wear(EngineSettings settings, int impact, int stubbornness)
        {
            int wear = Reduce(impact, stubbornness, settings.StubbornnessEffect);
            return Math.Min(wear, settings.MaxWearPerHearing);
        }

        /// <summary>What a person loses in someone's eyes; the more the topic matters, the more.</summary>
        public static int RelationshipDrop(EngineSettings settings, int importance)
        {
            return settings.RelationshipDrop * importance / 100;
        }

        /// <summary>The part of a loss that comes back once the bad claim turns out wrong. The rest stays as coldness.</summary>
        public static int Recovered(EngineSettings settings, int lost)
        {
            return lost * settings.RelationshipRecovery / 100;
        }

        /// <summary>The trust a teller loses over a wrong claim; the more the topic matters, the more.</summary>
        public static int TrustDrop(int fullDrop, int importance)
        {
            return fullDrop * importance / 100;
        }

        /// <summary>Importance sets the ceiling of the reaction, anger decides how close the person gets to it.</summary>
        public static int Intensity(EngineSettings settings, int importance, int anger)
        {
            int calm = settings.CalmIntensity;
            int heat = calm + (100 - calm) * anger / 100;
            return importance * heat / 100;
        }

        /// <summary>Cuts the value by up to <paramref name="effect"/> percent; the full cut applies at trait 100.</summary>
        private static int Reduce(int value, int trait, int effect)
        {
            int cutPercent = trait * effect / 100;
            return value * (100 - cutPercent) / 100;
        }
    }
}
