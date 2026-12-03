// The trees' sway in the wind (B165, B177, SwayPlan): still in a calm, climbing clearly with the wind's level (the trunk's lean and swing, the frond's sweep to leeward and its flutter, printed a level a line), every frond on the lee side of its crown in a gale whichever way it grew, the same for the same clock and wind wherever it is worked out, smooth through the phases' wrap, and the shares the shapes give their vertices (the foot never moves, the top the most, a frond's tip more than its base).
using NUnit.Framework;
using UnityEngine;

public class SwayPlanTests
{
    static readonly Vector3 Downwind = new Vector3(1f, 0f, 0f), Up = Vector3.up, CrownAt = new Vector3(0f, 10f, 0f);
    static readonly Vector4 Top = SwayPlan.Vertex(10f, 10f, 0f, 0f, 0f), Tip = SwayPlan.Vertex(10f, 10f, 1f, 1.3f, 4f);
    static Vector4 CrownFor(Vector3 tip) => SwayPlan.Crown(CrownAt, Mathf.Atan2(tip.z - CrownAt.z, tip.x - CrownAt.x));

    static float Most(float speed, Vector4 sway, Vector3 at, Vector4 crown)
    {
        float most = 0f;
        for (int i = 0; i < 400; i++)
        {
            var n = SwayPlan.At(1000.0 + i * 0.05, speed);
            most = Mathf.Max(most, (SwayPlan.Moved(at, sway, crown, Downwind, Up, 1f, n, 0.7f) - at).magnitude);
        }
        return most;
    }

    static float Most(float speed, Vector4 sway) => Most(speed, sway, Vector3.zero, SwayPlan.NoCrown);

    static (float least, float most) Swing(float speed, Vector4 sway, Vector3 at, Vector4 crown)
    {
        float least = float.MaxValue, most = float.MinValue;
        for (int i = 0; i < 400; i++)
        {
            var n = SwayPlan.At(1000.0 + i * 0.05, speed);
            float x = Vector3.Dot(SwayPlan.Moved(at, sway, crown, Downwind, Up, 1f, n, 0.7f) - at, Downwind);
            least = Mathf.Min(least, x);
            most = Mathf.Max(most, x);
        }
        return (least, most);
    }

    static Vector3 Upwind(float way) => CrownAt + new Vector3(-Mathf.Cos(way), -0.3f, Mathf.Sin(way)) * 4f;

    [Test]
    public void StillInACalm()
    {
        Assert.AreEqual(0f, Most(0f, Top), 1e-6f);
        Assert.AreEqual(0f, Most(0f, Tip), 1e-6f);
        Assert.AreEqual(0f, Most(SeaWeather.Speeds[0], Tip, Upwind(0f), CrownFor(Upwind(0f))), 1e-6f);
    }

    [Test]
    public void EachLevelOfWindMovesThemMore()
    {
        var frondTip = Upwind(0.4f);
        float lastLean = -1f, lastSwing = -1f, lastSweep = -1f, lastFlutter = -1f;
        for (int level = 0; level < SeaWeather.Speeds.Length; level++)
        {
            float speed = SeaWeather.Speeds[level];
            var n = SwayPlan.At(1000.0, speed);
            var (least, most) = Swing(speed, Top, Vector3.zero, SwayPlan.NoCrown);
            float lean = (least + most) * 0.5f, swing = (most - least) * 0.5f;
            float leeward = Vector3.Dot(SwayPlan.Moved(frondTip, Tip, CrownFor(frondTip), Downwind, Up, 1f, SweptOnly(n), 0f) - CrownAt, Downwind);
            float flutter = Most(speed, Tip);
            TestContext.Out?.WriteLine($"{SeaWeather.Names[level],-9} {speed,4:0} m/s: a 10 m trunk's top leans {lean:0.000} m and swings {swing:0.000} m either side; a frond swept {n.sweep * 180f:0} degrees round to leeward (its upwind tip {leeward:+0.00;-0.00} m to leeward of the crown), its tip moving at most {flutter:0.000} m in all (lean, swing and flutter, no crown)");
            Assert.GreaterOrEqual(lean, lastLean);
            Assert.GreaterOrEqual(swing, lastSwing);
            Assert.GreaterOrEqual(n.sweep, lastSweep);
            Assert.GreaterOrEqual(flutter, lastFlutter);
            if (level > 0)
            {
                Assert.Greater(lean, lastLean, SeaWeather.Names[level]);
                Assert.Greater(flutter, lastFlutter, SeaWeather.Names[level]);
            }
            lastLean = lean; lastSwing = swing; lastSweep = n.sweep; lastFlutter = flutter;
        }
        Assert.Greater(Most(SeaWeather.Speeds[1], Tip), 0.02f, "a light breeze moves the leaves");
        Assert.Less(Most(SeaWeather.Speeds[1], Top), 0.1f, "a light breeze barely sways the trunk");
        Assert.Greater(Swing(SeaWeather.Speeds[4], Top, Vector3.zero, SwayPlan.NoCrown).most, 0.5f, "a gale bends a 10 m palm well over");
    }

    static SwayPlan.Now SweptOnly(SwayPlan.Now n)
    {
        n.lean = 0f;
        n.rock = 0f;
        n.flapSlow = 0f;
        n.flapFast = 0f;
        return n;
    }

