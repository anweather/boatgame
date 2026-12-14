using System;
using UnityEngine;

// The world's warmth (W09, D57; docs/design/studies/temperature-and-ice.md, section 3): the air's and the sea's temperature in degrees at a place and a moment, a pure sum of the place, home's hour and the weather that every module reads, the same on every peer and nothing stored or rolled (D2). Latitude by distance south of the ice wall reads the study's table (straight lines between its rows, home's row at home's own place); the local hour is home's hour plus an hour for every 10 km east; the day's swing is lowest at 5 h and highest at 14 h, wider on an island and wider still on the sand, halved under cloud; the air falls 0.65 degrees a 100 m up; the sea keeps its row's temperature through the day and the weather, never under salt water's freezing. Home's hour as a module that does not use the sky may ask it (HomeHour): the game hands it in (HomeHourNow), noon until it does.
public static class Warmth
{
    public enum Ground { Sea, Island, Sand }

    public readonly struct Reading
    {
        public readonly float Air, Sea;

        public Reading(float air, float sea)
        {
            Air = air;
            Sea = sea;
        }
    }

    public const float WallBack = 900f, CoastFromWall = 120f, HoursADay = 24f;
    public const float Coldest = 5f, Warmest = 14f, FallPerMetre = 0.0065f, SeaFreezes = -1.8f, CloudKeeps = 0.5f;
    public const float WallLatitude = 60f, HomeLatitude = 15f, CoastLatitude = 0f;
    public const float IslandSwing = 2f, SandSwing = 2.2f, SandCooler = 1f;

    public const float HourUnknown = 12f;

    public static Func<float> HomeHourNow { get; set; }

    public static float HomeHour => HomeHourNow?.Invoke() ?? HourUnknown;

    public static float WallLine => World.North - WallBack;

    public static float FromWall(float y) => (WallLine - y) / 1000f;

    public static readonly float HomeFromWall = FromWall(World.HomeCentre.y);

    static readonly float[] Rows = { 0f, 12f, 30f, HomeFromWall, 86f, CoastFromWall };
    static readonly float[] WarmestAir = { -4f, 3f, 15f, 29f, 34f, 36f };
    static readonly float[] ColdestAir = { -12f, -3f, 8f, 23f, 25f, 26f };
    static readonly float[] SeaByRow = { -1.5f, 0f, 10f, 26f, 28f, 29f };

    public static float HoursEast(float x) => HoursADay * World.Toward(World.HomeCentre.x, x) / World.Around;

    public static double DaysEast(float x) => System.Math.Round(HoursEast(x) * 3600.0) / (HoursADay * 3600.0);

    public static float LocalHour(float homeHour, float x) => Mathf.Repeat(homeHour + HoursEast(x), HoursADay);

    public static float Latitude(float y)
    {
        float d = FromWall(y);
        return d <= HomeFromWall
            ? Mathf.Lerp(WallLatitude, HomeLatitude, d / HomeFromWall)
            : Mathf.Lerp(HomeLatitude, CoastLatitude, (d - HomeFromWall) / (CoastFromWall - HomeFromWall));
    }

    public static float SunAtNoon(float y, float declination = 0f) => 90f - Mathf.Abs(Latitude(y) - declination);

    public static float DayCurve(float localHour)
    {
        float h = Mathf.Repeat(localHour, HoursADay);
        if (h >= Coldest && h <= Warmest) return -Mathf.Cos(Mathf.PI * (h - Coldest) / (Warmest - Coldest));
        float fall = HoursADay - (Warmest - Coldest);
        return Mathf.Cos(Mathf.PI * Mathf.Repeat(h - Warmest, HoursADay) / fall);
    }

    public static float DailyMean(float y)
    {
        float d = FromWall(y);
        return 0.5f * (ByRow(WarmestAir, d) + ByRow(ColdestAir, d));
    }

    public static float DaySwing(float y, Ground ground = Ground.Sea, float cloud = 0f, float declination = 0f)
    {
        float d = FromWall(y);
        float swing = 0.5f * (ByRow(WarmestAir, d) - ByRow(ColdestAir, d));
        float sun = Mathf.Sin(SunAtNoon(y, declination) * Mathf.Deg2Rad) / Mathf.Sin(SunAtNoon(y) * Mathf.Deg2Rad);
        return swing * sun * (1f - CloudKeeps * Mathf.Clamp01(cloud)) * GroundSwing(ground);
    }

    public static float Air(Vector2 place, float homeHour, Ground ground = Ground.Sea, float cloud = 0f, float height = 0f, float declination = 0f)
    {
        float mean = DailyMean(place.y) - (ground == Ground.Sand ? SandCooler : 0f);
        float swing = DaySwing(place.y, ground, cloud, declination);
        return mean + swing * DayCurve(LocalHour(homeHour, place.x)) - FallPerMetre * Mathf.Max(0f, height);
    }

    public static float Sea(float y) => Mathf.Max(SeaFreezes, ByRow(SeaByRow, FromWall(y)));

    public static Reading At(Vector2 place, float homeHour, Ground ground = Ground.Sea, float cloud = 0f, float height = 0f, float declination = 0f) =>
        new Reading(Air(place, homeHour, ground, cloud, height, declination), Sea(place.y));

    static float GroundSwing(Ground ground) => ground == Ground.Island ? IslandSwing : ground == Ground.Sand ? SandSwing : 1f;

    static float ByRow(float[] values, float fromWall)
    {
        if (fromWall <= Rows[0]) return values[0];
        for (int i = 1; i < Rows.Length; i++)
            if (fromWall <= Rows[i])
                return Mathf.Lerp(values[i - 1], values[i], (fromWall - Rows[i - 1]) / (Rows[i] - Rows[i - 1]));
        return values[Rows.Length - 1];
    }
}
