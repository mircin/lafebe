namespace Lafebe.Village
{
    /// <summary>One person of the village as docs/dev/Koy.md describes them. Does not change during a story.</summary>
    public sealed class Villager
    {
        internal Villager(
            string id, string name, string description,
            int skepticism, int stubbornness, int anger, int talkativeness, int pride, int honesty,
            int? beliefInHalil, int? affectionForHalil, int theftImportance, int innImportance,
            string? publicDescription = null)
        {
            Id = id;
            Name = name;
            Description = description;
            PublicDescription = publicDescription ?? description;
            Skepticism = skepticism;
            Stubbornness = stubbornness;
            Anger = anger;
            Talkativeness = talkativeness;
            Pride = pride;
            Honesty = honesty;
            BeliefInHalil = beliefInHalil;
            AffectionForHalil = affectionForHalil;
            TheftImportance = theftImportance;
            InnImportance = innImportance;
        }

        /// <summary>The same person with these traits.</summary>
        internal Villager With(Traits traits) => new Villager(Id, Name, Description,
            traits.Skepticism, traits.Stubbornness, traits.Anger, traits.Talkativeness, traits.Pride, traits.Honesty,
            BeliefInHalil, AffectionForHalil, TheftImportance, InnImportance, PublicDescription);

        /// <summary>The same person with these feelings.</summary>
        internal Villager With(int? affectionForHalil, int theftImportance, int innImportance) => new Villager(Id, Name, Description,
            Skepticism, Stubbornness, Anger, Talkativeness, Pride, Honesty,
            BeliefInHalil, affectionForHalil, theftImportance, innImportance, PublicDescription);

        /// <summary>The id in the engine.</summary>
        public string Id { get; }

        /// <summary>The name in character texts.</summary>
        public string Name { get; }

        /// <summary>Who they are, for their own character text only; it may contain secrets.</summary>
        public string Description { get; }

        /// <summary>Who they are as the whole village knows it, without what they hide.</summary>
        public string PublicDescription { get; }

        /// <summary>See <see cref="Traits.Skepticism"/>.</summary>
        public int Skepticism { get; }

        /// <summary>See <see cref="Traits.Stubbornness"/>.</summary>
        public int Stubbornness { get; }

        /// <summary>See <see cref="Traits.Anger"/>.</summary>
        public int Anger { get; }

        /// <summary>See <see cref="Traits.Talkativeness"/>.</summary>
        public int Talkativeness { get; }

        /// <summary>See <see cref="Traits.Pride"/>.</summary>
        public int Pride { get; }

        /// <summary>See <see cref="Traits.Honesty"/>.</summary>
        public int Honesty { get; }

        /// <summary>How strongly they believe at the start that Halil is honest; null if they know the truth themselves.</summary>
        public int? BeliefInHalil { get; }

        /// <summary>How much they like Halil at the start; null for Halil, and if nothing is known about it.</summary>
        public int? AffectionForHalil { get; }

        /// <summary>How much the missing bread matters to them.</summary>
        public int TheftImportance { get; }

        /// <summary>How much the future of the inn matters to them.</summary>
        public int InnImportance { get; }
    }

    /// <summary>What a villager feels for another at the start. A number is null if nothing is known about it.</summary>
    public sealed class VillageFeeling
    {
        /// <summary>Both people by their id.</summary>
        public VillageFeeling(string fromId, string toId, int? trust, int? affection)
        {
            FromId = fromId;
            ToId = toId;
            Trust = trust;
            Affection = affection;
        }

        /// <summary>Who feels it.</summary>
        public string FromId { get; }

        /// <summary>Whom it is about.</summary>
        public string ToId { get; }

        /// <summary>How much they trust them.</summary>
        public int? Trust { get; }

        /// <summary>How much they like them.</summary>
        public int? Affection { get; }
    }

    /// <summary>Two people who regularly talk to each other, with the trust in both directions.</summary>
    public sealed class VillageTie
    {
        internal VillageTie(string firstId, string secondId, int firstTrustsSecond, int secondTrustsFirst)
        {
            FirstId = firstId;
            SecondId = secondId;
            FirstTrustsSecond = firstTrustsSecond;
            SecondTrustsFirst = secondTrustsFirst;
        }

        /// <summary>One of the two.</summary>
        public string FirstId { get; }

        /// <summary>The other one.</summary>
        public string SecondId { get; }

        /// <summary>How much the first trusts the second.</summary>
        public int FirstTrustsSecond { get; }

        /// <summary>How much the second trusts the first.</summary>
        public int SecondTrustsFirst { get; }
    }
}
