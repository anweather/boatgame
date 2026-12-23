using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Hole = SaltParts.Hole;

// What lies between the buildings of the white salt city's quarter (docs/design/studies/city-from-ground/quarters/salt/plan.md): the quay head and its causeway on arches, the pans with their kerbs, brine and cones, the dikes one walks between them, the paving, the market's arcade, stalls and brine clock, the mats over Shade Lane, the salt hill with its benches, ladders and shoots, the greens' play things, lamps, wells, gates in the dike, boats, flamingos and all that is left lying. Every piece is laid from a datum 10 m down, in the ground's own metres.
public static class SaltQuarterWorks
{
    const string Block = SaltParts.Block, Pillar = SaltParts.Pillar, Sand = SaltParts.Sand, Palm = SaltParts.Palm, Grey = SaltParts.GreyPalm, Old = SaltParts.Old, Rose = SaltParts.Rose, Pink = SaltParts.Pink, Deep = SaltParts.Deep, Blue = SaltParts.Blue, Bush = SaltParts.Bush, Frond = SaltParts.Frond, Glass = SaltParts.Glass, Linen = CityLooks.Linen, Rope = CityLooks.Rope;
    const float Datum = 10f, Land = SaltGround.Land, Quayside = SaltQuarter.Quayside;

    static float U(int seed, int k, int salt) => SaltParts.U(seed, k, salt);

    sealed class Yard
    {
        public readonly KitRecipe r;
        readonly float x, z, datum = Datum;

        public Yard(KitRecipe r, float datum)
        {
            this.r = r;
            this.datum = datum;
        }

        public Yard(string name, float x, float z, int seed)
        {
            r = new KitRecipe(SaltParts.Id, name, BuildingRole.Street, true, 1f, 1f, seed);
            this.x = x;
            this.z = z;
        }

        public Vector3 W(float wx, float y, float wz) => new(wx - x, y + datum, wz - z);

        public void Box(string look, float x0, float y0, float z0, float x1, float y1, float z1) => r.Box(look, W(x0, y0, z0), W(x1, y1, z1));

        public (KitRecipe recipe, Vector3 corner, float turn) Laid => (r, new Vector3(x, -Datum, z), 0f);
    }

    public static void FlamingoOf(KitRecipe r, int seed) => Flamingo(new Yard(r, 0.05f), 0f, 0f, 0f, seed);

    public static void StallOf(KitRecipe r, string goods, int seed) => Stall((_, _, _) => new Yard(r, -Land), 0f, 0f, 0f, goods, seed);

    public static void BargeOf(KitRecipe r, float length, bool sail, int seed) => Barge((_, _, _) => new Yard(r, 0f), "a boat", 0f, 0f, 0f, length, sail, seed);

    public static IEnumerable<(KitRecipe recipe, Vector3 corner, float turn)> Of(SaltQuarterPlan p)
    {
        var laid = new List<Yard>();
        Yard New(string name, float x, float z)
        {
            var y = new Yard(name, x, z, 5000 + laid.Count * 13);
            laid.Add(y);
            return y;
        }
        QuayHead(New);
        Causeway(New);
        foreach (var pan in SaltGround.Pans) PanOf(New, pan);
        foreach (var w in p.ways) Walked(New, w);
        MarketSquare(New, p);
        ShadeLane(New);
        WhiteArches(New);
        Hill(New, p);
        Dike(New);
        Lamps(New, p);
        Greens(New, p);
        Wells(New, p);
        Flocks(New);
        Boats(New);
        WorksYards(New, p);
        Rows(New);
        Joined(New);
        return laid.Select(y => y.Laid).ToList();
    }

    static void Paving(Yard y, float x0, float z0, float x1, float z1, float up, float tile, int seed, bool alongZ, string a = Old, string b = Sand, float gone = 0.015f)
    {
        var s = new SaltParts.Shape(y.r, GrownShown.Whole);
        float across = alongZ ? x1 - x0 : z1 - z0, run = alongZ ? z1 - z0 : x1 - x0;
        int rows = Mathf.Max(1, Mathf.RoundToInt(run / (tile * 0.72f))), columns = Mathf.Max(1, Mathf.RoundToInt(across / tile));
        for (int j = 0; j < rows; j++)
            for (int i = -1; i < columns; i++)
            {
                float shift = j % 2 == 0 ? 0f : 0.5f, u0 = Mathf.Clamp01((i + shift) / columns), u1 = Mathf.Clamp01((i + 1f + shift) / columns);
                if (u1 - u0 < 0.01f) continue;
                float edge = Mathf.Abs((u0 + u1) * 0.5f - 0.5f) * 2f, r = U(seed, i * 57 + j, 8801);
                if (r < gone * (0.3f + edge)) continue;
                Vector2 mid = alongZ ? new Vector2(x0 + across * (u0 + u1) * 0.5f, z0 + run * (j + 0.5f) / rows) : new Vector2(x0 + run * (j + 0.5f) / rows, z0 + across * (u0 + u1) * 0.5f);
                if (Vector2.Distance(mid, SaltGround.Dome) < 5.6f) continue;
                float g = 0.016f, high = up + 0.02f + 0.012f * U(seed, i * 57 + j, 8803), v0 = run * j / rows + g, v1 = run * (j + 1f) / rows - g, c0 = across * u0 + g, c1 = across * u1 - g;
                string look = r > 0.985f ? Rose : r > 0.86f ? Pillar : r < 0.16f + 0.2f * (1f - edge) ? a : b;
                Vector3 P(float c, float v) => alongZ ? y.W(x0 + c, high, z0 + v) : y.W(x0 + v, high, z0 + c);
                s.Face(look, Vector3.up, P(c0, v0), P(c1, v0), P(c1, v1), P(c0, v1));
            }
    }

    static void QuayHead(Func<string, float, float, Yard> New)
    {
        const float x0 = 196f, x1 = 284f, z0 = 61f, z1 = 82f;
        var y = New("quay head", 240f, 70f);
        void Side(float ax, float az, float bx, float bz, Vector3 o)
        {
            var f = new SaltWalling { seed = (int)(ax + bz), thick = 0.9f, batter = 0.09f, stain = 1.9f, crust = 0f, outside = Old, proud = 0.12f };
            SaltParts.Wall(y.r, y.W(ax, 0f, az), y.W(bx, 0f, bz), Datum - 3.9f, Datum + Quayside, o, f);
        }
        Side(x0 - 0.5f, z0 - 0.5f, x1 + 0.5f, z0 - 0.5f, Vector3.back);
        Side(x0 - 0.5f, z1 + 0.5f, x1 + 0.5f, z1 + 0.5f, Vector3.forward);
        Side(x0 - 0.5f, z0 - 0.5f, x0 - 0.5f, z1 + 0.5f, Vector3.left);
        Side(x1 + 0.5f, z0 - 0.5f, x1 + 0.5f, z1 + 0.5f, Vector3.right);
        y.Box(Sand, x0, Quayside - 0.6f, z0, x1, Quayside, z1);
        foreach (var (a, b) in new[] { (x0, 218f), (218f, 240f), (240f, 262f), (262f, x1) })
        {
            var t = New("quay paving", (a + b) * 0.5f, 75f);
            Paving(t, a, a < 232f ? 74.6f : z0 + 0.4f, b, z1 - 0.3f, Quayside, 1.5f, (int)a, false, Old, Sand, 0.02f);
        }
        for (int k = 0; k < 9; k++)
        {
            float x = 235f + 6f * k;
            if (k > 7) continue;
            var b = New("mooring post", x, z0 + 0.8f);
            b.r.Begin(KitPart.Post, Pillar);
            b.r.Add(SolidShape.Smooth, k % 3 == 1 ? Old : Pillar, b.W(x, Quayside + 0.34f, z0 + 0.8f), new Vector3(0.42f, 0.68f, 0.42f), Quaternion.identity);
            b.r.Add(SolidShape.Dome, Pillar, b.W(x, Quayside + 0.74f, z0 + 0.8f), new Vector3(0.56f, 0.18f, 0.56f), Quaternion.identity);
            b.r.Add(SolidShape.Smooth, Rope, b.W(x, Quayside + 0.3f, z0 + 0.8f), new Vector3(0.5f, 0.16f, 0.5f), Quaternion.identity);
        }
        var c = New("quay crane", 262f, 66f);
        c.r.Begin(KitPart.Beam, Palm);
        c.Box(Old, 260.8f, Quayside, 64.8f, 263.2f, Quayside + 0.5f, 67.2f);
        SaltParts.Bar(c.r, Palm, c.W(261.2f, Quayside, 67f), c.W(262f, 8.4f, 64.6f), 0.3f);
        SaltParts.Bar(c.r, Palm, c.W(262.8f, Quayside, 67f), c.W(262f, 8.4f, 64.6f), 0.3f);
        SaltParts.Bar(c.r, Palm, c.W(262f, 3.2f, 67.6f), c.W(262f, 9.4f, 58.8f), 0.28f);
        SaltParts.Bar(c.r, Rope, c.W(262f, 9.3f, 58.9f), c.W(262f, 3.4f, 58.9f), 0.06f);
        SaltParts.Bar(c.r, Rope, c.W(262f, 9.3f, 58.9f), c.W(262f, 2f, 68.4f), 0.05f);
        c.r.Add(SolidShape.Smooth, Palm, c.W(262f, 2f, 68.2f), new Vector3(0.8f, 1.6f, 0.8f), Quaternion.Euler(0f, 0f, 90f));
        SaltParts.Basket(c.r, c.W(262f, 2.6f, 58.9f), 1.3f, 0.9f, Pillar, 3);
        for (int k = 0; k < 4; k++)
        {
            float x = 250f + 7.6f * k, z = 77.6f - 0.4f * (k % 2);
            var g = New("goods on the quay", x, z);
            for (int i = 0; i < 6; i++) SaltParts.Barrel(g.r, g.W(x + 0.72f * (i == 5 ? 0 : i % 3) + (i > 4 ? 0.36f : 0f), Quayside + (i == 5 ? 0.9f : 0f), z + 0.74f * (i / 3 % 2) - (i == 5 ? 0.4f : 0f)), 0.66f, 0.9f, (i + k) % 4 == 0);
            for (int i = 0; i < 5; i++) g.r.Add(SolidShape.Smooth, i % 2 == 0 ? CityLooks.OldPlait : CityLooks.Plait, g.W(x - 0.9f - 0.62f * (i % 2), Quayside + 0.3f + 0.5f * (i / 4), z + 0.62f * (i / 2 % 2)), new Vector3(0.6f, 0.62f, 0.6f), Quaternion.Euler(4f * i, 0f, 3f * i));
            if (k % 2 == 1) SaltParts.Heap(g.r, g.W(x + 3.4f, Quayside, z + 0.4f), 1.05f, 0.95f, Pillar, k, false, 14);
        }
        var m = New("the city's mark", 233.2f, 80.6f);
        m.r.Begin(KitPart.Post, Pillar);
        m.Box(Old, 232.4f, Quayside, 79.8f, 234f, Quayside + 0.4f, 81.4f);
        SaltParts.WindTower(m.r, m.W(233.2f, 0f, 80.6f).x, m.W(233.2f, 0f, 80.6f).z, 1.1f, Datum + Quayside + 0.4f, Datum + Quayside + 4.6f, 77, false);
        var s = new SaltParts.Shape(m.r);
        for (int k = 0; k < 7; k++) s.Brick(Deep, m.W(233.2f, 3.9f - 0.27f * k, 80.03f), Vector3.right, Vector3.up, Vector3.back, k % 3 == 1 ? 0.3f : 0.55f, 0.13f, 0.03f);
        SaltParts.Lantern(m.r, m.W(233.2f, 6.6f, 80.6f), 0.6f, false);
        for (int k = 0; k < 2; k++)
        {
            float x = k == 0 ? 246f : 274f;
            var t = New("quay steps", x, z0);
            for (int i = 0; i < 8; i++) t.Box(i % 3 == 1 ? Rose : Old, x + 0.36f * i, -1.2f, z0 - 1.9f, x + 0.36f * (i + 1f), Quayside - 0.2f * (i + 1f), z0 - 0.4f);
        }
    }

