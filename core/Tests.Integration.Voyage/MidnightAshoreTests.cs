// The night the village comes ashore inside the Evening Door, stepped over midnight (WholeWay, NewHomeAlive): the day is made anew there, and whoever walks at that moment goes on where they were. The evening is laid at several hours, for who walks at midnight goes by when the ship came.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class MidnightAshoreTests
{
    const float Step = 0.2f, Fastest = 3.2f;
    const double Begins = 193232.15, Sailed = 7560.0, Until = 20.0;

    static List<string> Hops(double later)
    {
        var w = new WholeWay(5, PlayedVoyage.Laid, PlayedVoyage.Rows, PlayedVoyage.Frames, Begins, EveningDoorPlace.Centre) { singers = 3 };
        while (double.IsInfinity(w.sails) || w.world < w.sails) w.Step(Step);
        (w.world, w.sails) = (w.world + Sailed + later - WholeWay.AtSea, w.sails + Sailed + later - WholeWay.AtSea);
        while (w.told.Count(CarriedAt.Home) < CarryPlan.People) w.Step(Step);
        double midnight = (System.Math.Floor(w.world / WholeWay.Day) + 1.0) * WholeWay.Day;
        while (w.world < midnight - 1.0) w.Step(Step);
        var hops = new List<string>();
        var was = new Vector3?[CarryPlan.Everybody];
        for (; w.world < midnight + Until; w.Step(Step))
            for (int i = 0; i < CarryPlan.People + w.singers; i++)
            {
                var n = w.Now(i);
                if (n.seen && was[i] is { } from && (n.at - from).magnitude > Fastest * Step + 0.22f) hops.Add($"{later:0} s later, {w.world - midnight:0.0} s after midnight: person {i} hops {(n.at - from).magnitude:0.00} m, {n.act.name}");
                was[i] = n.seen ? n.at : null;
            }
        return hops;
    }

    static LivePerson Walker(int who, float from, float to, float x0, float x1)
    {
        var p = new LivePerson { index = who };
        p.stays.Add(new LiveStay { from = from, to = to, path = new[] { new Vector3(x0, 0f, 0f), new Vector3(x1, 0f, 0f) }, along = new[] { 0f, Mathf.Abs(x1 - x0) }, going = "walking" });
        return p;
    }

    [TestCase(990f), TestCase(-10f)]
    public void AWalkOverMidnightIsLeftAsItIsLaidAndTheOtherGoesRoundIt(float from)
    {
        LivePerson late = Walker(0, from, from + 20f, 0f, 25f), other = Walker(1, from > 0f ? 985f : 1f, from > 0f ? 998f : 14f, 25f, 0f);
        NewHomeApart.Lay(new List<LivePerson> { late, other }, 1000f, _ => true, _ => 0f);
        var s = late.stays.Single();
        Assert.AreEqual((from, from + 20f, 2), (s.from, s.to, s.path.Length));
        Assert.Greater(other.stays.Single().path.Max(p => Mathf.Abs(p.z)), 0.3f);
    }

    [Test, Category("Long")]
    public void WhoWalksAtMidnightGoesOnWhereTheyWere() => Assert.IsEmpty(Hops(0.0));

    [Test, Category("Long")]
    public void WhoWalksAtMidnightGoesOnWhereTheyWereWheneverTheShipCame() => Assert.IsEmpty(Enumerable.Range(-6, 18).SelectMany(k => Hops(k * 20.0)));
}
