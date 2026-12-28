// Where the islands cut in two stand and how the game raises them (brief 421): in every world tried two of them, clear of every other island and out of the first evening's waters, whole from home's side and open to a crew that sails by; every piece of their rock is one the graphics card takes and is solid where people come, all of it dearer than nothing and cheaper than the great island of spires; a wood stands on them and no tree in the rock; the islands' plan holds them, beside the spires or alone.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class CutPlacesTests
{
    [Test]
    public void EveryWorldHasTwoClearOfEverythingElse([Values(1, 2, 3, 4)] int seed)
    {
        var kept = new IslandWorld().HandMade(seed);
        var placed = IslandLayout.All(seed, kept);
        var sites = WorldSites.Make(seed, placed);
        var spires = SpirePlaces.Of(seed, placed, sites, kept);
        var all = CutPlaces.Of(seed, placed, sites, kept, spires);
        CollectionAssert.AreEqual(all, CutPlaces.Of(seed, placed, sites, kept, spires));
        Assert.AreEqual(CutPlaces.Many, all.Count);
        foreach (var c in all)
        {
            float home = World.Distance(c.centre, World.HomeCentre), land = new CutIsle(c.seed, c.cut).reach;
            Assert.That(home, Is.InRange(15000f, 90000f));
            foreach (var p in placed) Assert.Greater(World.Distance(c.centre, p.centre), land + p.recipe.LandReach + 300f);
            foreach (var s in spires) Assert.Greater(World.Distance(c.centre, s.centre), 8000f);
            float bearing = IslandShape.Bearing(World.Offset(c.centre, World.HomeCentre)), off = Mathf.Abs(Mathf.DeltaAngle(bearing, c.cut));
            Assert.That(Mathf.Min(off, 180f - off), Is.EqualTo(CutPlaces.Turned).Within(0.5f), "home looks through it");
        }
    }

    static readonly System.Lazy<(CutIslesHanded.Isle isle, CutCliffs rock, float[] high, int n, float step)> made = new(Made);

    static (CutIslesHanded.Isle, CutCliffs, float[], int, float) Made()
    {
        var isle = new CutIslesHanded.Isle(new CutPlace(421, Vector2.zero, 66f));
        var plan = IslandPlan.MakeSpireIsle(isle.Stood(1), 1);
        int n = plan.GridPoints(out float step);
        var high = new float[n * n];
        LowWork.For(0, n, j =>
        {
            for (int i = 0; i < n; i++) high[j * n + i] = isle.Ground.Shape(new Vector2(i * step - plan.half, j * step - plan.half), out _, out _, out _);
        });
        return (isle, new CutCliffs(isle.Shape, high, n, step, plan.half), high, n, step);
    }

    [Test]
    public void EveryPieceIsTakenByTheCardAndSolidAtTheFeet([Values(0, 1)] int level)
    {
        var rock = made.Value.rock;
        var keys = rock.Chunks.At(level);
        long tris = 0;
        LowWork.For(0, keys.Count, k =>
        {
            var piece = rock.Piece(keys[k], out var met);
            Assert.Less(piece.rock.corners.Length, CliffPacked.MostCorners);
            System.Threading.Interlocked.Add(ref tris, piece.Triangles);
            if (level == CliffKey.Coarsest) Assert.IsNull(met);
            else if (!piece.rock.Empty) Assert.AreEqual(piece.rock.curtain, met.tris.Length, $"{keys[k]} is drawn and not solid");
        });
        TestContext.Out?.WriteLine($"level {level}: {keys.Count} pieces, {tris} triangles");
        if (level == CliffKey.Coarsest) Assert.That(tris, Is.InRange(100000, 1000000));
    }

    [Test]
    public void FromFarOffTheDayIsSeenThroughItToo()
    {
        var isle = made.Value.isle.Shape;
        var far = CutFar.Of(isle);
        Assert.Less(far.tris.Length / 3, 130000);
        float y = 0.7f * isle.high;
        var open = Enumerable.Range(0, 400).Select(k => isle.bearing - 20f + 0.1f * k).Where(a => isle.SeenThrough(a, y)).ToList();
        Vector2 way = IslandShape.Compass(open[open.Count / 2]), right = new(way.y, -way.x);
        var shut = new bool[240];
        for (int t = 0; t < far.tris.Length; t += 3)
        {
            var c = Enumerable.Range(0, 3).Select(k => far.at[far.tris[t + k]]).ToArray();
            if (c.Min(p => p.y) > y || c.Max(p => p.y) < y) continue;
            var x = c.Select(p => Vector2.Dot(new Vector2(p.x, p.z), right)).ToArray();
            for (int k = Mathf.Max(0, Mathf.FloorToInt(x.Min()) + 120); k <= Mathf.Min(239, Mathf.CeilToInt(x.Max()) + 120); k++) shut[k] = true;
        }
        TestContext.Out?.WriteLine($"open over {open.Count * 0.1f:0.0} degrees, {shut.Count(s => !s)} m of day in the far shape");
        Assert.Greater(shut.Count(s => !s), 1, "the far shape closes the cut");
        Assert.Greater(shut.Count(s => s), 60);
    }

    [Test]
    public void AWoodStandsOnItAndNoTreeInTheRock()
    {
        var (isle, rock, high, n, step) = made.Value;
        var trees = IslandPlanting.Lay(isle.Wood(1), isle.Ground, high, n, step, isle.Shape.half, new List<Vector3>(), true).pieces.Where(p => p.stem > 0f).ToList();
        var stands = trees.Where(p => !rock.Changed(p.at.x, p.at.z)).ToList();
        TestContext.Out?.WriteLine($"{trees.Count} trees, {stands.Count} clear of the rock, highest {stands.Max(p => p.at.y):0} m");
        Assert.Greater(stands.Count, 300);
        Assert.Greater(stands.Count(p => p.at.y > 0.5f * isle.Shape.high), 60, "no wood on the top");
        foreach (var p in stands) Assert.Less(isle.Shape.Rock(p.at + Vector3.up * 3f), 0f, $"a tree in the rock at {p.at}");
    }

    [Test]
    public void TheIslandsPlanHoldsThemWithTheirRockAndTheirWind()
    {
        var world = new IslandWorld();
        var isles = new CutIslesHanded(world);
        try
        {
            isles.HandIn();
            var first = isles.Of(1)[0];
            var near = new List<IslandPlan>();
            world.NearInWorld(1, first.place.centre, 500f, near);
            var plan = near.Single(p => ReferenceEquals(p.made, first.Ground));
            Assert.IsNotNull(RockHanded.Of(plan));
            Assert.IsNull(RockHanded.Of(world.Wreck(1)));
            var winds = new CutWinds(isles);
            var open = new Vector3(first.Shape.along.x, 0f, first.Shape.along.y) * 2f;
            Vector2 cut = first.place.centre + first.Shape.At(first.Shape.Mid(0f), 0f), off = first.place.centre + Vector2.one * 5000f;
            Assert.Greater(winds.At(1, new Vector3(cut.x, 0f, cut.y), open, open, 0.0).magnitude, 2.05f);
            Assert.AreEqual(open, winds.At(1, new Vector3(off.x, 0f, off.y), open, open, 0.0));
        }
        finally
        {
            RockHanded.Beside(null);
        }
    }
}
