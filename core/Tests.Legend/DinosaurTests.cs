// The one island's dinosaurs (K44): over three days no animal is in the sea, in a stream or on ground too steep for it, none goes faster than its walk, and the same moment gives the same place on a second making; the herds are at the water at dusk, lie down by night and have their necks up at dawn; the pack lies up by day, hunts at dusk and at dawn and keeps off the landings; a foot that is down stays where it was put; the shake is felt from 150 m and grows as they come.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class DinosaurTests
{
    public sealed class Isle
    {
        public int seed;
        public IslandShape shape;
        public DinosaurRange range;
        public LongNecks herds;
        public RaptorPack pack;
    }

    static Isle[] isles;

    public static Isle[] Isles => isles ??= new[] { 1, 4, 18 }.AsParallel().AsOrdered().Select(MakeOne).ToArray();

    public static Isle MakeOne(int seed)
    {
        var (placed, w) = LegendGrounds.WorldOf(seed);
        var p = placed.First(x => x.key == w.dinosaurKey);
        var (shape, sites) = IslandsKeptInTheCore.Settled(seed, p, w);
        var range = LegendGrounds.Range(seed, p, shape, sites);
        var herds = new LongNecks(range);
        return new Isle { seed = seed, shape = shape, range = range, herds = herds, pack = new RaptorPack(range, herds) };
    }

    const double Day = 1200.0;

    static IEnumerable<(int herd, int member)> All(Isle isle) => Enumerable.Range(0, isle.herds.Herds).SelectMany(h => Enumerable.Range(0, isle.herds.Count(h)).Select(m => (h, m)));

    static string Keeps(Isle isle, double every, double days)
    {
        var s = LegendSettings.Default;
        double from = isle.range.WorldAt(3.0);
        int moments = 0, close = 0;
        float nearest = float.MaxValue, steepest = 0f;
        for (double t = from; t < from + days * Day; t += every)
        {
            var at = new List<Vector2>();
            foreach (var (h, m) in All(isle))
            {
                var a = isle.herds.At(h, m, t);
                var b = isle.herds.At(h, m, t + 0.25);
                string who = $"seed {isle.seed} herd {h} member {m} at {t - from:0} s";
                Assert.Greater(isle.shape.Height(a.at), 0.3f, who + ": in the sea");
                Assert.IsFalse(LegendGround.Fresh(isle.shape, a.at), who + ": in the stream");
                steepest = Mathf.Max(steepest, isle.range.wide.SlopeAt(a.at, DinosaurRange.LongNeckCell));
                Assert.LessOrEqual((b.at - a.at).magnitude / 0.25f, s.longNeckPace + 0.05f, who + ": too fast");
                foreach (var o in at)
                {
                    float d = (o - a.at).magnitude;
                    nearest = Mathf.Min(nearest, d);
                    if (d < 6f) close++;
                }
                at.Add(a.at);
                moments++;
            }
            for (int m = 0; m < RaptorPack.Count; m++)
            {
                var a = isle.pack.At(m, t);
                var b = isle.pack.At(m, t + 0.25);
                string who = $"seed {isle.seed} raptor {m} at {t - from:0} s";
                Assert.Greater(isle.shape.Height(a.at), 0.3f, who + ": in the sea");
                Assert.IsFalse(LegendGround.Fresh(isle.shape, a.at), who + ": in the stream");
                Assert.LessOrEqual(isle.range.narrow.SlopeAt(a.at, DinosaurRange.PackCell), s.packSteepest * 1.3f, who + ": too steep");
                Assert.LessOrEqual((b.at - a.at).magnitude / 0.25f, s.packPace + 0.05f, who + ": too fast");
            }
        }
        Assert.LessOrEqual(steepest, s.longNeckSteepest * 1.3f, $"seed {isle.seed}: too steep for a long-neck");
        Assert.Less(close, moments * 0.02f, $"seed {isle.seed}: they walk through one another");
        return $"seed {isle.seed}: {string.Join("+", Enumerable.Range(0, isle.herds.Herds).Select(isle.herds.Count))} long-necks, steepest {steepest:0.00}, nearest two {nearest:0.0} m, under 6 m {100f * close / moments:0.00}% of moments";
    }

    [Test]
    public void EveryAnimalKeepsToGroundItCanWalkAtItsPace([Values(0, 1, 2)] int isle) => System.Console.WriteLine(Keeps(Isles[isle], 3.0, 3.0));

    [Test, Category("Long")]
    public void SoTheyDoInSixtyWorlds()
    {
        var said = Enumerable.Range(1, 60).AsParallel().AsOrdered().WithDegreeOfParallelism(4).Select(seed => Keeps(MakeOne(seed), Day / 96.0, 3.0)).ToList();
        foreach (var line in said) System.Console.WriteLine(line);
    }

    [Test]
    public void TheHerdsKeepTheirHours()
    {
        foreach (var isle in Isles)
        {
            Assert.That(isle.herds.Herds, Is.InRange(2, 3));
            foreach (var (h, m) in All(isle))
                for (int day = 3; day < 6; day++)
                {
                    LongNeckAt At(float hour) => isle.herds.At(h, m, isle.range.WorldAt(day + hour / 24.0));
                    Assert.AreEqual(LongNeckDoing.Lying, At(1f).doing);
                    Assert.AreEqual(LongNeckDoing.Browsing, At(6f).doing, "up at dawn");
                    Assert.Greater(At(6f).neck, 0.7f, "its neck over the trees");
                    var dusk = At(18.7f);
                    Assert.AreEqual(LongNeckDoing.Drinking, dusk.doing, $"seed {isle.seed} herd {h} member {m} day {day}");
                    Assert.Less((dusk.at - isle.herds.WaterOf(h)).magnitude, 45f);
                }
        }
    }

    [Test]
    public void ThePackLiesUpByDayAndHuntsAtDuskAndDawnOffTheLandings()
    {
        foreach (var isle in Isles)
            for (int day = 3; day < 8; day++)
            {
                double At(double hour) => isle.range.WorldAt(day + hour / 24.0);
                for (int m = 0; m < RaptorPack.Count; m++)
                {
                    Assert.AreEqual(6, isle.pack.RoundsOf(m, day).legs.Count, "two hunts, there, on and home");
                    Assert.AreEqual(RaptorDoing.Lying, isle.pack.At(m, At(12.0)).doing);
                    Assert.AreEqual(RaptorDoing.Lying, isle.pack.At(m, At(1.0)).doing);
                    for (double hour = 0.0; hour < 24.0; hour += 0.05) Assert.IsTrue(isle.range.OffTheLandings(isle.pack.At(m, At(hour)).at, 80f), "off the landings");
                }
                Assert.IsTrue(Enumerable.Range(0, 60).Any(k => isle.pack.At(0, At(17.0 + k * 0.05)).doing == RaptorDoing.Trotting));
                Assert.IsTrue(isle.pack.Hunting(At(18.0), 0f, out _));
                Assert.IsFalse(isle.pack.Hunting(At(18.0), 0.8f, out _), "not in a storm");
                Assert.IsFalse(isle.pack.Hunting(At(12.0), 0f, out _));
            }
    }

    [Test]
    public void TheSameOnASecondMaking()
    {
        var a = Isles[1];
        var b = MakeOne(a.seed);
        for (double t = 300.0; t < 5000.0; t += 131.0)
        {
            foreach (var (h, m) in All(a)) Assert.AreEqual(a.herds.At(h, m, t).at, b.herds.At(h, m, t).at);
            for (int m = 0; m < RaptorPack.Count; m++) Assert.AreEqual(a.pack.At(m, t).at, b.pack.At(m, t).at);
        }
    }

    [Test]
    public void AFootThatIsDownStaysWhereItWasPut()
    {
        var bent = new Trail(Enumerable.Range(0, 200).Select(k => new Vector2(Mathf.Sin(k * 0.05f) * 20f, k * 0.5f)).ToList());
        foreach (var gait in new[] { Gait.LongNeck, Gait.RaptorTrot, Gait.RaptorRush })
            for (int f = 0; f < gait.phase.Length; f++)
            {
                var last = gait.At(f, 0f, bent, 1f);
                int downs = 0;
                for (float s = 0.02f; s < bent.length; s += 0.02f)
                {
                    var now = gait.At(f, s, bent, 1f);
                    if (now.down && last.down) Assert.AreEqual(0f, (now.at - last.at).magnitude, 1e-3f, "a foot down slides");
                    Assert.Less((now.at - last.at).magnitude, 0.45f, "a foot jumps");
                    if (now.down) Assert.AreEqual(0f, now.up);
                    if (now.down && !last.down) downs++;
                    last = now;
                }
                Assert.AreEqual(bent.length / gait.stride, downs, 2f);
            }
    }

    [Test]
    public void TheShakeIsFeltFromAHundredAndFiftyMetresAndGrows()
    {
        Assert.AreEqual(0f, LongNecks.Felt(150f, 2f, 150f));
        Assert.Greater(LongNecks.Felt(140f, 2f, 150f), 0f);
        Assert.Greater(LongNecks.Felt(20f, 2f, 150f), 10f * LongNecks.Felt(110f, 2f, 150f));
        Assert.Greater(LongNecks.Felt(20f, 2f, 150f), LongNecks.Felt(20f, 1f, 150f), "by its pace");
        var isle = Isles[1];
        var leg = isle.herds.RoundsOf(0, 0, 3).legs.First(l => l.trail.length > 40f);
        double from = isle.range.WorldAt(3.0) + leg.leaves + 5.0;
        var by = isle.herds.At(0, 0, from + 5.0).at + new Vector2(12f, 0f);
        var felt = Enumerable.Range(0, 100).Select(k => isle.herds.Shake(by, from + k * 0.1)).ToList();
        Assert.Greater(felt.Max(), 0.5f);
        Assert.Less(felt.Min(), felt.Max() * 0.6f, "one shake and then another");
    }

    [Test]
    public void WhereAHerdHasBeenIsStrippedAndTrodden()
    {
        var isle = Isles[1];
        double now = isle.range.WorldAt(6.8);
        var bare = isle.herds.Stripped(now);
        Assert.GreaterOrEqual(bare.Count, 3);
        foreach (int c in isle.herds.StandsOf(0, 6)) Assert.IsTrue(bare.ContainsKey(c));
        var prints = isle.herds.Prints(now, Day);
        Assert.Greater(prints.Count, 100);
        foreach (var p in prints) Assert.LessOrEqual(p.made, now);
    }

    [Test]
    public void TheirBodiesAreAsBigAsSaidAndKeepTheirPoints()
    {
        var body = new LoftedBody();
        Vector3 Foot(Gait g, int f) => new(g.hip[f].x, 0f, g.hip[f].y);
        LongNeckShape.Build(body, 1f, 0f, f => Foot(Gait.LongNeck, f));
        Assert.AreEqual(LongNeckShape.HighestHead, body.points.Max(p => p.y), 1.5f);
        int points = body.points.Count, tris = body.tris.Count;
        LongNeckShape.Build(body, LongNecks.NeckDrinking, 0f, f => Foot(Gait.LongNeck, f));
        Assert.Less(LongNeckShape.Head(body).y, 1.8f, "its head comes down to the water");
        Assert.Greater(body.points.Min(p => p.y), -0.8f);
        LongNeckShape.Build(body, LongNecks.NeckLying, 1f, f => Foot(Gait.LongNeck, f));
        Assert.Greater(body.points.Min(p => p.y), -0.8f, "it lies on the ground, not in it");
        Assert.AreEqual((points, tris), (body.points.Count, body.tris.Count));
        RaptorShape.Build(body, 0f, 0f, 0f, f => Foot(Gait.RaptorTrot, f));
        Assert.AreEqual(1.6f, body.points.Max(p => p.y), 0.25f);
        Assert.AreEqual(3.3f, body.points.Max(p => p.z) - body.points.Min(p => p.z), 0.4f);
    }
}
