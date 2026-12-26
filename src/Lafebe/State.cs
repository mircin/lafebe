using System;
using System.Collections.Generic;

namespace Lafebe
{
    /// <summary>A claim and the claims that cannot be true together with it.</summary>
    internal sealed class ClaimState
    {
        public ClaimState(string id, string topicId, PersonState? about, Tone tone, int exaggeration, int believability)
        {
            Id = id;
            TopicId = topicId;
            About = about;
            Tone = tone;
            Exaggeration = exaggeration;
            Believability = believability;
        }

        public string Id { get; }
        public string TopicId { get; }

        /// <summary>The person the claim is about; null if it is about nobody.</summary>
        public PersonState? About { get; }

        /// <summary>Has a meaning only when the claim is about somebody.</summary>
        public Tone Tone { get; }

        public int Exaggeration { get; }
        public int Believability { get; }

        /// <summary>Whose secret it is; null if it is not a secret.</summary>
        public PersonState? SecretOf { get; set; }

        /// <summary>For character texts; null until the game gives one.</summary>
        public string? Sentence { get; set; }

        public List<ClaimState> Rivals { get; } = new List<ClaimState>();
    }

    /// <summary>What one person thinks about one claim. Exists only once the person knows the claim.</summary>
    internal sealed class BeliefState
    {
        public BeliefState(ClaimState claim)
        {
            Claim = claim;
        }

        private int _strength;
        private bool _sawProof;

        public ClaimState Claim { get; }

        public int Strength
        {
            get => _strength;
            set
            {
                _strength = value;
                WasHeldOrSeen |= value > 0;
            }
        }

        public bool SawProof
        {
            get => _sawProof;
            set
            {
                _sawProof = value;
                WasHeldOrSeen |= value;
            }
        }

        /// <summary>
        /// False if the game only set a strength of 0: the person never heard it, believed it or saw proof of it.
        /// </summary>
        public bool IsKnown => WasHeldOrSeen || Hearings.Count > 0;

        /// <summary>Whether the person ever believed the claim a little or saw proof of it. Never becomes false again.</summary>
        public bool WasHeldOrSeen { get; set; }

        /// <summary>The day on which words turned this into a belief; null if it did not come from words.</summary>
        public int? ConvincedOnDay { get; set; }

        /// <summary>What believing this cost the person it is about; null if nothing, or if they made up since.</summary>
        public RelationshipLoss? Loss { get; set; }

        /// <summary>Tellers who lost trust because of this claim. Only for lookup.</summary>
        public Dictionary<string, TellerBlame> BlameByTeller { get; } = new Dictionary<string, TellerBlame>();

        /// <summary>Tellers whose lie about this claim the game revealed to the person.</summary>
        public List<PersonState> ExposedLiars { get; } = new List<PersonState>();

        public List<Hearing> Hearings { get; } = new List<Hearing>();
    }

    /// <summary>The trust a teller really lost over one claim, and whether it was for a lie or a mistake.</summary>
    internal sealed class TellerBlame
    {
        public TellerBlame(int lost, bool lied)
        {
            Lost = lost;
            Lied = lied;
        }

        public int Lost { get; }
        public bool Lied { get; }
    }

    /// <summary>Points really lost, which is less than the full drop when there was little left to lose.</summary>
    internal sealed class RelationshipLoss
    {
        /// <summary>
        /// Losses can add up. From here on even a recovery of 1 percent brings back all 100 points, so more makes no difference.
        /// </summary>
        public const int Limit = 100 * 100;

        public RelationshipLoss(int affection, int trust)
        {
            Affection = affection;
            Trust = trust;
        }

        public int Affection { get; }
        public int Trust { get; }

        public RelationshipLoss Plus(RelationshipLoss? other)
        {
            return other == null ? this : new RelationshipLoss(
                Math.Min(Limit, Affection + other.Affection), Math.Min(Limit, Trust + other.Trust));
        }
    }

    internal sealed class PersonState
    {
        public PersonState(string id, Traits traits)
        {
            Id = id;
            Traits = traits;
        }

        public string Id { get; }
        public Traits Traits { get; }

        /// <summary>For character texts; null until the game gives one.</summary>
        public string? Name { get; set; }

        /// <summary>For the person's own character text only.</summary>
        public string Description { get; set; } = "";

        public Dictionary<string, int> TrustByPerson { get; } = new Dictionary<string, int>();
        public Dictionary<string, int> AffectionByPerson { get; } = new Dictionary<string, int>();
        public Dictionary<string, int> ImportanceByTopic { get; } = new Dictionary<string, int>();

        /// <summary>The people this person regularly talks to, in the order they were added.</summary>
        public List<PersonState> TalksTo { get; } = new List<PersonState>();

        /// <summary>A list, not a dictionary, so the order is always the order of learning.</summary>
        public List<BeliefState> Beliefs { get; } = new List<BeliefState>();

        public BeliefState? Find(ClaimState claim)
        {
            return Beliefs.Find(belief => belief.Claim == claim);
        }

        public BeliefState FindOrAdd(ClaimState claim)
        {
            BeliefState? belief = Find(claim);
            if (belief == null)
            {
                belief = new BeliefState(claim);
                Beliefs.Add(belief);
            }
            return belief;
        }

        /// <summary>Known beliefs that contradict the claim.</summary>
        public List<BeliefState> FindRivals(ClaimState claim)
        {
            return Beliefs.FindAll(belief => claim.Rivals.Contains(belief.Claim));
        }
    }
}
