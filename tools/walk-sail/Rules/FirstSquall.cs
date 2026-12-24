using UnityEngine;

// The squall that takes everybody's first mast, watched over the page's raft as Castaway watches it over the game's: 120 m from the dock's head it is told, eight seconds later it strikes (StartingWind), and the dark band on the water runs up from behind (WeatherHereNow.SquallOf). What tells of it before is the game's own rule too (SquallSigns, there behind -first-squall-warns): the small gust 240 m out that runs on ahead, the light, the wind that drops, the ribbon on the mast, the sound. The mast breaks by its own strain; one in nine held with the sail up (a lucky heading), so what still stands three seconds in goes too, and only a sail let go is spared. Whoever holds nothing is thrown into the sea (SailorSums).
public sealed class FirstSquall
{
    public const int Told = 18;
    const float Forgotten = 30f, TakesBy = StartingWind.Holds * 0.75f, Gathered = 0.22f;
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

    public void Step(Afloat she)
    {
        var sail = she.boat.step.Sail;
        if (she.boat.step.MastBroken) sail.set = Mathf.MoveTowards(sail.set, Gathered, Afloat.Step * 0.5f);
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
            if (StartingWind.Comes(far))
            {
                due = false;
                first.gustStrikes = she.boat.time + StartingWind.Warns;
                place = StartingWind.StrikesAt(at, going);
            }
        }
        if (!due && she.boat.step.tied && she.boat.time > first.gustStrikes + Forgotten)
        {
            over = true;
            she.weather.windStrength = breeze;
            return;
        }
        double since = she.boat.time - first.gustStrikes;
        if (since >= TakesBy && since < StartingWind.Holds && !she.boat.step.MastBroken && !she.boat.step.Sail.SheetParted) she.boat.step.BreakMast();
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
        said[10] = !due && SailorSums.ThrownByGust(StartingWind.GustStrength, since, false) ? 1f : 0f;
        said[11] = StrainSign.MastCreak(she.boat.step.MastStrain);
        said[12] = she.boat.step.MastBroken ? 1f : 0f;
        said[13] = double.IsNaN(first.smallGust) ? -1000f : (float)(time - first.smallGust);
        said[14] = SquallSigns.Light(time, told);
        said[15] = SquallSigns.RibbonBack(time, told);
        said[16] = SquallSigns.RibbonPulled(time, told, she.boat.step.Sail.ApparentWind.magnitude);
        said[17] = SquallSigns.Heard(time, told);
    }
}
