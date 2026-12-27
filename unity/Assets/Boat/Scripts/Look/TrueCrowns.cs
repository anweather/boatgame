using UnityEngine;

// The forest's trees past the line where they are drawn whole (TreeLevels.ForestWholeTo), with -true-size (#1745): a crown of many small lumps with gaps and an uneven edge where four great heaps read as a bush, so that a wood on a cliff tells how high the cliff is. Each lump is eight faces and none is larger than the heaps of the tree near by (LumpMost), and all together cover about as much sky as it does, where the plain one covered a third more; the trunk has three sides, and the whole tree no more triangles than the plain one it takes the place of. Snag: a dead tree, a bare trunk with a few broken limbs, one in eighteen of the tall ones (TrueSize.Dead).
public static partial class ForestShapes
{
    public const float LumpLeast = 2.1f, LumpMost = 3.5f;

    public static Shape FineCrown(ForestTrees.Kind kind) => kind switch
    {
        ForestTrees.Kind.Timber => Fine(23, TimberHeight, TimberGirth, CrownFrom, 16, 7.4f, 1.08f, Bark, Leaves, LeavesLit),
        ForestTrees.Kind.Resin => Fine(39, ResinHeight, ResinGirth, ResinCrownFrom, 16, 7.6f, 0.92f, ResinBark, Leaves, LeavesLit),
        ForestTrees.Kind.Pine => Fine(53, PineHeight, PineGirth, PineCrownFrom, 11, 4.1f, 0.98f, PineBark, PineNeedles, PineNeedlesLit),
        ForestTrees.Kind.Aspen => Fine(73, AspenHeight, AspenGirth, AspenCrownFrom, 10, 2.6f, 0.48f, AspenBark, AspenLeaves, AspenLeavesLit),
        _ => null,
    };

    static Shape Fine(int seed, float height, float girth, float from, int lumps, float reach, float size, Color bark, Color dark, Color lit)
    {
        var s = new Shape();
        float low = height * from, r = girth / (2f * Mathf.PI);
        Trunk(s, 3, new[] { 0f, low + (height - low) * 0.5f }, y => r * (1f - 0.5f * y / height), y => Vector2.zero, (y, a) => Color.Lerp(BarkFoot, bark, Mathf.Clamp01(y / 4f)), seed);
        int leaves = s.verts.Count;
        for (int k = 0; k < lumps; k++)
        {
            float own = Seeded.Short(seed + 1, k), share = (k + 0.5f) / lumps, outward = reach * Mathf.Sqrt(share) * Mathf.Lerp(0.8f, 1.12f, own), a = k * 2.39996f + own;
            float wide = Mathf.Lerp(LumpLeast, LumpMost, Seeded.Short(seed + 2, k)) * size, dome = Mathf.Sqrt(Mathf.Max(0f, 1f - share * 0.92f));
            float y = Mathf.Lerp(low + wide, height - wide * 0.7f, Mathf.Clamp01(dome - 0.55f * Seeded.Short(seed + 3, k) * (k == 0 ? 0f : 1f)));
            Tuft(s, new Vector3(Mathf.Cos(a) * outward, y, Mathf.Sin(a) * outward), wide, seed * 17 + k, dark, lit, Mathf.Lerp(0.65f, 1.4f, Seeded.Short(seed + 4, k)));
        }
        Fit(s, height);
        Sways(s, leaves, height);
        return s;
    }

    static void Tuft(Shape s, Vector3 at, float r, int seed, Color dark, Color lit, float shade)
    {
        int first = s.verts.Count;
        float turn = Seeded.Short(seed, 0) * Mathf.PI;
        void Put(Vector3 way, float far, float light)
        {
            s.verts.Add(at + way * (r * far));
            s.normals.Add((way + new Vector3(0f, 0.3f, 0f)).normalized);
            s.colors.Add(Color.Lerp(dark, lit, light) * shade);
        }
        Put(Vector3.up, 0.72f, 1f);
        for (int k = 0; k < 4; k++)
        {
            float a = turn + k * Mathf.PI * 0.5f;
            Put(new Vector3(Mathf.Cos(a), Mathf.Lerp(-0.3f, 0.3f, Seeded.Short(seed + 1, k)), Mathf.Sin(a)), Mathf.Lerp(0.75f, 1.25f, Seeded.Short(seed + 2, k)), 0.45f);
        }
        Put(Vector3.down, 0.5f, 0f);
        for (int k = 0; k < 4; k++)
        {
            int a = first + 1 + k, b = first + 1 + (k + 1) % 4;
            s.tris.Add(first); s.tris.Add(b); s.tris.Add(a);
            s.tris.Add(first + 5); s.tris.Add(a); s.tris.Add(b);
        }
    }

    public static Shape Snag(bool whole)
    {
        var s = new Shape();
        float top = TimberHeight * 0.86f, r = TimberGirth / (2f * Mathf.PI);
        var rings = whole ? new[] { 0f, 0.8f, 6f, 14f, top } : new[] { 0f, top };
        Trunk(s, whole ? 9 : 3, rings, y => r * (1f - 0.8f * y / TimberHeight) * (y < 0.8f ? 1.5f - 0.6f * y : 1f), y => new Vector2(0.3f * Mathf.Sin(y * 0.21f), 0f), (y, a) => Color.Lerp(BarkFoot, Lichen, Mathf.Clamp01(y / 6f)), 29);
        for (int k = 0; k < (whole ? 7 : 4); k++)
        {
            float y = Mathf.Lerp(0.5f, 0.95f, (k + 0.5f) / 7f) * top, a = k * 2.39996f, far = Mathf.Lerp(1.6f, 4.2f, Seeded.Short(31, k));
            Limb(s, new Vector3(0f, y, 0f), new Vector3(Mathf.Cos(a) * far, y + far * 0.55f, Mathf.Sin(a) * far), 0.14f, Lichen);
        }
        for (int i = 0; i < s.verts.Count; i++) s.sway.Add(Vector4.zero);
        return s;
    }
}
