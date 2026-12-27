using System.Collections.Generic;

namespace Lafebe
{
    /// <summary>Where a person stands on a claim.</summary>
    public enum Stance
    {
        /// <summary>Never heard of it.</summary>
        Unaware,

        /// <summary>Heard it, but the topic does not matter to them.</summary>
        Indifferent,

        /// <summary>Knows the claim and cares about the topic, but believes neither it nor anything against it. Does not find it impossible either.</summary>
        Undecided,

        /// <summary>
        /// Rejects the claim, because they believe something that contradicts it or because it sounds too far-fetched to
        /// them. In the second case they still pass it on: <see cref="KnowledgeWorld.WhatWouldSay"/> gives
        /// <see cref="SpeechKind.Claim"/>, which it never does in the first.
        /// </summary>
        Disbelieves,

        /// <summary>Thinks it is true.</summary>
        Believes
    }

    /// <summary>One occasion of hearing a claim from someone.</summary>
    public sealed class Hearing
    {
        internal Hearing(string fromId, int day, bool ignored, bool denied = false)
        {
            FromId = fromId;
            Day = day;
            Ignored = ignored;
            Denied = denied;
        }

        /// <summary>The person who told it.</summary>
        public string FromId { get; }

        /// <summary>The game day on which it was told.</summary>
        public int Day { get; }

        /// <summary>True if the listener did not care about the topic at that moment.</summary>
        public bool Ignored { get; }

        /// <summary>
        /// True if they only mentioned it to say that it is wrong. The listener then knows of the claim,
        /// but was not told that it is true.
        /// </summary>
        public bool Denied { get; }
    }

    /// <summary>A read-only snapshot of what one person thinks about one claim.</summary>
    public sealed class Belief
    {
        internal Belief(string claimId, Stance stance, int strength, bool sawProof, IReadOnlyList<Hearing> hearings)
        {
            ClaimId = claimId;
            Stance = stance;
            Strength = strength;
            SawProof = sawProof;
            Hearings = hearings;
        }

        /// <summary>The claim this belief is about.</summary>
        public string ClaimId { get; }

        /// <summary>Where the person stands.</summary>
        public Stance Stance { get; }

        /// <summary>How strongly the claim is believed, 0-100.</summary>
        public int Strength { get; }

        /// <summary>True if the person saw proof of the claim with their own eyes.</summary>
        public bool SawProof { get; }

        /// <summary>Who told or denied the claim and when, oldest first. Repeats by the same person are not listed.</summary>
        public IReadOnlyList<Hearing> Hearings { get; }
    }

    /// <summary>How a person reacts right after hearing a claim or seeing its proof.</summary>
    public sealed class Reaction
    {
        internal Reaction(Stance stance, int intensity, bool isNew)
        {
            Stance = stance;
            Intensity = intensity;
            IsNew = isNew;
        }

        /// <summary>Where the person stands after the event.</summary>
        public Stance Stance { get; }

        /// <summary>How heated the reaction is, 0-100. Zero when the person does not care.</summary>
        public int Intensity { get; }

        /// <summary>False if this was a repeat that changed nothing.</summary>
        public bool IsNew { get; }
    }
}
