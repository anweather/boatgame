using UnityEngine;
using static IslandPlantPalette;

// Home's bushes, canes and garden plants, and the shore's own trees, cut from the leaves' sheets (#1709, -cut-leaves): a bush as a fan of twigs from its foot, bamboo's leaves hanging from its canes, ironwood's needles combed by the wind, ginger's stalks, the pandanus's long blades, silver plumes, curtains of moss; and the flora's kinds that stand at home (CutFlora), each in the unit size FloraStand gives it: breadfruit, banana, ti, croton, red hibiscus and frangipani of the gardens, naupaka, heliotrope, almond and mahogany of the beach.
public static partial class IslandPlantShapes
{
    static Color Toned(PlantBrush b, Color tint)
    {
        float shade = b.U(0.72f, 1.14f);
        return new Color(tint.r * shade, tint.g * shade, tint.b * shade);
    }

    static void Mound(PlantBrush b, LeafSpray spray, Vector3 foot, Vector3 size, int count, bool folded, Color tint, LeafSpray? other = null, float combed = 0f)
    {
        var middle = foot + V(0f, size.y * 0.4f, 0f);
        (Vector3, float) Lit(Vector3 p)
        {
            var round = V((p.x - middle.x) / size.x, (p.y - middle.y) / size.y, (p.z - middle.z - combed * 0.5f * size.z) / size.z);
            return ((round * 0.8f + Vector3.up * 0.55f).normalized, Mathf.Clamp01(0.05f + 0.35f * Mathf.Clamp01((p.y - foot.y) / size.y) + 0.6f * Mathf.Min(1f, round.magnitude)));
        }
        float turned = b.U() * 6.28f;
        for (int k = 0; k < count; k++)
        {
            float a = turned + k * 2.39996f, up = Mathf.Lerp(0.1f, 1.45f, Mathf.Pow((k + 0.5f) / count, 0.9f));
            var way = V(Mathf.Cos(a) * Mathf.Cos(up) * size.x, Mathf.Sin(up) * size.y, Mathf.Sin(a) * Mathf.Cos(up) * size.z + combed * size.z);
            float length = way.magnitude * b.U(0.82f, 1.08f);
            var face = Vector3.Cross(way, V(-Mathf.Sin(a), 0f, Mathf.Cos(a))) * -1f + V(b.U(-0.5f, 0.5f), b.U(-0.2f, 0.8f), b.U(-0.5f, 0.5f)) * way.magnitude;
            if (face.y < 0f) face = -face;
            var from = foot + V(way.x, 0f, way.z) * b.U(0.06f, 0.2f) + V(0f, size.y * b.U(-0.06f, 0.1f), 0f);
            var own = other is { } bare && k % 3 == 2 ? bare : spray;
            b.cut.Spray(own, from, way, face, length, Mathf.Max(length, 0.8f * size.x) * (folded ? 1f : 1.25f), 0.1f, 0.6f, Lit, b.U() < 0.5f, folded);
            b.Lay(own, Toned(b, tint), 0.3f);
        }
    }

    static ForestShapes.Shape CutHillBush(int shape, Level level)
    {
        var b = new PlantBrush(35100 + shape * 37);
        float grown = By(level, 100, 82, 92) * 0.01f;
        Mound(b, LeafSpray.CloudLeaf, V(0f, -0.03f, -0.3f), V(0.78f, (1.3f - 0.1f * shape) * grown, 0.85f), By(level, 13, 7, 4), level == Level.Whole, new Color(0.95f, 1f, 0.95f), null, 0.42f);
        return b.Done(0.12f);
    }

    static ForestShapes.Shape CutHibiscus(int shape, Level level)
    {
        var b = new PlantBrush(20500 + shape * 41);
        Mound(b, shape == 0 ? LeafSpray.BroadCoral : LeafSpray.BroadGold, V(0f, -0.03f, 0f), V(1.15f, By(level, 175, 185, 215) * 0.01f, 1.15f), By(level, 17, 8, 5), level == Level.Whole, Color.white, LeafSpray.Broad);
        return b.Done(0.2f);
    }

