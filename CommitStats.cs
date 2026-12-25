static class CommitStats
{
    // Условие: README.md, пункт 3.
    public static Dictionary<string, int> ByAuthor(List<Commit> commits)
    {
        Dictionary<string, int> counts = new Dictionary<string, int>();

        foreach (Commit commit in commits)
        {
            if (counts.ContainsKey(commit.Author))
                counts[commit.Author]++;
            else
                counts[commit.Author] = 1;
        }

        return counts;
    }

    // Условие: README.md, пункт 4.
    public static int BusiestHour(List<Commit> commits)
    {
        if (commits.Count == 0)
            return -1;

        int[] hourCounts = new int[24];
        foreach (Commit commit in commits)
        {
            if (commit.Hour >= 0 && commit.Hour < 24)
                hourCounts[commit.Hour]++;
        }

        int bestHour = -1;
        int maxCount = 0;
        for (int h = 0; h < 24; h++)
        {
            if (hourCounts[h] > maxCount)
            {
                maxCount = hourCounts[h];
                bestHour = h;
            }
        }

        return bestHour;
    }
}