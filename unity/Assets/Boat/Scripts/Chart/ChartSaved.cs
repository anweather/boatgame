using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;

// The chart as saved text (H10, H12), a save section of its own with its own version: a line for the crew (where the chart runs on from, sailed round, its slowest boat), one for the span (with the day's sail its cord was tied by), one an island (its place, size, each side's charting, its name known), one a visited settlement (with the name it was visited by), one a name learned, one a line sailed (a boat's name and kind) or walked (who), its legs parted by a stroke, each point after a leg's first told from the one before, and the sea sailed over as runs of cells a row. The save holds it as one text field of SaveGame (version 23); a newer version is refused, an older one brought up here, and an empty one (an older save's) is a new chart (version 1 had no boat, day's sail or names learned: a raft's day; versions 1 and 2 kept one track for the whole crew, jumping from boat to boat when two were out: it is unpicked into legs and is a boat's once Chart.GiveUnnamed says whose).
public static class ChartSaved
{
    public const int Version = 3;
    const int OneTrack = 2;
    public const string Head = "chart";

    static string F(float v) => v.ToString("R", CultureInfo.InvariantCulture);

    static float P(string s) => float.Parse(s, CultureInfo.InvariantCulture);

    static int I(float metres) => Mathf.RoundToInt(metres);

    static int I(string s) => int.Parse(s, CultureInfo.InvariantCulture);

    static string Word(string name) => string.IsNullOrEmpty(name) ? "-" : System.Uri.EscapeDataString(name);

    static string Unword(string word) => word == "-" ? null : System.Uri.UnescapeDataString(word);

    public static string Write(Chart chart)
    {
        var sb = new StringBuilder();
        Into(chart, sb);
        return sb.ToString();
    }

    public static bool Same(StringBuilder sb, string text, ref char[] room)
    {
        if (text == null || sb.Length != text.Length) return false;
        if (room == null || room.Length < sb.Length) room = new char[sb.Length * 2];
        sb.CopyTo(0, room, 0, sb.Length);
        for (int i = 0; i < text.Length; i++)
            if (room[i] != text[i]) return false;
        return true;
    }

    public static void Into(Chart chart, StringBuilder sb)
    {
        sb.Clear();
        sb.Append(Head).Append(' ').Append(Version).Append('\n');
        sb.Append("crew ").Append(F(chart.crewX)).Append(' ').Append(chart.round ? 1 : 0).Append(' ').Append(chart.whole ? 1 : 0).Append(' ').Append((int)chart.slowest).Append('\n');
        var sp = chart.span;
        sb.Append("span ").Append(sp.step).Append(' ').Append(F(sp.centreX)).Append(' ').Append(F(sp.centreY)).Append(' ').Append(sp.joined ? 1 : 0).Append(' ').Append(sp.redraws).Append(' ').Append(F(sp.daySail)).Append('\n');
        foreach (var i in chart.islands.Values)
        {
            sb.Append("isle ").Append(i.key).Append(' ').Append(i.x).Append(' ').Append(i.y).Append(' ').Append(i.half).Append(' ').Append(i.top).Append(' ').Append(i.width).Append(' ');
            foreach (var s in i.sides) sb.Append((int)s);
            sb.Append(' ').Append(i.named ? 1 : 0).Append('\n');
        }
        foreach (var p in chart.visited.Values) sb.Append("place ").Append(p.key).Append(' ').Append(p.x).Append(' ').Append(p.y).Append(' ').Append(p.city ? 1 : 0).Append(' ').Append(Word(p.name)).Append('\n');
        foreach (var n in chart.learned) sb.Append("name ").Append(n.Key).Append(' ').Append(Word(n.Value)).Append('\n');
        foreach (var s in chart.seen) sb.Append("seen ").Append(s.Key).Append(' ').Append(s.Value.x).Append(' ').Append(s.Value.y).Append(' ').Append((int)s.Value.what).Append('\n');
        foreach (var l in chart.leads) sb.Append("lead ").Append(I(l.near.x)).Append(' ').Append(I(l.near.y)).Append(' ').Append(I(l.far.x)).Append(' ').Append(I(l.far.y)).Append('\n');
        foreach (var track in chart.tracks)
            if (track.Drawn) Line(track, sb);
        Sea(chart, sb);
    }

    static void Line(ChartTrack track, StringBuilder sb)
    {
        if (track.afoot) sb.Append("foot ").Append(Word(track.of));
        else sb.Append("boat ").Append(Word(track.of)).Append(' ').Append((int)track.kind);
        foreach (var leg in track.legs)
        {
            sb.Append(" /");
            var last = new Vector2Int(0, 0);
            foreach (var t in leg)
            {
                sb.Append(' ').Append(t.x - last.x).Append(',').Append(t.y - last.y);
                last = t;
            }
        }
        sb.Append('\n');
    }

    static void Sea(Chart chart, StringBuilder sb)
    {
        var rows = new SortedDictionary<int, List<int>>();
        foreach (var k in chart.sea)
        {
            var c = Chart.CellOf(k);
            if (!rows.TryGetValue(c.y, out var row)) rows[c.y] = row = new List<int>();
            row.Add(c.x);
        }
        foreach (var r in rows)
        {
            r.Value.Sort();
            sb.Append("sea ").Append(r.Key).Append(':');
            int a = r.Value[0], b = a;
            bool first = true;
            for (int k = 1; k <= r.Value.Count; k++)
            {
                if (k < r.Value.Count && r.Value[k] == b + 1)
                {
                    b++;
                    continue;
                }
                if (!first) sb.Append(',');
                first = false;
                sb.Append(a);
                if (b != a) sb.Append('~').Append(b);
                if (k < r.Value.Count) a = b = r.Value[k];
            }
            sb.Append('\n');
        }
    }

