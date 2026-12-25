static class LogFile
{
    // Условие: README.md, пункт 2.
    public static List<Commit> Load(string path)
    {
        List<Commit> commits = new List<Commit>();
        if (!File.Exists(path))
            return commits;

        string[] lines = File.ReadAllLines(path);
        foreach (string line in lines)
        {
            Commit? commit = CommitParser.ParseLine(line);
            if (commit != null)
                commits.Add(commit);
        }

        return commits;
    }
}