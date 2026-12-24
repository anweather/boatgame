// What grows and lies about in the city under the sea, each a small shape made once and laid many times (brief 316): corals, sponges, anemones, weed, shells, jars, baskets, floats, fish and lamps, at two finenesses; a corner says how much of the thing's own colour it has and how far it gives to the water.
using System;
using System.Collections.Generic;
using UnityEngine;

public static partial class DeepShapes
{
    static float U(int seed, int i) => Seeded.Unit(seed, 32000 + i);

    static readonly Func<float, float> Still = _ => 0f;

    static Vector3[] Curve(Vector3 a, Vector3 way, float long_, Vector3 bend, int n)
    {
        var line = new Vector3[n];
        for (int i = 0; i < n; i++)
        {
            float t = i / (n - 1f);
            line[i] = a + way * (long_ * t) + bend * (t * t * long_);
        }
        return line;
    }

    static DeepShape Staghorn(int seed, bool fine)
    {
        var s = new DeepShape();
        int count = 0;
        void Branch(Vector3 at, Vector3 way, float long_, float thick, int deep)
        {
            int me = count++;
            var bend = new Vector3(U(seed, me * 5) - 0.5f, 0.35f, U(seed, me * 5 + 1) - 0.5f) * 0.5f;
            var line = Curve(at, way, long_, bend, fine ? 4 : 2);
            s.Tube(line, t => thick * (1f - 0.35f * t), fine ? 5 : 3, 0.85f, deep == 0 ? 0.55f : 0.05f, Still);
            if (deep == 0) return;
            int n = 2 + (U(seed, me * 5 + 2) > 0.45f ? 1 : 0);
            for (int i = 0; i < n; i++)
            {
                float a = (i + U(seed, me * 5 + 3)) * 2f * Mathf.PI / n;
                var next = ((line[^1] - line[^2]).normalized + new Vector3(Mathf.Cos(a), 0.25f, Mathf.Sin(a)) * 0.75f).normalized;
                Branch(line[^1], next, long_ * 0.74f, thick * 0.68f, deep - 1);
            }
        }
        for (int i = 0; i < (fine ? 6 : 5); i++)
        {
            float a = i * 1.047f + U(seed, 900 + i);
            Branch(new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * 0.12f, new Vector3(Mathf.Cos(a), 0.9f, Mathf.Sin(a)).normalized, 0.3f, 0.055f, fine ? 2 : 1);
        }
        return s;
    }

    static DeepShape Table(int seed, bool fine)
    {
        var s = new DeepShape();
        s.Tube(Curve(Vector3.down * 0.15f, Vector3.up, 0.55f, Vector3.zero, 3), t => 0.2f - 0.08f * t + 0.22f * t * t, fine ? 7 : 4, 0.6f, 0f, Still, false);
        int round = fine ? 30 : 16, rings = fine ? 6 : 2;
        for (int face = 0; face < 2; face++)
        {
            int first = s.at.Count;
            for (int j = 0; j <= rings; j++)
                for (int i = 0; i <= round; i++)
                {
                    float a = (i % round) * 2f * Mathf.PI / round, t = j / (float)rings, r = t * (0.85f + 0.22f * GorgeNoise.At(Mathf.Cos(a) * 1.7f, Mathf.Sin(a) * 1.7f, 0f, seed) + 0.1f * GorgeNoise.At(Mathf.Cos(a) * 5f, Mathf.Sin(a) * 5f, 1f, seed));
                    float y = 0.42f + 0.1f * t * t + 0.05f * GorgeNoise.At(Mathf.Cos(a) * r * 4f, 3f, Mathf.Sin(a) * r * 4f, seed) - face * 0.05f * (1.2f - t);
                    s.Corner(new Vector3(Mathf.Cos(a) * r, y, Mathf.Sin(a) * r), new Vector3(-Mathf.Cos(a) * 0.2f, face == 0 ? 1f : -1f, -Mathf.Sin(a) * 0.2f), face == 0 ? 0.66f + 0.2f * t : 0.38f, j == rings ? 0.35f : 0f, 0f);
                }
            for (int j = 0; j < rings; j++)
                for (int i = 0; i < round; i++)
                {
                    int a = first + j * (round + 1) + i;
                    s.faces.AddRange(new[] { a, a + 1, a + round + 1, a + 1, a + round + 2, a + round + 1 });
                }
        }
        return s;
    }