    public enum Read
    {
        Read,
        Empty,
        Newer,
        WillNotRead,
    }

    static Vector2Int Point(string word)
    {
        var xy = word.Split(',');
        return new Vector2Int(I(xy[0]), I(xy[1]));
    }

    static ChartTrack Legs(ChartTrack track, string[] words, int from)
    {
        var last = new Vector2Int(0, 0);
        for (int k = from; k < words.Length; k++)
        {
            if (words[k] == "/")
            {
                track.legs.Add(new List<Vector2Int>());
                last = new Vector2Int(0, 0);
                continue;
            }
            last += Point(words[k]);
            track.legs[^1].Add(last);
        }
        return track;
    }

    static void Take(Chart chart, string[] w, int version)
    {
        switch (w[0])
        {
            case "crew":
                chart.crewX = P(w[1]);
                chart.round = w[2] == "1";
                chart.whole = w[3] == "1";
                if (w.Length > 4) chart.slowest = (AskBoat)I(w[4]);
                break;
            case "span":
                chart.span.step = I(w[1]);
                chart.span.centreX = P(w[2]);
                chart.span.centreY = P(w[3]);
                chart.span.joined = w[4] == "1";
                chart.span.redraws = I(w[5]);
                chart.span.daySail = w.Length > 6 ? P(w[6]) : -1f;
                break;
            case "isle":
                var island = new ChartedIsland { key = long.Parse(w[1], CultureInfo.InvariantCulture), x = I(w[2]), y = I(w[3]), half = I(w[4]), top = I(w[5]), width = I(w[6]), named = w[8] == "1" };
                for (int s = 0; s < ChartedIsland.Sides; s++) island.sides[s] = (Charted)(w[7][s] - '0');
                chart.islands[island.key] = island;
                break;
            case "place":
                var place = new ChartPlace { key = I(w[1]), x = I(w[2]), y = I(w[3]), city = w[4] == "1", name = w.Length > 5 ? Unword(w[5]) : null };
                chart.visited[place.key] = place;
                break;
            case "name":
                chart.learned[long.Parse(w[1], CultureInfo.InvariantCulture)] = Unword(w[2]);
                break;
            case "seen":
                chart.seen[long.Parse(w[1], CultureInfo.InvariantCulture)] = new ChartSeen(I(w[2]), I(w[3]), (SeenFar)I(w[4]));
                break;
            case "lead":
                chart.leads.Add(new LeadingLine(new Vector2(I(w[1]), I(w[2])), new Vector2(I(w[3]), I(w[4]))));
                break;
            case "track" when version <= OneTrack:
                Together(chart, w);
                break;
            case "boat":
                chart.tracks.Add(Legs(new ChartTrack { of = Unword(w[1]) ?? ChartTrack.Unnamed, kind = (AskBoat)I(w[2]) }, w, 3));
                break;
            case "foot":
                chart.tracks.Add(Legs(new ChartTrack { of = Unword(w[1]) ?? ChartTrack.Unnamed, afoot = true }, w, 2));
                break;
            case "sea":
                Cells(chart, w[1]);
                break;
        }
    }

    static void Together(Chart chart, string[] w)
    {
        var together = new List<Vector2Int>();
        for (int k = 1; k < w.Length; k++) together.Add(Point(w[k]));
        if (together.Count == 0) return;
        var old = new ChartTrack { of = ChartTrack.Unnamed, kind = chart.slowest };
        old.Unpick(together, chart.settings);
        chart.tracks.Add(old);
    }

    static void Cells(Chart chart, string runs)
    {
        var parts = runs.Split(':');
        int j = I(parts[0]);
        foreach (var run in parts[1].Split(','))
        {
            var ab = run.Split('~');
            int a = I(ab[0]), b = ab.Length > 1 ? I(ab[1]) : a;
            for (int i = a; i <= b; i++) chart.sea.Add(Chart.CellKey(i, j));
        }
    }

    public static Read Parse(string text, int worldSeed, ChartSettings settings, out Chart chart)
    {
        chart = new Chart(worldSeed, settings);
        if (string.IsNullOrEmpty(text)) return Read.Empty;
        try
        {
            var lines = text.Split('\n');
            var head = lines[0].Split(' ');
            if (head.Length < 2 || head[0] != Head) return Read.WillNotRead;
            int version = I(head[1]);
            if (version > Version) return Read.Newer;
            for (int n = 1; n < lines.Length; n++)
            {
                var line = lines[n];
                if (line.Length == 0) continue;
                Take(chart, line.Split(' '), version);
            }
        }
        catch (System.Exception)
        {
            chart = new Chart(worldSeed, settings);
            return Read.WillNotRead;
        }
        chart.Recount();
        chart.span.yardstick = chart.Yardstick;
        if (chart.span.daySail < 0f) chart.span.daySail = chart.DaySail;
        return Read.Read;
    }
}
