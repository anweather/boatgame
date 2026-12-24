using UnityEngine;

// The squall that takes everybody's first mast, watched over the page's raft as Castaway watches it over the game's: 120 m from the dock's head it is told, eight seconds later it strikes (StartingWind), and the dark band on the water runs up from behind (WeatherHereNow.SquallOf). Two signs come before it, neither of them yet in the game: 240 m out a small gust, a dark patch of water, comes up from behind, shoves the sail, makes the mast creak and runs on ahead where one sees it go; and in the last seconds the wind drops, so that the sail hangs. The mast breaks by its own strain; one in nine held with the sail up (a lucky heading), so what still stands three seconds in goes too, and only a sail let go is spared. Whoever holds nothing is thrown into the sea (SailorSums).
public sealed class FirstSquall
{
    public const int Told = 14;
    const float Forgotten = 30f, TakesBy = StartingWind.Holds * 0.75f, Gathered = 0.22f;
    public readonly float[] said = new float[Told];
    public const float PatchAt = 240f, PatchWarns = 5f, PatchPushes = 3f, PatchShown = 15f, PatchStrength = 1.7f, Lull = 0.3f, LullFrom = 6f;
    const float PatchWide = 42f, PatchLong = 34f, PatchDark = 1.35f;
    readonly Vector2 dock;
    readonly float breeze;
    WeatherHere.FirstBreeze first;
    Vector2 place, patchPlace;
    double patch = double.NaN;
    bool due = true, over;

    public FirstSquall(Afloat she, float dockX, float dockZ)
    {
        dock = new Vector2(dockX, dockZ);
        breeze = she.weather.windStrength;
        first.toward = she.weather.windToward;
        first.gustStrikes = double.NaN;
        she.boat.Fit(SailCloth.Own);
    }

    public void Step(Afloat she)
    {
        var sail = she.boat.step.Sail;
        if (she.boat.step.MastBroken) sail.set = Mathf.MoveTowards(sail.set, Gathered, Afloat.Step * 0.5f);
        if (over) return;
        var body = she.boat.body;
        var at = new Vector2(body.position.x, body.position.z);
        if (due && double.IsNaN(patch) && she.leg == 0 && !she.boat.step.tied && (at - dock).magnitude < PatchAt)
        {
            patch = she.boat.time + PatchWarns;
            patchPlace = at + new Vector2(body.velocity.x, body.velocity.z) * PatchWarns;
        }
        if (due && she.leg == 0 && !she.boat.step.tied && StartingWind.Comes((at - dock).magnitude))
        {
            due = false;
            first.gustStrikes = she.boat.time + StartingWind.Warns;
            place = StartingWind.StrikesAt(at, new Vector2(body.velocity.x, body.velocity.z));
        }
        if (!due && she.boat.step.tied && she.boat.time > first.gustStrikes + Forgotten)
        {
            over = true;
            she.weather.windStrength = breeze;
            return;
        }
        double since = she.boat.time - first.gustStrikes;
        if (since >= TakesBy && since < StartingWind.Holds && !she.boat.step.MastBroken && !she.boat.step.Sail.SheetParted) she.boat.step.BreakMast();
        if (!due) she.weather.windStrength = since < 0.0 ? breeze * Hangs((float)since) : StartingWind.Strength(she.boat.time, first.gustStrikes, breeze * Lull, StartingWind.GustStrength, StartingWind.GustLeaves / Lull, true);
        else if (!double.IsNaN(patch)) she.weather.windStrength = breeze * Shoves((float)(she.boat.time - patch));
    }

    public static float Hangs(float since) => Mathf.Lerp(1f, Lull, Mathf.InverseLerp(-LullFrom, 2f - LullFrom, since));

    public static float Shoves(float since) => Mathf.Lerp(1f, PatchStrength, Mathf.Min(since / StartingWind.Rises, (PatchPushes - since) / StartingWind.Rises));

    void SayPatch(Afloat she)
    {
        float since = (float)(she.boat.time - patch), shown = Mathf.InverseLerp(-PatchWarns, 1f - PatchWarns, since) * Mathf.InverseLerp(PatchShown, PatchShown - 4f, since);
        var way = first.toward.normalized;
        said[0] = 1f;
        said[1] = -1000f;
        said[2] = patchPlace.x;
        said[3] = patchPlace.y;
        said[4] = -since * WeatherHereNow.GustRuns;
        said[5] = shown * PatchDark;
        said[6] = way.x;
        said[7] = way.y;
        said[8] = PatchWide;
        said[9] = PatchLong;
        said[11] = StrainSign.MastCreak(she.boat.step.MastStrain);
        said[13] = since;
    }

    public void Say(Afloat she)
    {
        if (due)
        {
            if (!double.IsNaN(patch)) SayPatch(she);
            return;
        }
        var s = WeatherHereNow.SquallOf(she.boat.time, first, place);
        double since = she.boat.time - first.gustStrikes;
        said[0] = 1f;
        said[1] = (float)since;
        said[2] = s.at.x;
        said[3] = s.at.y;
        said[4] = s.at.z;
        said[5] = s.at.w;
        said[6] = s.way.x;
        said[7] = s.way.y;
        said[8] = s.way.z;
        said[9] = s.way.w;
        said[10] = SailorSums.ThrownByGust(StartingWind.GustStrength, since, false) ? 1f : 0f;
        said[12] = she.boat.step.MastBroken ? 1f : 0f;
        said[11] = StrainSign.MastCreak(she.boat.step.MastStrain);
    }
}