    static DeepShape Brain(int seed, bool fine)
    {
        var s = new DeepShape();
        s.Egg(new Vector3(0f, 0.08f, 0f), new Vector3(0.62f, 0.52f, 0.58f), fine ? 22 : 9, fine ? 13 : 5, 1f, 0f, 0f, d => 0.98f + 0.2f * GorgeNoise.At(d.x * 1.5f, d.y * 1.5f, d.z * 1.5f, seed + 2) + 0.07f * GorgeNoise.At(d.x * 3.4f, d.y * 3.4f, d.z * 3.4f, seed + 1));
        return s;
    }

    static float FanWide(float a, int seed) => (0.8f + 0.16f * GorgeNoise.Along(a * 2.3f, seed) + 0.09f * GorgeNoise.Along(a * 7f, seed + 1)) * (1f - 0.2f * a * a);

    static Vector3 OnFan(float a, float r, int seed)
    {
        float cup = 0.24f * r * r * (0.5f + 0.5f * Mathf.Cos(a)) + 0.05f * Mathf.Sin(a * 4f + seed) * r;
        return new Vector3(Mathf.Sin(a) * r, 0.13f + Mathf.Cos(a) * r * 0.98f, cup);
    }

    static float FanGives(Vector3 p) => 0.6f * Mathf.Pow(Mathf.Clamp01(p.y), 1.4f);

    static void Web(DeepShape s, int seed, int n, int m) => s.Sheet(n, m, 0f, (u, v) =>
    {
        float a = (u - 0.5f) * 2.7f, r = Mathf.Lerp(0.03f, FanWide(a, seed), v);
        var p = OnFan(a, r, seed);
        return (p, 0.72f + 0.28f * v, 0.25f * v * v, Mathf.Max(0.03f, FanGives(p)));
    });

    static DeepShape Fan(int seed, bool fine)
    {
        var s = new DeepShape();
        s.Tube(new[] { new Vector3(0f, -0.1f, 0f), new Vector3(0.015f, 0.04f, 0.01f), new Vector3(0f, 0.17f, 0f) }, t => 0.075f - 0.045f * Mathf.Sqrt(t), fine ? 7 : 4, 0.6f, 0f, Still, false);
        Web(s, seed, fine ? 16 : 8, fine ? 7 : 3);
        int veins = fine ? 9 : 3;
        for (int i = 0; i < veins; i++)
        {
            float a = ((i + 0.5f) / veins - 0.5f) * 2.3f + 0.12f * (U(seed, i) - 0.5f), long_ = FanWide(a, seed) * (0.62f + 0.3f * U(seed, 30 + i));
            var line = new Vector3[fine ? 5 : 3];
            for (int k = 0; k < line.Length; k++)
            {
                float t = k / (line.Length - 1f);
                line[k] = OnFan(a * Mathf.Pow(t, 0.45f), 0.02f + long_ * t, seed);
            }
            int first = s.at.Count;
            s.Tube(line, t => 0.022f * (1f - 0.75f * t), 3, 0.78f, 0f, Still, false);
            for (int k = first; k < s.at.Count; k++) s.tint[k] = new Color(s.tint[k].r, 0f, Mathf.Min(0.019f, FanGives(s.at[k])), 1f);
        }
        return s;
    }

    static DeepShape Sponge(int seed, bool fine)
    {
        var s = new DeepShape();
        int sides = fine ? 13 : 7;
        for (int i = 0; i < 5; i++)
        {
            float a = i * 1.257f + U(seed, i), high = (i == 0 ? 0.75f : 0.35f) + 0.55f * U(seed, 10 + i), r = 0.1f + 0.05f * U(seed, 20 + i), off = U(seed, 40 + i) * 6f;
            var foot = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * (i == 0 ? 0f : 0.21f);
            var way = (Vector3.up + foot * 0.9f).normalized;
            float Round(float t) => 1f + 0.07f * Mathf.Sin(t * 3f + off) + (fine ? 0.04f * Mathf.Sin(t * 5f + off) : 0f);
            if (fine) s.Turned(foot, way, sides, Round, (r * 1.15f, -0.08f, 0.55f, 0f), (r * 0.8f, high * 0.22f, 0.72f, 0f), (r * 1.06f, high * 0.58f, 0.86f, 0f), (r * 1.02f, high * 0.86f, 0.95f, 0.04f), (r * 0.98f, high * 0.97f, 1f, 0.12f), (r * 0.84f, high, 1f, 0.16f), (r * 0.7f, high * 0.965f, 0.74f, 0.04f), (r * 0.62f, high * 0.82f, 0.44f, 0f), (r * 0.45f, high * 0.55f, 0.2f, 0f), (0.01f, high * 0.5f, 0.14f, 0f));
            else s.Turned(foot, way, sides, Round, (r, -0.08f, 0.6f, 0f), (r * 1.04f, high * 0.6f, 0.86f, 0f), (r * 0.92f, high, 1f, 0.12f), (r * 0.66f, high * 0.93f, 0.55f, 0f), (0.01f, high * 0.6f, 0.2f, 0f));
        }
        return s;
    }

