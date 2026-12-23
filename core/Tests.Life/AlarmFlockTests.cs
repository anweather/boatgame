// A roost up in alarm as one flock (experiment #1271, AlarmFlock.cs, -alarm-flock): off, as the game is by default, a frightened bird is on its own ring to the bit as before; on, the whole roost flies one way in one group, off on the side away from the hawk, its turn crossing it from the hawk's side, over the ground all the way, no faster than a frightened bird flies, and every bird is back on its spot when the alarm is over; and every player's flock is the same one, whatever else that player's birds were asked.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable, NUnit.Framework.Property("Alone", "turns the alarm's flock on for a moment, which every bird fixture's plan reads")]
public class AlarmFlockTests
{
    const float HawkHour = 15f, AllHome = 18.35f, Alarmed = 2.2f;

    static List<Colony> Hunted()
    {
        var all = new List<Colony>();
        for (int seed = 1; seed <= 3; seed++)
        {
            var islands = new List<IslandPlan>();
            IslandPlan.Near(seed, World.HomeCentre, 8000f, islands);
            foreach (var island in islands) Colony.Of(island, all);
        }
        Colony.Of(IslandPlan.MakeGrownHome(1), all);
        all.RemoveAll(c => c.hunter == null || c.kind.pirate);
        return all;
    }

    static double Stoop(Colony c, int which) => which * (double)c.hunter.Hunt;

    static Vector3[] Places(Colony c, double clock, bool flock, out float alarm)
    {
        var sums = c.Now(HawkHour, clock, 0f);
        if (flock && sums.alarm > 0f) sums.lap = AlarmFlock.Lap(c, HawkHour, clock);
        alarm = sums.alarm;
        var at = new Vector3[c.count];
        for (int i = 0; i < c.count; i++) at[i] = c.At(i, AllHome, clock, 0f, sums).at;
        return at;
    }

    static float Aligned(Colony c, double clock, bool flock)
    {
        var a = Places(c, clock - 0.05, flock, out _);
        var b = Places(c, clock + 0.05, flock, out _);
        var way = Vector3.zero;
        for (int i = 0; i < a.Length; i++) way += (b[i] - a[i]).normalized;
        return way.magnitude / a.Length;
    }

    static int Groups(Vector3[] at, float link)
    {
        var left = new List<Vector3>(at);
        var reached = new Stack<Vector3>();
        int groups = 0;
        while (left.Count > 0)
        {
            groups++;
            reached.Push(left[0]);
            left.RemoveAt(0);
            while (reached.Count > 0)
            {
                var p = reached.Pop();
                foreach (var q in left)
                    if ((q - p).magnitude < link) reached.Push(q);
                left.RemoveAll(q => (q - p).magnitude < link);
            }
        }
        return groups;
    }

    static Vector3 RingBefore(Colony c, int bird, Vector3 at, double clock, float alarm)
    {
        alarm *= Mathf.SmoothStep(0f, 1f, (260f - new Vector2(at.x - c.roost.x, at.z - c.roost.z).magnitude) / 220f);
        float wide = Mathf.Lerp(10f, 38f, Seeded.Unit(c.seed, bird + 1, 16));
        float turn = (float)(clock * (c.kind.speed * 1.2f / wide) % (Mathf.PI * 2.0)) * (Seeded.Unit(c.seed, bird + 1, 19) < 0.5f ? 1f : -1f) + Seeded.Unit(c.seed, bird + 1, 17) * Mathf.PI * 2f;
        var up = new Vector3(c.roost.x + Mathf.Cos(turn) * wide, c.roost.y + Mathf.Lerp(8f, 30f, Seeded.Unit(c.seed, bird + 1, 18)), c.roost.z + Mathf.Sin(turn) * wide);
        return Vector3.Lerp(at, up, alarm);
    }

    [Test]
    public void TheSampleHoldsSeveralHuntedRoosts() => Assert.That(Hunted().Count, Is.GreaterThanOrEqualTo(5));

    [Test]
    public void OffAFrightenedBirdIsOnItsOwnRingToTheBitAsBefore()
    {
        Assert.That(AlarmFlock.On, Is.False);
        int up = 0;
        foreach (var c in Hunted())
            for (float s = 0.5f; s < 23f; s += 0.5f)
            {
                double clock = Stoop(c, 100) + s;
                var sums = c.Now(HawkHour, clock, 0f);
                Assert.That(sums.lap.flown, Is.False);
                var calm = sums;
                calm.alarm = 0f;
                for (int i = 0; i < c.count; i++)
                {
                    var now = c.At(i, AllHome, clock, 0f, sums);
                    if (now.doing != BirdDoing.Alarmed) continue;
                    up++;
                    var before = RingBefore(c, i, c.At(i, AllHome, clock, 0f, calm).at, clock, sums.alarm);
                    Assert.That((now.at.x, now.at.y, now.at.z), Is.EqualTo((before.x, before.y, before.z)), $"bird {i}, {s} s into the stoop");
                }
            }
        Assert.That(up, Is.GreaterThan(1000));
    }

