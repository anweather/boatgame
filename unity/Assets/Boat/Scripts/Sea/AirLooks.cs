// Whether the air has either of its two looks: a fog that hides the low sky behind an island as it hides the island (-fog-drifts, _AirAloft), and the clear water under the surface (-under-clear, _UnderClear). Everybody has them (D65), so every shader that draws a thing through the air has them written in (#define AIR_LOOKS) and each asks its own number first; only the sea and the sky of before, with no look at all, are still compiled without (SeaLooks.None, SkyLooks.None).
public static class AirLooks
{
    public static bool Drawn(float fogDrifts, float underClear) => fogDrifts > 0f || underClear > 0f;
}
