// Whether the shaders that draw things through the air are to carry its two looks: a fog that hides the low sky behind an island as it hides the island (-fog-drifts, _AirAloft), and the clear water under the surface (-under-clear, _UnderClear). One keyword for both, so that with neither no pixel of land, house, ice or reef is asked about them; the sea has them with its mix of looks (SeaLooks.All) and the sky with its own (SkyCommon.hlsl).
public static class AirLooks
{
    public const string Keyword = "AIR_LOOKS";

    public static bool Drawn(float fogDrifts, float underClear) => fogDrifts > 0f || underClear > 0f;
}
