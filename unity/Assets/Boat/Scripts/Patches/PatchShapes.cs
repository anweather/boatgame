using UnityEngine;

// The shapes a thing's skins of patches are cut in (D38, X12), for BoatPatches and BuildingPatches: a flat skin over a floor's outline, a strip, a round mast's skin, a sail (square or narrowing to its head), each patch at its place in the thing's frame and its column and row on its part; the patch's size a material's (SizeOf: 25 cm on wood, 50 on a sail, the user's answer). Plain C#, built in the core.
public static class PatchShapes
{
    public const float WoodPatch = 0.25f, ClothPatch = 0.5f, Touch = 0.45f, SmallMast = 0.14f;

    public static float SizeOf(PatchMaterial m) => m == PatchMaterial.Canvas ? ClothPatch : WoodPatch;

    public static int Fit(float length, float size) => Mathf.Max(1, Mathf.CeilToInt(length / size - 1e-3f));

    public static Patches.Skin Flat(Patches set, string name, PatchMaterial m, float y, float aft, float fore, float most, System.Func<float, float, bool> holds, Vector3 at = default)
    {
        float size = SizeOf(m);
        int cols = Fit(most * 2f, size), rows = Fit(fore - aft, size);
        return set.AddSkin(name, m, cols, rows, size, (int c, int r, out Vector3 p) =>
        {
            float x = -most + (c + 0.5f) * most * 2f / cols, z = aft + (r + 0.5f) * (fore - aft) / rows;
            p = at + new Vector3(x, y, z);
            return holds(x, z);
        });
    }

    public static Patches.Skin Mast(Patches set, string name, Vector3 foot, float high, float diameter)
    {
        var m = PatchMaterial.MastTimber;
        float size = SizeOf(m), r = diameter * 0.5f;
        int cols = diameter < SmallMast ? 1 : Mathf.Max(3, Mathf.RoundToInt(Mathf.PI * diameter / size)), rows = Fit(high, size);
        return set.AddSkin(name, m, cols, rows, size, (int c, int row, out Vector3 p) =>
        {
            float a = c * 2f * Mathf.PI / cols, y = (row + 0.5f) * high / rows;
            p = foot + (cols == 1 ? Vector3.zero : new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r)) + Vector3.up * y;
            return true;
        }, wraps: cols > 2);
    }

    public static Patches.Skin Sail(Patches set, string name, Vector3 bottomMiddle, Vector3 across, float high, float footWide, float headWide)
    {
        var m = PatchMaterial.Canvas;
        float size = SizeOf(m), most = Mathf.Max(footWide, headWide);
        int cols = Fit(most, size), rows = Fit(high, size);
        return set.AddSkin(name, m, cols, rows, size, (int c, int r, out Vector3 p) =>
        {
            float y = (r + 0.5f) * high / rows, x = -most * 0.5f + (c + 0.5f) * most / cols;
            float wide = Mathf.Lerp(footWide, headWide, y / high);
            p = bottomMiddle + across * x + Vector3.up * y;
            return Mathf.Abs(x) <= wide * 0.5f + 1e-3f;
        });
    }

    public static Patches.Skin Strip(Patches set, string name, PatchMaterial m, Vector3 from, Vector3 to)
    {
        float size = SizeOf(m), length = (to - from).magnitude;
        int rows = Fit(length, size);
        return set.AddSkin(name, m, 1, rows, size, (int c, int r, out Vector3 p) =>
        {
            p = Vector3.Lerp(from, to, (r + 0.5f) / rows);
            return true;
        });
    }
}