    static void Leaves(DeepShape s, int seed, int many, int n, int m, float thick)
    {
        for (int l = 0; l < many; l++)
        {
            float a0 = l * 2.4f + 0.7f * U(seed, l), share = l / (float)many, tilt = 0.22f + 0.62f * share, wide = 1.5f + 0.7f * U(seed, 20 + l), high = 0.66f - 0.26f * share + 0.12f * U(seed, 30 + l), off = U(seed, 40 + l) * 6f;
            s.Sheet(n, m, thick, (u, v) =>
            {
                float x = (u - 0.5f) * 2f, round = 1f - 0.34f * x * x * v, ruff = Mathf.Sin(u * 11f + off) * 0.065f * v * v;
                float a = a0 + x * wide * (0.35f + 0.25f * v), r = 0.07f + (0.62f * tilt * v + 0.16f * v * v) * round + ruff;
                return (new Vector3(Mathf.Cos(a) * r, -0.06f + high * v * (1.05f - 0.42f * tilt * v) * round + ruff * 0.5f, Mathf.Sin(a) * r), 0.46f + 0.5f * v, v > 0.95f ? 0.42f : 0f, 0f);
            });
        }
    }

    static DeepShape Lettuce(int seed, bool fine)
    {
        var s = new DeepShape();
        if (fine) s.Egg(new Vector3(0f, -0.02f, 0f), new Vector3(0.17f, 0.13f, 0.17f), 8, 5, 0.5f, 0f, 0f);
        Leaves(s, seed, fine ? 8 : 7, fine ? 9 : 4, fine ? 5 : 2, fine ? 0.026f : 0f);
        return s;
    }

    static DeepShape Anemone(int seed, bool fine)
    {
        var s = new DeepShape();
        s.Tube(Curve(Vector3.down * 0.1f, Vector3.up, 0.42f, Vector3.zero, 3), t => 0.36f + 0.1f * t, fine ? 10 : 6, 0.6f, 0f, Still);
        int n = fine ? 64 : 18;
        for (int i = 0; i < n; i++)
        {
            float a = i * 2.4f, r = 0.44f * Mathf.Sqrt((i + 0.5f) / n);
            var foot = new Vector3(Mathf.Cos(a) * r, 0.32f, Mathf.Sin(a) * r);
            s.Tube(Curve(foot, (Vector3.up + foot * 1.8f).normalized, 0.34f + 0.2f * U(seed, i), foot * 0.5f, fine ? 4 : 2), t => 0.032f * (1f - 0.3f * t) * (n < 30 ? 1.9f : 1f), 3, 0.95f, 0.8f, t => 0.55f * t);
        }
        return s;
    }

    static DeepShape Weed(int seed, bool fine)
    {
        var s = new DeepShape();
        for (int i = 0; i < (fine ? 16 : 7); i++)
        {
            float a = i * 2.4f, r = 0.25f * Mathf.Sqrt(i / 16f), high = 0.35f + 0.5f * U(seed, i), w = 0.035f * (fine ? 1f : 1.7f);
            var foot = new Vector3(Mathf.Cos(a) * r, -0.05f, Mathf.Sin(a) * r);
            var side = new Vector3(Mathf.Cos(a * 1.7f), 0f, Mathf.Sin(a * 1.7f)) * w;
            int first = s.at.Count, m = fine ? 4 : 2;
            for (int j = 0; j <= m; j++)
            {
                float t = j / (float)m;
                var p = foot + new Vector3(foot.x * t, high * t, foot.z * t);
                for (int k = -1; k <= 1; k += 2) s.Corner(p + side * k * (1f - 0.8f * t * t), Vector3.up + side * 10f, 0.55f + 0.45f * t, 0.1f * t, 0.6f * t * t);
            }
            for (int j = 0; j < m; j++) s.faces.AddRange(new[] { first + j * 2, first + j * 2 + 1, first + j * 2 + 2, first + j * 2 + 1, first + j * 2 + 3, first + j * 2 + 2 });
        }
        return s;
    }

