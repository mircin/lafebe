using System;
using System.Collections.Generic;
using System.Linq;

namespace Lafebe.Village
{
    /// <summary>
    /// The people of the village and their ties. The numbers are those of docs/dev/Koy.md; a test keeps the two equal.
    /// Only <see cref="SetTraits"/> and <see cref="SetRelationships"/> change them.
    /// </summary>
    public static class VillageData
    {
        /// <summary>The baker.</summary>
        public const string Halil = "halil";

        /// <summary>Halil's sibling.</summary>
        public const string Zeynep = "zeynep";

        /// <summary>The miller.</summary>
        public const string Rustem = "rustem";

        /// <summary>The gossip.</summary>
        public const string Nazli = "nazli";

        /// <summary>The headman.</summary>
        public const string Cemal = "cemal";

        /// <summary>The night watchman, who is the thief.</summary>
        public const string Duran = "duran";

        /// <summary>The innkeeper.</summary>
        public const string Asiye = "asiye";

        /// <summary>The blacksmith.</summary>
        public const string Idris = "idris";

        /// <summary>The shepherd.</summary>
        public const string Veli = "veli";

        /// <summary>The midwife.</summary>
        public const string Hatice = "hatice";

        /// <summary>The player, who comes from outside and is not one of the <see cref="People"/>.</summary>
        public const string Player = "player";

        /// <summary>What the villagers call the player in their character texts.</summary>
        public const string PlayerName = "the stranger";

        // The descriptions leave out what can change during a story (whom they trust) and what they may not know yet
        // (that Halil is being accused).
        /// <summary>Everyone who lives in the village.</summary>
        public static IReadOnlyList<Villager> People { get; private set; } = Array.AsReadOnly(new[]
        {
            new Villager(Halil, "Halil", "You are the village baker.",
                skepticism: 40, stubbornness: 40, anger: 35, talkativeness: 30, pride: 45, honesty: 75,
                beliefInHalil: null, affectionForHalil: null, theftImportance: 100, innImportance: 50),
            new Villager(Zeynep, "Zeynep", "You are the sibling of Halil, the baker.",
                skepticism: 60, stubbornness: 80, anger: 85, talkativeness: 50, pride: 60, honesty: 65,
                beliefInHalil: 95, affectionForHalil: 100, theftImportance: 95, innImportance: 50),
            new Villager(Rustem, "Rustem", "You are the village miller. Halil, the baker, owes you money, and you resent it.",
                skepticism: 25, stubbornness: 65, anger: 60, talkativeness: 70, pride: 90, honesty: 30,
                beliefInHalil: 20, affectionForHalil: 10, theftImportance: 75, innImportance: 50),
            new Villager(Nazli, "Nazli", "You are the gossip of the village.",
                skepticism: 20, stubbornness: 20, anger: 30, talkativeness: 95, pride: 40, honesty: 30,
                beliefInHalil: 45, affectionForHalil: 45, theftImportance: 60, innImportance: 60),
            new Villager(Cemal, "Cemal", "You are the headman of the village. You want proof before you believe something.",
                skepticism: 85, stubbornness: 50, anger: 25, talkativeness: 20, pride: 65, honesty: 85,
                beliefInHalil: 55, affectionForHalil: 25, theftImportance: 70, innImportance: 50),
            new Villager(Duran, "Duran",
                "You are the night watchman of the village. You are the one who steals the bread from the village storehouse. "
                + "You are angry with Halil, the baker, who caught you sleeping on duty and told the headman.",
                skepticism: 50, stubbornness: 50, anger: 40, talkativeness: 35, pride: 50, honesty: 15,
                beliefInHalil: null, affectionForHalil: 10, theftImportance: 90, innImportance: 50,
                publicDescription: "You are the night watchman of the village. "
                + "You are angry with Halil, the baker, who caught you sleeping on duty and told the headman."),
            new Villager(Asiye, "Asiye",
                "You are the innkeeper and talk to everyone. You are angry with Halil, the baker, who sold stale bread to the inn.",
                skepticism: 45, stubbornness: 35, anger: 30, talkativeness: 75, pride: 35, honesty: 55,
                beliefInHalil: 30, affectionForHalil: 25, theftImportance: 65, innImportance: 100),
            new Villager(Idris, "Idris", "You are the blacksmith of the village and an old friend of Halil, the baker.",
                skepticism: 65, stubbornness: 70, anger: 55, talkativeness: 25, pride: 50, honesty: 80,
                beliefInHalil: 80, affectionForHalil: 85, theftImportance: 70, innImportance: 40),
            new Villager(Veli, "Veli", "You are a shepherd and do not care much about village affairs.",
                skepticism: 50, stubbornness: 30, anger: 10, talkativeness: 15, pride: 15, honesty: 60,
                beliefInHalil: 50, affectionForHalil: 50, theftImportance: 10, innImportance: 10),
            new Villager(Hatice, "Hatice", "You are the old midwife of the village, and people rely on your word.",
                skepticism: 70, stubbornness: 45, anger: 15, talkativeness: 40, pride: 20, honesty: 90,
                beliefInHalil: 65, affectionForHalil: 65, theftImportance: 50, innImportance: 70)
        });

