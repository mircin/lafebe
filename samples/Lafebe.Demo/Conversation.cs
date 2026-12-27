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
    Asiye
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
    Sure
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
        Enum.GetValues<Question>().Where(question => ClaimsOf(question).All(story.Claims.Contains)).ToList();

    /// <summary>The claims a question is about.</summary>
    public static IReadOnlyList<string> ClaimsOf(Question question) => question switch
    {
        Question.Bread => new[] { BreadStory.HalilSteals, BreadStory.DuranSteals },
        Question.Halil => new[] { BreadStory.HalilSteals, BreadStory.HalilIsHonest },
        _ => new[] { SecretStory.AsiyeLeaves }
    };

    /// <summary>What a villager answers with what they know right now.</summary>
    public static Answer Ask(VillageStory story, string villagerId, Question question)
    {
        KnowledgeWorld world = story.World;
        IReadOnlyList<string> claims = ClaimsOf(question);

        // Liars stick to their lie. Who asks for the thief gets a name before a good word for somebody else;
        // apart from that the villagers say what they believe most.
        Speech? speech = claims.Select(claimId => world.WhatWouldSay(villagerId, claimId))
            .Where(speech => speech.ClaimId != null)
            .OrderByDescending(speech => speech.Kind == SpeechKind.Lie)
            .ThenByDescending(speech => question == Question.Bread && speech.ClaimId != BreadStory.HalilIsHonest)
            .ThenByDescending(speech => world.GetBelief(villagerId, speech.ClaimId!).Strength)
            .FirstOrDefault();
        if (speech != null)
        {
            bool sure = speech.Kind == SpeechKind.Lie || world.GetBelief(villagerId, speech.ClaimId!).Stance == Stance.Believes;
            return new Answer(sure ? AnswerKind.Sure : AnswerKind.Unsure, speech.ClaimId, speech.DeniedClaimId);
        }
        return claims.Any(claimId => StaysOutOf(story, villagerId, claimId)) ? Answer.StaysOut : Answer.Unheard;
    }

    /// <summary>
    /// Whether a silent villager can admit that they heard the claim. The engine does not say why somebody is silent,
    /// so this rules out what they may have to hide: an accusation against themselves that they do not reject, and a
    /// secret that is their own or that its owner told them. All that is left is that they do not care or do not
    /// believe it.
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
