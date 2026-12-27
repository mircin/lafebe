using Lafebe.Village;

namespace Lafebe.Demo;

/// <summary>How something that was said relates to the claim being followed.</summary>
public enum Bearing
{
    /// <summary>It is that claim.</summary>
    Same,

    /// <summary>It contradicts that claim.</summary>
    Against,

    /// <summary>Both can be true.</summary>
    Beside
}

/// <summary>Somebody told somebody else something.</summary>
/// <param name="DeniedId">The accusation they mentioned along with it and called a lie; null if none.</param>
/// <param name="IsOwnSecret">Whether the listener was told their own secret.</param>
/// <param name="IsWhisper">Whether the visitor whispered it, after the conversations of the day.</param>
/// <param name="IsRepeat">Whether the same person had told them the same before, so that nothing changed.</param>
public sealed record Talk(
    string SpeakerId, string ListenerId, string ClaimId, Bearing Bearing, LieMotive Motive, Stance Reaction,
    string? DeniedId = null, bool IsOwnSecret = false, bool IsWhisper = false, bool IsRepeat = false);

/// <summary>Somebody saw something with their own eyes, after the conversations of the day.</summary>
public sealed record Proof(string VillagerId, string ClaimId);

/// <summary>One villager at the end of a day, as the engine describes them.</summary>
/// <param name="Rumor">What they think of the claim being followed.</param>
/// <param name="HasMetIt">Whether anybody told them that claim or they saw proof of it.</param>
/// <param name="Beliefs">Every claim they believe about the matter.</param>
/// <param name="Speech">What kind of answer they would give if that claim came up.</param>
/// <param name="SaysId">The claim they would tell; null if they would say nothing.</param>
/// <param name="DeniesId">The accusation they would mention along with it and call a lie; null if none.</param>
/// <param name="Motive">Why they would lie; None if they would not.</param>
/// <param name="OwnsRumor">Whether that claim is their own secret.</param>
/// <param name="Text">
/// The text for the language model, unchanged. Only a rumor of the visitor that has not reached the one it is about is left out.
/// </param>
/// <param name="OpenText">The text for a model that talks to the visitor: without secrets, and lies look like the truth.</param>
public sealed record VillagerSnapshot(
    Villager Person, Stance Rumor, bool HasMetIt, IReadOnlyList<string> Beliefs,
    SpeechKind Speech, string? SaysId, string? DeniesId, LieMotive Motive, bool OwnsRumor, string Text,
    string OpenText = "")
{
    public bool WouldLie => Speech == SpeechKind.Lie;
}

/// <summary>Something that was said, before it is seen from the side of one claim.</summary>
internal sealed record Said(
    string SpeakerId, string ListenerId, string ClaimId, LieMotive Motive, Stance Reaction,
    string? DeniedId = null, bool IsWhisper = false, bool IsRepeat = false);

/// <summary>
/// The village at the end of one day and what happened on that day, seen from the side of one claim.
/// Never changes afterwards.
/// </summary>
public sealed class DaySnapshot
{
    private readonly HashSet<(string, string)> _seen;
    private readonly IReadOnlyDictionary<(string, Question), Answer> _answers;

    /// <summary>A day from the side of a claim that nobody had said by then.</summary>
    private DaySnapshot(DaySnapshot other, string claimId)
    {
        _seen = other._seen;
        _answers = other._answers;
        Day = other.Day;
        RumorId = claimId;
        Proofs = other.Proofs;
        Talks = other.Talks.Select(talk => talk with { Bearing = Bearing.Beside }).ToList();
        Villagers = other.Villagers.Select(villager => villager with
        {
            Rumor = Stance.Unaware, HasMetIt = false, Speech = SpeechKind.Silence, SaysId = null, DeniesId = null,
            Motive = LieMotive.None, OwnsRumor = false
        }).ToList();
    }

    private DaySnapshot(VillageStory story, string claimId, IEnumerable<Said> said, DaySnapshot? before,
        IReadOnlyDictionary<(string, Question), Answer> answers)
    {
        _answers = answers;
        Day = story.Day;
        RumorId = claimId;
        Talks = said.Select(one => new Talk(
            one.SpeakerId, one.ListenerId, one.ClaimId,
            one.ClaimId == claimId ? Bearing.Same : story.Contradicts(one.ClaimId, claimId) ? Bearing.Against : Bearing.Beside,
            one.Motive, one.Reaction, one.DeniedId,
            one.ClaimId == story.Rumor && one.ListenerId == story.RumorOwner, one.IsWhisper, one.IsRepeat)).ToList();
        Villagers = VillageData.People.Select(person => Look(story, claimId, person)).ToList();

        var seen = VillageData.People
            .SelectMany(person => story.World.GetKnown(person.Id)
                .Where(belief => belief.SawProof && !OwnRumor.IsOwn(belief.ClaimId)).Select(belief => (person.Id, belief.ClaimId)))
            .ToList();
        // What people knew from the start is not something that happens on a day.
        Proofs = before == null
            ? Array.Empty<Proof>()
            : seen.Where(entry => !before._seen.Contains(entry))
                .Select(entry => new Proof(entry.Id, entry.ClaimId)).ToArray();
        _seen = seen.ToHashSet();
    }

