// What lies under a great fall's hard bed (646), the rest of GreatFall: the nook eaten deeper into the soft rock where somebody once had a fire, the ledge's broken brink, and the pool's water where it runs in under the bed and laps the rock there, which the ground seen from above does not know.
using UnityEngine;

public sealed partial class GreatFall
{
    public const float NookDeep = 1.6f, NookHalf = 2.1f, NookAcross = -0.7f;

    public float NookAt { get; private set; }

    public float Nook(float along) => NookDeep * RiverNoise.Ease(NookHalf + 1.1f, NookHalf, Mathf.Abs(along - NookAt));

    public float Foot(float along) => -0.9f * rim.Under(along) - Nook(along);

    void FindsTheNook()
    {
        for (float along = 0f; along < rim.Long; along += 0.25f)
            if (rim.Point(along).y < 4f && Mathf.Abs(rim.Point(along).x - NookAcross) < Mathf.Abs(rim.Point(NookAt).x - NookAcross)) NookAt = along;
    }

    public float Brink(float along) => rim.Wet(along) * (0.62f * RiverNoise.Hash(seed + 21, Mathf.FloorToInt(along / 1.7f + 0.3f * RiverNoise.Along(seed + 22, along)), 1) - 0.28f + 0.16f * RiverNoise.Along(seed + 23, along / 0.6f));

    public bool Laps(Vector2 p, out float along, out float beyond) => UnderTheBed(p, out along, out beyond) && beyond > LedgeEnds(along) - 0.6f && beyond < FloorTo(along) + 1.5f && rim.Wet(along) > 0.02f && Floor(along, beyond) < fall.foot + 2.2f;

    public bool LapsNear(Vector2 corner, float side)
    {
        var off = fall.at - corner - Vector2.one * (side * 0.5f);
        return Mathf.Max(Mathf.Abs(off.x), Mathf.Abs(off.y)) < side * 0.5f + 24f;
    }

    public RiverHere Beneath(Vector2 p, RiverLand land)
    {
        if (!Laps(p, out float along, out float beyond) || beyond >= 0f) return land.At(p);
        return new RiverHere { ground = Floor(along, beyond), level = fall.foot, near = true, bare = 1f, face = 1f, still = 1f, way = fall.way };
    }
}
