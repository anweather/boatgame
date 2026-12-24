using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Two of the islands' plants mended for eyes a hand's breadth off, which the game's own do not meet: the five-cornered scraps of a snail's trail are taken from the bitten caps (page/snails.js lays a ribbon in their place), and of the ring flower's flat discs every third is turned up to face somebody, on a stalk that can be seen.
public static class Mended
{
    public static void All(List<Stand> stands)
    {
        foreach (var s in stands)
        {
            if (s.name is "SmallCaps 0" or "SmallCaps 1") s.levels[0] = (NoScraps(s.levels[0].shape), s.levels[0].to);
            if (s.name.StartsWith("RingFlower", System.StringComparison.Ordinal)) for (int l = 0; l < s.levels.Count; l++) s.levels[l] = (Upright(s.levels[l].shape), s.levels[l].to);
        }
    }

    static ForestShapes.Shape Copied(ForestShapes.Shape s, System.Func<int, bool> kept)
    {
        var made = new ForestShapes.Shape();
        made.verts.AddRange(s.verts);
        made.normals.AddRange(s.normals);
        made.colors.AddRange(s.colors);
        made.sway.AddRange(s.sway);
        for (int t = 0; t < s.tris.Count; t += 3) if (kept(t)) made.tris.AddRange(new[] { s.tris[t], s.tris[t + 1], s.tris[t + 2] });
        return made;
    }

    static ForestShapes.Shape NoScraps(ForestShapes.Shape s) => Copied(s, t => Enumerable.Range(0, 3).Any(k => s.verts[s.tris[t + k]].y > 0.03f || s.normals[s.tris[t + k]].y < 0.98f));

    static List<List<int>> Pieces(ForestShapes.Shape s)
    {
        var up = Enumerable.Range(0, s.verts.Count).ToArray();
        int Top(int i) => up[i] == i ? i : up[i] = Top(up[i]);
        for (int t = 0; t < s.tris.Count; t += 3)
        {
            up[Top(s.tris[t])] = Top(s.tris[t + 1]);
            up[Top(s.tris[t + 1])] = Top(s.tris[t + 2]);
        }
        return Enumerable.Range(0, s.verts.Count).GroupBy(Top).Select(g => g.ToList()).ToList();
    }

    static ForestShapes.Shape Upright(ForestShapes.Shape from)
    {
        var s = Copied(from, _ => true);
        var pieces = Pieces(s);
        Vector3 Middle(List<int> p) => p.Aggregate(Vector3.zero, (sum, v) => sum + s.verts[v]) / p.Count;
        var discs = pieces.Where(p => p.Count >= 5 && p.Average(v => s.normals[v].y) > 0.6f && p.Average(v => s.verts[v].y) > 0.15f && p.Max(v => (s.verts[v] - Middle(p)).magnitude) < 0.3f).ToList();
        for (int d = 0; d < discs.Count; d += 3)
        {
            var c = Middle(discs[d]);
            float rise = 0.1f + 0.04f * (d % 2), a = d * 2.1f + 0.7f;
            var turn = Quaternion.AngleAxis(58f, new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)));
            foreach (var stem in pieces.Where(p => !discs.Contains(p)))
                if (stem.Any(v => (s.verts[v] - c).magnitude < 0.05f))
                    foreach (int v in stem.Where(v => s.verts[v].y > c.y * 0.5f))
                    {
                        var off = s.verts[v] - new Vector3(c.x, s.verts[v].y, c.z);
                        s.verts[v] = new Vector3(c.x, s.verts[v].y + rise, c.z) + off * 1.9f;
                    }
            foreach (int v in discs[d])
            {
                s.verts[v] = c + Vector3.up * rise + turn * (s.verts[v] - c);
                s.normals[v] = turn * s.normals[v];
            }
        }
        return s;
    }
}
