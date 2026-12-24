// Which compiled variant of the sky's shaders draws the looks asked for (#1647, Shaders/SkyLooks.hlsl): none, one look alone, the heaps with a low sun's light, every mix over whole fluffy heaps but the combed cirrus (All, what the game draws by itself, D65), or any other mix, and the moonlit night or the fog's drifts by itself (Mixed). One keyword at a time, so nine variants and not two for every look; in All and Mixed a look not asked for is still skipped by its number. A player's build has two of them, none and All, which draws a look left out at nought and never the combed cirrus; NeedSingleLooks are the others, only in the Editor and in a build that asks for them (AllLooks.SingleInThisBuild).
public static class SkyLooks
{
    public const string None = "", Fluff = "SKY_FLUFF", LowSun = "SKY_LOW_SUN", CloudSeaAlone = "SKY_SEA", Combed = "SKY_COMBED", Glow = "SKY_GLOW", Heaps = "SKY_HEAPS", All = "SKY_ALL", Mixed = "SKY_MIXED";

    public static readonly string[] Every = { Fluff, LowSun, CloudSeaAlone, Combed, Glow, Heaps, All, Mixed };

    public static readonly string[] NeedSingleLooks = { Fluff, LowSun, CloudSeaAlone, Combed, Glow, Heaps, Mixed };

    public static string For(string asked, bool steadyDusk, bool single = AllLooks.SingleInThisBuild)
    {
        if (asked == None && !steadyDusk) return None;
        if (!single) return All;
        return asked == None ? Mixed : asked;
    }

    public static string Shown = None;

    public static string Drawn(float fluff, float gold, float rim, float sea, bool combed, float glow, float silver, float fog)
    {
        bool lowSun = gold > 0f || rim > 0f;
        int asked = (fluff > 0f ? 1 : 0) + (lowSun ? 1 : 0) + (sea > 0f ? 1 : 0) + (combed ? 1 : 0) + (glow > 0f ? 1 : 0) + (silver > 0f ? 1 : 0) + (fog > 0f ? 1 : 0);
        if (asked == 0) return None;
        if (asked == 1 && silver <= 0f && fog <= 0f) return fluff > 0f ? Fluff : lowSun ? LowSun : sea > 0f ? CloudSeaAlone : combed ? Combed : Glow;
        if (asked == 2 && fluff > 0f && lowSun) return Heaps;
        return fluff >= 1f && !combed ? All : Mixed;
    }
}