    static void Causeway(Func<string, float, float, Yard> New)
    {
        const float x0 = 235.4f, x1 = 244.6f, z0 = 81.6f, z1 = 149.7f;
        const int parts = 4;
        for (int k = 0; k < parts; k++)
        {
            float a = Mathf.Lerp(z0, z1, k / (float)parts), b = Mathf.Lerp(z0, z1, (k + 1f) / parts);
            var y = New("causeway", 240f, (a + b) * 0.5f);
            foreach (float s in new[] { -1f, 1f })
            {
                float x = s < 0f ? x0 : x1;
                var f = new SaltWalling { seed = 31 + k + (int)s, thick = 0.7f, batter = 0.06f, stain = 1.75f, crust = 0f, outside = Old, proud = 0.1f, ends = false };
                for (int i = 0; i < 3; i++) f.With(new Hole((b - a) * (i + 0.5f) / 3f, Datum - 2.4f, 3f, 3.25f, 1.9f));
                SaltParts.Wall(y.r, y.W(x, 0f, a), y.W(x, 0f, b), Datum - 2.4f, Datum + 1.5f, s < 0f ? Vector3.left : Vector3.right, f);
                var kerb = new SaltWalling { seed = 41 + k, thick = 0.4f, batter = 0f, crust = 0f, outside = Pillar, proud = 0.1f };
                SaltParts.Wall(y.r, y.W(x + (s < 0f ? 0.05f : -0.05f), 0f, a), y.W(x + (s < 0f ? 0.05f : -0.05f), 0f, b), Datum + 1.5f, Datum + 2.05f, s < 0f ? Vector3.left : Vector3.right, kerb);
            }
            y.Box(Sand, x0 + 0.2f, 1.12f, a, x1 - 0.2f, k == parts - 1 ? 1.5f : 1.55f, b);
            Paving(y, x0 + 0.5f, a, x1 - 0.5f, b, k == parts - 1 ? 1.5f : 1.55f, 1.4f, 60 + k, true, Old, Sand, 0.02f);
        }
    }

    static void PanOf(Func<string, float, float, Yard> New, (string name, float x0, float z0, float x1, float z1, int pink) pan)
    {
        var (name, x0, z0, x1, z1, pink) = pan;
        int seed = (int)(x0 * 3f + z0);
        float south = z0 == 208f ? 206.5f : z0 - 0.1f, north = z1 == 203.4f ? 204.9f : z1 + 0.1f;
        var b = New("brine", (x0 + x1) * 0.5f, (z0 + z1) * 0.5f);
        new SaltParts.Shape(b.r).Face(SaltParts.Pans[pink], Vector3.up, b.W(x0 - 0.1f, 0.03f, south), b.W(x1 + 0.1f, 0.03f, south), b.W(x1 + 0.1f, 0.03f, north), b.W(x0 - 0.1f, 0.03f, north));
        void Edge(float ax, float az, float bx, float bz, Vector3 outward)
        {
            float length = Mathf.Abs(bx - ax) + Mathf.Abs(bz - az);
            int parts = Mathf.Max(1, Mathf.RoundToInt(length / 13f));
            for (int k = 0; k < parts; k++)
            {
                float t0 = k / (float)parts, t1 = (k + 1f) / parts, pxa = Mathf.Lerp(ax, bx, t0), pza = Mathf.Lerp(az, bz, t0), pxb = Mathf.Lerp(ax, bx, t1), pzb = Mathf.Lerp(az, bz, t1);
                var y = New("pan kerb", (pxa + pxb) * 0.5f, (pza + pzb) * 0.5f);
                var f = new SaltWalling { seed = seed + k * 3 + (int)(outward.x * 2f + outward.z), thick = 0.95f, batter = 0.05f, stain = 0.75f, crust = 0.26f, proud = 0.03f, ends = false, cap = k % 2 == 0 ? Pillar : Block };
                SaltParts.Wall(y.r, y.W(pxa, 0f, pza), y.W(pxb, 0f, pzb), Datum - 0.25f, Datum + Land + 0.02f, outward, f);
                var s = new SaltParts.Shape(y.r);
                int teeth = Mathf.Max(3, Mathf.RoundToInt(length / parts / 0.8f));
                float Reach(int i) => 0.12f + 0.5f * Mathf.Max(0f, TestGround.Noise((pxa + pza + i * 0.8f) / 2.2f, seed * 0.1f, 8811)) + 0.14f * U(seed + k, i, 8813);
                for (int i = 0; i < teeth; i++)
                {
                    Vector3 p = y.W(Mathf.Lerp(pxa, pxb, i / (float)teeth), 0.045f, Mathf.Lerp(pza, pzb, i / (float)teeth)), q = y.W(Mathf.Lerp(pxa, pxb, (i + 1f) / teeth), 0.045f, Mathf.Lerp(pza, pzb, (i + 1f) / teeth));
                    s.Quad(i % 4 == 0 ? Rose : Pillar, p, q, q + outward * Reach(i + 1) + Vector3.down * 0.012f, p + outward * Reach(i) + Vector3.down * 0.012f, Vector3.up);
                }
            }
        }
        bool Threaded(float v) => v is 203.4f or 208f or 224.6f or 227.4f or 173f or 175.4f;
        if (!Threaded(z0)) Edge(x0, z0, x1, z0, Vector3.forward);
        else if (x1 > 206f && z0 < 210f) Edge(205.6f, z0, x1, z0, Vector3.forward);
        if (!Threaded(z1)) Edge(x0, z1, x1, z1, Vector3.back);
        if (!Threaded(x0)) Edge(x0, z0, x0, z1, Vector3.right);
        if (!Threaded(x1)) Edge(x1, z0, x1, z1, Vector3.left);
        if (name == "the cone pan")
            for (int i = 0; i < 9; i++)
            {
                float x = x0 + 4f + 5.4f * i;
                var y = New("raked cones", x, (z0 + z1) * 0.5f);
                for (int j = 0; j < 7; j++)
                {
                    if (U(seed, i * 9 + j, 8815) < 0.13f) continue;
                    float z = z0 + 3.4f + 4.8f * j + 0.5f * TestGround.Hash(i, j, 8817), high = 0.75f + 0.5f * U(seed, i * 9 + j, 8819);
                    SaltParts.Heap(y.r, y.W(x + 0.5f * TestGround.Hash(j, i, 8821), -0.05f, z), high * 1.15f, high, Pillar, i * 9 + j, false, 9);
                }
            }
        else if (name is "the back pan" or "the first pan" or "the wide pan" or "the rakers' pan" or "the west pan")
        {
            int lines = Mathf.RoundToInt((x1 - x0) / 5f);
            for (int i = 1; i < lines; i++)
            {
                if (U(seed, i, 8823) < 0.35f) continue;
                float x = Mathf.Lerp(x0, x1, i / (float)lines), from = Mathf.Lerp(z0 + 2f, z1 - 8f, U(seed, i, 8825) * 0.5f), to = Mathf.Lerp(from + 5f, z1 - 1.5f, U(seed, i, 8827));
                var y = New("raked ridge", x, (from + to) * 0.5f);
                var g = new Grown(y.r);
                int n = Mathf.Max(3, Mathf.RoundToInt((to - from) / 1.4f));
                g.Sheet(4, n, (a, j) =>
                {
                    float u = a / 4f * 2f - 1f, end = Mathf.Sin(Mathf.PI * Mathf.Clamp01((j + 0.15f) / (n + 0.3f)));
                    return y.W(x + u * 0.55f * (0.5f + 0.5f * end) + 0.2f * TestGround.Noise(j * 0.7f, i, 8829), -0.02f + 0.3f * end * (1f - u * u), Mathf.Lerp(from, to, j / (float)n));
                }, (_, j) => j % 3 == 1 ? Block : Pillar, false, false);
            }
        }
    }

    static void Walked(Func<string, float, float, Yard> New, SaltWay w)
    {
        int seed = w.name.Length * 31;
        bool raised = w.rank == SaltRank.Thread;
        for (int i = 1; i < w.line.Length; i++)
        {
            Vector2 a = w.line[i - 1], b = w.line[i];
            float la = w.level[i - 1], lb = w.level[i];
            bool alongZ = Mathf.Abs(b.y - a.y) > Mathf.Abs(b.x - a.x);
            if (raised)
            {
                float length = Vector2.Distance(a, b);
                var way = new Vector3(b.x - a.x, 0f, b.y - a.y).normalized;
                if (Mathf.Abs(la - lb) > 0.05f)
                {
                    var y = New("dike steps", (a.x + b.x) * 0.5f, (a.y + b.y) * 0.5f);
                    bool down = la > lb;
                    var foot = down ? b : a;
                    SaltParts.Stairs(y.r, y.W(foot.x, Mathf.Min(la, lb), foot.y), down ? -way : way, w.half * 2f + 0.5f, Mathf.Abs(la - lb), length, Block, true, 0.7f);
                    continue;
                }
                if (la > Land - 0.1f) continue;
                int parts = Mathf.Max(1, Mathf.RoundToInt(length / 9f));
                for (int k = 0; k < parts; k++)
                {
                    Vector2 p = Vector2.Lerp(a, b, k / (float)parts), q = Vector2.Lerp(a, b, (k + 1f) / parts), m = (p + q) * 0.5f;
                    var y = New("low dike", m.x, m.y);
                    var side = Vector3.Cross(Vector3.up, way);
                    foreach (float s in new[] { -1f, 1f })
                    {
                        var f = new SaltWalling { seed = seed + k * 5 + (int)s, thick = 0.32f, batter = 0.35f, stain = 0f, crust = 0.2f, proud = 0.05f, ends = false, outside = Rose, cap = Pillar };
                        SaltParts.Wall(y.r, y.W(p.x, 0f, p.y) + side * (s * (w.half + 0.1f)), y.W(q.x, 0f, q.y) + side * (s * (w.half + 0.1f)), Datum - 0.3f, Datum + la, side * s, f);
                    }
                    if (alongZ)
                    {
                        y.Box(Sand, m.x - w.half + 0.15f, -0.3f, Mathf.Min(p.y, q.y), m.x + w.half - 0.15f, la - 0.03f, Mathf.Max(p.y, q.y));
                        Paving(y, m.x - w.half + 0.1f, Mathf.Min(p.y, q.y), m.x + w.half - 0.1f, Mathf.Max(p.y, q.y), la - 0.03f, 0.9f, seed + k, true, Old, Sand, 0.05f);
                    }
                    else
                    {
                        y.Box(Sand, Mathf.Min(p.x, q.x), -0.3f, m.y - w.half + 0.15f, Mathf.Max(p.x, q.x), la - 0.03f, m.y + w.half - 0.15f);
                        Paving(y, Mathf.Min(p.x, q.x), m.y - w.half + 0.1f, Mathf.Max(p.x, q.x), m.y + w.half - 0.1f, la - 0.03f, 0.9f, seed + k, false, Old, Sand, 0.05f);
                    }
                }
                continue;
            }
            if (w.name is SaltQuarter.Quay or SaltQuarter.Causeway || w.rank == SaltRank.Dike || w.name == SaltQuarter.Foot) continue;
            if (w.name == SaltQuarter.MarketPlace)
            {
                for (int k = 0; k < 4; k++)
                {
                    float px = k % 2 == 0 ? 225f : 243.6f, pz = k < 2 ? 203.2f : 220.8f;
                    var y = New("market paving", px + 9f, pz + 9f);
                    Paving(y, px, pz, px + (k % 2 == 0 ? 18.6f : 19f), pz + 17.6f, Land, 1.35f, seed + k, k is 0 or 3, Old, Sand, 0.03f);
                }
                continue;
            }
            float tile = w.rank == SaltRank.Main ? 1.45f : w.rank == SaltRank.Street ? 1f : 0.72f, l0 = Mathf.Min(alongZ ? a.y : a.x, alongZ ? b.y : b.x), l1 = Mathf.Max(alongZ ? a.y : a.x, alongZ ? b.y : b.x);
            if (w.name == SaltQuarter.White) (l0, l1) = (158f, 203f);
            if (w.name == SaltQuarter.HillStreet) (l0, l1) = (238.4f, 300f);
            if (w.name == SaltQuarter.Weighers) (l0, l1) = (244f, 330f);
            if (w.name is SaltQuarter.PalmStreet) (l0, l1) = (245f, 300f);
            if (w.name == SaltQuarter.Yard) (l0, l1) = (214f, 268f);
            if (w.name == SaltQuarter.Mirror) (l0, l1) = (263f, 331f);
            int cuts = Mathf.Max(1, Mathf.RoundToInt((l1 - l0) / 14f));
            for (int k = 0; k < cuts; k++)
            {
                float v0 = Mathf.Lerp(l0, l1, k / (float)cuts), v1 = Mathf.Lerp(l0, l1, (k + 1f) / cuts), mid = (v0 + v1) * 0.5f, off = alongZ ? Mathf.Lerp(a.x, b.x, (mid - a.y) / (b.y - a.y)) : a.y;
                var y = alongZ ? New("paving", off, mid) : New("paving", mid, off);
                if (alongZ) Paving(y, off - w.half, v0, off + w.half, v1, Land, tile, seed + k, true);
                else Paving(y, v0, off - w.half, v1, off + w.half, Land, tile, seed + k, false);
            }
        }
    }