    static void CaneLeaves(PlantBrush b, Vector3 at, Vector3 out_, float length, Level level, float open)
    {
        var way = out_ + V(b.U(-0.5f, 0.5f), b.U(-0.9f, 0.1f), b.U(-0.5f, 0.5f));
        b.cut.Spray(LeafSpray.CaneLeaf, at, way, Vector3.Cross(out_, Vector3.up) * b.U(-1.4f, 1.4f) + Vector3.up * 0.6f + out_ * 0.5f, length, length * 0.95f, -0.08f, 0.9f, p => ((out_ * 0.6f + Vector3.up * 0.7f).normalized, Mathf.Clamp01(open + 0.35f * (p - at).magnitude / length)), b.U() < 0.5f);
        b.Lay(LeafSpray.CaneLeaf, Toned(b, new Color(0.66f, 0.8f, 0.66f)), 0.6f);
    }

    static void Tuft(PlantBrush b, Vector3 at, float r, int count, Level level)
    {
        (Vector3, float) Lit(Vector3 p) => (((p - at) / r * 0.6f + Vector3.up * 0.6f).normalized, Mathf.Clamp01(0.4f + 0.4f * (p.y - at.y) / r + 0.35f * (p - at).magnitude / r));
        for (int k = 0; k < count; k++)
        {
            var way = PlantBrush.Way(k * 2.39996f + b.U(0f, 0.8f), Mathf.Lerp(-0.3f, 1f, (k + 0.5f) / count)) * 0.75f + V(0f, 0f, 0.8f);
            float length = r * b.U(1.7f, 2.4f);
            b.cut.Spray(LeafSpray.Needles, at - V(0f, 0f, 0.5f * r), way, Vector3.up + V(b.U(-0.5f, 0.5f), 0f, 0f), length, length * 0.9f, 0.06f, 0.9f, Lit, b.U() < 0.5f);
            b.Lay(LeafSpray.Needles, Toned(b, Color.white), 0.5f);
        }
    }

    static ForestShapes.Shape CutGinger(int shape, Level level)
    {
        var b = new PlantBrush(36300 + shape * 47);
        int stalks = By(level, 8, 5, 3);
        for (int s = 0; s < stalks; s++)
        {
            float a = s * 2.39996f + shape, high = b.U(1.1f, 1.6f);
            bool blooms = s % 2 != shape;
            float from = blooms ? 0.01f : 0.51f, to = from + 0.48f;
            if (b.U() < 0.5f) (from, to) = (to, from);
            b.cut.Strip(LeafSpray.GingerStalks, from, to, V(Mathf.Sin(a) * 0.14f, -0.02f, Mathf.Cos(a) * 0.14f), V(Mathf.Sin(a) * 0.45f, 1f, Mathf.Cos(a) * 0.45f), high, high * 0.5f, 0.12f, By(level, 3, 2, 1), 0.12f, 0.85f, 0.6f);
            b.Lay(LeafSpray.GingerStalks, Toned(b, Color.white), 0.5f);
        }
        return b.Done(0.3f);
    }

    static void LongBlade(PlantBrush b, Vector3 root, Vector3 way, float length, bool dead, int parts, float open)
    {
        float from = dead ? 0.155f : 0.015f, to = from + 0.12f;
        b.cut.Strip(LeafSpray.LongBlades, from, to, root, way, length, 0.12f * length, 0.75f, parts, 0.3f, open, 0.6f);
        b.Lay(LeafSpray.LongBlades, Toned(b, Color.white), 0.5f);
    }

    static void Silver(PlantBrush b, Vector3 foot, Vector3 way, float length, int parts)
    {
        float from = b.U() < 0.5f ? 0.33f : 0.68f, to = from + 0.26f;
        foreach (float turn in parts > 1 ? new[] { 0f, 1.57f } : new[] { 0f })
        {
            b.cut.Strip(LeafSpray.LongBlades, from, to, foot, Quaternion.AngleAxis(turn * Mathf.Rad2Deg, Vector3.up) * way, length, length * 0.2f, 0.12f, parts, 0f, 1f, 0.9f);
            b.Lay(LeafSpray.LongBlades, Color.white, 0.8f);
        }
    }

