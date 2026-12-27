using System;
using System.Collections.Generic;
using System.Linq;

namespace Lafebe
{
    // Puts what one person knows into words for a language model. Reads the state, never changes it.
    // The words themselves are in CharacterPhrases.cs.
    public sealed partial class KnowledgeWorld
    {
        /// <summary>Gives a person the name and description used in character texts.</summary>
        /// <param name="personId">The person.</param>
        /// <param name="name">The name everyone knows them by.</param>
        /// <param name="description">
        /// Who they are, in full sentences. Appears only in their own text, so it may contain what others do not know.
        /// </param>
        public void SetPersonText(string personId, string name, string description = "")
        {
            PersonState person = GetPerson(personId);
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("A name is required.", nameof(name));
            person.Name = name.Trim();
            person.Description = (description ?? "").Trim();
        }

        /// <summary>Gives a claim the full sentence used in character texts.</summary>
        public void SetClaimText(string claimId, string sentence)
        {
            ClaimState claim = GetClaim(claimId);
            if (string.IsNullOrWhiteSpace(sentence))
                throw new ArgumentException("A sentence is required.", nameof(sentence));
            claim.Sentence = sentence.Trim();
        }

        /// <summary>
        /// A text from which a language model can play the person. It contains only what this person knows and thinks,
        /// and no numbers or ids of the engine. Nothing changes and no model is called.
        /// </summary>
        /// <param name="personId">The person to describe.</param>
        /// <param name="phrases">The fixed words; English when omitted.</param>
        /// <exception cref="InvalidOperationException">
        /// A person or claim that has to appear in the text was not given one with SetPersonText or SetClaimText.
        /// </exception>
        public string DescribeCharacter(string personId, CharacterPhrases? phrases = null)
        {
            PersonState person = GetPerson(personId);
            phrases ??= new CharacterPhrases();

            List<BeliefState> known = person.Beliefs.Where(belief => belief.IsKnown).ToList();
            var blocks = new List<string> { DescribeSelf(person, phrases) };
            AddList(blocks, phrases.PeopleTitle, PeopleInMindOf(person, known).ConvertAll(
                other => DescribeAttitude(person, other, phrases)));
            AddList(blocks, phrases.KnowledgeTitle, known.ConvertAll(
                belief => DescribeBelief(person, belief, phrases)));
            blocks.Add(phrases.OnlyKnowsThis);
            return string.Join("\n\n", blocks);
        }

        /// <summary>
        /// A text from which a language model can speak for the person without being told what they hide. It
        /// contains only what this person would say openly, the same as the answers of <see cref="WhatWouldSay"/>. A secret they keep is left out, and so is whatever they are
        /// silent about; a lie stands there like the truth. It does not mention that something is missing or
        /// untrue, and says nothing about their honesty, what they think of others or who told them what. Nothing changes
        /// and no model is called.
        /// </summary>
        /// <remarks>
        /// The text can still change when the person learns a secret: if other claims contradict the secret, or if
        /// it makes them think worse of somebody, they may speak differently about other claims. Whoever compares the texts of two days
        /// can notice that something happened.
        /// </remarks>
        /// <param name="personId">The person to describe.</param>
        /// <param name="publicDescription">
        /// Who they are, as anybody may know it. The description from SetPersonText is not used, because it may contain
        /// secrets.
        /// </param>
        /// <param name="phrases">The fixed words; English when omitted.</param>
        /// <exception cref="InvalidOperationException">
        /// A person or claim that has to appear in the text was not given one with SetPersonText or SetClaimText.
        /// </exception>
        public string DescribeOpenly(string personId, string publicDescription = "", CharacterPhrases? phrases = null)
        {
            PersonState person = GetPerson(personId);
            phrases ??= new CharacterPhrases();

            string self = phrases.Introduction(NameOf(person), (publicDescription ?? "").Trim());
            List<string> remarkable = RemarkableTraits(person.Traits, phrases, withHonesty: false);
            if (remarkable.Count > 0)
                self += "\n" + phrases.Personality(remarkable);
            if (person.TalksTo.Count > 0)
                self += "\n" + phrases.TalksTo(person.TalksTo.Select(NameOf).ToList());

            var blocks = new List<string> { self };
            AddList(blocks, phrases.KnowledgeTitle, WhatTheySayOpenly(person, phrases));
            blocks.Add(phrases.OnlyKnowsThis);
            return string.Join("\n\n", blocks);
        }

