using System.Collections.Generic;
using UnityEngine;

// Where an island's ground must be taken out further than its steep squares say (#1770): rock beside a taller cliff can be carved deeper than the hole over it was cut, and one then looks in under the edge of the turf and out through the hill. Square after square beside the hole is taken out until the hole's edge stands on whole rock, wherever the island says it may (CliffsAsked.closes); nobody else pays for it.
public static class HoleEdges
{
    const int Rounds = 12, Along = 8;
    const float Inside = 0.06f;

    static readonly float[] Depths = { 0.6f, 1.2f, 2f, 3f, 4.5f, 6f, 8f, 10.5f, 13f, 16f, 20f, 24f };
    static readonly (int x, int z)[] Beside = { (1, 0), (-1, 0), (0, 1), (0, -1) };

    public static void Close(BrokenCliffs of, System.Func<Vector2, bool> may, List<int> grown)
    {
        var asked = new HashSet<int>();
        for (int k = 0; k < of.hole.Length; k++)
            if (of.hole[k]) Round(of, k, may, asked);
        for (int round = 0; round < Rounds && asked.Count > 0; round++)
        {
            var all = new List<int>(asked);
            all.Sort();
            var opens = new bool[all.Count];
            LowWork.For(0, all.Count, a => opens[a] = System.Array.Exists(Beside, to => Opens(of, all[a], to.x, to.z)));
            var next = new List<int>();
            for (int a = 0; a < opens.Length; a++)
                if (opens[a]) next.Add(all[a]);
            foreach (int k in next) of.hole[k] = true;
            grown.AddRange(next);
            asked.Clear();
            foreach (int k in next) Round(of, k, may, asked);
        }
    }

    static void Round(BrokenCliffs of, int hole, System.Func<Vector2, bool> may, HashSet<int> into)
    {
        int q = of.n - 1, i = hole % q, j = hole / q;
        foreach (var (x, z) in Beside)
        {
            int a = i + x, b = j + z;
            if (a > 0 && b > 0 && a < q - 1 && b < q - 1 && !of.hole[b * q + a] && may(new Vector2((a + 0.5f) * of.step - of.half, (b + 0.5f) * of.step - of.half))) into.Add(b * q + a);
        }
    }

    static bool Opens(BrokenCliffs of, int square, int x, int z)
    {
        int q = of.n - 1, i = square % q, j = square / q;
        if (!of.hole[(j + z) * q + i + x]) return false;
        var seen = new BrokenCliffs.Seen();
        for (int s = 0; s < Along; s++)
        {
            float along = (s + 0.5f) / Along, u = x > 0 ? 1f - Inside : x < 0 ? Inside : along, v = z > 0 ? 1f - Inside : z < 0 ? Inside : along;
            if (Carved(of, (i + u) * of.step - of.half, (j + v) * of.step - of.half, seen)) return true;
        }
        return false;
    }

    static bool Carved(BrokenCliffs of, float x, float z, BrokenCliffs.Seen seen)
    {
        float ground = of.Drawn(x, z);
        foreach (float deep in Depths)
            if (of.At(new Vector3(x, ground - deep, z), seen, out _) == RockSide.Air) return true;
        return false;
    }
}
