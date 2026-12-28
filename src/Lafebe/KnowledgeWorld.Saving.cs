using System;
using System.Collections.Generic;

namespace Lafebe
{
    // Turns the whole state into a text and back. How a record looks is in SaveText.cs.
    // Save and Load have to name the same values in the same order. A new field of the state belongs into both;
    // if the form changes, raise the version.
    public sealed partial class KnowledgeWorld
    {
        private const string SaveHeader = "knowledge-world";
        private const int SaveVersion = 3;

        /// <summary>The form that added the setting. Texts in an older form do not name it.</summary>
        private static int FormOf(string setting)
        {
            switch (setting)
            {
                case nameof(EngineSettings.RejectAt):
                    return 2;
                case nameof(EngineSettings.EagernessDays):
                case nameof(EngineSettings.EagernessDropPerTeller):
                    return 3;
                default:
                    return 1;
            }
        }

        internal static readonly (string Name, Func<EngineSettings, int> Get, Action<EngineSettings, int> Set)[] SavedSettings =
        {
            (nameof(EngineSettings.FullImpact), s => s.FullImpact, (s, value) => s.FullImpact = value),
            (nameof(EngineSettings.SkepticismEffect), s => s.SkepticismEffect, (s, value) => s.SkepticismEffect = value),
            (nameof(EngineSettings.AffectionEffect), s => s.AffectionEffect, (s, value) => s.AffectionEffect = value),
            (nameof(EngineSettings.StubbornnessEffect), s => s.StubbornnessEffect, (s, value) => s.StubbornnessEffect = value),
            (nameof(EngineSettings.MaxWearPerHearing), s => s.MaxWearPerHearing, (s, value) => s.MaxWearPerHearing = value),
            (nameof(EngineSettings.BelieveAt), s => s.BelieveAt, (s, value) => s.BelieveAt = value),
            (nameof(EngineSettings.CareAt), s => s.CareAt, (s, value) => s.CareAt = value),
            (nameof(EngineSettings.RefuseProofAt), s => s.RefuseProofAt, (s, value) => s.RefuseProofAt = value),
            (nameof(EngineSettings.CalmIntensity), s => s.CalmIntensity, (s, value) => s.CalmIntensity = value),
            (nameof(EngineSettings.DefendAtAffection), s => s.DefendAtAffection, (s, value) => s.DefendAtAffection = value),
            (nameof(EngineSettings.DefendAtHonesty), s => s.DefendAtHonesty, (s, value) => s.DefendAtHonesty = value),
            (nameof(EngineSettings.LieBelowHonesty), s => s.LieBelowHonesty, (s, value) => s.LieBelowHonesty = value),
            (nameof(EngineSettings.LieAtPride), s => s.LieAtPride, (s, value) => s.LieAtPride = value),
            (nameof(EngineSettings.LieAtAffection), s => s.LieAtAffection, (s, value) => s.LieAtAffection = value),
            (nameof(EngineSettings.TellSecretsAtTalkativeness), s => s.TellSecretsAtTalkativeness, (s, value) => s.TellSecretsAtTalkativeness = value),
            (nameof(EngineSettings.TalkChance), s => s.TalkChance, (s, value) => s.TalkChance = value),
            (nameof(EngineSettings.RelationshipDrop), s => s.RelationshipDrop, (s, value) => s.RelationshipDrop = value),
            (nameof(EngineSettings.RelationshipRecovery), s => s.RelationshipRecovery, (s, value) => s.RelationshipRecovery = value),
            (nameof(EngineSettings.MistakenTrustDrop), s => s.MistakenTrustDrop, (s, value) => s.MistakenTrustDrop = value),
            (nameof(EngineSettings.LiarTrustDrop), s => s.LiarTrustDrop, (s, value) => s.LiarTrustDrop = value),
            (nameof(EngineSettings.DefaultTrust), s => s.DefaultTrust, (s, value) => s.DefaultTrust = value),
            (nameof(EngineSettings.DefaultAffection), s => s.DefaultAffection, (s, value) => s.DefaultAffection = value),
            (nameof(EngineSettings.DefaultSelfAffection), s => s.DefaultSelfAffection, (s, value) => s.DefaultSelfAffection = value),
            (nameof(EngineSettings.DefaultImportance), s => s.DefaultImportance, (s, value) => s.DefaultImportance = value),
            (nameof(EngineSettings.RejectAt), s => s.RejectAt, (s, value) => s.RejectAt = value),
            (nameof(EngineSettings.EagernessDays), s => s.EagernessDays, (s, value) => s.EagernessDays = value),
            (nameof(EngineSettings.EagernessDropPerTeller), s => s.EagernessDropPerTeller, (s, value) => s.EagernessDropPerTeller = value),
        };

