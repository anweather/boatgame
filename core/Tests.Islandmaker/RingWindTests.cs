// The still water in the ring with one gap (brief 440), asked of the game's own wind, swell, raft and anchor: the swell is spent in the bend and fans out over the lagoon; the wind falls to a tenth, the sail slamming once; in a gale gusts fall on the side the wind comes from, each seen on the water before it is felt, and never reach the far side; a raft at her stone there lies through the game's worst storm, and under the high wall she drags; the rock in the mouth breaks at every seventh wave; the roar closes behind one within ten seconds.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class RingWindTests
{
    static readonly RingIsle isle = new(440, 280f);
    static readonly RingWind wind = new(isle);
    static readonly RingSwell swell = new(isle);

    static readonly Vector2 Storm = IslandShape.Compass(isle.stormFrom + 180f) * RuiningStorm.WindSpeed;

    static Vector2 Inward => (isle.gap.Along(RingIsle.MouthAt) - isle.mouth).normalized;

    [Test]
    public void TheSwellIsSpentInTheBendAndFansOutOverTheLagoon()
    {
        float before = 1.01f;
        for (float s = RingIsle.MouthAt; s < isle.gap.Length; s += 10f)
        {
            float share = swell.Share(isle.gap.Along(s), Inward);
            Assert.LessOrEqual(share, before + 1e-4f, $"it grows at {s}");
            before = share;
        }
        Assert.Greater(swell.Share(isle.gap.Along(RingIsle.MouthAt + 5f), Inward), 0.9f);
        Assert.Less(swell.Share(isle.gap.Along(isle.gap.Length - 3f), Inward), 0.2f);
        Vector2 last = isle.gap.Last, on = (last - isle.gap.Along(isle.gap.Length - 50f)).normalized;
        float near = swell.Share(last + on * 60f, Inward), far = swell.Share(last + on * 240f, Inward);
        Assert.AreEqual(2f, near / far, 0.1f, "four times as far, half as high");
        float great = StormSwell.Most(1f) + Swells.SwellHeight;
        TestContext.Out?.WriteLine($"{great:0.0} m outside: {great * swell.Share(isle.gap.Along(isle.gap.Length * 0.5f), Inward):0.00} in the bend, {great * near:0.00} at 60 m, {great * far:0.00} at 240 m, {great * swell.Share(isle.berth, Inward):0.00} at the berth");
        Assert.Less(great * swell.Share(isle.berth, Inward), 0.12f);
        Assert.AreEqual(1f, swell.Share(isle.mouth * 1.3f, Inward));
        Assert.Less(swell.GoesIn(-Inward), 0.35f);
        for (float b = 0f; b < 360f; b += 7f)
        {
            var foot = IslandShape.Compass(b) * (isle.ShoreAt(b) - 6f);
            if (isle.gap.Near(foot).off > 60f) Assert.AreEqual(1f, swell.Share(foot, -foot), $"no white water at the wall toward {b}");
        }
    }

    [Test]
    public void TheWindFallsToATenthAndTheSailSlamsOnce()
    {
        var open = Inward * 10f;
        var by = Enumerable.Range(0, 200).Select(k => isle.gap.Along(isle.gap.Length * k / 199f)).Select(p => wind.At(p, open, open, 0.0).magnitude / 10f).ToList();
        Assert.Greater(by.Max(), 1.05f);
        Assert.Less(by[^1], 0.13f);
        int most = by.IndexOf(by.Max());
        for (int k = most + 1; k < by.Count; k++) Assert.LessOrEqual(by[k], by[k - 1] + 0.02f, "it slams twice");
        Assert.AreEqual(1.4f, wind.At(isle.berth, open * 0.7f, open, 0.0).magnitude / 0.5f, 0.05f);
        var off = isle.mouth * 1.4f;
        Assert.AreEqual(open, wind.At(off, open, open, 0.0));
    }

    [Test]
    public void EveryGustIsSeenOnTheWaterBeforeItIsFelt()
    {
        int felt = 0;
        var at = isle.wrongBerth;
        for (double t = 0.0; t < 3600.0; t += 0.5)
        {
            var (gust, dark, _) = wind.Fallen(at, Storm, t);
            Assert.GreaterOrEqual(dark + 1e-3f, gust);
            if (gust > 0.3f && wind.Fallen(at, Storm, t - 0.5).gust <= 0.3f)
            {
                felt++;
                Assert.Greater(wind.Fallen(at, Storm, t - 2.0).dark, 0.2f, $"no warning at {t}");
                Assert.IsTrue(Enumerable.Range(1, 24).Any(k => Enumerable.Range(-60, 121).Any(b => wind.GrassBends(isle.stormFrom + b, Storm, t - k) > 0.1f)), $"the slope did not show it at {t}");
            }
        }
        TestContext.Out?.WriteLine($"{felt} gusts an hour under the high wall");
        Assert.That(felt, Is.InRange(12, 90));
    }

    [Test]
    public void TheyNeverReachTheFarSideAndNoneFallInAFreshWind()
    {
        Assert.AreEqual(0f, Enumerable.Range(0, 7200).Max(t => wind.Fallen(isle.berth, Storm, t).gust));
        Assert.AreEqual(0f, Enumerable.Range(0, 3600).Max(t => wind.Fallen(isle.wrongBerth, Storm.normalized * 10f, t).gust));
        Assert.Less(Enumerable.Range(0, 7200).Max(t => wind.Fallen(isle.wrongBerth, -Storm, t).gust), 0.3f, "the low rim throws them as hard as the high one");
    }

    static (float went, float strongest) LiesAt(Vector2 berth, double from, float minutes)
    {
        var there = SeaWeather.OfWind(1f);
        float high = (StormSwell.Most(1f) + Swells.SwellHeight) * swell.Share(berth, Inward);
        (there.windToward, there.swellToward, there.swellHeight) = (Storm.normalized, Storm.normalized, high);
        var waves = new SeaWaves();
        waves.Build(1, there);
        float strongest = 0f;
        var boat = new CoreBoat(BoatDesign.Raft, new OpenSea(waves), Vector3.zero, isle.stormFrom) { bedAt = p => isle.Ground(berth + p) };
        double now = from;
        boat.windAt = p =>
        {
            var w = wind.At(berth + new Vector2(p.x, p.z), Storm, Storm, now);
            strongest = Mathf.Max(strongest, w.magnitude);
            return new Vector3(w.x, 0f, w.y);
        };
        boat.step.SetAll(0f);
        boat.step.Anchor.cleat = new Vector3(0f, 0.32f, BoatDesign.Raft.AnchorPostForward);
        boat.LayOnSea();
        float depth = -isle.Ground(berth), line = Mathf.Min(boat.step.Anchor.line, 3f * depth);
        var up = -Storm.normalized * (0.85f * Mathf.Sqrt(line * line - depth * depth));
        var stone = new Vector3(up.x, isle.Ground(berth + up) + 0.15f, up.y);
        boat.step.Anchor.Restore(stone, line, true);
        for (float t = 0f; t < minutes * 60f; t += CoreBody.PhysicsStep)
        {
            now = from + t;
            boat.Tick();
        }
        return ((boat.step.Anchor.Stone - stone).magnitude, strongest);
    }

    [Test]
    public void OnTheFarSideARaftLiesThroughTheWorstStormAndUnderTheHighWallSheDrags()
    {
        double falls = Enumerable.Range(0, 3600).First(t => wind.Fallen(isle.wrongBerth, Storm, t).gust > 0.8f) - 30.0;
        var safe = LiesAt(isle.berth, falls, 6f);
        var wrong = LiesAt(isle.wrongBerth, falls, 6f);
        TestContext.Out?.WriteLine($"a wind of {Storm.magnitude:0} m/s outside: on the far side at most {safe.strongest:0.0} and the stone went {safe.went:0.0} m; under the high wall {wrong.strongest:0.0} and {wrong.went:0.0} m");
        Assert.Less(safe.went, 0.5f);
        Assert.Greater(wrong.went, 8f);
    }

    [Test]
    public void TheRockInTheMouthBreaksAtEverySeventhWave()
    {
        var breaks = Enumerable.Range(0, 700).Count(k => swell.Breaks(Swells.SwellHeight, k));
        Assert.AreEqual(100, breaks);
        Assert.AreEqual(0, Enumerable.Range(0, 700).Count(k => swell.Breaks(0.4f, k)), "it breaks in a calm");
        Assert.Greater(Enumerable.Range(0, 700).Count(k => swell.Breaks(3f, k)), 690);
    }

    [Test]
    public void TheRoarClosesBehindOneWithinTenSecondsAndOnlyTheFarSeaIsLeft()
    {
        var heard = new RingHeard(isle);
        const float walk = 1.7f;
        var open = Inward * 20f;
        float from = -1f, to = -1f;
        for (float s = 0f; s < isle.gap.Length; s += walk * 0.1f)
        {
            float roar = heard.At(isle.gap.Along(s), open, 0.0).roar;
            if (from < 0f && roar < 0.95f) from = s / walk;
            if (to < 0f && roar < 0.05f) to = s / walk;
        }
        TestContext.Out?.WriteLine($"the roar is gone in {to - from:0.0} s");
        Assert.That(to - from, Is.InRange(3f, 10f));
        var outside = heard.At(isle.mouth, open, 0.0);
        var within = heard.At(isle.berth, open, 0.0);
        Assert.AreEqual(0f, within.roar);
        Assert.That(within.far / outside.roar, Is.InRange(0.03f, 0.1f));
        Assert.Less(within.top, 200f);
        Assert.Greater(within.drops, 0f);
        Assert.AreEqual(0f, outside.drops);
        int calls = 0;
        for (double t = 0.0; t < 4100.0; t += 0.5) if (heard.BirdCalls(t, t + 0.5)) calls++;
        Assert.AreEqual(100, calls, 1);
        foreach (var (_, clip) in RingHeard.Clips) Assert.IsTrue(System.IO.File.Exists(System.IO.Path.Combine(IslandsKeptInTheCore.Root(), "unity/Assets/Resources", clip + ".ogg")), clip);
    }

    [Test]
    public void TheFallsAreLiftedAwayInAGale()
    {
        foreach (var f in new RingFalls(isle).all)
        {
            Assert.Greater(f.tall, 40f);
            Assert.AreEqual(1f, f.Reaches(1f));
            Assert.Less(f.Reaches(4.5f), 0.4f);
            Assert.Less(isle.Rock(f.At(0.5f, 0f, Vector2.zero, 0.5f, 0.5f)), 0.5f, "it falls through the rock");
        }
    }

    [Test]
    public void TheSeaIsToldTheRimThatStandsThere()
    {
        var walls = new RingWallsPacked(isle, 0f);
        string sums = System.IO.File.ReadAllText(System.IO.Path.Combine(IslandsKeptInTheCore.Root(), "unity/Assets/Boat/Scripts/Sea/Shaders/SeaWalls.hlsl"));
        StringAssert.Contains($"RingCrestFalls = {RingIsle.Falls}", sums);
        Assert.Less(walls.by.z, 0f);
        for (int k = 0; k < 384; k++) Assert.AreEqual(isle.RimAt(k * 360f / 384f), walls.line[k / 4] is var v ? new[] { v.x, v.y, v.z, v.w }[k % 4] : 0f, 0.01f);
        for (float b = 0f; b < 360f; b += 3f) Assert.AreEqual(isle.ShoreAt(b), walls.by.y, 170f);
    }
}
