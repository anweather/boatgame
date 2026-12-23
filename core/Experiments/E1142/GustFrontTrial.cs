using UnityEngine;

// The trial gust front of experiment #1142: a storm disc's cold wind running out ahead of its rain, a pure function of the disc, its way and the place. Its edge stands a set lead ahead of the rain on the side the storm drifts to and closes to the rain's own edge behind; inside it the wind blows out from the storm at the storm's own strength, and eases over the disc's trailing half.
public static class GustFrontTrial
{
    public const float RiseMetres = 100f, Eased = 0.5f, CarriedAlong = 0.6f;

    public struct Front
    {
        public Vector2 at, way;
        public float radius, lead, size, storm;
    }

    public struct Blow
    {
        public float share, toEdge;
        public Vector2 toward;
    }

    public static bool Of(in Storms.Disc disc, float lead, out Front front)
    {
        front = default;
        var drift = disc.to - disc.from;
        if (disc.storm <= 0f || drift.sqrMagnitude < 1f) return false;
        front = new Front { at = disc.at, way = drift.normalized, radius = Storms.Radius(disc.size), lead = lead, size = disc.size, storm = disc.storm };
        return true;
    }

    public static float Side(float cos) => S(-0.2f, 0.5f, cos);

    public static Blow At(in Front f, Vector2 p)
    {
        var off = p - f.at;
        float d = off.magnitude;
        var radial = d > 1f ? off / d : f.way;
        float edge = f.radius + f.lead * Side(Vector2.Dot(radial, f.way));
        float along = Vector2.Dot(off, f.way) / f.radius;
        var toward = radial * S(0f, 0.5f * f.radius, d) + f.way * CarriedAlong;
        return new Blow
        {
            toEdge = edge - d,
            share = S(0f, RiseMetres, edge - d) * Mathf.Lerp(Eased, 1f, S(-1f, 0.2f, along)) * f.storm,
            toward = toward.sqrMagnitude > 1e-4f ? toward.normalized : f.way,
        };
    }

    public static float Strength(float own, float size, float share) => Mathf.Lerp(own, Mathf.Max(own, WeatherHere.StormWind(size)), share);

    public static Vector2 Toward(Vector2 own, Vector2 blown, float share)
    {
        if (own.sqrMagnitude < 1e-6f) return blown;
        float turn = Vector2.SignedAngle(own, blown) * share * Mathf.Deg2Rad;
        var o = own.normalized;
        return new Vector2(o.x * Mathf.Cos(turn) - o.y * Mathf.Sin(turn), o.x * Mathf.Sin(turn) + o.y * Mathf.Cos(turn));
    }

    static float S(float a, float b, float x)
    {
        float t = Mathf.Clamp01((x - a) / (b - a));
        return t * t * (3f - 2f * t);
    }
}
