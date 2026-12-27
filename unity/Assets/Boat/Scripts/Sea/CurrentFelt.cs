using UnityEngine;

// A current as a swimmer feels it (453: "it's not clear the currents pushing me when I'm swimming"). Whoever is carried has nothing beside them that stands still, so three things say it, each more the harder one is carried: the specks in the water and bits of foam on it run past the way the current goes, faster than oneself (Speck); the view tips toward where one is taken (Tips); and the water is heard at the ear it comes from (Loud, From). A passing wave's to and fro is eased away (Eased). For the senses only: nothing here moves anybody.
public static class CurrentFelt
{
    public const float FeltFrom = 0.12f, FeltWhole = 0.7f, EasesOver = 1.2f, PastLeast = 0.5f, PastMost = 1.3f, TipsMost = 6f, LoudMost = 0.32f, EarOff = 1.4f;
    public const int BitsMost = 34;
    public const float BitsWithin = 5f, BitsLast = 3.5f, StreakLength = 7f;

    public static Vector3 Eased(Vector3 was, Vector3 carried, bool swims, float dt)
    {
        if (!swims) return Vector3.zero;
        carried.y = 0f;
        return Vector3.Lerp(was, carried, 1f - Mathf.Exp(-dt / EasesOver));
    }

    public static float Share(Vector3 carried) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(FeltFrom, FeltWhole, carried.magnitude));

    public static Vector3 Speck(Vector3 carried)
    {
        float share = Share(carried);
        return share <= 0f ? Vector3.zero : carried + carried.normalized * Mathf.Lerp(PastLeast, PastMost, share);
    }

    public static float Tips(Vector3 carried, float yaw)
    {
        float share = Share(carried);
        if (share <= 0f) return 0f;
        float turn = yaw * Mathf.Deg2Rad;
        var way = carried.normalized;
        return -TipsMost * share * (way.x * Mathf.Cos(turn) - way.z * Mathf.Sin(turn));
    }

    public static float Loud(Vector3 carried) => LoudMost * Share(carried);

    public static Vector3 From(Vector3 ear, Vector3 carried) => carried.sqrMagnitude < 1e-6f ? ear : ear - carried.normalized * EarOff;

    public static int Bits(Vector3 carried) => Mathf.RoundToInt(BitsMost * Share(carried));

    public static Vector3 BitAt(Vector3 eye, Vector3 ahead, Vector3 carried, float along, float aside)
    {
        ahead.y = 0f;
        var middle = eye + ahead.normalized * (BitsWithin * 0.5f) - Speck(carried) * (BitsLast * 0.35f);
        return new Vector3(middle.x + (along - 0.5f) * 2f * BitsWithin, 0f, middle.z + (aside - 0.5f) * 2f * BitsWithin);
    }
}
