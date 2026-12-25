// The daylight in the cave and where it comes from (#1761), worked out before anything is drawn: what comes in at the mouth and is thrown from wall to wall and water, and what comes through the ice itself from the open air or the crevasse beside, losing red first, then green, with every metre. No lamp and no glow without a source: with the sky black everything here is nought.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public sealed class Daylight
{
    public Vector3 sunWay, sun, mean, rise;

    public Vector3 Sky(Vector3 d) => Vector3.Max(mean + rise * d.y, Vector3.zero);
}

public sealed class CaveLight
{
    public static readonly Vector3 Taken = new(0.26f, 0.058f, 0.026f), Wall = new(0.5f, 0.63f, 0.69f), Slot = new(0.8f, 0.87f, 0.9f), Milk = new(0.13f, 0.3f, 0.31f), OpenSea = new(0.05f, 0.09f, 0.12f);
    public const float WaterStep = 2f, Farthest = 34f, GridStep = 0.8f;
    const int Rounds = 7, Ways = 128, Through = 72;

    public readonly List<Vector3> at, ways;
    public readonly Vector3[][] falls, through;
    public readonly Vector3[] from;
    public readonly List<Vector2> water = new();
    public readonly float[] thinnest;

    readonly IceCave cave;
    readonly Daylight[] lights;
    readonly bool[] solid;
    readonly Vector3 lo = new(-62f, -6f, -30f);
    readonly int nx = 130, ny = 170, nz = 200;

