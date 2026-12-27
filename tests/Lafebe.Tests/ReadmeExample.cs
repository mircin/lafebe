namespace Lafebe.Tests;

/// <summary>
/// The code of README.md, here so that it is compiled and run. A test keeps the code there equal to the lines between
/// the two marks, so change both together.
/// </summary>
public static class ReadmeExample
{
    public static List<string> Play()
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

        foreach (string id in new[] { "anna", "ben", "cora" })
        {
            Speech speech = world.WhatWouldSay(id, "inn_for_sale");
            string line = "Anna wants to sell the inn.";
            if (speech.Kind == SpeechKind.Silence)
                line = "I have not heard anything about the inn.";
            else if (speech.Kind == SpeechKind.Claim && world.GetBelief(id, "inn_for_sale").Stance == Stance.Undecided)
                line = "They say Anna wants to sell the inn. I am not sure.";
            output.Add($"{id}: {line}");
        }

        string saved = world.Save();
        KnowledgeWorld loaded = KnowledgeWorld.Load(saved);
        // guide: end
        output.Add(world.DescribeCharacter("ben"));
        output.Add(loaded.DescribeCharacter("ben"));
        return output;
    }
}
