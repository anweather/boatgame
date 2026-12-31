using System;

// One firm thing on the castle island as feet and shoulders meet it (#1823): a box turned about the upright, from `low` to `high`; a stair or a ramp rises by `rise` along its own x, `high` being its lower end's top. Metres: x east, z north, `turn` in radians from east toward north.
public sealed class CastleSolid
{
    public float x, z, halfX, halfZ, cos = 1f, sin, low, high, rise;

    public bool Over(float px, float pz, float round, out float top)
    {
        float dx = px - x, dz = pz - z, u = dx * cos + dz * sin, v = dz * cos - dx * sin;
        top = high;
        if (Math.Abs(u) > halfX + round || Math.Abs(v) > halfZ + round) return false;
        if (rise != 0f) top = high + rise * Math.Max(0f, Math.Min(1f, (u + halfX) / (2f * halfX)));
        return true;
    }

    public float Reach => (float)Math.Sqrt(halfX * halfX + halfZ * halfZ);
}
