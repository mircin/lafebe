using System;
using System.Collections.Generic;
using System.Linq;

namespace Lafebe
{
    /// <summary>
    /// Keeps, for every person separately, what they heard and what they believe.
    /// The game reports events; the engine works out the new state of the person involved.
    /// </summary>
    public sealed partial class KnowledgeWorld
    {
        private readonly EngineSettings _settings;
        private readonly SeededRandom _random;
        private readonly Dictionary<string, PersonState> _people = new Dictionary<string, PersonState>();

        // The dictionary is only for lookup; its order is not reliable.
        private readonly List<PersonState> _peopleInOrder = new List<PersonState>();
        private readonly Dictionary<string, ClaimState> _claims = new Dictionary<string, ClaimState>();

        /// <summary>Creates an empty world.</summary>
        /// <param name="settings">Numbers to use; the defaults when omitted.</param>
        /// <param name="seed">The same seed with the same events gives the same result on every machine.</param>
        public KnowledgeWorld(EngineSettings? settings = null, int seed = 0)
            : this(settings ?? new EngineSettings(), new SeededRandom(seed))
        {
        }

        private KnowledgeWorld(EngineSettings settings, SeededRandom random)
        {
            _settings = settings;
            _random = random;
        }

        /// <summary>Adds a person. Traits are copied; they are 50 when omitted.</summary>
        public void AddPerson(string personId, Traits? traits = null)
        {
            if (_people.ContainsKey(personId))
                throw new ArgumentException($"Person '{personId}' already exists.", nameof(personId));
            var person = new PersonState(personId, traits?.Copy() ?? new Traits());
            _people.Add(personId, person);
            _peopleInOrder.Add(person);
        }

        /// <summary>
        /// The traits of a person right now. It is a copy: to change them, give it back to <see cref="SetTraits"/>.
        /// </summary>
        public Traits GetTraits(string personId)
        {
            return GetPerson(personId).Traits.Copy();
        }

        /// <summary>
        /// Gives a person other traits, for example when a stat of your game has changed. Traits are copied. From now on the
        /// person hears, tells, lies and defends according to them, and also answers so when asked about older claims. What
        /// they believe, whom they trust and like and what they have already said stays as it is. Only whether they reject a
        /// far-fetched claim or are undecided about it follows their skepticism of the moment. Claims that have grown old for
        /// them (<see cref="EngineSettings.EagernessDays"/>) stay old, also if they become talkative.
        /// </summary>
        public void SetTraits(string personId, Traits traits)
        {
            if (traits == null)
                throw new ArgumentNullException(nameof(traits));
            GetPerson(personId).Traits = traits.Copy();
        }

        /// <summary>
        /// Adds a claim about nobody in particular. It may be true or false; the engine does not know.
        /// </summary>
        /// <param name="claimId">Unique id of the claim.</param>
        /// <param name="topicId">The topic it belongs to; importance is set per topic.</param>
        /// <param name="exaggeration">
        /// How far-fetched the claim sounds, 0-100: 0 is ordinary. The higher, the less words convince, and the more people
        /// reject it (<see cref="Stance.Disbelieves"/>), the skeptical ones first. At 100 everyone who does not believe it
        /// rejects it, and only gullible people can come to believe it from words alone.
        /// It says nothing about whether the claim is true.
        /// </param>
        /// <param name="believability">
        /// How readily people accept the claim, 0-100: at 0 a skeptic holds back as much as they can, at 100 skepticism
        /// does not matter and only trust counts, unless the claim is exaggerated. It says nothing about whether the claim is true either.
        /// </param>
        public void AddClaim(string claimId, string topicId, int exaggeration = 0, int believability = 0)
        {
            AddClaim(claimId, topicId, about: null, Tone.Good, exaggeration, believability);
        }

        /// <summary>Adds a claim that speaks well or badly of a person, who must already be added.</summary>
        /// <param name="claimId">Unique id of the claim.</param>
        /// <param name="topicId">The topic it belongs to; importance is set per topic.</param>
        /// <param name="aboutPersonId">The person it is about.</param>
        /// <param name="tone">Whether it speaks well or badly of that person.</param>
        /// <param name="exaggeration">
        /// How far-fetched the claim sounds, 0-100: 0 is ordinary. The higher, the less words convince, and the more people
        /// reject it (<see cref="Stance.Disbelieves"/>), the skeptical ones first. At 100 everyone who does not believe it
        /// rejects it, and only gullible people can come to believe it from words alone.
        /// It says nothing about whether the claim is true.
        /// </param>
        /// <param name="believability">
        /// How readily people accept the claim, 0-100: at 0 a skeptic holds back as much as they can, at 100 skepticism
        /// does not matter and only trust counts, unless the claim is exaggerated. It says nothing about whether the claim is true either.
        /// </param>
        public void AddClaim(string claimId, string topicId, string aboutPersonId, Tone tone, int exaggeration = 0, int believability = 0)
        {
            if (tone != Tone.Good && tone != Tone.Bad)
                throw new ArgumentOutOfRangeException(nameof(tone), tone, "Unknown tone.");
            AddClaim(claimId, topicId, GetPerson(aboutPersonId), tone, exaggeration, believability);
        }

