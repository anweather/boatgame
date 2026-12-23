using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The small things every town has, made once: a barrel, a coil of rope, a basket, a jar, a sack, a crate, a loaf, a net and a bench, each one recipe that takes the town's own stuff and colour (a look for its body, its bands, what is in it). A turned thing is one skin run round once, its hoops and rims colours of the same skin, so it is light near by and light far off. What is a town's own (a lamp post of whale's rib, a basket of birds' eggs) stays with the town. Tests: SmallThingsTests.
public static class SmallThings
{
    const float Round = 2f * Mathf.PI;

    static void Turned(Grown g, Vector3 foot, Vector3 up, (float y, float w)[] rings, int sides, Func<int, int, string> look)
    {
        var over = Quaternion.FromToRotation(Vector3.up, up);
        g.Sheet(sides, rings.Length - 1, (i, j) => foot + over * new Vector3(Mathf.Cos(Round * i / sides) * rings[j].w, rings[j].y, Mathf.Sin(Round * i / sides) * rings[j].w), look, true);
    }

    public static void Barrel(Grown g, Vector3 foot, float wide, float high, string staves, string hoops, string full = null, Vector3? along = null, string odd = null)
    {
        float r = wide * 0.5f;
        var rings = new[] { (0f, 0f), (0f, 0.84f * r), (0.12f * high, 0.93f * r), (0.19f * high, 0.96f * r), (0.5f * high, r), (0.81f * high, 0.96f * r), (0.88f * high, 0.93f * r), (high, 0.84f * r), (0.95f * high, 0.76f * r), (0.95f * high, 0f) };
        bool lying = along != null;
        Turned(g, foot, along ?? Vector3.up, lying ? rings : rings[1..], 10, (i, j) => (lying ? j : j + 1) switch { 2 or 5 => hoops, 0 or 7 => odd ?? staves, 8 => full ?? odd ?? staves, _ => odd != null && i % 3 == 0 ? odd : staves });
    }

    public static void Coil(Grown g, Vector3 at, float reach, int turns, float thick, string look, string dark = null)
    {
        var rings = new List<(float, float)>();
        for (int k = 0; k < turns; k++)
        {
            rings.Add((thick * (k + 0.05f), reach - thick * 0.42f));
            rings.Add((thick * (k + 0.5f), reach + thick * (k % 2 == 0 ? 0.1f : 0f)));
        }
        rings.Add((thick * (turns - 0.1f), reach - thick * 0.3f));
        rings.Add((thick * turns, reach - thick * 0.8f));
        rings.Add((thick * (turns - 0.4f), reach - thick * 1.4f));
        rings.Add((0f, reach - thick * 1.5f));
        Turned(g, at, Vector3.up, rings.ToArray(), 11, (i, j) => dark != null && (i + j) % 5 == 0 ? dark : look);
        g.Tube(new[] { at + new Vector3(reach * 0.94f, thick * 0.6f, 0f), at + new Vector3(reach * 1.08f, thick * 0.35f, reach * 0.5f), at + new Vector3(reach * 1.35f, thick * 0.3f, reach * 0.75f) }, _ => thick * 0.42f, 4, (_, _) => look);
    }

    public static void Basket(Grown g, Vector3 foot, float wide, float high, string weave, string rim, string full = null, string other = null)
    {
        float r = wide * 0.5f;
        var rings = new[] { (0f, 0.74f * r), (0.45f * high, 0.93f * r), (0.86f * high, r), (0.88f * high, 1.08f * r), (high, 1.06f * r), full == null ? (0.3f * high, 0.7f * r) : (high * 0.98f + r * 0.3f, 0.62f * r), full == null ? (0.28f * high, 0f) : (high * 0.98f + r * 0.44f, 0f) };
        Vector3 P(int i, int j) => foot + new Vector3(Mathf.Cos(Round * i / 8f) * rings[j].Item2, rings[j].Item1, Mathf.Sin(Round * i / 8f) * rings[j].Item2);
        for (int i = 0; i < 8; i++)
            for (int j = 0; j < 2; j++)
            {
                string stuff = other != null && (i + j) % 2 == 0 ? other : weave;
                g.Facet(P(i, j), P(i + 1, j + 1), P(i + 1, j), stuff);
                g.Facet(P(i, j), P(i, j + 1), P(i + 1, j + 1), stuff);
            }
        Turned(g, foot, Vector3.up, rings[2..], 8, (_, j) => j < 2 ? rim : full ?? rim);
    }

    public static void Jar(Grown g, Vector3 foot, float wide, float high, string look, string lid = null, string band = null, int sides = 10)
    {
        var rings = new[] { (0f, 0.34f * wide), (0.12f * high, 0.44f * wide), (0.45f * high, 0.5f * wide), (0.72f * high, 0.42f * wide), (0.88f * high, 0.25f * wide), (high, 0.29f * wide), lid == null ? (0.93f * high, 0.23f * wide) : (1.04f * high, 0.27f * wide), lid == null ? (0.9f * high, 0f) : (1.06f * high, 0f) };
        Turned(g, foot, Vector3.up, rings, sides, (_, j) => j == 2 && band != null ? band : j < 5 ? look : lid ?? (j == 5 ? look : CityLooks.Opening));
    }

    public static void Sack(Grown g, Vector3 foot, float wide, float deep, float high, string look, string tie, float turn = 0f, int seed = 0, Vector3? up = null)
    {
        var over = Quaternion.FromToRotation(Vector3.up, up ?? Vector3.up) * Quaternion.Euler(0f, turn, 0f);
        var rings = new[] { (0f, 0.36f), (0.18f, 0.49f), (0.46f, 0.5f), (0.72f, 0.36f), (0.82f, 0.13f), (0.87f, 0.13f), (1f, 0.21f) };
        g.Sheet(9, rings.Length - 1, (i, j) =>
        {
            float a = Round * i / 9f, w = rings[j].Item2 * (1f + 0.07f * Mathf.Sin(3f * a + seed));
            return foot + over * new Vector3(Mathf.Cos(a) * wide * w, high * rings[j].Item1, Mathf.Sin(a) * deep * w);
        }, (_, j) => j == 4 ? tie : look, true);
    }