    [Test]
    public void OnTheColonysSumsHoldTheLapWhileTheAlarmLasts()
    {
        var c = Hunted()[0];
        try
        {
            AlarmFlock.On = true;
            Assert.That(c.Now(HawkHour, Stoop(c, 100) + 5.0, 0f).lap.flown, Is.True);
            Assert.That(c.Now(HawkHour, Stoop(c, 100) + 40.0, 0f).lap.flown, Is.False, "no hawk on the roost, no lap");
            Assert.That(c.Now(HawkHour, Stoop(c, 100) + 5.0, 1f).lap.flown, Is.False, "the hawk keeps home in a storm");
            Assert.That(c.hunter.Now(HawkHour, Stoop(c, 100) + 5.0, 0f).lap.flown, Is.False, "nothing hunts the hawk");
            const float Evening = 17f;
            double clock = Stoop(c, 100) + 5.0;
            var sums = c.Now(Evening, clock, 0f);
            int up = 0;
            for (int i = 0; i < c.count; i++)
            {
                var asked = c.At(i, Evening, clock, 0f);
                Assert.That(asked.at, Is.EqualTo(c.At(i, Evening, clock, 0f, sums).at), "whoever asks for a bird's place gets the flock's");
                if (asked.doing == BirdDoing.Alarmed) up++;
            }
            Assert.That(up, Is.GreaterThan(20));
        }
        finally
        {
            AlarmFlock.On = false;
        }
    }

    [Test]
    public void TheWholeRoostFliesOneWayInOneGroupWhereItsRingsFlyEveryWay()
    {
        foreach (var c in Hunted())
        {
            float rings = 0f, least = 1f;
            for (float s = 2.5f; s <= 16f; s += 0.5f)
            {
                double clock = Stoop(c, 100) + s;
                least = Mathf.Min(least, Aligned(c, clock, true));
                Assert.That(Groups(Places(c, clock, true, out _), 15f), Is.EqualTo(1), $"{c.count} {c.kind.name}s, {s} s into the stoop");
                if (s >= 5f && s <= 9f) rings += Aligned(c, clock, false) / 9f;
            }
            TestContext.Out?.WriteLine($"{c.count} {c.kind.name}s at {c.roost}: aligned at least {least:0.00}, the rings {rings:0.00}");
            Assert.That(least, Is.GreaterThan(0.9f));
            Assert.That(rings, Is.LessThan(0.5f));
        }
    }

    [Test]
    public void ItGoesOffOnTheSideAwayFromTheHawkAndRoundOverTheSeaward()
    {
        int left = 0, right = 0;
        foreach (var c in Hunted())
            for (int q = 100; q < 108; q++)
            {
                double stoop = Stoop(c, q);
                var from = c.hunter.At(0, HawkHour, stoop, 0f).at;
                var sat = Places(c, stoop, true, out _)[0];
                var seaward = new Vector2(c.roost.x - c.island.centre.x, c.roost.z - c.island.centre.y).normalized;
                var side = new Vector2(-seaward.y, seaward.x);
                float hawk = (from.x - c.roost.x) * side.x + (from.z - c.roost.z) * side.y;
                var first = Places(c, stoop + 3.0, true, out _)[0] - sat;
                var half = Places(c, stoop + 7.0, true, out _)[0] - sat;
                Assert.That((first.x * side.x + first.z * side.y) * hawk, Is.LessThan(0f), $"stoop {q} on the {c.count} {c.kind.name}s at {c.roost}");
                Assert.That(half.x * seaward.x + half.z * seaward.y, Is.GreaterThan(AlarmFlock.Radius), $"stoop {q} on the {c.count} {c.kind.name}s at {c.roost}");
                if (hawk < 0f) left++;
                else right++;
            }
        Assert.That(left, Is.GreaterThan(5));
        Assert.That(right, Is.GreaterThan(5));
    }

    [Test]
    public void TheTurnCrossesTheFlockFromTheHawksSide()
    {
        var c = Hunted()[0];
        var lap = AlarmFlock.Lap(c, HawkHour, Stoop(c, 100) + 5.0);
        var rear = c.roost - lap.off * 10f;
        var front = c.roost + lap.off * 10f;
        float Turns(Vector3 spot)
        {
            for (float s = 1.6f; s < 12f; s += 0.01f)
            {
                var a = lap;
                var b = lap;
                a.since = s;
                b.since = s + 0.01f;
                if (Vector3.Angle(AlarmFlock.Place(c, 0, spot, b) - AlarmFlock.Place(c, 0, spot, a), lap.off) > 45f) return s;
            }
            return float.NaN;
        }
        Assert.That(Turns(front) - Turns(rear), Is.EqualTo(20f / AlarmFlock.Crossing).Within(0.03f), "20 m further from the hawk's side turns that much later");
        Assert.That(AlarmFlock.Crossing, Is.InRange(20f, 40f), "a turn crosses real starling flocks at 20 to 40 m/s (Attanasi and others, 2014)");
    }

