namespace Lafebe.Tests;

/// <summary>
/// The program that docs/guide/integration.md builds step by step. A test keeps the code there equal to the lines
/// between the two marks here, so change both together.
/// </summary>
public static class GuideExample
{
    public static List<string> Play()
    {
        var log = new List<string>();
        // guide: start
        var world = new KnowledgeWorld(seed: 1);

        world.AddPerson("tom", Traits.From(TraitPreset.Gossip, TraitPreset.Gullible));
        world.AddPerson("greta", Traits.From(TraitPreset.Dishonest, TraitPreset.Proud));

        Traits mara = Traits.From(TraitPreset.Honest);
        mara.Stubbornness = 65;
        world.AddPerson("mara", mara);

        // Finn has a patience of 3 on a scale of 1 to 20. Little patience means a lot of anger.
        Traits finn = new Traits();
        finn.Anger = StatConverter.ToPercent(3, min: 1, max: 20, inverted: true);
        world.AddPerson("finn", finn);

        world.AddPerson("player");

        // Rules for all characters, usually from a file, and the stats of one of them.
        StatSheet rules = StatSheet.Parse("Anger = patience 1..20 reversed \n class Thief: Dishonest, Quiet");
        var stats = new Dictionary<string, int> { ["patience"] = 3 };
        var groups = new Dictionary<string, string> { ["class"] = "Thief" };
        world.AddPerson("wren", rules.TraitsOf(stats, groups));

        // Later in the game Wren has become patient.
        stats["patience"] = 18;
        world.SetTraits("wren", rules.TraitsOf(stats, groups));

        // Who regularly talks to whom. This works in both directions.
        world.AddRelationship("tom", "greta");
        world.AddRelationship("tom", "mara");
        world.AddRelationship("greta", "mara");
        world.AddRelationship("mara", "finn");

        // What one person feels for another. This works in one direction only.
        world.SetAttitude("greta", "tom", AttitudePreset.CloseFriend);
        world.SetAttitude("greta", "finn", AttitudePreset.Enemy);
        world.SetAttitude("mara", "finn", AttitudePreset.Family);
        world.SetAttitude("tom", "player", AttitudePreset.Friend);
        world.SetTrust("mara", "greta", 35);

        world.AddClaim("finn_sold_horse", "horse", "finn", Tone.Bad);
        world.AddClaim("wolves_took_horse", "horse");
        world.AddContradiction("finn_sold_horse", "wolves_took_horse");

        // How much the topic matters to somebody. Below 20 they ignore it.
        world.SetImportance("finn", "horse", 100);
        world.SetImportance("mara", "horse", 80);

        // Mara heard the wolves that night.
        world.SetBelief("mara", "wolves_took_horse", 80);

        world.Tell("player", "tom", "finn_sold_horse", day: 0);

        for (int day = 1; day <= 3; day++)
        {
            foreach (Telling telling in world.AdvanceDay(day))
                log.Add($"Day {day}: {telling.SpeakerId} > {telling.ListenerId}: {telling.ClaimId}, {telling.Reaction.Stance}, {telling.Reaction.Intensity}");
        }

        world.ShowProof("greta", "wolves_took_horse");

        Speech speech = world.WhatWouldSay("greta", "finn_sold_horse");
        log.Add($"Greta: {speech.Kind}, {speech.ClaimId}, {speech.Motive}");

        world.SetPersonText("tom", "Tom", "You run the tavern.");
        world.SetPersonText("greta", "Greta", "You trade horses, and Finn once ruined a sale of yours.");
        world.SetPersonText("mara", "Mara", "You keep the stables. Finn is your nephew.");
        world.SetPersonText("finn", "Finn", "You work in the stables.");
        world.SetPersonText("player", "the traveller");
        world.SetClaimText("finn_sold_horse", "Finn secretly sold the missing horse.");
        world.SetClaimText("wolves_took_horse", "Wolves took the missing horse.");

        string text = world.DescribeCharacter("greta");
        log.Add(text);

        string saved = world.Save();

        // Later, with the text from the save file:
        KnowledgeWorld loaded = KnowledgeWorld.Load(saved);
        speech = loaded.WhatWouldSay("greta", "finn_sold_horse");
        log.Add($"Greta after loading: {speech.Kind}, {speech.ClaimId}, {speech.Motive}");
        // guide: end
        return log;
    }
}
