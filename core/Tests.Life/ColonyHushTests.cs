// A colony hushed as the giant bird's shadow comes (K43): from the silence on no bird near the island calls or goes up, by the flat moment each lies on its own place, not one moves until the birds rise, then each is back at its round; no bird is ever moved faster than twice and a half its own flight, one out over the fish stays there, and a colony with no hush is as it was.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable, NUnit.Framework.Property("Alone", "sets the pace's day length and whether the hour stands still, which every bird reads")]
public class ColonyHushTests
{
    static readonly double[] Begins = { 260.0, 420.0, 505.0 };

    static void Running(System.Action<List<Colony>> run)
    {
        var was = Pace.Settings;
        bool held = Colony.hourStandsStill;
        try
        {
            var day = was;
            day.dayMinutes = 20f;
            Pace.Use(day);
            Colony.hourStandsStill = false;
            var all = new List<Colony>();
            Colony.Near(1, Vector2.zero, 6000f, all, new List<IslandPlan>());
            run(all.Take(12).ToList());
        }
        finally
        {
            Pace.Use(was);
            Colony.hourStandsStill = held;
        }
    }

    static float Hour(double clock) => Pace.Settings.HourAt(clock, 0f);

    static ColonyHush HushAt(double t) => new() { silent = t, flat = t + 20.0, rises = t + 130.0 };

    static bool Near(Colony c, BirdAt b) => (b.at - c.roost).magnitude < 60f;

    [Test]
    public void EveryBirdOfTheIslandFallsSilentThenLiesFlatUntilTheyRise() => Running(all =>
    {
        int flat = 0, away = 0;
        foreach (var c in all)
            foreach (double t in Begins)
                for (int i = 0; i < c.count; i++)
                {
                    var hush = HushAt(t);
                    BirdAt At(double clock) => c.At(i, Hour(clock), clock, 0f, c.Now(Hour(clock), clock, 0f, null, hush));
                    var first = At(hush.flat);
                    if (first.doing != BirdDoing.Flat)
                    {
                        away++;
                        continue;
                    }
                    flat++;
                    for (double s = 0.0; s < 110.0; s += 5.0)
                    {
                        var b = At(hush.flat + s);
                        Assert.AreEqual(BirdDoing.Flat, b.doing);
                        Assert.IsTrue(b.perched);
                        Assert.AreEqual(0f, (b.at - first.at).magnitude, 1e-3f, "it does not stir");
                        Assert.IsTrue(Near(c, b), "it lies on the island");
                    }
                    for (double s = 0.5; s < 20.0; s += 4.0) Assert.AreEqual(BirdDoing.Silent, At(t + s).doing);
                    double later = hush.rises + 240.0;
                    var back = c.At(i, Hour(later), later, 0f);
                    Assert.AreEqual(0f, (At(later).at - back.at).magnitude, 1e-3f, "back at its round");
                }
        Assert.Greater(flat, 100);
        Assert.Greater(away, 0, "some are out over the fish");
        System.Console.WriteLine($"{flat} birds lay flat, {away} were away");
    });

    [Test]
    public void NoBirdJumpsAsTheHushComesAndGoes() => Running(all =>
    {
        float worst = 0f;
        foreach (var c in all)
            foreach (double t in Begins)
                for (int i = 0; i < c.count; i++)
                {
                    var hush = HushAt(t);
                    Vector3 last = default, plain = default;
                    for (double clock = t - 2.0; clock < hush.rises + 200.0; clock += 0.25)
                    {
                        var at = c.At(i, Hour(clock), clock, 0f, c.Now(Hour(clock), clock, 0f, null, hush)).at;
                        var own = c.At(i, Hour(clock), clock, 0f, new ColonyNow { ground = c.Now(Hour(clock), clock, 0f).ground }).at;
                        float usual = (own - plain).magnitude, step = (at - last).magnitude;
                        if (clock > t - 2.0 && c.hunter == null) worst = Mathf.Max(worst, (step - usual) / 0.25f / c.kind.speed);
                        last = at;
                        plain = own;
                    }
                }
        System.Console.WriteLine($"fastest past its own round: {worst:0.00} times its flight");
        Assert.Less(worst, 2.5f);
    });

    [Test]
    public void AColonyWithNoHushIsAsItWas() => Running(all =>
    {
        foreach (var c in all)
            for (int i = 0; i < c.count; i++)
            {
                var a = c.At(i, 12f, 300.0, 0f);
                var b = c.At(i, 12f, 300.0, 0f, c.Now(12f, 300.0, 0f, null, HushAt(900.0)));
                Assert.AreEqual(a.at, b.at);
                Assert.AreEqual(a.doing, b.doing);
            }
    });
}
