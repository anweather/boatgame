// What can be seen from where in the city under the sea (brief 329), so that the page never draws what rock hides: the quarter cut into boxes of eight metres, and for every box one can be in, a bit for every box that holds something, set when any of a few lines between them goes clear of the rock (worn down a little, so that a crack never hides a thing), with the boxes beside it told too.
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public sealed class Sight
{
    public const float Box = 8f, Reach = 84f;
    public readonly int nx, ny, nz;
    readonly DeepField field;
    public readonly bool[] held;

    public Sight(DeepField field)
    {
        this.field = field;
        var size = DeepRock.Hi - DeepRock.Lo;
        nx = Mathf.CeilToInt(size.x / Box);
        ny = Mathf.CeilToInt(-DeepRock.Lo.y / Box);
        nz = Mathf.CeilToInt(size.z / Box);
        held = new bool[nx * ny * nz];
    }

    public int Of(Vector3 p)
    {
        var q = (p - DeepRock.Lo) / Box;
        return (Mathf.Clamp(Mathf.FloorToInt(q.z), 0, nz - 1) * ny + Mathf.Clamp(Mathf.FloorToInt(q.y), 0, ny - 1)) * nx + Mathf.Clamp(Mathf.FloorToInt(q.x), 0, nx - 1);
    }

    bool Clear(Vector3 a, Vector3 b)
    {
        float whole = (b - a).magnitude, t = 0.2f;
        var way = (b - a) / whole;
        while (t < whole)
        {
            float d = field.Rock(a + way * t) + 0.55f;
            if (d < 0.05f) return false;
            t += Mathf.Max(d * 0.9f, 0.25f);
        }
        return true;
    }

    List<Vector3> Places(int box, bool any)
    {
        var lo = DeepRock.Lo + new Vector3(box % nx, box / nx % ny, box / nx / ny) * Box;
        var free = new List<(float d, Vector3 p)>();
        for (int k = 0; k < 5; k++)
            for (int j = 0; j < 5; j++)
                for (int i = 0; i < 5; i++)
                {
                    var p = lo + new Vector3(0.4f + 1.8f * i, 0.4f + 1.8f * j, 0.4f + 1.8f * k);
                    float d = field.Rock(p);
                    if (d > (any ? 0.25f : -0.3f)) free.Add((d, p));
                }
        if (free.Count <= 9) return free.Select(f => f.p).ToList();
        var kept = new List<Vector3>();
        for (int i = 0; i < 9; i++) kept.Add(free[(i * 37 + 5) % free.Count].p);
        return kept;
    }

    public byte[] Told(out int from, out float share)
    {
        int n = nx * ny * nz, wide = (n + 7) / 8;
        var places = new List<Vector3>[n];
        var goals = new List<Vector3>[n];
        Parallel.For(0, n, i =>
        {
            places[i] = Places(i, true);
            goals[i] = held[i] ? Places(i, false) : new List<Vector3>();
        });
        var seen = new bool[n][];
        Parallel.For(0, n, a =>
        {
            seen[a] = new bool[n];
            if (places[a].Count == 0) return;
            for (int b = 0; b < n; b++)
            {
                if (goals[b].Count == 0) continue;
                var d = new Vector3(Mathf.Abs(a % nx - b % nx) - 1, Mathf.Abs(a / nx % ny - b / nx % ny) - 1, Mathf.Abs(a / nx / ny - b / nx / ny) - 1);
                if (Vector3.Max(d, Vector3.zero).magnitude * Box > Reach) continue;
                if (Mathf.Max(d.x, Mathf.Max(d.y, d.z)) <= 0f) { seen[a][b] = true; continue; }
                foreach (var p in places[a])
                {
                    foreach (var q in goals[b]) if (Clear(p, q)) { seen[a][b] = true; break; }
                    if (seen[a][b]) break;
                }
            }
        });
        var bits = new byte[n * wide];
        int[] ways = { 1, -1, nx, -nx, nx * ny, -nx * ny };
        long set = 0, whole = 0;
        from = 0;
        for (int a = 0; a < n; a++)
        {
            if (places[a].Count == 0) continue;
            from++;
            for (int b = 0; b < n; b++)
            {
                if (goals[b].Count == 0) continue;
                whole++;
                bool sees = seen[a][b];
                foreach (int w in ways) sees |= a + w >= 0 && a + w < n && places[a + w].Count > 0 && seen[a + w][b];
                if (!sees) continue;
                set++;
                bits[a * wide + b / 8] |= (byte)(1 << (b & 7));
            }
        }
        share = set / (float)whole;
        return bits;
    }
}
