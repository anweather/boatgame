using UnityEngine;

// A great city's lit windows at night (F53; the user, 2026-11-30: "Lamps and lit windows"): a building's window parts (KitRecipe.windows: a wall's openings with a sill, the bone city's loft doors and the light through the baleen ends of a lived-in house) glow warm after dark. Near, who is in decides (In: someone awake, the hearth up and the lamp lit; asleep, the embers through the screen of one house in three or so, EmbersSeen; nobody, dark), each house coming on at its own time over the first ComeOnOver hours of the dark (LightsFrom, by its seed). The dark and the bedtimes are the city's own (C111: CityNight, its people's day's hours). Far, where no one's day is made, each home is lit from its LightsFrom to its bedtime by its seed (FarFrom, FarUntil: hours after dark), a few up all night (UpAllNight), and the homes are gathered a point a Gathered-metre square (Gather), as the skyline draws them. A house's glows (F55; the user, 2026-12-01: "Add side light", "Smoke-hole glow"): the light through a lived-in rib house's kelp sides (SidesBright of a window's) and at a kelp hut's smoke hole (HoleBright), lit while someone is awake and GlowAsleep of that while all sleep, only in the houses that keep their embers (EmbersKept, the same third as the windows'; the user, 2026-12-01: "One in three for all"), the rest dark (Glow); a hut's lit wisp of smoke only while someone is awake (Smokes).
public enum WindowIn { Nobody, Asleep, Awake }

public static class CityWindows
{
    public const float ComeOnOver = 0.8f, UpAllNight = 0.08f, AsleepGlow = 0.12f, GlowAsleep = 0.25f, SidesBright = 0.07f, HoleBright = 0.7f, EmbersSeen = 0.35f, Gathered = 16f, PointOver = 1.3f, PointOut = 0.4f;
    public const int Salt = 5311;
    public static float FarFrom(int seed) => ComeOnOver * Seeded.Unit(seed, Salt);

    public static float FarUntil(CityNight night, int seed) =>
        Seeded.Unit(seed, Salt + 1) < UpAllNight ? night.Long : night.OutAfterDark(Seeded.Unit(seed, Salt + 2));

    public static float LightsFrom(CityNight night, int seed) => night.litFrom + FarFrom(seed);

    public static float Near(CityNight night, int seed, float hour, WindowIn who)
    {
        if (!night.Dark(hour) || night.Since(hour) < FarFrom(seed)) return 0f;
        return who switch
        {
            WindowIn.Awake => 1f,
            WindowIn.Asleep => EmbersKept(seed) ? AsleepGlow : 0f,
            _ => 0f,
        };
    }

    public static float Glow(CityNight night, int seed, float hour, WindowIn who)
    {
        if (!night.Dark(hour) || night.Since(hour) < FarFrom(seed)) return 0f;
        return who switch
        {
            WindowIn.Awake => 1f,
            WindowIn.Asleep => EmbersKept(seed) ? GlowAsleep : 0f,
            _ => 0f,
        };
    }

    public static bool EmbersKept(int seed) => Seeded.Unit(seed, Salt + 3) < EmbersSeen;

    public static bool Smokes(CityNight night, int seed, float hour, WindowIn who) => Glow(night, seed, hour, who) >= 1f;

    public static float Far(CityNight night, int seed, float hour)
    {
        float since = night.Since(hour);
        return night.Dark(hour) && since >= FarFrom(seed) && since < FarUntil(night, seed) ? 1f : 0f;
    }

    public const float OthersLit = 0.46f, PaneDim = 0.45f, PaneTop = 0.62f, PaneReds = 0.55f;

    public static Color Pane(int seed, int pane, bool front, float up)
    {
        int own = seed + pane * 7;
        if (!front && Seeded.Unit(own, Salt + 5) > OthersLit) return Color.black;
        float bright = Mathf.Lerp(PaneDim, 1f, Seeded.Unit(own, Salt + 6)) * Mathf.Lerp(1f, PaneTop, up), red = Mathf.Lerp(1f, PaneReds, Seeded.Unit(own, Salt + 7));
        return new Color(bright, bright * Mathf.Lerp(1f, red, 0.35f), bright * red, 1f);
    }

    public static bool Lived(BuildingRole role) => role == BuildingRole.House || role == BuildingRole.PoorHouse;

    public static int SeedOf(Vector2 at) => Mathf.FloorToInt(Seeded.Unit(Salt, Mathf.RoundToInt(at.x * 4f), Mathf.RoundToInt(at.y * 4f)) * 1e6f);

    public static (int x, int z) Gather(Vector2 at) => (Mathf.FloorToInt(at.x / Gathered), Mathf.FloorToInt(at.y / Gathered));
}
