using System;

namespace Lafebe
{
    // How believing something about a person changes the affection for them and the trust in them.
    public sealed partial class KnowledgeWorld
    {
        /// <summary>
        /// Sets what one person feels for another at the start: trust and affection together. It is one way, and it does
        /// not make the two talk to each other; that is what AddRelationship is for.
        /// </summary>
        public void SetAttitude(string personId, string otherPersonId, AttitudePreset preset)
        {
            var (trust, affection) = NumbersOf(preset);
            if (GetPerson(personId) == GetPerson(otherPersonId))
                throw new ArgumentException("An attitude is towards somebody else.", nameof(otherPersonId));
            SetTrust(personId, otherPersonId, trust);
            SetAffection(personId, otherPersonId, affection);
        }

        internal static (int Trust, int Affection) NumbersOf(AttitudePreset preset)
        {
            return preset switch
            {
                AttitudePreset.Family => (75, 90),
                AttitudePreset.CloseFriend => (85, 80),
                AttitudePreset.Friend => (70, 70),
                AttitudePreset.Acquaintance => (50, 50),
                AttitudePreset.Rival => (30, 30),
                AttitudePreset.Enemy => (10, 10),
                _ => throw new ArgumentOutOfRangeException(nameof(preset), preset, "Unknown preset.")
            };
        }

        /// <summary>How much one person trusts another right now, 0-100.</summary>
        public int GetTrust(string personId, string trustedPersonId)
        {
            return TrustOf(GetPerson(personId), GetPerson(trustedPersonId));
        }

        /// <summary>How much one person likes another right now, 0-100.</summary>
        public int GetAffection(string personId, string otherPersonId)
        {
            return AffectionOf(GetPerson(personId), GetPerson(otherPersonId));
        }

        /// <summary>
        /// Called after a person heard a claim or saw its proof. If they now believe it, they make up with
        /// those it clears and turn against the one it speaks badly of.
        /// </summary>
        private void UpdateRelationships(PersonState person, BeliefState belief, bool believedBefore)
        {
            if (!IsBelieved(belief))
                return;

            foreach (BeliefState refuted in person.FindRivals(belief.Claim))
            {
                if (IsAnotherAccusation(belief.Claim, refuted.Claim))
                    CarryOver(refuted, belief);
                else
                    MakeUp(person, refuted);
            }
            if (!believedBefore)
                TurnAgainst(person, belief);
        }

        /// <summary>One bad claim about a person replacing another does not clear them.</summary>
        private static bool IsAnotherAccusation(ClaimState claim, ClaimState refuted)
        {
            return claim.Tone == Tone.Bad && refuted.Tone == Tone.Bad && claim.About == refuted.About;
        }

        /// <summary>The loss stays in force, now because of the new claim, and can come back when that one is refuted.</summary>
        private static void CarryOver(BeliefState refuted, BeliefState belief)
        {
            if (refuted.Loss == null)
                return;
            belief.Loss = refuted.Loss.Plus(belief.Loss);
            refuted.Loss = null;
        }

        private void TurnAgainst(PersonState person, BeliefState belief)
        {
            PersonState? about = belief.Claim.About;
            if (about == null || about == person || belief.Claim.Tone != Tone.Bad)
                return;

            // A loss is still in force from before: it does not count twice.
            if (belief.Loss != null || !Cares(person, belief.Claim))
                return;

            int affection = AffectionOf(person, about);
            int trust = TrustOf(person, about);
            int drop = ImpactRules.RelationshipDrop(_settings, ImportanceOf(person, belief.Claim));
            var loss = new RelationshipLoss(Math.Min(affection, drop), Math.Min(trust, drop));

            person.AffectionByPerson[about.Id] = affection - loss.Affection;
            person.TrustByPerson[about.Id] = trust - loss.Trust;
            belief.Loss = loss;
        }

        private void MakeUp(PersonState person, BeliefState refuted)
        {
            PersonState? about = refuted.Claim.About;
            RelationshipLoss? loss = refuted.Loss;
            if (about == null || loss == null)
                return;

            // Added to the current numbers, so that anything the game set in the meantime is kept.
            int affection = AffectionOf(person, about) + ImpactRules.Recovered(_settings, loss.Affection);
            int trust = TrustOf(person, about) + ImpactRules.Recovered(_settings, loss.Trust);

            person.AffectionByPerson[about.Id] = Math.Min(100, affection);
            person.TrustByPerson[about.Id] = Math.Min(100, trust);
            refuted.Loss = null;
        }

        private bool IsBelieved(BeliefState belief)
        {
            return belief.Strength >= _settings.BelieveAt;
        }
    }
}
