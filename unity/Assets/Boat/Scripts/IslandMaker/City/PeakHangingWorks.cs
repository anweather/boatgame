using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What stands between the hanging side's houses (docs/design/studies/city-from-ground/quarters/peak/), as building kit recipe pieces set in the place's own metres: the plank ways with their gaps, their beams let into the rock and their struts, the stairs and the reader's rope bridge, the market's deck and its cloths, the lift's wheel, its basket and its barrel, the split-bamboo gutters, the nets' poles, the Lip, a rope at the hip only where a child would need one, goats on the roofs, and what people leave lying. Each piece is laid by a square of 20 m, so that far ones are drawn plain.
public static class PeakHangingWorks
{
    const string Id = PeakHangingKit.Id;
    static KitRecipe r;
    static Grown g;

    static float U(int k, int n, int salt) => PeakParts.U(k, n, salt);

    static KitRecipe New(string name)
    {
        r = new KitRecipe(Id, name, BuildingRole.Street, true, 1f, 1f, 1);
        g = new Grown(r);
        return r;
    }

    static readonly object one = new();

    public static List<(KitRecipe recipe, Vector3 corner, float turn)> Pieces()
    {
        lock (one)
        {
            var all = new List<(KitRecipe, Vector3, float)>();
            void Put(string name, Vector3 at, Action<Vector3> draw)
            {
                New(name);
                g.at = -at;
                draw(at);
                for (int i = 0; i < r.near.Count; i++) r.near[i] = r.near[i].Moved(Quaternion.identity, -at, -1);
                for (int i = 0; i < r.glows.Count; i++) r.glows[i] = r.glows[i].Moved(Quaternion.identity, -at, -1);
                all.Add((r, at, 0f));
            }
            foreach (var w in PeakWays.All)
                for (int i = 1; i < w.line.Length; i++)
                {
                    if (w.footing is PeakFooting.Rock) continue;
                    Vector3 a = w.line[i - 1], b = w.line[i];
                    int parts = Mathf.Max(1, Mathf.RoundToInt((b - a).magnitude / 9f));
                    for (int k = 0; k < parts; k++)
                    {
                        Vector3 from = Vector3.Lerp(a, b, k / (float)parts), to = Vector3.Lerp(a, b, (k + 1f) / parts);
                        int seed = Mathf.RoundToInt(from.x * 7f + from.z * 13f + from.y * 3f);
                        Put(w.name, (from + to) * 0.5f, _ => Laid(w, from, to, seed));
                    }
                }
            foreach (var d in PeakWays.Decks) Put("a deck", new Vector3((d.x0 + d.x1) * 0.5f, d.high, (d.z0 + d.z1) * 0.5f), _ => Deck(d.x0, d.x1, d.z0, d.z1, d.high));
            Put("the lift's wheel", PeakHanging.Axle, _ => Wheel());
            Put(BasketPiece, PeakHanging.BasketAt, Basket);
            Put(BarrelPiece, PeakHanging.BarrelAt, Barrel);
            Put("the barrel's trough", new Vector3(161.4f, 4.95f, 90f), _ => Trough());
            foreach (var c in PeakHanging.Runnels) Put("a gutter", c.line[0], _ => Gutter(c));
            foreach (var (a, b, drop) in PeakHanging.Nets)
            {
                bool strung = a.x is > 69f and < 95.4f && a.z < 70f;
                Put(strung ? "nets on a line" : "net poles", a, _ =>
                {
                    if (strung) Strung(a, b, drop);
                    else Poles(a, b, drop);
                });
            }
            Put("the beam", PeakHanging.RopeEdge, _ => Beam());
            foreach (var at in PeakHanging.RopeTubs) Put("a tub under the gutter", at, _ => Tub(at, 0.24f));
            Put("the Lip", new Vector3(29f, 20f, 111.2f), _ => Lip());
            Market(Put);
            foreach (var (h, i) in PeakHanging.Buildings.Select((h, i) => (h, i))) Beside(h, i, Put);
            Ledges(Put);
            Rails(Put);
            Lamps(Put);
            return all;
        }
    }

    static Vector3 Side(Vector3 a, Vector3 b)
    {
        var way = b - a;
        way.y = 0f;
        way = way.normalized;
        return new Vector3(way.z, 0f, -way.x);
    }

    static void Held(Vector3 at, Vector3 side, float half)
    {
        float inner = Vector3.Dot(side, Vector3.forward) > 0f ? 1f : -1f;
        Vector3 rockward = side * inner, outer = at - rockward * (half + 0.25f) - Vector3.up * 0.22f, near = at + rockward * half - Vector3.up * 0.22f;
        if (Mathf.Abs(rockward.z) < 0.4f)
        {
            (outer, near) = (at - side * (half + 0.2f) - Vector3.up * 0.22f, at + side * (half + 0.2f) - Vector3.up * 0.22f);
            PeakParts.Beam(r, outer, near, 0.16f, 0.18f);
            foreach (var end in new[] { outer, near }) PeakParts.Strut(r, g, end, new Vector3(0f, 0f, 1f), 1.1f, 0.18f);
            return;
        }
        if (!PeakRock.Meets(near, Vector3.forward, 12f, out var root)) root = near + Vector3.forward * 0.4f;
        PeakParts.Beam(r, outer, root + Vector3.forward * 0.6f, 0.18f, 0.2f);
        PeakParts.Strut(r, g, Vector3.Lerp(outer, near, 0.12f) - Vector3.up * 0.12f, Vector3.forward, 1.25f, 0.18f);
    }

