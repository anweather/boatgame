// How many draws home's land and village are handed at the places the PC and the Mac time (#1647), with everything new on: the ground, the rocks, the broken cliffs and the village as made, laid as their own steps lay them and counted as the pipeline draws them (SeenFrame): so a new look that doubles them is seen here and not first on a friend's machine. A limit is what was counted on 2026-12-24 and a sixth more; one that is broken on purpose is moved in that change's own commit, with the draws it costs named. The whole table, plants and triangles with it: tools/ashore-bench, ashorelaid where.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable, Property("Alone", "turns the broken cliffs and the made village on for every island made while it runs, and puts its own islands' world in place")]
public class DrawsTests
{
    IslandWorld before;
    System.Action asWere;
    IslandPlan plan;
    RaisedIsland island;

    [OneTimeSetUp]
    public void Raised()
    {
        var (works, ground, areas, fine, reach, stands, made) = (IslandPlan.VillageWorks, IslandPlan.VillageGroundOf, IslandPlan.FineAreasOf, IslandPlan.VillageWorksDrawnFine, IslandPlan.VillageReachOf, IslandPlan.VillageStandsOn, HomeVillageLaid.Made);
        asWere = () => (IslandPlan.VillageWorks, IslandPlan.VillageGroundOf, IslandPlan.FineAreasOf, IslandPlan.VillageWorksDrawnFine, IslandPlan.VillageReachOf, IslandPlan.VillageStandsOn, HomeVillageLaid.Made) = (works, ground, areas, fine, reach, stands, made);
        before = IslandWorld.Use(new IslandWorld(new IslandOptions(homePlanted: true)));
        HomeVillageLaid.Made = true;
        HomeVillageLaid.Fill();
        CliffsAnswered.Fill();
        BrokenCliffsStep.Folder = Folder();
        BrokenCliffsStep.On = true;
        plan = IslandPlan.Home(1);
        island = new RaisedIsland(plan, 1);
        foreach (var step in RaisingStep.ByMake.Where(s => s is GroundStep or BrokenCliffsStep or LandShownStep or RocksStep)) step.Make(island);
    }

    [OneTimeTearDown]
    public void AsItWas()
    {
        BrokenCliffsStep.On = false;
        BrokenCliffsStep.Folder = null;
        IslandWorld.Use(before);
        HomeVillageMade.Hand(() => HomeIslandGround.Made.Plan, HomeIslandGround.Made);
        asWere();
    }

    static string Folder()
    {
        var at = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (at != null && !Directory.Exists(Path.Combine(at.FullName, "unity/Assets/StreamingAssets"))) at = at.Parent;
        return Path.Combine(at.FullName, "unity/Assets/StreamingAssets", WallSets.FolderName);
    }

    SeenFrame From(Vector3 at, float yaw, float pitch, float hour)
    {
        var over = new Vector2(at.x, at.z);
        var eye = new Vector3(at.x - plan.centre.x, Mathf.Max(0f, plan.Height(over)) + at.y, at.z - plan.centre.y);
        return new SeenFrame(eye, Quaternion.Euler(-pitch, yaw, 0f) * Vector3.forward, Vector3.up, 60f, 16f / 9f, Sky.SunDirection(hour, Warmth.Latitude(plan.centre.y)));
    }