    static DeepShape Kelp(int seed, bool fine)
    {
        var s = new DeepShape();
        int leaves = fine ? 40 : 18;
        s.Tube(Curve(Vector3.zero, Vector3.up, 1f, Vector3.zero, fine ? 9 : 5), t => 0.002f, 3, 0.6f, 0f, t => t);
        for (int i = 0; i < leaves; i++)
        {
            float t = (i + 0.7f) / leaves, a = i * 2.4f + U(seed, i), long_ = 0.125f * (0.7f + 0.6f * U(seed, 40 + i)), w = fine ? 0.018f : 0.028f;
            var foot = Vector3.up * t;
            var way = new Vector3(Mathf.Cos(a), 0.9f, Mathf.Sin(a)).normalized;
            var side = Vector3.Cross(way, Vector3.up).normalized * w;
            int first = s.at.Count;
            for (int j = 0; j < 4; j++)
            {
                float u = j / 3f, wide = j == 0 ? 0.25f : j == 3 ? 0.15f : 1f;
                var p = foot + way * (long_ * u) + Vector3.down * (0.045f * u * u);
                s.Corner(p - side * wide, Vector3.up * 0.6f + side * 20f, 0.7f + 0.3f * u, 0.15f, t);
                s.Corner(p + side * wide, Vector3.up * 0.6f - side * 20f, 0.95f, 0.15f, t);
            }
            for (int j = 0; j < 3; j++) s.faces.AddRange(new[] { first + j * 2, first + j * 2 + 1, first + j * 2 + 2, first + j * 2 + 1, first + j * 2 + 3, first + j * 2 + 2 });
        }
        return s;
    }

    static DeepShape Speck(string name, DeepShape far)
    {
        var s = new DeepShape();
        void Blade(Vector3 foot, Vector3 tip, Vector3 side, float gives)
        {
            int a = s.Corner(foot - side, Vector3.Cross(tip - foot, side) + Vector3.up * 0.3f, 0.6f, 0f, 0f);
            s.Corner(foot + side, Vector3.Cross(tip - foot, side) + Vector3.up * 0.3f, 0.6f, 0f, 0f);
            s.Corner(tip, Vector3.up, 1f, 0.2f, gives);
            s.faces.AddRange(new[] { a, a + 1, a + 2 });
        }
        Vector3 Round(float a, float r, float y) => new(Mathf.Cos(a) * r, y, Mathf.Sin(a) * r);
        int seed = name.EndsWith("1") ? 32131 : 32100;
        if (name.StartsWith("fan"))
        {
            Web(s, seed, 5, 2);
            Blade(new Vector3(0f, -0.1f, 0f), new Vector3(0f, 0.2f, 0f), new Vector3(0.05f, 0f, 0f), 0f);
        }
        else if (name.StartsWith("staghorn"))
            for (int i = 0; i < 9; i++)
            {
                Vector3 foot = Round(i * 2.4f, 0.06f, 0f), tip = Round(i * 2.4f, 0.2f + 0.36f * U(1, i), 0.42f + 0.36f * U(2, i)), side = Round(i * 2.4f + 1.57f, 0.045f, 0f);
                int k = s.Corner(foot - side, Round(i * 2.4f, 0.6f, 0.6f), 0.55f, 0f, 0f);
                s.Corner(foot + side, Round(i * 2.4f, 0.6f, 0.6f), 0.55f, 0f, 0f);
                s.Corner(tip - side * 0.8f, Round(i * 2.4f - 0.7f, 0.4f, 0.8f), 0.95f, 0.35f, 0f);
                s.Corner(tip + side * 0.8f, Round(i * 2.4f + 0.7f, 0.4f, 0.8f), 0.95f, 0.35f, 0f);
                s.faces.AddRange(new[] { k, k + 1, k + 2, k + 1, k + 3, k + 2 });
            }
        else if (name.StartsWith("table") || name.StartsWith("brain"))
        {
            bool flat = name.StartsWith("table");
            int n = flat ? 9 : 7, mid = s.Corner(Vector3.up * (flat ? 0.44f : 0.6f), Vector3.up, 0.9f, 0f, 0f), first = s.at.Count;
            for (int j = 0; j < 2; j++)
                for (int i = 0; i < n; i++)
                {
                    float a = i * 2f * Mathf.PI / n, r = flat ? j == 0 ? 0.92f : 0.1f : j == 0 ? 0.5f : 0.58f;
                    s.Corner(Round(a, r, flat ? j == 0 ? 0.5f : 0f : j == 0 ? 0.42f : -0.1f), Round(a, flat ? 0.2f : 0.8f, flat ? 1f : 0.6f - j * 0.6f), j == 0 ? 0.95f : 0.55f, 0f, 0f);
                }
            for (int i = 0; i < n; i++)
            {
                int a = first + i, b = first + (i + 1) % n;
                s.faces.AddRange(new[] { mid, a, b, a, b, a + n, b, b + n, a + n });
            }
        }
        else if (name.StartsWith("lettuce")) Leaves(s, seed + 93, 5, 3, 1, 0f);
        else if (name.StartsWith("sponge"))
            for (int i = 0; i < 4; i++)
            {
                var foot = i == 0 ? Vector3.zero : Round(i * 1.9f, 0.2f, 0f);
                float high = 0.6f + 0.45f * U(3, i);
                s.Turned(foot, (Vector3.up + foot * 0.9f).normalized, 5, _ => 1f, (0.11f, -0.06f, 0.6f, 0f), (0.13f, high, 1f, 0.1f), (0.01f, high * 0.8f, 0.24f, 0f));
            }
        else return far;
        return s;
    }