    static void Stall(Func<string, float, float, Yard> New, float x, float z, float turn, string goods, int seed)
    {
        var y = New("market stall", x, z);
        var by = Quaternion.Euler(0f, turn, 0f);
        Vector3 L(float a, float up, float b) => y.W(x, Land + up, z) + by * new Vector3(a, 0f, b);
        void Solid(SolidShape s, string look, Vector3 at, Vector3 size) => y.r.Add(s, look, at, size, by);
        y.r.Begin(KitPart.Plank, Palm);
        foreach (float a in new[] { -1.3f, 1.3f })
        {
            SaltParts.Bar(y.r, Palm, L(a, 0f, 1f), L(a, 2.75f, 1f), 0.08f);
            SaltParts.Bar(y.r, Palm, L(a, 0f, -0.75f), L(a, 2.2f, -0.75f), 0.08f);
        }
        SaltParts.Awning(y.r, L(-1.6f, 2.8f, 1.1f), L(1.6f, 2.8f, 1.1f), L(1.6f, 2.15f, -1.25f), L(-1.6f, 2.15f, -1.25f), seed % 2 == 0 ? Pink : Deep, 0.22f, seed, seed % 3 == 0 ? Linen : null);
        Solid(SolidShape.Box, Block, L(-0.95f, 0.36f, -0.1f), new Vector3(0.34f, 0.72f, 0.8f));
        Solid(SolidShape.Box, Block, L(0.95f, 0.36f, -0.1f), new Vector3(0.34f, 0.72f, 0.8f));
        Solid(SolidShape.Box, Palm, L(0f, 0.76f, -0.1f), new Vector3(2.5f, 0.07f, 1f));
        for (int k = 0; k < 8; k++)
        {
            var at = L(-0.98f + 0.28f * k, 0.8f, -0.32f + 0.42f * (k % 2));
            switch (goods)
            {
                case "salt": SaltParts.Cone(y.r, at, 0.3f, 0.28f + 0.2f * U(seed, k, 8831)); break;
                case "cloth": Solid(SolidShape.Box, k % 3 == 0 ? Rose : k % 3 == 1 ? Pink : Deep, at + Vector3.up * 0.1f, new Vector3(0.25f, 0.2f, 0.4f)); break;
                case "glass": Solid(SolidShape.Round, k % 3 == 0 ? Pink : Glass, at + Vector3.up * 0.14f, new Vector3(0.12f, 0.28f, 0.12f)); break;
                case "dates": SaltParts.Basket(y.r, at, 0.32f, 0.2f, CityLooks.DarkWood, seed + k); break;
                case "shrimp": SaltParts.Basket(y.r, at, 0.34f, 0.16f, k % 2 == 0 ? Pink : Deep, seed + k); break;
                default: Solid(SolidShape.Dome, CityLooks.OchreBoard, at + Vector3.up * 0.05f, new Vector3(0.27f, 0.12f, 0.24f)); break;
            }
        }
        SaltParts.Basket(y.r, L(-1.75f, 0f, -0.4f), 0.62f, 0.4f, goods == "dates" ? CityLooks.DarkWood : goods == "salt" ? Pillar : null, seed);
        SaltParts.Lantern(y.r, L(0f, 1.95f, -1.05f), 0.28f, true);
    }

