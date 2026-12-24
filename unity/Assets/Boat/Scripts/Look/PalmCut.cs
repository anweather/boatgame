using UnityEngine;
using static IslandPlantPalette;

// A coconut palm with its fronds cut from the leaves' sheet (#1709, -cut-leaves), the same palm for the same number as PalmShape's: its trunk leaning on the same spine, ringed by the scars of the fronds it dropped; a fuller crown, the young fronds standing, each older one lying farther out and lower, the oldest hanging gold and brown against the trunk, each a feather bent on its rib with its combs hanging; and green and brown nuts under them. Each frond says which way it grew, so the wind sweeps it round the crown (CUT_PALM in CutLeaf.shader) and the fronds move one after another round it.
public static class PalmCut
{
    public static int Fronds(int seed) => FrondPlan.Count(seed) + 6;

    public static int Hanging(int seed) => 2 + FrondPlan.DeadCount(seed);

    public static Vector4 Crown(int seed, float height)
    {
        var top = PalmPlan.Spine(seed, height, 1f);
        return new Vector4(top.x, top.y, top.z, 0f);
    }

    public static ForestShapes.Shape Make(int seed, float height, IslandPlantShapes.Level detail) => PlantBrush.Drawn(detail == IslandPlantShapes.Level.Whole, () =>
    {
        var s = new ForestShapes.Shape { cutSheet = CutLeaves.SheetOf(LeafSpray.PalmFrond) };
        Trunk(s, seed, height, detail);
        Nuts(s, seed, height, detail);
        while (s.cut.Count < s.verts.Count) s.cut.Add(default);
        while (s.grew.Count < s.verts.Count) s.grew.Add(0f);
        Crowned(s, seed, height, detail);
        s.CutLast();
        return s;
    });

    static void Trunk(ForestShapes.Shape s, int seed, float height, IslandPlantShapes.Level detail)
    {
        int rings = detail == IslandPlantShapes.Level.Whole ? Mathf.RoundToInt(height / 0.36f) : detail == IslandPlantShapes.Level.Low ? 5 : 2, sides = detail == IslandPlantShapes.Level.Whole ? 8 : detail == IslandPlantShapes.Level.Low ? 5 : 3, each = detail == IslandPlantShapes.Level.Whole ? 2 : 1;
        var lean = PalmPlan.LeanWay(seed);
        int last = -1;
        for (int i = 0; i <= rings; i++)
            for (int half = 0; half < (i == rings ? 1 : each); half++)
            {
                float own = Seeded.Short(seed + 71, i), t = Mathf.Min(1f, (i + 0.22f * half + (each > 1 && i > 0 && i < rings ? 0.75f * (own - 0.5f) : 0f)) / rings);
                var at = PalmPlan.Spine(seed, height, t) + (i == 0 && half == 0 ? Vector3.down * 0.25f : Vector3.zero);
                var along = (PalmPlan.Spine(seed, height, Mathf.Min(t + 0.02f, 1f)) - PalmPlan.Spine(seed, height, Mathf.Max(t - 0.02f, 0f))).normalized;
                var side = Vector3.Cross(along, Vector3.Cross(lean, Vector3.up)).normalized;
                var other = Vector3.Cross(along, side);
                float swell = each == 1 ? 1f : half == 0 ? 0.985f - 0.03f * own : 1.015f + 0.025f * own, radius = (Mathf.Lerp(0.17f, 0.095f, t) * (height / 7f + 0.4f) + 0.16f * Mathf.Exp(-t * 13f) + 0.05f * Mathf.Clamp01((t - 0.94f) * 16f)) * swell;
                var colour = Color.Lerp(each == 1 ? Color.Lerp(PalmScar, PalmPale, 0.75f) : half == 0 ? Color.Lerp(PalmScar, PalmPale, 0.55f * own) : PalmPale, PalmScar, 0.35f * Seeded.Short(seed + 79, i)) * Mathf.Lerp(0.62f, 1f, PalmPlan.TrunkShade(t * height));
                int first = s.verts.Count;
                for (int j = 0; j < sides; j++)
                {
                    float a = j * 2f * Mathf.PI / sides;
                    var n = side * Mathf.Cos(a) + other * Mathf.Sin(a);
                    s.verts.Add(at + n * radius + along * (each == 1 ? 0f : 0.05f * own * Mathf.Sin(a + 6f * own)));
                    s.normals.Add((n + along * (half == 0 ? -0.18f : 0.16f)).normalized);
                    s.colors.Add(colour * (0.88f + 0.24f * Seeded.Short(seed + 83, i * 16 + j)));
                    s.sway.Add(SwayPlan.Vertex(t * height, height, 0f, 0f, 0f));
                }
                if (last >= 0)
                    for (int j = 0; j < sides; j++)
                    {
                        int a = last + j, b = last + (j + 1) % sides, c = first + j, d = first + (j + 1) % sides;
                        s.tris.AddRange(new[] { a, c, b, b, c, d });
                    }
                last = first;
            }
    }

