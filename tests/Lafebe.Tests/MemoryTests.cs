namespace Lafebe.Tests;

/// <summary>
/// A day must not allocate much memory that is thrown away at once. Browsers and phones run out of it, because a game
/// frees it only between frames.
/// </summary>
public class MemoryTests
{
    [Fact]
    public void A_day_allocates_little_memory()
    {
        const int people = 40;
        const int accusations = 20;
        var world = new KnowledgeWorld(seed: 1);
        for (int i = 0; i < people; i++)
            world.AddPerson($"p{i}", new Traits { Honesty = i * 37 % 101, Pride = i * 53 % 101, Talkativeness = 20 });
        for (int i = 0; i < people; i++)
        {
            for (int step = 1; step <= 4; step++)
                world.AddRelationship($"p{i}", $"p{(i + step) % people}");
        }
        for (int i = 0; i < accusations; i++)
        {
            world.AddClaim($"bad{i}", $"topic{i}", $"p{i}", Tone.Bad);
            world.AddClaim($"good{i}", $"topic{i}", $"p{i}", Tone.Good);
            world.AddContradiction($"bad{i}", $"good{i}");
            // Everybody knows everything, which makes a day as expensive as it gets.
            for (int listener = 0; listener < people; listener++)
            {
                if (listener != i)
                    world.Tell($"p{i}", $"p{listener}", (i + listener) % 2 == 0 ? $"bad{i}" : $"good{i}", day: 0);
                world.SetBelief($"p{listener}", (i + listener) % 3 == 0 ? $"bad{i}" : $"good{i}", 60);
            }
        }
        world.AdvanceDay(1);

        long before = GC.GetAllocatedBytesForCurrentThread();
        int tellings = 0;
        for (int day = 2; day <= 6; day++)
            tellings += world.AdvanceDay(day).Count;
        long perPersonAndDay = (GC.GetAllocatedBytesForCurrentThread() - before) / 5 / people;

        Assert.True(tellings > 100, $"{tellings} tellings");
        // About 20,000 are needed, mostly for what is returned. The same on every computer.
        // The margin is small on purpose: one list or lambda back in a question asked for every pair already costs 27,000.
        Assert.True(perPersonAndDay < 26_000, $"{perPersonAndDay} bytes for each person and day");
    }
}
