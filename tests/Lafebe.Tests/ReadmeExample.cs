namespace Lafebe.Tests;

/// <summary>
/// The code of README.md, here so that it is compiled and run. A test keeps the code there equal to the lines between
/// the two marks, so change both together.
/// </summary>
public static class ReadmeExample
{
    /// <param name="answer">The function in the example that finds the line of a character, to try it in other worlds.</param>
    public static List<string> Play(out Func<KnowledgeWorld, Dictionary<string, string>, string, string, string> answer)
    {
        var output = new List<string>();
        // guide: start
        var world = new KnowledgeWorld(seed: 1);

        world.AddPerson("anna");
        world.AddPerson("ben", Traits.From(TraitPreset.Quiet));
        world.AddPerson("cora", Traits.From(TraitPreset.Gossip));
        world.SetPersonText("anna", "Anna", "You run the inn.");
        world.SetPersonText("ben", "Ben", "You guard the town gate.");
        world.SetPersonText("cora", "Cora", "You bake bread.");

        world.AddClaim("inn_for_sale", topicId: "inn");
        world.SetClaimText("inn_for_sale", "Anna wants to sell the inn.");
        world.SetSecret("inn_for_sale", "anna");
        world.ShowProof("anna", "inn_for_sale");

        world.AddRelationship("anna", "cora");
        world.AddRelationship("cora", "ben");
        world.SetAttitude("ben", "cora", AttitudePreset.Friend);
        world.Tell("anna", "cora", "inn_for_sale", day: 1);

        output.Add(world.DescribeCharacter("ben"));

        for (int day = 2; day <= 5; day++)
        {
            foreach (Telling telling in world.AdvanceDay(day))
                output.Add($"Day {day}: {telling.SpeakerId} told {telling.ListenerId}, who now: {telling.Reaction.Stance}");
        }
        output.Add(world.DescribeCharacter("ben"));

        static string Answer(KnowledgeWorld world, Dictionary<string, string> lines, string personId, string claimId)
        {
            Speech speech = world.WhatWouldSay(personId, claimId);
            if (speech.ClaimId == null)
                return "I have not heard anything about that.";

            // What they say is not always the claim you asked about.
            string line = lines[speech.ClaimId];
            Stance stance = world.GetBelief(personId, speech.ClaimId).Stance;
            if (stance == Stance.Undecided)
                line = "I am not sure, but I heard this: " + line;
            else if (stance == Stance.Disbelieves && speech.Kind == SpeechKind.Claim)
                line = "People say this, but it cannot be true: " + line;
            if (speech.DeniedClaimId != null)
                line = $"Some say: {lines[speech.DeniedClaimId]} That is wrong. {line}";
            return line;
        }

        var lines = new Dictionary<string, string> { ["inn_for_sale"] = "Anna wants to sell the inn." };
        foreach (string id in new[] { "anna", "ben", "cora" })
            output.Add($"{id}: {Answer(world, lines, id, "inn_for_sale")}");

        string saved = world.Save();
        KnowledgeWorld loaded = KnowledgeWorld.Load(saved);
        // guide: end
        answer = Answer;
        output.Add(world.DescribeCharacter("ben"));
        output.Add(loaded.DescribeCharacter("ben"));
        return output;
    }
}