        /// <summary>
        /// The whole world as a text: people, claims, beliefs, settings and the place in the random numbers.
        /// The same state gives the same text on every machine. Nothing changes and nothing is written to disk.
        /// The text can be read by anyone and contains every secret.
        /// </summary>
        public string Save()
        {
            var writer = new SaveWriter();
            writer.Record(SaveHeader).Number(SaveVersion).EndRecord();
            writer.Record("day").OptionalNumber(_lastSpreadDay).EndRecord();
            writer.Record("random").Number(_random.State).EndRecord();
            foreach (var setting in SavedSettings)
                writer.Record("setting").Word(setting.Name).Number(setting.Get(_settings)).EndRecord();

            foreach (PersonState person in _peopleInOrder)
            {
                Traits traits = person.Traits;
                writer.Record("person").Text(person.Id)
                    .Number(traits.Skepticism).Number(traits.Stubbornness).Number(traits.Anger)
                    .Number(traits.Talkativeness).Number(traits.Pride).Number(traits.Honesty)
                    .OptionalText(person.Name).Text(person.Description).EndRecord();
            }

            // The order in which claims were added has no effect, so it does not show.
            List<ClaimState> claims = InOrder(_claims).ConvertAll(entry => entry.Value);
            foreach (ClaimState claim in claims)
            {
                writer.Record("claim").Text(claim.Id).Text(claim.TopicId)
                    .OptionalText(claim.About?.Id).Word(claim.Tone == Tone.Good ? "good" : "bad")
                    .Number(claim.Exaggeration).Number(claim.Believability)
                    .OptionalText(claim.SecretOf?.Id).OptionalText(claim.Sentence).EndRecord();
            }
            foreach (ClaimState claim in claims)
            {
                List<string> rivals = claim.Rivals.ConvertAll(rival => rival.Id);
                rivals.Sort(StringComparer.Ordinal);
                foreach (string rival in rivals)
                {
                    if (string.CompareOrdinal(claim.Id, rival) < 0)
                        writer.Record("contradiction").Text(claim.Id).Text(rival).EndRecord();
                }
            }

            foreach (PersonState person in _peopleInOrder)
            {
                // Each side has its own order of the people they talk to, and it decides who gets which random number.
                foreach (PersonState other in person.TalksTo)
                    writer.Record("talks").Text(person.Id).Text(other.Id).EndRecord();
            }
            SaveNumbers(writer, "trust", person => person.TrustByPerson);
            SaveNumbers(writer, "affection", person => person.AffectionByPerson);
            SaveNumbers(writer, "importance", person => person.ImportanceByTopic);

            foreach (PersonState person in _peopleInOrder)
            {
                foreach (BeliefState belief in person.Beliefs)
                    SaveBelief(writer, person, belief);
            }
            writer.Record("end").EndRecord();
            return writer.ToString();
        }

        private void SaveNumbers(SaveWriter writer, string keyword, Func<PersonState, Dictionary<string, int>> numbers)
        {
            foreach (PersonState person in _peopleInOrder)
            {
                foreach (var entry in InOrder(numbers(person)))
                    writer.Record(keyword).Text(person.Id).Text(entry.Key).Number(entry.Value).EndRecord();
            }
        }