    [Test]
    public void InAGaleEveryFrondStreamsToLeeward()
    {
        foreach (float speed in new[] { SeaWeather.Speeds[4], SeaWeather.Speeds[5], SeaWeather.Speeds[6] })
            for (int k = 0; k < 12; k++)
            {
                float way = k / 12f * 2f * Mathf.PI;
                var tip = CrownAt + new Vector3(Mathf.Cos(way), 0.2f, Mathf.Sin(way)) * 4f;
                var n = SwayPlan.At(321.0, speed);
                for (int i = 0; i < 100; i++)
                {
                    n = SwayPlan.At(321.0 + i * 0.07, speed);
                    var moved = SwayPlan.Moved(tip, Tip, CrownFor(tip), Downwind, Up, 1f, n, 0f) - Downwind * Vector3.Dot(SwayPlan.Moved(CrownAt, Top, SwayPlan.NoCrown, Downwind, Up, 1f, n, 0f) - CrownAt, Downwind);
                    Assert.Greater(Vector3.Dot(moved - CrownAt, Downwind), 0.5f, $"a frond grown {way * Mathf.Rad2Deg:0} degrees from downwind, in {speed} m/s, at {i}");
                }
                Assert.Less((SwayPlan.Moved(tip, Tip, CrownFor(tip), Downwind, Up, 1f, SweptOnly(n), 0f) - CrownAt).magnitude, 4.2f, "swept round, not stretched");
            }
        var light = SwayPlan.At(0.0, SeaWeather.Speeds[1]);
        var upwind = CrownAt - Downwind * 4f;
        Assert.Less(Vector3.Dot(SwayPlan.Moved(upwind, Tip, CrownFor(upwind), Downwind, Up, 1f, SweptOnly(light), 0f) - CrownAt, Downwind), -3.5f, "in a light breeze a frond stays where it grew");
    }

    [Test]
    public void AFrondGrownUpwindTurnsWholeNotTornInTwo()
    {
        var crown = SwayPlan.Crown(CrownAt, Mathf.PI);
        var a = CrownAt + new Vector3(-4f, 0.2f, 0.05f);
        var b = CrownAt + new Vector3(-4f, 0.2f, -0.05f);
        foreach (float speed in SeaWeather.Speeds)
        {
            var n = SweptOnly(SwayPlan.At(77.0, speed));
            var ma = SwayPlan.Moved(a, Tip, crown, Downwind, Up, 1f, n, 0f);
            var mb = SwayPlan.Moved(b, Tip, crown, Downwind, Up, 1f, n, 0f);
            Assert.AreEqual(0.1f, (ma - mb).magnitude, 0.02f, $"two leaflets 10 cm apart either side of the frond's line, in {speed} m/s");
        }
    }

    [Test]
    public void TheSameForTheSameClockAndWind()
    {
        var a = SwayPlan.At(12345.678, 9f);
        var b = SwayPlan.At(12345.678, 9f);
        Assert.AreEqual(a.Phases, b.Phases);
        Assert.AreEqual(a.Bend, b.Bend);
        Assert.AreEqual(a.Flap, b.Flap);
    }

    [Test]
    public void SmoothThroughTheWrap()
    {
        foreach (float hz in new[] { SwayPlan.RockHzA, SwayPlan.RockHzB, SwayPlan.FlapHzSlow, SwayPlan.FlapHzFast })
        {
            double wrap = SwayPlan.Period / hz;
            float before = SwayPlan.Phase(wrap - 0.001, hz), after = SwayPlan.Phase(wrap + 0.001, hz);
            Assert.AreEqual(Mathf.Sin(before), Mathf.Sin(after), 0.05f, $"{hz} Hz");
            Assert.That(SwayPlan.Phase(1e7, hz), Is.InRange(0f, 2f * Mathf.PI));
        }
    }

    [Test]
    public void TheLevelsFollowTheWindsTable()
    {
        for (int i = 0; i < SeaWeather.Speeds.Length; i++) Assert.AreEqual(i, SwayPlan.Level(SeaWeather.Speeds[i]), 1e-5f);
        Assert.AreEqual(0f, SwayPlan.Level(0f));
        Assert.AreEqual(SeaWeather.Speeds.Length - 1, SwayPlan.Level(100f));
        Assert.AreEqual(1.5f, SwayPlan.Level((SeaWeather.Speeds[1] + SeaWeather.Speeds[2]) * 0.5f), 1e-5f);
    }

    [Test]
    public void TheFootStaysTheTopMovesMost()
    {
        var foot = SwayPlan.Vertex(0f, 10f, 0f, 0f, 0f);
        var half = SwayPlan.Vertex(5f, 10f, 0f, 0f, 0f);
        Assert.AreEqual(0f, Most(26f, foot), 1e-6f);
        Assert.Less(Most(26f, half), Most(26f, Top) * 0.3f);
        var frondBase = SwayPlan.Vertex(10f, 10f, 0f, 1.3f, 4f);
        Assert.Greater(Most(10f, Tip), Most(10f, frondBase) + 0.05f);
    }

    [Test, Category("Smoke")]
    public void TheGustMovesItMore()
    {
        var n = SwayPlan.At(500.0, 12f);
        float calmer = (SwayPlan.Moved(Vector3.zero, Tip, SwayPlan.NoCrown, Downwind, Up, 0.5f, n, 0f)).magnitude;
        float gusty = (SwayPlan.Moved(Vector3.zero, Tip, SwayPlan.NoCrown, Downwind, Up, 1.5f, n, 0f)).magnitude;
        Assert.Greater(gusty, calmer);
    }
}
