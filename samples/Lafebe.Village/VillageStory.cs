using System;
using System.Collections.Generic;
using System.Linq;

namespace Lafebe.Village
{
    /// <summary>
    /// The village with one story in it. It starts on day 0; every call of
    /// <see cref="AdvanceDay"/> plays the next day.
    /// </summary>
    public abstract class VillageStory
    {
        /// <summary>How many days a story is meant to run.</summary>
        public const int Length = 10;

        private readonly Dictionary<string, string> _sentences = new Dictionary<string, string>();
        private readonly Dictionary<string, string> _texts = new Dictionary<string, string>();
        private readonly List<string> _claims = new List<string>();
        private readonly List<(string, string)> _contradictions = new List<(string, string)>();

        private protected VillageStory(int seed, EngineSettings? settings)
        {
            World = new KnowledgeWorld(settings, seed);
            foreach (Villager person in VillageData.People)
            {
                World.AddPerson(person.Id, new Traits
                {
                    Skepticism = person.Skepticism,
                    Stubbornness = person.Stubbornness,
                    Anger = person.Anger,
                    Talkativeness = person.Talkativeness,
                    Pride = person.Pride,
                    Honesty = person.Honesty
                });
                World.SetPersonText(person.Id, person.Name, person.Description);
            }
            World.AddPerson(VillageData.Player);
            World.SetPersonText(VillageData.Player, VillageData.PlayerName);

            foreach (Villager person in VillageData.People)
            {
                if (person.AffectionForHalil is int affection)
                    World.SetAffection(person.Id, VillageData.Halil, affection);
            }
            foreach (VillageTie tie in VillageData.Ties)
            {
                World.AddRelationship(tie.FirstId, tie.SecondId);
                World.SetTrust(tie.FirstId, tie.SecondId, tie.FirstTrustsSecond);
                World.SetTrust(tie.SecondId, tie.FirstId, tie.SecondTrustsFirst);
            }
            foreach (VillageFeeling feeling in VillageData.Feelings)
            {
                if (feeling.Trust is int trust)
                    World.SetTrust(feeling.FromId, feeling.ToId, trust);
                if (feeling.Affection is int affection)
                    World.SetAffection(feeling.FromId, feeling.ToId, affection);
            }
        }

        /// <summary>The engine with the current state of the village.</summary>
        public KnowledgeWorld World { get; }

        /// <summary>The last day that was played; 0 at the start.</summary>
        public int Day { get; private set; }

        /// <summary>The id of the claim the story is about.</summary>
        public abstract string Rumor { get; }

        /// <summary>The person whose secret the <see cref="Rumor"/> is; null if it is not a secret.</summary>
        public virtual string? RumorOwner => null;

        /// <summary>The sentence of a claim of this story, as in the character texts.</summary>
        public string SentenceOf(string claimId) => _sentences[claimId];

        /// <summary>The sentence of any claim in the character texts, also of one that says that a rumor of the player is a lie.</summary>
        public string TextOf(string claimId) => _texts[claimId];

        /// <summary>Whether there is such a claim.</summary>
        public bool HasText(string claimId) => _texts.ContainsKey(claimId);

        /// <summary>The ids of the claims of this story; what somebody says against a rumor of the player is not one of them.</summary>
        public IReadOnlyList<string> Claims => _claims;

        /// <summary>Whether two claims of this story cannot both be true.</summary>
        public bool Contradicts(string claimId, string otherClaimId) =>
            _contradictions.Contains((claimId, otherClaimId)) || _contradictions.Contains((otherClaimId, claimId));

        private protected void SetContradiction(string claimId, string otherClaimId)
        {
            NoteContradiction(claimId, otherClaimId);
            World.AddContradiction(claimId, otherClaimId);
        }

        // For claims whose contradiction the engine knows already.
        private protected void NoteContradiction(string claimId, string otherClaimId) => _contradictions.Add((claimId, otherClaimId));

        private protected void SetSentence(string claimId, string sentence)
        {
            _claims.Add(claimId);
            _sentences.Add(claimId, sentence);
            SetText(claimId, sentence);
        }

