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

    public static float Blows(float metresASecond) => Mathf.InverseLerp(5f, 16f, metresASecond);

    public static float Chills(float degrees) => Mathf.InverseLerp(12f, -4f, degrees);
}
