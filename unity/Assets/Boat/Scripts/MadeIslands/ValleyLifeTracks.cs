using System.Collections.Generic;
using UnityEngine;

// The tracks the deer have trodden on the Valley Island (#1770, ValleyLife): from where they lie by day, at a wood's edge out of the wind, down to the low banks where they drink, and from one drinking place to the next; the easiest ground for feet, easier where one trod before, and broken off at the water.
public sealed partial class ValleyLife
{
    void Tread()
    {
        var trodden = new bool[land.v.Length];
        float Cost(int a, int b, float step)
        {
            float own = Feet(a, b, step);
            return own == float.MaxValue ? own : own * (grows[b] == Grows.Reed ? 4f : grows[b] == Grows.Scrub ? 1.3f : 1f) * (trodden[b] ? 0.4f : 1f);
        }
        var rests = new List<(float worth, int c)>();
        for (int c = 0; c < grows.Length; c++)
            if (grows[c] == Grows.Wood && fromWater.v[c] is > 60f and < Walks && slope.v[c] < 0.3f && Round(c, Grows.Wood, 2) is > 0.35f and < 0.8f) rests.Add((shelter.v[c] + 0.5f * U(c, 41), c));
        rests.Sort((a, b) => a.worth != b.worth ? b.worth.CompareTo(a.worth) : a.c.CompareTo(b.c));
        var taken = new List<Vector2>();
        var ends = new HashSet<int>(drinks.ConvertAll(d => land.CellOf(d)));
        foreach (var (_, c) in rests)
        {
            if (taken.Count >= MostRests) break;
            if (taken.Exists(q => (q - land.At(c)).magnitude < 90f)) continue;
            taken.Add(land.At(c));
            Walk(c, ends, Cost, trodden);
        }
        for (int k = 1; k < drinks.Count; k++) Walk(land.CellOf(drinks[k]), new HashSet<int>(drinks.GetRange(0, k).ConvertAll(d => land.CellOf(d))), Cost, trodden);
    }

    void Walk(int start, HashSet<int> ends, System.Func<int, int, float, float> cost, bool[] trodden)
    {
        var came = new int[land.v.Length];
        int end = -1;
        land.Walked(new[] { (start, 0f) }, cost, came, Walks * 1.6f, c =>
        {
            if (!ends.Contains(c)) return false;
            end = c;
            return true;
        });
        if (end < 0 || end == start) return;
        var cells = new List<int>();
        for (int c = end; c != start; c = came[c]) cells.Add(c);
        cells.Add(start);
        var line = new List<Vector2>();
        for (int k = 0; k < cells.Count; k++)
        {
            bool known = trodden[cells[k]];
            if (toStream.v[cells[k]] >= 1.5f) line.Add(land.At(cells[k]));
            bool wetFeet = toStream.v[cells[k]] < 1.5f;
            if (wetFeet || known && (k + 1 == cells.Count || trodden[cells[k + 1]]) || k + 1 == cells.Count)
            {
                Lay(line);
                line = wetFeet ? new List<Vector2>() : new List<Vector2> { land.At(cells[k]) };
            }
        }
        foreach (int c in cells) trodden[c] = true;
    }

    void Lay(List<Vector2> line)
    {
        if (line.Count < 3) return;
        for (int pass = 0; pass < 3; pass++)
        {
            var next = new List<Vector2> { line[0] };
            for (int k = 1; k < line.Count; k++)
            {
                next.Add(Vector2.Lerp(line[k - 1], line[k], 0.25f));
                next.Add(Vector2.Lerp(line[k - 1], line[k], 0.75f));
            }
            next.Add(line[line.Count - 1]);
            line = next;
        }
        for (int k = 1; k < line.Count - 1; k++) line[k] += 1.3f * new Vector2(RiverNoise.At(Seed + 51, line[k].x / 13f, line[k].y / 13f), RiverNoise.At(Seed + 52, line[k].x / 13f, line[k].y / 13f));
        var track = new GrownTrack { half = TrackHalf };
        foreach (var p in line)
            if (!river.WaterNear(p, 0f, 0.6f) && (track.line.Count == 0 || (track.line[track.line.Count - 1] - p).magnitude > 2.2f)) track.line.Add(p);
        if (track.line.Count > 2) grown.tracks.Add(track);
    }
}