        private protected void SetText(string claimId, string sentence)
        {
            _texts.Add(claimId, sentence);
            World.SetClaimText(claimId, sentence);
        }

        /// <summary>Plays the next day and returns who told what to whom.</summary>
        public IReadOnlyList<Telling> AdvanceDay()
        {
            Day++;
            IReadOnlyList<Telling> tellings = World.AdvanceDay(Day);
            EndDay();
            return tellings;
        }

        /// <summary>What the story itself makes happen after the conversations of a day.</summary>
        private protected virtual void EndDay()
        {
        }
    }

    /// <summary>
    /// Bread is missing from the storehouse. Most of the village thinks that Halil is honest, and only Duran knows who
    /// the thief is. What happens next is up to the stories built on this.
    /// </summary>
    public abstract class BreadStory : VillageStory
    {
        /// <summary>The topic of all claims of this story.</summary>
        public const string Topic = "bread";

        /// <summary>The slander.</summary>
        public const string HalilSteals = "halil_steals";

        /// <summary>What most of the village believes at the start.</summary>
        public const string HalilIsHonest = "halil_is_honest";

        /// <summary>The truth.</summary>
        public const string DuranSteals = "duran_steals";

        /// <inheritdoc/>
        public override string Rumor => HalilSteals;

        private protected BreadStory(int seed, EngineSettings? settings) : base(seed, settings)
        {
            World.AddClaim(HalilSteals, Topic, VillageData.Halil, Tone.Bad);
            World.AddClaim(HalilIsHonest, Topic, VillageData.Halil, Tone.Good);
            World.AddClaim(DuranSteals, Topic, VillageData.Duran, Tone.Bad);
            SetContradiction(HalilSteals, HalilIsHonest);
            SetContradiction(HalilSteals, DuranSteals);
            SetSentence(HalilSteals, "Halil is stealing the bread from the village storehouse.");
            SetSentence(HalilIsHonest, "Halil is honest.");
            SetSentence(DuranSteals, "Duran is stealing the bread from the village storehouse.");

            foreach (Villager person in VillageData.People)
            {
                World.SetImportance(person.Id, Topic, person.TheftImportance);
                if (person.BeliefInHalil is int strength)
                    World.SetBelief(person.Id, HalilIsHonest, strength);
            }
            World.ShowProof(VillageData.Halil, HalilIsHonest);
            World.ShowProof(VillageData.Duran, DuranSteals);
        }
    }

    /// <summary>
    /// The player blames Halil in front of Nazli, but Duran is the thief, and one day Rustem sees it.
    /// </summary>
    public sealed class SlanderStory : BreadStory
    {
        /// <summary>At the end of this day Rustem sees Duran steal.</summary>
        public const int ProofDay = 5;

        /// <summary>Starts the story; the same seed always plays the same way.</summary>
        public SlanderStory(int seed = 0, EngineSettings? settings = null) : base(seed, settings)
        {
            World.Tell(VillageData.Player, VillageData.Nazli, HalilSteals, day: 0);
        }

        private protected override void EndDay()
        {
            if (Day == ProofDay)
                World.ShowProof(VillageData.Rustem, DuranSteals);
        }
    }

    /// <summary>
    /// Nobody has said anything yet and nobody will see proof. The player decides who hears what.
    /// </summary>
    public sealed class WhisperStory : BreadStory
    {
        // Neither liking nor disliking, which is what the engine assumes about people it was told nothing about.
        private const int Neutral = 50;

        private readonly HashSet<string> _feelingsSet = new HashSet<string>();
        private int? _lastWhisperDay;

        /// <summary>Starts the story; the same seed with the same whispers always plays the same way.</summary>
        public WhisperStory(int seed = 0, EngineSettings? settings = null) : base(seed, settings)
        {
        }

        /// <summary>Whether the player can whisper now: once a day, and not on the last day.</summary>
        public bool CanWhisper => Day < Length && _lastWhisperDay != Day;