        private void AddClaim(string claimId, string topicId, PersonState? about, Tone tone, int exaggeration, int believability)
        {
            Guard.Percent(exaggeration, nameof(exaggeration));
            Guard.Percent(believability, nameof(believability));
            if (topicId == null)
                throw new ArgumentNullException(nameof(topicId));
            if (_claims.ContainsKey(claimId))
                throw new ArgumentException($"Claim '{claimId}' already exists.", nameof(claimId));
            _claims.Add(claimId, new ClaimState(claimId, topicId, about, tone, exaggeration, believability));
        }

        /// <summary>Declares that two claims cannot both be true.</summary>
        public void AddContradiction(string claimId, string otherClaimId)
        {
            ClaimState claim = GetClaim(claimId);
            ClaimState other = GetClaim(otherClaimId);
            if (claim == other)
                throw new ArgumentException("A claim cannot contradict itself.", nameof(otherClaimId));
            if (claim.Rivals.Contains(other))
                return;
            claim.Rivals.Add(other);
            other.Rivals.Add(claim);
        }

        /// <summary>
        /// Makes a claim the secret of a person. When the owner tells it, anyone who trusts them believes it.
        /// On their own, the owner never tells it, and those who heard it from the owner only do if they are too talkative
        /// to keep a secret. For everyone else it is gossip like any other claim, and they do not know that it is a secret.
        /// Tell still works for everyone. A claim has one owner; a later call replaces them.
        /// </summary>
        public void SetSecret(string claimId, string ownerPersonId)
        {
            ClaimState claim = GetClaim(claimId);
            claim.SecretOf = GetPerson(ownerPersonId);
        }

        /// <summary>Sets how much one person trusts another, 0-100. Trust is one way.</summary>
        public void SetTrust(string personId, string trustedPersonId, int trust)
        {
            PersonState person = GetPerson(personId);
            PersonState trusted = GetPerson(trustedPersonId);
            person.TrustByPerson[trusted.Id] = Guard.Percent(trust, nameof(trust));
        }

        /// <summary>
        /// Sets how much one person likes another, 0-100: 0 is hatred, 50 neutral, 100 love. Affection is one way
        /// and separate from trust.
        /// </summary>
        public void SetAffection(string personId, string otherPersonId, int affection)
        {
            PersonState person = GetPerson(personId);
            PersonState other = GetPerson(otherPersonId);
            person.AffectionByPerson[other.Id] = Guard.Percent(affection, nameof(affection));
        }

        /// <summary>Sets how much a topic matters to a person, 0-100.</summary>
        public void SetImportance(string personId, string topicId, int importance)
        {
            GetPerson(personId).ImportanceByTopic[topicId] = Guard.Percent(importance, nameof(importance));
        }

        /// <summary>Sets a belief the person already has, without anyone telling them or showing proof. Contradicting beliefs are dropped; affection and trust stay as they are.</summary>
        public void SetBelief(string personId, string claimId, int strength)
        {
            Guard.Percent(strength, nameof(strength));
            PersonState person = GetPerson(personId);
            ClaimState claim = GetClaim(claimId);
            if (strength > 0)
                BreakRivals(person, claim);

            BeliefState belief = person.FindOrAdd(claim);
            belief.Strength = strength;
            belief.SawProof = false;
            belief.ConvincedOnDay = null;
        }

        /// <summary>
        /// One person told another a claim. Only the listener changes: what they believe and, if they come to believe
        /// something bad about a person or its opposite, how much they like and trust that person.
        /// They also lose trust in those who told them what they think is wrong.
        /// Whether the speaker knows or believes the claim is not checked, because people can lie.
        /// </summary>
        public Reaction Tell(string speakerId, string listenerId, string claimId, int day)
        {
            PersonState speaker = GetPerson(speakerId);
            PersonState listener = GetPerson(listenerId);
            ClaimState claim = GetClaim(claimId);
            if (speaker == listener)
                throw new ArgumentException("A person cannot tell something to themselves.", nameof(listenerId));

            BeliefState belief = listener.FindOrAdd(claim);
            bool cares = Cares(listener, claim);

            // A repeat has no effect, unless the person ignored it before and cares now.
            bool isRepeat = belief.Hearings.Exists(
                hearing => hearing.FromId == speaker.Id && !hearing.Denied && (!hearing.Ignored || !cares));
            if (!isRepeat)
            {
                belief.Hearings.Add(new Hearing(speaker.Id, day, ignored: !cares));
                speaker.Told.Add(claim);
                if (cares)
                {
                    bool believedBefore = IsBelieved(belief);
                    ApplyWords(listener, belief, speaker);
                    if (!believedBefore && IsBelieved(belief))
                    {
                        belief.ConvincedOnDay = day;
                        belief.HearingsBefore = belief.Hearings.Count - 1;
                    }
                    UpdateRelationships(listener, belief, believedBefore);
                    JudgeEarlierTellers(listener, belief, believedBefore);
                    JudgeSpeaker(listener, belief, speaker);
                }
            }

            return React(listener, belief, isNew: !isRepeat);
        }

