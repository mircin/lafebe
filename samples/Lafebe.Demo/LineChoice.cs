namespace Lafebe.Demo;

/// <summary>
/// Shares the sentences for one situation out among the villagers, one for each question they can be asked in it.
/// In this order of importance: nobody says the same to both questions; few people share a sentence, so that none is
/// said twice while another one that fits as well waits; sentences with more tags come first; and then those
/// further down in the file, so that one added at the end of a heading is heard.
/// Knows nothing about a day or an answer, so the choice cannot give anything away.
/// </summary>
public static class LineChoice
{
    // Each outweighs everything after it, for any village of this size.
    private const long SameTwice = 100_000_000_000_000, Shared = 100_000_000, FewerTags = 100_000;
    private const int MostTags = 9;

    /// <param name="fits">For each person and line whether that person can say it; everybody can say at least one.</param>
    /// <param name="tags">For each line how many tags it has.</param>
    /// <param name="asked">For each person whether they need a sentence for the first and for the second question.</param>
    /// <returns>For each person the lines for the first and the second question; null where they need none.</returns>
    public static (int? First, int? Second)[] Choose(bool[][] fits, int[] tags, (bool First, bool Second)[] asked)
    {
        int people = fits.Length, lines = tags.Length;
        var count = new int[people, lines];
        var users = new int[lines];
        long Cost(int line) => users[line] * Shared
            + (MostTags - Math.Min(tags[line], MostTags)) * FewerTags + (lines - 1 - line);
        int[] needs = asked.SelectMany((own, person) => Enumerable.Repeat(person, (own.First ? 1 : 0) + (own.Second ? 1 : 0))).ToArray();

        // Minimum cost flow: one sentence after the other, each time along the cheapest way to change what was given before.
        foreach (int next in needs)
        {
            var toPerson = Enumerable.Repeat(long.MaxValue, people).ToArray();
            var toLine = Enumerable.Repeat(long.MaxValue, lines).ToArray();
            var lineBefore = new int[people];
            var personBefore = new int[lines];
            toPerson[next] = 0;
            for (bool changed = true; changed;)
            {
                changed = false;
                for (int person = 0; person < people; person++)
                {
                    for (int line = 0; line < lines; line++)
                    {
                        if (!fits[person][line])
                            continue;
                        if (count[person, line] < 2 && toPerson[person] != long.MaxValue)
                        {
                            long cost = toPerson[person] + (count[person, line] == 1 ? SameTwice : 0);
                            if (cost < toLine[line])
                            {
                                (toLine[line], personBefore[line], changed) = (cost, person, true);
                            }
                        }
                        if (count[person, line] > 0 && toLine[line] != long.MaxValue)
                        {
                            long cost = toLine[line] - (count[person, line] == 2 ? SameTwice : 0);
                            if (cost < toPerson[person])
                            {
                                (toPerson[person], lineBefore[person], changed) = (cost, line, true);
                            }
                        }
                    }
                }
            }

            int last = Enumerable.Range(0, lines).Where(line => toLine[line] != long.MaxValue)
                .MinBy(line => toLine[line] + Cost(line));
            users[last]++;
            for (int line = last; ;)
            {
                int person = personBefore[line];
                count[person, line]++;
                if (person == next)
                    break;
                line = lineBefore[person];
                count[person, line]--;
            }
        }

        // Which of the two for which question: visitors ask one villager after the other the same.
        var said = new int[2, lines];
        var chosen = new (int? First, int? Second)[people];
        for (int person = 0; person < people; person++)
        {
            int[] own = Enumerable.Range(0, lines).SelectMany(line => Enumerable.Repeat(line, count[person, line]))
                .OrderByDescending(line => tags[line]).ToArray();
            if (own.Length == 2)
            {
                bool swap = said[0, own[1]] + said[1, own[0]] < said[0, own[0]] + said[1, own[1]];
                chosen[person] = swap ? (own[1], own[0]) : (own[0], own[1]);
            }
            else if (own.Length == 1)
                chosen[person] = asked[person].First ? (own[0], null) : (null, own[0]);
            if (chosen[person].First is int first)
                said[0, first]++;
            if (chosen[person].Second is int second)
                said[1, second]++;
        }
        return chosen;
    }
}
