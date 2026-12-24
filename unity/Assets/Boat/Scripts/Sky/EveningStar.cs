using UnityEngine;

// The evening star (GLOSSARY, #1715, D15; with -many-stars), with no engine: one wandering light, brighter than any star and never flickering, that keeps near the sun as Venus does, by sums of the shared clock alone. It goes round once in Round days: out to Farthest degrees behind the sun, so that it stands in the west after sunset for some weeks, then between us and the sun, lost for a few days, then as far before it, in the east before dawn. The seed says where in its round a world begins, and always so that it is an evening star, high and pulling away from the sun, on a crew's first nights. It stands on the sun's own path (Sky.SunDirection at the hour less how far it is behind), a little north or south of it as it goes round.
public static class EveningStar
{
    public const float Round = 30f, Near = 0.723f, BeginsFrom = 0.23f, BeginsTo = 0.29f, OffPath = 3f;
    public const float Light = 36f, ShowsFrom = 0.01f, WholeFrom = -0.07f, LostWithin = 10f;
    const int Salt = 9001;

    public static readonly Vector3 Tint = new Vector3(1f, 0.97f, 0.86f);

    public static float Farthest => Mathf.Asin(Near) * Mathf.Rad2Deg;

    public static float Turn(int seed, double days)
    {
        double turn = days / Round + Mathf.Lerp(BeginsFrom, BeginsTo, Seeded.Stars(seed, Salt));
        return (float)(turn - System.Math.Floor(turn));
    }

    public static float BehindTheSun(int seed, double days)
    {
        float a = Turn(seed, days) * 2f * Mathf.PI;
        return Mathf.Atan2(Near * Mathf.Sin(a), 1f + Near * Mathf.Cos(a)) * Mathf.Rad2Deg;
    }

    public static Vector3 Direction(int seed, double days, float hour, float latitude) =>
        Sky.SunDirection(hour - BehindTheSun(seed, days) / NightStars.DegreesAnHour, latitude, OffPath * Mathf.Sin(Turn(seed, days) * 4f * Mathf.PI));

    public static float Shown(int seed, double days, float sunUp) =>
        Light * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(ShowsFrom, WholeFrom, sunUp)) * Mathf.InverseLerp(LostWithin * 0.5f, LostWithin, Mathf.Abs(BehindTheSun(seed, days)));
}
