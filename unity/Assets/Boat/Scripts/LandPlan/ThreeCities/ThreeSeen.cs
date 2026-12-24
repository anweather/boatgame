// What a crew can see of the three cities before it has been there, as plain answers to "is it seen from here now?" (D67, proposed): the peak's foot, its top floating over the sea's edge, or by night a star too low that does not move; the thread of smoke over the hollow's hill; the lamps under a raft over the bank of the deep. The world is a ball, so the sea's edge hides what is far: how far off that edge is and how much is lost behind it is handed in by whoever knows the world's shape (ThreeCurve), and so are the air, the clouds and the wind (ThreeSky). What the game does not draw is not seen: the peak no farther than PeakDrawnTo. No chance in it: the same place at the same moment always answers the same. In the browser's subset.
using UnityEngine;

public enum PeakAs
{
    Nothing,
    Foot,
    Top,
    Star,
}

public enum LampsAs
{
    None,
    KeepUp,
    OneStops,
}

public sealed class ThreeSky
{
    public float hour = 12f, sunHigh = 45f, air = 60000f, cloudsHere, cloudsHalfWay, storm, wind, sea;
}

public sealed class ThreeCurve
{
    public System.Func<float, float> horizon, drop;

    public float Hidden(float away, float eye) => drop(Mathf.Max(0f, away - horizon(eye)));

    public float SeenTo(float top, float eye) => horizon(eye) + horizon(top);

    public float Degrees(float top, float away, float eye) => Mathf.Atan2(top - Hidden(away, eye), away) * Mathf.Rad2Deg;
}

public static class ThreeSeen
{
    static float AirLeaves(float away, float air) => air <= 0f ? 0f : Mathf.Exp(-away / air);

    static bool Dark(ThreeSky sky) => sky.sunHigh < ThreeNumbers.DarkBelow;

    public static PeakAs Peak(ThreeSite peak, Vector2 eye, float height, ThreeCurve curve, ThreeSky sky)
    {
        float away = World.Distance(eye, peak.at), hidden = curve.Hidden(away, height), left = AirLeaves(away, sky.air);
        if (away > ThreeNumbers.PeakDrawnTo) return PeakAs.Nothing;
        bool clear = sky.cloudsHere < ThreeNumbers.FewClouds && (away < ThreeNumbers.NearUnderCloud || sky.cloudsHalfWay < ThreeNumbers.FewClouds) && sky.storm < ThreeNumbers.FewClouds;
        if (Dark(sky)) return clear && left >= ThreeNumbers.StarNoticed && ThreeNumbers.PeakTown > hidden ? PeakAs.Star : PeakAs.Nothing;
        if (sky.sunHigh < ThreeNumbers.SunIsUp) return PeakAs.Nothing;
        if (sky.sunHigh > ThreeNumbers.LowSun) left *= ThreeNumbers.HighSunLeaves;
        if (left < ThreeNumbers.Noticed) return PeakAs.Nothing;
        if (clear && ThreeNumbers.PeakTop > hidden) return PeakAs.Top;
        return ThreeNumbers.PeakFoot > hidden && away < ThreeNumbers.NearUnderCloud ? PeakAs.Foot : PeakAs.Nothing;
    }

    static float SmokeStands(float wind) => ThreeNumbers.SmokeOver * Mathf.Clamp01(1f - wind / ThreeNumbers.SmokeStandsBelow);

    public static bool Smoke(ThreeSite hollow, Vector2 eye, float height, ThreeCurve curve, ThreeSky sky)
    {
        float away = World.Distance(eye, hollow.at), stands = SmokeStands(sky.wind);
        if (stands < ThreeNumbers.SmokeOver * 0.25f || sky.sunHigh < ThreeNumbers.SunIsUp || sky.storm >= ThreeNumbers.SmokeRain) return false;
        return away <= ThreeNumbers.SmokeSeenTo && AirLeaves(away, sky.air) >= ThreeNumbers.Noticed && ThreeNumbers.HollowHill + stands > curve.Hidden(away, height);
    }

    public static LampsAs Lamps(ThreeSite deep, Vector2 boat, float pace, ThreeSky sky)
    {
        bool night = sky.hour >= ThreeNumbers.LampsFrom || sky.hour < ThreeNumbers.LampsUntil;
        if (!night || !Dark(sky) || sky.sea >= ThreeNumbers.LampsSeaBelow || World.Distance(boat, deep.at) > ThreeNumbers.LampsRoam) return LampsAs.None;
        return pace < ThreeNumbers.AtAnchorBelow ? LampsAs.OneStops : LampsAs.KeepUp;
    }
}