    static void Block(Grown g, string look, Vector3 middle, Vector3 size, Quaternion turn)
    {
        Vector3 P(float x, float y, float z) => middle + turn * new Vector3(size.x * x, size.y * y, size.z * z);
        void Side(Vector3 a, Vector3 b, Vector3 c, Vector3 d)
        {
            var n = Vector3.Dot(Vector3.Cross(b - a, c - a), a + c - middle * 2f) < 0f;
            g.Sheet(1, 1, (i, j) => i == 0 ? j == 0 ? a : d : j == 0 ? b : c, (_, _) => look, false, !n);
        }
        Side(P(-0.5f, 0.5f, -0.5f), P(0.5f, 0.5f, -0.5f), P(0.5f, 0.5f, 0.5f), P(-0.5f, 0.5f, 0.5f));
        foreach (float s in new[] { -0.5f, 0.5f })
        {
            Side(P(-0.5f, -0.5f, s), P(0.5f, -0.5f, s), P(0.5f, 0.5f, s), P(-0.5f, 0.5f, s));
            Side(P(s, -0.5f, -0.5f), P(s, -0.5f, 0.5f), P(s, 0.5f, 0.5f), P(s, 0.5f, -0.5f));
        }
    }

    public static void Crate(Grown g, Vector3 at, float turn, Vector3 size, Func<int, string> board, string within)
    {
        var q = Quaternion.Euler(0f, turn, 0f);
        const float thick = 0.04f;
        for (int k = 0; k < 3; k++)
            foreach (float s in new[] { -0.5f, 0.5f })
            {
                Block(g, board(k), at + q * new Vector3(0f, size.y * (0.17f + 0.33f * k), s * (size.z - thick)), new Vector3(size.x, size.y * 0.29f, thick), q);
                Block(g, board(k + 1), at + q * new Vector3(s * (size.x - thick), size.y * (0.17f + 0.33f * k), 0f), new Vector3(thick, size.y * 0.29f, size.z - thick * 2f), q);
            }
        g.Sheet(1, 1, (i, j) => at + q * new Vector3((i - 0.5f) * (size.x - thick), size.y * 0.8f, (j - 0.5f) * (size.z - thick)), (_, _) => within);
    }

    public static void Loaf(Grown g, Vector3 at, Vector3 size, string crust, float turn = 0f, string cut = null)
    {
        var q = Quaternion.Euler(0f, turn, 0f);
        var rings = new[] { (0f, 0.42f), (0.3f, 0.5f), (0.78f, 0.36f), (1f, 0f) };
        g.Sheet(8, 3, (i, j) => at + q * new Vector3(Mathf.Cos(Round * i / 8f) * rings[j].Item2 * size.x, rings[j].Item1 * size.y, Mathf.Sin(Round * i / 8f) * rings[j].Item2 * size.z), (i, j) => cut != null && j == 2 && i % 4 == 1 ? cut : crust, true);
    }

    public static void Net(Grown g, Func<float, float, Vector3> on, int across, int down, float thick, string look)
    {
        for (int k = 0; k < across + down; k++)
            foreach (int way in new[] { 1, -1 })
            {
                var path = new List<Vector3>();
                for (int j = 0; j <= down; j++)
                {
                    int i = way > 0 ? k - down + 1 + j : k - j;
                    if (i >= 0 && i <= across) path.Add(on(i / (float)across, j / (float)down));
                }
                if (path.Count < 2) continue;
                var flat = Vector3.Cross(on(1f, 0f) - on(0f, 0f), on(0f, 1f) - on(0f, 0f)).normalized;
                Vector3 Beside(int i)
                {
                    var along = (path[Mathf.Min(i + 1, path.Count - 1)] - path[Mathf.Max(0, i - 1)]).normalized;
                    return Vector3.Cross(along, flat).normalized * thick;
                }
                foreach (bool back in new[] { false, true }) g.Sheet(path.Count - 1, 1, (i, j) => path[i] + Beside(i) * (j * 2f - 1f), (_, _) => look, false, back);
            }
    }

    public static void Bench(KitRecipe r, Vector3 at, float turn, float wide, string seat, string legs, string back = null, float high = 0.48f, float deep = 0.4f)
    {
        var by = Quaternion.Euler(0f, turn, 0f);
        r.Begin(KitPart.Plank, seat);
        r.Add(SolidShape.Box, seat, at + Vector3.up * (high - 0.04f), new Vector3(wide, 0.08f, deep), by);
        foreach (float s in new[] { -0.36f, 0.36f }) r.Add(SolidShape.Box, legs, at + by * new Vector3(s * wide, (high - 0.08f) * 0.5f, 0f), new Vector3(0.14f, high - 0.08f, deep * 0.86f), by);
        if (back == null) return;
        r.Add(SolidShape.Box, back, at + by * new Vector3(0f, high + 0.34f, deep * 0.6f), new Vector3(wide, 0.18f, 0.05f), by);
        foreach (float s in new[] { -0.42f, 0.42f }) r.Add(SolidShape.Box, back, at + by * new Vector3(s * wide, (high + 0.46f) * 0.5f, deep * 0.55f), new Vector3(0.07f, high + 0.46f, 0.07f), by * Quaternion.Euler(6f, 0f, 0f));
    }
}
