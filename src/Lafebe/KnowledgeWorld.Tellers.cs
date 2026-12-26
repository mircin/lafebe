using System;
using System.Collections.Generic;

namespace Lafebe
{
    // How trust in a teller falls once the listener finds out that what they were told is wrong.
    public sealed partial class KnowledgeWorld
    {
        /// <summary>
        /// The person found out that somebody lied to them: that the liar knew the claim to be wrong when they told it.
        /// Nothing happens if they never heard the claim from them. Otherwise they know about the lie from now on,
        /// and if they care about the topic, their trust in the liar falls.
        /// What they believe about the claim itself does not change; use ShowProof for that.
        /// </summary>
        public void ExposeLie(string personId, string liarId, string claimId)
        {
            PersonState person = GetPerson(personId);
            PersonState liar = GetPerson(liarId);
            BeliefState? belief = person.Find(GetClaim(claimId));
            if (belief == null || !WasTold(person, liar, belief.Claim))
                return;
            if (!belief.ExposedLiars.Contains(liar))
                belief.ExposedLiars.Add(liar);
            Blame(person, belief, liar, lied: true);
        }

        /// <summary>
        /// Called after a person heard a claim or saw its proof. If they now believe it, those who told them the
        /// opposite before lose trust. Only uses what this person believes: whether a teller really lied is something
        /// the engine knows but the person does not.
        /// </summary>
        private void JudgeEarlierTellers(PersonState person, BeliefState belief, bool believedBefore)
        {
            if (!IsBelieved(belief))
                return;
            foreach (BeliefState rival in person.FindRivals(belief.Claim))
                BlameTellers(person, rival, truth: belief.Claim, isNewBelief: !believedBefore);
        }

        /// <summary>
        /// Called after a person heard a claim. If they still believe the opposite, the speaker loses trust.
        /// </summary>
        private void JudgeSpeaker(PersonState listener, BeliefState heard, PersonState speaker)
        {
            List<BeliefState> truths = listener.FindRivals(heard.Claim).FindAll(IsBelieved);
            if (truths.Count > 0)
                Blame(listener, heard, speaker, lied: truths.Exists(truth => SpeaksBadlyOf(truth.Claim, speaker)));
        }

        /// <summary>
        /// Those who told the wrong claim were mistaken, except the one the truth accuses: they must have known.
        /// </summary>
        private void BlameTellers(PersonState person, BeliefState wrong, ClaimState truth, bool isNewBelief)
        {
            foreach (Hearing hearing in wrong.Hearings)
            {
                if (hearing.Denied)
                    continue;
                PersonState teller = GetPerson(hearing.FromId);
                bool lied = SpeaksBadlyOf(truth, teller);
                if (lied || isNewBelief)
                    Blame(person, wrong, teller, lied);
            }
        }

        /// <summary>
        /// Lowers the trust once per claim and teller. If a mistake later turns out to be a lie,
        /// only the difference is added.
        /// </summary>
        private void Blame(PersonState person, BeliefState wrong, PersonState teller, bool lied)
        {
            if (!Cares(person, wrong.Claim))
                return;
            wrong.BlameByTeller.TryGetValue(teller.Id, out TellerBlame? earlier);
            if (earlier != null && (earlier.Lied || !lied))
                return;

            int fullDrop = lied ? _settings.LiarTrustDrop : _settings.MistakenTrustDrop;
            int total = ImpactRules.TrustDrop(fullDrop, ImportanceOf(person, wrong.Claim));
            int lostBefore = earlier?.Lost ?? 0;
            int trust = TrustOf(person, teller);
            int drop = Math.Clamp(total - lostBefore, 0, trust);

            person.TrustByPerson[teller.Id] = trust - drop;
            wrong.BlameByTeller[teller.Id] = new TellerBlame(lostBefore + drop, lied);
        }
    }
}
