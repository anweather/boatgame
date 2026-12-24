using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What stands between the hanging side's houses (docs/design/studies/city-from-ground/quarters/peak/), as building kit recipe pieces set in the place's own metres: the plank ways with their gaps, their beams let into the rock and their struts, the stairs and the reader's rope bridge, the market's deck and its cloths, the lift's wheel, its basket and its barrel, the split-bamboo gutters, the nets' poles, the Lip, a rope at the hip only where a child would need one, goats on the roofs, and what people leave lying. Each piece is laid by a square of 20 m, so that far ones are drawn plain.
public static class PeakHangingWorks
{
    public const float BasketHalf = 1.02f;
    public const string BasketPiece = "the basket", BarrelPiece = "the barrel";

    public static List<(KitRecipe recipe, Vector3 corner, float turn)> Pieces() => new PeakPieces().All();

    public static KitRecipe BasketAlone() => new PeakPieces().Alone();
}

public sealed partial class PeakPieces
{
    const string Id = PeakHangingKit.Id, BasketPiece = PeakHangingWorks.BasketPiece, BarrelPiece = PeakHangingWorks.BarrelPiece;
    KitRecipe r;
    Grown g;

    static float U(int k, int n, int salt) => PeakParts.U(k, n, salt);

    void New(string name)
    {
        r = new KitRecipe(Id, name, BuildingRole.Street, true, 1f, 1f, 1);
        g = new Grown(r);
    }

