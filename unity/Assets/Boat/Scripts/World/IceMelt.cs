using UnityEngine;

// The melt rule (W10, D57; docs/design/studies/temperature-and-ice.md, section 4 and its appendix): how fast each open face of a body of ice wears back, in metres a game day (the game's day, as fish spoil), from what touches it: the air's warmth above freezing in a breeze, the sea's fifteen times as strongly where the ice is in it, and the sun's share under a clear sky while the air is above freezing; packing divides it (a cover 3, below deck 4, straw 15, sawdust 40). Nothing melts below freezing; nothing is rolled (D2). The body it wears is an IceBody.
public static class IceMelt
{
    public enum Packing { Bare, Covered, BelowDeck, Straw, Sawdust }

    public const float Density = 917f, LatentHeat = 334000f;
    public const float AirWatts = 20f, SeaWatts = 300f, SunWatts = 100f;
    public const double RealDaySeconds = 86400.0;
    public const float MetresPerWatt = (float)(RealDaySeconds / ((double)Density * LatentHeat));

    static readonly float[] Slowing = { 1f, 3f, 4f, 15f, 40f };

    public static float SlowedBy(Packing packing) => Slowing[(int)packing];

    public static float Sun(float y, float cloud = 0f, bool shaded = false, float declination = 0f) =>
        shaded ? 0f : SunWatts * Mathf.Sin(Warmth.SunAtNoon(y, declination) * Mathf.Deg2Rad) * (1f - Mathf.Clamp01(cloud));

    public static float Watts(float air, float sea, bool inWater, float sun) =>
        inWater ? SeaWatts * Mathf.Max(0f, sea) : air > 0f ? AirWatts * air + Mathf.Max(0f, sun) : 0f;

    public static float FaceWear(float air, float sea, bool inWater, float sun, Packing packing) =>
        MetresPerWatt * Watts(air, sea, inWater, sun) / SlowedBy(packing);

    public static float FaceWearAt(Vector2 place, float homeHour, bool inWater, Packing packing, Warmth.Ground ground = Warmth.Ground.Sea,
        float cloud = 0f, bool shaded = false, float height = 0f, float declination = 0f)
    {
        var warmth = Warmth.At(place, homeHour, ground, cloud, height, declination);
        return FaceWear(warmth.Air, warmth.Sea, inWater, Sun(place.y, cloud, shaded, declination), packing);
    }

    public static float FaceWearAt(IceBody body, Vector2 place, float homeHour, Warmth.Ground ground = Warmth.Ground.Sea,
        float cloud = 0f, bool shaded = false, float height = 0f, float declination = 0f) =>
        FaceWearAt(place, homeHour, body.Afloat, body.Packing, ground, cloud, shaded, height, declination);

    public static IceBody Step(IceBody body, Vector2 place, float homeHour, double gameDays, Warmth.Ground ground = Warmth.Ground.Sea,
        float cloud = 0f, bool shaded = false, float height = 0f, float declination = 0f) =>
        body.After(FaceWearAt(body, place, homeHour, ground, cloud, shaded, height, declination), gameDays);
}
