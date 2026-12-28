using UnityEngine;

// A storm as one sees it from over the clouds (brief 354; Shaders/StormAloft.hlsl, in the clouds' march only while the eye is over their base and a storm stands near: SkyParts.Aloft): the line of younger towers that rise behind it one after another and join it, and two that spring up ahead of it, each fixed by the storm and the shared clock (D2); how high it heaves the floor of cloud, highest in the arc that runs before it; and where in it a flash of lightning glows, stroke by stroke, low at first and then up through the tower.
public static class StormAloft
{
    public const int Flank = 6, Ahead = 2, Turrets = Flank + Ahead, Hearts = 3;
    public const float RisesIn = 900f, AheadRisesIn = 420f, FlankFrom = 3.3f, FlankTo = 1.02f, FlankTurned = 0.95f, FlankBends = 0.55f;
    public const float FlankLeastHigh = 0.05f, FlankMostHigh = 0.72f, FlankLeastWide = 0.13f, FlankMostWide = 0.42f;
    public const float AheadOut = 1.9f, AheadAside = 0.6f, AheadHigh = 0.32f, AheadWide = 0.2f;
    public const float ArcHigh = 620f, SkirtHigh = 380f, ArcAt = 1.75f, ArcWide = 0.3f, SkirtFrom = 0.9f, SkirtTo = 2.1f;
    public const float StrokeFades = 0.07f, HeartLow = 0.06f, HeartMiddle = 0.3f, HeartHigh = 0.62f;

    public static bool Seen(float eye, float cloudBase, int storms, float seaOfCloud) => storms > 0 && seaOfCloud > 0f && eye > cloudBase;

    public static int Stand(Vector4 storm, Vector4 life, Vector2 way, float slice, double clock, float cloudBase, float top, Vector4[] into)
    {
        for (int k = 0; k < Turrets; k++) into[k] = Vector4.zero;
        if (storm.w <= 0f || storm.z <= 0f) return 0;
        var middle = new Vector2(storm.x, storm.y);
        float tall = top - cloudBase, whole = storm.w * life.x;
        for (int k = 0; k < Flank; k++)
        {
            float age = Age(clock, RisesIn, slice + (float)k / Flank), turned = FlankTurned - FlankBends * age;
            float comes = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(age * 6f)), high = Mathf.Lerp(FlankLeastHigh, FlankMostHigh, Mathf.Pow(age, 1.3f)) * comes * whole;
            var at = middle + Turned(-way, turned) * (storm.z * Mathf.Lerp(FlankFrom, FlankTo, age));
            into[k] = new Vector4(at.x, at.y, storm.z * Mathf.Lerp(FlankLeastWide, FlankMostWide, age) * comes, cloudBase + tall * high);
        }
        for (int k = 0; k < Ahead; k++)
        {
            float age = Age(clock, AheadRisesIn, slice * 3f + (float)k / Ahead), swells = Mathf.Sin(Mathf.PI * age);
            var at = middle + Turned(way, k == 0 ? AheadAside : -AheadAside) * (storm.z * AheadOut);
            into[Flank + k] = new Vector4(at.x, at.y, storm.z * AheadWide * Mathf.Sqrt(swells), cloudBase + tall * AheadHigh * swells * whole);
        }
        return Turrets;
    }

    public static float Heaved(Vector2 from, float radius, Vector2 way, float whole)
    {
        float far = from.magnitude, off = far / radius, ahead = Vector2.Dot(from, way) / Mathf.Max(far, 1f), arc = (off - ArcAt) / ArcWide;
        return whole * (ArcHigh * Mathf.Exp(-arc * arc) * Smooth(-0.2f, 0.6f, ahead) + SkirtHigh * (1f - Smooth(SkirtFrom, SkirtTo, off)));
    }

    public const float VeilsClearFrom = 3.6f, VeilsClearTo = 4.6f;

    public static void ClearVeils(uint[] sheets, int texels, float x0, float z0, float texel, Vector4 storm)
    {
        if (storm.w <= 0f) return;
        float reach = storm.z * VeilsClearTo;
        for (int j = Mathf.Max(0, Mathf.FloorToInt((storm.y - reach - z0) / texel)); j < Mathf.Min(texels, Mathf.CeilToInt((storm.y + reach - z0) / texel)); j++)
            for (int i = Mathf.Max(0, Mathf.FloorToInt((storm.x - reach - x0) / texel)); i < Mathf.Min(texels, Mathf.CeilToInt((storm.x + reach - x0) / texel)); i++)
            {
                float off = new Vector2(x0 + (i + 0.5f) * texel - storm.x, z0 + (j + 0.5f) * texel - storm.y).magnitude / storm.z, kept = 1f - storm.w * (1f - Smooth(VeilsClearFrom, VeilsClearTo, off));
                uint s = sheets[j * texels + i];
                sheets[j * texels + i] = (s & 0xFFFF0000u) | (uint)Mathf.FloorToInt(((s >> 8) & 255u) * kept) << 8 | (uint)Mathf.FloorToInt((s & 255u) * kept);
            }
    }

    public static Vector4 Told(float whole) => new(ArcHigh * whole, SkirtHigh * whole, ArcAt, ArcWide);

    public static void Strike(Vector3 place, Vector2 middle, float top, float cloudBase, float h, float since, float strength, Vector4[] into)
    {
        float tall = top - cloudBase, turn = h * 6.2831853f;
        var low = new Vector2(place.x, place.z);
        var within = Vector2.Lerp(low, middle, 0.45f) + new Vector2(Mathf.Cos(turn), Mathf.Sin(turn)) * 700f;
        var above = Vector2.Lerp(low, middle, 0.8f) - new Vector2(Mathf.Cos(turn), Mathf.Sin(turn)) * 900f;
        into[0] = new Vector4(low.x, cloudBase + tall * HeartLow, low.y, strength * Stroke(since));
        into[1] = new Vector4(within.x, cloudBase + tall * (HeartMiddle + 0.08f * h), within.y, strength * Stroke(since - Second(h)));
        into[2] = new Vector4(above.x, cloudBase + tall * (HeartHigh - 0.1f * h), above.y, strength * 0.7f * Stroke(since - Third(h)));
    }

    public const float LitFor = 0.6f, SeenLeast = 0.02f;

    public static bool Lit(double now, double lastFlash) => now >= lastFlash && now - lastFlash < LitFor;

    public static float Shared(float flicker) => flicker > SeenLeast ? 1f / flicker : 0f;

    static float Second(float h) => 0.08f + 0.07f * h;

    static float Third(float h) => 0.2f + 0.12f * h;

    public static float Flicker(float since, float h)
    {
        if (since < 0f) return 0f;
        float second = Second(h), third = Third(h), f = Mathf.Exp(-since / 0.04f);
        if (since > second) f += 0.7f * Mathf.Exp(-(since - second) / 0.04f);
        if (since > third) f += 0.5f * Mathf.Exp(-(since - third) / 0.05f);
        return Mathf.Min(f, 1f);
    }

    public static float Stroke(float since) => since < 0f ? 0f : Mathf.Exp(-since / StrokeFades);

    public static float Slice(Vector4 storm) => Part(storm.z * 0.00731f);

    static float Age(double clock, float period, float from) => Part((float)(clock / period % 1.0) + from);

    static float Part(float v) => v - Mathf.Floor(v);

    static float Smooth(float from, float to, float v) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(from, to, v));

    static Vector2 Turned(Vector2 v, float by)
    {
        float c = Mathf.Cos(by), s = Mathf.Sin(by);
        return new Vector2(v.x * c - v.y * s, v.x * s + v.y * c);
    }
}
