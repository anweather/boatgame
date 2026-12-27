using UnityEngine;

// Where the village lays the things one rests on (L16) and its game post and race stake (G2, G3, 6 m from the fire, 60 degrees either side of the way to the sea): the four logs round the fire (across the way to it, 2.6 m out, so that whoever sits on one faces it, and between their ends the four ways to it stay open), the bench by the shelter, the three sleeping mats in each hut (by the seed, D2), the dock's deck and head, and the dock's bell, as numbers. Village lays them by these and Play/RestingPlaces reads its resting places from them, so the two never part; RestingPlacesTests (core) proves it.
public static class VillageLayout
{
    public const int Logs = 4, BedsAHut = 3;
    public const float LogOut = 2.6f, LogHalf = 1.1f, LogThick = 0.4f, LogUp = 0.2f, LogsTurn = 45f;
    public const float BenchOut = 5.2f, BenchTop = 0.45f, BenchDeep = 0.34f;
    public const float BedOut = 0.62f, BedLong = 1.9f, BedWide = 0.85f, BedThick = 0.025f, BedUp = 0.015f, BedsApart = 55f, BedsJitter = 12f;
    public const float DeckUp = 1f, DockWide = 2.4f, HeadLong = 2.6f, BellAcross = 1.7f, BellIn = 2.25f;

    public const float PostOut = 6f, PostTurn = -60f, StakeTurn = 60f, PostHigh = 1.7f, PostThick = 0.16f, BarHalf = 0.5f, BarDown = 0.15f;

    public static float LogAngle(float facing, int i) => facing + LogsTurn + i * 90f;

    public static float LogLies(float facing, int i) => LogAngle(facing, i) + 90f;

    public static float LogSitsToward(float facing, int i) => LogAngle(facing, i) + 180f;

    public static Vector3 PostAt(Vector3 middle, float facing, bool stake) => middle + Quaternion.Euler(0f, facing + (stake ? StakeTurn : PostTurn), 0f) * Vector3.forward * PostOut;

    public static float BedAngle(int seed, float doorTo, int hut, int m) => doorTo + 180f + (m - 1) * BedsApart + (HutPlan.Hash(seed, hut * 7 + m + 100) - 0.5f) * BedsJitter;

    public static Vector3 BedMiddle(HutPlan.Hut h, float angle) => h.middle + Quaternion.Euler(0f, angle, 0f) * Vector3.forward * (h.r * BedOut);

    public static float BedTop(HutPlan.Hut h) => h.middle.y + HutPlan.FloorUp + BedUp + BedThick * 0.5f;
}