    public CaveLight(IceCave cave, List<Vector3> at, List<Vector3> ways, List<int> tris, Daylight[] lights)
    {
        this.cave = cave;
        this.lights = lights;
        this.at = new List<Vector3>(at);
        this.ways = new List<Vector3>(ways);
        int skin = at.Count;
        for (float z = -30f; z < 104f; z += WaterStep)
            for (float x = -34f; x < 34f; x += WaterStep)
                if (cave.Off(new Vector3(x, 0.05f, z)) > 0.1f)
                {
                    water.Add(new Vector2(x, z));
                    this.at.Add(new Vector3(x, 0.02f, z));
                    this.ways.Add(Vector3.up);
                }
        solid = new bool[nx * ny * nz];
        Parallel.For(0, nz, k =>
        {
            for (int j = 0; j < ny; j++) for (int i = 0; i < nx; i++) solid[(k * ny + j) * nx + i] = cave.Off(lo + new Vector3(i + 0.5f, j + 0.5f, k + 0.5f) * GridStep) < 0f;
        });
        int n = this.at.Count, L = lights.Length;
        var rays = new Rays(at, tris, Enumerable.Range(0, tris.Count / 3).ToList());
        var hits = new int[n * Ways];
        var direct = new Vector3[L][];
        through = new Vector3[L][];
        falls = new Vector3[L][];
        var skies = new Vector3[L][];
        for (int l = 0; l < L; l++) (direct[l], through[l], skies[l]) = (new Vector3[n], new Vector3[n], new Vector3[n]);
        from = new Vector3[n];
        thinnest = new float[n];
        var waterAt = new Dictionary<(int, int), int>();
        for (int k = 0; k < water.Count; k++) waterAt[Cell(water[k].x, water[k].y)] = skin + k;
        Parallel.For(0, n, v =>
        {
            Vector3 p = this.at[v] + this.ways[v] * 0.05f, up = this.ways[v];
            var sky = new Vector3[L];
            for (int k = 0; k < Ways; k++)
            {
                var d = Around(up, v, k, Ways);
                float far = 400f, wet = d.y < -1e-3f && p.y > 0f ? -p.y / d.y : 1e9f;
                int hit = rays.Hit(p, d, ref far);
                if (hit >= 0 && far < wet) hits[v * Ways + k] = rays.mark[hit];
                else if (wet < 400f)
                {
                    var q = p + d * wet;
                    int w = On(q);
                    hits[v * Ways + k] = w >= 0 ? -2 - w : -1;
                    if (w < 0 && cave.front.Before(q) > 0f) for (int l = 0; l < L; l++) sky[l] += Vector3.Scale(OpenSea, lights[l].mean + lights[l].sun * Mathf.Max(0f, lights[l].sunWay.y)) + lights[l].Sky(Vector3.up) * 0.15f;
                }
                else
                {
                    hits[v * Ways + k] = -1;
                    if (Open(p + d * 2f, d, 140f)) for (int l = 0; l < L; l++) sky[l] += lights[l].Sky(d);
                }
            }
            for (int l = 0; l < L; l++)
            {
                float far = 500f, faces = Vector3.Dot(up, lights[l].sunWay);
                bool sunny = faces > 0f && rays.Hit(p, lights[l].sunWay, ref far, true) < 0 && Open(p + lights[l].sunWay * 2f, lights[l].sunWay, 200f);
                direct[l][v] = sky[l] / Ways + (sunny ? lights[l].sun * faces : Vector3.zero);
                skies[l][v] = sky[l] / Ways;
            }
            if (v < skin) Seep(v, p, up);
        });
        for (int round = 0; round < Rounds; round++)
        {
            bool final = round == Rounds - 1;
            for (int l = 0; l < L; l++)
            {
                var sent = new Vector3[n];
                for (int v = 0; v < n; v++) sent[v] = Vector3.Scale(v < skin ? Wall : Milk, round == 0 ? direct[l][v] : direct[l][v] + falls[l][v] - skies[l][v]) + through[l][v];
                var next = new Vector3[n];
                int light = l;
                Parallel.For(0, n, v =>
                {
                    var sum = Vector3.zero;
                    var way = Vector3.zero;
                    for (int k = 0; k < Ways; k++)
                    {
                        int h = hits[v * Ways + k];
                        var seen = h >= 0 ? (sent[tris[3 * h]] + sent[tris[3 * h + 1]] + sent[tris[3 * h + 2]]) / 3f : h <= -2 ? sent[-2 - h] : Vector3.zero;
                        sum += seen;
                        if (final && light == L - 1) way += Around(this.ways[v], v, k, Ways) * (h == -1 ? 0.62f : seen.y);
                    }
                    next[v] = sum / Ways + skies[light][v];
                    if (final && light == L - 1) from[v] = way.sqrMagnitude > 1e-12f ? way.normalized : this.ways[v];
                });
                falls[l] = next;
            }
        }
        for (int v = 0; v < skin; v++)
        {
            float under = Mathf.Exp(1.5f * Mathf.Min(0f, at[v].y));
            for (int l = 0; l < L; l++) (falls[l][v], through[l][v]) = (falls[l][v] * under, through[l][v] * under);
        }
        var beside = new List<int>[skin];
        for (int v = 0; v < skin; v++) beside[v] = new List<int>();
        for (int t = 0; t < tris.Count; t += 3)
            for (int c = 0; c < 3; c++) beside[tris[t + c]].Add(tris[t + (c + 1) % 3]);
        for (int l = 0; l < L; l++)
            foreach (var field in new[] { falls[l], through[l] })
                for (int pass = 0; pass < 3; pass++)
                {
                    var was = (Vector3[])field.Clone();
                    Parallel.For(0, skin, v => { if (beside[v].Count > 0) field[v] = was[v] * 0.4f + beside[v].Aggregate(Vector3.zero, (a, b) => a + was[b]) * (0.6f / beside[v].Count); });
                }

        int On(Vector3 q)
        {
            var (i, j) = Cell(q.x, q.z);
            for (int k = 0; k < 9; k++) if (waterAt.TryGetValue((i + (k + 1) % 3 - 1, j + (k / 3 + 1) % 3 - 1), out int w)) return w;
            return -1;
        }
        void Seep(int v, Vector3 p, Vector3 up)
        {
            float least = Farthest;
            var sum = new Vector3[L];
            for (int k = 0; k < Through; k++)
            {
                var d = Around(-up, v + 7919, k, Through);
                float far = 0.8f;
                var q = p;
                while (far < Farthest && Stone(q = p + d * far)) far += GridStep * 0.7f;
                if (far >= Farthest || q.y < 0f || cave.Hollow(q) > -0.4f) continue;
                least = Mathf.Min(least, far);
                var kept = new Vector3(Mathf.Exp(-Taken.x * far), Mathf.Exp(-Taken.y * far), Mathf.Exp(-Taken.z * far));
                var outside = Outside(q, d, v * Through + k);
                for (int l = 0; l < L; l++) sum[l] += Vector3.Scale(kept, outside[l]);
            }
            thinnest[v] = least;
            for (int l = 0; l < L; l++) through[l][v] = sum[l] / Through;
        }
    }