        /// <summary>
        /// A person saw proof of a claim with their own eyes. Contradicting beliefs break at once.
        /// A very stubborn person who held such a belief is left believing neither, until they see the proof again.
        /// </summary>
        public Reaction ShowProof(string personId, string claimId)
        {
            PersonState person = GetPerson(personId);
            ClaimState claim = GetClaim(claimId);

            BeliefState belief = person.FindOrAdd(claim);
            bool isNew = !belief.SawProof || belief.Strength < 100;
            if (isNew)
            {
                bool believedBefore = IsBelieved(belief);
                bool refuses = !belief.SawProof && WouldRefuseProof(person, claim);
                BreakRivals(person, claim);
                belief.SawProof = true;
                belief.ConvincedOnDay = _lastSpreadDay;
                belief.HearingsBefore = belief.Hearings.Count;
                if (!refuses)
                    belief.Strength = 100;
                UpdateRelationships(person, belief, believedBefore);
                JudgeEarlierTellers(person, belief, believedBefore);
            }

            return React(person, belief, isNew);
        }

        /// <summary>What a person thinks about one claim. The stance is Unaware if they never came across it.</summary>
        public Belief GetBelief(string personId, string claimId)
        {
            PersonState person = GetPerson(personId);
            ClaimState claim = GetClaim(claimId);
            BeliefState? belief = person.Find(claim);
            return belief == null
                ? new Belief(claim.Id, Stance.Unaware, 0, false, Array.Empty<Hearing>())
                : Snapshot(person, belief);
        }

        /// <summary>Everything this person knows of, and nothing else, in the order they learned it.</summary>
        public IReadOnlyList<Belief> GetKnown(string personId)
        {
            PersonState person = GetPerson(personId);
            return person.Beliefs.Select(belief => Snapshot(person, belief)).ToList().AsReadOnly();
        }

        /// <summary>
        /// Whether the person would stand up for the one a bad claim is about. Only someone who believes the opposite does,
        /// and only out of affection or honesty; someone with a motive to lie or who keeps the claim secret does not. This is just an answer: nobody speaks and nothing changes.
        /// </summary>
        public bool WouldDefend(string personId, string claimId)
        {
            PersonState person = GetPerson(personId);
            BeliefState? belief = person.Find(GetClaim(claimId));
            return belief != null && WouldDefend(person, belief, day: null);
        }

        private bool WouldDefend(PersonState person, BeliefState belief, int? day)
        {
            ClaimState claim = belief.Claim;
            if (claim.About == null || claim.Tone != Tone.Bad)
                return false;
            if (!HoldsOpposite(person, belief) || KeepsSecret(person, claim))
                return false;
            if (MotiveToLie(person, belief, day) != LieMotive.None)
                return false;

            return AffectionOf(person, claim.About) >= _settings.DefendAtAffection
                || person.Traits.Honesty >= _settings.DefendAtHonesty;
        }

        /// <summary>
        /// Words first wear down opposing beliefs. Only what is left after those are gone feeds the new belief.
        /// </summary>
        private void ApplyWords(PersonState listener, BeliefState belief, PersonState speaker)
        {
            List<BeliefState> rivals = listener.FindRivals(belief.Claim);

            // Words cannot undo what the person saw with their own eyes.
            if (rivals.Exists(rival => rival.SawProof))
                return;

            ClaimState claim = belief.Claim;
            bool confides = Confides(speaker, claim);
            int believability = confides ? 100 : claim.Believability;
            int impact = ImpactRules.Impact(_settings, TrustOf(listener, speaker), listener.Traits.Skepticism, believability);
            if (claim.About != null)
            {
                int leaned = ImpactRules.Lean(_settings, impact, AffectionOf(listener, claim.About), claim.Tone);
                impact = confides ? Math.Max(impact, leaned) : leaned;
            }
            impact = ImpactRules.Doubt(impact, claim.Exaggeration, listener.Traits.Skepticism);
            int wear = ImpactRules.Wear(_settings, impact, listener.Traits.Stubbornness);

            int resistance = 0;
            bool rivalsGone = true;
            foreach (BeliefState rival in rivals)
            {
                resistance = Math.Max(resistance, rival.Strength);
                rival.Strength = Math.Max(0, rival.Strength - wear);
                if (rival.Strength > 0)
                    rivalsGone = false;
            }

            if (rivalsGone)
                belief.Strength = Math.Min(100, belief.Strength + impact - resistance);
        }

