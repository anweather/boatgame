using UnityEngine;

// The home island's plants as shapes (B212), from numbers, each a unit across and a unit high so a piece's size scales it: the beach's creeping vine (leaves along a runner reaching down the sand), a tuft of sea grass, a mat of weed and a scatter of shells (BeachPlants), a bush (and one flowering: L13, woody stems forking into twigs, each twig hung with small leaves round darker, broader ones along the stems, where a solid core showed below them as a bowl), a screwpine on many short arched stilt roots (L12: six long straight ones stood like a tripod) under three tufts of long drooping leaves on a forked trunk, a fern's arching fronds and a thicket (InlandPlants), and a fallen palm lying with its dry fronds (FallenPalms). Soft true colours in the vertices, the leaves' share of the wind in uv3 as the trees' (SwayPlan). Plain arithmetic for the core; PlantStand draws them many at a time.
public static class PlantShapes
{
    public static readonly Color Leaf = new(0.05f, 0.12f, 0.03f, 0f), Grass = new(0.2f, 0.24f, 0.09f, 0f);
    public static readonly Color WeedDark = new(0.07f, 0.06f, 0.03f, 0f), Shell = new(0.75f, 0.7f, 0.62f, 0f), Flower = new(0.8f, 0.35f, 0.45f, 0f), FlowerPale = new(0.85f, 0.8f, 0.7f, 0f);
    public static readonly Color PalmTrunk = new(0.33f, 0.27f, 0.2f, 0f), PalmRing = new(0.22f, 0.18f, 0.13f, 0f), DryFrond = new(0.42f, 0.33f, 0.18f, 0f), Rotten = new(0.16f, 0.12f, 0.08f, 0f);

    public static ForestShapes.Shape Vine()
    {
        var vine = FloraPalette.Of(FloraKind.BeachVine);
        var s = new ForestShapes.Shape();
        for (int k = 0; k < 9; k++)
        {
            float t = k / 8f;
            var at = new Vector3(0.12f * Mathf.Sin(t * 9f), 0.15f + 0.3f * (1f - t), t);
            float w = Mathf.Lerp(0.5f, 0.2f, t);
            for (int side = -1; side <= 1; side += 2)
            {
                var tip = at + new Vector3(side * w, 0.15f, 0.05f);
                var col = vine.Leaf(0.3f + 0.6f * Seeded.Short(201, k * 2 + side + 1));
                s.Quad(at, at + new Vector3(side * w * 0.5f, 0.35f, -0.06f), tip, at + new Vector3(side * w * 0.5f, 0f, 0.1f), Vector3.up, col);
                s.Quad(at + new Vector3(side * w * 0.5f, 0f, 0.1f), tip, at + new Vector3(side * w * 0.5f, 0.35f, -0.06f), at, Vector3.up, col * 0.75f);
            }
        }
        s.UnderFrom(0, vine.underside);
        Leaves(s, 1f);
        return s;
    }

    public static ForestShapes.Shape SeaGrass()
    {
        var grass = FloraPalette.Of(FloraKind.SeaGrassTuft);
        var s = new ForestShapes.Shape();
        for (int b = 0; b < 14; b++)
        {
            float a = b * 2.39996f, lean = Mathf.Lerp(0.15f, 0.45f, Seeded.Short(211, b)), tall = Mathf.Lerp(0.6f, 1f, Seeded.Short(212, b));
            var way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            var foot = way * 0.12f;
            var tip = foot + way * lean + Vector3.up * tall;
            var side = Vector3.Cross(Vector3.up, way).normalized * 0.035f;
            bool dead = Seeded.Short(213, b) < SeaGrassDead;
            var blade = dead ? grass.deadLeaf : grass.Leaf(Mathf.Lerp(0.35f, 0.95f, Seeded.Short(214, b)));
            s.Quad(foot - side, foot + side, tip + side * 0.2f, tip - side * 0.2f, (way + Vector3.up).normalized, blade);
            s.Quad(tip - side * 0.2f, tip + side * 0.2f, foot + side, foot - side, (-way + Vector3.up).normalized, dead ? grass.deadLeaf * 0.85f : grass.Leaf(0.3f));
        }
        Leaves(s, 1f);
        return s;
    }

