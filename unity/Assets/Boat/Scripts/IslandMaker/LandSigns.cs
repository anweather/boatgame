// The signs an island gives of itself past where it can be seen (docs/research/experiments/1671-land-signs/): the cloud that stands over a high island all day while the rest drift by, the green a lagoon throws on the belly of a cloud over it, and a lived-in or burning island's smoke by day and glow by night. Plain rules of the island's recipe, who lives there and whether it burns, the hour and the weather over it, nothing rolled and nothing kept, so they are the same on every machine; a sign is only ever over land, and a storm or a clear sky takes away what it would hide or has no cloud to show. Each sign is a thing in the sky (its foot, top and width in metres over the sea) and Seen says whether an eye makes it out: over the curve of the world, wide and tall enough, and not lost in the air. The far view draws the smoke, and the glow of a burning island, from them (MadeIslands.SmokeOf, #1672), behind -far-sights, off; the standing cloud, the green and a city's glow are drawn by nothing yet.
using System.Collections.Generic;
using UnityEngine;

public enum LandSignKind
{
    StandingCloud,
    LagoonGreen,
    Smoke,
    Glow,
}

public readonly struct LandSign
{
    public readonly LandSignKind kind;
    public readonly Vector2 at;
    public readonly float foot, top, wide, contrast;

    public LandSign(LandSignKind kind, Vector2 at, float foot, float top, float wide, float contrast)
    {
        this.kind = kind;
        this.at = at;
        this.foot = foot;
        this.top = top;
        this.wide = wide;
        this.contrast = contrast;
    }
}

public enum LandPeople
{
    None,
    Village,
    City,
}

public static class LandSigns
{
    public const float HighFrom = 60f, HighFull = 250f, CloudFoot = 1500f, StormHides = 0.45f, CloudToShowGreen = 0.25f;
    public const float DayFrom = 6f, DayTo = 18f, LeastWide = 0.0044f, LeastTall = 0.0022f, LeastContrast = 0.05f;

    public static void Of(PlacedIsland island, LandPeople people, bool burns, float hour, float cloud, float storm, List<LandSign> into)
    {
        into.Clear();
        if (storm > StormHides) return;
        var r = island.recipe;
        bool day = hour > DayFrom && hour < DayTo;
        if (day && r.peak >= HighFrom)
        {
            float high = Mathf.InverseLerp(HighFrom, HighFull, r.peak);
            into.Add(new LandSign(LandSignKind.StandingCloud, island.centre, CloudFoot, CloudFoot + Mathf.Lerp(350f, 1100f, high), Mathf.Lerp(900f, 2600f, high), 0.35f));
        }
        if (day && r.reef == ReefKind.Barrier && cloud >= CloudToShowGreen) into.Add(new LandSign(LandSignKind.LagoonGreen, island.centre, CloudFoot, CloudFoot + 250f, 2f * r.radius * r.stretch + 2f * r.reefOut, 0.12f));
        if (people == LandPeople.None && !burns) return;
        if (day) into.Add(new LandSign(LandSignKind.Smoke, island.centre, r.peak * 0.5f, burns ? r.peak + 900f : people == LandPeople.City ? 450f : 260f, burns ? 260f : people == LandPeople.City ? 320f : 90f, burns ? 0.3f : 0.2f));
        else if (burns || people == LandPeople.City) into.Add(new LandSign(LandSignKind.Glow, island.centre, r.peak * 0.5f, burns ? r.peak + 500f : 420f, burns ? 700f : 900f, 0.25f));
    }

    public static float Hidden(float eye, float away, float worldRadius)
    {
        float past = Mathf.Max(0f, away - Mathf.Sqrt(2f * eye * worldRadius));
        return past * past / (2f * worldRadius);
    }

    public static bool Seen(LandSign sign, float hidden, float away, float throughAir)
    {
        float shows = sign.top - Mathf.Max(sign.foot, hidden);
        return shows / away >= LeastTall && sign.wide / away >= LeastWide && sign.contrast * throughAir >= LeastContrast;
    }
}
