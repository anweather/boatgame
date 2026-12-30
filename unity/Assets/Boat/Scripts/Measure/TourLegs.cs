using System.Collections;
using UnityEngine;

// The scripted run's stretches in their order, the quick run's and the whole one's: where the raft is laid, what the hands hold and which way it goes, each measured by the Probe and written as a line (TourRunner). The clock after the trip is the same whatever the trip took, so the stretches after it start in the same weather.
public sealed class TourLegs
{
    const float LandBreezeAfter = 0.5f, RowedOutTo = 1000f, OverboardBy = 8f, LaidOver = 0.15f;
    const double QuickTripTakes = 351.525, WholeTripTakes = 398.9875, QuickWindGoneFor = 18.325, WholeWindGoneFor = 18.0875;
    const double WindsBeat = 10.0, OnTheBeat = 0.004, Ahead = 20.0, HalfAStep = 0.006;

    readonly TourRunner tour;
    readonly Vector3 up = Vector3.up, wreckWay, homeWay;
    double lag;

    public readonly Probe p = Probe.Instance;
    public readonly Sailor s = Sailor.Mine;
    public readonly Castaway c;
    public readonly Boat raft;

    public TourLegs(TourRunner tour, Castaway c)
    {
        this.tour = tour;
        this.c = c;
        raft = MeasuredRaft.Last(true);
        wreckWay = WayOut(IslandPlan.Wreck(1));
        homeWay = WayOut(IslandPlan.Home(1));
    }

    static Vector3 WayOut(IslandPlan island) => new(island.villageWay.x, 0f, island.villageWay.y);

    public IEnumerator[] Quick(double clock) => new[]
    {
        FirstTrip(), ClockAfterTheTrip(clock + QuickTripTakes, QuickWindGoneFor), AwayFromTheWreck(), StormHoldingOn(),
    };

    public IEnumerator[] Whole(double clock) => new[]
    {
        DownTheBeach(), Own(p.BodyTour), FirstTrip(), ClockAfterTheTrip(clock + WholeTripTakes, WholeWindGoneFor), AwayFromTheWreck(),
        AwayByOar(), AwayUnderSail(), OpenSea(), Own(p.Moor), Own(() => p.Overboard(false, true, OverboardBy)),
        StormHoldingOn(), StormHandsEmpty(), Own(() => p.Overboard(true, true, OverboardBy)), SwimUnderHer(), Own(p.WashedUp), UnderEachSail(),
    };

    public void Clear()
    {
        s.TestTake(null, Vector2.zero);
        s.TestLook(() => null);
        s.TestMove(Vector2.zero);
        s.TestRun(false);
        raft.row = raft.steer = 0f;
    }

    IEnumerator Leg()
    {
        while (!p.Finished) yield return null;
        tour.Line(p.Report());
    }

    IEnumerator Leg(string name, Vector3 way, float seconds)
    {
        p.Begin(name, way);
        p.Hurry(1f, seconds);
        return Leg();
    }

    IEnumerator Own(System.Action stretch)
    {
        Clear();
        stretch();
        yield return Leg();
    }

    void LayAtTheSite()
    {
        var at = c.Site;
        at.y = tour.theSea.HeightAt(at) + LaidOver;
        c.Place(at, Quaternion.LookRotation(wreckWay, up));
    }

    void Facing(Vector3 way)
    {
        var q = Quaternion.LookRotation(way, up);
        raft.Body.rotation = q;
        raft.transform.rotation = q;
    }

    void SailWithTheTiller()
    {
        raft.Sail.set = 1f;
        s.TestTake(Grip.Tiller, Vector2.zero);
    }

    IEnumerator DownTheBeach()
    {
        s.TestLook(() => c.Site + up);
        s.TestHaul();
        p.Begin("1 walk down the beach to the frame", Vector3.zero);
        yield return MeasurerWait.Scaled(8f);
        tour.Line(p.Report());
    }

    IEnumerator FirstTrip()
    {
        Clear();
        lag = GameClock.Now - GameClock.TimeAsDouble;
        c.SkipToRaft();
        LayAtTheSite();
        c.SkipToRaft();
        SailWithTheTiller();
        for (var crossing = new FirstCrossing(tour, this).Play(wreckWay); crossing.MoveNext();) yield return crossing.Current;
        foreach (var after in new[] { Own(p.TieUp), Own(p.NewMast) })
            while (after.MoveNext()) yield return after.Current;
    }

    IEnumerator ClockAfterTheTrip(double afterTrip, double windGoneFor)
    {
        Clear();
        c.StartingWindLetGoAt(afterTrip - windGoneFor);
        while (System.Math.Abs(System.Math.IEEERemainder(GameClock.TimeAsDouble - (afterTrip - lag), WindsBeat)) > OnTheBeat) yield return null;
        GameClock.UseScript(afterTrip - Ahead);
        while (GameClock.Now < afterTrip - HalfAStep) yield return null;
    }

    IEnumerator AwayFromTheWreck()
    {
        Clear();
        LayAtTheSite();
        c.SkipToRaft();
        SailWithTheTiller();
        yield return Leg("2 away from the wreck island under sail", wreckWay, 60f);
    }

    IEnumerator AwayByOar()
    {
        Clear();
        c.SkipToVillage();
        raft.row = 1f;
        s.TestTake(Grip.Tiller, Vector2.zero);
        Facing(homeWay);
        p.Begin("3 away from the village by oar", homeWay);
        p.SteerTo(raft.transform.position + homeWay.normalized * RowedOutTo);
        p.Hurry(1f, 60f);
        yield return Leg();
        p.SteerTo(null);
    }

    IEnumerator AwayUnderSail()
    {
        Clear();
        float dawn = Mathf.Repeat(Pace.Settings[LandAndSeaBreeze.LandBreezeMost] + LandBreezeAfter - tour.theSky.Hour, 24f);
        tour.theSky.ShiftHour(dawn);
        c.SkipToVillage();
        SailWithTheTiller();
        Facing(homeWay);
        yield return Leg("4 away from the village under sail", homeWay, 60f);
        tour.theSky.ShiftHour(-dawn);
    }

    IEnumerator OpenSea()
    {
        Clear();
        c.SkipToSea();
        SailWithTheTiller();
        yield return Leg("5 the open sea before the wind", c.WindToward(CastawayPlaces.StormAt), 45f);
    }

    IEnumerator StormHoldingOn()
    {
        Clear();
        c.SkipToStorm();
        s.TestTake(Grip.Anchor, Vector2.zero);
        yield return Leg("6 the storm, holding on", Vector3.zero, 40f);
    }

    IEnumerator StormHandsEmpty()
    {
        Clear();
        c.SkipToStorm();
        yield return Leg("7 the storm, hands empty", Vector3.zero, 30f);
    }

    IEnumerator SwimUnderHer()
    {
        Clear();
        yield return SwimUnder();
    }

    public IEnumerator SwimUnder()
    {
        c.SkipToSea();
        s.Strand(raft.transform.position + raft.transform.right * 3f - up * 1.5f, 0f);
        s.TestLook(() => raft.transform.position - up * 0.6f);
        s.TestHaul();
        yield return Leg("8 swimming at and under the raft", Vector3.zero, 20f);
    }

    IEnumerator UnderEachSail()
    {
        Clear();
        yield return new SailsCompared(tour, this).Play();
    }
}
