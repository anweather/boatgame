using System.Globalization;
using System.Text;
using UnityEngine;

// What each company of the crew knows, as lines after the chart's own text (#1670): nothing while everybody is together and sure, so the text is then the chart's alone; else a line a company, with its own finds and what it holds back as charts of their own, each line marked. A reader that knows nothing of it passes the lines by, and has the chart as far as everybody was sure. Seen by one of the crew is the chart that one holds up: the common one with their company's own finds, and their mark.
public sealed class ChartMark
{
    public bool sure = true, afoot;
    public Vector2 at;
    public float heading, hour;
    public string line;
    public AskBoat kind;
    public long found;
    public readonly System.Collections.Generic.HashSet<string> elsewhere = new();
}

public static class ChartCrewSaved
{
    const string Line = "company", Own = "own ", Held = "held ";

    static string F(float v) => v.ToString("R", CultureInfo.InvariantCulture);

    static float P(string s) => float.Parse(s, CultureInfo.InvariantCulture);

    static string Word(string name) => string.IsNullOrEmpty(name) ? "-" : System.Uri.EscapeDataString(name);

    static string Unword(string word) => word == "-" ? ChartTrack.Unnamed : System.Uri.UnescapeDataString(word);

    public static bool Says(ChartCrew crew) => crew.companies.Count > 1 || crew.companies.Count == 1 && !crew.companies[0].Plain;

    public static void Into(ChartCrew crew, StringBuilder sb)
    {
        if (!Says(crew)) return;
        foreach (var c in crew.companies)
        {
            sb.Append(Line).Append(' ').Append(c.sure ? 1 : 0).Append(' ').Append(Mathf.RoundToInt(c.sure ? 0f : c.at.x)).Append(' ').Append(Mathf.RoundToInt(c.sure ? 0f : c.at.y)).Append(' ')
                .Append(F(c.sure ? 0f : Mathf.Round(c.heading))).Append(' ').Append(F(c.sure ? 0f : Mathf.Round(c.hour * 10f) / 10f)).Append(' ').Append(Word(c.line)).Append(' ').Append(c.afoot ? 1 : 0).Append(' ').Append((int)c.kind).Append(' ').Append(c.found);
            foreach (string w in c.who) sb.Append(' ').Append(Word(w));
            sb.Append('\n');
            Lines(c.own, Own, sb);
            Lines(c.held, Held, sb);
        }
    }

    static void Lines(Chart chart, string mark, StringBuilder sb)
    {
        if (chart == null) return;
        foreach (string line in ChartSaved.Write(chart).Split('\n'))
            if (line.Length > 0) sb.Append(mark).Append(line).Append('\n');
    }

    public static void Read(string text, Chart chart, ChartCrew crew)
    {
        crew.companies.Clear();
        if (string.IsNullOrEmpty(text) || text.IndexOf("\n" + Line + " ", System.StringComparison.Ordinal) < 0) return;
        try
        {
            Company at = null;
            StringBuilder own = new(), held = new();
            void Done()
            {
                if (at == null) return;
                at.own = Whole(own, chart);
                at.held = Whole(held, chart);
                own.Clear();
                held.Clear();
            }
            foreach (string line in text.Split('\n'))
                if (line.StartsWith(Own, System.StringComparison.Ordinal)) own.Append(line, Own.Length, line.Length - Own.Length).Append('\n');
                else if (line.StartsWith(Held, System.StringComparison.Ordinal)) held.Append(line, Held.Length, line.Length - Held.Length).Append('\n');
                else if (line.StartsWith(Line + " ", System.StringComparison.Ordinal))
                {
                    Done();
                    var w = line.Split(' ');
                    at = new Company { sure = w[1] == "1", at = new Vector2(P(w[2]), P(w[3])), heading = P(w[4]), hour = P(w[5]), line = Unword(w[6]), afoot = w[7] == "1", kind = (AskBoat)int.Parse(w[8], CultureInfo.InvariantCulture), found = long.Parse(w[9], CultureInfo.InvariantCulture) };
                    for (int k = 10; k < w.Length; k++) at.who.Add(Unword(w[k]));
                    crew.companies.Add(at);
                }
            Done();
        }
        catch (System.Exception e) when (e is System.FormatException or System.IndexOutOfRangeException or System.OverflowException)
        {
            crew.companies.Clear();
        }
    }

    static Chart Whole(StringBuilder text, Chart beside)
    {
        if (text.Length == 0) return null;
        return ChartSaved.Parse(text.ToString(), beside.worldSeed, beside.settings, out var chart) == ChartSaved.Read.Read ? chart : null;
    }

    public static ChartMark Seen(string text, Chart chart, string who)
    {
        var crew = new ChartCrew();
        Read(text, chart, crew);
        var mine = crew.Of(who);
        var mark = new ChartMark();
        foreach (var c in crew.companies)
            if (c != mine) mark.elsewhere.Add(c.line);
        if (mine == null) return mark;
        chart.Join(mine.own);
        chart.span.Settle();
        (mark.sure, mark.at, mark.heading, mark.hour, mark.line, mark.afoot, mark.kind, mark.found) = (mine.sure, mine.at, mine.heading, mine.hour, mine.line, mine.afoot, mine.kind, mine.found);
        return mark;
    }
}
