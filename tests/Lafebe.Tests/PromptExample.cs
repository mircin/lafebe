namespace Lafebe.Tests;

/// <summary>
/// The answer that docs/guide/score-characters-prompt.md shows as an example, here so that it is compiled.
/// A test keeps the two equal, so change both together.
/// </summary>
public static class PromptExample
{
    public static void AddTo(KnowledgeWorld world)
    {
        // guide: start
        world.AddPerson("ana", new Traits
        {
            Skepticism = 50, // not described
            Stubbornness = 50, // not described
            Anger = 50, // not described
            Talkativeness = 90, // tells everybody everything
            Pride = 90, // never admits a mistake
            Honesty = 50, // not described
        });
        world.AddPerson("bo", new Traits
        {
            Skepticism = 50, // not described
            Stubbornness = 50, // not described
            Anger = 50, // not described
            Talkativeness = 25, // quiet
            Pride = 50, // not described
            Honesty = 90, // would never lie, not even for a friend
        });

        world.SetTrust("bo", "ana", 85); // his best friend
        world.SetAffection("bo", "ana", 80); // his best friend
        // Left out: the king has no description
        // guide: end
    }
}
