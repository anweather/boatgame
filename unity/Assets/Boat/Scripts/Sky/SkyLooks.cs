// Which compiled variant of the sky's shaders draws the looks asked for (#1647, Shaders/SkyLooks.hlsl): none, one look alone, the heaps with a low sun's light, every mix over whole fluffy heaps (All, what the game draws by itself, D65, D66), or any other mix, and the moonlit night or the fog's drifts by itself (Mixed). One keyword at a time, so nine variants and not two for every look; in All and Mixed a look not asked for is still skipped by its number. A player's build has three of them, none, All and Mixed, which draws whatever else is asked for; NeedSingleLooks are the others, only in the Editor and in a build that asks for them (AllLooks.SingleInThisBuild). A build for Windows has no Mixed (MixedInThisBuild): Windows' own compiler refuses it since the heaps and the storm near were joined on 24 December 2026 (a number it says has no first value); a game with the fluffy heaps left out by hand has the sky of before there.
public static class SkyLooks
{
    public const string None = "", Fluff = "SKY_FLUFF", LowSun = "SKY_LOW_SUN", CloudSeaAlone = "SKY_SEA", Combed = "SKY_COMBED", Glow = "SKY_GLOW", Heaps = "SKY_HEAPS", All = "SKY_ALL", Mixed = "SKY_MIXED";

#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
    public const bool MixedInThisBuild = false;
#else
    public const bool MixedInThisBuild = true;
#endif

    public static readonly string[] Every = { Fluff, LowSun, CloudSeaAlone, Combed, Glow, Heaps, All, Mixed };

    public static readonly string[] NeedSingleLooks = { Fluff, LowSun, CloudSeaAlone, Combed, Glow, Heaps };

    public static string For(string asked, bool steadyDusk, bool single = AllLooks.SingleInThisBuild, bool mixed = MixedInThisBuild)
    {
        string drawn = asked == None ? (steadyDusk ? Mixed : None) : single || asked == All ? asked : Mixed;
        return drawn == Mixed && !mixed ? None : drawn;
    }

    public static string Shown = None;

    public static string Drawn(float fluff, float gold, float rim, float sea, bool combed, float glow, float silver, float fog)
    {
        bool lowSun = gold > 0f || rim > 0f;
        int asked = (fluff > 0f ? 1 : 0) + (lowSun ? 1 : 0) + (sea > 0f ? 1 : 0) + (combed ? 1 : 0) + (glow > 0f ? 1 : 0) + (silver > 0f ? 1 : 0) + (fog > 0f ? 1 : 0);
        if (asked == 0) return None;
        if (asked == 1 && silver <= 0f && fog <= 0f) return fluff > 0f ? Fluff : lowSun ? LowSun : sea > 0f ? CloudSeaAlone : combed ? Combed : Glow;
        if (asked == 2 && fluff > 0f && lowSun) return Heaps;
        return fluff >= 1f ? All : Mixed;
    }
}
