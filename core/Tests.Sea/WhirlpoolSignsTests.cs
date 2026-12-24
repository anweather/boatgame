// A whirlpool's signs as drawn and heard (B162's Unity half): the foam's turning follows the water's strength, the roar is heard before the pull is felt, and what the sea's shader is handed is the nearest few, the same on every machine.
using NUnit.Framework;
using UnityEngine;

public class WhirlpoolSignsTests
{
    static Whirlpool Pool() => new Whirlpool { centre = new Vector2(500f, -300f), turning = -1f, phase = 0.25f };

    [Test]
    public void TheTurnedTimeIsTheStrengthSummedOverTime()
    {
        var pool = Pool();
        double from = 1234.5, to = from + 2.7 * Whirlpool.Period, sum = 0.0;
        const int steps = 200000;
        double dt = (to - from) / steps;
        for (int i = 0; i < steps; i++) sum += pool.Strength(from + (i + 0.5) * dt) * dt;
        Assert.That(pool.Turned(to) - pool.Turned(from), Is.EqualTo(sum).Within(sum * 1e-5));
    }

    [Test]
    public void TheFoamTurnsFasterNearTheStrongestAndTheWayTheWaterDoes()
    {
        var pool = Pool();
        double peak = pool.NextPeak(0.0), slack = peak - 0.5 * Whirlpool.Period;
        float AtPeak() => Mathf.DeltaAngle(pool.Spin(peak) * Mathf.Rad2Deg, pool.Spin(peak + 5.0) * Mathf.Rad2Deg);
        float AtSlack() => Mathf.DeltaAngle(pool.Spin(slack) * Mathf.Rad2Deg, pool.Spin(slack + 5.0) * Mathf.Rad2Deg);
        Assert.That(AtPeak(), Is.LessThan(0f));
        Assert.That(Mathf.Abs(AtPeak()), Is.GreaterThan(5f * Mathf.Abs(AtSlack())));
        Assert.That(Mathf.Abs(AtPeak()) * Mathf.Deg2Rad / 5f, Is.EqualTo(Whirlpool.DrawnTurnRate).Within(0.002f));
    }

    [Test]
    public void TheSpinStaysSmallAndSteadyLateInTheWorld()
    {
        var pool = Pool();
        double late = 3.0e7;
        float a = pool.Spin(late), b = pool.Spin(late + 0.1);
        Assert.That(Mathf.Abs(a), Is.LessThanOrEqualTo(2f * Mathf.PI));
        Assert.That(Mathf.Abs(Mathf.DeltaAngle(a * Mathf.Rad2Deg, b * Mathf.Rad2Deg)), Is.LessThan(1f));
    }

    [Test]
    public void TheRoarIsHeardBeforeThePullIsFelt()
    {
        var pool = Pool();
        double peak = pool.NextPeak(0.0);
        var ear = pool.centre + new Vector2(Whirlpool.Reach + 200f, 0f);
        Assert.That(pool.Flow(ear, peak).magnitude, Is.EqualTo(0f));
        Assert.That(pool.Heard(Whirlpool.Reach + 200f, peak), Is.GreaterThan(0.2f));
        Assert.That(pool.Heard(Whirlpool.Reach + Whirlpool.HeardBeyond + 1f, peak), Is.EqualTo(0f));
        Assert.That(pool.Heard(10f, peak), Is.GreaterThan(pool.Heard(10f, peak - 0.5 * Whirlpool.Period)));
        Assert.That(pool.Heard(300f, peak - Whirlpool.FoamLead), Is.GreaterThan(pool.Heard(300f, peak + Whirlpool.FoamLead)));
    }

    [Test]
    public void TheShaderIsHandedTheNearestFewAcrossTheSeam()
    {
        var overTheSeam = new Whirlpool { centre = new Vector2(World.East - 100f, 0f), turning = 1f };
        var ahead = new Whirlpool { centre = new Vector2(World.West + 300f, 50f), turning = -1f };
        var gone = new Whirlpool { centre = new Vector2(World.West + 9000f, 0f), turning = 1f };
        var waters = new WhirlpoolWaters(gone, overTheSeam, ahead);
        var places = new Vector4[4];
        var more = new Vector4[4];
        var eye = new Vector2(World.West + 50f, 0f);
        int n = waters.Drawn(eye, 100.0, places, more);
        Assert.That(n, Is.EqualTo(2));
        Assert.That(places[0].x, Is.EqualTo(World.West - 100f).Within(0.01f));
        Assert.That(places[0].w, Is.EqualTo(overTheSeam.FoamReach(100.0)));
        Assert.That(more[0].z, Is.EqualTo(Whirlpool.DipMost * overTheSeam.Strength(100.0)));
        Assert.That(places[1].z, Is.EqualTo(-1f));
        Assert.That(new Vector2(places[1].x, places[1].y), Is.EqualTo(ahead.centre));
        Assert.That(places[2], Is.EqualTo(Vector4.zero));
    }

    [Test]
    public void TheRoarComesFromTheWhirlpoolAtEveryHourAndAcrossTheSeam()
    {
        foreach (float x in new[] { 500f, World.East - 100f, World.West + 100f })
            for (int hour = 0; hour < 12; hour++)
            {
                float turn = hour * 30f * Mathf.Deg2Rad;
                var ear = new Vector2(x, -300f);
                var middle = ear + new Vector2(Mathf.Sin(turn), Mathf.Cos(turn)) * 400f;
                var pool = new Whirlpool { centre = World.Wrap(middle), phase = 0.25f };
                var farther = new Whirlpool { centre = World.Wrap(ear - (middle - ear) * 1.5f), phase = 0.25f };
                double peak = pool.NextPeak(0.0);
                var waters = new WhirlpoolWaters(farther, pool);
                float heard = waters.Heard(ear, peak, out var from);
                Assert.That(heard, Is.EqualTo(waters.Heard(ear, peak)));
                Assert.That(heard, Is.EqualTo(pool.Heard(World.Distance(pool.centre, ear), peak)));
                var at = HeardFrom.Place(new Vector3(ear.x, 2f, ear.y), new Vector3(from.x, 0f, from.y));
                float bearing = Mathf.Atan2(at.x - ear.x, at.z - ear.y) * Mathf.Rad2Deg;
                Assert.That(Mathf.Abs(Mathf.DeltaAngle(bearing, hour * 30f)), Is.LessThan(0.1f), $"{hour} o'clock from x {x}");
            }
    }

    [Test]
    public void OfTwoAsLoudTheNearerIsHeardFromWhicheverComesFirst()
    {
        var near = new Whirlpool { centre = new Vector2(100f, 0f), phase = 0.25f };
        var far = new Whirlpool { centre = new Vector2(-200f, 0f), phase = 0.25f };
        double peak = near.NextPeak(0.0);
        foreach (var waters in new[] { new WhirlpoolWaters(near, far), new WhirlpoolWaters(far, near) })
        {
            waters.Heard(Vector2.zero, peak, out var from);
            Assert.That(from, Is.EqualTo(near.centre));
        }
    }
}