    static void Laid(PeakWay w, Vector3 a, Vector3 b, int seed)
    {
        if (w.name == PeakWays.Lip) return;
        var side = Side(a, b);
        float far = new Vector2(b.x - a.x, b.z - a.z).magnitude, rise = b.y - a.y;
        var along = Quaternion.LookRotation(new Vector3(b.x - a.x, 0f, b.z - a.z).normalized, Vector3.up);
        if (w.footing == PeakFooting.Bridge)
        {
            Bridge(w, w.line[0], w.line[^1], a, b, side, along, seed);
            return;
        }
        bool hewn = w.footing == PeakFooting.Hewn;
        if (hewn && Mathf.Abs(rise) < 0.05f)
        {
            int flags = Mathf.Max(1, Mathf.RoundToInt(far / 0.7f));
            for (int k = 0; k < flags; k++) r.near.Add(new KitSolid(SolidShape.Box, U(seed, k, 9909) < 0.6f ? PeakParts.Stone : PeakParts.Deep, -1, Vector3.Lerp(a, b, (k + 0.5f) / flags) - Vector3.up * 0.25f, new Vector3(2.1f, 0.5f, far / flags + 0.02f), along, 0));
            return;
        }
        if (Mathf.Abs(rise) > 0.05f)
        {
            int steps = Mathf.Max(1, Mathf.RoundToInt(Mathf.Abs(rise) / 0.2f));
            for (int k = 0; k < steps; k++)
            {
                float t = (k + 0.5f) / steps, up = rise > 0f ? (k + 1f) / steps : 1f - k / (float)steps, high = Mathf.Min(a.y, b.y) + Mathf.Abs(rise) * up, tread = far / steps;
                var at = Vector3.Lerp(a, b, t);
                at.y = high;
                if (hewn)
                {
                    r.near.Add(new KitSolid(SolidShape.Box, PeakParts.Deep, -1, at - Vector3.up * (0.3f + 0.03f * U(seed, k, 9900)), new Vector3(1.9f, 0.6f, tread * 1.1f), along * Quaternion.Euler(3f * (U(seed, k, 9901) - 0.5f), 7f * (U(seed, k, 9902) - 0.5f), 4f * (U(seed, k, 9903) - 0.5f)), 0));
                    continue;
                }
                r.near.Add(new KitSolid(SolidShape.Box, U(seed, k, 9902) < 0.55f ? PeakParts.Board : PeakParts.Pale, -1, at - Vector3.up * 0.03f + side * (0.05f * (U(seed, k, 9903) - 0.5f)), new Vector3(w.half * 2f + 0.1f, 0.06f, tread * 0.9f + 0.05f), along, 0));
            }
            if (hewn) return;
            foreach (float s in new[] { -1f, 1f }) PeakParts.Beam(r, a + side * (s * w.half * 0.86f) - Vector3.up * 0.2f, b + side * (s * w.half * 0.86f) - Vector3.up * 0.2f, 0.12f, 0.26f, PeakParts.Dark);
        }
        else
        {
            int n = Mathf.Max(1, Mathf.RoundToInt(far / 0.29f));
            float each = far / n;
            for (int k = 0; k < n; k++)
            {
                float gap = 0.03f + 0.035f * U(seed, k, 9904), over = 0.14f * (U(seed, k, 9905) - 0.35f);
                var at = Vector3.Lerp(a, b, (k + 0.5f) / n) - Vector3.up * (0.03f + 0.012f * U(seed, k, 9906));
                r.near.Add(new KitSolid(SolidShape.Box, U(seed, k, 9907) switch { < 0.5f => PeakParts.Board, < 0.82f => PeakParts.Pale, _ => PeakParts.Dark }, -1, at - side * over * 0.5f, new Vector3(w.half * 2f + over, 0.06f, each - gap), along * Quaternion.Euler(0f, 1.6f * (U(seed, k, 9908) - 0.5f), 0f), 0));
            }
            foreach (float s in new[] { -0.8f, 0f, 0.8f }) PeakParts.Beam(r, a + side * (s * w.half) - Vector3.up * 0.14f, b + side * (s * w.half) - Vector3.up * 0.14f, 0.11f, 0.15f, PeakParts.Dark);
        }
        if (w.name == "the kite bridge")
        {
            foreach (float s in new[] { -1f, 1f }) PeakParts.Line(g, a + side * (s * w.half) + Vector3.up * 0.95f, b + side * (s * w.half) + Vector3.up * 0.95f, 0.05f, 0.03f);
            return;
        }
        int holds = Mathf.Max(1, Mathf.RoundToInt(far / 2.9f));
        for (int k = 0; k < holds; k++)
        {
            var at = Vector3.Lerp(a, b, (k + 0.5f) / holds);
            if (w.name != PeakWays.Long || at.y > 16f || at.x < 83.6f) Held(at, side, w.half);
            else foreach (float s in new[] { -1f, 1f }) PeakParts.Beam(r, at + side * (s * w.half * 0.86f) - Vector3.up * 0.2f, new Vector3(at.x, 12f, at.z) + side * (s * w.half * 0.86f), 0.16f, 0.16f);
        }
    }

    static Vector3 Sagged(Vector3 a, Vector3 b, float t, float sag) => Vector3.Lerp(a, b, t) - Vector3.up * (4f * sag * t * (1f - t));

    static void Bridge(PeakWay w, Vector3 from, Vector3 to, Vector3 a, Vector3 b, Vector3 side, Quaternion along, int seed)
    {
        const float Sag = 0.75f;
        float whole = Vector3.Distance(from, to), t0 = Vector3.Distance(from, a) / whole, t1 = Vector3.Distance(from, b) / whole;
        int n = Mathf.RoundToInt((t1 - t0) * whole / 0.3f);
        for (int k = 0; k < n; k++)
        {
            float t = Mathf.Lerp(t0, t1, (k + 0.5f) / n);
            var way = Sagged(from, to, t + 0.01f, Sag) - Sagged(from, to, t - 0.01f, Sag);
            r.near.Add(new KitSolid(SolidShape.Box, U(seed, k, 9911) < 0.6f ? PeakParts.Board : PeakParts.Pale, -1, Sagged(from, to, t, Sag) - Vector3.up * 0.03f, new Vector3(w.half * 2f, 0.05f, 0.24f), Quaternion.LookRotation(way.normalized, Vector3.up), 0));
        }
        const int Parts = 8;
        foreach (float s in new[] { -1f, 1f })
            for (int k = 0; k < Parts; k++)
            {
                float u0 = Mathf.Lerp(t0, t1, k / (float)Parts), u1 = Mathf.Lerp(t0, t1, (k + 1f) / Parts);
                Vector3 p = Sagged(from, to, u0, Sag) + side * (s * w.half), q = Sagged(from, to, u1, Sag) + side * (s * w.half);
                PeakParts.Line(g, p - Vector3.up * 0.06f, q - Vector3.up * 0.06f, 0f, 0.045f);
                PeakParts.Line(g, p + Vector3.up * 1.05f + side * s * 0.12f, q + Vector3.up * 1.05f + side * s * 0.12f, 0f, 0.035f);
                PeakParts.Line(g, p - Vector3.up * 0.04f, q + Vector3.up * 1.05f + side * s * 0.12f, 0f, 0.014f);
                PeakParts.Line(g, q - Vector3.up * 0.04f, p + Vector3.up * 1.05f + side * s * 0.12f, 0f, 0.014f);
            }
        foreach (var (end, on) in new[] { (from, t0 < 0.01f), (to, t1 > 0.99f) })
            if (on)
                foreach (float s in new[] { -1f, 1f }) PeakParts.Beam(r, end + side * (s * (w.half + 0.16f)) - Vector3.up * 0.8f, end + side * (s * (w.half + 0.16f)) + Vector3.up * 1.35f, 0.17f, 0.17f);
    }

    static void Deck(float x0, float x1, float z0, float z1, float y)
    {
        int seed = Mathf.RoundToInt(x0 * 3f + z0);
        bool wide = x1 - x0 > 8f;
        int bays = Mathf.Max(1, Mathf.RoundToInt((x1 - x0) / 3.8f)), rows = Mathf.RoundToInt((z1 - z0) / 0.3f);
        for (int row = 0; row < rows; row++)
            for (int b = 0; b < bays; b++)
            {
                int k = row * 31 + b;
                float a0 = Mathf.Lerp(x0, x1, b / (float)bays), a1 = Mathf.Lerp(x0, x1, (b + 1f) / bays), at = Mathf.Lerp(z0, z1, (row + 0.5f) / rows), gap = 0.03f + 0.03f * U(seed, k, 9921);
                r.near.Add(new KitSolid(SolidShape.Box, U(seed, k, 9922) switch { < 0.48f => PeakParts.Board, < 0.8f => PeakParts.Pale, _ => PeakParts.Dark }, -1, new Vector3((a0 + a1) * 0.5f, y - 0.03f - 0.012f * U(seed, k, 9923), at), new Vector3(a1 - a0 - 0.012f, 0.06f, (z1 - z0) / rows - gap), Quaternion.identity, 0));
            }
        for (int b = 0; b <= bays; b++)
        {
            float x = Mathf.Lerp(x0 + 0.15f, x1 - 0.15f, b / (float)bays);
            var outer = new Vector3(x, y - 0.2f, z0 - 0.25f);
            if (!PeakRock.Meets(new Vector3(x, y - 0.22f, z1 - 0.3f), Vector3.forward, 14f, out var root)) root = new Vector3(x, y - 0.22f, z1 + 0.5f);
            PeakParts.Beam(r, outer, new Vector3(x, y - 0.2f, root.z + 0.6f), 0.24f, 0.28f);
            foreach (float t in wide ? new[] { 0.06f, 0.5f } : new[] { 0.1f }) PeakParts.Strut(r, g, new Vector3(x, y - 0.32f, Mathf.Lerp(z0, z1, t)), Vector3.forward, t < 0.3f ? 1.05f : 1.4f, t < 0.3f ? 0.3f : 0.24f);
        }
    }