    public static ForestShapes.Shape Weed()
    {
        var s = new ForestShapes.Shape();
        for (int k = 0; k < 6; k++)
        {
            float x = (Seeded.Short(221, k) - 0.5f) * 0.7f, z = (k / 5f - 0.5f) * 0.9f, r = Mathf.Lerp(0.15f, 0.3f, Seeded.Short(222, k));
            s.Quad(new Vector3(x - r, 0.3f, z - r), new Vector3(x - r, 0.6f, z + r), new Vector3(x + r, 0.3f, z + r), new Vector3(x + r, 0.5f, z - r), Vector3.up, Color.Lerp(WeedDark, Grass * 0.4f, Seeded.Short(223, k)));
        }
        Still(s);
        return s;
    }

    public static ForestShapes.Shape Shells()
    {
        var s = new ForestShapes.Shape();
        for (int k = 0; k < 9; k++)
        {
            float x = (Seeded.Short(231, k) - 0.5f) * 0.9f, z = (Seeded.Short(232, k) - 0.5f) * 0.9f, r = Mathf.Lerp(0.04f, 0.09f, Seeded.Short(233, k));
            s.Quad(new Vector3(x - r, 0.4f, z), new Vector3(x, 1f, z + r), new Vector3(x + r, 0.4f, z), new Vector3(x, 0.4f, z - r), Vector3.up, Color.Lerp(Shell, FlowerPale, Seeded.Short(234, k)));
        }
        Still(s);
        return s;
    }

    public const int BushStems = 6, BushTwigs = 5, BushLeavesOnATwig = 8, BushInnerLeaves = 6;
    public const float BushLeafLong = 0.12f, BushLeafWide = 0.055f, BushInnerFrom = 0.14f, BushInnerTo = 0.92f, BushInnerLong = 0.22f, BushInnerWide = 0.085f;
    public static readonly Color BushLeafDark = new(0.035f, 0.085f, 0.02f, 0f);

    public static ForestShapes.Shape Bush(bool flowering)
    {
        var c = FloraPalette.Of(flowering ? FloraKind.FloweringBush : FloraKind.Bush);
        var s = Shrub(c);
        if (flowering)
            for (int k = 0; k < 18; k++)
            {
                float a = k * 2.39996f, up = Mathf.Lerp(0.45f, 0.95f, Seeded.Short(241, k));
                var at = new Vector3(Mathf.Cos(a) * 0.42f * (1.1f - up * 0.4f), up, Mathf.Sin(a) * 0.42f * (1.1f - up * 0.4f));
                var col = flowering ? c.Flower(k % 3 == 0 ? 1f : 0f) : Flower;
                s.Quad(at + new Vector3(-0.04f, 0f, 0f), at + new Vector3(0f, 0.04f, 0f), at + new Vector3(0.04f, 0f, 0f), at + new Vector3(0f, -0.04f, 0f), new Vector3(Mathf.Cos(a), 0.5f, Mathf.Sin(a)).normalized, col);
                s.sway.Add(SwayPlan.Leaves(up, 1f, at)); s.sway.Add(SwayPlan.Leaves(up, 1f, at)); s.sway.Add(SwayPlan.Leaves(up, 1f, at)); s.sway.Add(SwayPlan.Leaves(up, 1f, at));
            }
        s.UnderFrom(s.verts.Count, c.underside);
        return s;
    }

    public const float BushNewShare = 0.14f, BushDeadShare = 0.12f, BushNewFrom = 0.6f, BushDeadBelow = 0.5f, SeaGrassDead = 0.25f, FernDeadShare = 0.15f, ScrewDeadShare = 0.14f, ScrewDeadDroop = 0.2f;