    public int Day { get; }

    /// <summary>The claim being followed.</summary>
    public string RumorId { get; }

    /// <summary>In the order in which they happened.</summary>
    public IReadOnlyList<Talk> Talks { get; }

    public IReadOnlyList<Proof> Proofs { get; }

    public IReadOnlyList<VillagerSnapshot> Villagers { get; }

    /// <summary>What the visitor whispered on this day; null if nothing.</summary>
    public Talk? Whisper => Talks.SingleOrDefault(talk => talk.IsWhisper);

    public VillagerSnapshot Of(string villagerId) => Villagers.Single(villager => villager.Person.Id == villagerId);

    /// <summary>What a villager answers at the end of this day. It does not depend on the claim being followed.</summary>
    public Answer Ask(string villagerId, Question question) =>
        _answers.TryGetValue((villagerId, question), out Answer? answer) ? answer
        // Something that the visitor only told on a later day.
        : question >= Question.News || question == Question.Asiye ? Answer.Unheard
        : throw new ArgumentException($"'{question}' does not fit this story.", nameof(question));

    /// <summary>The same day, also from the side of a claim that was first told later.</summary>
    internal static IReadOnlyDictionary<string, DaySnapshot> With(IReadOnlyDictionary<string, DaySnapshot> day, string claimId) =>
        day.ContainsKey(claimId) ? day : new Dictionary<string, DaySnapshot>(day) { [claimId] = new(day.Values.First(), claimId) };

    /// <summary>The village as it is now, once for each claim of the story.</summary>
    internal static IReadOnlyDictionary<string, DaySnapshot> Take(
        VillageStory story, IReadOnlyList<Said> said, IReadOnlyDictionary<string, DaySnapshot>? before)
    {
        // Answered now and kept, because the village moves on and old days can still be looked at.
        var answers = (
            from person in VillageData.People
            from question in Conversation.QuestionsToKeep(story)
            select (person.Id, question)).ToDictionary(asked => asked, asked => Conversation.Ask(story, asked.Id, asked.question));
        return story.Claims.ToDictionary(
            claimId => claimId, claimId => new DaySnapshot(story, claimId, said, before?[claimId], answers));
    }

    /// <summary>What people had been told before the first day.</summary>
    internal static List<Said> SaidBefore(VillageStory story)
    {
        return (
            from claimId in story.Claims
            from person in VillageData.People
            let belief = story.World.GetBelief(person.Id, claimId)
            from hearing in belief.Hearings
            select new Said(hearing.FromId, person.Id, claimId, LieMotive.None, belief.Stance)).ToList();
    }

    private static VillagerSnapshot Look(VillageStory story, string claimId, Villager person)
    {
        KnowledgeWorld world = story.World;
        Belief belief = world.GetBelief(person.Id, claimId);
        Speech speech = world.WhatWouldSay(person.Id, claimId);
        // Whoever is accused knows that it is a lie before the accusation reaches them, but not that anybody says it.
        List<string> unsaid = story.Claims.Where(id => OwnRumor.TryRead(id, out _, out string? about, out _) && about == person.Id
            && world.GetBelief(person.Id, id).Hearings.Count == 0).Select(OwnRumor.DenialOf).Where(story.HasText).ToList();
        return new VillagerSnapshot(
            person,
            belief.Stance,
            belief.Hearings.Count > 0 || belief.SawProof,
            world.GetKnown(person.Id).Where(known => known.Stance == Stance.Believes && !unsaid.Contains(known.ClaimId))
                .Select(known => known.ClaimId).ToList(),
            speech.Kind,
            speech.ClaimId,
            speech.DeniedClaimId,
            speech.Motive,
            claimId == story.Rumor && person.Id == story.RumorOwner,
            Without(unsaid.Select(story.TextOf), world.DescribeCharacter(person.Id)),
            world.DescribeOpenly(person.Id, VillagerTags.FromFile.Describe(person)));
    }

    /// <summary>A text of the engine without what it says about certain claims.</summary>
    private static string Without(IEnumerable<string> sentences, string text)
    {
        foreach (string sentence in sentences)
        {
            string start = $"\n- \"{sentence}\"\n";
            int from = text.IndexOf(start, StringComparison.Ordinal);
            if (from < 0)
                continue;
            int to = text.IndexOf('\n', from + start.Length);
            text = text[..from] + (to < 0 ? "" : text[to..]);
        }
        // Without anything under it, the title has to go too.
        return text.Replace("\n\n" + new CharacterPhrases().KnowledgeTitle + "\n\n", "\n\n");
    }
}
