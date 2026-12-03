// Who owns the weather's state (R32): an evaluation of the weather is handed its own buffer (WeatherCells.Systems) and its
// pace, and owns that buffer until it is done reading it; evaluations side by side on threads of their own, each with its own
// buffer, give the same weather to the bit as one at a time, a buffer reused in any order gives what a fresh one does, the
// pace-less overload is only the global pace handed on, and the buffer's room is enough at every radius play asks for and
// leaves out what does not fit, counting it, at a radius far wider. NonParallelizable: the overload's test reads Pace.Settings,
// which WeatherTests and PaceTests change for a moment.
using System.Collections.Generic;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable, Property("Alone", "compares the pace-less overload with Pace.Settings, which WeatherTests and PaceTests set for a moment")]
public class WeatherOwnersTests
{
    const int Seed = 1;

    static readonly double[] Times = { 0.0, 61.0, 1800.0, 2400.0, 9000.0, 31000.0, 86400.0, 200000.0 };

    static Vector2[] Places()
    {
        var home = IslandPlan.Home(Seed).centre;
        var at = new List<Vector2>();
        foreach (var off in new[] { Vector2.zero, new Vector2(1500f, -800f), new Vector2(-9000f, 14000f), new Vector2(52000f, -20000f), new Vector2(World.Around * 0.5f, 7000f), new Vector2(-World.Around * 0.49f, -60000f) })
            at.Add(home + off);
        return at.ToArray();
    }

    static readonly float[] Radii = { WeatherAhead.Near, 40000f, 90000f, 150000f };

    struct Asked
    {
        public Vector2 at;
        public double time;
        public float radius;
    }

    static List<Asked> Asks()
    {
        var asks = new List<Asked>();
        foreach (var at in Places())
            foreach (double t in Times)
                foreach (float r in Radii)
                    asks.Add(new Asked { at = at, time = t, radius = r });
        return asks;
    }

    static ulong Mix(ulong h, int v) => (h ^ (uint)v) * 1099511628211UL;

    static ulong Mix(ulong h, float v) => Mix(h, System.BitConverter.SingleToInt32Bits(v));

    static ulong Mix(ulong h, Vector2 v) => Mix(Mix(h, v.x), v.y);

    static ulong Print(WeatherCells.Systems s, Vector2 at)
    {
        ulong h = 14695981039346656037UL;
        h = Mix(Mix(Mix(Mix(h, s.lowCount), s.highCount), s.cellCount), s.leftOut);
        for (int i = 0; i < s.lowCount; i++)
        {
            var l = s.lows[i];
            h = Mix(Mix(Mix(Mix(Mix(Mix(h, l.at), l.depth), l.bendWarm), l.bendCold), l.wobbleWarm), l.wobbleCold);
        }
        for (int i = 0; i < s.highCount; i++) h = Mix(Mix(Mix(h, s.highs[i].at), s.highs[i].strength), s.highs[i].radius);
        for (int i = 0; i < s.cellCount; i++)
        {
            var c = s.cells[i];
            h = Mix(Mix(Mix(Mix(Mix(Mix(h, c.at), c.radius), c.intensity), c.storm), c.fate ? 1 : 0), c.age);
        }
        h = Mix(Mix(h, s.siteNi), s.siteNj);
        foreach (var off in new[] { Vector2.zero, new Vector2(700f, 300f), new Vector2(-4000f, 2500f), new Vector2(15000f, -12000f) })
        {
            var p = at + off;
            var l = WeatherCells.At(Seed, p, new Vector2(300f, -200f), s);
            h = Mix(Mix(Mix(Mix(Mix(Mix(Mix(Mix(Mix(Mix(Mix(h, l.humidity), l.storm), l.overcast), l.tops), l.high), l.mid), l.rainSheet), l.stratus), l.cirrus), l.size), Storms.StormAt(p, s));
            h = Mix(h, WeatherCells.Wind(Seed, p, s, out float still, out float calm));
            h = Mix(Mix(h, still), calm);
        }
        return h;
    }

    static ulong Evaluated(Asked a, PaceSettings pace, WeatherCells.Systems s)
    {
        WeatherCells.Now(Seed, a.time, pace, a.at, s, a.radius);
        return Print(s, a.at);
    }

    static ulong[] OneAtATime(List<Asked> asks, PaceSettings pace)
    {
        var prints = new ulong[asks.Count];
        for (int i = 0; i < asks.Count; i++) prints[i] = Evaluated(asks[i], pace, new WeatherCells.Systems());
        return prints;
    }

    [Test]
    public void EvaluationsSideBySideEachWithItsOwnBufferAgreeToTheBit()
    {
        var pace = PaceSettings.Default;
        var asks = Asks();
        var alone = OneAtATime(asks, pace);
        const int Threads = 8;
        var together = new ulong[asks.Count];
        Parallel.For(0, Threads, new ParallelOptions { MaxDegreeOfParallelism = Threads }, k =>
        {
            var own = new WeatherCells.Systems();
            for (int n = 0; n < asks.Count; n++)
            {
                int i = (n * 7 + k * 13) % asks.Count;
                if (i % Threads != k) continue;
                together[i] = Evaluated(asks[i], pace, own);
            }
        });
        for (int i = 0; i < asks.Count; i++)
            Assert.AreEqual(alone[i], together[i], $"at {asks[i].at} at {asks[i].time} s within {asks[i].radius / 1000f} km: the weather on a thread of its own, its buffer reused, differs");
        TestContext.Out?.WriteLine($"{asks.Count} evaluations on {Threads} threads, each with its own buffer, the same to the bit as one at a time");
    }

