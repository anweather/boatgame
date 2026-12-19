using System.Collections.Generic;
using UnityEngine;

// The ship drawn (B261): her hull's half-widths for the sea's cut-out (HullHalves, Inside), which of her parts are wet (under her waterline and WetAbove), and the keys that lay her strakes, wales, ceiling and castle planks each in its own strip of the kit's painted planks; the triangles are the kit's (PartsMesh), handed her keys and her waterline by Build and Add. ShipLook makes the meshes; ShipMeshTests (core) prove it.
public static class ShipMesh
{
    public const int HullAlong = 256, HullUp = 64;
    public const float HullSeaMargin = 0.03f;

    public static float HullBottom(BoatDesign d) => -d.depth - d.keelDepth;

    public static float HullTop(BoatDesign d) => Mathf.Max(HullPlan.TopAt(d, -d.length * 0.5f), HullPlan.TopAt(d, d.length * 0.5f));

    public static float[] HullHalves(BoatDesign d, out float most)
    {
        var halves = new float[HullAlong * HullUp];
        most = 0f;
        float bottom = HullBottom(d), top = HullTop(d);
        bool planked = d.name == ShipPlan.Lines.name;
        var skins = new Vector2[HullAlong][];
        for (int i = 0; i < HullAlong && planked; i++) skins[i] = ShipParts.Skin((i + 0.5f) / HullAlong * d.length - d.length * 0.5f);
        for (int j = 0; j < HullUp; j++)
            for (int i = 0; i < HullAlong; i++)
            {
                float z = (i + 0.5f) / HullAlong * d.length - d.length * 0.5f, y = bottom + (j + 0.5f) / HullUp * (top - bottom);
                float half = y > HullPlan.TopAt(d, z) ? HullPlan.HalfWidth(d, z) : HullPlan.HalfWidthAt(d, z, y);
                float skin = ShipParts.SkinHalf(skins[i], Mathf.Min(y + 0.5f * (top - bottom) / HullUp, ShipParts.Sheer(z)));
                if (!float.IsNaN(skin)) half = Mathf.Min(half, skin + HullSeaMargin - ShipParts.StrakeThick * 0.5f);
                halves[j * HullAlong + i] = Mathf.Max(0f, half - HullSeaMargin);
                most = Mathf.Max(most, half);
            }
        for (int k = 0; k < halves.Length; k++) halves[k] = most > 0f ? halves[k] / most : 0f;
        return halves;
    }

    public static bool Inside(BoatDesign d, float[] halves, float most, Vector3 local)
    {
        float u = local.z / d.length + 0.5f, v = (local.y - HullBottom(d)) / (HullTop(d) - HullBottom(d));
        if (u <= 0f || u >= 1f || v <= 0f || v >= 1f) return false;
        int i = Mathf.Min(HullAlong - 1, (int)(u * HullAlong)), j = Mathf.Min(HullUp - 1, (int)(v * HullUp));
        return Mathf.Abs(local.x) < halves[j * HullAlong + i] * most;
    }

    public const float WetAbove = 0.3f;

    public static bool Wet(BuiltParts.Part p) => p.at.y < ShipPlan.Waterline + WetAbove;

    public static SortedDictionary<(KitLook look, bool wet), PartsMesh.Piece> Build(IEnumerable<BuiltParts.Part> parts) => PartsMesh.Build(parts, KeyOf, ShipPlan.Waterline + WetAbove);

    public static void Add(PartsMesh.Piece piece, BuiltParts.Part p) => PartsMesh.Add(piece, p, KeyOf);

    public static int KeyOf(BuiltParts.Part p)
    {
        int side = p.at.x < 0f ? 0 : 1;
        switch (p.kind)
        {
            case BuiltParts.Kind.Strake:
            case BuiltParts.Kind.Wale:
            {
                float bottom = HullPlan.BottomAt(ShipPlan.Lines, p.at.z), top = ShipParts.Sheer(p.at.z);
                int k = Mathf.Clamp(Mathf.FloorToInt((p.at.y - bottom) / Mathf.Max(top - bottom, 0.01f) * ShipParts.Strakes), 0, ShipParts.Strakes - 1);
                return k * 2 + side;
            }
            case BuiltParts.Kind.Ceiling:
                return 3000 + Mathf.FloorToInt((p.at.y - ShipPlan.LowerDeck) / ShipParts.CastlePlank) * 2 + side;
            case BuiltParts.Kind.CastleSide:
                return 100 + Mathf.FloorToInt((p.at.y - ShipParts.Sheer(p.at.z)) / ShipParts.CastlePlank) * 2 + side;
            default:
                return PartsMesh.KeyOf(p);
        }
    }
}