    static void Nuts(ForestShapes.Shape s, int seed, float height, IslandPlantShapes.Level detail)
    {
        if (detail == IslandPlantShapes.Level.Far) return;
        var b = new PlantBrush(seed + 97);
        int nuts = detail == IslandPlantShapes.Level.Whole ? 5 + (int)(5f * Seeded.Short(seed + 91, 1)) : 3;
        var top = PalmPlan.Spine(seed, height, 1f);
        float big = (detail == IslandPlantShapes.Level.Whole ? 0.125f : 0.17f) * (height / 9f + 0.3f);
        for (int k = 0; k < nuts; k++)
        {
            float a = k * 2.39996f + seed, low = 0.16f + 0.24f * Seeded.Short(seed + 93, k);
            var at = top + new Vector3(Mathf.Sin(a) * (0.2f + 0.3f * low), -low, Mathf.Cos(a) * (0.2f + 0.3f * low));
            var c = k % 3 == 2 ? CocoBrown : CocoGreen;
            b.Lump(at, new Vector3(big, big * 1.2f, big), detail == IslandPlantShapes.Level.Whole ? 6 : 4, detail == IslandPlantShapes.Level.Whole ? 4 : 2, c * 0.5f, c, 0f);
        }
        int first = s.verts.Count;
        s.verts.AddRange(b.shape.verts);
        s.normals.AddRange(b.shape.normals);
        s.colors.AddRange(b.shape.colors);
        foreach (int t in b.shape.tris) s.tris.Add(first + t);
        while (s.sway.Count < s.verts.Count) s.sway.Add(SwayPlan.Vertex(height, height, 0f, 0f, 0f));
    }

    static void Crowned(ForestShapes.Shape s, int seed, float height, IslandPlantShapes.Level detail)
    {
        bool whole = detail == IslandPlantShapes.Level.Whole, far = detail == IslandPlantShapes.Level.Far;
        int all = Fronds(seed), hanging = Hanging(seed), standing = all - hanging, parts = whole ? 6 : far ? 2 : 3;
        var top = PalmPlan.Spine(seed, height, 1f);
        var p = new CutPieces();
        float turned = Seeded.Unit(seed, 171) * 6.2831853f;
        for (int f = 0; f < all; f++)
        {
            if (far && f % 3 == 1) continue;
            float U(int k) => Seeded.Unit(seed, 200 + f * 16 + k);
            bool dead = f >= standing;
            float t = dead ? 1f : (f + 0.5f) / standing, way = Mathf.Repeat(turned + f * 2.39996f + (U(0) - 0.5f) * 0.4f, 6.2831853f);
            float rise = dead ? Mathf.Lerp(-1.25f, -0.75f, U(1)) : Mathf.Lerp(1.3f, -0.32f, Mathf.Pow(t, 0.85f)) + (U(1) - 0.5f) * 0.22f;
            float length = (height * Mathf.Lerp(0.38f, 0.47f, U(2)) + 0.8f) * (dead ? 0.82f : Mathf.Lerp(0.78f, 1.06f, Mathf.Min(1f, 2.5f * t)));
            float droop = dead ? 0.7f : Mathf.Lerp(0.85f, 1.75f, t) * Mathf.Lerp(0.85f, 1.15f, U(3));
            bool old = !dead && t > 0.62f, gold = dead && f == standing;
            var spray = dead ? LeafSpray.PalmOld : LeafSpray.PalmFrond;
            bool right = gold || old && U(4) < 0.7f;
            float from = right ? 0.515f : 0.015f, to = from + 0.47f;
            if (U(5) < 0.5f) (from, to) = (to, from);
            var out_ = new Vector3(Mathf.Cos(way) * Mathf.Cos(rise), Mathf.Sin(rise), Mathf.Sin(way) * Mathf.Cos(rise));
            p.Feather(spray, from, to, top + out_ * 0.05f, out_, length, length * (far ? 0.52f : 0.46f), droop, parts, dead ? -0.3f : 0.3f, dead ? 1.15f : Mathf.Lerp(0.35f, 0.95f, t), (U(6) - 0.5f) * (dead ? 1.4f : 1.1f), dead ? 0.55f : Mathf.Lerp(1f, 0.72f, t), 0.8f);
            float tone = Mathf.Lerp(0.86f, 1.16f, U(7)) * (far ? 0.74f : whole ? 1f : 0.88f), phase = Mathf.Repeat(way + 0.5f * U(8), 6.2831853f);
            int first = s.verts.Count;
            for (int i = 0; i < p.at.Count; i++)
            {
                s.verts.Add(p.at[i]);
                s.normals.Add(p.normals[i]);
                s.colors.Add(new Color(tone, tone, tone, 0f));
                s.cut.Add(p.cut[i]);
                s.grew.Add(way);
                s.sway.Add(SwayPlan.Vertex(height, height, (p.at[i] - top).magnitude / length, phase, length));
            }
            foreach (int k in p.triangles) s.tris.Add(first + k);
            p.Clear();
        }
    }
}