        /// <summary>
        /// The player tells a villager a claim after the conversations of the day. It starts to spread the next day.
        /// </summary>
        public Reaction Whisper(string villagerId, string claimId)
        {
            if (!CanWhisper)
                throw new InvalidOperationException("The player can whisper once a day and not on the last day.");
            Reaction reaction = World.Tell(VillageData.Player, villagerId, claimId, Day);
            _lastWhisperDay = Day;
            return reaction;
        }

        /// <summary>
        /// The player tells a villager something of their own. It becomes a claim of the story, unless it already is one.
        /// Nothing about the village changes before the first such rumor.
        /// </summary>
        public Reaction Whisper(string villagerId, OwnRumor rumor)
        {
            if (!CanWhisper)
                throw new InvalidOperationException("The player can whisper once a day and not on the last day.");
            if (VillageData.People.All(person => person.Id != villagerId))
                throw new ArgumentException($"There is no villager '{villagerId}'.", nameof(villagerId));
            if (!Claims.Contains(rumor.ClaimId))
                Add(rumor);
            return Whisper(villagerId, rumor.ClaimId);
        }

        private void Add(OwnRumor rumor)
        {
            string topic = rumor.ClaimId;
            foreach (Villager person in VillageData.People)
                World.SetImportance(person.Id, topic, Math.Min(person.TheftImportance, person.InnImportance));
            if (rumor.AboutId != null)
                SetFeelingsFor(rumor.AboutId);
            rumor.AddTo(World, topic);
            SetSentence(rumor.ClaimId, rumor.Text);
            if (rumor.IsAccusation)
            {
                SetText(rumor.DenialId, "It is a lie when people say: " + rumor.Text);
                NoteContradiction(rumor.ClaimId, rumor.DenialId);
            }
        }

        /// <summary>
        /// The village data mostly say only how people feel about Halil. Whoever talks to somebody else likes them as much as they
        /// trust them. Feelings that a story has already changed stay as they are.
        /// </summary>
        private void SetFeelingsFor(string aboutId)
        {
            if (aboutId == VillageData.Halil || !_feelingsSet.Add(aboutId))
                return;
            foreach (VillageTie tie in VillageData.Ties)
            {
                string? person = tie.FirstId == aboutId ? tie.SecondId : tie.SecondId == aboutId ? tie.FirstId : null;
                if (person != null && !VillageData.Feelings.Any(one => one.FromId == person && one.ToId == aboutId && one.Affection != null)
                    && World.GetAffection(person, aboutId) == Neutral)
                    World.SetAffection(person, aboutId, World.GetTrust(person, aboutId));
            }
        }
    }

    /// <summary>
    /// Asiye thinks of selling the inn and told only Hatice. The player tells Nazli.
    /// </summary>
    public sealed class SecretStory : VillageStory
    {
        /// <summary>The topic of the secret.</summary>
        public const string Topic = "inn";

        /// <summary>The secret.</summary>
        public const string AsiyeLeaves = "asiye_leaves";

        /// <summary>How readily people accept the secret, 0-100: nothing about it is hard to believe.</summary>
        public const int Believability = 60;

        /// <inheritdoc/>
        public override string Rumor => AsiyeLeaves;

        /// <inheritdoc/>
        public override string? RumorOwner => VillageData.Asiye;

        /// <summary>Starts the story; the same seed always plays the same way.</summary>
        public SecretStory(int seed = 0, EngineSettings? settings = null) : base(seed, settings)
        {
            World.AddClaim(AsiyeLeaves, Topic, believability: Believability);
            World.SetSecret(AsiyeLeaves, RumorOwner!);
            SetSentence(AsiyeLeaves, "Asiye is thinking of selling the inn and leaving the village.");
            foreach (Villager person in VillageData.People)
                World.SetImportance(person.Id, Topic, person.InnImportance);

            World.ShowProof(VillageData.Asiye, AsiyeLeaves);
            World.Tell(VillageData.Asiye, VillageData.Hatice, AsiyeLeaves, day: 0);
            World.Tell(VillageData.Player, VillageData.Nazli, AsiyeLeaves, day: 0);
        }
    }
}