    static void Hangs(PlantBrush b, Vector3 from, float length, float wide, Color tint)
    {
        float a = b.U() * 6.28f, at = b.U() < 0.5f ? 0.01f : 0.51f;
        var side = V(Mathf.Cos(a), 0f, Mathf.Sin(a));
        b.cut.Hanging(LeafSpray.Moss, at, at + 0.48f, from, side, length, wide, 0.55f, 0.9f);
        b.Lay(LeafSpray.Moss, Toned(b, tint), 0.8f);
    }

    public static bool Cuts(FloraKind k) => k is FloraKind.Breadfruit or FloraKind.Banana or FloraKind.Ti or FloraKind.Croton or FloraKind.RedHibiscus or FloraKind.Frangipani or FloraKind.Naupaka or FloraKind.TreeHeliotrope or FloraKind.TropicalAlmond or FloraKind.BeachMahogany;

    public static ForestShapes.Shape CutFlora(FloraKind k, int shape, bool whole) => PlantBrush.Drawn(whole, () =>
    {
        var level = whole ? Level.Whole : Level.Low;
        var s = k switch
        {
            FloraKind.Breadfruit => Breadfruit(shape, level),
            FloraKind.Banana => BananaClump(shape, level),
            FloraKind.Ti => TiCanes(shape, level),
            FloraKind.Croton => Bushy(41100 + shape * 7, LeafSpray.CrotonLeaf, V(0.8f, 1.4f, 0.8f), By(level, 13, 6, 0), whole, shape == 0 ? Color.white : new Color(0.95f, 0.8f, 0.9f)),
            FloraKind.RedHibiscus => Bushy(41200 + shape * 7, LeafSpray.BroadCoral, V(1.4f, 2.6f, 1.4f), By(level, 18, 8, 0), whole, Color.white),
            FloraKind.Naupaka => Bushy(41300 + shape * 7, LeafSpray.Rosettes, V(1f, shape == 1 ? 0.95f : 1.15f, 1f), By(level, 11, 5, 0), whole, new Color(1.05f, 1.1f, 0.9f)),
            FloraKind.TreeHeliotrope => ShoreTree(41400 + shape * 7, LeafSpray.SilverLeaf, 5.4f, 3.6f, 0.36f, 5, 6, level, new Color(1f, 1f, 1f), BreadBark),
            FloraKind.TropicalAlmond => Tiered(shape, level),
            FloraKind.BeachMahogany => ShoreTree(41600 + shape * 7, LeafSpray.Rosettes, 9f, 5.2f, 0.5f, 8, 8, level, new Color(0.72f, 0.8f, 0.7f), BreadBark),
            _ => Rosetted(shape, level),
        };
        Unit(s);
        return s;
    });

    static void Unit(ForestShapes.Shape s)
    {
        float r = 1e-4f, top = 1e-4f;
        foreach (var v in s.verts) (r, top) = (Mathf.Max(r, Mathf.Abs(v.x), Mathf.Abs(v.z)), Mathf.Max(top, v.y));
        var size = V(0.5f / r, 1f / top, 0.5f / r);
        for (int i = 0; i < s.verts.Count; i++)
        {
            var n = s.normals[i];
            s.verts[i] = Vector3.Scale(s.verts[i], size);
            s.normals[i] = V(n.x / size.x, n.y / size.y, n.z / size.z).normalized;
            var w = s.sway[i];
            w.x /= top;
            s.sway[i] = w;
        }
    }

    static ForestShapes.Shape Bushy(int seed, LeafSpray spray, Vector3 size, int count, bool folded, Color tint)
    {
        var b = new PlantBrush(seed);
        Mound(b, spray, V(0f, -0.02f, 0f), size, count, folded, tint);
        return b.Done(0.12f);
    }

