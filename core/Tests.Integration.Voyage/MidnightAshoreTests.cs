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

    [Test]
    public void WhoWalksAtMidnightGoesOnWhereTheyWere() => Assert.IsEmpty(Hops(0.0));

    [Test, Category("Long")]
    public void WhoWalksAtMidnightGoesOnWhereTheyWereWheneverTheShipCame() => Assert.IsEmpty(Enumerable.Range(-6, 18).SelectMany(k => Hops(k * 20.0)));
}
