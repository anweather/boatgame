// Where an island's older rock is cracked aslant instead of upright (#1770): within a few rounds each piece of wall (BrokenCliffs, its cells of about 40 m) has its great cracks lean its own way and by its own angle, so that cracks run toward each other and meet, and no two edges beside each other stand plumb. The rock's paint is told of it too: a rock with this is painted by _ROCK_CALM.
using UnityEngine;

public sealed class RockAslant
{
    public const float Least = 0.22f, Most = 0.62f;

    public readonly Vector4[] rounds;

    public RockAslant(params Vector4[] rounds)
    {
        this.rounds = rounds;
    }

    public int SlantAt(float x, float z, float side, float share)
    {
        foreach (var r in rounds)
        {
            float u = (x - r.x) / r.z, v = (z - r.y) / r.w;
            if (u * u + v * v < 1f) return Mathf.FloorToInt((side < 0.5f ? -1f : 1f) * Mathf.Lerp(Least, Most, share) * 1024f);
        }
        return 0;
    }
}
