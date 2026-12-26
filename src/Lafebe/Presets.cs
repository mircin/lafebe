namespace Lafebe
{
    /// <summary>
    /// A characteristic in one word, for <see cref="Traits.From"/>. Each one sets a single trait, to 75 or to 25.
    /// </summary>
    public enum TraitPreset
    {
        // In pairs of opposites; Traits.From relies on it.

        /// <summary>Hard to convince with words: skepticism 75.</summary>
        Skeptical,

        /// <summary>Easily convinced: skepticism 25.</summary>
        Gullible,

        /// <summary>Holds on to old beliefs, and refuses proof against them the first time: stubbornness 75.</summary>
        Stubborn,

        /// <summary>Quick to change their mind: stubbornness 25.</summary>
        OpenMinded,

        /// <summary>Reacts with more intensity: anger 75.</summary>
        HotTempered,

        /// <summary>Reacts with less intensity: anger 25.</summary>
        Calm,

        /// <summary>Passes on what they hear and cannot keep a secret: talkativeness 75.</summary>
        Gossip,

        /// <summary>Rarely passes anything on: talkativeness 25.</summary>
        Quiet,

        /// <summary>If also dishonest, keeps telling a rumor they spread after learning that it is wrong: pride 75.</summary>
        Proud,

        /// <summary>Never lies to save their pride: pride 25.</summary>
        Humble,

        /// <summary>Never lies and defends even those they dislike: honesty 75.</summary>
        Honest,

        /// <summary>Lies if there is a reason to: honesty 25.</summary>
        Dishonest
    }

    /// <summary>What one person feels for another in one word, for <see cref="KnowledgeWorld.SetAttitude"/>.</summary>
    public enum AttitudePreset
    {
        /// <summary>Trust 75, affection 90.</summary>
        Family,

        /// <summary>Trust 85, affection 80.</summary>
        CloseFriend,

        /// <summary>Trust 70, affection 70.</summary>
        Friend,

        /// <summary>Trust 50, affection 50: neither good nor bad.</summary>
        Acquaintance,

        /// <summary>Trust 30, affection 30.</summary>
        Rival,

        /// <summary>Trust 10, affection 10.</summary>
        Enemy
    }
}