    static ForestShapes.Shape BananaClump(int shape, Level level)
    {
        var b = new PlantBrush(40700 + shape * 31);
        int stems = shape == 0 ? 4 : 3;
        for (int c = 0; c < stems; c++)
        {
            float a = c * 2.39996f + shape, tall = b.U(2f, 2.9f) * (c == 0 ? 1.1f : 1f);
            Vector3 w = V(Mathf.Cos(a), 0f, Mathf.Sin(a)), foot = c == 0 ? V(0f, 0f, 0f) : w * 0.4f, top = foot + w * 0.15f + V(0f, tall, 0f);
            b.Tube(new[] { foot - V(0f, 0.1f, 0f), Vector3.Lerp(foot, top, 0.6f), top }, new[] { 0.16f, 0.12f, 0.08f }, By(level, 7, 4, 3), GingerLit * 0.55f, GingerLit * 0.8f, 0.1f);
            int leaves = By(level, 7, 4, 3);
            for (int k = 0; k < leaves; k++) CutBanana(b, top - V(0f, 0.03f * k, 0f), PlantBrush.Way(k * 2.39996f + c, Mathf.Lerp(1.25f, 0.4f, k / (float)leaves)), b.U(1.5f, 2.2f), By(level, 4, 2, 2));
        }
        if (level == Level.Whole)
            for (int k = 0; k < 14; k++) b.Kite(V(0.36f + 0.1f * Mathf.Sin(k * 2.4f), 1.9f - 0.035f * k, 0.1f * Mathf.Cos(k * 2.4f)), V(Mathf.Sin(k * 2.4f), 0.8f, Mathf.Cos(k * 2.4f)), V(Mathf.Sin(k * 2.4f), 0.4f, Mathf.Cos(k * 2.4f)).normalized, 0.2f, 0.07f, PandanFruit * 0.8f, PandanFruit, 0f, 0f);
        return b.Done(0.3f);
    }

    static ForestShapes.Shape TiCanes(int shape, Level level)
    {
        var b = new PlantBrush(40900 + shape * 31);
        for (int c = 0; c < 3; c++)
        {
            float a = c * 2.39996f + shape, tall = b.U(1.2f, 2.3f);
            Vector3 w = V(Mathf.Cos(a), 0f, Mathf.Sin(a)), top = w * 0.35f + V(0f, tall, 0f);
            b.Stem(w * 0.08f, top, 0.03f, BreadBark);
            int leaves = By(level, 9, 6, 5);
            for (int k = 0; k < leaves; k++)
            {
                bool red = shape == 0 ? b.U() < 0.85f : b.U() < 0.15f;
                float from = red ? 0.64f : 0.835f, to = from + (red ? 0.19f : 0.16f);
                b.cut.Strip(LeafSpray.Blades, from, to, top - V(0f, 0.02f * k, 0f), PlantBrush.Way(k * 2.39996f + c, Mathf.Lerp(1.3f, 0.1f, (k + 0.5f) / leaves)), b.U(0.65f, 0.9f), 0.21f, b.U(0.35f, 0.6f), By(level, 2, 1, 1), 0.16f, Mathf.Lerp(1f, 0.55f, k / (float)leaves), 0.6f);
                b.Lay(LeafSpray.Blades, Toned(b, Color.white), 0.5f);
            }
        }
        return b.Done(0.3f);
    }

    static ForestShapes.Shape ShoreTree(int seed, LeafSpray spray, float high, float reach, float flat, int heads, int sprays, Level level, Color tint, Color bark)
    {
        var b = new PlantBrush(seed);
        var fork = Trunk(b, level, high * 0.4f, 0.24f, 0.3f, seed % 6, bark * 0.8f, bark);
        var leaves = new Leafage { spray = spray, sprays = sprays, flat = flat + 0.2f, fork = fork, reach = reach, tint = tint };
        for (int k = 0; k < heads; k++)
        {
            float a = k * 2.39996f + seed, t = Mathf.Sqrt((k + 0.3f) / heads), out_ = reach * 0.68f * t, r = reach * b.U(0.36f, 0.46f);
            var at = V(fork.x + Mathf.Sin(a) * out_, high * (0.88f - flat * 0.5f * t * t) - 0.35f * r * flat, fork.z + Mathf.Cos(a) * out_);
            Limb(b, level, fork, at, 0.12f, bark);
            Head(b, at, r, leaves, level);
        }
        return b.Done(0.2f);
    }

    const float TierTilt = 0.65f;