        /// <summary>Every claim that would come out of their mouth, each once, with the accusations they deny along with it.</summary>
        private List<string> WhatTheySayOpenly(PersonState person, CharacterPhrases phrases)
        {
            var said = new List<ClaimState>();
            var unsure = new HashSet<ClaimState>();
            var impossible = new HashSet<ClaimState>();
            var denied = new Dictionary<ClaimState, List<ClaimState>>();
            foreach (BeliefState belief in person.Beliefs)
            {
                Speech speech = WhatWouldSay(person.Id, belief.Claim.Id);
                if (speech.Claim == null)
                    continue;
                if (!said.Contains(speech.Claim))
                {
                    said.Add(speech.Claim);
                    denied.Add(speech.Claim, new List<ClaimState>());
                }
                // Only somebody who does not lie can be unsure of what they say.
                BeliefState spoken = person.Find(speech.Claim)!;
                if (FindsImpossible(person, spoken))
                    impossible.Add(speech.Claim);
                else if (StanceOf(person, spoken) == Stance.Undecided)
                    unsure.Add(speech.Claim);
                if (speech.Denied != null && !denied[speech.Claim].Contains(speech.Denied))
                    denied[speech.Claim].Add(speech.Denied);
            }

            return said.ConvertAll(claim =>
            {
                var sentences = new List<string>
                {
                    impossible.Contains(claim) ? phrases.SaysItIsImpossible
                        : phrases.SaysIt(unsure.Contains(claim) ? Stance.Undecided : Stance.Believes)
                };
                sentences.AddRange(denied[claim].Select(accusation => phrases.DeniesToo(SentenceOf(accusation))));
                return phrases.Claim(SentenceOf(claim)) + "\n  " + string.Join(" ", sentences);
            });
        }

        private static void AddList(List<string> blocks, string title, List<string> items)
        {
            if (items.Count > 0)
                blocks.Add(title + "\n- " + string.Join("\n- ", items));
        }

        private static string DescribeSelf(PersonState person, CharacterPhrases phrases)
        {
            List<string> remarkable = RemarkableTraits(person.Traits, phrases, withHonesty: true);
            string introduction = phrases.Introduction(NameOf(person), person.Description);
            return remarkable.Count == 0 ? introduction : introduction + "\n" + phrases.Personality(remarkable);
        }

        private static List<string> RemarkableTraits(Traits traits, CharacterPhrases phrases, bool withHonesty)
        {
            var remarkable = new List<string>();
            void Add(TraitKind trait, int value)
            {
                Degree degree = DegreeOf(value);
                if (degree != Degree.Middle)
                    remarkable.Add(phrases.Trait(trait, degree));
            }
            Add(TraitKind.Skepticism, traits.Skepticism);
            Add(TraitKind.Stubbornness, traits.Stubbornness);
            Add(TraitKind.Anger, traits.Anger);
            Add(TraitKind.Talkativeness, traits.Talkativeness);
            Add(TraitKind.Pride, traits.Pride);
            if (withHonesty)
                Add(TraitKind.Honesty, traits.Honesty);
            return remarkable;
        }

        /// <summary>
        /// Those the person talks to, heard something from, or knows something about.
        /// </summary>
        private List<PersonState> PeopleInMindOf(PersonState person, List<BeliefState> known)
        {
            var people = new List<PersonState>(person.TalksTo);
            foreach (BeliefState belief in known)
            {
                people.AddRange(TellersOf(belief, denied: false));
                people.AddRange(TellersOf(belief, denied: true));
                if (belief.Claim.About != null)
                    people.Add(belief.Claim.About);
            }

            var distinct = new List<PersonState>();
            foreach (PersonState other in people)
            {
                if (other != person && !distinct.Contains(other))
                    distinct.Add(other);
            }
            return distinct;
        }

        private string DescribeAttitude(PersonState person, PersonState other, CharacterPhrases phrases)
        {
            return phrases.Attitude(
                NameOf(other), DegreeOf(AffectionOf(person, other)), DegreeOf(TrustOf(person, other)));
        }

