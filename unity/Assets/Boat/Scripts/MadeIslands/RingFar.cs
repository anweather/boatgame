using UnityEngine;

// The ring with one gap from far off (brief 440): a coarse skin of the rim's own solid (SolidFar), so that the teeth on the horizon are the ones that stand there near by. Under it the far ground is let down to the floors (Bare), for the cores the grid holds would hang out of so thin a rim.
public static class RingFar
{
    public const float Cell = 13f;

    public static FarRock Of(RingIsle isle) => SolidFar.Of(isle.Rock, isle.half, isle.peak, Cell, p => p.y > isle.Ground(new Vector2(p.x, p.z), false) - 8f, (at, faces) => Stone(isle, at, faces), p => Bare(isle, p));

    static float Bare(RingIsle isle, Vector2 p)
    {
        float r = p.magnitude, b = IslandShape.Bearing(p);
        return r > isle.EdgeAt(b) && r < isle.ShoreAt(b) + 10f ? isle.Ground(p, false) : float.MaxValue;
    }

    static Color Stone(RingIsle isle, Vector3 at, Vector3 faces)
    {
        var look = RingIslesHanded.LookOf(isle);
        var c = SolidFar.Three(look.old) * (0.6f + 0.5f * RingCliffs.Band(isle, at));
        if (faces.y > RingCliffs.SoilFacing) c = Vector3.Lerp(c, SolidFar.Three(look.turf), 0.75f);
        return new Color(c.x, c.y, c.z, 0f);
    }
}
