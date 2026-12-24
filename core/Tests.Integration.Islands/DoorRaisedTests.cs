using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The Evening Door raised with its broken rock (#1660, -evening-door-rock) as the game makes it, all but the drawing: every step of raising run on it, the ground left out under the rock near and far, nothing growing or lying in the rock, its chunks and its feet handed over, and the arch open from far off; without its rock handed in, nothing of it.
[NonParallelizable, Property("Alone", "puts an islands' world of its own in place with the Evening Door in it")]
public sealed class DoorRaisedTests
{
    const float Half = EveningDoorPlace.Half;

    static readonly Lazy<DoorRock> rock = new(() => DoorRock.Read(Folder()));
    static RaisedIsland raised;
    IslandWorld before;

    static string Folder()
    {
        for (var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory); d != null; d = d.Parent)
        {
            var at = Path.Combine(d.FullName, "unity", "Assets", "StreamingAssets", EveningDoorHanded.FolderName);
            if (Directory.Exists(at)) return at;
        }
        throw new DirectoryNotFoundException(EveningDoorHanded.FolderName);
    }

    [OneTimeSetUp]
    public void HandedIn()
    {
        before = IslandWorld.Use(new IslandWorld());
        EveningDoorHanded.HandIn(IslandWorld.Current, EveningDoorHanded.Read(Folder(), rock.Value), rock.Value);
    }

    [OneTimeTearDown]
    public void AsItWas()
    {
        DoorRockHanded.HandIn(null, null);
        IslandWorld.Use(before);
        raised = null;
    }

    static RaisedIsland Raised()
    {
        if (raised != null) return raised;
        raised = new RaisedIsland(IslandWorld.Current.EveningDoor(1), 1);
        foreach (var step in RaisingStep.ByMake) step.Make(raised);
        return raised;
    }

    [Test]
    public void ItIsRaisedWithItsRockAndTheGroundLeavesItsHole()
    {
        var island = Raised();
        var g = island.Of<BrokenCliffsStep.Made>();
        var ground = island.Of<GroundStep.Made>();
        Assert.IsInstanceOf<DoorCliffs>(g.rock);
        Assert.IsTrue(island.plan.Broken);
        foreach (var (at, tris) in new[] { (island.verts, ground.tris), (ground.farVerts, ground.farTris) })
            for (int t = 0; t < tris.Length; t += 3)
            {
                var m = (at[tris[t]] + at[tris[t + 1]] + at[tris[t + 2]]) / 3f;
                Assert.IsFalse(g.rock.InHole(m.x, m.z) && g.rock.InHole(m.x + 0.05f, m.z + 0.05f), $"ground under the rock at {m}");
            }
        TestContext.Out.WriteLine($"{g.kept.Length} blocks kept, {g.kept.Sum(p => (long)p.Bytes) / 1e6:0.0} MB drawn; {g.feet.Length} solids of {g.feet.Sum(f => f.solid.tris.Length / 3)} faces, the most in one {g.feet.Max(f => f.solid.tris.Length / 3)}; {string.Join(", ", island.madeSteps)}");
        Assert.IsTrue(g.feet.All(f => g.kept.Any(p => p.key.Equals(f.key))), "every solid hangs on a block that is drawn");
        Assert.Greater(g.feet.Length, 20);
    }

    [Test]
    public void NothingGrowsOrLiesInTheRock()
    {
        var island = Raised();
        var rockHere = island.Of<BrokenCliffsStep.Made>().rock;
        var plants = island.Of<PlantsStep.Made>();
        var at = plants.beach.Select(p => p.at).Concat(plants.inland.Select(p => p.at)).Concat(plants.flora.Select(p => p.at)).ToList();
        int ledges = 0;
        foreach (var p in at)
        {
            if (!rockHere.Changed(p.x, p.z)) continue;
            ledges++;
            Assert.Less(Mathf.Abs(rockHere.TopAt(p.x, p.z, p.y + 0.3f) - p.y), 0.7f, $"a plant at {p}");
        }
        foreach (var r in island.Of<RocksStep.Made>().rocks.rocks) Assert.IsFalse(rockHere.Changed(r.at.x, r.at.z), $"an old rock at {r.at} in the rock");
        foreach (var p in island.Of<PalmsStep.Made>().palms) Assert.IsFalse(rockHere.Changed(p.at.x, p.at.z), $"a palm at {p.at} in the rock");
        TestContext.Out.WriteLine($"{at.Count} plants, {ledges} of them on ledges; {island.Of<PalmsStep.Made>().palms.Count} palms");
        Assert.Greater(at.Count, 200);
    }

    [Test]
    public void WithoutItsRockHandedInItIsAnIslandAsAnyOther()
    {
        var with = DoorRockHanded.Of(IslandWorld.Current.EveningDoor(1));
        Assert.IsNotNull(with);
        Assert.IsNull(DoorRockHanded.Of(IslandPlan.Home(1)));
        var world = new IslandWorld();
        var ground = EveningDoorHanded.HandIn(world, EveningDoorHanded.Read(Folder()));
        Assert.IsNull(DoorRockHanded.Of(world.EveningDoor(1)));
        EveningDoorHanded.HandIn(IslandWorld.Current, EveningDoorHanded.Read(Folder(), rock.Value), rock.Value);
        raised = null;
        Assert.IsNotNull(ground);
    }

    [Test]
    public void FromFarOffTheLightIsSeenUnderTheArch()
    {
        var island = Raised();
        int n = island.n;
        float step = island.step;
        var isle = EveningDoorHanded.Read(Folder(), rock.Value);
        var ground = new ForestFar.Shape { n = n, step = step, verts = new Vector3[n * n], normals = Enumerable.Repeat(Vector3.up, n * n).ToArray(), colors = new Color[n * n] };
        for (int k = 0; k < n * n; k++) ground.verts[k] = new Vector3(k % n * step - Half, Mathf.Max(isle.Height(new Vector2(k % n * step - Half, k / n * step - Half)), ForestFar.Under), k / n * step - Half);
        ground.tris = GroundTiles.Grid(n, n);
        var far = DoorFar.With(rock.Value, ground);
        TestContext.Out.WriteLine($"the far shape {far.tris.Length / 3} faces, {ground.tris.Length / 3} of ground before; its highest {far.highest:0} m");
        Assert.That(far.highest, Is.InRange(290f, 330f));
        bool Shut(Vector3 from, Vector3 to)
        {
            for (int t = 0; t < far.tris.Length; t += 3)
            {
                Vector3 a = far.verts[far.tris[t]], b = far.verts[far.tris[t + 1]], c = far.verts[far.tris[t + 2]], way = to - from, e = b - a, f = c - a, h = Vector3.Cross(way, f);
                float det = Vector3.Dot(e, h);
                if (Mathf.Abs(det) < 1e-9f) continue;
                var s = from - a;
                float u = Vector3.Dot(s, h) / det;
                var q = Vector3.Cross(s, e);
                float v = Vector3.Dot(way, q) / det, far_ = Vector3.Dot(f, q) / det;
                if (u >= 0f && v >= 0f && u + v <= 1f && far_ > 0f && far_ < 1f) return true;
            }
            return false;
        }
        Assert.That(Shut(new Vector3(-3000f, 30f, EveningDoorIsle.SeawayNorth), new Vector3(-200f, 30f, EveningDoorIsle.SeawayNorth)), Is.False, "the arch is open");
        Assert.That(Shut(new Vector3(-3000f, 60f, 200f), new Vector3(-200f, 60f, 200f)), "the wall beside it is not");
    }

    [Test]
    public void TheFarShapeAsTheGameMakesItIsOpenUnderTheArchFromEveryDistance()
    {
        var plan = IslandWorld.Current.EveningDoor(1);
        var isle = EveningDoorHanded.Read(Folder(), rock.Value);
        var own = IslandFar.Own;
        IslandFar.Own = DoorFar.Of;
        ForestFar.Shape far;
        try { far = IslandFar.For(new IslandSeen(plan), 1); }
        finally { IslandFar.Own = own; }
        float radius = WorldShapes.NewGameKm * 1000f;
        foreach (float off in new[] { 2100f, 3000f, 5000f, 9000f })
        {
            var eye = new Vector3(EveningDoorIsle.High.x - off, 7f, EveningDoorIsle.SeawayNorth);
            var shut = new bool[Wide * Tall];
            var drops = far.verts.Select(v => v - Vector3.up * ((v.x - eye.x) * (v.x - eye.x) + (v.z - eye.z) * (v.z - eye.z)) / (2f * radius)).ToArray();
            Vector3 On(int k) => new(EveningDoorIsle.High.x, 4f + 4f * (k / Wide), EveningDoorIsle.SeawayNorth - 45f + 5f * (k % Wide));
            float sunk = off * off / (2f * radius);
            for (int t = 0; t < far.tris.Length; t += 3)
            {
                Vector3 a = drops[far.tris[t]], b = drops[far.tris[t + 1]], c = drops[far.tris[t + 2]];
                for (int k = 0; k < shut.Length; k++)
                    if (!shut[k] && Meets(eye, On(k) + Vector3.down * sunk - eye, a, b, c)) shut[k] = true;
            }
            int open = 0, closed = 0;
            for (int k = 0; k < shut.Length; k++)
            {
                var at = On(k);
                if (!isle.arch.StoneAt(new Vector2(at.x, at.z), out float under, out _) || at.y > under - 12f) continue;
                open++;
                if (shut[k]) closed++;
            }
            bool wall = false;
            for (int t = 0; t < far.tris.Length && !wall; t += 3) wall = Meets(eye, new Vector3(EveningDoorIsle.High.x + 60f, 60f - sunk, 200f) - eye, drops[far.tris[t]], drops[far.tris[t + 1]], drops[far.tris[t + 2]]);
            Assert.That(wall, "the rock beside it is there");
            TestContext.Out.WriteLine($"{off / 1000f:0.0} km west: {closed} of {open} looks through the opening are shut by the far shape of {far.tris.Length / 3} faces, a corner each {far.step:0.0} m");
            Assert.That(open, Is.GreaterThan(100));
            Assert.That(closed, Is.LessThan(open / 20), $"{off}");
        }
    }

    const int Wide = 19, Tall = 24;

    static bool Meets(Vector3 from, Vector3 way, Vector3 a, Vector3 b, Vector3 c)
    {
        Vector3 e = b - a, f = c - a, h = Vector3.Cross(way, f);
        float det = Vector3.Dot(e, h);
        if (Mathf.Abs(det) < 1e-9f) return false;
        var s = from - a;
        float u = Vector3.Dot(s, h) / det;
        if (u < 0f || u > 1f) return false;
        var q = Vector3.Cross(s, e);
        float v = Vector3.Dot(way, q) / det, along = Vector3.Dot(f, q) / det;
        return v >= 0f && u + v <= 1f && along > 0f && way.x * (along - 1f) < 100f;
    }
}