    static ForestShapes.Shape Shrub(FloraColours c)
    {
        var s = new ForestShapes.Shape();
        var centre = new Vector3(0f, 0.4f, 0f);
        for (int e = 0; e < BushStems; e++)
        {
            float a = e * 2.39996f + 0.4f, reach = Mathf.Lerp(0.22f, 0.4f, Seeded.Short(271, e));
            float high = Mathf.Lerp(0.95f, 0.55f, reach / 0.4f) * Mathf.Lerp(0.85f, 1.05f, Seeded.Short(272, e));
            var way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            var foot = way * 0.03f;
            var top = way * reach + Vector3.up * high;
            var bend = Vector3.Lerp(foot, top, 0.5f) - way * 0.06f;
            Stick(s, foot, bend, 0.016f, c.bark);
            Stick(s, bend, top, 0.011f, c.bark);
            InnerLeaves(s, c, e, foot, bend, top);
            for (int t = 0; t < BushTwigs; t++)
            {
                int k = e * BushTwigs + t;
                float along = Mathf.Lerp(0.45f, 1f, (t + Seeded.Short(273, k)) / BushTwigs);
                var from = along < 0.5f ? Vector3.Lerp(foot, bend, along * 2f) : Vector3.Lerp(bend, top, along * 2f - 1f);
                float turn = a + Mathf.Lerp(-1.1f, 1.1f, Seeded.Short(274, k));
                var twigWay = new Vector3(Mathf.Cos(turn), Mathf.Lerp(0.2f, 0.9f, Seeded.Short(275, k)), Mathf.Sin(turn)).normalized;
                var to = from + twigWay * Mathf.Lerp(0.12f, 0.2f, Seeded.Short(276, k));
                Stick(s, from, to, 0.005f, c.bark);
                for (int l = 0; l < BushLeavesOnATwig; l++)
                {
                    int q = k * BushLeavesOnATwig + l;
                    var at = Vector3.Lerp(from, to, (l + 0.5f) / BushLeavesOnATwig) + new Vector3(Seeded.Short(277, q) - 0.5f, Seeded.Short(278, q) - 0.5f, Seeded.Short(279, q) - 0.5f) * 0.05f;
                    float spin = Seeded.Short(280, q) * Mathf.PI * 2f;
                    var outward = (at - centre).normalized;
                    var leafWay = (twigWay * 0.6f + new Vector3(Mathf.Cos(spin), 0.35f, Mathf.Sin(spin))).normalized;
                    var side = Vector3.Cross(leafWay, outward + Vector3.up * 0.5f);
                    side = side.sqrMagnitude > 1e-4f ? side.normalized : Vector3.right;
                    float length = BushLeafLong * Mathf.Lerp(0.75f, 1.2f, Seeded.Short(281, q)), wide = BushLeafWide * Mathf.Lerp(0.8f, 1.15f, Seeded.Short(282, q));
                    var tip = at + leafWay * length;
                    var mid = at + leafWay * (length * 0.4f);
                    var n = (outward + Vector3.up * 0.6f).normalized;
                    float lit = Mathf.Clamp01(0.25f + 0.55f * (at - centre).magnitude / 0.5f + 0.3f * (Seeded.Short(283, q) - 0.5f));
                    float which = Seeded.Short(284, q);
                    var col = lit > BushNewFrom && which < BushNewShare ? c.newLeaf : lit < BushDeadBelow && which < BushDeadShare ? c.deadLeaf : c.Leaf(lit);
                    int leaf = s.verts.Count;
                    s.Quad(at, mid + side * wide, tip, mid - side * wide, n, col);
                    s.Quad(at, mid - side * wide, tip, mid + side * wide, n, col * 0.8f);
                    s.UnderFrom(leaf, c.underside);
                }
            }
        }
        Leaves(s, 1f);
        return s;
    }

    static void InnerLeaves(ForestShapes.Shape s, FloraColours c, int stem, Vector3 foot, Vector3 bend, Vector3 top)
    {
        for (int l = 0; l < BushInnerLeaves; l++)
        {
            int q = stem * BushInnerLeaves + l;
            float along = Mathf.Lerp(BushInnerFrom, BushInnerTo, (l + Seeded.Short(285, q)) / BushInnerLeaves), spin = q * 2.39996f;
            var at = along < 0.5f ? Vector3.Lerp(foot, bend, along * 2f) : Vector3.Lerp(bend, top, along * 2f - 1f);
            var way = new Vector3(Mathf.Cos(spin), Mathf.Lerp(0.1f, 0.8f, Seeded.Short(286, q)), Mathf.Sin(spin)).normalized;
            var side = Vector3.Cross(way, Vector3.up).normalized * (BushInnerWide * Mathf.Lerp(0.75f, 1.2f, Seeded.Short(287, q)));
            var tip = at + way * (BushInnerLong * Mathf.Lerp(0.7f, 1.2f, Seeded.Short(288, q)));
            var mid = Vector3.Lerp(at, tip, 0.45f) + Vector3.up * 0.02f;
            var n = (way + Vector3.up).normalized;
            var colour = Color.Lerp(c.shade, c.Leaf(0.2f), Mathf.Clamp01(along * 0.7f + 0.3f * Seeded.Short(289, q)));
            int leaf = s.verts.Count;
            s.Quad(at, mid + side, tip, mid - side, n, colour);
            s.Quad(at, mid - side, tip, mid + side, n, colour * 0.8f);
            s.UnderFrom(leaf, colour * 0.9f);
        }
    }

