using UnityEngine;

// The high veil's ring, sun dogs and overhead arc as they would be (experiments #1289, #1290): the trial beside SkySum.VeilToday, the same sums as halo-trial.hlsl; the angles are ice's (a 60 degree prism for the ring and the dogs, a 90 degree one for the arc), red bent least so it lies toward the sun.
public static class HaloTrial
{
    public const float InsideDims = 0.25f, RingBright = 0.28f, DogBright = 0.8f, ArcBright = 0.3f, ByMoon = 5f, DogsGoneAbove = 40f, ArcHighest = 32f;
    public static readonly Vector3 Ice = new(1.307f, 1.311f, 1.317f), Edges = new(21.75f, 22.1f, 22.45f);

    static float Step(float a, float b, float v)
    {
        float t = Mathf.Clamp01((v - a) / (b - a));
        return t * t * (3f - 2f * t);
    }

    static Vector3 Lerp(Vector3 a, Vector3 b, float t) => a + (b - a) * t;

    public static float RingOf(float angle, float edge)
    {
        float past = Mathf.Max(angle - edge, 0f);
        return Step(edge - 0.9f, edge + 0.5f, angle) * (0.8f * Mathf.Exp(-past / 1.6f) + 0.2f * Mathf.Exp(-past / 6f));
    }

    public static Vector3 Ring(float angle) => new(RingOf(angle, Edges.x), RingOf(angle, Edges.y), RingOf(angle, Edges.z));

    public static float Inside(float angle) => (1f - Step(20.8f, 22.6f, angle)) * Step(5f, 14f, angle);

    public static float DogAway(float sunUp, float index)
    {
        float h = sunUp * Mathf.Deg2Rad, c = Mathf.Cos(h), bent = Mathf.Sqrt(index * index - Mathf.Sin(h) * Mathf.Sin(h)) / c * 0.5f;
        return bent >= 1f ? float.NaN : 2f * Mathf.Asin(bent) * Mathf.Rad2Deg - 60f;
    }

    public static float ArcUp(float sunUp, float index)
    {
        float c = Mathf.Cos(sunUp * Mathf.Deg2Rad), v = Mathf.Sqrt(Mathf.Max(index * index - c * c, 0f));
        return v > 1f ? float.NaN : Mathf.Asin(v) * Mathf.Rad2Deg;
    }

    public static Vector3 Dogs(Vector3 d, Vector3 light)
    {
        float up = Mathf.Asin(Mathf.Clamp(light.y, -1f, 1f)) * Mathf.Rad2Deg, shown = 1f - Step(DogsGoneAbove - 15f, DogsGoneAbove, up);
        if (shown <= 0f || up < -1f) return Vector3.zero;
        float at = Mathf.Asin(Mathf.Clamp(d.y, -1f, 1f)) * Mathf.Rad2Deg;
        var a = new Vector3(d.x, 0f, d.z).normalized;
        var b = new Vector3(light.x, 0f, light.z).normalized;
        float across = Mathf.Acos(Mathf.Clamp(Vector3.Dot(a, b), -1f, 1f)) * Mathf.Rad2Deg, tall = (at - up) / 1.9f;
        float level = Mathf.Exp(-tall * tall);
        return new Vector3(Dog(across, DogAway(up, Ice.x)), Dog(across, DogAway(up, Ice.y)), Dog(across, DogAway(up, Ice.z))) * (level * shown);
    }

    static float Dog(float across, float edge)
    {
        float past = Mathf.Max(across - edge, 0f);
        return Step(edge - 1.1f, edge + 0.9f, across) * (0.8f * Mathf.Exp(-past / 1.8f) + 0.2f * Mathf.Exp(-past / 5f));
    }

    public static Vector3 Arc(Vector3 d, Vector3 light)
    {
        float up = Mathf.Asin(Mathf.Clamp(light.y, -1f, 1f)) * Mathf.Rad2Deg, shown = Step(3f, 8f, up) * (1f - Step(ArcHighest - 5f, ArcHighest, up));
        if (shown <= 0f) return Vector3.zero;
        float at = Mathf.Asin(Mathf.Clamp(d.y, -1f, 1f)) * Mathf.Rad2Deg;
        var a = new Vector3(d.x, 0f, d.z).normalized;
        var b = new Vector3(light.x, 0f, light.z).normalized;
        float round = Step(0.35f, 0.8f, Vector3.Dot(a, b));
        return new Vector3(Band(at, ArcUp(up, Ice.x) - 0.3f), Band(at, ArcUp(up, Ice.y)), Band(at, ArcUp(up, Ice.z) + 0.3f)) * (round * shown);
    }

    static float Band(float at, float middle)
    {
        float off = (at - middle) / 0.55f;
        return Mathf.Exp(-off * off);
    }

    static Vector3 Veil(SkyLit s, Vector3 d, Vector3 sky, float high, float mid, bool dogs, bool arc)
    {
        if (d.y < 0.005f) return sky;
        float fade = Step(0f, 0.03f, d.y);
        if (high > 0.01f)
        {
            float angle = Vector3.Angle(d, s.light), open = high * (1f - mid);
            var white = SkySum.White(s, d);
            var lit = SkySum.SunAt(s, 9000f);
            sky = Lerp(sky, white * (1f - InsideDims * Inside(angle) * open), Mathf.Clamp01(high * 0.85f * 0.5f) * fade);
            var ice = Ring(angle) * RingBright;
            if (dogs) ice += Dogs(d, s.light) * DogBright;
            if (arc) ice += Arc(d, s.light) * ArcBright;
            sky += SkyLit.Times(lit, ice) * (open * fade * Mathf.Lerp(ByMoon, 1f, s.sunDisc));
        }
        return SkySum.GreyVeil(s, d, sky, mid);
    }

    public static Vector3 RingOnly(SkyLit s, Vector3 d, Vector3 sky, float high, float mid) => Veil(s, d, sky, high, mid, false, false);

    public static Vector3 WithDogs(SkyLit s, Vector3 d, Vector3 sky, float high, float mid) => Veil(s, d, sky, high, mid, true, false);

    public static Vector3 WithArc(SkyLit s, Vector3 d, Vector3 sky, float high, float mid) => Veil(s, d, sky, high, mid, true, true);
}
