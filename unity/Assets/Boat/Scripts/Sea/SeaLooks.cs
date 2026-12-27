// Which compiled variant of the sea's shader draws the looks asked for (#1647, Shaders/SeaLooks.hlsl): none, one look alone, or any mix of them (All), where a look not asked for is still skipped by its number. The beach's shallows (-beach), the air's looks (AirLooks: the clear water under the surface, a fog that hides the low sky) and a dusk that is steady (SunsDisc.Steady) come with the mix alone (For), so that no other sea asks a pixel about them. One keyword at a time, so nine variants and not sixty-four. The night's many stars (-many-stars, ManyStars) in the sea's mirror come with the mix (AllStars), and with them, while a raft's lamp burns near on a dark night, its light in the water (AllStarsLamp, SeaLamp), at every detail alike; low detail has that mix without what nobody misses there (AllLow). Low detail has that mix without what nobody misses there (AllLow), but while the lamp burns near, whose light it would lose. NeedSingleLooks: those left out of a build unless it asks for them (AllLooks.SingleInThisBuild); without them a look alone is drawn by the mix.
public static class SeaLooks
{
    public const string None = "", Blue = "SEA_BLUE", Torn = "SEA_TORN", Glow = "SEA_GLOW", Silver = "SEA_SILVER", All = "SEA_ALL", AllStars = "SEA_ALL_STARS", AllStarsLamp = "SEA_ALL_STARS_LAMP", AllLow = "SEA_ALL_LOW";

    public static readonly string[] Every = { Blue, Torn, Glow, Silver, All, AllStars, AllStarsLamp, AllLow };

    public static readonly string[] NeedSingleLooks = { Blue, Torn, Glow, Silver };

    public static string For(string asked, bool beach, bool steadyDusk, bool single = AllLooks.SingleInThisBuild, bool manyStars = false, bool lamp = false, bool low = false) => manyStars ? lamp ? AllStarsLamp : low ? AllLow : AllStars : beach || steadyDusk || asked != None && !single ? All : asked;

    public static string Drawn(float blue, float torn, float glow, float silver)
    {
        int asked = (blue > 0f ? 1 : 0) + (torn > 0f ? 1 : 0) + (glow > 0f ? 1 : 0) + (silver > 0f ? 1 : 0);
        if (asked == 0) return None;
        if (asked > 1) return All;
        return blue > 0f ? Blue : torn > 0f ? Torn : glow > 0f ? Glow : Silver;
    }
}