    public static ForestShapes.Shape Fern()
    {
        var c = FloraPalette.Of(FloraKind.Fern);
        var s = ScaledToUnit(ForestShapes.Fern(true), 2.2f, ForestShapes.FernHeight);
        const int quadsAFrond = 8;
        for (int q = 0; q * 4 < s.verts.Count; q++)
        {
            int frond = q / quadsAFrond;
            bool back = q % 2 == 1, dead = Seeded.Short(301, frond) < FernDeadShare;
            var mid = (s.verts[q * 4] + s.verts[q * 4 + 2]) * 0.5f;
            float out2 = new Vector2(mid.x, mid.z).magnitude * 2f;
            var top = dead ? Color.Lerp(c.deadLeaf, c.bark, 0.35f + 0.3f * out2) : c.Leaf(Mathf.Clamp01(0.3f + 0.65f * out2));
            var under = dead ? c.deadLeaf * 0.8f : c.underside;
            for (int i = q * 4; i < q * 4 + 4; i++)
            {
                s.colors[i] = back ? under : top;
                s.unders.Add(back ? top : under);
            }
        }
        return s;
    }

    static void Repainted(ForestShapes.Shape s, FloraColours c, int from)
    {
        float most = 1e-4f;
        for (int i = from; i < s.colors.Count; i++) most = Mathf.Max(most, FloraPalette.Luminance(s.colors[i]));
        for (int i = from; i < s.colors.Count; i++) s.colors[i] = c.Leaf(Mathf.Clamp01(FloraPalette.Luminance(s.colors[i]) / most));
    }

