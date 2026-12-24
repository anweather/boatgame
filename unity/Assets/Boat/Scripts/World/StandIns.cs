using UnityEngine;

// The stand-ins' lines (D53, docs/design/lod-standins.md): how far from the eye each kind is drawn whole, plain and as its block, in metres, the one table every LODGroup of stand-ins takes its levels from; Share turns a line into the share of the screen's height an LODGroup of a size switches at for a field of view and the quality setting's LoD bias (Unity multiplies a group's share by the bias, so the line is held in metres whatever either is). A great city (S2, F47): whole to CityWhole (C31's near line), plain to CityPlain, its block to CityBlockTo, past the island's shown line, which hides the city first (F44), so no tile is let go before its island hands over to the far shape and the skyline. Fades over FadeSeconds (LODGroup's cross-fade). At low detail every line but the last, where a thing is let go, is drawn in to LowShare of it (To; Till says it by AtLow: the last one too for what is small, a room's insides or a person far off, and none where the plain form was made for far away alone, the cave's houses; Seen asks the same of a distance): plants, trees, small things, boats, houses and their shade alike.
public enum AtLow { PlainerSooner, GoneSooner, Held }

public static class StandIns
{
    public const float CityWhole = 150f, CityPlain = 600f, CityBlockTo = 3200f, FadeSeconds = 0.5f, LeastShare = 0.0005f, MostShare = 0.99f, LowShare = 0.55f;

    public static float To(float metres, bool low) => low ? metres * LowShare : metres;

    public static float Till(float metres, bool low, bool last, AtLow by) => To(metres, low && (by == AtLow.GoneSooner || by == AtLow.PlainerSooner && !last));

    public static float Seen(float metres, bool low) => low ? metres / LowShare : metres;

    public static float Share(float size, float metres, float fieldOfView, float bias) =>
        Mathf.Clamp(size * bias / (Mathf.Max(metres, 0.01f) * 2f * Mathf.Tan(fieldOfView * 0.5f * Mathf.Deg2Rad)), LeastShare, MostShare);

    public static float Metres(float size, float share, float fieldOfView, float bias) =>
        size * bias / (Mathf.Max(share, 1e-6f) * 2f * Mathf.Tan(fieldOfView * 0.5f * Mathf.Deg2Rad));
}