        private string DescribeBelief(PersonState person, BeliefState belief, CharacterPhrases phrases)
        {
            Stance stance = StanceOf(person, belief);
            List<PersonState> tellers = TellersOf(belief, denied: false);
            List<PersonState> deniers = TellersOf(belief, denied: true);
            var sentences = new List<string>();

            if (tellers.Count > 0)
                sentences.Add(phrases.ToldBy(tellers.ConvertAll(NameOf)));
            if (deniers.Count > 0)
                sentences.Add(phrases.DeniedBy(deniers.ConvertAll(NameOf)));
            if (sentences.Count == 0)
                sentences.Add(phrases.NobodyToldThis);
            if (belief.SawProof)
                sentences.Add(phrases.SawProof);
            sentences.Add(FindsImpossible(person, belief)
                ? phrases.FindsItImpossible
                : phrases.Opinion(stance, Cares(person, belief.Claim), belief.SawProof));

            List<PersonState> liars = tellers.FindAll(teller => ThinksTheyLied(person, belief, teller));
            if (liars.Count > 0)
                sentences.Add(phrases.ConcludedTheyLied(liars.ConvertAll(NameOf)));

            PersonState? owner = belief.Claim.SecretOf;
            if (owner == person)
                sentences.Add(phrases.OwnSecret);
            else if (owner != null && WasToldInSecret(person, belief.Claim))
                sentences.Add(phrases.ToldInSecret(NameOf(owner)));

            string? speech = DescribeSpeech(person, belief, stance, phrases);
            if (speech != null)
                sentences.Add(speech);
            return phrases.Claim(SentenceOf(belief.Claim)) + "\n  " + string.Join(" ", sentences);
        }

        /// <summary>
        /// The same answer as WhatWouldSay. A silent person avoids the subject, unless the only reason for the silence
        /// is that nobody talked to them about it yet and they have nothing to hide; then there is nothing to add (null).
        /// </summary>
        private string? DescribeSpeech(PersonState person, BeliefState belief, Stance stance, CharacterPhrases phrases)
        {
            Speech speech = WhatWouldSay(person.Id, belief.Claim.Id);
            if (speech.Claim == null)
            {
                bool hides = SpeaksBadlyOf(belief.Claim, person)
                    || KeepsSecret(person, belief.Claim)
                    || LiesOf(person, day: null).Exists(lie => Contradicts(lie, belief.Claim));
                return belief.Hearings.Count > 0 || hides ? phrases.AvoidsIt : null;
            }

            string sentence = SentenceOf(speech.Claim);
            switch (speech.Kind)
            {
                case SpeechKind.Lie:
                    return phrases.Lies(sentence, speech.Motive, NameOf(speech.Claim.About!));
                case SpeechKind.CounterClaim:
                    return phrases.SaysOpposite(sentence);
                default:
                    string says = FindsImpossible(person, belief) ? phrases.SaysItIsImpossible : phrases.SaysIt(stance);
                    return speech.Denied == null ? says : says + " " + phrases.DeniesToo(SentenceOf(speech.Denied));
            }
        }

        /// <summary>
        /// Either the game revealed the lie, or it is the person's own conclusion, which holds only as long as
        /// they believe that the teller is the guilty one.
        /// </summary>
        private bool ThinksTheyLied(PersonState person, BeliefState belief, PersonState teller)
        {
            if (belief.ExposedLiars.Contains(teller))
                return true;
            return belief.BlameByTeller.TryGetValue(teller.Id, out TellerBlame? blame) && blame.Lied
                && person.FindRivals(belief.Claim).Exists(
                    truth => IsBelieved(truth) && SpeaksBadlyOf(truth.Claim, teller));
        }

        /// <summary>Who told the claim, or only mentioned it to deny it, each once.</summary>
        private List<PersonState> TellersOf(BeliefState belief, bool denied)
        {
            var tellers = new List<PersonState>();
            foreach (Hearing hearing in belief.Hearings)
            {
                PersonState teller = GetPerson(hearing.FromId);
                if (hearing.Denied == denied && !tellers.Contains(teller))
                    tellers.Add(teller);
            }
            return tellers;
        }

        private static Degree DegreeOf(int value)
        {
            if (value < 20) return Degree.VeryLow;
            if (value < 40) return Degree.Low;
            if (value < 60) return Degree.Middle;
            if (value < 80) return Degree.High;
            return Degree.VeryHigh;
        }

        // The ids are for the developer who reads the error; they never get into a text.
        private static string NameOf(PersonState person)
        {
            return person.Name ?? throw new InvalidOperationException(
                $"Person '{person.Id}' has no name. Call SetPersonText first.");
        }

        private static string SentenceOf(ClaimState claim)
        {
            return claim.Sentence ?? throw new InvalidOperationException(
                $"Claim '{claim.Id}' has no sentence. Call SetClaimText first.");
        }
    }
}
