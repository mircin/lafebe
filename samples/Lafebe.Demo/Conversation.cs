using Lafebe.Village;

namespace Lafebe.Demo;

/// <summary>What the visitor can ask a villager.</summary>
public enum Question
{
    /// <summary>Who takes the bread.</summary>
    Bread,

    /// <summary>What people say about Halil.</summary>
    Halil,

    /// <summary>What they heard about the inn.</summary>
    Inn,

    /// <summary>What people say about Asiye.</summary>
    Asiye,

    // From here on only about what the visitor told in the village.
    /// <summary>What is talked about in the village, apart from what is said about somebody.</summary>
    News,

    /// <summary>What people say about one of the others.</summary>
    Zeynep,
    Rustem,
    Nazli,
    Cemal,
    Duran,
    Idris,
    Veli,
    Hatice
}

/// <summary>How a villager answers.</summary>
public enum AnswerKind
{
    /// <summary>
    /// "I have not heard anything." Said by those who never heard it, and just the same by those who keep a secret
    /// or hide what they did.
    /// </summary>
    Unheard,

    /// <summary>They heard something and do not want to talk about it, because they do not care or do not believe it.</summary>
    StaysOut,

    /// <summary>They pass on something they are not sure of.</summary>
    Unsure,

    /// <summary>They say it as a fact.</summary>
    Sure,

    /// <summary>They mention it and find it impossible. Only what the visitor made up can sound like that.</summary>
    Impossible
}

/// <summary>
/// Everything about an answer that the choice of words may depend on. It does not say whether the villager keeps a secret
/// or lies: what is not in here cannot show in the words.
/// </summary>
/// <param name="ClaimId">The claim they tell; null if they tell none.</param>
/// <param name="DeniedId">The accusation they mention along with it and call a lie; null if none.</param>
public sealed record Answer(AnswerKind Kind, string? ClaimId = null, string? DeniedId = null)
{
    public static readonly Answer Unheard = new(AnswerKind.Unheard);
    public static readonly Answer StaysOut = new(AnswerKind.StaysOut);
}

/// <summary>
/// Talking to the villagers without a language model. The engine decides what a villager would say; this class only
/// turns that into an <see cref="Answer"/>, and <see cref="Wording"/> has the sentences. Asking is not telling:
/// nothing in the village changes.
/// </summary>
public static class Conversation
{
    /// <summary>The questions that fit a story.</summary>
    public static IReadOnlyList<Question> QuestionsFor(VillageStory story) =>
        Enum.GetValues<Question>().Where(question => question < Question.News && ClaimsOf(question).All(story.Claims.Contains)
            || OwnClaimsOf(story, question).Any()).ToList();

    /// <summary>
    /// Also the questions that cannot be asked yet but have an answer already: once the visitor tells something about
    /// that villager, somebody who looks back at this day can ask them.
    /// </summary>
    internal static IEnumerable<Question> QuestionsToKeep(VillageStory story) =>
        QuestionsFor(story).Union(Enum.GetValues<Question>().Where(question => ClaimsOf(question).Any(story.Claims.Contains)));

    private static readonly IReadOnlyDictionary<string, Question> ByPerson = new Dictionary<string, Question>
    {
        [VillageData.Halil] = Question.Halil, [VillageData.Zeynep] = Question.Zeynep, [VillageData.Rustem] = Question.Rustem,
        [VillageData.Nazli] = Question.Nazli, [VillageData.Cemal] = Question.Cemal, [VillageData.Duran] = Question.Duran,
        [VillageData.Asiye] = Question.Asiye, [VillageData.Idris] = Question.Idris, [VillageData.Veli] = Question.Veli,
        [VillageData.Hatice] = Question.Hatice
    };

    /// <summary>What people say about this villager; about nobody it is what the village talks about.</summary>
    public static Question QuestionAbout(string? villagerId) => villagerId == null ? Question.News : ByPerson[villagerId];

    /// <summary>The villager whom a question asks about; null if it is about something else.</summary>
    public static string? PersonOf(Question question) =>
        ByPerson.Where(one => one.Value == question).Select(one => one.Key).SingleOrDefault();

    /// <summary>What the visitor told that belongs to a question.</summary>
    private static IEnumerable<string> OwnClaimsOf(VillageStory story, Question question) => story.Claims.Where(claimId =>
        OwnRumor.TryRead(claimId, out _, out string? about, out _) && QuestionAbout(about) == question);

    /// <summary>The claims a question is about, without those of the visitor.</summary>
    public static IReadOnlyList<string> ClaimsOf(Question question) => question switch
    {
        Question.Bread => new[] { BreadStory.HalilSteals, BreadStory.DuranSteals },
        Question.Halil => new[] { BreadStory.HalilSteals, BreadStory.HalilIsHonest },
        Question.Inn or Question.Asiye => new[] { SecretStory.AsiyeLeaves },
        Question.Duran => new[] { BreadStory.DuranSteals },
        _ => Array.Empty<string>()
    };

    /// <summary>What a villager answers with what they know right now.</summary>
    public static Answer Ask(VillageStory story, string villagerId, Question question)
    {
        KnowledgeWorld world = story.World;
        List<string> claims = ClaimsOf(question).Where(story.Claims.Contains).Concat(OwnClaimsOf(story, question)).ToList();

        // Liars stick to their lie. Who asks for the thief gets a name before a good word for somebody else;
        // apart from that the villagers say what they believe most.
        // If they believe two things equally, the newest rumor of the visitor comes first.
        claims = claims.Where(OwnRumor.IsOwn).Reverse().Concat(claims.Where(claimId => !OwnRumor.IsOwn(claimId))).ToList();
        Speech? speech = claims.Select(claimId => world.WhatWouldSay(villagerId, claimId))
            .Where(speech => speech.ClaimId != null)
            .OrderByDescending(speech => speech.Kind == SpeechKind.Lie)
            .ThenByDescending(speech => question == Question.Bread && speech.ClaimId != BreadStory.HalilIsHonest)
            .ThenByDescending(speech => world.GetBelief(villagerId, speech.ClaimId!).Strength)
            .FirstOrDefault();
        if (speech != null)
        {
            Stance stance = world.GetBelief(villagerId, speech.ClaimId!).Stance;
            AnswerKind kind = speech.Kind == SpeechKind.Lie || stance == Stance.Believes ? AnswerKind.Sure
                : stance == Stance.Disbelieves ? AnswerKind.Impossible : AnswerKind.Unsure;
            return new Answer(kind, speech.ClaimId, speech.DeniedClaimId);
        }
        return claims.Any(claimId => StaysOutOf(story, villagerId, claimId)) ? Answer.StaysOut : Answer.Unheard;
    }

    /// <summary>
    /// Whether a silent villager can admit that they heard the claim. The engine does not say why somebody is silent,
    /// so this rules out what they may have to hide: an accusation against themselves that they do not reject (whoever
    /// the visitor accuses always rejects it), and a secret that is their own or that its owner told them. All that is
    /// left is that they do not care or do not believe it.
    /// </summary>
    private static bool StaysOutOf(VillageStory story, string villagerId, string claimId)
    {
        Belief belief = story.World.GetBelief(villagerId, claimId);
        return belief.Hearings.Count > 0
            && (belief.Stance == Stance.Disbelieves || !Accuses(claimId, villagerId))
            && villagerId != story.RumorOwner
            && belief.Hearings.All(hearing => hearing.FromId != story.RumorOwner);
    }

    private static bool Accuses(string claimId, string villagerId) =>
        (claimId, villagerId) is (BreadStory.HalilSteals, VillageData.Halil) or (BreadStory.DuranSteals, VillageData.Duran);
}
