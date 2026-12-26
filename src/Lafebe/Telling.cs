namespace Lafebe
{
    /// <summary>One person telling another a claim on their own while a day passes.</summary>
    public sealed class Telling
    {
        internal Telling(int day, string speakerId, string listenerId, string claimId, string? deniedClaimId, LieMotive motive, Reaction reaction)
        {
            Day = day;
            SpeakerId = speakerId;
            ListenerId = listenerId;
            ClaimId = claimId;
            DeniedClaimId = deniedClaimId;
            Motive = motive;
            Reaction = reaction;
        }

        /// <summary>The game day on which it happened.</summary>
        public int Day { get; }

        /// <summary>Who told it.</summary>
        public string SpeakerId { get; }

        /// <summary>Who heard it.</summary>
        public string ListenerId { get; }

        /// <summary>What was told.</summary>
        public string ClaimId { get; }

        /// <summary>
        /// The accusation that the speaker mentioned along with it and called wrong; null if none.
        /// The listener knows of it from now on.
        /// </summary>
        public string? DeniedClaimId { get; }

        /// <summary>
        /// Whether the speaker believed the opposite when they decided to say it. The listener does not know.
        /// </summary>
        public bool IsLie => Motive != LieMotive.None;

        /// <summary>Why the speaker lied; None if they did not.</summary>
        public LieMotive Motive { get; }

        /// <summary>How the listener reacted to what was told.</summary>
        public Reaction Reaction { get; }
    }
}
