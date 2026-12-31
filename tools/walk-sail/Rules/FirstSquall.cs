using UnityEngine;

// The squall that takes everybody's first mast, watched over the page's raft as Castaway watches it over the game's: half a minute before it strikes, some 120 m from the dock's head, it is told and seen, a dark line on the water behind her that grows and runs up (WeatherHereNow.SquallOf in its last seconds). What tells of it before is the game's own rule too (SquallSigns, there behind -first-squall-warns): the small gust 240 m out that runs on ahead, the light, the wind that drops, the ribbon on the mast, the sound; and here the sail beats. The mast breaks by its own strain; one in nine held with the sail up (a lucky heading), so what still stands three seconds in goes too: only a sail taken down in time, or let go, is spared. Whoever holds nothing is thrown into the sea (SailorSums), but not from under a sail that is down.
public sealed class FirstSquall
{
    public const int Told = 18;
    public const float SeenFrom = 30f, BeatsFrom = 20f, BeatsTo = 6f, FarWide = 260f, FarLong = 900f;
    const float Forgotten = 30f, TakesBy = StartingWind.Holds * 0.75f, Gathered = 0.22f, LeastPace = 1f, MostPace = 3f;
    public readonly float[] said = new float[Told];
    readonly Vector2 dock;
    readonly float breeze;
    WeatherHere.FirstBreeze first;
    Vector2 place, gustPlace;
    bool due = true, over;

    public FirstSquall(Afloat she, float dockX, float dockZ)
    {
        dock = new Vector2(dockX, dockZ);
        breeze = she.weather.windStrength;
        first.toward = she.weather.windToward;
        first.strength = breeze;
        first.gustStrength = StartingWind.GustStrength;
        first.gustLeaves = StartingWind.GustLeaves;
        first.gustStrikes = first.smallGust = double.NaN;
        first.warns = true;
        she.boat.Fit(SailCloth.Own);
    }

    public static float Shown(double since) => since < -SeenFrom || since > 0.0 ? 0f : Mathf.SmoothStep(0f, 1f, (float)(since + SeenFrom) / 5f);

    public static float Far(double since) => Mathf.Clamp01((float)(-since - StartingWind.Warns * 0.5f) / (SeenFrom - StartingWind.Warns * 0.5f));

    public static float Beats(double since)
    {
        float t = (float)since;
        return t < -BeatsFrom || t > -BeatsTo ? 0f : Mathf.Clamp01(Mathf.Sin((t + BeatsFrom) * 1.5f) * 1.6f);
    }

    public static bool Comes(float far, float pace) => StartingWind.Comes(far - (SeenFrom - StartingWind.Warns) * Mathf.Clamp(pace, LeastPace, MostPace));

    public void Step(Afloat she, bool follows)
    {
        var sail = she.boat.step.Sail;
        if (she.boat.step.MastBroken) sail.set = Mathf.MoveTowards(sail.set, Gathered, Afloat.Step * 0.5f);
        she.beats = 0f;
        if (over) return;
        var body = she.boat.body;
        var at = new Vector2(body.position.x, body.position.z);
        var going = new Vector2(body.velocity.x, body.velocity.z);
        float far = (at - dock).magnitude;
        if (due && she.leg == 0 && !she.boat.step.tied)
        {
            if (double.IsNaN(first.smallGust) && SquallSigns.GustComes(far))
            {
                first.smallGust = she.boat.time + SquallSigns.GustWarns;
                gustPlace = at + going * SquallSigns.GustWarns;
            }
            if (Comes(far, going.magnitude))
            {
                due = false;
                first.gustStrikes = she.boat.time + SeenFrom;
                place = at + going * SeenFrom;
            }
        }
        if (!due && she.boat.step.tied && she.boat.time > first.gustStrikes + Forgotten)
        {
            over = true;
            she.weather.windStrength = breeze;
            return;
        }
        double since = she.boat.time - first.gustStrikes;
        if (!due && !she.furled) she.beats = Beats(since);
        if (!follows && since >= TakesBy && since < StartingWind.Holds && !she.Low && !she.boat.step.MastBroken && !she.boat.step.Sail.SheetParted) she.boat.step.BreakMast();
        if (!due || !double.IsNaN(first.smallGust)) she.weather.windStrength = WeatherHere.BreezeNow(she.boat.time, first, true);
    }

    public void Say(Afloat she)
    {
        double time = she.boat.time;
        if (due && double.IsNaN(first.smallGust)) return;
        var told = first.Told;
        var s = due ? SquallSigns.SmallGust(time, told, gustPlace, first.toward) : WeatherHereNow.SquallOf(time, first, place);
        double since = due ? -1000.0 : time - first.gustStrikes;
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
        if (!due && since < 0.0)
        {
            float off = Far(since);
            var way = first.toward.normalized;
            said[2] = place.x;
            said[3] = place.y;
            said[4] = (float)-since * WeatherHereNow.GustRuns;
            said[5] = Mathf.Max(said[5], Shown(since));
            said[6] = way.x;
            said[7] = way.y;
            said[8] = Mathf.Lerp(WeatherHereNow.GustWide, FarWide, off);
            said[9] = Mathf.Lerp(WeatherHereNow.GustRuns * StartingWind.Holds, FarLong, off);
        }
        said[10] = !due && SailorSums.ThrownByGust(StartingWind.GustStrength, since, false) && !she.Low ? 1f : 0f;
        said[11] = StrainSign.MastCreak(she.boat.step.MastStrain);
        said[12] = she.boat.step.MastBroken ? 1f : 0f;
        said[13] = double.IsNaN(first.smallGust) ? -1000f : (float)(time - first.smallGust);
        said[14] = SquallSigns.Light(time, told);
        said[15] = SquallSigns.RibbonBack(time, told);
        said[16] = SquallSigns.RibbonPulled(time, told, she.boat.step.Sail.ApparentWind.magnitude);
        said[17] = SquallSigns.Heard(time, told);
    }
}