    public static ForestShapes.Shape Thicket()
    {
        var s = new ForestShapes.Shape();
        for (int h = 0; h < 6; h++)
        {
            float a = h * 2.1f, r = h == 0 ? 0f : 0.28f;
            var b = ScaledToUnit(ForestShapes.Lump(), 2.2f, ForestShapes.BushHeight);
            float k = h == 0 ? 0.75f : Mathf.Lerp(0.45f, 0.6f, Seeded.Short(251, h));
            int first = s.verts.Count;
            for (int i = 0; i < b.verts.Count; i++)
            {
                var p = b.verts[i] * k + new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r);
                s.verts.Add(p); s.normals.Add(b.normals[i]); s.colors.Add(b.colors[i]); s.sway.Add(SwayPlan.Leaves(p.y, 1f, p));
            }
            foreach (int t in b.tris) s.tris.Add(first + t);
        }
        Repainted(s, FloraPalette.Of(FloraKind.Thicket), 0);
        return s;
    }

    public const int ScrewRoots = 9, ScrewTufts = 3, ScrewLeaves = 14;
    public const float ScrewRootsFrom = 0.2f, ScrewRootsSpread = 0.085f, TrunkInto = 0.06f;

    public static ForestShapes.Shape Screwpine()
    {
        var c = FloraPalette.Of(FloraKind.Screwpine);
        var s = new ForestShapes.Shape();
        for (int r = 0; r < ScrewRoots; r++)
        {
            float a = r * 2.39996f + 0.3f, reach = ScrewRootsSpread * Mathf.Lerp(0.75f, 1.1f, Seeded.Short(263, r));
            var way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            var from = way * 0.025f + Vector3.up * (ScrewRootsFrom * Mathf.Lerp(0.6f, 1f, Seeded.Short(264, r)));
            var knee = way * reach * 0.72f + Vector3.up * (from.y * 0.5f);
            var foot = way * reach - Vector3.up * 0.03f;
            Stick(s, from, knee, 0.017f, c.bark);
            Stick(s, knee, foot, 0.015f, Color.Lerp(c.bark, Rotten, 0.4f));
        }
        var fork = new Vector3(0.03f, 0.5f, 0f);
        Stick(s, new Vector3(0f, -TrunkInto, 0f), fork, 0.038f, c.bark);
        var tops = new Vector3[ScrewTufts];
        for (int t = 0; t < ScrewTufts; t++)
        {
            float a = t * 2.1f + 0.5f;
            tops[t] = fork + new Vector3(Mathf.Cos(a) * 0.13f, Mathf.Lerp(0.16f, 0.26f, Seeded.Short(265, t)), Mathf.Sin(a) * 0.13f);
            Stick(s, fork, tops[t], 0.022f, c.bark);
        }
        int leaves = s.verts.Count;
        for (int t = 0; t < ScrewTufts; t++)
            for (int k = 0; k < ScrewLeaves; k++)
            {
                float a = k * 2.39996f + t, length = Mathf.Lerp(0.26f, 0.4f, Seeded.Short(261, t * 31 + k)), droop = Mathf.Lerp(0.05f, 0.3f, Seeded.Short(262, t * 31 + k));
                var way = new Vector3(Mathf.Cos(a), Mathf.Lerp(0.15f, 0.9f, Seeded.Short(266, t * 31 + k)), Mathf.Sin(a)).normalized;
                var mid = tops[t] + way * length * 0.5f + Vector3.up * 0.02f;
                var tip = tops[t] + way * length - Vector3.up * droop * length;
                var side = Vector3.Cross(Vector3.up, new Vector3(way.x, 0f, way.z)).normalized * 0.022f;
                bool dead = droop > ScrewDeadDroop && Seeded.Short(268, t * 31 + k) < ScrewDeadShare;
                var col = dead ? c.deadLeaf : c.Leaf(Mathf.Lerp(0.25f, 1f, Seeded.Short(267, t * 31 + k)));
                var under = dead ? c.deadLeaf * 0.85f : c.underside;
                int leaf = s.verts.Count;
                s.Quad(tops[t] - side * 0.5f, tops[t] + side * 0.5f, mid + side, mid - side, Vector3.up, col);
                s.Quad(mid - side, mid + side, tip, tip, Vector3.up, col);
                s.UnderFrom(leaf, under);
                s.Quad(mid - side, mid + side, tops[t] + side * 0.5f, tops[t] - side * 0.5f, Vector3.down, under);
                s.Quad(tip, tip, mid + side, mid - side, Vector3.down, under);
                s.UnderFrom(leaf + 8, col);
            }
        for (int i = 0; i < s.verts.Count; i++) s.sway.Add(i < leaves ? Vector4.zero : SwayPlan.Leaves(s.verts[i].y, 1f, s.verts[i]));
        return s;
    }

    public static ForestShapes.Shape FallenPalm(bool rotten)
    {
        var s = Log(rotten ? Rotten : PalmTrunk, rotten ? Rotten * 0.8f : PalmRing, 9, true);
        if (!rotten)
        {
            var crown = new Vector3(0f, 0f, 0.5f);
            int first = s.verts.Count;
            for (int k = 0; k < 7; k++)
            {
                float a = k * 0.9f - 2.7f;
                var way = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a) * 0.6f + 0.4f).normalized;
                var tip = crown + way * 0.45f + Vector3.down * 0.6f;
                var side = Vector3.Cross(Vector3.up, way).normalized * 0.05f;
                var col = Color.Lerp(DryFrond, Rotten, 0.35f * Seeded.Short(271, k));
                s.Quad(crown - side, crown + side, tip + side * 0.4f, tip - side * 0.4f, Vector3.up, col);
                s.Quad(tip - side * 0.4f, tip + side * 0.4f, crown + side, crown - side, Vector3.down, col * 0.7f);
            }
            for (int i = first; i < s.verts.Count; i++) s.sway.Add(SwayPlan.Leaves(0.5f, 1f, s.verts[i]));
        }
        return s;
    }

    static ForestShapes.Shape Log(Color body, Color ring, int sides, bool ringed)
    {
        var s = new ForestShapes.Shape();
        const int along = 6;
        for (int j = 0; j < along; j++)
            for (int i = 0; i < sides; i++)
            {
                float z0 = (float)j / along - 0.5f, z1 = (j + 1f) / along - 0.5f;
                float a0 = 2f * Mathf.PI * i / sides, a1 = 2f * Mathf.PI * (i + 1) / sides;
                var n0 = new Vector3(Mathf.Cos(a0), Mathf.Sin(a0), 0f) * 0.5f;
                var n1 = new Vector3(Mathf.Cos(a1), Mathf.Sin(a1), 0f) * 0.5f;
                var mid = (n0 + n1).normalized;
                var col = ringed && j % 2 == 1 ? ring : body;
                col = Color.Lerp(col, col * 0.7f, Mathf.Clamp01(-mid.y));
                s.Quad(n0 + Vector3.forward * z0 + Vector3.up * 0.5f, n1 + Vector3.forward * z0 + Vector3.up * 0.5f, n1 + Vector3.forward * z1 + Vector3.up * 0.5f, n0 + Vector3.forward * z1 + Vector3.up * 0.5f, mid, col);
            }
        for (int end = -1; end <= 1; end += 2)
            for (int i = 0; i < sides; i++)
            {
                float a0 = 2f * Mathf.PI * i / sides, a1 = 2f * Mathf.PI * (i + 1) / sides;
                var c = new Vector3(0f, 0.5f, end * 0.5f);
                var p0 = c + new Vector3(Mathf.Cos(a0), Mathf.Sin(a0), 0f) * 0.5f;
                var p1 = c + new Vector3(Mathf.Cos(a1), Mathf.Sin(a1), 0f) * 0.5f;
                if (end < 0) s.Quad(c, p1, p0, c, Vector3.back, ring);
                else s.Quad(c, p0, p1, c, Vector3.forward, ring);
            }
        Still(s);
        return s;
    }

    static void Stick(ForestShapes.Shape s, Vector3 from, Vector3 to, float r, Color col)
    {
        var up = (to - from).normalized;
        var a = Vector3.Cross(up, Vector3.forward).sqrMagnitude > 1e-4f ? Vector3.Cross(up, Vector3.forward).normalized : Vector3.right;
        var b = Vector3.Cross(up, a);
        for (int i = 0; i < 4; i++)
        {
            float t0 = i * Mathf.PI * 0.5f, t1 = (i + 1) * Mathf.PI * 0.5f;
            var d0 = (a * Mathf.Cos(t0) + b * Mathf.Sin(t0)) * r;
            var d1 = (a * Mathf.Cos(t1) + b * Mathf.Sin(t1)) * r;
            s.Quad(from + d0, to + d0, to + d1, from + d1, (d0 + d1).normalized, col);
        }
    }

    static ForestShapes.Shape ScaledToUnit(ForestShapes.Shape from, float wide, float high)
    {
        var s = new ForestShapes.Shape();
        for (int i = 0; i < from.verts.Count; i++)
        {
            var v = from.verts[i];
            var p = new Vector3(v.x / wide, v.y / high, v.z / wide);
            s.verts.Add(p);
            s.normals.Add(from.normals[i]);
            s.colors.Add(from.colors[i]);
            s.sway.Add(SwayPlan.Leaves(p.y, 1f, p));
        }
        s.tris.AddRange(from.tris);
        return s;
    }

    static void Tint(ForestShapes.Shape s, Color by)
    {
        for (int i = 0; i < s.colors.Count; i++) s.colors[i] = new Color(s.colors[i].r * by.r, s.colors[i].g * by.g, s.colors[i].b * by.b, s.colors[i].a);
    }

    static void Leaves(ForestShapes.Shape s, float top)
    {
        s.sway.Clear();
        for (int i = 0; i < s.verts.Count; i++) s.sway.Add(SwayPlan.Leaves(s.verts[i].y, top, s.verts[i]));
    }

    static void Still(ForestShapes.Shape s)
    {
        s.sway.Clear();
        for (int i = 0; i < s.verts.Count; i++) s.sway.Add(Vector4.zero);
    }
}
