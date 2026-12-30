// Flat grey sheets on the turf (#1770): `sheets <key ...>` raises worn islands of world 1 and says how much of the rock's skin lies on the hill's own old ground, no steeper than turf stands, and is painted as rock: as steep turf, as a speck or a rim, and as fallen stone.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public static class Sheets
{
    const float OnTheGround = 0.3f, TurfStands = 0.58f, Seen = 2f;

    public static void Said(RaisedIsland island, IBrokenRock rock, int key, string kind)
    {
        var cliffs = rock is JoinedRock joined ? (joined.cliffs as IslandCliffs)?.cliffs : (rock as IslandCliffs)?.cliffs;
        if (cliffs == null) return;
        var sums = new double[4];
        int many = 0;
        const int Level = CliffKey.Near;
        Parallel.ForEach(BrokenSkin.Chunks(cliffs, CliffKey.CellOf(Level)), new ParallelOptions { MaxDegreeOfParallelism = 4 }, c =>
        {
            var (at, tris, faces) = CliffPiece.Skin(cliffs, new CliffKey(Level, c.x, c.y, c.z), out _);
            var up = Enumerable.Range(0, at.Length).ToArray();
            int Root(int k) { while (up[k] != k) k = up[k] = up[up[k]]; return k; }
            var areas = new double[faces.Length];
            var mine = new double[4];
            for (int f = 0; f < faces.Length; f++)
            {
                Vector3 a = at[tris[3 * f]], b = at[tris[3 * f + 1]], d = at[tris[3 * f + 2]], n = Vector3.Cross(b - a, d - a);
                float area = n.magnitude * 0.5f, high = n.normalized.y;
                bool On(Vector3 p) => Mathf.Abs(p.y - cliffs.Drawn(p.x, p.z)) < OnTheGround;
                if (!On(a) || !On(b) || !On(d) || high <= TurfStands || Mathf.Min(a.y, Mathf.Min(b.y, d.y)) < 4.6f) continue;
                mine[3] += area;
                if (CliffPiece.Turfed(cliffs, faces[f], n.normalized)) continue;
                mine[faces[f].side == RockSide.Heap ? 2 : faces[f].side == RockSide.Ground ? 0 : 1] += area;
                areas[f] = area;
                up[Root(tris[3 * f + 1])] = up[Root(tris[3 * f + 2])] = Root(tris[3 * f]);
            }
            var wide = new Dictionary<int, double>();
            for (int f = 0; f < faces.Length; f++)
                if (areas[f] > 0) wide[Root(tris[3 * f])] = wide.GetValueOrDefault(Root(tris[3 * f])) + areas[f];
            lock (sums)
            {
                for (int k = 0; k < 4; k++) sums[k] += mine[k];
                many += wide.Values.Count(w => w > Seen);
            }
        });
        Console.WriteLine($"{key} {kind}: {many} sheets over {Seen} m2; grey on old ground: as steep turf {sums[0]:0} m2, as a speck or rim {sums[1]:0} m2, as fallen stone {sums[2]:0} m2, of {sums[3]:0} m2 of old ground in the rock's squares");
    }
}