    [Test]
    public void ABufferReusedInAnyOrderGivesWhatAFreshOneDoes()
    {
        var pace = PaceSettings.Default;
        var asks = Asks();
        var fresh = OneAtATime(asks, pace);
        var reused = new WeatherCells.Systems();
        for (int i = asks.Count - 1; i >= 0; i--)
        {
            WeatherCells.Hold(Seed, asks[i].at + new Vector2(3000f, 0f), new WeatherCells.Local { humidity = 0.7f, storm = 0.4f }, reused);
            Storms.Hold(Seed, asks[i].at, 0.9f, reused);
            Assert.AreEqual(fresh[i], Evaluated(asks[i], pace, reused), $"at {asks[i].at} at {asks[i].time} s within {asks[i].radius / 1000f} km after a held sky");
        }
        for (int i = 0; i < asks.Count; i++)
            Assert.AreEqual(fresh[i], Evaluated(asks[i], pace, reused), $"at {asks[i].at} at {asks[i].time} s within {asks[i].radius / 1000f} km after the one before");
    }

    [Test]
    public void TheOverloadWithoutAPaceIsTheGlobalPaceHandedOn()
    {
        var asks = Asks();
        var withPace = OneAtATime(asks, Pace.Settings);
        for (int i = 0; i < asks.Count; i++)
        {
            var s = new WeatherCells.Systems();
            WeatherCells.Now(Seed, asks[i].time, asks[i].at, s, asks[i].radius);
            Assert.AreEqual(withPace[i], Print(s, asks[i].at), $"at {asks[i].at} at {asks[i].time} s");
        }
    }

    [Test]
    public void TheBufferHoldsEverythingAtTheRadiiPlayAsksFor()
    {
        var pace = PaceSettings.Default;
        int lows = 0, highs = 0, cells = 0, asked = 0;
        var s = new WeatherCells.Systems();
        foreach (var at in Places())
            for (double t = 0.0; t < 3.0 * 86400.0; t += 3517.0)
                foreach (float r in Radii)
                {
                    WeatherCells.Now(Seed, t, pace, at, s, r);
                    Assert.AreEqual(0, s.leftOut, $"at {at} at {t} s within {r / 1000f} km: {s.leftOut} left out for want of room");
                    lows = Mathf.Max(lows, s.lowCount);
                    highs = Mathf.Max(highs, s.highCount);
                    cells = Mathf.Max(cells, s.cellCount);
                    asked++;
                }
        TestContext.Out?.WriteLine($"{asked} evaluations up to 150 km round: at most {lows} of {WeatherCells.Systems.MostLows} lows, {highs} of {WeatherCells.Systems.MostHighs} highs, {cells} of {WeatherCells.Systems.MostCells} cells");
        Assert.Less(lows, WeatherCells.Systems.MostLows);
        Assert.Less(highs, WeatherCells.Systems.MostHighs);
        Assert.Less(cells, WeatherCells.Systems.MostCells);
    }

    [Test]
    public void AFullBufferLeavesOutWhatDoesNotFitAndSaysHowMany()
    {
        var pace = PaceSettings.Default;
        var s = new WeatherCells.Systems();
        bool full = false;
        foreach (var at in Places())
            foreach (double t in new[] { 0.0, 61.0, 9000.0 })
            {
                WeatherCells.Now(Seed, t, pace, at, s, 1500000f);
                Assert.LessOrEqual(s.lowCount, WeatherCells.Systems.MostLows);
                Assert.LessOrEqual(s.highCount, WeatherCells.Systems.MostHighs);
                Assert.LessOrEqual(s.cellCount, WeatherCells.Systems.MostCells);
                bool any = s.lowCount == WeatherCells.Systems.MostLows || s.highCount == WeatherCells.Systems.MostHighs || s.cellCount == WeatherCells.Systems.MostCells;
                Assert.AreEqual(any, s.leftOut > 0, $"at {at} at {t} s: {s.leftOut} left out with {s.lowCount} lows, {s.highCount} highs and {s.cellCount} cells");
                full |= any;
                var l = WeatherCells.At(Seed, at, Vector2.zero, s);
                var wind = WeatherCells.Wind(Seed, at, s);
                Assert.IsFalse(float.IsNaN(l.humidity) || float.IsNaN(l.storm) || float.IsNaN(wind.x) || float.IsNaN(wind.y), $"at {at} at {t} s: the weather from a full buffer");
                if (t == 61.0 && at == Places()[0])
                    TestContext.Out?.WriteLine($"1,500 km round at the start: {s.lowCount} lows, {s.highCount} highs, {s.cellCount} cells kept, {s.leftOut} left out");
            }
        Assert.IsTrue(full, "1,500 km round fills the buffer somewhere");
        WeatherCells.Now(Seed, 61.0, pace, Places()[0], s);
        Assert.AreEqual(0, s.leftOut, "a full gathering leaves nothing behind for the next");
    }
}
