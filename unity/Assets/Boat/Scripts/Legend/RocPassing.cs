using UnityEngine;

// One passing of the giant bird's shadow (K43): the moments of it on the world's clock (its birds silent, flat, the shadow at the first of the land, over the top, off the last of it, the birds up again), and where the shadow lies at any of them. The bird is never anywhere: only its shadow is, laid along the sun's rays, so a point on a hill is dark when the ray through it meets the outline. Places are round the island's middle.
public sealed class RocPassing
{
    public const float SunHalfBreadth = 0.00465f;

    public long slot;
    public double begins, silent, flat, reaches, over, leaves, rises, ends;
    public Vector2 way, overAt;
    public float speed, span, birdHigh, showsOver;
    public System.Func<double, Vector3> sun;

    public Vector2 CentreAtSea(double world) => overAt + way * (speed * (float)(world - over));

    public static Vector2 AtSea(Vector2 p, float height, Vector3 sun) => p - new Vector2(sun.x, sun.z) * (height / Mathf.Max(sun.y, 0.05f));

    public Vector2 CentreOnGround(double world, System.Func<Vector2, float> height)
    {
        var at = CentreAtSea(world);
        var s = sun(world);
        var p = at;
        for (int k = 0; k < 12; k++) p = Vector2.Lerp(p, at + new Vector2(s.x, s.z) * (Mathf.Max(0f, height(p)) / Mathf.Max(s.y, 0.05f)), 0.6f);
        return p;
    }

    public float Strength(double world) => world <= begins || world >= ends ? 0f : Mathf.SmoothStep(0f, 1f, (float)System.Math.Min(world - begins, ends - world) / showsOver);

    public float Shade(Vector2 p, float height, double world)
    {
        float strength = Strength(world);
        return strength <= 0f ? 0f : strength * Dark(AtSea(p, Mathf.Max(0f, height), sun(world)) - CentreAtSea(world), height, sun(world).y);
    }

    public float Dark(Vector2 off, float height, float sunUp)
    {
        float half = span * 0.5f, soft = SunHalfBreadth * Mathf.Max(birdHigh - height, 1f) / Mathf.Max(sunUp, 0.05f);
        if (off.sqrMagnitude > (half * RocOutline.Reach + soft) * (half * RocOutline.Reach + soft)) return 0f;
        float inside = RocOutline.Inside(new Vector2(off.x * way.y - off.y * way.x, off.x * way.x + off.y * way.y) / half) * half;
        return Mathf.SmoothStep(0f, 1f, 0.5f + 0.5f * inside / soft);
    }
}