    static void MarketSquare(Func<string, float, float, Yard> New, SaltQuarterPlan p)
    {
        foreach (var (x, z, turn, goods, seed) in new[] { (230.4f, 211.4f, 90f, "cloth", 2), (234f, 214.6f, 0f, "shrimp", 11), (230.2f, 228.4f, 90f, "salt", 3), (233.6f, 230.6f, 0f, "dates", 4), (247f, 231.6f, 200f, "glass", 5), (251.4f, 233f, 180f, "bread", 13), (259.6f, 236f, 180f, "shrimp", 6), (246.2f, 206.4f, 20f, "bread", 9), (259.4f, 213f, -80f, "salt", 8) }) Stall(New, x, z, turn, goods, seed);
        foreach (var (x0, z0, wide, deep, seed) in new[] { (227.8f, 209.8f, 8.4f, 6.4f, 3), (228.4f, 226.4f, 7f, 5.6f, 4), (244.6f, 229.6f, 8.2f, 5.4f, 5) })
        {
            var y = New("shade mats on palm posts", x0 + wide * 0.5f, z0 + deep * 0.5f);
            y.r.Begin(KitPart.Post, Palm);
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 2; j++) SaltParts.Bar(y.r, i == 1 ? Grey : Palm, y.W(x0 + 0.2f + (wide - 0.4f) * i * 0.5f, Land, z0 + 0.2f + (deep - 0.4f) * j), y.W(x0 + 0.2f + (wide - 0.4f) * i * 0.5f + 0.1f * (i - 1), 5.1f + 0.35f * (i == 1 ? 1f : 0f), z0 + 0.2f + (deep - 0.4f) * j), 0.16f);
            for (int j = 0; j < 4; j++) SaltParts.Bar(y.r, Grey, y.W(x0 - 0.3f, 5.15f, z0 + 0.2f + (deep - 0.4f) * j / 3f), y.W(x0 + wide + 0.3f, 5.2f, z0 + 0.2f + (deep - 0.4f) * j / 3f), 0.1f);
            SaltParts.Matting(y.r, y.W(x0, 5.28f, z0), wide, deep, true, seed, seed == 4 ? Frond : Bush, 0.13f);
        }
        void Arcade(string name, float x, float z0, float z1, int n, int gate)
        {
            var y = New(name, x, (z0 + z1) * 0.5f);
            var f = new SaltWalling { seed = 91 + n, thick = 0.8f, batter = 0.01f, crust = 0.18f, proud = 0.04f };
            float each = (z1 - z0) / n;
            for (int k = 0; k < n; k++) f.With(new Hole(each * (k + 0.5f), Datum + Land - 0.1f, each - 0.9f, k == gate ? 4.3f : 3.5f, k == gate ? 1.9f : 1.6f));
            SaltParts.Wall(y.r, y.W(x + 0.4f, 0f, z0), y.W(x + 0.4f, 0f, z1), Datum + Land - 0.2f, Datum + Land + 4.7f, Vector3.right, f);
            y.r.Begin(KitPart.Wall, Pillar);
            for (int k = 0; k <= n; k++)
            {
                float z = z0 + each * k;
                y.r.Add(SolidShape.Box, Pillar, y.W(x, Land + 4.95f, z), new Vector3(0.5f, 0.5f, 0.5f), Quaternion.identity);
                y.r.Add(SolidShape.Pyramid, Pillar, y.W(x, Land + 5.4f, z), new Vector3(0.6f, 0.45f, 0.6f), Quaternion.identity);
            }
            for (int k = 0; k < n; k++) SaltParts.Lantern(y.r, y.W(x - 0.02f, Land + (k == gate ? 3.75f : 2.95f), z0 + each * (k + 0.5f)), 0.36f, true);
        }
        Arcade("the market's arcade", 263.4f, 209.8f, 242.2f, 7, 3);
        var c = New("brine clock", 240.6f, 224.6f);
        SaltThings.Put(c.r, "the market's brine clock", 0f, Datum + Land + 0.45f, 0f, 200f, SaltThings.Trade("brine clock", 5));
        c.Box(Old, 239.6f, Land, 223.8f, 241.6f, Land + 0.25f, 225.6f);
        c.Box(Pillar, 239.85f, Land + 0.25f, 224f, 241.35f, Land + 0.45f, 225.4f);
        foreach (var (x, z, along) in new[] { (246.6f, 226.8f, true), (258.4f, 218f, false), (236f, 207f, true), (228.6f, 219f, false) })
        {
            var b = New("salt bench", x, z);
            b.Box(Block, x - (along ? 1.1f : 0.28f), Land, z - (along ? 0.28f : 1.1f), x + (along ? 1.1f : 0.28f), Land + 0.42f, z + (along ? 0.28f : 1.1f));
            b.Box(Pink, x - (along ? 0.9f : 0.25f), Land + 0.42f, z - (along ? 0.25f : 0.9f), x + (along ? 0.2f : 0.25f), Land + 0.48f, z + (along ? 0.25f : 0.2f));
        }
        for (int k = 0; k < 3; k++)
        {
            float z = 210f + 11f * k;
            var y = New("streamers", 241f, z);
            Vector3 a = y.W(225.2f, 5.4f, z), b = k == 1 ? y.W(246.4f, 5.6f, 221f) : y.W(263f, 5.9f, k == 0 ? 211f : 236f);
            int n = 16;
            var s = new SaltParts.Shape(y.r, GrownShown.Whole);
            Vector3 At(float t) => Vector3.Lerp(a, b, t) + Vector3.down * (1.1f * 4f * t * (1f - t));
            for (int i = 0; i < n; i++)
            {
                SaltParts.Bar(y.r, Rope, At(i / (float)n), At((i + 1f) / n), 0.022f);
                var m = At((i + 0.5f) / n);
                foreach (int side in new[] { -1, 1 }) s.Quad(i % 3 == 0 ? Deep : i % 3 == 1 ? Linen : Pink, m + Vector3.left * 0.2f, m + Vector3.right * 0.2f, m + new Vector3(0.05f, -0.6f, 0.06f), m + new Vector3(-0.05f, -0.6f, 0.06f), Vector3.forward * side);
            }
        }
    }

    static void WhiteArches(Func<string, float, float, Yard> New)
    {
        foreach (var (z, y0, high) in new[] { (166.6f, 4.35f, 2.35f), (185.6f, 4.35f, 3f), (200.4f, 4.35f, 2.35f) })
        {
            var y = New("an arch over the White Way", 240f, z);
            const int n = 16;
            var s = new SaltParts.Shape(y.r);
            const float x0 = 234.6f, x1 = 245.4f, half = 0.42f;
            float Under(float t) => y0 - 1.7f + (high + 0.4f) * (1f - Mathf.Pow(Mathf.Abs(2f * t - 1f), 2.3f));
            float Over(float t) => Under(t) + 0.62f + 0.75f * Mathf.Pow(Mathf.Abs(2f * t - 1f), 4f);
            for (int i = 0; i < n; i++)
            {
                float a = i / (float)n, b = (i + 1f) / n, xa = Mathf.Lerp(x0, x1, a), xb = Mathf.Lerp(x0, x1, b), wide = half;
                string look = i % 6 == 2 ? Old : i % 2 == 0 ? Block : Pillar;
                foreach (float e in new[] { -1f, 1f }) s.Quad(look, y.W(xa, Under(a), z + e * wide), y.W(xb, Under(b), z + e * wide), y.W(xb, Over(b), z + e * wide), y.W(xa, Over(a), z + e * wide), Vector3.forward * e);
                s.Quad(Pillar, y.W(xa, Under(a), z - wide), y.W(xb, Under(b), z - wide), y.W(xb, Under(b), z + wide), y.W(xa, Under(a), z + wide), Vector3.down);
                s.Quad(Pillar, y.W(xa, Over(a), z - wide), y.W(xb, Over(b), z - wide), y.W(xb, Over(b), z + wide), y.W(xa, Over(a), z + wide), Vector3.up);
            }
            SaltParts.Lantern(y.r, y.W(240f, Under(0.5f) - 0.75f, z), 0.46f, true);
            if (high < 2.5f) continue;
            SaltParts.WindTower(y.r, y.W(240f, 0f, z).x, y.W(240f, 0f, z).z, 1.15f, Datum + Over(0.5f) - 0.1f, Datum + Over(0.5f) + 2.9f, 17, false);
        }
        foreach (var (z0, z1, xa, xb, look, seed) in new[] { (177f, 182.4f, 235f, 240.6f, Pink, 1), (188.6f, 193.4f, 239f, 245f, Deep, 2), (180.4f, 184.6f, 240.8f, 245f, Bush, 3), (194f, 199f, 235f, 241f, Pink, 5), (160.4f, 164.6f, 240f, 245f, Bush, 6) })
        {
            var y = New("shade over the White Way", (xa + xb) * 0.5f, (z0 + z1) * 0.5f);
            foreach (float z in new[] { z0, z1 }) SaltParts.Bar(y.r, Rope, y.W(234.8f, 5.35f, z), y.W(245.2f, 5.35f, z), 0.035f);
            if (look == Bush) SaltParts.Matting(y.r, y.W(xa, 5.36f, z0), xb - xa, z1 - z0, true, seed, Bush, 0.18f);
            else SaltParts.Awning(y.r, y.W(xa, 5.35f, z0), y.W(xb, 5.35f, z0), y.W(xb, 5.35f, z1), y.W(xa, 5.35f, z1), look, 0.55f, seed, seed == 1 ? Linen : null);
        }
        foreach (var (x, z, turn) in new[] { (236.2f, 161.9f, 90f), (236f, 189.4f, 90f), (244f, 163f, -90f), (244f, 181f, -90f) })
        {
            var y = New("left by a door", x, z);
            for (int i = 0; i < 3; i++) SaltParts.Jar(y.r, y.W(x + 0.1f * i, Land, z + 0.5f * i), 0.42f + 0.05f * i, 0.55f + 0.08f * i, i == 1 ? Old : Rose, 10, i == 2 ? Blue : null);
            SaltParts.Basket(y.r, y.W(x + 0.15f, Land, z - 0.6f), 0.6f, 0.4f, z > 190f ? CityLooks.OchreBoard : Pillar, (int)z);
        }
    }

    static void ShadeLane(Func<string, float, float, Yard> New)
    {
        for (int k = 0; k < 8; k++)
        {
            float z = 160.6f + 5.6f * k;
            if (z is > 169f and < 175f || z is > 181f and < 186f) continue;
            float x0 = z > 184f ? 219.1f : 220.6f, x1 = z > 184f ? 221.1f : 222.6f, up = 4.2f + 0.5f * U(k, 1, 8841);
            var y = New("lane mats", (x0 + x1) * 0.5f, z);
            y.r.Begin(KitPart.Beam, Palm);
            foreach (float dz in new[] { -1.2f, 1.2f }) SaltParts.Bar(y.r, Palm, y.W(x0 - 0.2f, up, z + dz), y.W(x1 + 0.2f, up + 0.1f, z + dz), 0.09f);
            if (k % 3 == 2) SaltParts.Awning(y.r, y.W(x0, up + 0.06f, z - 1.6f), y.W(x1, up + 0.12f, z - 1.6f), y.W(x1, up + 0.12f, z + 1.6f), y.W(x0, up + 0.06f, z + 1.6f), k % 2 == 0 ? Pink : Deep, 0.3f, k);
            else SaltParts.Matting(y.r, y.W(x0 + 0.05f, up + 0.08f, z - 1.6f), x1 - x0 - 0.1f, 3.2f, false, k, k % 2 == 0 ? Bush : Frond, 0.16f);
        }
        var b = New("room over the lane", 221.6f, 172f);
        var south = new SaltWalling { seed = 5, thick = 0.25f, batter = 0f, crust = 0f, ends = false };
        south.With(new Hole(1f, Datum + 5f, 0.6f, 0.95f, 0.5f, SaltParts.HoleKind.Pane));
        SaltParts.Wall(b.r, b.W(220.5f, 0f, 170.2f), b.W(222.7f, 0f, 170.2f), Datum + 4.05f, Datum + 6.9f, Vector3.back, south);
        var north = new SaltWalling { seed = 6, thick = 0.25f, batter = 0f, crust = 0f, ends = false };
        north.With(new Hole(1.1f, Datum + 5f, 0.6f, 0.95f, 0.5f, SaltParts.HoleKind.Pane));
        SaltParts.Wall(b.r, b.W(220.5f, 0f, 173.6f), b.W(222.7f, 0f, 173.6f), Datum + 4.05f, Datum + 6.9f, Vector3.forward, north);
        b.Box(Sand, 220.5f, 4.05f, 170.2f, 222.7f, 4.3f, 173.6f);
        b.Box(Sand, 220.4f, 6.8f, 170.1f, 222.8f, 7f, 173.7f);
        b.r.Begin(KitPart.Beam, Palm);
        for (int k = 0; k < 5; k++) SaltParts.Bar(b.r, k % 2 == 0 ? Palm : Grey, b.W(220.3f, 3.98f, 170.5f + 0.7f * k), b.W(222.9f, 3.98f, 170.5f + 0.7f * k), 0.13f);
        SaltParts.Lantern(b.r, b.W(221.6f, 3.35f, 171.9f), 0.32f, true);
        foreach (var (z, x) in new[] { (178.6f, 221.6f), (192.6f, 220.1f), (201.4f, 220.1f) })
        {
            var w = New("washing", x, z);
            SaltParts.Washing(w.r, w.W(x - 1.05f, 5.3f, z), w.W(x + 1.05f, 5.4f, z + 0.4f), (int)z, Pink, Linen, Bush);
            var l = New("lane lamp", x, z + 1.4f);
            SaltParts.Bar(l.r, Rope, l.W(x - 1.05f, 3.9f, z + 1.4f), l.W(x + 1.05f, 3.9f, z + 1.4f), 0.02f);
            SaltParts.Lantern(l.r, l.W(x, 3.35f, z + 1.4f), 0.32f, true);
        }
    }

    public const float HillReach = 33f, HillHigh = 27f, BenchOne = 5.9f, BenchTwo = 11.8f, BenchThree = 17.7f;
    static readonly float[] Benches = { 0f, BenchOne, BenchTwo, BenchThree, 22.4f };

    static float Slope(float d) => HillHigh * (1f - d / HillReach) * (1f - 0.1f * Mathf.Clamp01(1f - d / 4f));

    static float FaceAt(int bench) => HillReach * (1f - Benches[bench + 1] / HillHigh);

    static float Cut(float angle, int bench)
    {
        float a = Mathf.Abs(Mathf.DeltaAngle(angle, 180f + 6f * (bench - 1)));
        return 1f - Mathf.Clamp01((a - (62f - 11f * bench)) / 7f);
    }

    static float Bitten(float angle) => 0.95f * TestGround.Noise(angle / 11f, 3f, 8845) + 0.45f * TestGround.Noise(angle / 3.7f, 7f, 8847);

    public static float HillAt(float x, float z)
    {
        float dx = x - SaltGround.Hill.x, dz = z - SaltGround.Hill.y, d = Mathf.Sqrt(dx * dx + dz * dz), angle = Mathf.Atan2(dx, dz) * Mathf.Rad2Deg;
        if (angle < 0f) angle += 360f;
        return HillFrom(x, z, d - Bitten(angle) * Mathf.Clamp01(d / 7f), angle);
    }

    static float HillFrom(float x, float z, float d, float angle)
    {
        float h = Mathf.Max(0f, Slope(d) + 0.35f * TestGround.Noise(x / 5f, z / 5f, 8851) * Mathf.Clamp01(d / 6f) * Mathf.Clamp01((HillReach - d) / 4f));
        for (int b = 0; b < 4; b++)
        {
            float face = FaceAt(b);
            if (d < face || Cut(angle, b) < 0.5f) continue;
            h = Mathf.Min(h, Benches[b]);
            break;
        }
        return h;
    }

    static Vector3 OnHill(float angle, float d, float up)
    {
        float a = angle * Mathf.Deg2Rad;
        d += Bitten(angle) * Mathf.Clamp01(d / 7f);
        return new Vector3(SaltGround.Hill.x + Mathf.Sin(a) * d, Land + up, SaltGround.Hill.y + Mathf.Cos(a) * d);
    }

    public static readonly (string name, Vector3 foot, Vector3 head)[] HillLadders = MakeLadders();

    static (string, Vector3, Vector3)[] MakeLadders()
    {
        var list = new List<(string, Vector3, Vector3)>();
        foreach (var (bench, angle) in new[] { (0, 166f), (0, 196f), (1, 178f), (1, 203f), (2, 186f), (3, 194f) }) list.Add(($"a ladder on the salt hill, {list.Count + 1}", OnHill(angle, FaceAt(bench) + 1.75f, Benches[bench]), OnHill(angle, FaceAt(bench) - 0.1f, Benches[bench + 1])));
        return list.ToArray();
    }

    public static readonly (float x, float y, float z, float turn, SaltFolk.Pose pose)[] HillHands = MakeHands();

    static (float, float, float, float, SaltFolk.Pose)[] MakeHands()
    {
        var list = new List<(float, float, float, float, SaltFolk.Pose)>();
        foreach (var (bench, angle, turn, pose) in new[] { (1, 150f, -20f, SaltFolk.Pose.Bend), (1, 184f, 100f, SaltFolk.Pose.Carry), (1, 215f, 30f, SaltFolk.Pose.Bend), (2, 160f, -10f, SaltFolk.Pose.Bend), (2, 194f, 200f, SaltFolk.Pose.Stand), (3, 172f, 0f, SaltFolk.Pose.Bend), (3, 205f, 20f, SaltFolk.Pose.Bend) })
        {
            var p = OnHill(angle, FaceAt(bench - 1) - 2.9f, Benches[bench]);
            list.Add((p.x, p.y, p.z, turn, pose));
        }
        return list.ToArray();
    }

    static void Hill(Func<string, float, float, Yard> New, SaltQuarterPlan p)
    {
        var c = SaltGround.Hill;
        var y = New("the salt hill", c.x, c.y);
        var ds = new SortedSet<float> { 0f, 1.2f, 2.6f };
        for (float d = 4.4f; d < HillReach; d += 1.85f) ds.Add(d);
        for (int b = 0; b < 4; b++)
        {
            float f = FaceAt(b);
            ds.RemoveWhere(d => Mathf.Abs(d - f) < 0.8f);
            ds.Add(f - 0.02f);
            ds.Add(f + 0.42f);
        }
        ds.Add(HillReach);
        var reach = ds.Reverse().ToArray();
        const int n = 96;
        string Look(int i, int j)
        {
            float a = 360f * i / n, d = reach[j];
            bool cut = false;
            for (int b = 0; b < 4; b++) cut |= Mathf.Abs(d - (FaceAt(b) + 0.42f)) < 0.01f && Cut(a, b) > 0.5f;
            float gully = TestGround.Noise(a / 7f, d / 26f, 8853) + 0.4f * TestGround.Noise(a / 2.4f, d / 9f, 8855);
            return cut ? (TestGround.Hash(i, j, 8857) > 0.55f ? Block : Pillar) : gully > 0.42f ? Old : d > HillReach - 5f && gully > 0.05f ? Rose : gully < -0.35f ? Block : Pillar;
        }
        new Grown(y.r).Sheet(n, reach.Length - 1, (i, j) =>
        {
            float a = 2f * Mathf.PI * i / n, off = Bitten(360f * i / n), d = reach[j] + off * Mathf.Clamp01(reach[j] / 7f), x = c.x + Mathf.Sin(a) * d, z = c.y + Mathf.Cos(a) * d;
            return y.W(x, Land + HillFrom(x, z, reach[j], 360f * i / n) - (j == 0 ? 0.1f : 0f), z);
        }, Look, true, true);
        foreach (var (name, foot, head) in HillLadders)
        {
            var l = New("salt ladder", foot.x, foot.z);
            SaltParts.Ladder(l.r, l.W(foot.x, foot.y, foot.z), l.W(head.x, head.y, head.z), 0.62f, 0.95f);
            p.climbs.Add((name, foot, head));
        }
        foreach (var (bench, angle) in new[] { (1, 157f), (2, 170f), (3, 178f) })
        {
            Vector3 a = OnHill(angle, FaceAt(bench - 1) - 0.3f, Benches[bench] + 0.35f), b = OnHill(angle + (bench == 1 ? -2f : 3f), FaceAt(bench - 1) + (bench == 1 ? 6.4f : 4.4f), Benches[bench - 1] + 0.5f);
            var s = New("salt shoot", a.x, a.z);
            s.r.Begin(KitPart.Plank, Palm);
            SaltParts.Slat(s.r, Grey, s.W(a.x, a.y, a.z), s.W(b.x, b.y, b.z), 0.8f, 0.06f, Vector3.up);
            var side = Vector3.Cross((b - a).normalized, Vector3.up).normalized * 0.4f;
            foreach (float e in new[] { -1f, 1f }) SaltParts.Slat(s.r, Palm, s.W(a.x, a.y + 0.12f, a.z) + side * e, s.W(b.x, b.y + 0.12f, b.z) + side * e, 0.05f, 0.26f, Vector3.up);
            SaltParts.Heap(s.r, s.W(b.x, b.y - 0.55f, b.z) + (b - a).normalized * 0.9f, 1.3f, 0.95f, Pillar, bench, false, 14);
        }
        for (int k = 0; k < 16; k++)
        {
            int bench = 1 + k % 3;
            float angle = 180f + (k % 2 == 0 ? -1f : 1f) * (12f + 34f * U(k, 3, 8861)) * (1f - 0.16f * bench);
            var at = OnHill(angle, FaceAt(bench - 1) - 1.4f - 2.2f * U(k, 5, 8861), Benches[bench]);
            if (HillLadders.Any(l => Vector2.Distance(new Vector2(l.head.x, l.head.z), new Vector2(at.x, at.z)) < 1.8f || Vector2.Distance(new Vector2(l.foot.x, l.foot.z), new Vector2(at.x, at.z)) < 1.8f) || HillHands.Any(h => Vector2.Distance(new Vector2(h.x, h.z), new Vector2(at.x, at.z)) < 1.1f)) continue;
            var b = New("on the bench", at.x, at.z);
            if (k % 3 == 0) SaltParts.Heap(b.r, b.W(at.x, at.y, at.z), 0.8f, 0.7f, Pillar, k, false, 9);
            else SaltParts.Basket(b.r, b.W(at.x, at.y, at.z), 0.72f, 0.46f, k % 3 == 1 ? Pillar : null, k);
        }
        var top = OnHill(180f, 0.4f, HillAt(c.x, c.y));
        var flag = New("the hill's flag", top.x, top.z);
        SaltParts.Bar(flag.r, Grey, flag.W(c.x, Land + HillHigh * 0.86f, c.y + 1f), flag.W(c.x, Land + HillHigh + 3.4f, c.y + 1f), 0.12f);
        SaltParts.Awning(flag.r, flag.W(c.x, Land + HillHigh + 3.3f, c.y + 1f), flag.W(c.x - 2.6f, Land + HillHigh + 2.9f, c.y + 0.7f), flag.W(c.x - 2.4f, Land + HillHigh + 2.3f, c.y + 0.7f), flag.W(c.x, Land + HillHigh + 2.3f, c.y + 1f), Deep, 0.25f, 4);
        foreach (var (x, z, turn) in new[] { (252.4f, 308.6f, 0f), (249f, 310f, 30f), (227.6f, 309.6f, 0f), (222.8f, 311f, 0f), (262f, 309.4f, 0f) })
        {
            var b = New("baskets at the hill's foot", x, z);
            for (int i = 0; i < 4; i++) SaltParts.Basket(b.r, b.W(x + 0.8f * (i % 2), Land, z + 0.75f * (i / 2)), 0.7f, 0.46f, i == 2 ? null : Pillar, (int)x + i);
            SaltParts.Heap(b.r, b.W(x + 2.1f, Land, z + 0.6f), 0.95f, 0.8f, Pillar, (int)x, false, 11);
        }
        var scale = New("the yard's scales", 233.6f, 303.4f);
        SaltThings.Put(scale.r, "the yard's scales", 0f, Datum + Land, 0f, 160f, SaltThings.Trade("scales", 3));
        foreach (var (x, z) in new[] { (257f, 303.6f), (217f, 303f) }) Sled(New, x, z, x > 240f ? 80f : -70f);
    }

    static void Sled(Func<string, float, float, Yard> New, float x, float z, float turn)
    {
        var y = New("salt sled", x, z);
        var by = Quaternion.Euler(0f, turn, 0f);
        Vector3 L(float a, float up, float b) => y.W(x, Land + up, z) + by * new Vector3(a, 0f, b);
        y.r.Begin(KitPart.Beam, Palm);
        foreach (float a in new[] { -0.5f, 0.5f })
        {
            SaltParts.Bar(y.r, Grey, L(a, 0.09f, -1f), L(a, 0.09f, 1f), 0.14f);
            SaltParts.Bar(y.r, Grey, L(a, 0.09f, 1f), L(a, 0.42f, 1.42f), 0.12f);
        }
        for (int k = 0; k < 6; k++) y.r.Add(SolidShape.Box, k % 2 == 0 ? Palm : Grey, L(0f, 0.22f, -0.95f + 0.36f * k), new Vector3(1.2f, 0.06f, 0.3f), by);
        for (int k = 0; k < 4; k++) SaltParts.Basket(y.r, L(-0.28f + 0.56f * (k % 2), 0.25f, -0.55f + 0.7f * (k / 2)), 0.56f, 0.4f, Pillar, k);
        SaltParts.Bar(y.r, Rope, L(0f, 0.4f, 1.4f), L(0.3f, 0.03f, 2.6f), 0.04f);
    }

    static void Dike(Func<string, float, float, Yard> New)
    {
        const float o = SaltGround.DikeHalf + 0.1f;
        void Run(float ax, float az, float bx, float bz, Vector3 outward)
        {
            float length = Mathf.Abs(bx - ax) + Mathf.Abs(bz - az);
            int parts = Mathf.Max(1, Mathf.RoundToInt(length / 20f));
            for (int k = 0; k < parts; k++)
            {
                float t0 = k / (float)parts, t1 = (k + 1f) / parts, x0 = Mathf.Lerp(ax, bx, t0), x1 = Mathf.Lerp(ax, bx, t1), z0 = Mathf.Lerp(az, bz, t0), z1 = Mathf.Lerp(az, bz, t1);
                var y = New("outer dike", (x0 + x1) * 0.5f, (z0 + z1) * 0.5f);
                var f = new SaltWalling { seed = 700 + k + (int)(ax + bz), thick = 1.1f, batter = 0.28f, stain = 1f, crust = 0.45f, outside = Old, proud = 0.16f, ends = false };
                SaltParts.Wall(y.r, y.W(x0, 0f, z0), y.W(x1, 0f, z1), Datum + 0.05f, Datum + SaltGround.DikeTop + 0.42f, outward, f);
            }
        }
        const float w = SaltGround.West - o, e = SaltGround.East + o, s = SaltGround.South - o, n = SaltGround.North + o;
        Run(w, s, 231.6f, s, Vector3.back);
        Run(248.4f, s, e, s, Vector3.back);
        Run(w, s, w, n, Vector3.left);
        Run(e, s, e, n, Vector3.right);
        Run(w, n, 274.6f, n, Vector3.forward);
        Run(283.4f, n, e, n, Vector3.forward);
        foreach (var (x, z, alongX) in new[] { (160f, 157.4f, true), (190f, 157.4f, true), (145.4f, 230f, false), (145.4f, 276f, false), (145.4f, 360f, false), (358f, 157.4f, true), (384.8f, 180f, false), (384.8f, 306f, false), (384.8f, 356f, false), (330f, 378.6f, true) })
        {
            var y = New("tide gate", x, z);
            Vector3 L(float a, float up, float b) => alongX ? y.W(x + a, up, z + b) : y.W(x + b, up, z + a);
            Vector3 S(float a, float up, float b) => alongX ? new Vector3(a, up, b) : new Vector3(b, up, a);
            y.r.Begin(KitPart.Beam, Palm);
            foreach (float a in new[] { -0.95f, 0.95f }) y.r.Add(SolidShape.Box, Grey, L(a, 1.9f, 0f), S(0.24f, 4.2f, 0.26f), Quaternion.identity);
            y.r.Add(SolidShape.Box, Palm, L(0f, 3.95f, 0f), S(2.7f, 0.24f, 0.3f), Quaternion.identity);
            y.r.Add(SolidShape.Box, CityLooks.OldPlank, L(0f, 1.25f, 0f), S(1.65f, 1.9f, 0.1f), Quaternion.identity);
            SaltParts.Bar(y.r, Grey, L(0f, 2.1f, 0f), L(0f, 4.7f, 0f), 0.13f);
            SaltParts.Bar(y.r, Palm, L(-0.7f, 3.1f, 0.2f), L(0.7f, 3.1f, 0.2f), 0.09f);
            y.r.Add(SolidShape.Box, Deep, L(0f, 4.3f, 0f), S(0.42f, 0.3f, 0.05f), Quaternion.identity);
        }
    }

    static void Lamps(Func<string, float, float, Yard> New, SaltQuarterPlan p)
    {
        void Post(float x, float z, float up = Land)
        {
            foreach (var b in p.buildings)
            {
                var d = new Vector2(x, z) - b.building.at;
                if (Mathf.Abs(Vector2.Dot(d, b.building.Across)) < b.building.wide * 0.5f + 0.2f && Mathf.Abs(Vector2.Dot(d, b.building.front)) < b.building.deep * 0.5f + 0.2f) return;
            }
            var y = New("lamp post", x, z);
            SaltParts.LampPost(y.r, y.W(x, up, z), (int)(x * 3f + z));
            p.lamps.Add(new Vector3(x, up + 2.7f, z));
        }
        for (int k = 0; k < 6; k++) Post(k % 2 == 0 ? 236.3f : 243.7f, 87f + 11.4f * k, 1.55f);
        foreach (var (x, z) in new[] { (246.6f, 80.4f), (259f, 80.6f), (272f, 80.6f), (283f, 72f), (258f, 62.6f), (213f, 80.8f), (222.6f, 80.8f), (235.4f, 63f), (201f, 80.8f), (199f, 62.4f) }) Post(x, z, Quayside);
        foreach (var (x, z) in new[]
        {
            (236f, 161.4f), (244.2f, 171.8f), (235.8f, 182.8f), (244.2f, 193f), (235.8f, 202.4f), (227.2f, 208.4f), (244.6f, 222f), (244.8f, 211f), (236.4f, 229.6f), (227.6f, 227.8f), (260.6f, 208.6f), (257f, 228f), (235.6f, 244f), (244.4f, 252f), (236f, 262f), (244.4f, 274f), (235.8f, 285f), (244.4f, 296f),
            (258f, 260.6f), (272f, 253.4f), (287f, 260.6f), (302f, 253.4f), (317f, 260.6f), (331f, 251f), (362f, 260f), (376f, 252f), (265.4f, 208.6f), (281f, 208.8f), (297f, 208.8f), (313f, 208.8f), (329f, 208.6f), (259f, 176f), (285f, 171.4f), (297.6f, 176.2f), (313.6f, 189f), (318.4f, 200f),
            (208f, 208.8f), (218f, 257f), (196f, 256.6f), (170f, 252.4f), (222f, 270.4f), (206f, 273.6f), (201f, 268.8f), (186f, 274f), (213f, 302f), (229f, 302.4f), (252f, 302.4f), (268f, 302f), (204f, 301.4f), (178f, 301.6f), (158f, 301.8f), (277f, 318f), (281.6f, 344f), (277f, 368f), (347.6f, 250.4f), (240f, 309.4f), (384f, 230f), (384f, 208f), (354f, 203.3f), (334f, 204.4f), (306f, 178f), (322f, 186f),
        }) Post(x, z);
        foreach (var (x, z) in new[] { (268f, 224.4f), (268f, 227.6f), (326.4f, 224.4f), (326.4f, 227.6f), (203f, 207.3f), (150f, 207.3f), (175.6f, 207.3f) })
        {
            var y = New("dike lamp", x, z);
            SaltParts.Bar(y.r, Grey, y.W(x, -0.3f, z), y.W(x, 2.05f, z), 0.12f);
            SaltParts.Lantern(y.r, y.W(x, 2.3f, z), 0.36f, false);
            p.lamps.Add(new Vector3(x, 2.3f, z));
        }
        foreach (float x in new[] { 141f, 180f, 389f, 340f })
        {
            var y = New("dike beacon", x, x is 141f or 389f ? 268f : 153f);
            float z = x is 141f or 389f ? 268f : 153f;
            float off = x is 141f ? -1.6f : x is 389f ? 1.6f : 0f, back = off == 0f ? -1.6f : 0f;
            SaltParts.LampPost(y.r, y.W(x + off, SaltGround.DikeTop, z + back), (int)x);
            p.lamps.Add(new Vector3(x, 4.9f, z));
        }
    }

    static void Greens(Func<string, float, float, Yard> New, SaltQuarterPlan p)
    {
        const float up = Land + 0.12f;
        var h = New("hopscotch of salt blocks", 311f, 168f);
        for (int k = 0; k < 7; k++)
            foreach (float side in k % 3 == 1 ? new[] { -0.45f, 0.45f } : new[] { 0f }) h.Box(k % 2 == 0 ? Pillar : Rose, 310.4f + side, Land - 0.1f, 164.6f + 0.95f * k, 311.2f + side, up + 0.12f, 165.4f + 0.95f * k);
        var s = New("palm swing", 320f, 180f);
        s.r.Begin(KitPart.Beam, Palm);
        foreach (float x in new[] { 317.4f, 322.6f })
        {
            SaltParts.Bar(s.r, Palm, s.W(x, Land - 0.1f, 178.8f), s.W(x, 4.7f, 180f), 0.17f);
            SaltParts.Bar(s.r, Palm, s.W(x, Land - 0.1f, 181.2f), s.W(x, 4.7f, 180f), 0.17f);
        }
        SaltParts.Bar(s.r, Grey, s.W(316.9f, 4.65f, 180f), s.W(323.1f, 4.65f, 180f), 0.18f);
        foreach (var (x, swing) in new[] { (318.9f, 0.5f), (321f, -0.15f) })
        {
            foreach (float e in new[] { -0.26f, 0.26f }) SaltParts.Bar(s.r, Rope, s.W(x + e, 4.6f, 180f), s.W(x + e, 2.2f, 180f + swing), 0.03f);
            s.r.Add(SolidShape.Box, Palm, s.W(x, 2.18f, 180f + swing), new Vector3(0.62f, 0.05f, 0.28f), Quaternion.identity);
        }
        var b = New("rocking palm log", 326f, 168.6f);
        b.r.Add(SolidShape.Smooth, Grey, b.W(326f, up + 0.42f, 168.6f), new Vector3(0.3f, 4.2f, 0.3f), Quaternion.Euler(0f, 0f, 78f));
        b.r.Add(SolidShape.Box, Old, b.W(326f, up + 0.18f, 168.6f), new Vector3(0.5f, 0.42f, 0.6f), Quaternion.identity);
        foreach (var (x, z, along) in new[] { (323.6f, 171.4f, false), (306.6f, 185f, true), (314.4f, 162.4f, true) })
        {
            var y = New("salt bench", x, z);
            y.Box(Block, x - (along ? 1.1f : 0.28f), Land, z - (along ? 0.28f : 1.1f), x + (along ? 1.1f : 0.28f), up + 0.42f, z + (along ? 0.28f : 1.1f));
        }
        for (int k = 0; k < 26; k++)
        {
            var g = k < 18 ? SaltGround.Greens[0] : SaltGround.Greens[1];
            float x = Mathf.Lerp(g.x0 + 1f, g.x1 - 1f, U(k, 1, 8871)), z = Mathf.Lerp(g.z0 + 1f, g.z1 - 1f, U(k, 2, 8871));
            if (Mathf.Abs(z - 173.8f) < 3.2f || Mathf.Abs(x - 315.6f) < 2.6f || Mathf.Abs(z - 272f) < 3f || p.trees.Any(t => Vector2.Distance(new Vector2(t.foot.x, t.foot.z), new Vector2(x, z)) < 1.4f)) continue;
            if (Vector2.Distance(new Vector2(x, z), new Vector2(311f, 171f)) < 4f || Vector2.Distance(new Vector2(x, z), new Vector2(320f, 180f)) < 4.2f || Vector2.Distance(new Vector2(x, z), new Vector2(194f, 266f)) < 5f) continue;
            p.trees.Add(new TestTree(new Vector3(x, Land + 0.1f, z), 0.7f + 0.7f * U(k, 3, 8871), 1.2f + 0.8f * U(k, 4, 8871), 0.05f, 0f, 6f * U(k, 5, 8871), 0.9f + 0.3f * U(k, 6, 8871), TestTreeKind.Shrub, TestSpecies.Gorse, 0f));
        }
        var c = New("the salt slide", 194f, 264.4f);
        SaltParts.Heap(c.r, c.W(194f, Land, 262.6f), 4f, 2.75f, Pillar, 3, false, 22);
        SaltParts.Slat(c.r, Grey, c.W(194f, Land + 2.62f, 263.3f), c.W(194f, Land + 0.2f, 268.2f), 0.9f, 0.07f, Vector3.up);
        foreach (float e in new[] { -0.45f, 0.45f }) SaltParts.Slat(c.r, Palm, c.W(194f + e, Land + 2.75f, 263.3f), c.W(194f + e, Land + 0.32f, 268.2f), 0.06f, 0.22f, Vector3.up);
        c.Box(Palm, 193.3f, Land + 2.4f, 261.8f, 194.7f, Land + 2.66f, 263.3f);
        for (int k = 0; k < 12; k++) c.Box(k % 3 == 1 ? Old : Block, 190.4f + 0.25f * k, Land - 0.1f, 262f, 190.68f + 0.25f * k, Land + 0.217f * (k + 1f), 263.1f);
        foreach (var (x, z) in new[] { (198.4f, 275.4f), (187f, 262.4f) })
        {
            var y = New("salt bench", x, z);
            y.Box(Block, x - 1.1f, Land, z - 0.28f, x + 1.1f, up + 0.42f, z + 0.28f);
        }
    }

    static void Wells(Func<string, float, float, Yard> New, SaltQuarterPlan p)
    {
        var n = New("the lane well", 223.4f, 183f);
        n.Box(Pillar, 222.8f, Land, 182.3f, 224.4f, Land + 0.72f, 184.1f);
        n.Box(Blue, 222.74f, Land + 0.72f, 182.24f, 224.46f, Land + 0.86f, 184.16f);
        new SaltParts.Shape(n.r).Face(SaltParts.Sweet, Vector3.up, n.W(223f, Land + 0.88f, 182.5f), n.W(224.2f, Land + 0.88f, 182.5f), n.W(224.2f, Land + 0.88f, 183.9f), n.W(223f, Land + 0.88f, 183.9f));
        SaltParts.Wall(n.r, n.W(224.9f, 0f, 181.8f), n.W(224.9f, 0f, 184.6f), Datum + Land, Datum + Land + 3.1f, Vector3.left, new SaltWalling { seed = 4, thick = 0.4f, crust = 0.2f, outside = Pillar });
        SaltParts.BlueTile(n.r, n.W(224.8f, Land + 1.75f, 183.2f), Vector3.left, 0.62f);
        SaltParts.Lantern(n.r, n.W(224.5f, Land + 2.6f, 183.2f), 0.3f, true);
        SaltParts.Jar(n.r, n.W(223.2f, Land, 184.6f), 0.42f, 0.56f, Rose, 10, Blue);
        foreach (var (x, z, name) in new[] { (204.6f, 266.6f, "the rakers' well"), (303.8f, 176.4f, "the green's trough") })
        {
            var y = New(name, x, z);
            y.r.Begin(KitPart.Tub, Pillar);
            y.r.Add(SolidShape.Smooth, Block, y.W(x, Land + 0.4f, z), new Vector3(1.7f, 0.8f, 1.7f), Quaternion.identity);
            y.r.Add(SolidShape.Smooth, Blue, y.W(x, Land + 0.84f, z), new Vector3(1.78f, 0.12f, 1.78f), Quaternion.identity);
            var s = new SaltParts.Shape(y.r);
            for (int k = 0; k < 12; k++)
            {
                float a = 0.5235988f * k, b = a + 0.5235988f;
                s.Face(SaltParts.Sweet, Vector3.up, y.W(x, Land + 0.912f, z), y.W(x + 0.7f * Mathf.Sin(a), Land + 0.912f, z + 0.7f * Mathf.Cos(a)), y.W(x + 0.7f * Mathf.Sin(b), Land + 0.912f, z + 0.7f * Mathf.Cos(b)));
            }
            float e = x < 240f ? -1f : 1f;
            SaltParts.Bar(y.r, Palm, y.W(x + 1.5f * e, Land, z + 0.6f), y.W(x + 1.5f * e, Land + 2.5f, z + 0.6f), 0.15f);
            SaltParts.Bar(y.r, Grey, y.W(x + 3.4f * e, Land + 1.45f, z + 1.3f), y.W(x - 0.1f * e, Land + 3.6f, z), 0.12f);
            y.r.Add(SolidShape.Box, Old, y.W(x + 3.3f * e, Land + 1.35f, z + 1.26f), new Vector3(0.5f, 0.5f, 0.5f), Quaternion.Euler(0f, 20f, 12f));
            SaltParts.Bar(y.r, Rope, y.W(x - 0.05f * e, Land + 3.55f, z), y.W(x - 0.05f * e, Land + 1.5f, z), 0.03f);
            y.r.Add(SolidShape.Smooth, Palm, y.W(x - 0.05f * e, Land + 1.34f, z), new Vector3(0.34f, 0.36f, 0.34f), Quaternion.identity);
            for (int k = 0; k < 3; k++) SaltParts.Jar(y.r, y.W(x - (1.3f - 0.3f * k) * e, Land, z + 0.9f + 0.45f * (k % 2)), 0.42f, 0.56f, k == 1 ? Old : Rose, 10, Blue);
            y.Box(Pillar, x - 1.2f, Land, z - 1.9f, x + 1.2f, Land + 0.5f, z - 1.3f);
            y.Box(Blue, x - 1.24f, Land + 0.5f, z - 1.94f, x + 1.24f, Land + 0.56f, z - 1.26f);
        }
    }

    static void Flamingo(Yard y, float x, float z, float turn, int k)
    {
        var by = Quaternion.Euler(0f, turn, 0f);
        float s = 0.9f + 0.25f * U(k, 1, 8881);
        bool feeds = U(k, 2, 8881) < 0.4f;
        Vector3 L(float a, float up, float b) => y.W(x, -0.05f, z) + by * (new Vector3(a, up, b) * s);
        foreach (float e in new[] { -0.06f, 0.06f })
            if (e < 0f || U(k, 3, 8881) < 0.6f) SaltParts.Bar(y.r, Rose, L(e, 0f, 0f), L(e, 0.82f, 0f), 0.028f);
        var g = new Grown(y.r);
        string body = k % 3 == 0 ? Deep : Pink;
        g.Tube(new[] { L(0f, 0.88f, -0.36f), L(0f, 0.9f, -0.12f), L(0f, 0.94f, 0.12f), L(0f, 1.02f, 0.24f) }, t => s * (0.02f + 0.17f * Mathf.Sin(Mathf.PI * Mathf.Clamp01(0.12f + 0.8f * t))), 7, (_, _) => body);
        var neck = feeds ? new[] { L(0f, 1.0f, 0.2f), L(0f, 1.12f, 0.36f), L(0f, 0.8f, 0.48f), L(0f, 0.3f, 0.44f), L(0f, 0.12f, 0.5f) } : new[] { L(0f, 1.0f, 0.2f), L(0f, 1.1f, 0.4f), L(0f, 1.32f, 0.36f), L(0f, 1.55f, 0.24f), L(0f, 1.66f, 0.34f) };
        g.Tube(neck, _ => 0.034f * s, 5, (_, _) => Pink);
        SaltParts.Bar(y.r, CityLooks.Tarred, neck[^1], neck[^1] + by * (feeds ? new Vector3(0f, -0.06f, -0.12f) : new Vector3(0f, -0.1f, 0.13f)) * s, 0.045f);
    }

    static void Flocks(Func<string, float, float, Yard> New)
    {
        int k = 0;
        foreach (var (cx, cz, reach, n) in new[] { (360f, 180f, 11f, 18), (342f, 190f, 4f, 4), (330f, 356f, 16f, 14), (160f, 226f, 7f, 8), (292f, 217f, 3.6f, 5), (176f, 360f, 9f, 9), (305f, 240f, 4f, 4), (192f, 182f, 4f, 3) })
        {
            var y = New("flamingos", cx, cz);
            for (int i = 0; i < n; i++, k++)
            {
                float a = 6.283f * U(k, 5, 8883), d = reach * Mathf.Sqrt(U(k, 7, 8883));
                Flamingo(y, cx + Mathf.Cos(a) * d, cz + Mathf.Sin(a) * d * 0.8f, 40f + 100f * U(k, 9, 8883) + (i % 4 == 0 ? 180f : 0f), k);
            }
        }
    }

    static void Barge(Func<string, float, float, Yard> New, string name, float x, float z, float turn, float length, bool sail, int seed)
    {
        var y = New(name, x, z);
        var by = Quaternion.Euler(0f, turn, 0f);
        Vector3 L(float a, float up, float b) => y.W(x, 0f, z) + by * new Vector3(a, up, b);
        float half = length * 0.5f, beam = length * 0.155f, side = length * 0.075f;
        Vector3 Skin(float u, float v, float grow)
        {
            float t = Mathf.Abs(u), wide = beam * Mathf.Pow(1f - Mathf.Pow(t, 2.6f), 0.7f) * Mathf.Pow(Mathf.Max(0f, Mathf.Sin(Mathf.Clamp01(Mathf.Abs(v)) * 1.5708f)), 0.62f), sheer = side * (1f + 0.9f * u * u * (u > 0f ? 1.5f : 0.9f));
            return L(Mathf.Sign(v) * (wide + grow * 0.3f), Mathf.Lerp(-0.62f, sheer, Mathf.Pow(Mathf.Abs(v), 1.7f)) - grow, u * half * (1f + 0.06f * Mathf.Abs(v)));
        }
        var g = new Grown(y.r);
        g.Sheet(12, 16, (i, j) => Skin(-1f + 2f * j / 16f, -1f + i / 6f, 0f), (i, _) => i is 0 or 11 ? Pink : i is 1 or 10 ? Palm : i is 2 or 9 ? Grey : CityLooks.Tarred, false, false);
        g.Sheet(12, 16, (i, j) => Skin((-1f + 2f * j / 16f) * 0.97f, (-1f + i / 6f) * 0.97f, -0.04f), (_, _) => CityLooks.OldPlank, false, true);
        y.r.Begin(KitPart.Decking, Palm);
        float deck = side * 0.55f;
        for (int k = 0; k < 9; k++)
        {
            float u = -0.72f + 0.17f * k;
            if (!sail && k is 3 or 4 or 5) continue;
            float w = beam * Mathf.Pow(1f - Mathf.Pow(Mathf.Abs(u), 2.6f), 0.7f) * 1.7f;
            y.r.Add(SolidShape.Box, k % 2 == 0 ? Palm : Grey, L(0f, deck, u * half), new Vector3(w, 0.07f, length * 0.08f), by);
        }
        if (length > 8f)
        {
            float high = length * 0.95f;
            SaltParts.Bar(y.r, Palm, L(0f, -0.4f, half * 0.12f), L(0f, high, half * 0.32f), 0.24f);
            Vector3 low = L(0f, high * 0.24f, half * 1.02f), top = L(0f, high * 1.32f, -half * 0.5f), mid = L(0f, high * 0.95f, half * 0.31f);
            SaltParts.Bar(y.r, Grey, low, top, 0.16f);
            SaltParts.Bar(y.r, Rope, mid, L(0f, side * 1.2f, -half * 0.92f), 0.05f);
            foreach (float e in new[] { -1f, 1f }) SaltParts.Bar(y.r, Rope, mid, L(e * beam * 0.92f, side, -half * 0.05f), 0.045f);
            if (sail) SaltParts.Awning(y.r, low, Vector3.Lerp(low, top, 0.5f), top, L(beam * 0.7f, side * 1.6f, -half * 0.62f), Linen, 0.1f, seed, seed % 2 == 0 ? Pink : null);
            else for (int k = 0; k < 9; k++) y.r.Add(SolidShape.Smooth, k % 3 == 0 ? Pink : Linen, Vector3.Lerp(low, top, 0.08f + 0.1f * k) + Vector3.down * 0.2f, new Vector3(0.34f + 0.12f * Mathf.Sin(k * 0.4f), length * 0.13f, 0.34f), Quaternion.FromToRotation(Vector3.up, (top - low).normalized));
            for (int k = 0; k < 7; k++) SaltParts.Barrel(y.r, L(-0.7f + 0.72f * (k % 3), deck + 0.04f, -half * 0.28f + 0.74f * (k / 3)), 0.62f, 0.82f, k % 4 == 1);
            SaltParts.Heap(y.r, L(0f, deck, half * 0.42f), beam * 0.7f, 0.9f, Pillar, seed, false, 12);
        }
        else SaltParts.Bar(y.r, Palm, L(-0.3f, side * 0.7f, -half * 0.6f), L(0.4f, side * 0.9f, half * 0.7f), 0.06f);
    }

    static void Boats(Func<string, float, float, Yard> New)
    {
        Barge(New, "salt barge", 251f, 57.4f, 90f, 17f, false, 2);
        Barge(New, "salt barge", 275f, 57f, 88f, 13f, false, 3);
        Barge(New, "salt barge under sail", 166f, -6f, 78f, 16f, true, 4);
        Barge(New, "salt barge under sail", 330f, 30f, -98f, 14f, true, 5);
        Barge(New, "skiff", 229.4f, 92f, 8f, 5.4f, false, 6);
        Barge(New, "skiff", 230f, 100.4f, -14f, 4.8f, false, 7);
        Barge(New, "skiff", 251f, 96f, 170f, 5f, false, 8);
        Barge(New, "skiff", 289.4f, 74f, 0f, 5.2f, false, 9);
        Barge(New, "skiff", 189.6f, 66f, 12f, 5f, false, 10);
    }

    static void WorksYards(Func<string, float, float, Yard> New, SaltQuarterPlan p)
    {
        for (int k = 0; k < 3; k++)
        {
            float x = 153.4f + 4.4f * k, z = 311f + 2f * (k % 2);
            var y = New("palm fuel", x, z);
            y.r.Begin(KitPart.Beam, Grey);
            for (int i = 0; i < 18; i++) SaltParts.Bar(y.r, i % 4 == 0 ? Palm : i % 3 == 0 ? Frond : Grey, y.W(x + 0.24f * (i % 6) + 0.12f * (i / 6 % 2), Land + 0.12f + 0.21f * (i / 6), z), y.W(x + 0.24f * (i % 6) + 0.12f * (i / 6 % 2), Land + 0.12f + 0.21f * (i / 6), z + 3f), 0.22f);
        }
        for (int k = 0; k < 4; k++)
        {
            float x = 178.6f + 2.4f * k, z = 324.6f + 1.2f * (k % 2);
            var y = New(k % 2 == 0 ? "glasswort to burn" : "white sand", x, z);
            SaltParts.Heap(y.r, y.W(x, Land, z), 1.3f, 0.9f, k % 2 == 0 ? Bush : Sand, k, false, 12);
        }
        foreach (var (x, z, turn) in new[] { (176.6f, 311.6f, 90f), (176.6f, 315.2f, 90f), (355f, 262f, 180f), (360f, 262f, 180f), (365f, 262f, 180f), (369.6f, 262f, 180f), (208.8f, 300.8f, 0f), (199.4f, 309.6f, -25f), (164f, 301.2f, 0f), (196.4f, 321f, -90f) })
        {
            var y = New("salt-cone rack", x, z);
            SaltThings.Put(y.r, "salt-cone rack", 0f, Datum + Land, 0f, turn, k =>
            {
                k.Begin(KitPart.Plank, Palm);
                for (int row = 0; row < 3; row++)
                {
                    k.Box(Grey, new Vector3(-1.4f, 0.3f + 0.55f * row, 0f), new Vector3(1.4f, 0.35f + 0.55f * row, 0.6f));
                    for (int i = 0; i < 7; i++) SaltParts.Cone(k, new Vector3(-1.2f + 0.4f * i, 0.35f + 0.55f * row, 0.3f), 0.3f, 0.4f);
                }
                foreach (float a in new[] { -1.42f, 0f, 1.42f }) SaltParts.Bar(k, Palm, new Vector3(a, 0f, 0.3f), new Vector3(a, 1.75f, 0.3f), 0.09f);
            });
            y.r.near.AddRange(y.r.within);
            y.r.within.Clear();
        }
        for (int k = 0; k < 9; k++)
        {
            float x = 153f + 6.1f * k, z = k % 2 == 0 ? 301.2f : 308.2f;
            if (k is 2 or 3 or 5 or 6 && z > 305f) continue;
            var y = New("by the works' road", x, z);
            switch (k % 4)
            {
                case 0:
                    for (int i = 0; i < 4; i++) SaltParts.Heap(y.r, y.W(x + 1.5f * i, Land, z + 0.3f * (i % 2)), 0.85f + 0.2f * U(k, i, 8891), 0.8f + 0.3f * U(k, i, 8893), i == 2 ? Rose : Pillar, k * 5 + i, false, 10);
                    break;
                case 1:
                    for (int i = 0; i < 7; i++) SaltParts.Barrel(y.r, y.W(x + 0.7f * (i % 4), Land + (i > 5 ? 0.86f : 0f), z + 0.7f * (i / 4 % 2)), 0.64f, 0.86f, i % 3 == 0);
                    break;
                case 2:
                    y.Box(Old, x - 1.6f, Land, z - 0.45f, x + 1.6f, Land + 0.62f, z + 0.45f);
                    new SaltParts.Shape(y.r).Face(SaltParts.Pans[2], Vector3.up, y.W(x - 1.42f, Land + 0.64f, z - 0.3f), y.W(x + 1.42f, Land + 0.64f, z - 0.3f), y.W(x + 1.42f, Land + 0.64f, z + 0.3f), y.W(x - 1.42f, Land + 0.64f, z + 0.3f));
                    for (int i = 0; i < 2; i++) y.r.Add(SolidShape.Smooth, Palm, y.W(x + 2.1f + 0.6f * i, Land + 0.2f, z), new Vector3(0.44f, 0.4f, 0.44f), Quaternion.identity);
                    break;
                default:
                    y.r.Begin(KitPart.Beam, Grey);
                    for (int i = 0; i < 15; i++) SaltParts.Bar(y.r, i % 3 == 0 ? Frond : Grey, y.W(x + 0.25f * (i % 5) + 0.12f * (i / 5 % 2), Land + 0.12f + 0.21f * (i / 5), z - 0.9f), y.W(x + 0.25f * (i % 5) + 0.12f * (i / 5 % 2), Land + 0.12f + 0.21f * (i / 5), z + 0.9f), 0.22f);
                    break;
            }
        }
        for (int k = 0; k < 6; k++)
        {
            float x = 179.6f + (k > 3 ? -21f + 3.6f * (k - 4) : 0f), z = k > 3 ? 306.8f : 308.6f + 2.4f * k;
            var y = New("salt drying on mats", x, z);
            y.Box(k % 2 == 0 ? Frond : Bush, x - 1.5f, Land, z - 0.95f, x + 1.5f, Land + 0.05f, z + 0.95f);
            for (int i = 0; i < 3; i++) SaltParts.Heap(y.r, y.W(x - 0.9f + 0.9f * i, Land + 0.03f, z + 0.12f * (i - 1)), 0.52f, 0.2f, k == 2 ? Rose : Pillar, k * 7 + i, false, 9);
        }
        foreach (var (x, z, turn) in new[] { (357f, 250.6f, 85f), (366f, 253f, -95f), (289f, 254.6f, 90f), (175.4f, 307f, 70f) }) Sled(New, x, z, turn);
        for (int k = 0; k < 5; k++)
        {
            float x = 336.6f + 1.2f * k + (k > 2 ? 24f : 0f), z = k > 2 ? 259.6f : 251.4f;
            var y = New("barrels", x, z);
            for (int i = 0; i < 3; i++) SaltParts.Barrel(y.r, y.W(x + 0.36f * (i % 2), Land + 0.88f * (i / 2), z + 0.66f * (i % 2)), 0.64f, 0.88f, false);
        }
        foreach (var (x, z, turn, letters) in new[] { (246.2f, 176.9f, 90f, 6), (264.6f, 203.4f, 0f, 5), (235.9f, 269.4f, 90f, 5), (245.3f, 253.2f, 0f, 7), (227.2f, 204.2f, 90f, 6), (223.6f, 158.6f, 0f, 5) })
        {
            var y = New("street sign", x, z);
            SaltParts.Bar(y.r, Palm, y.W(x, Land, z), y.W(x, Land + 2.5f, z), 0.1f);
            var by = Quaternion.Euler(0f, turn, 0f);
            y.r.Add(SolidShape.Box, CityLooks.WhiteBoard, y.W(x, Land + 2.2f, z) + by * new Vector3(0.62f, 0f, 0f), new Vector3(1.2f, 0.32f, 0.05f), by);
            for (int i = 0; i < letters; i++)
                foreach (float e in new[] { -1f, 1f }) y.r.Add(SolidShape.Box, Deep, y.W(x, Land + 2.2f, z) + by * new Vector3(0.18f + 0.88f * i / letters, 0.03f * (i % 2), 0.03f * e), new Vector3(0.09f, 0.13f + 0.05f * (i % 3), 0.02f), by);
        }
    }

    static void Rows(Func<string, float, float, Yard> New)
    {
        for (int k = 0; k < 9; k++)
        {
            float x = 233.4f - 4.9f * k * 1.05f;
            if (x < 194f) break;
            if (k % 2 == 0)
            {
                var y = New("washing", x, 258.6f);
                foreach (float e in new[] { -2f, 2f }) SaltParts.Bar(y.r, Grey, y.W(x + e, Land, 258.6f), y.W(x + e, Land + 2.4f, 258.6f), 0.08f);
                SaltParts.Washing(y.r, y.W(x - 2f, Land + 2.3f, 258.6f), y.W(x + 2f, Land + 2.3f, 258.6f), k, Linen, Pink, Bush, Rose);
            }
            var r = New("rakes and heaps", x, 283.8f);
            SaltThings.Put(r.r, "rakes", 0f, Datum + Land, 283.4f - 283.8f, 0f, SaltThings.Trade("rakes", k));
            if (k % 3 == 1) SaltParts.Heap(r.r, r.W(x + 1.6f, Land, 284f), 0.6f, 0.5f, Pillar, k, false, 9);
            r.r.near.AddRange(r.r.within);
            r.r.within.Clear();
        }
        for (int k = 0; k < 4; k++)
        {
            float x = 229f - 8.6f * k;
            var y = New("line over the row", x, 272f);
            SaltParts.Washing(y.r, y.W(x, 4.3f, 269.9f), y.W(x + 0.9f, 4.4f, 274.2f), k + 30, Pink, Linen, Deep, Bush);
        }
        for (int k = 0; k < 4; k++)
        {
            float x = 254f + 11.6f * k;
            var y = New("mats over the street", x, 173.8f);
            y.r.Begin(KitPart.Beam, Palm);
            foreach (float e in new[] { -1.3f, 1.3f }) SaltParts.Bar(y.r, Palm, y.W(x + e, 4.35f, 170.9f), y.W(x + e, 4.45f, 176.7f), 0.1f);
            if (k % 2 == 0) SaltParts.Matting(y.r, y.W(x - 1.7f, 4.5f, 171f), 3.4f, 5.5f, true, k, Bush, 0.2f);
            else SaltParts.Awning(y.r, y.W(x - 1.7f, 4.44f, 171f), y.W(x - 1.7f, 4.52f, 176.6f), y.W(x + 1.7f, 4.52f, 176.6f), y.W(x + 1.7f, 4.44f, 171f), k == 1 ? Pink : Deep, 0.5f, k, k == 1 ? Linen : null);
        }
        foreach (var (x, z, along) in new[] { (244.5f, 187.1f, false), (258.6f, 176.2f, true), (273.4f, 176.1f, true), (276.4f, 203.5f, true), (301f, 203.5f, true), (235.5f, 170.8f, false), (235.5f, 194.2f, false) })
        {
            var y = New("bench by a wall", x, z);
            y.Box(Block, x - (along ? 0.9f : 0.22f), Land, z - (along ? 0.22f : 0.9f), x + (along ? 0.9f : 0.22f), Land + 0.44f, z + (along ? 0.22f : 0.9f));
            y.Box((int)x % 2 == 0 ? Pink : Rose, x - (along ? 0.8f : 0.2f), Land + 0.44f, z - (along ? 0.2f : 0.8f), x + (along ? 0.1f : 0.2f), Land + 0.5f, z + (along ? 0.2f : 0.1f));
            SaltParts.Jar(y.r, y.W(x + (along ? 1.3f : 0f), Land, z + (along ? 0f : 1.3f)), 0.46f, 0.62f, (int)z % 2 == 0 ? Rose : Old, 10, null);
        }
    }

    static void Joined(Func<string, float, float, Yard> New)
    {
        foreach (var (ax, az, bx, bz, high, o) in new[]
        {
            (257.4f, 171f, 258.5f, 171f, 2.6f, Vector3.forward), (257.4f, 176.6f, 262.2f, 176.6f, 2.4f, Vector3.back), (293.2f, 158.4f, 293.2f, 171f, 1.5f, Vector3.right), (296.8f, 176.6f, 296.8f, 189f, 1.7f, Vector3.right), (222.6f, 181.9f, 224.9f, 181.9f, 3f, Vector3.forward), (221.1f, 184.5f, 224.9f, 184.5f, 3f, Vector3.back),
            (208f, 159.6f, 208f, 157.6f, 1.6f, Vector3.left), (212.4f, 238.6f, 224.6f, 238.6f, 2.2f, Vector3.back), (212f, 209f, 212f, 238.6f, 1.2f, Vector3.left), (234.6f, 238.6f, 235.4f, 238.6f, 2.4f, Vector3.back), (244.8f, 238.4f, 246.6f, 238.4f, 2.4f, Vector3.back), (256.7f, 238.4f, 262.6f, 238.4f, 2.4f, Vector3.back),
            (300.9f, 189.4f, 300.9f, 203f, 1.2f, Vector3.right), (207.4f, 283.6f, 234.4f, 283.6f, 0.7f, Vector3.forward), (312.8f, 189.6f, 312.8f, 203f, 1.9f, Vector3.right),
        })
        {
            var y = New("yard wall", (ax + bx) * 0.5f, (az + bz) * 0.5f);
            SaltParts.Wall(y.r, y.W(ax, 0f, az), y.W(bx, 0f, bz), Datum + Land - 0.1f, Datum + Land + high, o, new SaltWalling { seed = (int)(ax + bz * 3f), thick = 0.35f, batter = 0.02f });
        }
    }
}
