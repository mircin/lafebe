namespace Lafebe.Demo;

/// <summary>
/// Shares the sentences for one situation out among the villagers, two for each because a story has two questions.
/// In this order of importance:
/// nobody says the same to both questions; who has sentences with fitting tags gets those; few people share a sentence;
/// sentences further down in the file come first, so that one added at the end of a heading is heard.
/// Knows nothing about a day or an answer, so the choice cannot give anything away.
/// </summary>
public static class LineChoice
{
    private const long SameTwice = 1_000_000_000_000, TagsIgnored = 100_000_000, Shared = 10_000;

    /// <param name="fits">For each person and line whether that person can say it; everybody can say at least one.</param>
    /// <param name="tagged">For each line whether it has tags.</param>
    /// <returns>For each person the lines for the first and the second question.</returns>
    public static (int First, int Second)[] Choose(bool[][] fits, bool[] tagged)
    {
        int people = fits.Length, lines = tagged.Length;
        var count = new int[people, lines];
        var users = new int[lines];
        bool[] hasTagged = fits.Select(own => own.Where((fit, line) => fit && tagged[line]).Any()).ToArray();
        long Cost(int person, int line) => hasTagged[person] && !tagged[line] ? TagsIgnored : 0;

        // Minimum cost flow: one sentence after the other, each time along the cheapest way to change what was given before.
        for (int given = 0; given < people * 2; given++)
        {
            var toPerson = Enumerable.Repeat(long.MaxValue, people).ToArray();
            var toLine = Enumerable.Repeat(long.MaxValue, lines).ToArray();
            var lineBefore = new int[people];
            var personBefore = new int[lines];
            toPerson[given / 2] = 0;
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
                            long cost = toPerson[person] + Cost(person, line) + (count[person, line] == 1 ? SameTwice : 0);
                            if (cost < toLine[line])
                            {
                                (toLine[line], personBefore[line], changed) = (cost, person, true);
                            }
                        }
                        if (count[person, line] > 0 && toLine[line] != long.MaxValue)
                        {
                            long cost = toLine[line] - Cost(person, line) - (count[person, line] == 2 ? SameTwice : 0);
                            if (cost < toPerson[person])
                            {
                                (toPerson[person], lineBefore[person], changed) = (cost, line, true);
                            }
                        }
                    }
                }
            }

            int last = Enumerable.Range(0, lines).Where(line => toLine[line] != long.MaxValue)
                .MinBy(line => toLine[line] + users[line] * Shared + (lines - 1 - line));
            users[last]++;
            for (int line = last; ;)
            {
                int person = personBefore[line];
                count[person, line]++;
                if (person == given / 2)
                    break;
                line = lineBefore[person];
                count[person, line]--;
            }
        }

        // Which of the two for which question: visitors ask one villager after the other the same.
        var asked = new int[2, lines];
        var chosen = new (int First, int Second)[people];
        for (int person = 0; person < people; person++)
        {
            int[] own = Enumerable.Range(0, lines).SelectMany(line => Enumerable.Repeat(line, count[person, line]))
                .OrderByDescending(line => tagged[line]).ToArray();
            bool swap = asked[0, own[1]] + asked[1, own[0]] < asked[0, own[0]] + asked[1, own[1]];
            chosen[person] = swap ? (own[1], own[0]) : (own[0], own[1]);
            asked[0, chosen[person].First]++;
            asked[1, chosen[person].Second]++;
        }
        return chosen;
    }
}