    public static List<(string name, DeepShape near, DeepShape far, DeepShape speck)> All()
    {
        var all = new List<(string, DeepShape, DeepShape, DeepShape)>();
        void Add(string name, Func<bool, DeepShape> made)
        {
            var far = made(false);
            all.Add((name, made(true), far, Speck(name, far)));
        }
        for (int v = 0; v < 2; v++)
        {
            int seed = 32100 + v * 31;
            Add("staghorn" + v, f => Staghorn(seed, f));
            Add("table" + v, f => Table(seed, f));
            Add("brain" + v, f => Brain(seed, f));
            Add("fan" + v, f => Fan(seed, f));
            Add("sponge" + v, f => Sponge(seed, f));
            Add("lettuce" + v, f => Lettuce(seed, f));
            Add("weed" + v, f => Weed(seed, f));
        }
        Add("anemone", f => Anemone(32200, f));
        Add("kelp", f => Kelp(32210, f));
        Add("parrotfish", f => Fish(32220, f, 0.4f, 0.8f));
        Add("smallfish", f => Fish(32230, f, 0.3f, 0f));
        Add("shell", f => Shell(32240, f));
        Add("jar", f => Turned(f, new[] { 0.5f, 0.85f, 1f, 0.8f, 0.45f, 0.55f, 0.4f, 0.3f }, new[] { 0f, 0.35f, 0.8f, 1.3f, 1.6f, 1.75f, 1.72f, 1f }, 0.12f));
        Add("jar1", f => Turned(f, new[] { 0.32f, 0.5f, 0.72f, 0.78f, 0.5f, 0.24f, 0.22f, 0.34f, 0.2f }, new[] { 0f, 0.3f, 0.9f, 1.4f, 1.95f, 2.2f, 2.5f, 2.62f, 2.3f }, 0.4f));
        Add("basket", f => Turned(f, new[] { 0.7f, 0.86f, 0.92f, 1f, 1.02f, 0.92f, 0.8f, 0.2f }, new[] { 0f, 0.25f, 0.5f, 0.75f, 0.9f, 0.88f, 0.5f, 0.45f }, 0.35f));
        Add("float", f => Turned(f, new[] { 0.05f, 0.6f, 0.95f, 1f, 0.75f, 0.35f, 0.02f }, new[] { -1f, -0.75f, -0.3f, 0.2f, 0.7f, 0.95f, 1.02f }, 0.2f));
        Add("bladder", f => Turned(f, new[] { 0.04f, 0.2f, 0.7f, 1f, 0.9f, 0.5f, 0.02f }, new[] { -1.8f, -1.2f, -0.6f, 0.1f, 0.7f, 1.1f, 1.25f }, 0.1f));
        Add("star", f => Star(f));
        Add("spoon", f => Spoon(f));
        Add("hammock", f => Hammock(f));
        Add("bow", f => Bow(f));
        Add("broom", f => Broom(f));
        Add("cloth", f => Cloth(f));
        Add("wrap", f => Wrap(f));
        Add("lamp", f => Lamp(f, false));
        Add("cage", f => Lamp(f, true));
        return all;
    }
}
