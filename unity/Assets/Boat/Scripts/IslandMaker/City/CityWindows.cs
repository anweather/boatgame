using UnityEngine;

// A great city's lit windows at night (F53; the user, 2026-11-30: "Lamps and lit windows"): a building's window parts (KitRecipe.windows: a wall's openings with a sill, the bone city's loft doors and the light through the baleen ends of a lived-in house) glow warm after dark. Near, who is in decides (In: someone awake, the hearth up and the lamp lit; asleep, the embers through the screen of one house in three or so, EmbersSeen; nobody, dark), each house coming on at its own time over the first ComeOnOver hours of the dark (LightsFrom, by its seed). Far, where no one's day is made, each home is lit from its LightsFrom to its bedtime by its seed (FarFrom, FarUntil: hours after dusk), a few up all night (UpAllNight), and the homes are gathered a point a Gathered-metre square (Gather), as the skyline draws them. A house's glows (F55; the user, 2026-12-01: "Add side light", "Smoke-hole glow"): the light through a lived-in rib house's kelp sides (SidesBright of a window's) and at a kelp hut's smoke hole (HoleBright), lit while someone is awake and GlowAsleep of that while all sleep, only in the houses that keep their embers (EmbersKept, the same third as the windows'; the user, 2026-12-01: "One in three for all"), the rest dark (Glow); a hut's lit wisp of smoke only while someone is awake (Smokes).
public enum WindowIn { Nobody, Asleep, Awake }

public static class CityWindows
{
    public const float DuskFrom = 17.6f, DawnAt = 6.4f, ComeOnOver = 0.8f, BedEarliest = 21f, BedLatest = 23.6f, UpAllNight = 0.08f, AsleepGlow = 0.12f, GlowAsleep = 0.25f, SidesBright = 0.07f, HoleBright = 0.7f, EmbersSeen = 0.35f, Gathered = 16f, PointOver = 1.3f, PointOut = 0.4f;
    public const int Salt = 5311;
    public static readonly Color Warm = new(1f, 0.52f, 0.2f);

    public static float Since(float hour) => Mathf.Repeat(hour - DuskFrom, 24f);

    public static float NightLong => Mathf.Repeat(DawnAt - DuskFrom, 24f);

    public static bool Dark(float hour) => Since(hour) < NightLong;

    public static float FarFrom(int seed) => ComeOnOver * Seeded.Unit(seed, Salt);

    public static float FarUntil(int seed) =>
        Seeded.Unit(seed, Salt + 1) < UpAllNight ? NightLong : Mathf.Lerp(BedEarliest, BedLatest, Seeded.Unit(seed, Salt + 2)) - DuskFrom;

    public static float LightsFrom(int seed) => DuskFrom + FarFrom(seed);

    public static float Near(int seed, float hour, WindowIn who)
    {
        if (!Dark(hour) || Since(hour) < FarFrom(seed)) return 0f;
        return who switch
        {
            WindowIn.Awake => 1f,
            WindowIn.Asleep => EmbersKept(seed) ? AsleepGlow : 0f,
            _ => 0f,
        };
    }

    public static float Glow(int seed, float hour, WindowIn who)
    {
        if (!Dark(hour) || Since(hour) < FarFrom(seed)) return 0f;
        return who switch
        {
            WindowIn.Awake => 1f,
            WindowIn.Asleep => EmbersKept(seed) ? GlowAsleep : 0f,
            _ => 0f,
        };
    }

    public static bool EmbersKept(int seed) => Seeded.Unit(seed, Salt + 3) < EmbersSeen;

    public static bool Smokes(int seed, float hour, WindowIn who) => Glow(seed, hour, who) >= 1f;

    public static float Far(int seed, float hour)
    {
        float since = Since(hour);
        return Dark(hour) && since >= FarFrom(seed) && since < FarUntil(seed) ? 1f : 0f;
    }

    public static bool Lived(BuildingRole role) => role == BuildingRole.House || role == BuildingRole.PoorHouse;

    public static int SeedOf(Vector2 at) => Mathf.FloorToInt(Seeded.Unit(Salt, Mathf.RoundToInt(at.x * 4f), Mathf.RoundToInt(at.y * 4f)) * 1e6f);

    public static (int x, int z) Gather(Vector2 at) => (Mathf.FloorToInt(at.x / Gathered), Mathf.FloorToInt(at.y / Gathered));
}
