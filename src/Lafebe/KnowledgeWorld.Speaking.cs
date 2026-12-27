using System.Collections.Generic;

namespace Lafebe
{
    // What a person says, which is not always what they believe.
    public sealed partial class KnowledgeWorld
    {
        /// <summary>
        /// What the person would say about a claim with what they know right now. Nobody speaks and nothing changes.
        /// Someone who never heard the claim from anybody has nothing to say about it.
        /// </summary>
        public Speech WhatWouldSay(string personId, string claimId)
        {
            PersonState person = GetPerson(personId);
            BeliefState? belief = person.Find(GetClaim(claimId));
            return belief == null || !belief.WasHeardBefore(day: null)
                ? Speech.Silence
                : DecideSpeech(person, belief, day: null, LiesOf(person, day: null));
        }

        /// <summary>
        /// The one place that decides what a person says about a claim they heard. On a given day, what they heard or
        /// were talked into that same day does not count yet; without a day, everything they know counts.
        /// The lies are those of <see cref="LiesOf"/> for the same day; they are the same for every claim.
        /// </summary>
        private Speech DecideSpeech(PersonState person, BeliefState heard, int? day, List<Speech> lies)
        {
            if (KeepsSecret(person, heard.Claim))
                return Speech.Silence;

            Speech speech = DecideFreely(person, heard, day, lies);
            if (speech.Claim != null && !SpeaksBadlyOf(speech.Claim, person) && !KeepsSecret(person, speech.Claim))
                return speech;

            // Somebody who calls the accusation a lie when they pass on another claim gives the same answer when asked.
            // While a day passes this adds nothing: they tell that other claim anyway.
            ClaimState? told = day == null && HoldsOpposite(person, heard)
                ? ToldAgainst(person, heard.Claim, lies)
                : null;
            return told == null ? Speech.Silence : new Speech(SpeechKind.CounterClaim, told, LieMotive.None, denied: heard.Claim);
        }

        private Speech DecideFreely(PersonState person, BeliefState heard, int? day, List<Speech> lies)
        {
            if (!Cares(person, heard.Claim))
                return Speech.Silence;

            // A liar sticks to the lie, also when the talk is about something that contradicts it.
            foreach (Speech lie in lies)
            {
                if (lie.Claim == heard.Claim || Contradicts(lie, heard.Claim))
                    return lie;
            }

            // Whoever only finds it impossible has nothing to say against it. They talk about it all the same.
            if (!HoldsOpposite(person, heard))
                return new Speech(SpeechKind.Claim, heard.Claim, LieMotive.None, AccusationAgainst(person, heard.Claim, day));

            ClaimState? opposite = WouldDefend(person, heard, day)
                ? StrongestCounterClaim(person, heard.Claim, day, lies)
                : null;
            return opposite == null
                ? Speech.Silence
                : new Speech(SpeechKind.CounterClaim, opposite, LieMotive.None, denied: heard.Claim);
        }

        /// <summary>
        /// What the person heard and passes on while calling the accusation a lie; null if they never do that.
        /// The one they believe most, the first learned one if equal.
        /// </summary>
        private ClaimState? ToldAgainst(PersonState person, ClaimState accusation, List<Speech> lies)
        {
            BeliefState? strongest = null;
            foreach (BeliefState rival in person.FindRivals(accusation))
            {
                // Nobody passes on a claim whose opposite they believe. Leaving it out here also keeps two rejected claims from asking each other forever.
                if (!rival.WasHeardBefore(day: null) || HoldsOpposite(person, rival))
                    continue;
                Speech speech = DecideSpeech(person, rival, day: null, lies);
                if (speech.Kind == SpeechKind.Claim && speech.Denied == accusation
                    && (strongest == null || rival.Strength > strongest.Strength))
                    strongest = rival;
            }
            return strongest?.Claim;
        }