        /// <summary>
        /// Whether the speaker gives away their own secret. Nobody doubts that, except for lack of trust.
        /// Speaking well of oneself is not giving anything away.
        /// </summary>
        private static bool Confides(PersonState speaker, ClaimState claim)
        {
            return claim.SecretOf == speaker && !(claim.About == speaker && claim.Tone == Tone.Good);
        }

        /// <summary>Only a stubborn person with an old belief to defend refuses what they see.</summary>
        private bool WouldRefuseProof(PersonState person, ClaimState claim)
        {
            return person.Traits.Stubbornness >= _settings.RefuseProofAt
                && BelievesRival(person, claim);
        }

        private bool BelievesRival(PersonState person, ClaimState claim)
        {
            foreach (ClaimState rival in claim.Rivals)
            {
                BeliefState? belief = person.Find(rival);
                if (belief != null && IsBelieved(belief))
                    return true;
            }
            return false;
        }

        private static void BreakRivals(PersonState person, ClaimState claim)
        {
            foreach (BeliefState rival in person.FindRivals(claim))
            {
                rival.Strength = 0;
                rival.SawProof = false;
            }
        }

        private Reaction React(PersonState person, BeliefState belief, bool isNew)
        {
            int intensity = Cares(person, belief.Claim)
                ? ImpactRules.Intensity(_settings, ImportanceOf(person, belief.Claim), person.Traits.Anger)
                : 0;
            return new Reaction(StanceOf(person, belief), intensity, isNew);
        }

        private Stance StanceOf(PersonState person, BeliefState belief)
        {
            if (belief.Strength >= _settings.BelieveAt)
                return Stance.Believes;
            if (!Cares(person, belief.Claim))
                return Stance.Indifferent;
            return BelievesRival(person, belief.Claim) || FindsImpossible(person, belief) ? Stance.Disbelieves : Stance.Undecided;
        }

        /// <summary>
        /// Rejects the claim because they believe something against it. Only then do they have something to say against
        /// it, a truth to hide or a reason to blame somebody.
        /// </summary>
        private bool HoldsOpposite(PersonState person, BeliefState belief)
        {
            return !IsBelieved(belief) && Cares(person, belief.Claim) && BelievesRival(person, belief.Claim);
        }

        /// <summary>
        /// Rejects the claim only because it sounds too far-fetched to them. Apart from how they put it, they act like
        /// somebody undecided.
        /// </summary>
        private bool FindsImpossible(PersonState person, BeliefState belief)
        {
            return !IsBelieved(belief) && !belief.SawProof
                && Cares(person, belief.Claim) && !BelievesRival(person, belief.Claim)
                && ImpactRules.SoundsImpossible(_settings, belief.Claim.Exaggeration, person.Traits.Skepticism);
        }

        private Belief Snapshot(PersonState person, BeliefState belief)
        {
            return new Belief(
                belief.Claim.Id,
                StanceOf(person, belief),
                belief.Strength,
                belief.SawProof,
                Array.AsReadOnly(belief.Hearings.ToArray()));
        }

        private bool Cares(PersonState person, ClaimState claim)
        {
            return ImportanceOf(person, claim) >= _settings.CareAt;
        }

        private int ImportanceOf(PersonState person, ClaimState claim)
        {
            return person.ImportanceByTopic.TryGetValue(claim.TopicId, out int importance)
                ? importance
                : _settings.DefaultImportance;
        }

        private int TrustOf(PersonState listener, PersonState speaker)
        {
            return listener.TrustByPerson.TryGetValue(speaker.Id, out int trust) ? trust : _settings.DefaultTrust;
        }

        private int AffectionOf(PersonState person, PersonState other)
        {
            if (person.AffectionByPerson.TryGetValue(other.Id, out int affection))
                return affection;
            return person == other ? _settings.DefaultSelfAffection : _settings.DefaultAffection;
        }

        internal bool Knows(string personId) => _people.ContainsKey(personId);

        private PersonState GetPerson(string personId)
        {
            return _people.TryGetValue(personId, out PersonState? person)
                ? person
                : throw new ArgumentException($"Unknown person '{personId}'.", nameof(personId));
        }

        private ClaimState GetClaim(string claimId)
        {
            return _claims.TryGetValue(claimId, out ClaimState? claim)
                ? claim
                : throw new ArgumentException($"Unknown claim '{claimId}'.", nameof(claimId));
        }
    }
}
