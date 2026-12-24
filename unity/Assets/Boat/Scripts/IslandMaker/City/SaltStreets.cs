using System;
using System.Linq;
using UnityEngine;
using static SaltOutdoors;

// The white salt city's ways: paved lanes, the white arches, rows, lamps, greens and wells.
public static class SaltStreets
{
    const string Blue = SaltParts.Blue;

    public static void Walked(Func<string, float, float, SaltYard> New, SaltWay w)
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
                        SaltWalls.Wall(y.r, y.W(p.x, 0f, p.y) + side * (s * (w.half + 0.1f)), y.W(q.x, 0f, q.y) + side * (s * (w.half + 0.1f)), Datum - 0.3f, Datum + la, side * s, f);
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
            PavedInLengths(New, w, seed, a, b, alongZ);
        }
    }

    static void PavedInLengths(Func<string, float, float, SaltYard> New, SaltWay w, int seed, Vector2 a, Vector2 b, bool alongZ)
    {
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

    public static void WhiteArches(Func<string, float, float, SaltYard> New)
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
            SaltWalls.WindTower(y.r, y.W(240f, 0f, z).x, y.W(240f, 0f, z).z, 1.15f, Datum + Over(0.5f) - 0.1f, Datum + Over(0.5f) + 2.9f, 17, false);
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

    public static void Lamps(Func<string, float, float, SaltYard> New, SaltQuarterPlan p)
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

    public static void Greens(Func<string, float, float, SaltYard> New, SaltQuarterPlan p)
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

    public static void Wells(Func<string, float, float, SaltYard> New, SaltQuarterPlan p)
    {
        var n = New("the lane well", 223.4f, 183f);
        n.Box(Pillar, 222.8f, Land, 182.3f, 224.4f, Land + 0.72f, 184.1f);
        n.Box(Blue, 222.74f, Land + 0.72f, 182.24f, 224.46f, Land + 0.86f, 184.16f);
        new SaltParts.Shape(n.r).Face(SaltParts.Sweet, Vector3.up, n.W(223f, Land + 0.88f, 182.5f), n.W(224.2f, Land + 0.88f, 182.5f), n.W(224.2f, Land + 0.88f, 183.9f), n.W(223f, Land + 0.88f, 183.9f));
        SaltWalls.Wall(n.r, n.W(224.9f, 0f, 181.8f), n.W(224.9f, 0f, 184.6f), Datum + Land, Datum + Land + 3.1f, Vector3.left, new SaltWalling { seed = 4, thick = 0.4f, crust = 0.2f, outside = Pillar });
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

    public static void Rows(Func<string, float, float, SaltYard> New)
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
            SaltThings.Put(r.r, "rakes", 0f, Datum + Land, 283.4f - 283.8f, 0f, SaltTradeThings.Trade("rakes", k));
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

    public static void Joined(Func<string, float, float, SaltYard> New)
    {
        foreach (var (ax, az, bx, bz, high, o) in new[]
        {
            (257.4f, 171f, 258.5f, 171f, 2.6f, Vector3.forward), (257.4f, 176.6f, 262.2f, 176.6f, 2.4f, Vector3.back), (293.2f, 158.4f, 293.2f, 171f, 1.5f, Vector3.right), (296.8f, 176.6f, 296.8f, 189f, 1.7f, Vector3.right), (222.6f, 181.9f, 224.9f, 181.9f, 3f, Vector3.forward), (221.1f, 184.5f, 224.9f, 184.5f, 3f, Vector3.back),
            (208f, 159.6f, 208f, 157.6f, 1.6f, Vector3.left), (212.4f, 238.6f, 224.6f, 238.6f, 2.2f, Vector3.back), (212f, 209f, 212f, 238.6f, 1.2f, Vector3.left), (234.6f, 238.6f, 235.4f, 238.6f, 2.4f, Vector3.back), (244.8f, 238.4f, 246.6f, 238.4f, 2.4f, Vector3.back), (256.7f, 238.4f, 262.6f, 238.4f, 2.4f, Vector3.back),
            (300.9f, 189.4f, 300.9f, 203f, 1.2f, Vector3.right), (207.4f, 283.6f, 234.4f, 283.6f, 0.7f, Vector3.forward), (312.8f, 189.6f, 312.8f, 203f, 1.9f, Vector3.right),
        })
        {
            var y = New("yard wall", (ax + bx) * 0.5f, (az + bz) * 0.5f);
            SaltWalls.Wall(y.r, y.W(ax, 0f, az), y.W(bx, 0f, bz), Datum + Land - 0.1f, Datum + Land + high, o, new SaltWalling { seed = (int)(ax + bz * 3f), thick = 0.35f, batter = 0.02f });
        }
    }
}
