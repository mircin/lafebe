namespace Lafebe
{
    /// <summary>What kind of thing a person says about a claim they heard.</summary>
    public enum SpeechKind
    {
        /// <summary>They say nothing.</summary>
        Silence,

        /// <summary>
        /// They pass the claim on, because they believe it or cannot decide, or although it sounds impossible to them.
        /// <see cref="Belief.Stance"/> says which.
        /// </summary>
        Claim,

        /// <summary>They reject the claim and say something against it: what they believe, or what they heard and pass on.</summary>
        CounterClaim,

        /// <summary>They pass the claim on although they believe the opposite.</summary>
        Lie
    }

    /// <summary>Why a person lies.</summary>
    public enum LieMotive
    {
        /// <summary>It is not a lie.</summary>
        None,

        /// <summary>The claim blames someone else for what they did themselves.</summary>
        HideGuilt,

        /// <summary>They spread the claim before and are too proud to take it back.</summary>
        SavePride,

        /// <summary>They dislike the person the claim is about.</summary>
        Anger
    }

    /// <summary>What a person has to say about a claim.</summary>
    public sealed class Speech
    {
        internal static readonly Speech Silence = new Speech(SpeechKind.Silence, null, LieMotive.None);

        internal Speech(SpeechKind kind, ClaimState? claim, LieMotive motive, ClaimState? denied = null)
        {
            Kind = kind;
            Claim = claim;
            Motive = motive;
            Denied = denied;
        }

        /// <summary>What kind of thing they say.</summary>
        public SpeechKind Kind { get; }

        /// <summary>The claim that comes out of their mouth; null if they are silent.</summary>
        public string? ClaimId => Claim?.Id;

        /// <summary>
        /// The accusation they mention along with it and call wrong; null if they mention none. Liars never do.
        /// </summary>
        public string? DeniedClaimId => Denied?.Id;

        /// <summary>Why they lie; None if they do not.</summary>
        public LieMotive Motive { get; }

        internal ClaimState? Claim { get; }

        internal ClaimState? Denied { get; }
    }
}
