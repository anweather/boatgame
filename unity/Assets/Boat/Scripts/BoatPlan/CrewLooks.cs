using System.Collections.Generic;
using System.Globalization;

// Which colour and which face each of the crew wears, by who they are and not by when they joined (CrewKeys): the first ever seen has the first, whoever is new the lowest nobody known has, and whoever comes again wears what they wore, also in another evening, for the host keeps it with its own settings (Text). When more have been known than there are colours, a new one takes the lowest that nobody here now wears. The host gives it and every machine is told.
public sealed class CrewLooks
{
    public const int Many = 6;

    readonly List<(string key, int look)> known = new();

    public int Of(string key, IEnumerable<int> wornNow)
    {
        foreach (var k in known)
            if (k.key == key) return k.look;
        var taken = new HashSet<int>();
        foreach (var k in known) taken.Add(k.look);
        int look = Lowest(taken);
        if (look >= Many) look = Lowest(new HashSet<int>(wornNow));
        known.Add((key, look));
        return look;
    }

    static int Lowest(HashSet<int> taken)
    {
        int look = 0;
        while (taken.Contains(look)) look++;
        return look;
    }

    public string Text()
    {
        var words = new List<string>();
        foreach (var k in known) words.Add(k.look.ToString(CultureInfo.InvariantCulture) + "=" + k.key);
        return string.Join("|", words);
    }

    public static CrewLooks Read(string text)
    {
        var read = new CrewLooks();
        foreach (string word in (text ?? "").Split('|'))
        {
            int at = word.IndexOf('=');
            if (at > 0 && at < word.Length - 1 && int.TryParse(word.Substring(0, at), NumberStyles.None, CultureInfo.InvariantCulture, out int look)) read.known.Add((word.Substring(at + 1), look));
        }
        return read;
    }
}
