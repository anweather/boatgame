using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using NUnit.Framework;
using UnityEngine;

// Rogues where seas cross (#1520, -rogues-crossed): the crossing measure reads one clean storm sea as uncrossed and two equal seas at right angles as crossed, its bisector between them; the rogues' share follows it, the squares and slots the seed's own; and over the stormy seas' great storms the numbers the experiment asks for, the share of a great storm's sea that is crossed and how much more often a rogue falls there than in the clean sea, with the map of one storm written when ROGUES_MAP_OUT names a folder.
public class RoguesCrossedTests
{
    const int Seed = 1;
    const float Strength = 5.5f;

    static SeaWaves Storm(params (Vector2 toward, float share)[] seas)
    {
        var waves = new SeaWaves();
        waves.Bank(Seed);
        var energy = new float[SeaWaves.BankSize];
        var one = new float[SeaWaves.BankSize];
        foreach (var (toward, share) in seas)
        {
            waves.WindSea(new SeaWeather { windStrength = Strength, windToward = toward.normalized }, one);
            for (int i = 0; i < energy.Length; i++) energy[i] += share * one[i];
        }
        waves.Set(energy, new SeaWeather { windStrength = Strength, windToward = seas[0].toward.normalized });
        return waves;
    }

    [Test]
    public void OneStormSeaIsClean()
    {
        var c = SeaCrossing.Of(Storm((Vector2.right, 1f)), Vector2.zero);
        TestContext.Out?.WriteLine($"one sea: crossed {c.share:0.000}, main {c.main}");
        Assert.That(c.share, Is.LessThan(0.05f));
        Assert.That(c.Crossed, Is.False);
        Assert.That(Vector2.Angle(c.main, Vector2.right), Is.LessThan(5f));
    }

    [Test]
    public void TwoSeasAtRightAnglesAreCrossedAndTheRoguesWayIsBetween()
    {
        var c = SeaCrossing.Of(Storm((Vector2.right, 0.5f), (Vector2.up, 0.5f)), Vector2.zero);
        TestContext.Out?.WriteLine($"two seas: crossed {c.share:0.000}, main {c.main}, other {c.other}, between {c.Between:0} deg, bisector {c.Bisector}");
        Assert.That(c.Crossed, Is.True);
        Assert.That(c.share, Is.InRange(0.3f, 0.6f));
        Assert.That(c.Between, Is.InRange(80f, 100f));
        Assert.That(Vector2.Angle(c.Bisector, new Vector2(1f, 1f)), Is.LessThan(10f));
    }

    [Test]
    public void AWeakerSecondSeaCrossesLess()
    {
        float strong = SeaCrossing.Of(Storm((Vector2.right, 0.5f), (Vector2.up, 0.5f)), Vector2.zero).share;
        float weak = SeaCrossing.Of(Storm((Vector2.right, 0.85f), (Vector2.up, 0.15f)), Vector2.zero).share;
        Assert.That(weak, Is.LessThan(strong));
        Assert.That(weak, Is.GreaterThan(0.05f));
    }

    [Test]
    public void TheRoguesShareRisesWithTheCrossing()
    {
        Assert.That(StormRogues.ShareWhere(0.0), Is.EqualTo(StormRogues.CleanShare));
        Assert.That(StormRogues.ShareWhere(1.0), Is.EqualTo(StormRogues.CrossedShare));
        for (double c = 0.0; c < 1.0; c += 0.01) Assert.That(StormRogues.ShareWhere(c + 0.01), Is.GreaterThanOrEqualTo(StormRogues.ShareWhere(c)));
        Assert.That(StormRogues.CleanShare, Is.LessThan(StormRogues.Share));
        Assert.That(StormRogues.CrossedShare, Is.GreaterThan(StormRogues.Share));
    }