    [Test]
    public void ItKeepsOverTheGroundWhereTheRingsGoIntoTheHill()
    {
        float flock = float.MaxValue, rings = float.MaxValue;
        foreach (var c in Hunted())
            for (int q = 100; q < 104; q++)
                for (float s = 3f; s <= 14f; s += 0.5f)
                {
                    foreach (var p in Places(c, Stoop(c, q) + s, true, out _)) flock = Mathf.Min(flock, p.y - c.island.Height(new Vector2(p.x, p.z)));
                    foreach (var p in Places(c, Stoop(c, q) + s, false, out _)) rings = Mathf.Min(rings, p.y - c.island.Height(new Vector2(p.x, p.z)));
                }
        TestContext.Out?.WriteLine($"the lowest bird: {flock:0.0} m over the ground on the lap, {rings:0.0} on the rings");
        Assert.That(flock, Is.GreaterThan(1f));
        Assert.That(rings, Is.LessThan(0f));
    }

    [Test]
    public void EveryBirdIsBackOnItsSpotAfterwardsAndNoneOutrunsAFrightenedBird()
    {
        const float Step = 0.05f;
        foreach (var c in Hunted())
        {
            var spots = Places(c, Stoop(c, 100) - 1.0, true, out _);
            var was = spots;
            float fastest = 0f;
            for (int k = 0; k * Step < 25f; k++)
            {
                var now = Places(c, Stoop(c, 100) - 1.0 + k * (double)Step, true, out _);
                for (int i = 0; i < c.count; i++) fastest = Mathf.Max(fastest, (now[i] - was[i]).magnitude / Step);
                was = now;
            }
            TestContext.Out?.WriteLine($"{c.count} {c.kind.name}s: at most {fastest:0.0} m/s");
            Assert.That(fastest, Is.LessThan(c.kind.speed * Alarmed));
            Assert.That(was, Is.EqualTo(spots));
        }
    }

    [Test]
    public void TwoPlayersSeeTheSameFlockWhateverElseTheirBirdsWereAsked()
    {
        double clock = 0.0;
        List<Vector3[]> See()
        {
            var seen = new List<Vector3[]>();
            foreach (var c in Hunted()) seen.Add(Places(c, Stoop(c, 200) + 6.25, true, out _));
            return seen;
        }
        var one = See();
        Colony.Forget();
        var others = Hunted();
        others.Reverse();
        foreach (var c in others)
            for (clock = 0.0; clock < 400.0; clock += 37.0) Places(c, clock, true, out _);
        var two = See();
        Assert.That(two.Count, Is.EqualTo(one.Count));
        for (int k = 0; k < one.Count; k++) Assert.That(two[k], Is.EqualTo(one[k]));
    }

    [Test]
    public void ABirdOnItsWayHomeJoinsNoFasterThanItJoinedTheRings()
    {
        bool was = Colony.hourStandsStill;
        try
        {
            Colony.hourStandsStill = false;
            var c = Hunted()[0];
            float flock = 0f, rings = 0f;
            int joining = 0;
            const float Step = 0.1f;
            for (int q = 1; q < 40; q++)
                for (int i = 0; i < c.count; i++)
                {
                    BirdAt a = default, b = default;
                    for (int k = 0; k * Step < 24f; k++)
                    {
                        double clock = Stoop(c, q) + k * (double)Step;
                        float hour = Pace.Settings.HourAt(clock, 0f);
                        var sums = c.Now(hour, clock, 0f);
                        var ring = c.At(i, hour, clock, 0f, sums);
                        if (sums.alarm > 0f) sums.lap = AlarmFlock.Lap(c, hour, clock);
                        var lap = c.At(i, hour, clock, 0f, sums);
                        if (k > 0 && lap.doing == BirdDoing.Alarmed && a.doing == BirdDoing.Alarmed)
                        {
                            joining++;
                            flock = Mathf.Max(flock, (lap.at - a.at).magnitude / Step);
                            rings = Mathf.Max(rings, (ring.at - b.at).magnitude / Step);
                        }
                        a = lap;
                        b = ring;
                    }
                }
            TestContext.Out?.WriteLine($"a place moves at most {flock:0.0} m/s to and in the flock, {rings:0.0} to and on the rings");
            Assert.That(joining, Is.GreaterThan(1000));
            Assert.That(flock, Is.LessThan(rings * 1.1f));
        }
        finally
        {
            Colony.hourStandsStill = was;
        }
    }
}
