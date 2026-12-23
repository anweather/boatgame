// Which compiled variant of the sea's shader draws the looks asked for (#1647, Shaders/SeaLooks.hlsl): none, one look alone, or any mix of them (All), where a look not asked for is still skipped by its number. One keyword at a time, so six variants and not sixteen. NeedSingleLooks: those only somebody who turns single looks on and off can meet, left out of a build unless it asks for them (AllLooks).
public static class SeaLooks
{
    public const string None = "", Blue = "SEA_BLUE", Torn = "SEA_TORN", Glow = "SEA_GLOW", Silver = "SEA_SILVER", All = "SEA_ALL";

    public static readonly string[] Every = { Blue, Torn, Glow, Silver, All };

    public static readonly string[] NeedSingleLooks = { Blue, Torn, Glow, Silver };

    public static string Drawn(float blue, float torn, float glow, float silver)
    {
        int asked = (blue > 0f ? 1 : 0) + (torn > 0f ? 1 : 0) + (glow > 0f ? 1 : 0) + (silver > 0f ? 1 : 0);
        if (asked == 0) return None;
        if (asked > 1) return All;
        return blue > 0f ? Blue : torn > 0f ? Torn : glow > 0f ? Glow : Silver;
    }
}
