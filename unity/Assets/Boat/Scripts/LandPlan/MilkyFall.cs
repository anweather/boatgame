// Where the sea is milky before a fresh fall of chalk (#1660): its middle a little out from the scar's foot, how far it reaches and how thick it is, for the one such scar nearest the eye; thickness nought when none is near. Sea/Shaders/SeaChalkMilk.hlsl paints it.
using UnityEngine;

public static class MilkyFall
{
    public const float Out = 7f, Least = 16f, ByWidth = 1.25f, Thick = 0.85f, SeenFrom = 1500f, Fades = 300f, FootMost = 3f;

    public static Vector4 Of(FreshScar scar, Vector3 island, Vector3 eye)
    {
        if (!scar.Smooth || scar.foot.y > FootMost) return default;
        var at = island + scar.foot + scar.outward * Out;
        float dx = at.x - eye.x, dz = at.z - eye.z, off = Mathf.Sqrt(dx * dx + dz * dz);
        return new Vector4(at.x, at.z, Least + ByWidth * scar.wide, Thick * Mathf.Clamp01((SeenFrom - off) / Fades));
    }

    public static Vector4 Nearer(Vector4 a, Vector4 b, Vector3 eye)
    {
        if (a.w <= 0f || b.w <= 0f) return a.w > 0f ? a : b;
        float Off(Vector4 m) => (m.x - eye.x) * (m.x - eye.x) + (m.y - eye.z) * (m.y - eye.z);
        return Off(b) < Off(a) ? b : a;
    }
}
