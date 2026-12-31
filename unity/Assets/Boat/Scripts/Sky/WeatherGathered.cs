using System.Threading.Tasks;
using UnityEngine;

// The weather's systems round the view gathered on a worker (#1647): WeatherCells.Now walks every storm of the wide sea that could be near, five to nine thousandths of a second in a build, and the sky asks for it twice a second. Begun when the sky is due and landed a frame or two later, it is what WeatherCells.Now gives for the moment and the place it was begun for, to the bit. The same worker plans the calms and the fog banks the wind there will ask for, now, a little way on and a little later, so that no frame waits while one is planned (tens of thousandths of a second each). Asked for something else meanwhile (a save loaded, a place far off, the pace changed) it is no use, and Gathers says so.
public sealed class WeatherGathered
{
    public const double SecondsOff = 30.0;
    public const float MetresOff = 500f, PlansWithin = 600f, PlansAheadSeconds = 120f;
    static readonly float[] CalmsAt = { -520f, -320f, -160f, 160f, 320f };

    readonly WeatherCells.Systems own = new();
    Task working;
    int seed;
    float hourShift;
    double off = SecondsOff;
    PaceSettings pace;

    public double Weather { get; private set; }
    public Vector2 At { get; private set; }
    public bool Begun => working != null;
    public bool Done => working != null && working.IsCompleted;

    public void Begin(int seed, double weather, PaceSettings pace, Vector2 at, float hourShift, Vector2[] windAskedAt = null)
    {
        working?.Wait();
        this.seed = seed;
        this.pace = pace;
        this.hourShift = hourShift;
        Weather = weather;
        At = at;
        float ahead = PlansAway.AheadSeconds - PlansAway.AheadAtRest;
        off = SecondsOff * PlansAway.Runs;
        working = Task.Run(() =>
        {
            WeatherCells.Now(seed, weather, pace, at, own, hourShift: hourShift);
            Plan(seed, weather, pace, at, hourShift);
            Plan(seed, weather + (PlansAheadSeconds + ahead) * pace.weatherPace, pace, at, hourShift);
            PlanCalms(seed, weather, pace, at, hourShift, windAskedAt);
        });
    }

    public static void PlanCalms(int seed, double weather, PaceSettings pace, Vector2 at, float hourShift, Vector2[] windAskedAt)
    {
        foreach (float seconds in CalmsAt) Calm.PlanAround(seed, at, weather + seconds * pace.weatherPace, pace, PlansWithin, hourShift);
        foreach (var place in windAskedAt ?? System.Array.Empty<Vector2>()) Calm.Regional(seed, place, weather, pace, hourShift);
    }

    static void Plan(int seed, double weather, PaceSettings pace, Vector2 at, float hourShift)
    {
        Calm.PlanAround(seed, at, weather, pace, PlansWithin, hourShift);
        Fog.PlanAround(seed, at, weather, pace, PlansWithin, hourShift);
    }

    public bool Gathers(int seed, double weather, PaceSettings pace, Vector2 at, float hourShift) =>
        Begun && seed == this.seed && hourShift == this.hourShift && System.Math.Abs(weather - Weather) <= System.Math.Max(off, SecondsOff * PlansAway.Runs) && (at - At).sqrMagnitude <= MetresOff * MetresOff && pace.Equals(this.pace);

    public void Land(WeatherCells.Systems into)
    {
        var done = working;
        working = null;
        done.Wait();
        into.CopyFrom(own);
    }

    public void Forget()
    {
        if (Done) working = null;
    }
}