    static (int, int) Cell(float x, float z) => (Mathf.RoundToInt((x + 34f) / WaterStep), Mathf.RoundToInt((z + 30f) / WaterStep));

    bool Stone(Vector3 p)
    {
        var u = (p - lo) / GridStep;
        int i = Mathf.FloorToInt(u.x), j = Mathf.FloorToInt(u.y), k = Mathf.FloorToInt(u.z);
        if (j < 0 || k >= nz) return true;
        if (j >= ny || k < 0) return false;
        i = Mathf.Clamp(i, 0, nx - 1);
        return solid[(k * ny + j) * nx + i];
    }

    bool Open(Vector3 p, Vector3 d, float far)
    {
        for (float t = 0f; t < far; t += GridStep) if (Stone(p + d * t)) return false;
        return true;
    }

    Vector3[] Outside(Vector3 p, Vector3 d, int salt)
    {
        var got = new Vector3[lights.Length];
        var share = Vector3.one;
        for (int bounce = 0; bounce < 8; bounce++)
        {
            float t = 0f;
            bool met = false;
            while (t < 170f && !(met = Stone(p + d * t)))
            {
                t += GridStep;
                if (p.y + d.y * t < 0f) break;
            }
            var q = p + d * Mathf.Max(0f, t - GridStep);
            if (!met)
            {
                for (int l = 0; l < lights.Length; l++) got[l] += Vector3.Scale(share, d.y > 0f ? lights[l].Sky(d) : lights[l].Sky(Vector3.up) * 0.2f);
                return got;
            }
            share = Vector3.Scale(share, Slot);
            float left = Stone(q + Vector3.left) ? 1f : 0f, right = Stone(q + Vector3.right) ? 1f : 0f, back = Stone(q + Vector3.forward) ? 1f : 0f, under = Stone(q + Vector3.down) ? 1f : 0f;
            var n = new Vector3(left - right, 0.3f * under, -back);
            n = n.sqrMagnitude > 0.01f ? n.normalized : -d;
            for (int l = 0; l < lights.Length; l++)
            {
                float faces = Vector3.Dot(n, lights[l].sunWay);
                if (faces > 0f && Open(q + n * 0.8f, lights[l].sunWay, 170f)) got[l] += Vector3.Scale(share, lights[l].sun) * faces;
            }
            d = Around(n, salt, bounce, 8);
            p = q + n * 0.5f;
        }
        return got;
    }

    static Vector3 Around(Vector3 up, int who, int k, int of)
    {
        float a = (Seeded.Unit(17620, who, 0) + k * 0.61803398875f) % 1f * 2f * Mathf.PI, r2 = ((k + 0.5f) / of + Seeded.Unit(17621, who, 1)) % 1f, r = Mathf.Sqrt(r2);
        Vector3 side = Vector3.Cross(up, Mathf.Abs(up.y) < 0.9f ? Vector3.up : Vector3.right).normalized, other = Vector3.Cross(up, side);
        return side * (r * Mathf.Cos(a)) + other * (r * Mathf.Sin(a)) + up * Mathf.Sqrt(Mathf.Max(0f, 1f - r2));
    }
}