    (int draws, Dictionary<string, int> by) Land(SeenFrame frame)
    {
        var by = new Dictionary<string, int>();
        void Add(string kind, int n) => by[kind] = (by.TryGetValue(kind, out int was) ? was : 0) + n;
        var hills = new BehindHills(island.Of<LandShownStep.Made>().hills.near, frame.eye);
        var joined = new Dictionary<(string, int, int), (Vector3 lo, Vector3 hi)>();
        void Join(string kind, float square, Vector3 lo, Vector3 hi)
        {
            if (hills.Hides(lo, hi)) return;
            var middle = (lo + hi) * 0.5f;
            var key = (kind, Mathf.FloorToInt(middle.x / square), Mathf.FloorToInt(middle.z / square));
            joined[key] = joined.TryGetValue(key, out var was) ? (Vector3.Min(was.lo, lo), Vector3.Max(was.hi, hi)) : (lo, hi);
        }
        void Square(string kind, LandLevels of, float square, int own, bool casts, bool castsFar)
        {
            int level = of.At(of.Away(frame.eye), 0);
            if (of.levels[level].tris.Length > 0 && level >= own) Join(kind, square, of.lo, of.hi);
            if (level < own && !hills.Hides(of.lo, of.hi) && frame.Pictures(of.lo, of.hi)) Add(kind + ", near", 2);
            if (casts && (level < own || castsFar)) Add(kind + "'s shade", frame.Shades(of.lo, of.hi));
        }
        foreach (var s in island.Of<GroundStep.Made>().squares) Square("ground", s, GroundStep.JoinedSquare, GroundStep.OwnShapes, !DrawnGround.Flat(s.hi.y - s.lo.y), true);
        foreach (var c in island.Of<RocksStep.Made>().cut) Square("rocks", c.square, RocksStep.JoinedSquare, RocksStep.OwnShapes, true, false);
        var rock = island.Of<BrokenCliffsStep.Made>().rock;
        void Cliff(CliffKey key)
        {
            var under = rock.Chunks.Under(key);
            if (under.Length > 0 && rock.Chunks.Away(key, frame.eye) < rock.Chunks.Within(under[0]))
            {
                foreach (var finer in under) Cliff(finer);
                return;
            }
            Vector3 lo = key.Lo, hi = lo + Vector3.one * key.Size;
            bool turfed = island.Of<BrokenCliffsStep.Made>().kept.FirstOrDefault(p => p.key.Equals(key))?.Turfed ?? true;
            if (key.level <= rock.Chunks.KeptTo)
            {
                Join("cliffs", BrokenCliffsStep.JoinedSquare, lo, hi);
                if (turfed) Join("cliffs' tops", BrokenCliffsStep.JoinedSquare, lo, hi);
            }
            else if (!hills.Hides(lo, hi) && frame.Pictures(lo, hi)) Add("cliffs, near", turfed ? 4 : 2);
            Add("cliffs' shade", frame.Shades(lo, hi) * (turfed ? 2 : 1));
        }
        foreach (var key in rock.Chunks.At(CliffKey.Coarsest)) Cliff(key);
        foreach (var (key, box) in joined)
            if (frame.Pictures(box.lo, box.hi)) Add(key.Item1 + ", joined", 2);
        return (by.Values.Sum(), by);
    }

    [TestCase("sunset", 0f, 4f, 0f, 265f, 6f, 18.1f, 216)]
    [TestCase("home-noon", 851f, 3f, 435f, 261f, 2f, 12f, 70)]
    [TestCase("beach-walk", 155.8f, 3f, 290.3f, 358f, -10f, 12f, 72)]
    public void TheLandIsHandedInFewDraws(string name, float x, float y, float z, float yaw, float pitch, float hour, int most)
    {
        var (draws, by) = Land(From(new Vector3(x, y, z), yaw, pitch, hour));
        string said = $"{name}: {draws} draws ({string.Join(", ", by.Where(b => b.Value > 0).Select(b => $"{b.Key} {b.Value}"))})";
        TestContext.Out?.WriteLine(said);
        Assert.LessOrEqual(draws, most, said);
        Assert.Greater(draws, most / 3, "it counts something: " + said);
    }

    [Test]
    public void TheVillageIsHandedInFewDraws()
    {
        var laid = HomeVillageLaid.PlanOf(plan);
        HomeVillageMade.Hand(() => laid, null);
        var made = HomeVillageMade.Settlement(laid);
        var mesh = KitMesh.Made();
        foreach (var b in made.buildings)
        {
            var at = CottageDress.Corner(b);
            mesh.Add(SettlementKinds.Make(b, CottageDress.Below(b, (u, v) => laid.Ground(new Vector2(u, v)))), new Vector3(at.x, b.floor, at.y), Quaternion.Euler(0f, b.Turn, 0f), b.mirrored);
        }
        foreach (var (recipe, corner, turn) in made.pieces) mesh.Add(recipe, corner, Quaternion.Euler(0f, turn, 0f));
        var looks = KitTogether.Of(mesh.skins, true).GroupBy(g => KitTogether.Plain(g.skins[0]) ? (object)g.key : KitTogether.DrawnIn(g.Look)).ToList();
        TestContext.Out?.WriteLine($"{mesh.skins.Count(k => k.vertices.Count > 0)} looks in {looks.Count} draws");
        Assert.LessOrEqual(looks.Count, 44, string.Join(", ", looks.Select(g => g.First().Look)));
        var shade = new ShadeCells(mesh.skins.Where(k => k.triangles.Count > 0).Select(k => new ShadeCells.Skin(k.vertices.ToArray(), k.triangles.ToArray(), k.look.EndsWith(KitMesh.Indoors))).ToList());
        int near = 0;
        var far = new HashSet<(int, int)>();
        var eye = new Vector3(155.8f, 5f, 290.3f);
        foreach (var c in shade.cells)
            if (ShadeCells.LevelAt(c.Away(eye), 0) < ShadeCells.OwnShapes) near += 2;
            else far.Add((Mathf.FloorToInt((c.lo.x + c.hi.x) * 0.5f / ShadeCells.JoinedSquare), Mathf.FloorToInt((c.lo.z + c.hi.z) * 0.5f / ShadeCells.JoinedSquare)));
        TestContext.Out?.WriteLine($"its shade in {shade.cells.Count} squares: {near} near and {2 * far.Count} joined");
        Assert.LessOrEqual(near + 2 * far.Count, 44);
    }
}
