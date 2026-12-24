// The roosts from 17:30 to 6:00 (#1673), seeds 1 to 5: the birds' own bodies (Flocks), flown as Birds flies them over the home island and the islands near it, are never under the ground or the water, and through the night every one sits on a perch, but for one bird on seeds 1 and 4 that the home's ridge brings 1.7 m short of its own (found by #1023, not mended).
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable, NUnit.Framework.Property("Alone", "sets the pace's day length and whether the hour stands still, which every bird reads")]
public class RoostAtNightTests
{
    const float From = 17.5f, Until = 30f, Asleep = 19f, Wakes = 29f, Frame = 1f / 30f, InSight = 1500f, Near = 6500f, OnThePerch = 0.5f, FastestRise = 1.2f;

    static void InADayOfTwentyMinutes(System.Action run)
    {
        var was = Pace.Settings;
        bool stood = Colony.hourStandsStill;
        try
        {
            var day = was;
            day.dayMinutes = 20f;
            Pace.Use(day);
            Colony.hourStandsStill = false;
            run();
        }
        finally
        {
            Pace.Use(was);
            Colony.hourStandsStill = stood;
        }
    }

    static List<Vector3> Roosts(int seed)
    {
        var all = new List<Colony>();
        Colony.Near(seed, World.HomeCentre, Near, all, new List<IslandPlan>());
        var roosts = new List<Vector3>();
        foreach (var c in all)
            if (!roosts.Exists(r => (r - c.roost).magnitude < InSight * 0.5f)) roosts.Add(c.roost);
        return roosts;
    }

    static float PerchAway(Flocks.Flock flock, int bird)
    {
        float nearest = float.MaxValue;
        for (int spot = 0; spot < flock.colony.count; spot++)
            nearest = Mathf.Min(nearest, (flock.colony.At(spot, 2f, 0.0, 0f).at - flock.at[bird]).magnitude);
        return nearest;
    }

    [Test]
    public void EveryBirdIsOverTheGroundAndSleepsOnAPerch([Values(1, 2, 3, 4, 5)] int seed) => InADayOfTwentyMinutes(() =>
    {
        int birds = 0, held = 0, under = 0, looked = 0;
        float furthest = 0f, deepest = 0f, rise = 0f;
        foreach (var roost in Roosts(seed))
        {
            var flocks = new Flocks(_ => 0f, (_, _) => { });
            var eye = roost + Vector3.up * 2f;
            float look = 0f;
            int second = -1;
            var were = new Dictionary<(int, int), float>();
            bool night = false;
            for (double clock = From * Colony.Hour; clock < Until * Colony.Hour; clock += Frame)
            {
                float hours = (float)(clock / Colony.Hour), hour = hours % 24f;
                if (clock >= look)
                {
                    look = (float)clock + 2f;
                    flocks.Look(seed, new Vector2(eye.x, eye.z), InSight, hour, clock);
                }
                flocks.Fly(eye, InSight, 0f, hour, clock, Frame);
                foreach (var f in flocks.All)
                    for (int i = 0; i < f.colony.count; i++)
                    {
                        if (f.live[i] && were.TryGetValue((f.colony.seed, i), out float y)) rise = Mathf.Max(rise, f.at[i].y - y);
                        if (f.live[i]) were[(f.colony.seed, i)] = f.at[i].y; else were.Remove((f.colony.seed, i));
                    }
                if ((int)(clock * 2.0) == second) continue;
                second = (int)(clock * 2.0);
                bool asleep = !night && hours > Asleep;
                foreach (var flock in flocks.All)
                    for (int i = 0; i < flock.colony.count; i++)
                    {
                        if (!flock.live[i]) continue;
                        looked++;
                        var at = flock.at[i];
                        float over = at.y - Mathf.Max(flock.colony.island.Height(new Vector2(at.x, at.z)), 0f);
                        if (over < 0f) under++;
                        deepest = Mathf.Min(deepest, over);
                        if (!asleep) continue;
                        birds++;
                        float away = PerchAway(flock, i);
                        furthest = Mathf.Max(furthest, away);
                        if (away > OnThePerch || !flock.perched[i]) held++;
                    }
                night |= asleep;
                if (night && hours < Wakes) clock = Wakes * Colony.Hour;
            }
        }
        TestContext.Out?.WriteLine($"seed {seed}: {birds} birds asleep, {held} of them off their perches, the furthest {furthest:0.0} m; under the ground {under} of {looked} looks, the deepest {-deepest:0.0} m; the most risen in a frame {rise:0.00} m");
        Assert.That(birds, Is.GreaterThan(50));
        Assert.That(held, Is.LessThanOrEqualTo(1), "birds held off their perches");
        Assert.That(furthest, Is.LessThan(2f), "and none far from its own");
        Assert.That(under, Is.Zero, "looks at a bird under the ground or the water");
        Assert.That(rise, Is.LessThan(FastestRise), "a bird climbs a hill, it does not jump up it");
    });

    [Test]
    public void APerchABiggerBirdHasIsGivenUpForAFreeOne([Values(1, 2, 3, 4, 5)] int seed)
    {
        var all = new List<Colony>();
        Colony.Near(seed, World.HomeCentre, Near, all, new List<IslandPlan>());
        int asked = 0;
        foreach (var small in all)
            foreach (var big in all)
            {
                if (small.island != big.island || big.kind.span <= small.kind.span) continue;
                for (int i = 0; i < small.count; i++)
                    for (int j = 0; j < big.count; j++)
                    {
                        Vector3 a = small.At(i, 2f, 0.0, 0f).at, b = big.At(j, 2f, 0.0, 0f).at;
                        asked++;
                        Assert.That(new Vector2(a.x - b.x, a.z - b.z).magnitude, Is.GreaterThanOrEqualTo((small.kind.span + big.kind.span) * 0.5f - 1e-3f), $"{small.kind.name} {i} beside {big.kind.name} {j}");
                    }
            }
        Assert.That(asked, Is.GreaterThan(50));
    }
}
