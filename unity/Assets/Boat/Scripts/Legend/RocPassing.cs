using UnityEngine;

// One passing of the giant bird's shadow (K43): the moments of it on the world's clock (its birds silent, flat, the shadow at the first of the land, over the top, off the last of it, the birds up again), and where the shadow lies at any of them. The bird is never anywhere: only its shadow is, laid along the sun's rays, so a point on a hill is dark when the ray through it meets the outline. The wings beat once, slowly, over the top (Lift: how high their tips stand, in half spans): a lifted tip's shadow slides down the sun's rays and the span draws in. Rush is the air it pushes along the ground. Places are round the island's middle.
public sealed class RocPassing
{
    public const float SunHalfBreadth = GreatShadowNumbers.SunHalfBreadth;

    public long slot;
    public double begins, silent, flat, reaches, over, leaves, rises, ends;
    public Vector2 way, overAt;
    public float speed, span, birdHigh, showsOver;
    public float beatTakes, beatLift, rushWide = 70f, rushAhead = 26f, rushBehind = 95f;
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
        return strength <= 0f ? 0f : strength * Dark(AtSea(p, Mathf.Max(0f, height), sun(world)) - CentreAtSea(world), height, sun(world), Lift(world));
    }

    public float Lift(double world)
    {
        if (beatTakes <= 0f) return 0f;
        float s = (float)((world - over) / beatTakes) + 0.5f;
        return s <= 0f || s >= 1f ? 0f : beatLift * Mathf.Sin(s * 2f * Mathf.PI) * Mathf.Sin(s * Mathf.PI);
    }

    public GreatShadowNumbers Numbers(double world, Vector2 centre)
    {
        float lift = Lift(world);
        return new GreatShadowNumbers(centre + CentreAtSea(world), span * 0.5f, Strength(world), way, sun(world), birdHigh, lift, Narrowed(lift));
    }

    public static float Narrowed(float lift) => 1f / Mathf.Sqrt(1f + 1.3f * lift * lift);

    public float Rush(Vector2 offOnGround)
    {
        float along = Vector2.Dot(offOnGround, way), across = Mathf.Abs(offOnGround.x * way.y - offOnGround.y * way.x);
        return Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(rushAhead, 0f, along)) * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-rushBehind, -rushBehind * 0.2f, along)) * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(rushWide, rushWide * 0.4f, across));
    }

    public float Dark(Vector2 off, float height, float sunUp) => Dark(off, height, new Vector3(0f, sunUp, 0f), 0f);

    public float Dark(Vector2 off, float height, Vector3 sun, float lift)
    {
        float sunUp = sun.y;
        float half = span * 0.5f, soft = SunHalfBreadth * Mathf.Max(birdHigh - height, 1f) / Mathf.Max(sunUp, 0.05f);
        var slope = new Vector2(sun.x, sun.z) / Mathf.Max(sunUp, 0.05f);
        float reach = half * (RocOutline.Reach + Mathf.Abs(lift) * slope.magnitude) + soft;
        if (off.sqrMagnitude > reach * reach) return 0f;
        var q = OnTheBird(off) / half;
        if (lift != 0f)
        {
            q += OnTheBird(slope) * (lift * q.x * q.x);
            q.x /= Narrowed(lift);
        }
        float inside = RocSquare.Inside(q) * half;
        return Mathf.SmoothStep(0f, 1f, 0.5f + 0.5f * inside / soft);
    }

    Vector2 OnTheBird(Vector2 v) => new(v.x * way.y - v.y * way.x, v.x * way.x + v.y * way.y);
}
