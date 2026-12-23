// The valley isle's fire running uphill (#1621), without Unity: on a made hillside of the valley's own grass, in calm air, a minute's fire reaches as far down as up on the flat, twice as far up at 10 degrees and about four times at 20; on the isle's own 14 degree hill a fire lit at the foot runs up it; ground wet by a crew holds it; how ragged the uphill front is; no chance is drawn; and each part of a tick it takes is a small one.
using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Chem;
using NUnit.Framework;
using UnityEngine;

public class UphillFireTests
{
    const int Size = 1728, Seen = 192, Minute = 360, Slope = 400;
    const float Cell = 1.5f, Unit = 0.01f;
    static readonly (int x, int y)[] TrialsCorners = { (300, 300), (700, 1100), (1200, 500), (500, 900), (1000, 1300), (200, 1500) };
    static readonly (int x, int y) Spot = (892, 1292);

    static readonly (int x, int y)[] TrialsSpots = TrialsCorners.Select(c => (c.x + Seen, Math.Min(c.y + Seen, Size - 1 - Seen))).ToArray();

    static string Find(params string[] rel)
    {
        string path = Path.Combine(rel);
        var dir = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (dir != null && !Directory.Exists(Path.Combine(dir.FullName, path))) dir = dir.Parent;
        Assert.That(dir, Is.Not.Null, path);
        return Path.Combine(dir.FullName, path);
    }

    static Rules ReadRules() => ValleyChemistry.ReadRules(Find("unity", "Assets", "StreamingAssets", "Chemistry"));

    static ValleyCells Hill(float degrees, uint seed, bool turned, int middle)
    {
        double rise = Math.Tan(degrees * Math.PI / 180.0) * Cell / Unit;
        int n = Size * Size, most = int.MinValue, least = int.MaxValue;
        var rows = new byte[n * 3];
        for (int y = 0; y < Size; y++)
            for (int x = 0; x < Size; x++)
            {
                int k = y * Size + x, h = (int)Math.Round(Math.Clamp(turned ? y - middle : middle - y, -Slope, Slope) * rise);
                most = Math.Max(most, h);
                least = Math.Min(least, h);
                rows[2 * k] = (byte)h;
                rows[2 * k + 1] = (byte)(h >> 8);
                rows[2 * n + k] = (byte)MadeLook.Mid;
            }
        string looks = string.Join(", ", Enum.GetNames(typeof(MadeLook)).Select(l => "\"" + l + "\""));
        string header = string.Format(CultureInfo.InvariantCulture, "{{ \"cells\": [{0}, {0}], \"cellMetres\": {1}, \"heightUnit\": {2}, \"looks\": [{3}], \"highest\": {4}, \"lowest\": {5} }}", Size, Cell, Unit, looks, most, least);
        return new ValleyCells(IsleFileGround.Of(header, rows), $"hill-{degrees}-{turned}", seed);
    }

    static ValleyChemistry OnHill(ValleyCells hill, (int x, int y) at, out Vector2[] here)
    {
        var v = new ValleyChemistry(ReadRules(), hill) { HomeHour = ValleyChemistryTests.MeanHour() };
        here = new[] { v.MetresOf(at.x, at.y) };
        v.Step(here);
        Assert.That(v.cells.HourWetness, Is.Zero);
        return v;
    }

    static bool[,] BurntOf(ValleyChemistry v)
    {
        var made = new Cell();
        var burnt = new bool[v.cells.W, v.cells.H];
        for (int y = 0; y < v.cells.H; y++)
            for (int x = 0; x < v.cells.W; x++)
            {
                if (!v.world.IsActiveAt(x, y)) continue;
                v.cells.Make(x, y, made);
                var c = v.world.At(x, y);
                burnt[x, y] = c.Fire > 0 || c.T != made.T;
            }
        return burnt;
    }

