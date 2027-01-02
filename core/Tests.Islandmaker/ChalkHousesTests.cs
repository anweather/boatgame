// The chalk city's houses in their real shape (-chalk-houses, KitBuildings.Waits): each of its kinds has a recipe that makes a building, and is laid as that recipe with the switch and as a plain block without; in a whole chalk city none is left a plain block, every doorway and window is closed, and the way to a door never lies over its sill, whatever the slope.
using NUnit.Framework;
using System.Linq;
using UnityEngine;

public class ChalkHousesTests
{
    static CityBlocks Laid(string kind, bool on)
    {
        var kit = System.Array.Find(ChalkKit.City.types, t => t.name == kind);
        var type = new BuildingType(kind, kit.role, kit.frontage, kit.depth) { kit = kind, kitCity = ChalkKit.Id };
        var blocks = new CityBlocks { waitingLaid = on };
        blocks.Add(new CityPlot { type = type, at = new Vector2(10f, -4f), front = Vector2.up, width = kit.frontage, depth = kit.depth }, _ => 2f, 0f);
        return blocks;
    }

    [Test]
    public void EverybodyHasTheHousesAndOneWordLeavesThemOut()
    {
        bool In(string[] typed, bool normal) => AllNew.Started(typed, normal, false).Contains(KitBuildings.WaitingFlag);
        Assert.IsTrue(In(new[] { "Boat" }, true));
        Assert.IsTrue(AllNew.Started(new[] { "Boat" }, true, true).Contains(KitBuildings.WaitingFlag));
        Assert.IsFalse(In(new[] { "Boat", AllNew.Without, "chalk-houses" }, true));
        Assert.IsFalse(In(new[] { "Boat", AllNew.Nothing }, true));
        Assert.IsFalse(In(new[] { "Boat" }, false), "the tools that compare ask for it");
        Assert.AreEqual(1, SameWorld.Same.Count(s => s.flag == KitBuildings.WaitingFlag), "two friends have it alike or are told");
    }

    [Test]
    public void EveryKindIsItsRecipeWithTheSwitchAndAPlainBlockWithout()
    {
        foreach (string kind in ChalkKit.City.waiting)
        {
            Assert.IsFalse(CityBlocks.FromRecipe.Contains(kind), $"{kind} is drawn without the switch already");
            Assert.AreEqual(0, Laid(kind, false).kits.Count, kind);
            var kits = Laid(kind, true).kits;
            Assert.AreEqual(1, kits.Count, kind);
            Assert.Greater(kits[0].recipe.near.Count, 10, $"{kind}'s parts");
        }
    }

    static readonly System.Lazy<(CityPlan plan, CityBlocks blocks, System.Func<Vector2, float> ground)> city = new(() =>
    {
        CityPlanTests.OnlyInPlay(6, "chalk");
        var (shape, sites) = CityPlanTests.Settle(6, "chalk");
        float Ground(Vector2 p) => Mathf.Max(shape.Height(p), shape.banks.Masonry(p));
        var blocks = new CityBlocks { waitingLaid = true };
        foreach (var p in sites.city.plots) blocks.Add(p, Ground, 0f, sites.city.slip);
        blocks.Market(sites.city, Ground);
        blocks.DressPieces();
        return (sites.city, blocks, Ground);
    });

    [Test]
    public void NoHouseOfTheChalkCityIsAPlainBlock()
    {
        var (plan, blocks, _) = city.Value;
        var plain = plan.plots.Where(p => CityBlocks.Drawn(p) && !CityBlocks.HoldsWater(p) && !blocks.kits.Exists(k => k.plot == p)).Select(p => p.type.kit ?? p.type.name).ToList();
        Assert.IsEmpty(plain);
        Assert.AreEqual(0, blocks.doors.triangles.Count, "a plain block's black door");
        Assert.Greater(blocks.kits.Count, 200);
        foreach (var k in blocks.kits) Assert.IsFalse(k.recipe.near.Exists(s => s.look is ChalkCityParts.Flint or ChalkCityParts.RoofStraw), $"{k.recipe.type} still wears the plain flint or straw");
    }

    [Test]
    public void EveryOpeningIsClosedByItsDoorOrItsPanes()
    {
        foreach (var type in ChalkKit.City.types)
            for (int seed = 0; seed < 8; seed++)
            {
                var r = KitBuildings.Dressed(KitBuildings.Make(ChalkKit.City, type, seed), seed * 77, seed * 131);
                Assert.IsTrue(ChalkCityDress.Closed(r), $"{type.name} {seed} has an open black hole");
                if (type.role is not (BuildingRole.House or BuildingRole.PoorHouse)) continue;
                var door = r.doors[0];
                var leaf = r.near.Where(s => s.look is CityLooks.RoughOak or CityLooks.AgedOak && s.size.y > 1.5f && s.size.x > door.wide * 0.8f && Mathf.Abs(s.at.x - door.at.x) < 0.1f && s.at.z < door.at.z + 0.6f).ToList();
                Assert.IsNotEmpty(leaf, $"{type.name} {seed} has no door leaf");
                foreach (var s in r.near.Where(s => s.look == CityLooks.ChalkBlocks))
                {
                    s.Bounds(out var lo, out var hi);
                    Assert.IsFalse(lo.y < door.high && lo.z < door.at.z + 0.1f && hi.x > door.at.x - door.wide * 0.5f + 0.01f && lo.x < door.at.x + door.wide * 0.5f - 0.01f, $"{type.name} {seed}: a corner block stands in its doorway");
                }
            }
    }

