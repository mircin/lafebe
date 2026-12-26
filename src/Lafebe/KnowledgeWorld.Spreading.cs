using System;
using System.Collections.Generic;

namespace Lafebe
{
    // How claims travel by themselves. Hearing and believing are in KnowledgeWorld.cs.
    public sealed partial class KnowledgeWorld
    {
        private int? _lastSpreadDay;

        /// <summary>Declares that two people regularly talk to each other. Claims only spread between such people.</summary>
        public void AddRelationship(string personId, string otherPersonId)
        {
            PersonState person = GetPerson(personId);
            PersonState other = GetPerson(otherPersonId);
            if (person == other)
                throw new ArgumentException("A person cannot have a relationship with themselves.", nameof(otherPersonId));
            if (person.TalksTo.Contains(other))
                return;
            person.TalksTo.Add(other);
            other.TalksTo.Add(person);
        }

        /// <summary>
        /// Lets one day pass: people tell each other what they heard before that day.
        /// Returns who told what to whom, in order, with the reactions. Call it once per day, with a later day each time.
        /// </summary>
        public IReadOnlyList<Telling> AdvanceDay(int day)
        {
            if (day <= _lastSpreadDay)
                throw new ArgumentOutOfRangeException(nameof(day), day, "This day has already passed.");
            _lastSpreadDay = day;

            // Decide everything first, so that nobody acts on what they hear during the day.
            // The conversations then take place in random order, so that nobody always has the first word.
            var plans = new List<(PersonState Speaker, PersonState Listener, Speech Speech)>();
            foreach (PersonState speaker in _peopleInOrder)
            {
                int chance = speaker.Traits.Talkativeness * _settings.TalkChance; // out of 100 * 100
                foreach (Speech speech in SpeechesOf(speaker, day))
                {
                    foreach (PersonState listener in speaker.TalksTo)
                    {
                        if (IsWorthTelling(speaker, listener, speech.Claim!) && !NeedsExplaining(speaker, listener, speech, day)
                            && _random.Chance(chance, 100 * 100))
                            plans.Add((speaker, listener, speech));
                    }
                }
            }

            _random.Shuffle(plans);

            var tellings = new List<Telling>();
            foreach (var (speaker, listener, speech) in plans)
            {
                ClaimState claim = speech.Claim!;
                // The listener may have told them the same claim earlier today.
                if (!IsWorthTelling(speaker, listener, claim))
                    continue;
                if (speech.Denied != null)
                    Mention(speaker, listener, speech.Denied, day);
                Reaction reaction = Tell(speaker.Id, listener.Id, claim.Id, day);
                tellings.Add(new Telling(day, speaker.Id, listener.Id, claim.Id, speech.DeniedClaimId, speech.Motive, reaction));
            }
            return tellings.AsReadOnly();
        }

        /// <summary>
        /// The speaker says that the accusation exists but is wrong. The listener knows of it from now on;
        /// what they believe and whom they trust stays the same.
        /// </summary>
        private void Mention(PersonState speaker, PersonState listener, ClaimState accusation, int day)
        {
            BeliefState belief = listener.FindOrAdd(accusation);
            if (!belief.Hearings.Exists(hearing => hearing.FromId == speaker.Id && hearing.Denied))
                belief.Hearings.Add(new Hearing(speaker.Id, day, ignored: !Cares(listener, accusation), denied: true));
        }

        /// <summary>What the person has to say, one entry per claim, in the order they learned of the matter.</summary>
        private List<Speech> SpeechesOf(PersonState person, int day)
        {
            var speeches = new List<Speech>();
            foreach (BeliefState belief in person.Beliefs)
            {
                if (!HeardBefore(belief, day))
                    continue;
                Speech speech = DecideSpeech(person, belief, day);
                if (speech.Claim != null && !speeches.Exists(other => other.Claim == speech.Claim))
                    speeches.Add(speech);
            }
            return speeches;
        }

        /// <summary>Whether the person heard the claim before the given day, or at all if there is none.</summary>
        private static bool HeardBefore(BeliefState belief, int? day)
        {
            return belief.Hearings.Exists(hearing => day == null || hearing.Day < day);
        }

        /// <summary>
        /// Nobody repeats a claim to the same person, returns it to someone they heard it from
        /// or brings somebody praise about themselves as news.
        /// </summary>
        private static bool IsWorthTelling(PersonState speaker, PersonState listener, ClaimState claim)
        {
            return !WasTold(listener, speaker, claim) && !HeardFrom(speaker, listener, claim)
                && !(claim.About == listener && claim.Tone == Tone.Good);
        }

        /// <summary>
        /// Praise is an answer to an accusation. Someone who cannot say that the accusation is wrong, because they
        /// are undecided themselves, does not bring the answer to a person who never heard the accusation.
        /// </summary>
        private bool NeedsExplaining(PersonState speaker, PersonState listener, Speech speech, int day)
        {
            ClaimState claim = speech.Claim!;
            if (claim.About == null || claim.Tone != Tone.Good || speech.Denied != null)
                return false;
            List<BeliefState> accusations = speaker.FindRivals(claim).FindAll(rival =>
                rival.Claim.About == claim.About && rival.Claim.Tone == Tone.Bad
                && HeardBefore(rival, day) && !KeepsSecret(speaker, rival.Claim));
            return accusations.Count > 0
                && !accusations.Exists(accusation => listener.Find(accusation.Claim)?.IsKnown == true);
        }

        /// <summary>Whether the source told the person the claim as something that may be true.</summary>
        private static bool WasTold(PersonState person, PersonState source, ClaimState claim)
        {
            BeliefState? belief = person.Find(claim);
            return belief != null && belief.Hearings.Exists(hearing => hearing.FromId == source.Id && !hearing.Denied);
        }

        /// <summary>Whether the person knows the claim from the source, told or denied.</summary>
        private static bool HeardFrom(PersonState person, PersonState source, ClaimState claim)
        {
            BeliefState? belief = person.Find(claim);
            return belief != null && belief.Hearings.Exists(hearing => hearing.FromId == source.Id);
        }
    }
}