        /// <summary>
        /// Gives villagers other traits, for the whole program. Call it before anything else uses the village: a story that
        /// has begun and sentences that were handed out keep to the old ones.
        /// </summary>
        /// <param name="traits">The new traits by id. Who is not in there stays as they are.</param>
        public static void SetTraits(IReadOnlyDictionary<string, Traits> traits) =>
            People = Array.AsReadOnly(People.Select(person => traits.TryGetValue(person.Id, out Traits? own) ? person.With(own) : person).ToArray());

        /// <summary>Everyone who talks to each other; the others do not.</summary>
        public static IReadOnlyList<VillageTie> Ties { get; private set; } = Array.AsReadOnly(new[]
        {
            new VillageTie(Nazli, Rustem, 60, 90),
            new VillageTie(Nazli, Asiye, 65, 50),
            new VillageTie(Nazli, Zeynep, 50, 20),
            new VillageTie(Nazli, Hatice, 80, 35),
            new VillageTie(Rustem, Halil, 15, 35),
            new VillageTie(Rustem, Asiye, 55, 55),
            new VillageTie(Rustem, Duran, 60, 55),
            new VillageTie(Halil, Zeynep, 95, 95),
            new VillageTie(Halil, Idris, 80, 85),
            new VillageTie(Zeynep, Idris, 70, 70),
            new VillageTie(Zeynep, Hatice, 80, 70),
            new VillageTie(Asiye, Cemal, 65, 50),
            new VillageTie(Asiye, Veli, 60, 60),
            new VillageTie(Asiye, Duran, 50, 50),
            new VillageTie(Asiye, Idris, 60, 55),
            new VillageTie(Cemal, Hatice, 85, 75),
            new VillageTie(Cemal, Idris, 65, 65),
            new VillageTie(Veli, Hatice, 75, 65)
        });

        /// <summary>What people feel for others besides what the <see cref="Ties"/> and their affection for Halil say.</summary>
        public static IReadOnlyList<VillageFeeling> Feelings { get; private set; } = Array.Empty<VillageFeeling>();

        /// <summary>
        /// Gives the village other relationships, all of them at once and for the whole program. Whatever is left out is 50.
        /// Call it before a story begins.
        /// </summary>
        /// <param name="talks">Who talks to whom, by id.</param>
        /// <param name="feelings">What people feel for each other, every direction at most once.</param>
        /// <param name="importance">How much <see cref="BreadStory.Topic"/> and <see cref="SecretStory.Topic"/> matter to people.</param>
        public static void SetRelationships(IReadOnlyList<(string FirstId, string SecondId)> talks, IReadOnlyList<VillageFeeling> feelings,
            IReadOnlyDictionary<(string PersonId, string Topic), int> importance)
        {
            VillageFeeling? Feeling(string from, string to) => feelings.FirstOrDefault(one => one.FromId == from && one.ToId == to);
            int Trust(string from, string to) => Feeling(from, to)?.Trust ?? 50;
            int Importance(string person, string topic) => importance.TryGetValue((person, topic), out int value) ? value : 50;

            People = Array.AsReadOnly(People.Select(person => person.With(Feeling(person.Id, Halil)?.Affection,
                Importance(person.Id, BreadStory.Topic), Importance(person.Id, SecretStory.Topic))).ToArray());
            Ties = Array.AsReadOnly(talks.Select(talk => new VillageTie(talk.FirstId, talk.SecondId,
                Trust(talk.FirstId, talk.SecondId), Trust(talk.SecondId, talk.FirstId))).ToArray());
            Feelings = feelings.ToArray();
        }
    }
}
