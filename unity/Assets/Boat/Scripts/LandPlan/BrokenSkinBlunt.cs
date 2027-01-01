// The skin of a wall of great plain faces with its teeth and torn points taken off (681, RockMasses.Faced): a point that stands out from the middle of those round it by more than an honest edge of rock would is drawn back toward them, a few times over, so a roof that ends between two rows of the grid is one line and a broken block has blunt corners. Points at the chunk's side lie in the middle of what crosses their cell and stay there, so neighbours join; where the rock ends against the ground it leaves, nothing is blunted, or one would fall through there.
using System;
using System.Collections.Generic;
using UnityEngine;

public sealed partial class BrokenSkin
{
    const int Blunts = 9;
    const float BluntFrom = 0.2f, BluntWhole = 0.42f, BluntMost = 0.6f;

    void Blunt()
    {
        var round = new List<int>[at.Count];
        void Beside(int a, int b)
        {
            var some = round[a] ??= new List<int>(8);
            if (!some.Contains(b)) some.Add(b);
        }
        for (int k = 0; k < tris.Count; k++)
        {
            int a = tris[k], b = tris[k - k % 3 + (k + 1) % 3];
            Beside(a, b);
            Beside(b, a);
        }
        var ends = new bool[at.Count];
        foreach (var (a, b) in CliffPiece.Open(tris.ToArray()).Keys) ends[a] = ends[b] = true;
        var moved = new Vector3[at.Count];
        for (int pass = 0; pass < Blunts; pass++)
        {
            for (int v = 0; v < moved.Length; v++)
            {
                moved[v] = at[v];
                if (round[v] == null || ends[v] || sides[v] || rims[v]) continue;
                var middle = Vector3.zero;
                foreach (int o in round[v]) middle += at[o];
                var off = middle / round[v].Count - at[v];
                moved[v] += off * (BluntMost * Mathf.Clamp01((off.magnitude / cell - BluntFrom) / (BluntWhole - BluntFrom)));
            }
            for (int v = 0; v < moved.Length; v++) at[v] = new Vector3(Snap(moved[v].x), Snap(moved[v].y), Snap(moved[v].z));
        }
    }

    bool Joint(int x, int z) => joints[z * S + x] || joints[z * S + x + 1] || joints[(z + 1) * S + x] || joints[(z + 1) * S + x + 1];

    static Vector3 Middle(Span<Vector3> hits, int count)
    {
        var sum = Vector3.zero;
        for (int k = 0; k < count; k++) sum += hits[k];
        return sum / count;
    }

    const int LeastStone = 10, LeastFilled = 18;

    bool Blunted(bool[] raw, int x, int y, int z)
    {
        int at = ((z + 1) * W + x + 1) * W + y + 1, stone = 0;
        if (joints[z * S + x]) return Tidy(raw, at);
        foreach (int to in beside)
            if (raw[at + to]) stone++;
        if (raw[at] ? stone == 6 : stone == 0) return raw[at];
        stone = 0;
        for (int k = 0; k < 27; k++)
            if (k != 13 && raw[at + (k % 3 - 1) + (k / 3 % 3 - 1) * W + (k / 9 - 1) * W * W]) stone++;
        return raw[at] ? stone >= LeastStone || stone > 1 && spares[z * S + x].Any : stone >= LeastFilled;
    }

    Vector3 Leaves(Vector3 rock, Vector3 air)
    {
        var way = Leaves(rock) + Leaves(air);
        var toward = (air - rock).normalized;
        return Vector3.Dot(way, toward) > 0.05f * way.magnitude ? way.normalized : toward;
    }

    Vector3 Leaves(Vector3 p)
    {
        int at = ((Mathf.RoundToInt(p.z / cell) - originZ + 1) * W + Mathf.RoundToInt(p.x / cell) - originX + 1) * W + Mathf.RoundToInt(p.y / cell) - originY + 1;
        var raw = mine.raw;
        var way = Vector3.zero;
        for (int k = 0; k < 27; k++)
        {
            int a = k / 3 % 3 - 1, b = k % 3 - 1, c = k / 9 - 1;
            if (raw[at + b + a * W + c * W * W]) way -= new Vector3(a, b, c) / Mathf.Max(1f, a * a + b * b + c * c);
        }
        return way;
    }
}
