using System.Collections;
using System.Globalization;
using UnityEngine;

// The scripted run's 9: the first crossing under sail to the village's dock, by oar once the gust breaks the mast (at the rowing place with -tour-row-hands); with -tour-lower-sail <s> the sail is lowered that long into the warning sign and raised after the gust. It says where the sign, the gust and the breaking came, and the hour of landing.
public sealed class FirstCrossing
{
    const string LowerFlag = "-tour-lower-sail", RowHandsFlag = "-tour-row-hands";
    const float RaisedAfter = 1f, LandedWithin = 10f;

    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    readonly TourRunner tour;
    readonly Probe p;
    readonly Sailor s;
    readonly Castaway c;
    readonly Boat raft;
    float lowerAt;
    bool rowHands, lowered, raised, tookOars;

    public FirstCrossing(TourRunner tour, TourLegs with)
    {
        this.tour = tour;
        (p, s, c, raft) = (with.p, with.s, with.c, with.raft);
    }

    public IEnumerator Play(Vector3 way)
    {
        p.Begin("9 the first crossing", way);
        double from = GameClock.World;
        p.ArriveWithin = LandedWithin;
        p.SteerTo(Village.Instance.DockHead);
        p.Hurry(1f, 2400f);
        lowerAt = SwitchValue.Number(LowerFlag, -1f);
        rowHands = CommandLine.Has(RowHandsFlag);
        while (!p.Finished)
        {
            if (raft.Rig.MastBroken) Row();
            if (lowerAt >= 0f && !double.IsNaN(c.GustStrikes)) SpareTheMast();
            yield return null;
        }
        double arrived = GameClock.World;
        if (tookOars) s.TestLetGo();
        p.SteerTo(null);
        p.ArriveWithin = ProbeHelm.ArriveWithinUsually;
        tour.Line(p.Report() + Gust(from, arrived) + Landed(from, arrived));
    }

    void Row()
    {
        if (!rowHands) raft.row = 1f;
        if (!rowHands || tookOars) return;
        tookOars = true;
        s.TestLetGo();
        s.TestTake(null, Vector2.zero);
        if (s.TestTakeTheOars()) s.TestMove(new Vector2(0f, 1f));
        Debug.Log(string.Format(Inv, "TOUR the mast broke: the oars taken at the rowing place in one deed, {0}", s.AtTheOars ? "both held" : "NOT both held"));
    }

    void SpareTheMast()
    {
        if (!lowered && GameClock.World >= c.GustStrikes - Sky.GustWarns + lowerAt)
        {
            lowered = true;
            raft.Sail.set = 0f;
            Debug.Log(string.Format(Inv, "TOUR the sail lowered {0:0.0} s into the warning sign, at {1:0.00} s of the world's clock", lowerAt, GameClock.World));
        }
        if (lowered && !raised && !raft.Rig.MastBroken && GameClock.World >= c.GustStrikes + Sky.GustHolds + RaisedAfter)
        {
            raised = true;
            raft.Sail.set = 1f;
            Debug.Log(string.Format(Inv, "TOUR the sail raised again at {0:0.00} s of the world's clock", GameClock.World));
        }
    }

    string Gust(double from, double arrived)
    {
        if (c.SignFrom < 0f) return " | no gust";
        string said = string.Format(Inv, " | the warning sign {0:0.0} m from the dock's head, the gust {1:0.0} m", c.SignFrom, c.StruckFrom);
        if (double.IsNaN(c.MastBrokeAt)) return said + ", the mast held";
        double into = c.MastBrokeAt - from;
        return said + string.Format(Inv, ", the mast broke {0:0.0} m, {1:0} min {2:00} s into the trip; within 10 m of the dock's head {3:0} s after it broke",
            c.MastBrokeFrom, (int)into / 60, (int)into % 60, arrived - c.MastBrokeAt);
    }

    static string Landed(double from, double arrived)
    {
        var sky = SkyInScene.Handed;
        if (!sky.Here) return "";
        float landed = sky.HourAt(arrived, sky.PlaceHere), sunUp = Mathf.Asin(Sky.SunDirection(landed, sky.Latitude).y) * Mathf.Rad2Deg;
        return string.Format(Inv, " | set out at {0}, landed at {1}, the sun {2:0} deg up", Clock(sky.HourAt(from, sky.PlaceHere)), Clock(landed), sunUp);
    }

    static string Clock(float hour)
    {
        int minutes = Mathf.RoundToInt(hour * 60f) % (24 * 60);
        return $"{minutes / 60:00}:{minutes % 60:00}";
    }
}
