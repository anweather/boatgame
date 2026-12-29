using UnityEngine;

// Which parts of the sky that come and go are in the compiled shaders this frame (#1647, Shaders/SkyParts.hlsl): a low sun's rays from RaysFromUnder to RaysTillOver, wider than the band they show in (SkyCommon.hlsl RaysShown); the lightning from the first storm that can flash in reach (Lightning); the skybox's own march through the clouds only for a camera with no cloud pass (CloudFeature), with the night's many stars in it only where they are asked for (ManyStars); a storm's way out, its shade past the march and its rain's foot while one is about with -storm-on-the-sea (StormOnTheSeaShown). Each mix is drawn once out of sight as the game starts, and again if the looks change.
public static class SkyParts
{
    public const string Rays = "SKY_RAYS", Flash = "SKY_FLASH", Kept = "SKY_KEPT", KeptRays = "SKY_KEPT_RAYS", KeptStars = "SKY_KEPT_STARS", KeptRaysStars = "SKY_KEPT_RAYS_STARS", StarsHeld = "SKY_STARS_HELD", Storm = "SKY_STORM", Coast = "SKY_COAST", Pour = "SKY_POUR", Aloft = "SKY_STORM_ALOFT";

    public static readonly string[] Every = { Rays, Flash, Kept, KeptRays, KeptStars, KeptRaysStars, StarsHeld, Storm, Coast, Pour, Aloft, CirrusSheet.Keyword, ClearEvening.Keyword };

    public const float RaysFromUnder = 8f, RaysTillOver = 22f;

    static readonly float Lowest = -Mathf.Sin(RaysFromUnder * Mathf.Deg2Rad), Highest = Mathf.Sin(RaysTillOver * Mathf.Deg2Rad);

    public static bool RaysNow, FlashNow;

    public static readonly (bool rays, bool flash)[] Mixes = { (true, true), (true, false), (false, true), (false, false) };

    public static bool RaysIn(float sunY, bool moonlit) => !moonlit && sunY > Lowest && sunY < Highest;

    public static string Skybox(bool fromPass, bool rays, bool manyStars, bool darkNights = false) => !fromPass ? darkNights ? StarsHeld : null : manyStars ? rays ? KeptRaysStars : KeptStars : rays ? KeptRays : Kept;

    public static bool SkyboxRays(int framesDrawn, bool rays) => framesDrawn == 0 ? false : framesDrawn == 1 || rays;
}
