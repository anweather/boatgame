// Two parts of a chunk of broken cliffs made ready (CliffPiece): the dark core laid behind its coarsest skin, so that no light comes through the rock, on a wall of great plain faces only where the rock is whole all round it; and the turf slivers too small to be a patch, which such a wall drops (681).
using System.Collections.Generic;
using UnityEngine;

public sealed partial class CliffPiece
{
    const float LeastTurf = 3f;

    static void DropSmallTurfs(int points, int[] tris, Vector3[] ways, bool[] turfs)
    {
        var up = new int[points];
        for (int k = 0; k < points; k++) up[k] = k;
        int Root(int k)
        {
            while (up[k] != k) k = up[k] = up[up[k]];
            return k;
        }
        for (int k = 0; k < tris.Length; k++)
            if (turfs[k / 3]) up[Root(tris[k])] = Root(tris[k - k % 3]);
        var wide = new float[points];
        for (int f = 0; f < turfs.Length; f++)
            if (turfs[f]) wide[Root(tris[3 * f])] += 0.5f * ways[f].magnitude;
        for (int f = 0; f < turfs.Length; f++) turfs[f] &= wide[Root(tris[3 * f])] >= LeastTurf;
    }

    const int Asked = 5;
    const float Within = 0.9f;

    static readonly float[] Sunk = { 3.4f, 2.4f, 1.5f };

    public static Part Core(BrokenCliffs of, CliffKey key)
    {
        var (at, tris, _) = Skin(of, key, out _);
        return Core(of, at, tris);
    }

    public static Part Core(BrokenCliffs of, Vector3[] at, int[] tris)
    {
        var way = new Vector3[at.Length];
        for (int t = 0; t < tris.Length; t += 3)
        {
            var n = Vector3.Cross(at[tris[t + 1]] - at[tris[t]], at[tris[t + 2]] - at[tris[t]]);
            for (int c = 0; c < 3; c++) way[tris[t + c]] += n;
        }
        var seen = new BrokenCliffs.Seen();
        bool Whole(Vector3 p) => of.At(p, seen, out _) != RockSide.Air;
        bool WellInside(Vector3 a, Vector3 b, Vector3 c)
        {
            var outward = Vector3.Cross(b - a, c - a).normalized;
            for (int i = 0; i <= Asked; i++)
                for (int j = 0; j <= Asked - i; j++)
                {
                    var p = (a * i + b * j + c * (Asked - i - j)) / Asked;
                    if (!Whole(p + outward * Within) || !Whole(p - outward * Within)) return false;
                }
            return true;
        }
        var corners = new Corner[at.Length];
        var sunk = new bool[at.Length];
        for (int v = 0; v < at.Length; v++)
        {
            var n = way[v].normalized;
            corners[v] = new Corner { at = at[v], way = Packed(n), look = new Color32(0, 0, CliffPiece.Rock, 0) };
            foreach (float deep in Sunk)
            {
                if (!Whole(at[v] - n * deep) || !Whole(at[v] - n * (deep * 0.6f))) continue;
                corners[v].at = at[v] - n * deep;
                sunk[v] = true;
                break;
            }
        }
        var kept = new List<int>(tris.Length);
        for (int t = 0; t < tris.Length; t += 3)
        {
            int i = tris[t], j = tris[t + 1], k = tris[t + 2];
            if (!sunk[i] || !sunk[j] || !sunk[k]) continue;
            Vector3 a = corners[i].at, b = corners[j].at, c = corners[k].at;
            if (!Whole((a + b + c) / 3f) || !Whole((a + b) * 0.5f) || !Whole((b + c) * 0.5f) || !Whole((c + a) * 0.5f)) continue;
            if (of.Faced && !WellInside(a, b, c)) continue;
            kept.Add(i);
            kept.Add(j);
            kept.Add(k);
        }
        return new Part { corners = corners, tris = kept.ToArray(), curtain = kept.Count };
    }
}
