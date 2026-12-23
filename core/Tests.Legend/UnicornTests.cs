// A unicorn's tracks (K45): only on lantern moss islands strange enough with fresh water, one night in every three and never two in a block of three, from an hour after dark; not one print in the water, in a rock or a trunk, or off the ground, and the whole way gentle enough for a player to walk; the prints light one after another at a walk, two to a stride of 0.9 m, fade over ten minutes, so the bright end is the way it went, and show nothing by day; the same on a second making.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class UnicornTests
{
    static (UnicornIsland island, IslandShape shape, System.Collections.Generic.List<Vector3> solids, int seed)[] islands;

    static (UnicornIsland island, IslandShape shape, System.Collections.Generic.List<Vector3> solids, int seed)[] Islands => islands ??= new[] { 1, 2, 3, 4 }.AsParallel().AsOrdered().Select(seed =>
    {
        var (placed, w) = LegendGrounds.WorldOf(seed);
        foreach (var p in LegendGrounds.Mossed(placed, w))
        {
            var (shape, sites) = IslandsKeptInTheCore.Settled(seed, p, w);
            if (shape.rivers.Count == 0) continue;
            var island = LegendGrounds.Unicorn(seed, p, shape, sites, true);
            if (island.HasWater) return (island, shape, LegendGrounds.Solids(seed, shape, sites, true, 0f), seed);
        }
        throw new System.InvalidOperationException($"seed {seed} has none");
    }).ToArray();

    static HoofTrack[] Tracks(UnicornIsland island) => Enumerable.Range(1, 30).Select(k => island.On(k)).Where(t => t != null).ToArray();

    [Test]
    public void OneNightInThree()
    {
        foreach (var (island, _, _, seed) in Islands)
        {
            for (int block = 0; block < 10; block++) Assert.AreEqual(1, Enumerable.Range(block * 3, 3).Count(k => island.Drinks(k)), $"seed {seed}");
            Assert.That(Tracks(island).Length, Is.InRange(8, 12), $"seed {seed}");
        }
    }

    [Test]
    public void NoPrintInTheWaterInARockOrOffTheGround()
    {
        int prints = 0;
        foreach (var (island, shape, solids, seed) in Islands)
            foreach (var t in Tracks(island))
            {
                Assert.GreaterOrEqual(t.prints.Count, 0.95f * 2f * t.trail.length / LegendSettings.Default.stride, $"seed {seed}: few are left out");
                foreach (var p in t.prints)
                {
                    prints++;
                    Assert.Greater(p.height, 0.2f);
                    Assert.AreEqual(shape.Height(p.at), p.height, 1e-3f);
                    Assert.IsFalse(LegendGround.Fresh(shape, p.at), $"seed {seed}: in the water");
                    Assert.IsFalse(solids.Any(s => (new Vector2(s.x, s.y) - p.at).sqrMagnitude < s.z * s.z), $"seed {seed}: in a rock or a trunk");
                }
            }
        System.Console.WriteLine($"{prints} prints");
        Assert.Greater(prints, 10000);
    }

    [Test]
    public void APlayerCanWalkTheWholeWay()
    {
        float steepest = 0f;
        foreach (var (island, shape, _, seed) in Islands)
            foreach (var t in Tracks(island))
                for (float s = 0f; s + 1f < t.trail.length; s += 1f)
                {
                    float grade = Mathf.Abs(shape.Height(t.trail.At(s + 1f)) - shape.Height(t.trail.At(s)));
                    steepest = Mathf.Max(steepest, grade);
                }
        System.Console.WriteLine($"steepest metre {steepest:0.00}");
        Assert.Less(steepest, 1f, "never over 45 degrees along the way");
    }

    [Test]
    public void ItGoesToTheWaterAndUpAwayFromIt()
    {
        foreach (var (island, shape, _, seed) in Islands)
            foreach (var t in Tracks(island))
            {
                float near = float.MaxValue, highest = 0f, atWater = 0f;
                for (float s = 0f; s < t.trail.length; s += 1f)
                {
                    var p = t.trail.At(s);
                    float off = Mathf.Min(8f, Enumerable.Range(0, 24).Min(k => Enumerable.Range(1, 8).Select(r => (float)r).FirstOrDefault(r => LegendGround.Fresh(shape, p + new Vector2(Mathf.Cos(k * 0.2618f), Mathf.Sin(k * 0.2618f)) * r)) is var r && r > 0f ? r : 99f));
                    if (off < near)
                    {
                        near = off;
                        atWater = s;
                    }
                    if (s > t.leavesWaterAt * 0.8f) highest = Mathf.Max(highest, shape.Height(p));
                }
                Assert.Less(near, 8f, $"seed {seed} night {t.night}: it comes to the water");
                Assert.Greater(atWater, 20f, $"seed {seed}: out of the trees first");
                Assert.Greater(highest, 2f);
            }
    }

    [Test]
    public void ThePrintsLightInTurnAndFadeOverTenMinutesByNightAlone()
    {
        var (island, _, _, _) = Islands[0];
        var t = Tracks(island)[0];
        Assert.AreEqual(0f, t.prints.Max(p => island.Glow(p, t.begins - 1.0)), "none before it sets out");
        double done = t.begins + t.trail.length / 1.5 + 1.0;
        Assert.Greater(island.Shown(done), 0.9f, "still dark when it has gone");
        Assert.Greater(island.Glow(t.prints[t.prints.Count - 1], done), 0.9f);
        for (int k = 40; k < t.prints.Count - 40; k += 40) Assert.Less(island.Glow(t.prints[k], done), island.Glow(t.prints[k + 40], done), "brighter the way it went");
        for (int k = 2; k < t.prints.Count; k += 2) Assert.Greater(t.prints[k].made, t.prints[k - 2].made);
        Assert.AreEqual(0f, t.prints[0].Glow(t.prints[0].made + 600.0, 600f));
        double noon = t.begins + PaceSettings.Default.DaySeconds * 0.6;
        Assert.AreEqual(0f, island.Shown(noon));
        double dark = t.begins - PaceSettings.Default.DaySeconds / 24.0;
        Assert.AreEqual(LegendSettings.Default.darkSun, island.SunUp(dark), 1f, "an hour after dark");
    }

    [Test]
    public void TheSameOnASecondMaking()
    {
        const int Seed = 2;
        var (placed, w) = LegendGrounds.WorldOf(Seed);
        var a = Islands[1].island;
        var p = placed.First(x => x.key == a.key);
        var (shape, sites) = IslandsKeptInTheCore.Settled(Seed, p, w);
        var b = LegendGrounds.Unicorn(Seed, p, shape, sites, true);
        var first = Tracks(a);
        var second = Tracks(b);
        Assert.AreEqual(first.Length, second.Length);
        for (int k = 0; k < first.Length; k++)
        {
            Assert.AreEqual(first[k].begins, second[k].begins);
            CollectionAssert.AreEqual(first[k].prints.Select(x => x.at), second[k].prints.Select(x => x.at));
        }
    }

    [Test]
    public void APrintPointsTheWayItWent()
    {
        float ahead = 0f, behind = 0f;
        for (float x = -0.07f; x < 0.07f; x += 0.002f)
            for (float y = 0.03f; y < 0.065f; y += 0.002f)
            {
                if (HoofPrint.Holds(new Vector2(x, y))) ahead++;
                if (HoofPrint.Holds(new Vector2(x, -y))) behind++;
            }
        Assert.Less(ahead, behind * 0.8f, "narrower at the toe");
        Assert.IsFalse(HoofPrint.Holds(Vector2.zero), "cloven");
    }
}
