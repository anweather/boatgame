using System.Collections.Generic;
using UnityEngine;

// The tops of what lies on a stall's counter (#578), read off the very shapes the stall is drawn from (See), and a sheet laid over them (Cloth): held up by what is highest, hanging over the edges in folds, for any city's stall. StallCloth throws it on and takes it off.
public sealed class StallTops
{
    public const int Across = 13, Deep = 9;
    const float Cell = 0.1f, Least = 0.6f, Most = 1.42f, Over = 0.02f, Hem = 0.26f, Slope = 1.1f;
    const int Half = 16, Size = Half * 2 + 1, Salt = 5791;

    readonly Vector2 at, side, facing;
    readonly float foot;
    readonly float[] top = new float[Size * Size];

    public StallTops(Vector2 at, Vector2 facing, float foot)
    {
        (this.at, this.facing, this.foot) = (at, facing.normalized, foot);
        side = new Vector2(this.facing.y, -this.facing.x);
    }

    public void See(Vector3 p)
    {
        float h = p.y - foot;
        if (h < Least || h > Most) return;
        var d = new Vector2(p.x, p.z) - at;
        int i = Mathf.RoundToInt(Vector2.Dot(d, side) / Cell) + Half, j = Mathf.RoundToInt(Vector2.Dot(d, facing) / Cell) + Half;
        if (i >= 0 && j >= 0 && i < Size && j < Size) top[j * Size + i] = Mathf.Max(top[j * Size + i], h);
    }

    public Vector3[] Cloth(int number)
    {
        var counter = Counter();
        if (counter.Count * Cell * Cell < 0.35f) return null;
        int x0 = Size, x1 = 0, z0 = Size, z1 = 0;
        foreach (int c in counter) (x0, x1, z0, z1) = (Mathf.Min(x0, c % Size), Mathf.Max(x1, c % Size), Mathf.Min(z0, c / Size), Mathf.Max(z1, c / Size));
        var cloth = new Vector3[Across * Deep];
        Hang(cloth, number, x0 - 0.5f, x1 + 0.5f, z0 - 0.5f, z1 + 0.5f, Tented(counter));
        return cloth;
    }

    List<int> Counter()
    {
        var best = new List<int>();
        var seen = new bool[top.Length];
        for (int c = 0; c < top.Length; c++)
        {
            if (seen[c] || top[c] <= 0f) continue;
            var part = new List<int> { c };
            seen[c] = true;
            for (int n = 0; n < part.Count; n++)
                foreach (int step in new[] { 1, -1, Size, -Size })
                {
                    int q = part[n] + step;
                    if (q < 0 || q >= top.Length || Mathf.Abs(q % Size - part[n] % Size) > 1 || seen[q] || top[q] <= 0f) continue;
                    seen[q] = true;
                    part.Add(q);
                }
            if (part.Count > best.Count) best = part;
        }
        return best;
    }

    float[] Tented(List<int> counter)
    {
        var held = new float[top.Length];
        foreach (int c in counter) held[c] = top[c];
        for (int pass = 0; pass < 12; pass++)
            for (int k = 0; k < held.Length; k++)
            {
                int c = pass % 2 == 0 ? k : held.Length - 1 - k;
                foreach (int step in new[] { 1, -1, Size, -Size })
                    if (c + step is >= 0 and var q && q < held.Length && Mathf.Abs(q % Size - c % Size) <= 1) held[c] = Mathf.Max(held[c], held[q] - Cell * Slope);
            }
        return held;
    }

    void Hang(Vector3[] cloth, int number, float x0, float x1, float z0, float z1, float[] held)
    {
        for (int j = 0; j < Deep; j++)
            for (int i = 0; i < Across; i++)
            {
                float u = Mathf.Clamp01((i - 1f) / (Across - 3f)), v = Mathf.Clamp01((j - 1f) / (Deep - 3f));
                float x = Mathf.Lerp(x0, x1, u), z = Mathf.Lerp(z0, z1, v), h = Height(held, x, z) + Over;
                float outX = i == 0 ? -1f : i == Across - 1 ? 1f : 0f, outZ = j == 0 ? -1f : j == Deep - 1 ? 1f : 0f;
                if (outX != 0f || outZ != 0f)
                {
                    float fold = Seeded.Unit(number * 64 + (outX != 0f ? j : i), outX != 0f ? 1 : 2, Salt);
                    h -= Hem * (0.75f + 0.5f * fold) * (outX != 0f && outZ != 0f ? 1.35f : 1f);
                    float away = 0.35f + 0.7f * fold;
                    (x, z) = (x + outX * away, z + outZ * away);
                }
                var p = at + side * ((x - Half) * Cell) + facing * ((z - Half) * Cell);
                cloth[j * Across + i] = new Vector3(p.x, foot + h, p.y);
            }
    }

    static float Height(float[] held, float x, float z)
    {
        float most = 0f;
        for (int j = Mathf.FloorToInt(z - 0.6f); j <= Mathf.CeilToInt(z + 0.6f); j++)
            for (int i = Mathf.FloorToInt(x - 0.6f); i <= Mathf.CeilToInt(x + 0.6f); i++)
                if (i >= 0 && j >= 0 && i < Size && j < Size) most = Mathf.Max(most, held[j * Size + i]);
        return most;
    }
}