        private static void SaveBelief(SaveWriter writer, PersonState person, BeliefState belief)
        {
            writer.Record("belief").Text(person.Id).Text(belief.Claim.Id).Number(belief.Strength)
                .Word(belief.SawProof ? "proof" : "no-proof").Word(belief.WasHeldOrSeen ? "held" : "never-held")
                .OptionalNumber(belief.ConvincedOnDay).EndRecord();
            foreach (Hearing hearing in belief.Hearings)
            {
                writer.Record("heard").Text(hearing.FromId).Number(hearing.Day)
                    .Word(hearing.Denied ? "denied" : "told").Word(hearing.Ignored ? "ignored" : "noticed").EndRecord();
            }
            if (belief.HearingsBefore > 0)
                writer.Record("anew").Number(belief.HearingsBefore).EndRecord();
            if (belief.Loss != null)
                writer.Record("loss").Number(belief.Loss.Affection).Number(belief.Loss.Trust).EndRecord();
            foreach (var blame in InOrder(belief.BlameByTeller))
                writer.Record("blame").Text(blame.Key).Number(blame.Value.Lost).Word(blame.Value.Lied ? "lie" : "mistake").EndRecord();
            foreach (PersonState liar in belief.ExposedLiars)
                writer.Record("exposed").Text(liar.Id).EndRecord();
        }

        /// <summary>The entries sorted by key, because the order of a dictionary is not reliable.</summary>
        private static List<KeyValuePair<string, T>> InOrder<T>(Dictionary<string, T> entries)
        {
            var sorted = new List<KeyValuePair<string, T>>(entries);
            sorted.Sort((one, other) => string.CompareOrdinal(one.Key, other.Key));
            return sorted;
        }

        /// <summary>
        /// A new world from a text that <see cref="Save"/> made. It goes on exactly as the saved one would have,
        /// with the same settings. Texts from older versions are read too; what those versions did not have
        /// gets its default, except that claims do not get old in such a world (<see cref="EngineSettings.EagernessDays"/> is 0).
        /// </summary>
        /// <exception cref="FormatException">
        /// The text is damaged, incomplete or from a newer version. The message names the line.
        /// </exception>
        public static KnowledgeWorld Load(string saved)
        {
            var reader = new SaveReader(saved ?? throw new ArgumentNullException(nameof(saved)));

            if (!reader.TryRecord(SaveHeader))
                throw reader.Error("this is not a saved world.");
            int version = reader.Number(1, int.MaxValue);
            if (version > SaveVersion)
                throw reader.Error($"it was saved by a newer version of the engine (form {version}, this one reads up to {SaveVersion}).");
            reader.EndRecord();

            reader.Record("day");
            int? lastSpreadDay = reader.OptionalDay();
            reader.EndRecord();
            reader.Record("random");
            SeededRandom random = SeededRandom.Resume(reader.LongNumber());
            reader.EndRecord();
            // Before form 3 claims did not get old. A game that was saved then goes on as it began.
            var settings = version < 3
                ? new EngineSettings { EagernessDays = 0, EagernessDropPerTeller = 0 }
                : new EngineSettings();
            foreach (var setting in SavedSettings)
            {
                if (version < FormOf(setting.Name))
                    continue;
                reader.Record("setting");
                reader.Word(setting.Name);
                setting.Set(settings, reader.Percent());
                reader.EndRecord();
            }

            var world = new KnowledgeWorld(settings, random) { _lastSpreadDay = lastSpreadDay };
            world.LoadPeople(reader);
            world.LoadClaims(reader);
            world.LoadTalks(reader);
            world.LoadNumbers(reader, "trust", person => person.TrustByPerson, ofPeople: true);
            world.LoadNumbers(reader, "affection", person => person.AffectionByPerson, ofPeople: true);
            world.LoadNumbers(reader, "importance", person => person.ImportanceByTopic, ofPeople: false);
            world.LoadBeliefs(reader);

            reader.Record("end");
            // The game may have trimmed the text.
            if (!reader.AtEnd)
                reader.EndRecord();
            if (!reader.AtEnd)
                throw reader.Error("something follows the end.");
            return world;
        }