    [Test]
    public void CrossedRoguesAreTheSeedsOwnSquaresAndSlots()
    {
        var found = new List<StormRogues.Rogue>();
        var all = new List<StormRogues.Rogue>();
        double Crossing(StormRogues.Rogue r) => (r.I * 7 + r.J * 3 + r.N) % 5 * 0.1;
        StormRogues.NearCrossed(Seed, 300, -700, 6000, 0, 12 * 3600, Crossing, found);
        int kept = 0;
        for (long n = 0; n < 12 * 3600 / (long)StormRogues.Slot; n++)
            for (long j = -5; j <= 4; j++)
                for (long i = -4; i <= 4; i++)
                {
                    double comes = StormRogues.Comes(Seed, i, j, n, out var r);
                    double dx = r.X - 300, dz = r.Z + 700;
                    if (dx * dx + dz * dz > 6000.0 * 6000.0) continue;
                    Assert.That(StormRogues.In(Seed, i, j, n, out _), Is.EqualTo(comes < StormRogues.Share));
                    if (comes >= StormRogues.ShareWhere(Crossing(r))) continue;
                    kept++;
                    Assert.That(found.Exists(f => f.Key == r.Key && f.X == r.X && f.Time == r.Time), $"{i},{j},{n}");
                }
        Assert.That(found.Count, Is.EqualTo(kept));
        Assert.That(kept, Is.GreaterThan(0));
    }

    struct Sample
    {
        public float x, z, share;
        public bool great;
        public Vector2 bisector;
    }

    const float Half = 8000f, Step = 500f;
    const double Every = 1800.0, MapWithin = 900.0;
    const float MapStep = 200f;

    static int Kind(double share) => share >= SeaCrossing.CrossedFrom ? 2 : share > StormRogues.CrossedFrom ? 1 : 0;

    static readonly string[] Kinds = { "clean", "between", "crossed" };