    static (int up, int down, int burnt, double ragged) HillFire(ValleyCells hill, (int x, int y) at, bool turned)
    {
        var v = OnHill(hill, at, out var here);
        v.Light(at.x, at.y);
        for (int t = 0; t < Minute; t++) v.Step(here);
        Assert.That(v.Rng, Is.EqualTo(ValleyChemistry.Seed), "the dice' stream untouched");
        int up = 0, down = 0, n = 0, west = 0, east = 0;
        var head = new int[2 * Seen + 1];
        Array.Fill(head, -1);
        var made = new Cell();
        for (int dy = -Seen; dy <= Seen; dy++)
            for (int dx = -Seen; dx <= Seen; dx++)
            {
                if (!v.world.IsActiveAt(at.x + dx, at.y + dy)) continue;
                v.cells.Make(at.x + dx, at.y + dy, made);
                var c = v.world.At(at.x + dx, at.y + dy);
                if (c.Fire <= 0 && c.T == made.T) continue;
                int along = turned ? dy : -dy;
                n++;
                up = Math.Max(up, along);
                down = Math.Max(down, -along);
                west = Math.Max(west, -dx);
                east = Math.Max(east, dx);
                head[dx + Seen] = Math.Max(head[dx + Seen], along);
            }
        int quarter = (east + west) / 4;
        var edge = head.Skip(Seen - west + quarter).Take(east + west + 1 - 2 * quarter).Where(h => h >= 0).ToList();
        double mean = edge.Average();
        return (up, down, n, Math.Sqrt(edge.Sum(h => (h - mean) * (h - mean)) / edge.Count));
    }

    static (double ratio, double ragged) Mean(float degrees, uint seed)
    {
        var all = new (int up, int down, int burnt, double ragged)[2 * TrialsSpots.Length];
        Parallel.For(0, all.Length, i => all[i] = HillFire(Hill(degrees, seed, i % 2 == 1, TrialsSpots[i / 2].y), TrialsSpots[i / 2], i % 2 == 1));
        double up = all.Average(a => a.up), down = all.Average(a => a.down), ragged = all.Average(a => a.ragged);
        TestContext.Out?.WriteLine($"UPHILL FIRE a minute on a made hill of {degrees} degrees, grass seed {seed}, the mean of {all.Length}: {up:0} cells up, {down:0} down, {up / down:0.00} to 1, {all.Average(a => a.burnt):0} burnt; the uphill front out of line {ragged:0.0} cells ({string.Join(" ", all.Select(a => a.ragged.ToString("0.0", CultureInfo.InvariantCulture)))}); each up/down {string.Join(" ", all.Select(a => $"{a.up}/{a.down}"))}");
        return (up / down, ragged);
    }

    [Test, Category("Smoke")]
    public void TheShareRisesWithTheSlopeAndTheCatch()
    {
        double Rise(double degrees) => Math.Tan(degrees * Math.PI / 180.0);
        Assert.That(new[] { 0.0, 10.0, 20.0, 30.0 }.Select(d => UphillFire.Share(Rise(d), 1.0)), Is.EqualTo(new[] { 0, 175, 360, 572 }));
        Assert.That(UphillFire.Share(-Rise(20), 1.0), Is.Zero, "nothing downhill");
        Assert.That(UphillFire.Share(Rise(20), 0.0), Is.Zero, "nothing on what does not burn");
        Assert.That(UphillFire.Share(Rise(20), 0.5 / 0.35), Is.EqualTo(514), "dry grass");
        Assert.That(UphillFire.Share(Rise(20), 0.22 / 0.35), Is.EqualTo(226), "lush grass");
    }

    [Test]
    public void AFireRunsFurtherUpAHillThanDownIt()
    {
        var (up, down, _, _) = HillFire(Hill(20f, 1, false, Spot.y), Spot, false);
        Assert.That(up, Is.GreaterThan(2.5 * down));
    }

    [TestCase(0f, 1u, 0.85, 1.15), TestCase(10f, 1u, 1.7, 2.3), TestCase(20f, 1u, 3.5, 5.0), TestCase(10f, 2u, 1.4, 2.3), TestCase(20f, 2u, 2.8, 5.0), TestCase(10f, 3u, 1.4, 2.3), TestCase(20f, 3u, 2.8, 5.0), Category("Long")]
    public void FurtherUpTheSteeperAndLevelOnTheFlat(float degrees, uint seed, double least, double most)
    {
        var fires = Mean(degrees, seed);
        Assert.That(fires.ratio, Is.InRange(least, most), "as far up for each cell down");
        Assert.That(fires.ragged, Is.GreaterThan(ValleyChemistryTests.RaggedCells), "the uphill front no straight side");
    }

    static readonly (int x, int y) Foot = (1232, 156), Top = (1242, 215);