        private void LoadPeople(SaveReader reader)
        {
            while (reader.TryRecord("person"))
            {
                string id = reader.Text();
                if (_people.ContainsKey(id))
                    throw Repeated(reader, "person", id);
                var traits = new Traits
                {
                    Skepticism = reader.Percent(),
                    Stubbornness = reader.Percent(),
                    Anger = reader.Percent(),
                    Talkativeness = reader.Percent(),
                    Pride = reader.Percent(),
                    Honesty = reader.Percent()
                };
                var person = new PersonState(id, traits)
                {
                    Name = LoadSentence(reader),
                    Description = reader.Text()
                };
                reader.EndRecord();
                _people.Add(id, person);
                _peopleInOrder.Add(person);
            }
        }

        private void LoadClaims(SaveReader reader)
        {
            while (reader.TryRecord("claim"))
            {
                string id = reader.Text();
                if (_claims.ContainsKey(id))
                    throw Repeated(reader, "claim", id);
                string topicId = reader.Text();
                PersonState? about = LoadOptionalPerson(reader);
                Tone tone = reader.Either("good", "bad") ? Tone.Good : Tone.Bad;
                if (about == null && tone == Tone.Bad)
                    throw reader.Error("a claim about nobody cannot be bad.");
                var claim = new ClaimState(id, topicId, about, tone, reader.Percent(), reader.Percent())
                {
                    SecretOf = LoadOptionalPerson(reader),
                    Sentence = LoadSentence(reader)
                };
                reader.EndRecord();
                _claims.Add(id, claim);
            }

            var pairs = new HashSet<(ClaimState, ClaimState)>();
            while (reader.TryRecord("contradiction"))
            {
                ClaimState claim = LoadClaim(reader);
                ClaimState other = LoadClaim(reader);
                if (claim == other)
                    throw reader.Error("a claim cannot contradict itself.");
                if (pairs.Contains((other, claim)) || !pairs.Add((claim, other)))
                    throw Repeated(reader, "contradiction of", claim.Id);
                reader.EndRecord();
                claim.Rivals.Add(other);
                other.Rivals.Add(claim);
            }
        }

        private void LoadTalks(SaveReader reader)
        {
            var pairs = new HashSet<(PersonState, PersonState)>();
            while (reader.TryRecord("talks"))
            {
                PersonState person = LoadPerson(reader);
                PersonState other = LoadPerson(reader);
                if (person == other)
                    throw reader.Error("a person cannot talk to themselves.");
                if (!pairs.Add((person, other)))
                    throw Repeated(reader, "listener", other.Id);
                reader.EndRecord();
                person.TalksTo.Add(other);
            }
            foreach (var (person, other) in pairs)
            {
                if (!pairs.Contains((other, person)))
                    throw reader.Error("two people talk to each other in one direction only.");
            }
        }

        private void LoadNumbers(
            SaveReader reader, string keyword, Func<PersonState, Dictionary<string, int>> numbers, bool ofPeople)
        {
            while (reader.TryRecord(keyword))
            {
                PersonState person = LoadPerson(reader);
                string key = ofPeople ? LoadPerson(reader).Id : reader.Text();
                if (!numbers(person).TryAdd(key, reader.Percent()))
                    throw Repeated(reader, keyword + " for", key);
                reader.EndRecord();
            }
        }