    [Test]
    public void TheWayToADoorNeverLiesOverItsSill()
    {
        var (plan, blocks, ground) = city.Value;
        int doors = 0, steps = 0;
        foreach (var (kit, door, front, floor) in blocks.Sills())
        {
            string which = $"{blocks.kits[kit].recipe.type} at {door.x:0},{door.y:0}";
            doors++;
            for (float t = 0f; t <= 0.3f; t += 0.1f) Assert.LessOrEqual(ground(door + front * t), floor + 0.02f, $"{which}: the ground lies over its sill");
            var way = CityDoorSteps.Way(door, front, floor, CityPaving.PathFor(plan, door, front), ground);
            float y = floor;
            foreach (var p in way)
            {
                Assert.LessOrEqual(Mathf.Abs(p.y0 - y), CityDoorSteps.RiserMost + 0.01f, $"{which}: a step of {p.y0 - y:0.00} m, {p.from:0.0} m out");
                Assert.LessOrEqual(Mathf.Abs(p.y1 - p.y0), CityDoorSteps.PathMost * (p.to - p.from) + 0.01f, $"{which}: a slope too steep to walk");
                if (p.from < 0.5f) Assert.LessOrEqual(Mathf.Max(p.y0, p.y1), floor + CityDoorSteps.RiserMost, $"{which}: the way lies over the doorway");
                if (p.Step) steps++;
                y = p.y1;
            }
            var laid = blocks.kits[kit];
            foreach (var (centre, size, turn) in CityDoorSteps.Solid(way, door, front, laid.corner, laid.turn))
            {
                var top = laid.corner + laid.turn * (centre + turn * new Vector3(0f, size.y * 0.5f, 0f));
                float out_ = Vector2.Dot(new Vector2(top.x, top.z) - door, front);
                var on = way.First(p => out_ <= p.to + 0.01f);
                Assert.Less(Mathf.Abs(top.y - Mathf.Lerp(on.y0, on.y1, (out_ - on.from) / (on.to - on.from))), CityDoorSteps.RiserMost, $"{which}: what holds a foot is not where the step is drawn");
            }
        }
        Assert.Greater(doors, 200);
        TestContext.Out?.WriteLine($"{doors} doors, {steps} steps, {blocks.kits.Where(k => k.recipe.dressed && k.plot != null).Average(k => k.corner.y - k.plot.floor):0.00} m the floors are raised on the mean, {blocks.kits.Where(k => k.recipe.dressed && k.plot != null).Max(k => k.corner.y - k.plot.floor):0.00} at most");
    }

    const float Tile = 64f;

    [Test]
    public void TheWallsOfAFarHouseWearTheirFlint()
    {
        var kits = city.Value.blocks.kits.Where(k => k.plot != null).ToList();
        var afar = new CityAfar(kits.ConvertAll(k => new CityAfar.Asked(k.recipe, true))).Toned();
        float walls = 0f, painted = 0f;
        int tiles = 0, draws = 0, triangles = 0, before = 0;
        foreach (var tile in Enumerable.Range(0, kits.Count).GroupBy(i => (Mathf.FloorToInt(kits[i].corner.x / Tile), Mathf.FloorToInt(kits[i].corner.z / Tile))))
        {
            KitMesh now = new() { plain = true }, flat = new() { plain = true };
            var pictured = afar.WidestWalls(tile);
            foreach (int i in tile)
            {
                afar.Plain(i, now, kits[i].corner, kits[i].turn, kits[i].mirrored, pictured);
                afar.Plain(i, flat, kits[i].corner, kits[i].turn, kits[i].mirrored);
            }
            CityAfar.WallsPainted(now, pictured);
            foreach (var k in now.skins.Where(k => k.look != KitAfar.Look)) Assert.IsTrue(k.grain != null && k.uvs.Count == k.vertices.Count, $"{k.look} is laid with no picture");
            walls += flat.skins.Sum(Upright);
            painted += now.skins.Where(k => k.grain != null).Sum(Upright);
            tiles++;
            draws += now.skins.Count(k => k.grain != null);
            triangles += now.Triangles;
            before += flat.Triangles;
        }
        TestContext.Out?.WriteLine($"{tiles} tiles, {draws} draws more were all of them in sight, {painted / walls:0.00} of the upright faces wear a picture");
        Assert.AreEqual(before, triangles, "a picture asks for no triangle");
        Assert.LessOrEqual(draws, tiles * 2);
        Assert.Greater(painted / walls, 0.5f, "the walls past the near line are flat");
    }

    static float Upright(KitMesh.Skin k)
    {
        float sum = 0f;
        for (int t = 0; t < k.triangles.Count; t += 3)
        {
            var a = k.vertices[k.triangles[t]];
            var n = Vector3.Cross(k.vertices[k.triangles[t + 1]] - a, k.vertices[k.triangles[t + 2]] - a);
            if (Mathf.Abs(n.normalized.y) < 0.3f) sum += n.magnitude * 0.5f;
        }
        return sum;
    }
}
