// What the seven great cities of -city-houses-whole are made of shows (#1785): with the switch every wall and roof of theirs is laid with the painting of its own stuff, but for what stands in Left with a reason; no opening is a black hole, and what closes one is a leaf, a mat, a hide or a pane; streets differ in tone and houses a little; and without the switch nothing of it is made. The named faults stay mended: the cone's houses have thatch, the bird cliffs' have windows on their sides, the giant's market has a roof and no street's bank under it, raft huts lie at the tide line, and the hulks' walkways are narrow, of many widths and never long and straight, with hulls moored between them.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class SevenCitiesDressTests
{
    static readonly Dictionary<string, string> Left = new()
    {
        [CapKit.Glow] = "glow moss is a light, not a wall: a strip a hand wide",
        [CapKit.Lantern] = "a lantern cap is a light",
        [ConeKit.Obsidian] = "black glass: it has no grain, only what it mirrors",
        [ConeKit.Sulphur] = "the sulphur seller's wares, no wall",
        [SaltCityParts.Gypsum] = "a clear pane",
        [StiltParts.Wax] = "candles and combs, no wall",
        [CityLooks.Soot] = "straps, latches and the dark of a niche",
        [GiantCityParts.Pearl] = "a lamp's shell",
        [RookeryKit.Egg] = "eggs",
    };

    static IEnumerable<string> Seven => KitBuildings.All.Where(c => c.braced).Select(c => c.id);

    static IEnumerable<KitRecipe> Dressed(string id, int seeds = 4)
    {
        var city = KitBuildings.Of(id);
        foreach (var t in city.types.Where(t => t.role != BuildingRole.Street))
            for (int seed = 0; seed < seeds; seed++)
            {
                var r = KitBuildings.Make(city, t, seed * 31 + 5);
                if (r.open && !r.Walled) r.near.AddRange(r.inside);
                yield return KitBuildings.Dressed(r, seed * 77, seed * 131);
            }
    }

    [TestCaseSource(nameof(Seven))]
    public void EveryWallAndRoofShowsItsStuff(string id)
    {
        foreach (var r in Dressed(id))
        {
            var mesh = KitMesh.Of(r);
            KitGrain.LaidAll(mesh);
            foreach (var k in mesh.skins)
            {
                if (KitEven.Is(k)) Assert.IsTrue(Left.ContainsKey(KitMesh.Outdoors(k.look)), $"{id}, {r.type}: {k.look} is drawn in one even colour");
                else Assert.IsNotNull(k.grain, $"{id}, {r.type}: {k.look}");
            }
        }
    }

    [TestCaseSource(nameof(Seven))]
    public void EveryOpeningIsClosed(string id)
    {
        foreach (var r in Dressed(id, 8)) Assert.IsTrue(CityDress.Closed(r), $"{id}, {r.type} has an open black hole");
    }

    [TestCaseSource(nameof(Seven))]
    public void StreetsDifferAndHousesALittle(string id)
    {
        var tones = Enumerable.Range(0, 40).Select(street => Enumerable.Range(0, 60).Select(house => CityDress.ToneOf(street * 77, house * 131)).ToList()).ToList();
        Assert.AreEqual(CityDress.Tones, tones.Select(t => t.GroupBy(x => x).OrderByDescending(g => g.Count()).First().Key).Distinct().Count());
        foreach (var t in tones) Assert.Greater(t.GroupBy(x => x).Max(g => g.Count()), 30, "a street has a tone of its own");
        var house = KitBuildings.Of(id).types.First(t => t.role == BuildingRole.House);
        var seen = Enumerable.Range(0, 24).Select(i => string.Join(",", KitBuildings.Dressed(KitBuildings.Make(KitBuildings.Of(id), house, 5), i * 77, i * 131).near.Select(s => s.look).Distinct().OrderBy(l => l))).Distinct().Count();
        Assert.GreaterOrEqual(seen, 3, $"{id}: all its houses are alike");
    }

    [Test]
    public void WithoutTheSwitchNoneOfItIsMade()
    {
        foreach (string id in Seven)
        {
            Assert.IsFalse(KitBuildings.Grained(id));
            Assert.IsNull(KitBuildings.StreetWall(id));
        }
        var blocks = new CityBlocks { waitingLaid = false };
        var kind = ConeKit.City.types.First(t => t.name == "workshop");
        blocks.Add(new CityPlot { type = new BuildingType(kind.name, kind.role, kind.frontage, kind.depth) { kit = kind.name, kitCity = "cone" }, at = Vector2.zero, front = Vector2.up, width = kind.frontage, depth = kind.depth }, _ => 2f, 0f);
        blocks.DressPieces();
        Assert.IsFalse(blocks.kits.Single().recipe.dressed);
    }

    [Test]
    public void AConeHouseHasThatchAndABirdCliffHouseWindowsOnItsSides()
    {
        foreach (var r in Dressed("cone").Where(r => r.role is BuildingRole.House or BuildingRole.PoorHouse)) Assert.IsTrue(r.near.Exists(s => s.look is CityLooks.FernNew or CityLooks.FernOld or CityLooks.FernGrey && Mathf.Max(s.size.x, s.size.z) > 3f), $"{r.type} has no thatch to be seen against the mountain");
        foreach (var r in Dressed("rookery").Where(r => r.type == "gallery house"))
        {
            Assert.IsTrue(CityDressParts.Body(r, out var lo, out var hi));
            Assert.IsTrue(r.near.Exists(s => s.look == CityLooks.ScrapedSkin && s.at.x < lo.x + 0.3f), "a blind left side");
            Assert.IsTrue(r.near.Exists(s => s.look == CityLooks.ScrapedSkin && s.at.x > hi.x - 0.3f), "a blind right side");
        }
    }

    [Test]
    public void TheGiantsMarketHasARoofAndNoStreetsBankUnderIt()
    {
        var market = Dressed("giant").First(r => r.role == BuildingRole.Market);
        Assert.IsTrue(market.near.Exists(s => s.look == CityLooks.ShellNew && s.at.y > 2.8f && s.size.x > 2f));
        var plan = new CityPlan { theme = CityThemes.Find("giant"), market = Vector2.zero, marketRadius = 30f, quay = new Vector2(0f, 200f) };
        plan.streets.Add(new CityStreet { level = true, way = new Way { halfWidth = 3f, points = { new(-80f, 8f, 0f), new(80f, 8f, 0f) } } });
        Assert.AreEqual(Vector2.zero, CityMarketPlace.MarketPlace(plan, 14f, 10f, _ => 6f, out _, out _));
        var at = CityMarketPlace.MarketPlace(plan, 14f, 10f, _ => 6f, out _, out _, true);
        Assert.Greater(Mathf.Abs(at.y), 3f + 5f - 0.1f, "the street's bank runs through the market");
        Assert.Less(at.magnitude, 40f);
    }

    [Test]
    public void ARaftHutLiesAtTheTideLineAndOneUpTheSlopeStandsOnLowStilts()
    {
        var kind = StiltKit.City.types.First(t => t.role == BuildingRole.PoorHouse);
        KitRecipe At(float high)
        {
            var blocks = new CityBlocks { waitingLaid = true };
            blocks.Add(new CityPlot { type = new BuildingType(kind.name, kind.role, kind.frontage, kind.depth) { kit = kind.name, kitCity = "stilt" }, at = Vector2.zero, front = Vector2.up, width = kind.frontage, depth = kind.depth }, _ => high, 0f);
            return blocks.kits.Single().recipe;
        }
        Assert.Less(At(0.8f).doors[0].at.y, 0.5f);
        Assert.Greater(At(6f).doors[0].at.y, 0.7f);
    }

    [Test]
    public void TheHulksWalkwaysAreNarrowUnevenAndLinedWithHulls()
    {
        var plan = new CityPlan { theme = CityThemes.Find("hulks") };
        var line = new Way { halfWidth = 3f };
        for (float x = 0f; x <= 120f; x += 2f) line.points.Add(new Vector3(x, 1.5f, 0f));
        plan.streets.Add(new CityStreet { kind = CityStreetKind.Walkway, way = line });
        var laid = CityAfloat.Walkways(plan, _ => -30f, 0f);
        Assert.AreEqual(20, laid.Count);
        Assert.LessOrEqual(laid.Max(k => k.recipe.depth), CityAfloat.WalkWide);
        Assert.Greater(laid.Select(k => Mathf.Round(k.recipe.depth * 10f)).Distinct().Count(), 5, "widths");
        Assert.Greater(laid.Select(k => Mathf.Round((k.turn * Vector3.right).z * 100f)).Distinct().Count(), 8, "it runs straight");
        var moored = CityAfloat.Moored(plan, new(), new(), _ => -30f, 0f);
        Assert.Greater(moored.Count, 12);
        foreach (var k in moored) Assert.AreEqual(-k.recipe.waterline, k.corner.y, 0.01f);
        foreach (var r in Dressed("hulks").Where(r => r.type is "middling hull" or "great hull")) Assert.Greater(r.near.Max(s => s.at.y + s.size.y * 0.5f), r.near.Where(s => s.look is CityLooks.TarBlack or CityLooks.TarBrown).Min(s => s.at.y) + 6f, $"{r.type} has no mast");
    }
}
