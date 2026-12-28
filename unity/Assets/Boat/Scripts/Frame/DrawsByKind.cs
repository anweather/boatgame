// What a frame hands the graphics card, by what it is (#1647): while somebody listens (DrawsInPlay, for one frame) each thing drawn many at a time tells its kind, its box and its triangles, everything else is found by its renderer, and each is counted as the pipeline draws it: twice in the picture when it is solid (its depth and slope first, then its colour), once when it is seen through, and once more for every shadow square its shade falls in. Said (Said) dearest first.
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using UnityEngine;

public static class DrawsByKind
{
    public sealed class Row
    {
        public int things, picture, shade;
        public long triangles;

        public int Draws => picture + shade;
    }

    static readonly Dictionary<string, Row> rows = new();

    public static bool Listening { get; private set; }

    public static SeenFrame Frame { get; private set; }

    public static IReadOnlyDictionary<string, Row> Rows => rows;

    public static int Draws => rows.Values.Sum(r => r.Draws);

    public static void Listen(SeenFrame frame)
    {
        rows.Clear();
        Frame = frame;
        Listening = true;
    }

    public static void Stop() => Listening = false;

    public static void Tell(string kind, Vector3 lo, Vector3 hi, bool pictured, bool casts, long triangles, int passes = 2, int draws = 1)
    {
        if (!Listening) return;
        int picture = pictured && Frame.Pictures(lo, hi) ? passes * draws : 0, shade = casts ? Frame.Shades(lo, hi) * draws : 0;
        if (picture + shade == 0) return;
        if (!rows.TryGetValue(kind, out var row)) rows[kind] = row = new Row();
        row.things++;
        row.picture += picture;
        row.shade += shade;
        row.triangles += triangles * (picture + shade) / draws;
    }

    public static string KindOf(string name)
    {
        var said = new StringBuilder();
        foreach (char c in name)
        {
            if (c is '(' or ',') break;
            if (!char.IsDigit(c) && !(c == ' ' && (said.Length == 0 || said[^1] == ' '))) said.Append(c);
        }
        string kind = said.ToString().TrimEnd(' ', '-', '.', ':');
        return kind.Length > 0 ? kind : "unnamed";
    }

    public static string Said(int most)
    {
        var all = new StringBuilder(string.Format(CultureInfo.InvariantCulture, "DRAWS {0} counted, {1} in the picture and {2} for the sun's shadows, {3:0} thousand triangles", Draws, rows.Values.Sum(r => r.picture), rows.Values.Sum(r => r.shade), rows.Values.Sum(r => r.triangles) / 1000f));
        var dearest = rows.OrderByDescending(r => r.Value.Draws).ThenBy(r => r.Key, System.StringComparer.Ordinal).ToList();
        foreach (var (kind, r) in dearest.Take(most)) all.Append(string.Format(CultureInfo.InvariantCulture, "; {0} {1} ({2}+{3}, {4:0}k)", kind, r.Draws, r.picture, r.shade, r.triangles / 1000f));
        if (dearest.Count > most) all.Append($"; {dearest.Count - most} kinds more {dearest.Skip(most).Sum(r => r.Value.Draws)}");
        return all.ToString();
    }
}