    static ForestShapes.Shape Tiered(int shape, Level level)
    {
        var b = new PlantBrush(41500 + shape * 7);
        const float high = 9.5f;
        b.Tube(new[] { V(0f, -0.3f, 0f), V(0.05f, high * 0.4f, 0f), V(0f, high * 0.92f, 0.05f) }, new[] { 0.34f, 0.22f, 0.06f }, By(level, 8, 4, 3), BreadBark * 0.8f, BreadBark);
        var rust = new Color(1.7f, 0.55f, 0.35f);
        for (int t = 0; t < 4; t++)
        {
            float up = high * (0.4f + 0.16f * t), reach = Mathf.Lerp(4.2f, 1.8f, t / 3f);
            for (int k = 0; k < 6; k++)
            {
                float a = k * 1.0472f + t * 0.63f + b.U(-0.15f, 0.15f), long_ = reach * b.U(0.85f, 1.1f);
                Vector3 w = V(Mathf.Cos(a), 0f, Mathf.Sin(a)), from = V(0f, up, 0f), to = from + w * (long_ * 0.62f) + V(0f, 0.25f, 0f);
                Limb(b, level, from, to, 0.07f, BreadBark);
                for (int i = 0; i < By(level, 3, 1, 1); i++)
                {
                    var foot = Vector3.Lerp(from, to, i == 0 ? 0.5f : 0.75f);
                    var way = Quaternion.AngleAxis(i == 0 ? 0f : i == 1 ? 38f : -38f, Vector3.up) * w + V(0f, b.U(0f, 0.22f), 0f);
                    float length = long_ * (i == 0 ? 0.66f : 0.42f);
                    b.cut.Spray(LeafSpray.Rosettes, foot, way, Vector3.up + V(-w.z, 0f, w.x) * ((k + i + t) % 2 == 0 ? TierTilt : -TierTilt), length, length * 1.05f, 0.05f, 0.7f, p => ((w * 0.35f + Vector3.up).normalized, Mathf.Clamp01(0.35f + 0.14f * t + 0.4f * V(p.x, 0f, p.z).magnitude / reach)), b.U() < 0.5f);
                    b.Lay(LeafSpray.Rosettes, Toned(b, b.U() < (shape == 1 ? 0.22f : 0.05f) ? rust : new Color(0.85f, 0.92f, 0.8f)), 0.4f);
                }
            }
        }
        return b.Done(0.2f);
    }

    static ForestShapes.Shape Rosetted(int shape, Level level)
    {
        var b = new PlantBrush(41800 + shape * 7);
        var fork = V(0f, 1.3f, 0f);
        b.Tube(new[] { V(0f, -0.1f, 0f), fork }, new[] { 0.22f, 0.17f }, By(level, 7, 4, 3), BreadBarkTop * 0.75f, BreadBarkTop);
        for (int k = 0; k < 8; k++)
        {
            float a = k * 2.39996f + shape, out_ = b.U(0.9f, 1.9f);
            Vector3 w = V(Mathf.Sin(a), 0f, Mathf.Cos(a)), mid = fork + w * (out_ * 0.6f) + V(0f, 0.7f, 0f), tip = fork + w * out_ + V(0f, b.U(1.5f, 2.3f), 0f);
            if (level == Level.Whole) b.Tube(new[] { fork, mid, tip }, new[] { 0.11f, 0.085f, 0.06f }, 5, BreadBarkTop * 0.9f, BreadBarkTop);
            else b.Stem(fork, tip, 0.1f, BreadBarkTop);
            Mound(b, LeafSpray.Rosettes, tip - V(0f, 0.12f, 0f), V(0.72f, 0.5f, 0.72f), By(level, 6, 3, 3), level == Level.Whole, new Color(0.85f, 0.95f, 0.8f));
            for (int i = 0; i < By(level, 7, 3, 2); i++) b.Fan(tip + PlantBrush.Way(i * 2.4f, 0.7f) * 0.2f + V(0f, 0.25f, 0f), PlantBrush.Way(i * 2.4f, 0.9f), 0.1f, 5, GingerThroat, shape == 0 ? GingerWhite : new Color(0.8f, 0.35f, 0.4f), 0.35f);
        }
        return b.Done(0.2f);
    }
}