    static void Wheel()
    {
        var o = PeakHanging.Axle;
        const float Round = PeakHanging.WheelRound;
        PeakParts.Beam(r, o - Vector3.forward * 1.9f, o + Vector3.forward * 1.9f, 0.26f, 0.26f, PeakParts.Dark);
        foreach (float z in new[] { -1.6f, 1.6f })
        {
            foreach (float s in new[] { -1f, 1f }) PeakParts.Beam(r, new Vector3(o.x + s * 1.15f, 3.6f, o.z + z), new Vector3(o.x + s * 0.12f, o.y + 0.5f, o.z + z), 0.26f, 0.26f);
            PeakParts.Beam(r, new Vector3(o.x - 0.85f, 6.2f, o.z + z), new Vector3(o.x + 0.85f, 6.2f, o.z + z), 0.16f, 0.2f);
        }
        PeakParts.Beam(r, new Vector3(o.x, 8.6f, o.z + 1.6f), new Vector3(o.x, 5.2f, 91f), 0.2f, 0.22f);
        const int Rim = 20;
        Vector3 P(float a, float round) => o + new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f) * round;
        for (int k = 0; k < Rim; k++)
        {
            float a = 2f * Mathf.PI * k / Rim, b = 2f * Mathf.PI * (k + 1f) / Rim;
            foreach (float z in new[] { -0.17f, 0.17f }) PeakParts.Beam(r, P(a, Round) + Vector3.forward * z, P(b, Round) + Vector3.forward * z, 0.1f, 0.34f, k % 3 == 0 ? PeakParts.Pale : PeakParts.Board);
            PeakParts.Beam(r, P(a, Round - 0.12f), P(b, Round - 0.12f), 0.26f, 0.08f, PeakParts.Dark);
        }
        for (int k = 0; k < 8; k++) PeakParts.Beam(r, P(Mathf.PI * k / 4f, 0.1f), P(Mathf.PI * k / 4f, Round - 0.15f), 0.14f, 0.16f);
        g.Tube(Enumerable.Range(0, 13).Select(k => P(Mathf.PI * k / 12f, Round + 0.03f)).ToArray(), _ => 0.055f, 6, (_, _) => PeakParts.Rope, null, false);
        PeakParts.Line(g, P(0f, Round + 0.03f), PeakHanging.BarrelAt + new Vector3(0f, 2.4f, 0f), 0f, 0.055f);
        PeakParts.Beam(r, new Vector3(158.5f, 4f, 84.4f), new Vector3(159.6f, 5.7f, 84.4f), 0.12f, 0.12f, PeakParts.Dark);
        PeakParts.Lamp(r, g, new Vector3(156.2f, 6.9f, 83.95f), 1.5f);
    }

    public const float BasketHalf = 1.02f;
    public const string BasketPiece = "the basket", BarrelPiece = "the barrel";

    static void Basket(Vector3 at)
    {
        const float H = BasketHalf;
        Vector3 At(float x, float y, float z) => at + new Vector3(x, y, z);
        for (int k = 0; k < 8; k++) r.near.Add(new KitSolid(SolidShape.Box, k % 3 == 0 ? PeakParts.Pale : PeakParts.Board, -1, At(Mathf.Lerp(-H, H, (k + 0.5f) / 8f), -0.03f, 0f), new Vector3(H / 4f - 0.02f, 0.06f, 2f * H), Quaternion.identity, 0));
        foreach (float s in new[] { -1f, 1f }) PeakParts.Beam(r, At(-H - 0.1f, -0.12f, s * 0.75f), At(H + 0.1f, -0.12f, s * 0.75f), 0.12f, 0.12f);
        foreach (float x in new[] { -H, H })
            foreach (float z in new[] { -H, H })
            {
                PeakParts.Knotted(g, At(x, -0.15f, z), At(x, 1.12f, z), 0.042f, 4);
                PeakParts.Line(g, At(x, 1.05f, z), At(0f, 3.4f, 0f), 0f, 0.016f);
                foreach (float y in new[] { 0.42f, 0.9f, 1.05f }) PeakParts.Lashed(g, At(x, y, z), 0.058f, 0.09f);
            }
        foreach (float y in new[] { 0.18f, 0.36f, 0.54f, 0.72f, 0.9f })
        {
            g.Tube(new[] { At(-H, y, H), At(-H, y, -H), At(H, y, -H), At(H, y, H) }, _ => 0.045f, 5, (_, _) => y > 0.8f ? PeakParts.Cane : PeakParts.Mat);
        }
        foreach (var (a, b) in new[] { (At(-H, 0.02f, H), At(-H, 0.02f, -H)), (At(-H, 0.02f, -H), At(H, 0.02f, -H)), (At(H, 0.02f, -H), At(H, 0.02f, H)) }) PeakParts.Beam(r, a + Vector3.up * 0.42f, b + Vector3.up * 0.42f, 0.03f, 0.86f, PeakParts.OldMat);
        g.Tube(new[] { At(0f, 3.3f, 0f), At(0f, 3.6f, 0f) }, _ => 0.12f, 7, (_, _) => PeakParts.Rope);
        PeakParts.Line(g, At(0f, 3.5f, 0f), PeakHanging.Axle + new Vector3(-PeakHanging.WheelRound - 0.03f, 0f, 0f), 0f, 0.055f);
        PeakParts.Basket(g, At(-0.66f, 0f, -0.66f), 0.5f, 3, PeakParts.Cloth);
        PeakParts.Basket(g, At(-0.7f, 0f, -0.1f), 0.42f, 5);
        PeakParts.Lamp(r, g, At(0.78f, 1.75f, -0.78f), 0.8f);
    }

    static void Barrel(Vector3 at)
    {
        g.Tube(new[] { 0.1f, 0.35f, 0.95f, 1.5f, 1.75f }.Select(y => at + Vector3.up * y).ToArray(), t => 0.62f + 0.16f * Mathf.Sin(Mathf.PI * t), 14, (i, j) => j == 1 || j == 4 ? PeakParts.Rope : i % 3 == 0 ? PeakParts.Pale : PeakParts.Board);
        foreach (float s in new[] { -1f, 1f }) PeakParts.Line(g, at + new Vector3(s * 0.7f, 1.3f, 0f), at + new Vector3(0f, 2.6f, 0f), 0f, 0.04f);
    }

    static void Trough()
    {
        foreach (float z in new[] { 95.4f, 89.9f })
        {
            float t = (98.4f - z) / 15.2f, y = Mathf.Lerp(7.3f, 6.35f, t) - 0.1f, x = Mathf.Lerp(161.4f, 160.7f, t);
            foreach (float s in new[] { -0.45f, 0.45f }) PeakParts.Pole(g, new Vector3(x + s, 3.9f, z), new Vector3(x - s * 0.1f, y + 0.15f, z), 0.05f);
        }
        Tub(new Vector3(150.5f, 4f, 94.7f), 0.5f);
    }

    static void Tub(Vector3 at, float round)
    {
        g.Tube(new[] { 0f, 0.3f, 0.72f }.Select(y => at + Vector3.up * y).ToArray(), t => round * (0.94f + 0.08f * t), 12, (i, _) => i % 3 == 0 ? PeakParts.Pale : PeakParts.Board, null, false);
        r.near.Add(new KitSolid(SolidShape.Round, CityLooks.SpringWater, -1, at + Vector3.up * 0.6f, new Vector3(round * 1.86f, 0.03f, round * 1.86f), Quaternion.identity, 0));
    }

    static void Gutter(PeakRunnel c)
    {
        for (int i = 1; i < c.line.Length; i++)
        {
            Vector3 a = c.line[i - 1], b = c.line[i], way = (b - a).normalized;
            float far = (b - a).magnitude;
            int n = Mathf.Max(1, Mathf.RoundToInt(far / 3.4f));
            for (int k = 0; k < n; k++)
            {
                Vector3 p = Vector3.Lerp(a, b, k / (float)n) + Vector3.up * 0.02f, q = Vector3.Lerp(a, b, (k + 1f) / n) - Vector3.up * 0.02f + way * 0.12f;
                var side = Vector3.Cross(way, Vector3.up).normalized;
                string look = U(i, k, 9931) switch { < 0.3f => PeakParts.Young, < 0.8f => PeakParts.Cane, _ => PeakParts.Timber };
                g.Leaf(6, 1, (m, j) =>
                {
                    float t = Mathf.PI * m / 6f;
                    return (j == 0 ? p : q) + side * (Mathf.Cos(t) * c.round) - Vector3.up * (Mathf.Sin(t) * c.round);
                }, look);
                var hold = Vector3.Lerp(p, q, 0.06f) - Vector3.up * c.round;
                PeakParts.Lashed(g, hold + Vector3.up * 0.03f, 0.03f, 0.1f);
                if (PeakRock.Meets(hold, new Vector3(0f, -0.25f, 1f).normalized, 2.4f, out var into)) PeakParts.Pole(g, hold, into + Vector3.forward * 0.15f, 0.032f, PeakParts.Cane, 5);
                else if (PeakRock.Meets(hold, Vector3.down, 2f, out var foot)) PeakParts.Pole(g, hold, foot - Vector3.up * 0.1f, 0.035f, PeakParts.Cane, 5);
            }
        }
    }

    static void Strung(Vector3 a, Vector3 b, float drop)
    {
        PeakParts.Line(g, a, b, 0.12f, 0.03f);
        PeakParts.Line(g, a - Vector3.up * drop, b - Vector3.up * drop, 0.2f, 0.024f);
        foreach (var p in new[] { a, b }) PeakParts.Pole(g, p - Vector3.up * (drop + 0.2f), p + Vector3.up * 0.15f, 0.045f);
        if (a.x > 95f) PeakParts.Line(g, a, new Vector3(95.6f, 22.9f, 65f), 0.02f, 0.03f);
        if (b.x < 70f) PeakParts.Line(g, b, new Vector3(63.4f, 33.5f, 71.6f), 0.3f, 0.03f);
    }

    static void Beam()
    {
        Vector3 edge = PeakHanging.RopeEdge, post = PeakHanging.RopePost, hook = PeakHanging.RopeHook, swings = PeakHanging.RopeSwings, head = PeakHanging.RopeHead, spout = PeakHanging.RopeSpout;
        const float Top = PeakHanging.RopeBeamTop, Tip = PeakHanging.RopeBeamEnds;
        foreach (float s in new[] { -0.095f, 0.095f }) PeakParts.Beam(r, new Vector3(edge.x + s, Top - 0.1f, edge.z + 0.32f), new Vector3(edge.x + s * 1.06f, Top - 0.1f, Tip + (s > 0f ? 0.12f : 0f)), 0.18f, 0.2f, s > 0f ? PeakParts.Pale : PeakParts.Timber);
        void Bound(float z, float down)
        {
            for (int k = 0; k < 4; k++)
            {
                float at = z + 0.032f * (k - 1.5f), wide = 0.212f, low = Top - 0.212f - down, high = Top + 0.012f;
                g.Tube(new[] { new Vector3(edge.x - wide, high, at), new Vector3(edge.x + wide, high, at + 0.008f), new Vector3(edge.x + wide, low, at + 0.016f), new Vector3(edge.x - wide, low, at + 0.024f), new Vector3(edge.x - wide, high, at + 0.032f) }, _ => 0.0155f, 5, (_, _) => PeakParts.Rope);
            }
        }
        foreach (float z in new[] { 90.7f, 88.9f, 87.3f }) Bound(z, 0f);
        Bound(edge.z + 0.16f, 0.1f);
        PeakParts.Beam(r, new Vector3(edge.x, Top - 0.19f, edge.z + 0.16f), new Vector3(edge.x, 11.7f, edge.z + 0.16f), 0.3f, 0.24f);
        PeakParts.Strut(r, g, new Vector3(edge.x, Top - 0.26f, 87.6f), Vector3.forward, 1.05f, 0.18f);
        PeakParts.Strut(r, g, new Vector3(edge.x, Top - 0.26f, 89.4f), Vector3.forward, 1.3f, 0.18f);
        foreach (var (from, to) in new[] { (-1.7f, -0.22f), (0.22f, 1.7f) }) PeakParts.Beam(r, edge + new Vector3(from, 0.05f, 0.02f), edge + new Vector3(to, 0.05f, 0.02f), 0.14f, 0.2f, PeakParts.Dark);
        PeakParts.Pole(g, new Vector3(post.x, 11.5f, post.z), post + Vector3.up * 1.1f, 0.095f, PeakParts.Timber, 9);
        foreach (float up in new[] { 0.5f, 0.56f, 0.62f }) PeakParts.Lashed(g, post + Vector3.up * up, 0.112f, 0.05f);
        var stands = new Vector3(hook.x - 0.13f, Top - 0.2f, Tip + 0.12f);
        PeakParts.Pole(g, stands, new Vector3(stands.x, hook.y + 0.35f, stands.z), 0.06f, PeakParts.Timber, 7);
        PeakParts.Pole(g, new Vector3(stands.x - 0.05f, hook.y - 0.12f, stands.z), hook + new Vector3(0.28f, -0.12f, 0f), 0.035f, PeakParts.Timber, 6);
        PeakParts.Pole(g, hook + new Vector3(0.26f, -0.14f, 0f), hook + new Vector3(0.3f, 0.12f, 0f), 0.025f, PeakParts.Timber, 5);
        PeakParts.Line(g, new Vector3(stands.x, hook.y + 0.3f, stands.z), new Vector3(116.4f, 23.9f, 91.6f), 0.05f, 0.028f);
        PeakParts.Pole(g, new Vector3(swings.x + 0.12f, 11.6f, swings.z), swings + new Vector3(0.12f, 0.2f, 0f), 0.06f, PeakParts.Timber, 7);
        PeakParts.Pole(g, swings + new Vector3(-0.16f, -0.14f, 0f), swings + new Vector3(0.2f, -0.14f, 0f), 0.03f, PeakParts.Timber, 5);
        PeakParts.Pole(g, new Vector3(head.x + 0.14f, 11.6f, head.z), head + new Vector3(0.14f, 0.2f, 0f), 0.06f, PeakParts.Timber, 7);
        Gutter(new PeakRunnel(0.085f, swings + new Vector3(0f, -0.02f, 0.05f), head));
        var mast = new Vector3(118.5f, 24f, 91.75f);
        PeakParts.Pole(g, mast - Vector3.up * 0.3f, mast + Vector3.up * 4.6f, 0.065f, PeakParts.Timber, 7);
        PeakParts.Line(g, mast + Vector3.up * 4.5f, spout + new Vector3(0f, 0.12f, 0.4f), 0.04f, 0.024f);
        PeakParts.Line(g, mast + Vector3.up * 4.5f, Vector3.Lerp(spout, new Vector3(118.4f, 26.4f, 89f), 1f), 0.04f, 0.024f);
        PeakParts.Line(g, mast + Vector3.up * 4.5f, new Vector3(120.6f, 29.8f, 98.4f), 0.04f, 0.024f);
    }

    static void Poles(Vector3 a, Vector3 b, float drop)
    {
        foreach (var p in new[] { a, b })
        {
            var foot = p - Vector3.up * (drop + 1.6f);
            if (PeakRock.Meets(p, Vector3.down, 16f, out var on)) foot = on - Vector3.up * 0.6f;
            else if (p.x < 37f) foot = new Vector3(p.x, PeakRock.LipHigh - 0.5f, p.z);
            PeakParts.Pole(g, foot, p + Vector3.up * 0.7f, 0.11f, PeakParts.Timber, 7);
            var way = (p - (a + b) * 0.5f).normalized;
            foreach (float s in new[] { -0.8f, 0.8f })
                if (PeakRock.Meets(p, (way + new Vector3(0f, -1.5f, s * 1.4f)).normalized, 16f, out var stay)) PeakParts.Line(g, p + Vector3.up * 0.3f, stay, 0.05f);
        }
        PeakParts.Line(g, a, b, 0.12f, 0.035f);
        PeakParts.Line(g, a - Vector3.up * drop, b - Vector3.up * drop, 0.2f, 0.03f);
        g.Leaf(6, 1, (m, j) => (j == 0 ? a - Vector3.up * (drop + 0.05f) : b - Vector3.up * (drop + 0.3f)) + Vector3.Cross((b - a).normalized, Vector3.up) * (0.12f * Mathf.Cos(Mathf.PI * m / 6f)) - Vector3.up * (0.12f * Mathf.Sin(Mathf.PI * m / 6f)), PeakParts.Cane);
    }

    static void Lip()
    {
        const float Y = 20.03f, Z = 111.2f;
        for (int row = 0; row < 44; row++)
        {
            float x = Mathf.Lerp(36.4f, 22.4f, (row + 0.5f) / 44f), half = Mathf.Lerp(3.3f, 1.9f, Mathf.Clamp01((36f - x) / 13f)) + 0.12f * U(row, 1, 9941);
            r.near.Add(new KitSolid(SolidShape.Box, U(row, 3, 9942) switch { < 0.5f => PeakParts.Board, < 0.85f => PeakParts.Pale, _ => PeakParts.Dark }, -1, new Vector3(x, Y - 0.035f - 0.012f * U(row, 5, 9942), Z + 0.1f * (U(row, 4, 9942) - 0.5f)), new Vector3(0.275f, 0.07f, 2f * half), Quaternion.Euler(0f, 0.8f * (U(row, 6, 9942) - 0.5f), 0f), 0));
        }
        foreach (float s in new[] { -1f, 1f })
        {
            Vector3 root = new(42f, Y - 0.45f, Z + s * 2.3f), tip = new(22.2f, Y - 0.35f, Z + s * 1.5f);
            PeakParts.Beam(r, root, tip, 0.36f, 0.44f);
            foreach (float t in new[] { 0.52f, 0.96f }) PeakParts.Strut(r, g, Vector3.Lerp(root, tip, t) - Vector3.up * 0.2f, Vector3.right, t < 0.7f ? 1.2f : 0.75f, 0.32f);
            PeakParts.Beam(r, new Vector3(37.4f, Y - 0.4f, Z + s * 3.6f), new Vector3(37.4f, Y + 5.2f, Z + s * 3.1f), 0.34f, 0.34f);
            PeakParts.Line(g, new Vector3(37.4f, Y + 5f, Z + s * 3.1f), new Vector3(23f, Y - 0.1f, Z + s * 1.75f), 0f, 0.07f);
            PeakParts.Line(g, new Vector3(37.4f, Y + 4.7f, Z + s * 3.1f), new Vector3(30f, Y - 0.1f, Z + s * 2.4f), 0f, 0.05f);
            if (PeakRock.Meets(new Vector3(37.6f, Y + 4.9f, Z + s * 3.1f), new Vector3(1f, 0.35f, 0f).normalized, 14f, out var stay)) PeakParts.Line(g, new Vector3(37.4f, Y + 4.9f, Z + s * 3.1f), stay + Vector3.right * 0.2f, 0f, 0.07f);
        }
        for (int k = 0; k < 6; k++) PeakParts.Beam(r, new Vector3(35f - 2.4f * k, Y - 0.18f, Z - Mathf.Lerp(3.3f, 1.9f, k / 5f)), new Vector3(35f - 2.4f * k, Y - 0.18f, Z + Mathf.Lerp(3.3f, 1.9f, k / 5f)), 0.16f, 0.2f, PeakParts.Dark);
        PeakParts.Beam(r, new Vector3(37.4f, Y + 5f, Z - 3.7f), new Vector3(37.4f, Y + 5f, Z + 3.7f), 0.3f, 0.3f);
        r.near.Add(new KitSolid(SolidShape.Box, PeakParts.Pale, -1, new Vector3(33.6f, Y + 0.42f, Z + 2.5f), new Vector3(2.4f, 0.07f, 0.42f), Quaternion.Euler(0f, 4f, 0f), 0));
        foreach (float x in new[] { 32.7f, 34.5f }) PeakParts.Rock(g, new Vector3(x, Y + 0.2f, Z + 2.5f), 0.26f, (int)x);
        PeakParts.Beam(r, new Vector3(23.4f, Y - 0.3f, Z - 1.8f), new Vector3(23.4f, Y + 1.7f, Z - 1.8f), 0.14f, 0.14f);
        PeakParts.Lamp(r, g, new Vector3(37.4f, Y + 4.1f, Z - 1.2f), 1.5f);
        PeakParts.Hanging(g, new Vector3(23.4f, Y + 1.66f, Z - 1.8f), new Vector3(23.5f, Y + 1.66f, Z - 2.7f), 0.3f, PeakParts.Blue, 3, 0.16f);
    }

    static void Market(Action<string, Vector3, Action<Vector3>> put)
    {
        const float Y = PeakRock.MarketHigh + 0.05f;
        var stalls = new (float x, float z, int kind)[] { (86.8f, 82.4f, 0), (92.2f, 83.6f, 1), (101.4f, 82.8f, 2), (104f, 87.4f, 3), (91.6f, 88f, 4), (97.4f, 87.2f, 5), (96.6f, 82f, 6), (102.6f, 79.8f, 1), (106.6f, 90f, 0) };
        foreach (var (x, z, kind) in stalls)
            put("a market cloth", new Vector3(x, Y, z), at =>
            {
                r.near.Add(new KitSolid(SolidShape.Box, kind % 2 == 0 ? PeakParts.Cloth : PeakParts.Grey, -1, at + Vector3.up * 0.012f, new Vector3(2.7f, 0.02f, 1.9f), Quaternion.Euler(0f, 14f * (U(kind, 1, 9951) - 0.5f), 0f), 0));
                foreach (float s in new[] { -1f, 1f })
                    foreach (float t in new[] { -1f, 1f }) PeakParts.Rock(g, at + new Vector3(s * 1.25f, 0.08f, t * 0.85f), 0.12f, (int)(s * 3f + t + kind));
                for (int k = 0; k < 9; k++)
                {
                    var p = at + new Vector3(-0.95f + 0.95f * (k % 3) + 0.42f * (U(kind, k, 9952) - 0.5f), 0.02f, -0.55f + 0.55f * (k / 3) + 0.3f * (U(kind, k, 9957) - 0.5f));
                    if (U(kind, k, 9958) < 0.16f) continue;
                    if (kind == 0) PeakParts.Basket(g, p, 0.34f + 0.1f * U(kind, k, 9953), k, k % 2 == 0 ? PeakParts.Bare : PeakParts.Young);
                    else if (kind == 1) for (int m = 0; m < 3; m++) r.near.Add(new KitSolid(SolidShape.Box, (k + m) % 5 == 0 ? PeakParts.Blue : m % 2 == 0 ? PeakParts.Cloth : PeakParts.Grey, -1, p + Vector3.up * (0.05f + 0.09f * m), new Vector3(0.5f, 0.085f, 0.36f), Quaternion.Euler(0f, 9f * m, 0f), 0));
                    else if (kind == 2) g.Tube(new[] { 0f, 0.12f, 0.26f, 0.34f }.Select(y => p + Vector3.up * y).ToArray(), t => 0.09f + 0.06f * Mathf.Sin(Mathf.PI * t), 8, (_, _) => k % 3 == 0 ? PeakParts.Soot : PeakParts.Bare);
                    else if (kind == 3) for (int m = 0; m < 3; m++) g.Tube(Enumerable.Range(0, 11).Select(q => p + new Vector3(0.2f * Mathf.Cos(0.628f * q), 0.03f + 0.05f * m, 0.2f * Mathf.Sin(0.628f * q))).ToArray(), _ => 0.027f, 5, (_, _) => k % 2 == 0 ? PeakParts.Rope : PeakParts.Mat, null, false);
                    else if (kind == 4) PeakParts.Rock(g, p + Vector3.up * 0.08f, 0.13f + 0.05f * U(kind, k, 9954), k, k % 2 == 0 ? PeakParts.Cloth : PeakParts.Mat);
                    else PeakParts.Pole(g, p, p + new Vector3(0.05f, 0.02f, 0.6f), 0.035f, k % 2 == 0 ? PeakParts.Young : PeakParts.Cane);
                }
            });
        put("the market's cloths", new Vector3(94f, Y, 84f), _ =>
        {
            Vector3 P(float x, float z, float up) => new(x, Y + up, z);
            foreach (var (x, z, high) in new[] { (84.6f, 80.2f, 3.4f), (90.4f, 80.4f, 3.7f), (84.8f, 85f, 3.2f), (90.2f, 85.6f, 3.4f), (99.6f, 80.4f, 3.7f), (105f, 80.2f, 3.3f), (99.4f, 85.4f, 3.4f), (105.4f, 85.2f, 3.2f) }) PeakParts.Pole(g, P(x, z, -0.3f), P(x, z, high + 0.2f), 0.075f, PeakParts.Cane, 7);
            PeakParts.Awning(g, P(84.6f, 80.2f, 3.4f), P(90.4f, 80.4f, 3.7f), P(90.2f, 85.6f, 3.4f), P(84.8f, 85f, 3.2f), 0.32f, PeakParts.Cloth);
            PeakParts.Awning(g, P(99.6f, 80.4f, 3.7f), P(105f, 80.2f, 3.3f), P(105.4f, 85.2f, 3.2f), P(99.4f, 85.4f, 3.4f), 0.32f, PeakParts.Grey);
            for (int k = 0; k < 7; k++) PeakParts.Hanging(g, P(100f + 0.7f * k, 85.3f, 3.25f), P(100.55f + 0.7f * k, 85.3f, 3.22f), 0.9f + 0.4f * U(k, 1, 9955), k == 2 ? PeakParts.Blue : k % 2 == 0 ? PeakParts.Cloth : PeakParts.Grey, k);
        });
        put("the dyer's cloths", new Vector3(108f, Y, 91.4f), _ =>
        {
            foreach (float x in new[] { 104.6f, 108.2f, 111.8f }) PeakParts.Pole(g, new Vector3(x, Y - 0.2f, 91.2f), new Vector3(x, Y + 4.3f, 91.2f), 0.07f, PeakParts.Cane, 7);
            PeakParts.Pole(g, new Vector3(104.3f, Y + 4.15f, 91.2f), new Vector3(112.1f, Y + 4.2f, 91.2f), 0.05f);
            for (int k = 0; k < 8; k++) PeakParts.Hanging(g, new Vector3(104.75f + 0.9f * k, Y + 4.1f, 91.2f), new Vector3(105.45f + 0.9f * k, Y + 4.1f, 91.2f), k % 3 == 1 ? 1.5f : 1.9f + 0.2f * U(k, 2, 9956), k % 3 == 1 ? PeakParts.Cloth : k == 6 ? PeakParts.Grey : PeakParts.Blue, k, 0.12f);
        });
        put("the rope maker's coils", new Vector3(102.9f, Y, 93.4f), at =>
        {
            for (int n = 1; n < 3; n++)
                for (int m = 0; m < 5; m++) g.Tube(Enumerable.Range(0, 13).Select(q => at + new Vector3(0.85f * (n - 1.5f) + 0.33f * Mathf.Cos(0.5236f * q), 0.06f + 0.1f * m, 1f + 0.33f * Mathf.Sin(0.5236f * q))).ToArray(), _ => 0.052f, 5, (_, _) => n == 2 ? PeakParts.Mat : PeakParts.Rope, null, false);
        });
        put("a rack of drying food", new Vector3(89f, Y, 79.6f), at =>
        {
            foreach (float s in new[] { -1f, 1f }) PeakParts.Pole(g, at + new Vector3(s * 1.5f, -0.1f, 0f), at + new Vector3(s * 1.5f, 1.8f, 0f), 0.05f);
            foreach (float y in new[] { 1.1f, 1.7f })
            {
                PeakParts.Pole(g, at + new Vector3(-1.6f, y, 0f), at + new Vector3(1.6f, y, 0f), 0.03f);
                for (int k = 0; k < 13; k++) g.Tube(new[] { at + new Vector3(-1.35f + 0.22f * k, y, 0.02f), at + new Vector3(-1.35f + 0.22f * k, y - 0.2f, 0.03f), at + new Vector3(-1.35f + 0.22f * k, y - 0.36f, 0.02f) }, t => 0.04f * (1.15f - t), 5, (_, _) => k % 4 == 0 ? PeakParts.Dark : k % 2 == 0 ? PeakParts.OldMat : PeakParts.Mat);
            }
        });
        put("the well of the market", new Vector3(98.25f, Y, 93.55f), at =>
        {
            Tub(at, 0.5f);
            for (int k = 0; k < 2; k++) PeakParts.Basket(g, at + new Vector3(-0.85f, 0f, 0.25f - 0.5f * k), 0.36f, k);
        });
    }

    static void Goat(Vector3 at, float turn, int seed)
    {
        var by = Quaternion.Euler(0f, turn, 0f);
        Vector3 P(float x, float y, float z) => at + by * new Vector3(x, y, z);
        string coat = U(seed, 1, 9961) switch { < 0.4f => PeakParts.Cloth, < 0.7f => PeakParts.Grey, _ => PeakParts.Dark };
        bool eats = U(seed, 2, 9961) < 0.5f;
        g.Tube(new[] { P(0f, 0.52f, -0.4f), P(0f, 0.57f, -0.3f), P(0f, 0.55f, 0f), P(0f, 0.6f, 0.28f), P(0f, 0.62f, 0.38f) }, t => 0.06f + 0.14f * Mathf.Sin(Mathf.PI * Mathf.Clamp01(0.12f + 0.8f * t)), 8, (_, _) => coat);
        var head = eats ? P(0f, 0.3f, 0.72f) : P(0f, 0.95f, 0.6f);
        g.Tube(new[] { P(0f, 0.62f, 0.3f), Vector3.Lerp(P(0f, 0.65f, 0.36f), head, 0.6f), head }, t => 0.1f - 0.03f * t, 7, (_, _) => coat);
        var nose = head + by * new Vector3(0f, eats ? -0.12f : -0.07f, 0.17f);
        g.Tube(new[] { head - (nose - head) * 0.35f, head, nose }, t => 0.075f - 0.03f * t, 7, (_, _) => coat);
        foreach (float s in new[] { -1f, 1f })
        {
            g.Tube(new[] { head + by * new Vector3(s * 0.04f, 0.05f, -0.02f), head + by * new Vector3(s * 0.08f, 0.17f, -0.1f), head + by * new Vector3(s * 0.14f, 0.2f, -0.23f) }, t => 0.022f * (1.1f - t), 5, (_, _) => PeakParts.Soot);
            g.Tube(new[] { head + by * new Vector3(s * 0.05f, 0.03f, -0.03f), head + by * new Vector3(s * 0.15f, -0.01f, -0.05f) }, t => 0.028f * (1.1f - 0.6f * t), 4, (_, _) => coat);
            foreach (float z in new[] { -0.28f, 0.25f }) g.Tube(new[] { P(s * 0.1f, 0.5f, z), P(s * 0.11f, 0.26f, z - 0.03f), P(s * 0.1f, 0f, z) }, t => 0.045f - 0.02f * t, 5, (_, j) => j > 1 ? PeakParts.Soot : coat);
        }
        g.Tube(new[] { P(0f, 0.6f, -0.4f), P(0f, 0.68f, -0.5f) }, t => 0.035f * (1.2f - t), 5, (_, _) => coat);
    }

    static Vector3 At(SettlementBuilding h, float x, float y, float z)
    {
        var (corner, turn) = MadePlace.Upright(h);
        return corner + turn * new Vector3(x, y, z);
    }

    static void Beside(SettlementBuilding h, int i, Action<string, Vector3, Action<Vector3>> put)
    {
        bool ledge = !PeakHangingKit.Hangs(h) && !PeakHangingKit.Stands(h);
        put("by a door", At(h, h.wide * 0.8f, 0f, -0.4f), _ =>
        {
            float y = -0.08f;
            if (ledge && h.floor < 26f && h.floor > 5f && h.floor < 17f | h.floor > 20f)
                switch (i % 5)
                {
                    case 0: for (int k = 0; k < 3; k++) PeakParts.Basket(g, At(h, h.wide - 0.3f - 0.5f * k, y, -0.45f - 0.12f * (k % 2)), 0.42f - 0.05f * k, i + k, k == 1 ? PeakParts.Young : null); break;
                    case 1: for (int k = 0; k < 7; k++) PeakParts.Pole(g, At(h, h.wide - 0.95f, y + 0.09f + 0.13f * (k / 3), -0.32f - 0.14f * (k % 3)), At(h, h.wide + 0.25f, y + 0.09f + 0.13f * (k / 3), -0.32f - 0.14f * (k % 3)), 0.065f, k % 3 == 0 ? PeakParts.Cane : PeakParts.Timber); break;
                    case 2:
                        r.near.Add(new KitSolid(SolidShape.Box, PeakParts.Stone, -1, At(h, h.wide - 0.75f, 0.16f, -0.4f), new Vector3(1.4f, 0.4f, 0.42f), Quaternion.Euler(0f, h.Turn, 0f), 0));
                        PeakParts.Rock(g, At(h, h.wide - 0.3f, 0.45f, -0.4f), 0.13f, i);
                        break;
                    case 3: for (int k = 0; k < 2; k++) g.Tube(new[] { 0f, 0.1f, 0.3f, 0.46f, 0.52f }.Select(u => At(h, h.wide - 0.35f - 0.5f * k, y + u * (1f - 0.25f * k), -0.42f)).ToArray(), t => t > 0.9f ? 0.1f : 0.12f + 0.09f * Mathf.Sin(Mathf.PI * t), 11, (_, j) => j > 3 ? PeakParts.Dark : PeakParts.Deep); break;
                    default: for (int k = 0; k < 2; k++) g.Tube(Enumerable.Range(0, 11).Select(q => At(h, h.wide - 0.5f + 0.27f * Mathf.Cos(0.628f * q), y + 0.05f + 0.07f * k, -0.5f + 0.27f * Mathf.Sin(0.628f * q))).ToArray(), _ => 0.035f, 5, (_, _) => PeakParts.Rope, null, false); break;
                }
            if (!ledge) for (int k = 0; k < 3; k++) PeakParts.Hanging(g, At(h, h.wide * 0.2f + 0.62f * k, h.eaves - 1.2f - 0.02f * k, h.deep + 0.42f), At(h, h.wide * 0.2f + 0.5f + 0.62f * k, h.eaves - 1.2f - 0.02f * k, h.deep + 0.42f), 0.75f + 0.3f * U(i, k, 9971), k == i % 4 ? PeakParts.Blue : k % 2 == 0 ? PeakParts.Cloth : PeakParts.Grey, i + k);
            if (!ledge) PeakParts.Line(g, At(h, 0.1f, h.eaves - 1.15f, h.deep + 0.42f), At(h, h.wide - 0.1f, h.eaves - 1.15f, h.deep + 0.42f), 0.04f, 0.014f);
        });
        if (h.kit == PeakHangingKit.LedgeHouse && h.floor > 20f && h.floor < 26f && i % 2 == 0 || h.kit == PeakHangingKit.LiftHouse)
            put("a goat on a roof", At(h, h.wide * 0.45f, h.eaves + 0.5f, 2f), _ =>
            {
                float Up(float z) => h.eaves + 0.02f + (z + 0.55f) / (h.deep + 0.7f) * 1.08f;
                for (int k = 0; k < 2; k++)
                {
                    float z = 1.3f + 1.5f * k, x = h.wide * (0.3f + 0.4f * U(i, k, 9972));
                    Goat(At(h, x, Up(z) + 0.02f, z), 360f * U(i, k, 9973), i * 3 + k);
                }
            });
    }

    static void Ledges(Action<string, Vector3, Action<Vector3>> put)
    {
        const float High = PeakRock.HomesHigh;
        put("the reader's bench", PeakHanging.ReadersBench, at =>
        {
            var turn = Quaternion.Euler(0f, 67f, 0f);
            r.near.Add(new KitSolid(SolidShape.Box, PeakParts.Pale, -1, at + Vector3.up * 0.43f, new Vector3(2.1f, 0.07f, 0.44f), turn, 0));
            foreach (float x in new[] { -0.75f, 0.75f }) {
                r.near.Add(new KitSolid(SolidShape.Box, PeakParts.Stone, -1, at + turn * new Vector3(x, 0.08f, 0.01f), new Vector3(0.44f, 0.26f, 0.42f), turn * Quaternion.Euler(0f, 5f * x, 0f), 0));
                r.near.Add(new KitSolid(SolidShape.Box, PeakParts.Rubble, -1, at + turn * new Vector3(x * 1.03f, 0.3f, -0.01f), new Vector3(0.36f, 0.19f, 0.37f), turn * Quaternion.Euler(0f, -9f * x, 0f), 0));
            }
        });
        put("bean baskets", new Vector3(86.4f, High, 90.9f), at =>
        {
            for (int k = 0; k < 9; k++)
            {
                var p = new Vector3(74.6f + 2.3f * k + 0.9f * (U(k, 4, 9981) - 0.5f), High, 91.1f + 0.35f * U(k, 1, 9981));
                PeakParts.Basket(g, p, 0.48f + 0.24f * U(k, 3, 9981), k, PeakParts.Dark);
                for (int m = 0; m < 3; m++)
                {
                    var top = p + new Vector3(0.16f * (m - 1), 1.35f + 0.3f * U(k, m, 9982), 0.05f);
                    PeakParts.Pole(g, p + new Vector3(0.14f * (m - 1), 0.4f, 0f), top, 0.014f, PeakParts.Cane, 4);
                    for (int q = 0; q < 22; q++)
                    {
                        float a = 2.4f * q + k + m, s = 0.045f + 0.045f * U(k * 5 + m, q, 9983);
                        Vector3 from = Vector3.Lerp(p + Vector3.up * 0.5f, top, q / 21.6f), out_ = new(Mathf.Cos(a), 0.25f, Mathf.Sin(a)), side = new(-Mathf.Sin(a), 0f, Mathf.Cos(a));
                        string look = q % 3 == 0 ? PeakParts.Young : CityLooks.Moss;
                        g.Facet(from, from + out_ * s + side * s * 0.7f, from + out_ * s * 2.1f - Vector3.up * s * 0.5f, look);
                        g.Facet(from, from + out_ * s * 2.1f - Vector3.up * s * 0.5f, from + out_ * s - side * s * 0.7f, look);
                    }
                }
            }
        });
        put("the children's green", new Vector3(110.6f, High, 96f), at =>
        {
            foreach (float s in new[] { -1f, 1f }) PeakParts.Beam(r, at + new Vector3(s * 1.7f, -0.3f, 1.4f), at + new Vector3(s * 1.3f, 2.7f, 1.4f), 0.15f, 0.15f);
            PeakParts.Beam(r, at + new Vector3(-1.6f, 2.65f, 1.4f), at + new Vector3(1.6f, 2.65f, 1.4f), 0.14f, 0.14f);
            foreach (float s in new[] { -0.24f, 0.24f }) PeakParts.Line(g, at + new Vector3(s, 2.6f, 1.4f), at + new Vector3(s, 0.52f, 1.4f), 0f);
            r.near.Add(new KitSolid(SolidShape.Box, PeakParts.Pale, -1, at + new Vector3(0f, 0.5f, 1.4f), new Vector3(0.62f, 0.05f, 0.26f), Quaternion.identity, 0));
            for (int k = 0; k < 5; k++) PeakParts.Rock(g, at + new Vector3(-2.2f + 0.75f * k, 0.1f, -0.6f + 0.3f * (k % 2)), 0.28f, k);
            PeakParts.Beam(r, at + new Vector3(2.7f, -0.3f, -1.4f), at + new Vector3(2.7f, 1.3f, -1.4f), 0.16f, 0.16f);
            PeakParts.Line(g, at + new Vector3(2.7f, 1f, -1.4f), at + new Vector3(0.9f, 0.55f, -1.2f), 0.18f, 0.02f, 6, PeakParts.Blue);
            Goat(at + new Vector3(2f, 0f, 1.6f), 210f, 91);
            Goat(at + new Vector3(-2.4f, 0f, 2.6f), 30f, 95);
        });
        put("the net mender's frame", new Vector3(62.8f, PeakRock.HollowHigh, 100.4f), at =>
        {
            foreach (float s in new[] { -1f, 1f }) PeakParts.Pole(g, at + new Vector3(s * 1.4f, 0f, 0f), at + new Vector3(s * 1.4f, 2f, 0.1f), 0.06f);
            PeakParts.Pole(g, at + new Vector3(-1.6f, 1.95f, 0.1f), at + new Vector3(1.6f, 1.95f, 0.1f), 0.05f);
            for (int k = 0; k <= 9; k++) PeakParts.Line(g, at + new Vector3(-1.35f + 0.3f * k, 1.95f, 0.1f), at + new Vector3(-1.35f + 0.3f * k, 0.3f, 0.05f), 0f, 0.007f, 1, PeakParts.Grey);
            for (int k = 0; k < 7; k++) PeakParts.Line(g, at + new Vector3(-1.4f, 0.4f + 0.24f * k, 0.07f), at + new Vector3(1.4f, 0.4f + 0.24f * k, 0.07f), 0f, 0.007f, 1, PeakParts.Grey);
            PeakParts.Basket(g, at + new Vector3(1.9f, 0f, -0.3f), 0.5f, 4, PeakParts.Grey);
        });
        put("a carried kite", new Vector3(97.4f, 17f, 62.6f), at =>
        {
            PeakParts.Pole(g, at + new Vector3(-0.9f, 0.05f, 0.5f), at + new Vector3(0.5f, 1.7f, -0.4f), 0.022f, PeakParts.Cane, 5);
            PeakParts.Pole(g, at + new Vector3(-1f, 1.2f, -0.2f), at + new Vector3(0.9f, 0.7f, 0.4f), 0.02f, PeakParts.Cane, 5);
            foreach (var (a, b, c) in new[] { (new Vector3(-0.9f, 0.05f, 0.5f), new Vector3(-1f, 1.2f, -0.2f), new Vector3(0.5f, 1.7f, -0.4f)), (new Vector3(-0.9f, 0.05f, 0.5f), new Vector3(0.5f, 1.7f, -0.4f), new Vector3(0.9f, 0.7f, 0.4f)) })
            {
                g.Facet(at + a, at + b, at + c, PeakParts.Blue);
                g.Facet(at + a, at + c, at + b, PeakParts.Blue);
            }
        });
        foreach (var (x, y, z, n) in new[] { (152.4f, 4.05f, 89f, 0), (162.6f, 4.05f, 87f, 1), (166.4f, 4f, 94.4f, 2), (84.6f, 12.05f, 87.6f, 3), (105.4f, 12.05f, 90.2f, 4), (77.6f, 14f, 102.4f, 5), (131.6f, 24f, 96.2f, 6), (161.8f, 4.05f, 89.4f, 7) })
            put("what came up", new Vector3(x, y, z), at =>
            {
                for (int k = 0; k < 4; k++)
                {
                    var p = at + new Vector3(0.62f * (k % 2), 0f, 0.55f * (k / 2));
                    if ((k + n) % 3 == 0) r.near.Add(new KitSolid(SolidShape.Box, PeakParts.Pale, -1, p + Vector3.up * 0.24f, new Vector3(0.56f, 0.48f, 0.46f), Quaternion.Euler(0f, 20f * U(n, k, 9991), 0f), 0));
                    else if ((k + n) % 3 == 1) SmallThings.Sack(g, p, 0.44f, 0.44f, 0.6f, PeakParts.Grey, PeakParts.Rope, 0f, n + k, Vector3.up);
                    else PeakParts.Basket(g, p, 0.5f, n + k);
                }
            });
    }

    static void Rails(Action<string, Vector3, Action<Vector3>> put)
    {
        var lines = new[]
        {
            new[] { new Vector3(74.8f, 24f, 90.4f), new Vector3(80f, 24f, 90.2f), new Vector3(86f, 24f, 90.2f), new Vector3(94f, 24f, 90.4f) }, new[] { new Vector3(112.2f, 24f, 90.6f), new Vector3(114f, 24.04f, 91.8f), new Vector3(118f, 24.04f, 91.8f), new Vector3(122.6f, 24.04f, 91.8f) },
            new[] { new Vector3(56.8f, 7f, 90.95f), new Vector3(56.2f, 7f, 92.2f), new Vector3(56.8f, 7f, 93f) }, new[] { new Vector3(44f, 14f, 94.2f), new Vector3(43.7f, 14f, 95.2f), new Vector3(44f, 14f, 96.2f) },
            new[] { new Vector3(141.4f, 4.04f, 90.9f), new Vector3(136.4f, 7.4f, 90.9f) }, new[] { new Vector3(130.6f, 7.4f, 90.9f), new Vector3(123.4f, 12f, 91.1f), new Vector3(119.75f, 12f, 91.2f) }, new[] { new Vector3(116.25f, 12f, 91.2f), new Vector3(112.8f, 12f, 91.1f) },
            new[] { new Vector3(88.4f, 12f, 87.4f), new Vector3(80.4f, 18f, 87.6f), new Vector3(72.4f, 24f, 87.6f) }, new[] { new Vector3(132.4f, 24f, 92.2f), new Vector3(143.4f, 17f, 93f) }, new[] { new Vector3(170.6f, 17f, 93f), new Vector3(180.4f, 10.6f, 92.7f) }, new[] { new Vector3(180.4f, 10.6f, 90f), new Vector3(170.4f, 4f, 90f) },
            new[] { new Vector3(83.3f, 12f, 89.3f), new Vector3(76.2f, 7f, 90.6f) }, new[] { new Vector3(90f, 12f, 78.6f), new Vector3(96.4f, 12f, 78.6f) },
        };
        foreach (var line in lines)
            put("a rope at the hip", line[0], _ =>
            {
                foreach (var p in line) PeakParts.Pole(g, p - Vector3.up * 0.4f, p + Vector3.up * 1.05f, 0.05f, PeakParts.Timber);
                for (int i = 1; i < line.Length; i++) PeakParts.Line(g, line[i - 1] + Vector3.up * 0.98f, line[i] + Vector3.up * 0.98f, 0.09f, 0.028f);
            });
    }

    static void Lamps(Action<string, Vector3, Action<Vector3>> put)
    {
        foreach (var (x, y, z) in new[] { (146.8f, 4f, 95.2f), (136.4f, 7.4f, 94.4f), (124f, 12f, 94.8f), (115.4f, 12f, 95.4f), (82.8f, 12f, 94.7f), (106f, 12f, 91f), (98.8f, 12f, 79f), (80.8f, 14f, 97.6f), (58.2f, 14f, 101f), (74f, 24f, 95.4f), (93.4f, 24f, 90.6f), (106.8f, 24f, 95.2f), (123.4f, 24f, 95.4f), (132.4f, 24f, 95f), (171f, 17f, 95.2f), (180.8f, 10.6f, 94.8f), (76.2f, 7f, 93f), (57f, 7f, 93.2f), (40.6f, 20f, 109f), (116.2f, 18f, 113.2f) })
            put("a lamp", new Vector3(x, y, z), at =>
            {
                PeakParts.Pole(g, at - Vector3.up * 0.3f, at + Vector3.up * 2.6f, 0.055f, PeakParts.Timber);
                PeakParts.Pole(g, at + Vector3.up * 2.5f, at + new Vector3(0f, 2.55f, -0.5f), 0.03f);
                PeakParts.Lamp(r, g, at + new Vector3(0f, 2.1f, -0.46f), 1.15f);
            });
        foreach (var (x, y, z) in new[] { (47.95f, 19.55f, 105.5f), (48.75f, 21.75f, 111.7f), (55.4f, 16.1f, 105.25f) }) put("a lamp in the rock", new Vector3(x, y, z), at => PeakParts.Lamp(r, g, at, 0.9f));
    }
}
