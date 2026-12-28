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

        /// <summary>The place among the beliefs of the person, in the order of learning.</summary>
        public int Position { get; set; }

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

        /// <summary>
        /// The day on which words turned this into a belief, or the last day that had passed when the person saw proof.
        /// Null if the game set the belief or no day had passed yet.
        /// </summary>
        public int? ConvincedOnDay { get; set; }

        /// <summary>
        /// How many of the hearings came before the person was last convinced, by words or by proof. 0 if they never were.
        /// </summary>
        public int HearingsBefore { get; set; }

        /// <summary>What believing this cost the person it is about; null if nothing, or if they made up since.</summary>
        public RelationshipLoss? Loss { get; set; }

        /// <summary>Tellers who lost trust because of this claim. Only for lookup.</summary>
        public Dictionary<string, TellerBlame> BlameByTeller { get; } = new Dictionary<string, TellerBlame>();

        /// <summary>Tellers whose lie about this claim the game revealed to the person.</summary>
        public List<PersonState> ExposedLiars { get; } = new List<PersonState>();

        public List<Hearing> Hearings { get; } = new List<Hearing>();

        // The questions below are asked for every pair of people on every day. Loops, because a lambda that captures
        // something allocates memory on every call.

        /// <summary>Whether the person heard the claim before the given day, or at all if there is none.</summary>
        public bool WasHeardBefore(int? day)
        {
            foreach (Hearing hearing in Hearings)
            {
                if (day == null || hearing.Day < day)
                    return true;
            }
            return false;
        }

        /// <summary>The day on which the person first heard the claim, told or denied. Only for claims they heard.</summary>
        public int FirstHeardOn
        {
            get
            {
                int first = int.MaxValue;
                foreach (Hearing hearing in Hearings)
                    first = Math.Min(first, hearing.Day);
                return first;
            }
        }

        /// <summary>
        /// How many different people the person heard the claim from, told or denied, since they were last convinced.
        /// </summary>
        public int CountTellers()
        {
            int count = 0;
            for (int i = HearingsBefore; i < Hearings.Count; i++)
            {
                bool isNew = true;
                for (int before = HearingsBefore; before < i && isNew; before++)
                    isNew = Hearings[before].FromId != Hearings[i].FromId;
                if (isNew)
                    count++;
            }
            return count;
        }

        /// <summary>Whether the source told the person the claim as something that may be true.</summary>
        public bool WasToldBy(PersonState source)
        {
            foreach (Hearing hearing in Hearings)
            {
                if (hearing.FromId == source.Id && !hearing.Denied)
                    return true;
            }
            return false;
        }

        /// <summary>Whether the person knows the claim from the source, told or denied.</summary>
        public bool WasHeardFrom(PersonState source)
        {
            foreach (Hearing hearing in Hearings)
            {
                if (hearing.FromId == source.Id)
                    return true;
            }
            return false;
        }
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
        public Traits Traits { get; set; }

        /// <summary>For character texts; null until the game gives one.</summary>
        public string? Name { get; set; }

        /// <summary>For the person's own character text only.</summary>
        public string Description { get; set; } = "";

        public Dictionary<string, int> TrustByPerson { get; } = new Dictionary<string, int>();
        public Dictionary<string, int> AffectionByPerson { get; } = new Dictionary<string, int>();
        public Dictionary<string, int> ImportanceByTopic { get; } = new Dictionary<string, int>();

        /// <summary>The people this person regularly talks to, in the order they were added.</summary>
        public List<PersonState> TalksTo { get; } = new List<PersonState>();

        private readonly List<BeliefState> _beliefs = new List<BeliefState>();
        private readonly Dictionary<ClaimState, BeliefState> _beliefByClaim = new Dictionary<ClaimState, BeliefState>();

        /// <summary>In the order of learning.</summary>
        public IReadOnlyList<BeliefState> Beliefs => _beliefs;

        /// <summary>
        /// The claims this person ever told anybody as something that may be true. It follows from what the others
        /// heard, so it is not saved. Only for lookup.
        /// </summary>
        public HashSet<ClaimState> Told { get; } = new HashSet<ClaimState>();

        public BeliefState? Find(ClaimState claim)
        {
            return _beliefByClaim.TryGetValue(claim, out BeliefState? belief) ? belief : null;
        }

        /// <summary>Adds a belief in a claim that is new to the person.</summary>
        public void Add(BeliefState belief)
        {
            belief.Position = _beliefs.Count;
            _beliefByClaim.Add(belief.Claim, belief);
            _beliefs.Add(belief);
        }

        public BeliefState FindOrAdd(ClaimState claim)
        {
            BeliefState? belief = Find(claim);
            if (belief == null)
            {
                belief = new BeliefState(claim);
                Add(belief);
            }
            return belief;
        }

        /// <summary>Known beliefs that contradict the claim, in the order of learning.</summary>
        public List<BeliefState> FindRivals(ClaimState claim)
        {
            var rivals = new List<BeliefState>();
            foreach (ClaimState rival in claim.Rivals)
            {
                if (_beliefByClaim.TryGetValue(rival, out BeliefState? belief))
                    rivals.Add(belief);
            }
            if (rivals.Count > 1)
                rivals.Sort((one, other) => one.Position.CompareTo(other.Position));
            return rivals;
        }
    }
}