    [Test]
    public void AFireAtTheFootOfTheIslesHillRunsUpIt()
    {
        var v = ValleyChemistry.Read(Find("unity", "Assets", "StreamingAssets", "Chemistry"), Find("unity", "Assets", "StreamingAssets", "ValleyIsle"));
        v.HomeHour = ValleyChemistryTests.MeanHour();
        var g = v.cells.ground;
        var up = new Vector2(Top.x - Foot.x, Top.y - Foot.y);
        float degrees = Mathf.Atan((g.HeightOf(Top.x, Top.y) - g.HeightOf(Foot.x, Foot.y)) / (up.magnitude * g.cell)) * Mathf.Rad2Deg;
        up = up.normalized;
        var here = new[] { v.MetresOf(Foot.x, Foot.y) };
        v.Step(here);
        for (int k = -2; k <= 2; k++) v.Light(Foot.x + Mathf.RoundToInt(-up.y * 3 * k), Foot.y + Mathf.RoundToInt(up.x * 3 * k));
        for (int t = 1; t < Minute; t++) v.Step(here);
        var burnt = BurntOf(v);
        double most = 0, least = 0;
        int n = 0;
        for (int y = 0; y < v.cells.H; y++)
            for (int x = 0; x < v.cells.W; x++)
            {
                if (!burnt[x, y]) continue;
                n++;
                double along = (x - Foot.x) * up.x + (y - Foot.y) * up.y;
                most = Math.Max(most, along);
                least = Math.Min(least, along);
            }
        TestContext.Out?.WriteLine($"UPHILL FIRE a minute from the foot of the isle's {degrees:0.0} degree hill, still: {most:0} cells up, {-least:0} down, {n} burnt, {v.Uphill.Lit} lit by the slope");
        Assert.That(degrees, Is.InRange(13f, 15f));
        Assert.That(most, Is.InRange(58, 75), "39 before the fire knew the slope");
        Assert.That(v.Rng, Is.EqualTo(ValleyChemistry.Seed));
    }

    [Test]
    public void WetGroundAboveHoldsTheFireLonger()
    {
        var hill = Hill(20f, 1, false, Spot.y);
        int Above(bool wet)
        {
            var v = OnHill(hill, Spot, out var here);
            for (int dx = -60; wet && dx <= 60; dx += 3) v.Wet(Spot.x + dx, Spot.y - 12, 3, 1);
            for (int t = 0; t < 12; t++) v.Step(here);
            v.Light(Spot.x, Spot.y);
            for (int t = 0; t < 100; t++) v.Step(here);
            var burnt = BurntOf(v);
            int n = 0;
            for (int y = Spot.y - Seen; y < Spot.y - 16; y++)
                for (int x = Spot.x - Seen; x < Spot.x + Seen; x++)
                    if (burnt[x, y]) n++;
            return n;
        }
        int dry = Above(false), damp = Above(true);
        TestContext.Out?.WriteLine($"UPHILL FIRE past a line wet across a 20 degree hill: {damp} cells burnt, {dry} with no line");
        Assert.That(dry, Is.GreaterThan(100));
        Assert.That(damp, Is.LessThan(0.7 * dry));
    }

    [Test]
    public void APartReadsAFewChunksOrLightsAFewCellsAndIsSoonDone()
    {
        var v = OnHill(Hill(20f, 1, false, Spot.y), Spot, out var here);
        v.Light(Spot.x, Spot.y);
        int climbs = 0, mostLit = 0, mostClimbs = 0;
        for (int t = 0; t < 200; t++)
        {
            int parts = 0;
            for (bool ticked = false; !ticked;)
            {
                if (v.Coming == ValleyChemistry.Part.Climb) parts++;
                int lit = v.Uphill.Lit;
                ticked = v.StepOne(here);
                mostLit = Math.Max(mostLit, v.Uphill.Lit - lit);
            }
            climbs += parts;
            mostClimbs = Math.Max(mostClimbs, parts);
        }
        TestContext.Out?.WriteLine($"UPHILL FIRE 200 ticks up a 20 degree hill: {climbs} parts, at most {mostClimbs} a tick, at most {mostLit} cells lit in one, {v.Uphill.Lit} lit in all, {v.Uphill.Owing} cells still owed a share");
        Assert.That(climbs, Is.GreaterThan(0));
        Assert.That(mostLit, Is.InRange(1, UphillFire.LitAPart));
        Assert.That(mostClimbs, Is.LessThanOrEqualTo(v.Awake / UphillFire.ChunksAPart + 4));
    }
}