        /// <summary>
        /// The accusation somebody has to mention when they say something that contradicts it, so that the listener
        /// understands why: the first one they heard of, do not believe and do not keep secret. Null if there is none.
        /// </summary>
        private ClaimState? AccusationAgainst(PersonState person, ClaimState claim, int? day)
        {
            BeliefState? first = null;
            foreach (ClaimState rival in claim.Rivals)
            {
                if (rival.About == null || rival.Tone != Tone.Bad)
                    continue;
                BeliefState? accusation = person.Find(rival);
                if (accusation != null && (first == null || accusation.Position < first.Position)
                    && accusation.WasHeardBefore(day)
                    && HoldsOpposite(person, accusation)
                    && BelievedOpposites(person, rival, day).Count > 0
                    && !KeepsSecret(person, rival))
                    first = accusation;
            }
            return first?.Claim;
        }

        /// <summary>The lies a person tells. Of two that contradict each other they stick to the first learned one.</summary>
        private List<Speech> LiesOf(PersonState person, int? day)
        {
            var lies = new List<Speech>();
            foreach (BeliefState belief in person.Beliefs)
            {
                LieMotive motive = MotiveToLie(person, belief, day);
                if (motive != LieMotive.None && !lies.Exists(other => Contradicts(other, belief.Claim)))
                    lies.Add(new Speech(SpeechKind.Lie, belief.Claim, motive));
            }
            return lies;
        }

        /// <summary>
        /// Why the person would repeat a bad claim about someone else that they know to be wrong.
        /// Honest people never do, and nobody lies without a motive.
        /// </summary>
        private LieMotive MotiveToLie(PersonState person, BeliefState heard, int? day)
        {
            ClaimState claim = heard.Claim;
            if (person.Traits.Honesty >= _settings.LieBelowHonesty)
                return LieMotive.None;
            if (claim.About == null || claim.About == person || claim.Tone != Tone.Bad)
                return LieMotive.None;
            if (!heard.WasHeardBefore(day) || !HoldsOpposite(person, heard))
                return LieMotive.None;

            List<BeliefState> truths = BelievedOpposites(person, claim, day);
            if (truths.Count == 0)
                return LieMotive.None;

            if (truths.Exists(truth => SpeaksBadlyOf(truth.Claim, person)))
                return LieMotive.HideGuilt;
            if (person.Traits.Pride >= _settings.LieAtPride && person.Told.Contains(claim))
                return LieMotive.SavePride;
            if (AffectionOf(person, claim.About) <= _settings.LieAtAffection)
                return LieMotive.Anger;
            return LieMotive.None;
        }

        /// <summary>
        /// The contradicting claim the person believes most, the first learned one if equal,
        /// leaving out what would expose their own lies or a secret they keep.
        /// </summary>
        private ClaimState? StrongestCounterClaim(PersonState person, ClaimState claim, int? day, List<Speech> lies)
        {
            BeliefState? strongest = null;
            foreach (BeliefState opposite in BelievedOpposites(person, claim, day))
            {
                if (KeepsSecret(person, opposite.Claim) || lies.Exists(lie => Contradicts(lie, opposite.Claim)))
                    continue;
                if (strongest == null || opposite.Strength > strongest.Strength)
                    strongest = opposite;
            }
            return strongest?.Claim;
        }

        /// <summary>What the person believes against the claim, except what they were talked into on that very day.</summary>
        private List<BeliefState> BelievedOpposites(PersonState person, ClaimState claim, int? day)
        {
            List<BeliefState> rivals = person.FindRivals(claim);
            return rivals.FindAll(rival => IsBelieved(rival) && !(rival.ConvincedOnDay >= day));
        }

        private static bool Contradicts(Speech speech, ClaimState claim)
        {
            return speech.Claim != null && speech.Claim.Rivals.Contains(claim);
        }

        /// <summary>The owner always keeps a secret; those who heard it from the owner do if they are not too talkative.</summary>
        private bool KeepsSecret(PersonState person, ClaimState claim)
        {
            return claim.SecretOf == person
                || (person.Traits.Talkativeness < _settings.TellSecretsAtTalkativeness && WasToldInSecret(person, claim));
        }

        /// <summary>Whether the owner of the secret told it to the person. Only then do they know that it is a secret.</summary>
        private static bool WasToldInSecret(PersonState person, ClaimState claim)
        {
            return claim.SecretOf != null && WasTold(person, claim.SecretOf, claim);
        }

        private static bool SpeaksBadlyOf(ClaimState claim, PersonState person)
        {
            return claim.About == person && claim.Tone == Tone.Bad;
        }
    }
}
