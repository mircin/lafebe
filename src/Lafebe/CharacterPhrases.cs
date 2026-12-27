using System.Collections.Generic;

namespace Lafebe
{
    /// <summary>A number of 0-100 as a rough degree, for putting it into words.</summary>
    public enum Degree
    {
        /// <summary>0-19</summary>
        VeryLow,

        /// <summary>20-39</summary>
        Low,

        /// <summary>40-59, nothing remarkable</summary>
        Middle,

        /// <summary>60-79</summary>
        High,

        /// <summary>80-100</summary>
        VeryHigh
    }

    /// <summary>The traits that can be put into words.</summary>
    public enum TraitKind
    {
        /// <summary>See <see cref="Traits.Skepticism"/>.</summary>
        Skepticism,

        /// <summary>See <see cref="Traits.Stubbornness"/>.</summary>
        Stubbornness,

        /// <summary>See <see cref="Traits.Anger"/>.</summary>
        Anger,

        /// <summary>See <see cref="Traits.Talkativeness"/>.</summary>
        Talkativeness,

        /// <summary>See <see cref="Traits.Pride"/>.</summary>
        Pride,

        /// <summary>See <see cref="Traits.Honesty"/>.</summary>
        Honesty
    }

    /// <summary>
    /// Every fixed word of a character text, in English. This class only chooses words; what is true about the
    /// character is decided elsewhere. For another language, override the members and pass the object to
    /// <see cref="KnowledgeWorld.DescribeCharacter"/> or <see cref="KnowledgeWorld.DescribeOpenly"/>.
    /// </summary>
    public class CharacterPhrases
    {
        /// <summary>Who the character is. The description may be empty.</summary>
        public virtual string Introduction(string name, string description) => $"You are {name}. {description}".TrimEnd();

        /// <summary>One sentence for the traits that stand out; there is at least one.</summary>
        public virtual string Personality(IReadOnlyList<string> traits) => $"You are {Join(traits)}.";

        /// <summary>A trait that stands out. Never called with <see cref="Degree.Middle"/>.</summary>
        public virtual string Trait(TraitKind trait, Degree degree)
        {
            bool high = degree >= Degree.High;
            string word = trait switch
            {
                TraitKind.Skepticism => high ? "skeptical" : "easily convinced",
                TraitKind.Stubbornness => high ? "stubborn" : "quick to change your mind",
                TraitKind.Anger => high ? "hot-tempered" : "calm",
                TraitKind.Talkativeness => high ? "talkative" : "quiet",
                TraitKind.Pride => high ? "proud" : "humble",
                _ => high ? "honest" : "dishonest"
            };
            return degree == Degree.VeryHigh || degree == Degree.VeryLow ? "very " + word : word;
        }

        /// <summary>Whom they regularly talk to, for the text without opinions; there is at least one name.</summary>
        public virtual string TalksTo(IReadOnlyList<string> names) => $"You often talk to {Join(names)}.";

        /// <summary>Title of the list of people.</summary>
        public virtual string PeopleTitle => "People:";

        /// <summary>What the character thinks of another person.</summary>
        public virtual string Attitude(string name, Degree affection, Degree trust)
        {
            string trusting = trust switch
            {
                Degree.VeryLow => "You do not trust them at all.",
                Degree.Low => "You do not trust them much.",
                Degree.Middle => "You are not sure how far to trust them.",
                Degree.High => "You trust them.",
                _ => "You trust them completely."
            };
            if (trust == Degree.VeryHigh && affection >= Degree.Middle)
                return $"{name}: A close friend. {trusting}";

            string liking = affection switch
            {
                Degree.VeryLow => "You hate them. ",
                Degree.Low => "You dislike them. ",
                Degree.Middle => "",
                Degree.High => "You like them. ",
                _ => "You love them. "
            };
            return $"{name}: {liking}{trusting}";
        }

        /// <summary>Title of the list of claims the character knows.</summary>
        public virtual string KnowledgeTitle => "What you know:";

