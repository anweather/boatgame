using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

// What has been said and what the crew has done, as those who speak know it (#1567), kept with the save as text with a version of its own: the evening each line was last said (a line said once is never said again, any line at most once an evening, whoever of a city says it), on how many days each person has been talked to, and the crew's deeds by name with the evening of the last. A newer version is refused, and a broken text gives an empty book and says so.
public sealed class SpokenBook
{
    public const int Version = 1, Never = int.MinValue / 2;
    public const string Head = "spoken", StormHere = "storm-here";

    public enum ReadAs { Read, Empty, Newer, WillNotRead }

    readonly SortedDictionary<string, int> said = new(StringComparer.Ordinal), deeds = new(StringComparer.Ordinal);
    readonly SortedDictionary<string, (int days, int last)> talked = new(StringComparer.Ordinal);

    public IEnumerable<string> Deeds => deeds.Keys;

    public int LastSaid(string line) => said.TryGetValue(line, out int e) ? e : Never;

    public void Say(string line, int evening) => said[line] = evening;

    public bool Has(string deed) => deeds.ContainsKey(deed);

    public int DoneOn(string deed) => deeds.TryGetValue(deed, out int e) ? e : Never;

    public int Since(string deed, int evening) => deeds.TryGetValue(deed, out int e) ? Math.Max(0, evening - e) : int.MaxValue;

    public void Done(string deed, int evening) => deeds[deed] = evening;

    public void DoneFirst(string deed, int evening) => deeds.TryAdd(deed, evening);

    public void Undo(string deed) => deeds.Remove(deed);

    public bool TalkedWithAnyGrownOf(Folk folk, string[] keys)
    {
        for (int i = 0; i < keys.Length; i++)
            if (folk.people[i].age != AgeBand.Child && DaysTalked(keys[i]) > 0) return true;
        return false;
    }

    public int DaysTalked(string person) => talked.TryGetValue(person, out var t) ? t.days : 0;

    public void Talked(string person, int evening)
    {
        var t = talked.TryGetValue(person, out var was) ? was : (days: 0, last: Never);
        if (t.last != evening) talked[person] = (t.days + 1, evening);
    }

    static string N(int n) => n.ToString(CultureInfo.InvariantCulture);

    public string Text()
    {
        var sb = new StringBuilder(Head).Append(' ').Append(N(Version)).Append('\n');
        foreach (var d in deeds) sb.Append("deed ").Append(d.Key).Append(' ').Append(N(d.Value)).Append('\n');
        foreach (var t in talked) sb.Append("talked ").Append(t.Key).Append(' ').Append(N(t.Value.days)).Append(' ').Append(N(t.Value.last)).Append('\n');
        foreach (var s in said) sb.Append("said ").Append(s.Key).Append(' ').Append(N(s.Value)).Append('\n');
        return sb.ToString();
    }

    public ReadAs Take(string text)
    {
        said.Clear();
        deeds.Clear();
        talked.Clear();
        if (string.IsNullOrEmpty(text)) return ReadAs.Empty;
        static int I(string s) => int.Parse(s, CultureInfo.InvariantCulture);
        try
        {
            var lines = text.Split('\n');
            var head = lines[0].Split(' ');
            if (head.Length != 2 || head[0] != Head) return ReadAs.WillNotRead;
            if (I(head[1]) > Version) return ReadAs.Newer;
            foreach (var w in lines.Skip(1).Where(l => l.Length > 0).Select(l => l.Split(' ')))
                switch (w[0])
                {
                    case "deed": deeds[w[1]] = I(w[2]); break;
                    case "talked": talked[w[1]] = (I(w[2]), I(w[3])); break;
                    case "said": said[w[1]] = I(w[2]); break;
                    default: throw new FormatException(w[0]);
                }
        }
        catch (Exception)
        {
            said.Clear();
            deeds.Clear();
            talked.Clear();
            return ReadAs.WillNotRead;
        }
        return ReadAs.Read;
    }
}
