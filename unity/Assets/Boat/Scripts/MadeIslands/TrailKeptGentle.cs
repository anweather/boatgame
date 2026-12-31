using System;
using System.Collections.Generic;
using UnityEngine;

// A worn island's footpath held to the ledge it was found on (#1770): the way up is found no steeper than a body walks, but its line is then rounded and let wander, and on a steep hill a metre aside is a rock face. So the way as it was found is followed, hairpins and all, and wanders with the line only as far as it climbs no harder than Climbs.
public static class TrailKeptGentle
{
    const float Every = 1f, Climbs = 0.68f, Back = 0.6f, Least = 0.2f;
    const float Ahead = 9f;
    const int Beside = 4, Rounds = 14;

    struct Dot
    {
        public Vector2 at, way;
        public float stays;
        public bool own;
    }

    static Vector2 Nearest(List<Vector2> line, Vector2 p, ref float from)
    {
        var best = line[^1];
        float least = float.MaxValue, gone = 0f, found = from;
        for (int k = 1; k < line.Count; k++)
        {
            Vector2 a = line[k - 1], ab = line[k] - a;
            float length = ab.magnitude, on = Mathf.Clamp(Vector2.Dot(p - a, ab) / Mathf.Max(length, 1e-3f), Mathf.Clamp(from - gone, 0f, length), length);
            bool open = gone + length >= from && gone <= from + Ahead;
            var q = a + ab * (on / Mathf.Max(length, 1e-3f));
            if (open && (q - p).sqrMagnitude < least) (least, best, found) = ((q - p).sqrMagnitude, q, gone + on);
            gone += length;
        }
        from = found;
        return best;
    }

    static List<Dot> Dots(List<Vector2> line, List<Vector3> way)
    {
        var dots = new List<Dot> { new() { at = line[0], way = line[0], stays = 1f, own = true } };
        float from = 0f;
        for (int k = 1; k < way.Count; k++)
        {
            Vector2 a = new(way[k - 1].x, way[k - 1].z), b = new(way[k].x, way[k].z);
            int parts = Mathf.Max(1, Mathf.CeilToInt((b - a).magnitude / Every));
            for (int s = 1; s <= parts; s++)
            {
                var p = Vector2.Lerp(a, b, s / (float)parts);
                dots.Add(new Dot { at = Nearest(line, p, ref from), way = p, stays = 1f, own = dots.Count % 3 == 0 });
            }
        }
        var last = dots[^1];
        (last.at, last.own) = (line[^1], true);
        dots[dots.Count - 1] = last;
        return dots;
    }

    static Vector2 On(in Dot d) => Vector2.Lerp(d.way, d.at, d.stays);

    public static List<Vector2> Kept(List<Vector2> line, List<Vector3> way, Func<Vector2, float> height)
    {
        var dots = Dots(line, way);
        if (Steep(dots, height).Count == 0) return line;
        for (int round = 0; round < Rounds; round++)
        {
            var steep = Steep(dots, height);
            if (steep.Count == 0) break;
            foreach (int k in steep)
            {
                var d = dots[k];
                d.stays *= Back;
                dots[k] = d;
            }
        }
        var kept = new List<Vector2>();
        for (int k = 0; k < dots.Count; k++)
            if ((dots[k].own || dots[k].stays < 1f) && (kept.Count == 0 || (On(dots[k]) - kept[^1]).sqrMagnitude > Least * Least)) kept.Add(On(dots[k]));
        return kept;
    }

    static SortedSet<int> Steep(List<Dot> dots, Func<Vector2, float> height)
    {
        var steep = new SortedSet<int>();
        for (int k = 1; k < dots.Count; k++)
        {
            Vector2 a = On(dots[k - 1]), b = On(dots[k]);
            if (Mathf.Abs(height(b) - height(a)) <= Climbs * Mathf.Max(0.3f, (b - a).magnitude)) continue;
            for (int o = Mathf.Max(1, k - Beside); o < Mathf.Min(dots.Count - 1, k + Beside); o++) steep.Add(o);
        }
        return steep;
    }
}
