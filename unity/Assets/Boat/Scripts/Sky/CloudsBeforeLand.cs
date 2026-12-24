using UnityEngine;

// When the clouds are drawn in front of land at all, and with the lid and the mountain's own clouds in them: only while a mountain higher than the clouds' floor stands (Sky.Mountain, given by whoever raises one: TownInWorld, for a town over the clouds; with none everything here ends at one look at a null) and the eye is near enough that
// something of it could be seen. LooksRound: near enough for its lid or its clouds in the sky, the shaders' keyword SKY_MOUNTAIN. Before: besides, the mountain itself is over the curve of the world and in the picture, or the eye is on it; only then are the clouds before solid things marched and laid (CloudsBeforePass). A player's build leaves their shaders out (VariantsMet) unless it is built with a mountain (tools/make/build.mjs --mountain, RaisedInThisBuild): some twenty minutes of the older compiler on one core.
public static class CloudsBeforeLand
{
    public const string Keyword = "SKY_MOUNTAIN", Shader = "Hidden/Boat/Clouds Before";

    public const string Define = "BOAT_MOUNTAIN";

#if BOAT_MOUNTAIN
    public static readonly bool RaisedInThisBuild = true;
#else
    public static readonly bool RaisedInThisBuild = false;
#endif

    public static bool Built(string shader, bool withTheKeyword, bool raised) => raised || !withTheKeyword && shader != Shader;

    public const float CloudsSeenTo = 62000f, OnIt = 9000f, FootUnder = 260f, FarBandFrom = 60000f, FarBandTo = 115000f, BehindIt = 6000f;

    public static bool Tall(MountainCloud mountain, float cloudBase) => mountain != null && mountain.summit > cloudBase - FootUnder;

    public static bool LooksRound(MountainCloud mountain, float cloudBase, Vector2 eye) => Tall(mountain, cloudBase) && Away(mountain, eye) < CloudLid.Gone + CloudsSeenTo;

    public static float Away(MountainCloud mountain, Vector2 eye) => (mountain.at - eye).magnitude;

    public static float SeenFrom(float height, float worldRadius) => Mathf.Sqrt(2f * worldRadius * Mathf.Max(height, 0f));

    public static bool Before(MountainCloud mountain, float cloudBase, Vector3 eye, Vector3 forward, float tanAcross, float tanUp, float worldRadius)
    {
        if (!Tall(mountain, cloudBase)) return false;
        var toward = mountain.at - new Vector2(eye.x, eye.z);
        float away = toward.magnitude;
        if (away < OnIt) return true;
        if (away > SeenFrom(eye.y, worldRadius) + SeenFrom(mountain.summit, worldRadius)) return false;
        var middle = new Vector3(toward.x, mountain.summit * 0.5f - eye.y - away * away / (2f * worldRadius), toward.y);
        float round = Mathf.Asin(Mathf.Clamp01((mountain.shore * 1.2f + mountain.summit * 0.5f) / middle.magnitude));
        float corner = Mathf.Atan(Mathf.Sqrt(tanAcross * tanAcross + tanUp * tanUp));
        return Vector3.Angle(forward, middle) * Mathf.Deg2Rad < corner + round;
    }

    public static float FarBand(float away) => away + BehindIt > FarBandFrom ? Mathf.Min(away + BehindIt, FarBandTo) : FarBandFrom;

    public struct Shown
    {
        public Vector4 at, form, wind, belt, lid, groundAt, day;
    }

    public static Shown For(MountainCloud m, MountainCloud.Worn w, float cloudBase, Vector2 moved, Vector2 eye, bool groundLaid)
    {
        var at = m.at + moved;
        const float half = MountainCloud.GroundSpan * 0.5f;
        return new Shown
        {
            at = new Vector4(at.x, at.y, w.belt, m.Waters(cloudBase)),
            form = new Vector4(m.summit, m.shore, m.bend, m.HoldsTo),
            wind = new Vector4(w.wind.x, w.wind.y, w.banner, 1f),
            belt = new Vector4(m.BeltTop(cloudBase), w.rain, w.cap, MountainCloud.NearThick),
            lid = new Vector4(CloudLid.Whole, CloudLid.Gone, CloudLid.High, FarBand((at - eye).magnitude)),
            groundAt = new Vector4(at.x - half, at.y - half, 1f / MountainCloud.GroundSpan, groundLaid ? 1f : 0f),
            day = new Vector4(w.reach, LowHaze.Asked ? 1f : 0f, 0f, 0f),
        };
    }
}
