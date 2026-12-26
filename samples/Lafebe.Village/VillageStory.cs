using System;
using System.Collections.Generic;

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

        /// <summary>The ids of all claims of this story.</summary>
        public IReadOnlyList<string> Claims => _claims;

        /// <summary>Whether two claims of this story cannot both be true.</summary>
        public bool Contradicts(string claimId, string otherClaimId) =>
            _contradictions.Contains((claimId, otherClaimId)) || _contradictions.Contains((otherClaimId, claimId));

        private protected void SetContradiction(string claimId, string otherClaimId)
        {
            _contradictions.Add((claimId, otherClaimId));
            World.AddContradiction(claimId, otherClaimId);
        }

        private protected void SetSentence(string claimId, string sentence)
        {
            _claims.Add(claimId);
            _sentences.Add(claimId, sentence);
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
