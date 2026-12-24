using UnityEngine;

// An island cut in two from far off (brief 421): a coarse skin of the same solid the near rock is skinned from (SolidFar), so that the outline, and the day through the cut, are the ones that stand there when the rock itself is shown. The rock holds the top in a broad band behind every wall, where the far ground's wide squares would hang out of it; there the far ground is let down (Bare).
public static class CutFar
{
    public const float Cell = 13f, Band = 70f;

    public static FarRock Of(CutIsle isle) => SolidFar.Of(p => isle.Rock(p, Band), isle.half, isle.peak, Cell, p => p.y > isle.Ground(new Vector2(p.x, p.z), Band - 20f) - 8f, (at, faces) => Stone(isle, at, faces), p => Bare(isle, p));

    static float Bare(CutIsle isle, Vector2 p)
    {
        float ground = isle.Ground(p, Band - 20f);
        return ground < isle.TopAt(p) - 3f ? ground : float.MaxValue;
    }

    static Color Stone(CutIsle isle, Vector3 at, Vector3 faces)
    {
        var look = CutIslesHanded.LookOf(isle);
        var c = Vector3.Lerp(SolidFar.Three(look.old) * (0.7f + 0.45f * CutCliffs.Band(isle, at)), SolidFar.Three(look.dark), 0.2f);
        if (faces.y > CutCliffs.SoilFacing) c = Vector3.Lerp(c, SolidFar.Three(look.turf), 0.7f);
        return new Color(c.x, c.y, c.z, 0f);
    }
}