        private void LoadBeliefs(SaveReader reader)
        {
            var known = new HashSet<(PersonState, ClaimState)>();
            while (reader.TryRecord("belief"))
            {
                PersonState person = LoadPerson(reader);
                ClaimState claim = LoadClaim(reader);
                if (!known.Add((person, claim)))
                    throw Repeated(reader, "belief in", claim.Id);
                var belief = new BeliefState(claim)
                {
                    Strength = reader.Percent(),
                    SawProof = reader.Either("proof", "no-proof")
                };
                bool wasHeldOrSeen = reader.Either("held", "never-held");
                if (belief.WasHeldOrSeen && !wasHeldOrSeen)
                    throw reader.Error("a belief is held and was never held.");
                belief.WasHeldOrSeen = wasHeldOrSeen;
                belief.ConvincedOnDay = reader.OptionalDay();
                reader.EndRecord();
                LoadBeliefDetails(reader, person, belief);
                person.Add(belief);
            }
        }

        private void LoadBeliefDetails(SaveReader reader, PersonState person, BeliefState belief)
        {
            while (reader.TryRecord("heard"))
            {
                PersonState teller = LoadPerson(reader);
                if (teller == person)
                    throw reader.Error("a person cannot hear something from themselves.");
                int day = reader.Day();
                bool denied = reader.Either("denied", "told");
                bool ignored = reader.Either("ignored", "noticed");
                // Only a claim that was ignored before can be heard again from the same person, and only if it is noticed now.
                if (belief.Hearings.Exists(earlier => earlier.FromId == teller.Id && earlier.Denied == denied
                    && (denied || !earlier.Ignored || ignored)))
                    throw Repeated(reader, "hearing from", teller.Id);
                reader.EndRecord();
                belief.Hearings.Add(new Hearing(teller.Id, day, ignored, denied));
                if (!denied)
                    teller.Told.Add(belief.Claim);
            }
            if (reader.TryRecord("anew"))
            {
                belief.HearingsBefore = reader.Number(1, belief.Hearings.Count);
                reader.EndRecord();
            }
            if (reader.TryRecord("loss"))
            {
                belief.Loss = new RelationshipLoss(
                    reader.Number(0, RelationshipLoss.Limit), reader.Number(0, RelationshipLoss.Limit));
                reader.EndRecord();
            }
            while (reader.TryRecord("blame"))
            {
                PersonState teller = LoadPerson(reader);
                if (!belief.BlameByTeller.TryAdd(teller.Id, new TellerBlame(reader.Percent(), reader.Either("lie", "mistake"))))
                    throw Repeated(reader, "blame of", teller.Id);
                reader.EndRecord();
            }
            var exposed = new HashSet<PersonState>();
            while (reader.TryRecord("exposed"))
            {
                PersonState liar = LoadPerson(reader);
                if (!exposed.Add(liar))
                    throw Repeated(reader, "exposed liar", liar.Id);
                reader.EndRecord();
                belief.ExposedLiars.Add(liar);
            }
        }

        private PersonState LoadPerson(SaveReader reader) => FindPerson(reader, reader.Text());

        private PersonState? LoadOptionalPerson(SaveReader reader)
        {
            string? id = reader.OptionalText();
            return id == null ? null : FindPerson(reader, id);
        }

        private PersonState FindPerson(SaveReader reader, string id)
        {
            return _people.TryGetValue(id, out PersonState? person)
                ? person
                : throw reader.Error($"unknown person {SaveReader.Shorten(id)}.");
        }

        private ClaimState LoadClaim(SaveReader reader)
        {
            string id = reader.Text();
            return _claims.TryGetValue(id, out ClaimState? claim)
                ? claim
                : throw reader.Error($"unknown claim {SaveReader.Shorten(id)}.");
        }

        /// <summary>A name or sentence for character texts: missing or not empty.</summary>
        private static string? LoadSentence(SaveReader reader)
        {
            string? text = reader.OptionalText();
            return text != "" ? text : throw reader.Error("a name or sentence is empty.");
        }

        private static FormatException Repeated(SaveReader reader, string what, string id)
        {
            return reader.Error($"repeated {what} {SaveReader.Shorten(id)}.");
        }
    }
}