    public List<(KitRecipe recipe, Vector3 corner, float turn)> All()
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
        Ways(Put);
        foreach (var d in PeakWays.Decks) Put("a deck", new Vector3((d.x0 + d.x1) * 0.5f, d.high, (d.z0 + d.z1) * 0.5f), _ => Deck(d.x0, d.x1, d.z0, d.z1, d.high));
        Put("the lift's wheel", PeakHanging.Axle, _ => Wheel());
        Put(BasketPiece, PeakHanging.BasketAt, at => Basket(at, true));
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
        TheMarket(Put);
        foreach (var (h, i) in PeakHanging.Buildings.Select((h, i) => (h, i))) Beside(h, i, Put);
        Ledges(Put);
        Rails(Put);
        Lamps(Put);
        return all;
    }

    public KitRecipe Alone()
    {
        New(BasketPiece);
        Basket(Vector3.zero, false);
        return r;
    }

    void Ways(Action<string, Vector3, Action<Vector3>> put)
    {
        foreach (var w in PeakWays.All)
            for (int i = 1; i < w.line.Length; i++)
                if (w.footing is not PeakFooting.Rock) Stretch(put, w, w.line[i - 1], w.line[i]);
    }

    void Stretch(Action<string, Vector3, Action<Vector3>> put, PeakWay w, Vector3 a, Vector3 b)
    {
        int parts = Mathf.Max(1, Mathf.RoundToInt((b - a).magnitude / 9f));
        for (int k = 0; k < parts; k++)
        {
            Vector3 from = Vector3.Lerp(a, b, k / (float)parts), to = Vector3.Lerp(a, b, (k + 1f) / parts);
            int seed = Mathf.RoundToInt(from.x * 7f + from.z * 13f + from.y * 3f);
            put(w.name, (from + to) * 0.5f, _ => Laid(w, from, to, seed));
        }
    }

    static Vector3 Side(Vector3 a, Vector3 b)
    {
        var way = b - a;
        way.y = 0f;
        way = way.normalized;
        return new Vector3(way.z, 0f, -way.x);
    }

    void Held(Vector3 at, Vector3 side, float half)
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

    static Vector3 Sagged(Vector3 a, Vector3 b, float t, float sag) => Vector3.Lerp(a, b, t) - Vector3.up * (4f * sag * t * (1f - t));

    void Bridge(PeakWay w, Vector3 from, Vector3 to, Vector3 a, Vector3 b, Vector3 side, Quaternion along, int seed)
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

    void Deck(float x0, float x1, float z0, float z1, float y)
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

    void Wheel()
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

    void Basket(Vector3 at, bool hangs)
    {
        const float H = PeakHangingWorks.BasketHalf;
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
        if (hangs) PeakParts.Line(g, At(0f, 3.5f, 0f), PeakHanging.Axle + new Vector3(-PeakHanging.WheelRound - 0.03f, 0f, 0f), 0f, 0.055f);
        PeakParts.Basket(g, At(-0.66f, 0f, -0.66f), 0.5f, 3, PeakParts.Cloth);
        PeakParts.Basket(g, At(-0.7f, 0f, -0.1f), 0.42f, 5);
        PeakParts.Lamp(r, g, At(0.78f, 1.75f, -0.78f), 0.8f);
    }

    void Barrel(Vector3 at)
    {
        g.Tube(new[] { 0.1f, 0.35f, 0.95f, 1.5f, 1.75f }.Select(y => at + Vector3.up * y).ToArray(), t => 0.62f + 0.16f * Mathf.Sin(Mathf.PI * t), 14, (i, j) => j == 1 || j == 4 ? PeakParts.Rope : i % 3 == 0 ? PeakParts.Pale : PeakParts.Board);
        foreach (float s in new[] { -1f, 1f }) PeakParts.Line(g, at + new Vector3(s * 0.7f, 1.3f, 0f), at + new Vector3(0f, 2.6f, 0f), 0f, 0.04f);
    }

    void Trough()
    {
        foreach (float z in new[] { 95.4f, 89.9f })
        {
            float t = (98.4f - z) / 15.2f, y = Mathf.Lerp(7.3f, 6.35f, t) - 0.1f, x = Mathf.Lerp(161.4f, 160.7f, t);
            foreach (float s in new[] { -0.45f, 0.45f }) PeakParts.Pole(g, new Vector3(x + s, 3.9f, z), new Vector3(x - s * 0.1f, y + 0.15f, z), 0.05f);
        }
        Tub(new Vector3(150.5f, 4f, 94.7f), 0.5f);
    }

    void Tub(Vector3 at, float round)
    {
        g.Tube(new[] { 0f, 0.3f, 0.72f }.Select(y => at + Vector3.up * y).ToArray(), t => round * (0.94f + 0.08f * t), 12, (i, _) => i % 3 == 0 ? PeakParts.Pale : PeakParts.Board, null, false);
        r.near.Add(new KitSolid(SolidShape.Round, CityLooks.SpringWater, -1, at + Vector3.up * 0.6f, new Vector3(round * 1.86f, 0.03f, round * 1.86f), Quaternion.identity, 0));
    }

    void Gutter(PeakRunnel c)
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

    void Poles(Vector3 a, Vector3 b, float drop)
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

    void Lip()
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

    void Laid(PeakWay w, Vector3 a, Vector3 b, int seed)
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
            Flags(a, b, far, along, seed);
            return;
        }
        if (Mathf.Abs(rise) > 0.05f)
        {
            Steps(w, a, b, far, along, seed);
            if (hewn) return;
        }
        else Planks(w, a, b, far, along, seed);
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

    void Flags(Vector3 a, Vector3 b, float far, Quaternion along, int seed)
    {
        int flags = Mathf.Max(1, Mathf.RoundToInt(far / 0.7f));
        for (int k = 0; k < flags; k++) r.near.Add(new KitSolid(SolidShape.Box, U(seed, k, 9909) < 0.6f ? PeakParts.Stone : PeakParts.Deep, -1, Vector3.Lerp(a, b, (k + 0.5f) / flags) - Vector3.up * 0.25f, new Vector3(2.1f, 0.5f, far / flags + 0.02f), along, 0));
    }

    void Steps(PeakWay w, Vector3 a, Vector3 b, float far, Quaternion along, int seed)
    {
        var side = Side(a, b);
        float rise = b.y - a.y;
        bool hewn = w.footing == PeakFooting.Hewn;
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

    void Planks(PeakWay w, Vector3 a, Vector3 b, float far, Quaternion along, int seed)
    {
        var side = Side(a, b);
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
}