    [Test, Category("Long")]
    public void TheGreatStormsCrossedSeaAndItsRogues()
    {
        var pace = PaceSettings.Default;
        var middle = Storms.SeasMiddle(Seed, pace);
        var ahead = new SeaCrossing.Ahead();
        var s = new WeatherCells.Systems();
        double start = Storms.QuietSeconds(pace) + 6 * 3600.0, end = start + 12 * 3600.0;
        var shares = new List<float>();
        var bins = new int[10];
        int best = -1, bestGreat = 0;
        var snaps = new List<(double t, List<Sample> samples)>();
        for (double t = start; t < end; t += Every)
        {
            var samples = new List<Sample>();
            int here = 0;
            for (float z = -Half; z < Half; z += Step)
                for (float x = -Half; x < Half; x += Step)
                {
                    var place = middle + new Vector2(x + 0.5f * Step, z + 0.5f * Step);
                    var m = WeatherAhead.At(Seed, place, t, pace, 0f, 15f, s);
                    var sample = new Sample { x = place.x, z = place.y, great = m.seaStrength >= StormRogues.GreatFrom };
                    if (sample.great)
                    {
                        var c = SeaCrossing.At(Seed, place, t, pace, ahead);
                        sample.share = c.share;
                        sample.bisector = c.Bisector;
                        shares.Add(c.share);
                        here++;
                        bins[Mathf.Min(9, (int)(c.share * 10f))]++;
                    }
                    samples.Add(sample);
                }
            if (here > bestGreat)
            {
                bestGreat = here;
                best = snaps.Count;
            }
            snaps.Add((t, samples));
        }
        var o = TestContext.Out;
        var area = new int[3];
        foreach (var sh in shares) area[Kind(sh)]++;
        int great = shares.Count;
        o?.WriteLine($"surveyed {snaps.Count} moments half an hour apart, {(2 * Half / Step) * (2 * Half / Step)} places {Step:0} m apart over the stormy seas' middle");
        o?.WriteLine($"a great storm's sea, {great} samples: clean (crossed share <= {StormRogues.CrossedFrom}) {(double)area[0] / great:P1}, between {(double)area[1] / great:P1}, crossed (>= {SeaCrossing.CrossedFrom}) {(double)area[2] / great:P1}");
        o?.WriteLine("the crossed share's spread in tenths (0-0.1 first): " + string.Join(" ", bins));
        o?.WriteLine("the rate table, the crossed sea's share 1.0 (a rogue in every square and slot):");
        o?.WriteLine("  clean share | rogues an hour of great storm, against today | crossed per km2 against clean");
        foreach (double clean in new[] { 0.5, 0.48, 0.46, 0.45, 0.44, 0.42, 0.4, 0.35, 0.3, 0.25 })
        {
            var sum = new double[3];
            foreach (var sh in shares) sum[Kind(sh)] += StormRogues.ShareWhere(sh, clean);
            double mean = (sum[0] + sum[1] + sum[2]) / great;
            o?.WriteLine($"  {clean,11:0.00} | {mean / StormRogues.Share,44:P0} | {sum[2] / area[2] / (sum[0] / area[0]),6:0.0}{(clean == StormRogues.CleanShare ? "   <- the switch's" : "")}");
        }

        var fell = new int[3];
        var squares = new int[3];
        int fellToday = 0;
        var rogues = new List<(StormRogues.Rogue r, bool raised, float share)>();
        for (long n = (long)(start / StormRogues.Slot); n < (long)(end / StormRogues.Slot); n++)
            for (long j = (long)System.Math.Floor((middle.y - Half) / StormRogues.Cell); j <= (long)System.Math.Floor((middle.y + Half) / StormRogues.Cell); j++)
                for (long i = (long)System.Math.Floor((middle.x - Half) / StormRogues.Cell); i <= (long)System.Math.Floor((middle.x + Half) / StormRogues.Cell); i++)
                {
                    double comes = StormRogues.Comes(Seed, i, j, n, out var r);
                    if (System.Math.Abs(r.X - middle.x) >= Half || System.Math.Abs(r.Z - middle.y) >= Half) continue;
                    var place = new Vector2((float)r.X, (float)r.Z);
                    if (WeatherAhead.At(Seed, place, r.Time, pace, 0f, 15f, s).seaStrength < StormRogues.GreatFrom) continue;
                    if (comes < StormRogues.Share) fellToday++;
                    var c = SeaCrossing.At(Seed, place, r.Time, pace, ahead);
                    bool raised = comes < StormRogues.ShareWhere(c.share);
                    squares[Kind(c.share)]++;
                    if (raised) fell[Kind(c.share)]++;
                    if (System.Math.Abs(r.Time - snaps[best].t) <= MapWithin) rogues.Add((r, raised, c.share));
                }
        int all = fell[0] + fell[1] + fell[2];
        int tried = squares[0] + squares[1] + squares[2];
        double perCrossed = (double)fell[2] / squares[2], perClean = (double)fell[0] / squares[0];
        o?.WriteLine($"the seed's {tried} squares and slots whose rogue's place and time is in the great sea: clean {(double)squares[0] / tried:P1}, between {(double)squares[1] / tried:P1}, crossed {(double)squares[2] / tried:P1}");
        o?.WriteLine($"their rogues: today {fellToday}, with the switch {all} ({(double)all / fellToday:P0}): {fell[0]} clean, {fell[1]} between, {fell[2]} crossed, {perCrossed / perClean:0.0} times as often per km2 where crossed as where clean");
        Assert.That(great, Is.GreaterThan(1000), "the survey finds a great storm's sea");
        Assert.That((double)all / fellToday, Is.InRange(0.85, 1.15), "the rate per hour of great storm held about where it is");

        var folder = System.Environment.GetEnvironmentVariable("ROGUES_MAP_OUT");
        if (string.IsNullOrEmpty(folder)) return;
        Directory.CreateDirectory(folder);
        var map = new StringBuilder("x,z,great,share,bx,bz\n");
        double at = snaps[best].t;
        for (float z = -Half; z < Half; z += MapStep)
            for (float x = -Half; x < Half; x += MapStep)
            {
                var place = middle + new Vector2(x + 0.5f * MapStep, z + 0.5f * MapStep);
                bool isGreat = WeatherAhead.At(Seed, place, at, pace, 0f, 15f, s).seaStrength >= StormRogues.GreatFrom;
                var c = isGreat ? SeaCrossing.At(Seed, place, at, pace, ahead) : default;
                map.AppendLine(string.Format(CultureInfo.InvariantCulture, "{0:0},{1:0},{2},{3:0.000},{4:0.000},{5:0.000}", place.x, place.y, isGreat ? 1 : 0, c.share, c.Bisector.x, c.Bisector.y));
            }
        File.WriteAllText(Path.Combine(folder, "crossing.csv"), map.ToString());
        var dots = new StringBuilder("x,z,time,raised,share\n");
        foreach (var (r, raised, share) in rogues)
            dots.AppendLine(string.Format(CultureInfo.InvariantCulture, "{0:0},{1:0},{2:0},{3},{4:0.000}", r.X, r.Z, r.Time - snaps[best].t, raised ? 1 : 0, share));
        File.WriteAllText(Path.Combine(folder, "rogues.csv"), dots.ToString());
        o?.WriteLine($"the map at {snaps[best].t:0} s ({bestGreat} great places) and {rogues.Count} rogues within a quarter of an hour, written to {folder}");
    }
}
