// A great city's lit windows (F53): the kit's window parts are where a house's light shows (a wall's sill openings, the bone city's loft door and the strips through a lived-in house's baleen ends, never in its doorway); near, a window lights after dark by who is in, each house at its own time; far, the skyline's homes are lit from dusk to their bedtime, gathered into points within the far bar. A house's glows (F55): a lived-in rib house's light through both its kelp sides, never over a door, and a kelp hut's at its smoke hole on its point, lit while someone is awake and, while all sleep, an ember only in the third of houses whose windows keep theirs.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class CityWindowsTests
{
    const int Loft = 4;

    [Test]
    public void ARibHouseShowsItsLightThroughBothBaleenEndsButNotItsDoorway()
    {
        var r = KitBuildings.Make("bone", "rib house", 5f, 9f, 7, 0);
        Assert.That(r.windows.Count, Is.GreaterThanOrEqualTo(4), "panes behind the plates at the front and the back");
        Assert.That(r.windows.All(w => w.look == CityLooks.Window));
        var door = r.doors[0];
        foreach (var w in r.windows)
        {
            w.Bounds(out var lo, out var hi);
            bool front = hi.z < r.depth * 0.5f;
            if (!front) continue;
            Assert.That(hi.x <= door.at.x - door.wide * 0.5f || lo.x >= door.at.x + door.wide * 0.5f, $"a pane across the doorway at {lo.x:0.00} to {hi.x:0.00}, the door at {door.at.x:0.00}");
        }
    }

    [Test]
    public void TheLoftShowsItsLightAtItsGableDoorToo()
    {
        var low = KitBuildings.Make("bone", "rib house", 5f, 9f, 7, 0);
        var loft = KitBuildings.Make("bone", "rib house", 5f, 9f, 7, Loft);
        Assert.That(loft.windows.Max(w => w.at.y), Is.GreaterThan(low.windows.Max(w => w.at.y) + 0.5f), "the loft door is high in the gable");
    }

    [Test]
    public void AWallsSillOpeningIsAWindowAndItsDoorIsNot()
    {
        var r = KitBuildings.Make("bone", "baleen maker", 5f, 9f, 3, 0);
        Assert.That(r.windows.Count, Is.GreaterThan(2), "its slit windows down its sides");
        Assert.That(r.windows.All(w => w.at.y - w.size.y * 0.5f > 0.5f), "every window stands on a sill");
    }

    [Test]
    public void AKelpHutHasNoWindowPart()
    {
        Assert.That(KitBuildings.Make("bone", "kelp hut", 4f, 6f, 5, 0).windows, Is.Empty);
    }

    [Test]
    public void ARibHouseGlowsThroughBothItsKelpSidesAboveTheGround()
    {
        foreach (var (wide, deepPlot) in new[] { (5f, 9f), (9f, 7f) })
        for (int v = 0; v < 8; v++)
        {
            var r = KitBuildings.Make("bone", "rib house", wide, deepPlot, 7, v);
            Assert.That(r.glows.Count, Is.GreaterThanOrEqualTo(4), $"variation {v}: a glow up each side");
            Assert.That(r.glows.All(g => g.look == CityLooks.Glow), $"variation {v}");
            float lowest = r.glows.Min(g => { g.Bounds(out var lo, out _); return lo.y; });
            Assert.That(lowest, Is.GreaterThan(BoneKit.SidesLow - 0.2f), $"variation {v}: clear of the ground and the renewed band");
            var mid = r.glows.Average(g => g.at.x);
            var deep = r.glows.Average(g => g.at.z);
            bool alongZ = r.glows.Max(g => g.at.x) - r.glows.Min(g => g.at.x) > r.glows.Max(g => g.at.z) - r.glows.Min(g => g.at.z);
            Assert.That(alongZ ? r.glows.Any(g => g.at.x < mid) && r.glows.Any(g => g.at.x > mid) : r.glows.Any(g => g.at.z < deep) && r.glows.Any(g => g.at.z > deep), $"variation {v}: both sides");
            foreach (var door in r.doors)
                foreach (var g in r.glows)
                {
                    g.Bounds(out var lo, out var hi);
                    if (hi.z - lo.z > 1.5f || hi.z > r.depth * 0.5f) continue;
                    Assert.That(hi.x <= door.at.x - door.wide * 0.5f || lo.x >= door.at.x + door.wide * 0.5f, $"variation {v}: a glow over the door at {door.at.x:0.00}, {lo.x:0.00} to {hi.x:0.00}");
                }
        }
    }

    [Test]
    public void AKelpHutGlowsAtItsSmokeHoleOnItsPoint()
    {
        var r = KitBuildings.Make("bone", "kelp hut", 4f, 6f, 5, 0);
        var hole = r.glows.Single(g => g.look == CityLooks.SmokeHole);
        hole.Bounds(out _, out var top);
        float kelp = r.near.Where(s => s.look == "bone.kelp").Max(s => { s.Bounds(out _, out var hi); return hi.y; });
        Assert.That(top.y, Is.GreaterThanOrEqualTo(kelp), "at the heap's point");
        Assert.That(hole.size.x, Is.LessThan(1f), "a small hole, not the hut");
    }

    [Test]
    public void TheGlowsLightWhileSomeoneIsAwakeAndEmberInTheSameThirdAsTheWindowsWhileAllSleep()
    {
        float late = CityWindows.DuskFrom + CityWindows.ComeOnOver + 0.1f;
        var seeds = Enumerable.Range(0, 200).ToList();
        Assert.That(seeds.All(s => CityWindows.Glow(s, 12f, WindowIn.Awake) == 0f), "by day");
        Assert.That(seeds.All(s => CityWindows.Glow(s, late, WindowIn.Awake) == 1f));
        Assert.That(seeds.All(s => CityWindows.Glow(s, 1f, WindowIn.Asleep) == (CityWindows.Near(s, 1f, WindowIn.Asleep) > 0f ? CityWindows.GlowAsleep : 0f)), "the same sleeping houses keep their glows' embers as their windows'");
        Assert.That(seeds.Count(s => CityWindows.Glow(s, 1f, WindowIn.Asleep) > 0f) / (float)seeds.Count, Is.EqualTo(CityWindows.EmbersSeen).Within(0.1f), "about one in three");
        Assert.That(seeds.All(s => CityWindows.Glow(s, late, WindowIn.Nobody) == 0f));
        Assert.That(seeds.All(s => CityWindows.Smokes(s, late, WindowIn.Awake) && !CityWindows.Smokes(s, 1f, WindowIn.Asleep)), "the lit wisp only while someone is up");
    }

    [Test]
    public void NearAWindowIsLitAfterDarkByWhoIsIn()
    {
        int seed = 11;
        float late = CityWindows.DuskFrom + CityWindows.ComeOnOver + 0.1f;
        Assert.That(CityWindows.Near(seed, 12f, WindowIn.Awake), Is.Zero, "by day");
        Assert.That(CityWindows.Near(seed, late, WindowIn.Awake), Is.EqualTo(1f));
        var embers = Enumerable.Range(0, 400).Count(s => CityWindows.Near(s, late + CityWindows.ComeOnOver, WindowIn.Asleep) > 0f) / 400f;
        Assert.That(embers, Is.EqualTo(CityWindows.EmbersSeen).Within(0.08f), "the embers show through some screens of those asleep");
        Assert.That(Enumerable.Range(0, 400).Max(s => CityWindows.Near(s, late + CityWindows.ComeOnOver, WindowIn.Asleep)), Is.EqualTo(CityWindows.AsleepGlow));
        Assert.That(CityWindows.Near(seed, late, WindowIn.Nobody), Is.Zero);
        Assert.That(CityWindows.Near(seed, 3f, WindowIn.Awake), Is.EqualTo(1f), "the night runs past midnight");
        Assert.That(CityWindows.Near(seed, CityWindows.DawnAt + 0.1f, WindowIn.Awake), Is.Zero, "after dawn");
    }

    [Test]
    public void TheHousesComeOnOverTheFirstOfTheDark()
    {
        var from = Enumerable.Range(0, 200).Select(CityWindows.LightsFrom).ToList();
        Assert.That(from.Min(), Is.GreaterThanOrEqualTo(CityWindows.DuskFrom));
        Assert.That(from.Max(), Is.LessThanOrEqualTo(CityWindows.DuskFrom + CityWindows.ComeOnOver));
        Assert.That(from.Max() - from.Min(), Is.GreaterThan(CityWindows.ComeOnOver * 0.8f), "not all at once");
    }

    [Test]
    public void FarMostHomesAreLitInTheEveningAndFewAfterMidnight()
    {
        var seeds = Enumerable.Range(0, 400).ToList();
        float Share(float hour) => seeds.Count(s => CityWindows.Far(s, hour) > 0f) / (float)seeds.Count;
        Assert.That(Share(12f), Is.Zero);
        Assert.That(Share(20.5f), Is.GreaterThan(0.9f));
        Assert.That(Share(2f), Is.LessThan(0.15f).And.GreaterThan(0f), "a few sit up all night");
    }

    [Test]
    public void RiksSkylineHasItsHomesLitWithinTheFarBar()
    {
        var (shape, sites) = CityPlanTests.Settle(1, "bone");
        var s = CitySkyline.Of(sites.city, p => shape.Height(p), 0f);
        var none = CitySkyline.Of(sites.city, p => shape.Height(p), 0f, false);
        TestContext.Out?.WriteLine($"{sites.city.name}: {s.windows} window points of {s.lights.Count} lights, {s.crossed} with walls ({none.crossed} with no windows), {s.Triangles} triangles");
        Assert.That(s.windows, Is.GreaterThan(30));
        Assert.That(none.windows, Is.Zero);
        Assert.That(s.lights.Count, Is.EqualTo(none.lights.Count + s.windows));
        Assert.That(s.lightHours.Count, Is.EqualTo(s.lights.Count));
        Assert.That(s.Triangles + s.lights.Count * 2, Is.LessThanOrEqualTo(KitCityCost.FarTrisBar));
        Assert.That(s.crossed, Is.GreaterThan(s.buildings / 2), "most buildings still stand out of the sea with walls");
        int lamps = s.lightHours.Count(h => h == Vector2.zero);
        Assert.That(lamps, Is.EqualTo(none.lights.Count), "the lamps carry no hours");
    }
}
