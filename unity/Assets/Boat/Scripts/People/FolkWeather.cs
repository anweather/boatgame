using UnityEngine;

// The weather a great city's people stand in at one moment (#566): how hard it rains, how hard it blows and how cold it is, each from none to one. Who puts a cloak on, and when, is each one's own: some at the first drops and some when it runs down their neck, the same on every machine. The hood goes up in the rain on whoever has no broad hat; in wind and cold alone it stays down.
public struct FolkWeather
{
    public float rain, wind, cold;

    public const float FirstDrops = 0.06f, LastHoldout = 0.3f, Wraps = 0.45f, NeverWraps = 0.95f, WetFrom = 0.15f;
    const int Salt = 5660;

    public readonly bool Wet => rain >= WetFrom;

    public readonly bool Hooded(int who) => rain >= Mathf.Lerp(FirstDrops, LastHoldout, Seeded.Unit(who, 1, Salt));

    public readonly bool Cloaked(int who) => Hooded(who) || Mathf.Max(wind, cold) >= Mathf.Lerp(Wraps, NeverWraps, Seeded.Unit(who, 2, Salt));

    const float LetsGo = 0.6f;

    public readonly bool HoodKept(int who) => rain >= LetsGo * Mathf.Lerp(FirstDrops, LastHoldout, Seeded.Unit(who, 1, Salt));

    public readonly bool Keeps(int who) => HoodKept(who) || Mathf.Max(wind, cold) >= LetsGo * Mathf.Lerp(Wraps, NeverWraps, Seeded.Unit(who, 2, Salt));

    public readonly bool GoesUnder(int who) => rain > 0f && Seeded.Unit(who, 3, Salt) < 0.2f;

    public readonly bool HoldsTheHood(int who) => Seeded.Unit(who, 3, Salt) > 0.65f;

    public static float Blows(float metresASecond) => Mathf.InverseLerp(5f, 16f, metresASecond);

    const float Airs = 0.018f, Most = 0.85f;

    public static Vector3 OnCloth(Vector2 metresASecond) => new Vector3(metresASecond.x, 0f, metresASecond.y).normalized * Mathf.Min(Most, Airs * metresASecond.magnitude + 0.55f * Blows(metresASecond.magnitude));

    public static float Chills(float degrees) => Mathf.InverseLerp(12f, -4f, degrees);
}