        /// <summary>The claim itself, before what the character thinks of it.</summary>
        public virtual string Claim(string sentence) => $"\"{sentence}\"";

        /// <summary>Who told it; there is at least one name.</summary>
        public virtual string ToldBy(IReadOnlyList<string> names) => $"You heard this from {Join(names)}.";

        /// <summary>Who mentioned it only to say that it is wrong; there is at least one name.</summary>
        public virtual string DeniedBy(IReadOnlyList<string> names) =>
            $"{Join(names)} told you that people say this, but that it is not true.";

        /// <summary>Nobody ever told them this claim.</summary>
        public virtual string NobodyToldThis => "Nobody has talked to you about this.";

        /// <summary>They saw proof of the claim.</summary>
        public virtual string SawProof => "You saw proof of this with your own eyes.";

        /// <summary>What they think of the claim.</summary>
        public virtual string Opinion(Stance stance, bool cares, bool sawProof)
        {
            switch (stance)
            {
                case Stance.Believes:
                    return cares ? "You believe it." : "You believe it, but you do not care about it.";
                case Stance.Disbelieves:
                    return "You do not believe it.";
                case Stance.Undecided:
                    return sawProof
                        ? "Still, you cannot accept it yet and do not know what to believe."
                        : "You do not know whether to believe it.";
                default:
                    return "You do not care about it.";
            }
        }

        /// <summary>What they think of a claim that they reject only because of how it sounds; in place of the opinion.</summary>
        public virtual string FindsItImpossible => "It sounds far too incredible to you. You do not believe it.";

        /// <summary>The character concluded that these people lied when they told it.</summary>
        public virtual string ConcludedTheyLied(IReadOnlyList<string> names) =>
            $"You are convinced that {Join(names)} lied to you about this.";

        /// <summary>The claim is the character's own secret.</summary>
        public virtual string OwnSecret => "This is your own secret.";

        /// <summary>The owner of the secret told it to them.</summary>
        public virtual string ToldInSecret(string ownerName) => $"{ownerName} told you this as a secret.";

        /// <summary>They pass the claim on.</summary>
        public virtual string SaysIt(Stance stance) => stance == Stance.Undecided
            ? "If this comes up, you say that you heard it."
            : "If this comes up, you say that it is true.";

        /// <summary>They mention a claim that sounds impossible to them.</summary>
        public virtual string SaysItIsImpossible => "If this comes up, you say that people say so, but that such a thing cannot be.";

        /// <summary>While passing on another claim they also deny this accusation.</summary>
        public virtual string DeniesToo(string sentence) => $"You add that it is not true when people say: \"{sentence}\"";

        /// <summary>They answer with the opposite claim.</summary>
        public virtual string SaysOpposite(string sentence) => $"If this comes up, you deny it and say: \"{sentence}\"";

        /// <summary>They lie by saying a claim they do not believe, possibly another one than the claim at hand.</summary>
        public virtual string Lies(string sentence, LieMotive motive, string aboutName)
        {
            string reason = motive switch
            {
                LieMotive.HideGuilt => "to hide what you did yourself",
                LieMotive.SavePride => "because you have told others and are too proud to take it back",
                _ => $"because you are angry with {aboutName}"
            };
            return $"If this comes up, you lie {reason}. You say: \"{sentence}\"";
        }

        /// <summary>They say nothing about it.</summary>
        public virtual string AvoidsIt => "If this comes up, you avoid the subject.";

        /// <summary>The rule for the model at the end; the same for every character.</summary>
        public virtual string OnlyKnowsThis =>
            "You know only what is written here. If you are asked about anything else, say that you have not heard about it.";

        /// <summary>Joins words into a list: "a, b and c".</summary>
        protected virtual string Join(IReadOnlyList<string> words)
        {
            string joined = words[0];
            for (int i = 1; i < words.Count; i++)
                joined += (i == words.Count - 1 ? " and " : ", ") + words[i];
            return joined;
        }
    }
}
