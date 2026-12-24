// Where the ring with one gap stands and how the game raises it (brief 440): one in every world tried, clear of every other island, its high side toward where that world's storms come from; every piece of its rock is one the graphics card takes and solid where people come, all of it under a million triangles; a wood on its slopes and no tree in the rock; the islands' plan holds it with its rock and its wind, beside the others or alone, and looks for it past 40 km.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class RingPlacesTests
{
    [Test]
    public void EveryWorldHasOneClearOfEverythingElseItsHighSideTowardItsStorms([Values(1, 2, 3, 4)] int seed)
    {
        var kept = new IslandWorld().HandMade(seed);
        var placed = IslandLayout.All(seed, kept);
        var sites = WorldSites.Make(seed, placed);
        var stood = SpirePlaces.Of(seed, placed, sites, kept);
        stood.AddRange(CutPlaces.Of(seed, placed, sites, kept, stood).ConvertAll(c => new SpirePlace(SpireSize.Middle, c.seed, c.centre)));
        var ring = RingPlaces.Of(seed, placed, sites, kept, stood).Single();
        var isle = new RingIsle(ring.seed, ring.stormFrom);
        Assert.That(World.Distance(ring.centre, World.HomeCentre), Is.InRange(15000f, 95000f));
        foreach (var p in placed) Assert.Greater(World.Distance(ring.centre, p.centre), isle.reach + p.recipe.LandReach + 300f);
        foreach (var s in stood) Assert.Greater(World.Distance(ring.centre, s.centre), 8000f);
        Assert.Less(Vector2.Dot(IslandShape.Compass(ring.stormFrom), WeatherCells.Steering(seed).normalized), -0.99f);
    }

    static readonly System.Lazy<(RingIslesHanded.Isle isle, RingCliffs rock, float[] high, int n, float step)> made = new(Made);

    static (RingIslesHanded.Isle, RingCliffs, float[], int, float) Made()
    {
        var isle = new RingIslesHanded.Isle(new RingPlace(440, Vector2.zero, 280f));
        var plan = IslandPlan.MakeSpireIsle(isle.Stood(1), 1);
        int n = plan.GridPoints(out float step);
        var high = new float[n * n];
        LowWork.For(0, n, j =>
        {
            for (int i = 0; i < n; i++) high[j * n + i] = isle.Ground.Shape(new Vector2(i * step - plan.half, j * step - plan.half), out _, out _, out _);
        });
        return (isle, new RingCliffs(isle.Shape, high, n, step, plan.half), high, n, step);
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
    public void FromFarOffTheSameTeethStandOnTheHorizon()
    {
        var isle = made.Value.isle.Shape;
        var far = RingFar.Of(isle);
        Assert.Less(far.tris.Length / 3, 130000);
        float highest = far.at.Max(p => p.y);
        Assert.AreEqual(isle.peak, highest, 22f);
        for (float b = 0f; b < 360f; b += 10f)
        {
            var near = far.at.Where(p => Mathf.Abs(Mathf.DeltaAngle(IslandShape.Bearing(new Vector2(p.x, p.z)), b)) < 2f).ToList();
            Assert.Greater(near.Max(p => p.y), 0.72f * isle.RimAt(b), $"no rim toward {b}");
        }
        Assert.Greater(made.Value.isle.Stood(1).seenTo, 40000f);
    }

    [Test]
    public void AWoodStandsOnItAndNoTreeInTheRock()
    {
        var (isle, rock, high, n, step) = made.Value;
        var trees = IslandPlanting.Lay(isle.Wood(1), isle.Ground, high, n, step, isle.Shape.half, new List<Vector3>(), true).pieces.Where(p => p.stem > 0f).ToList();
        var stands = trees.Where(p => !rock.Changed(p.at.x, p.at.z)).ToList();
        TestContext.Out?.WriteLine($"{trees.Count} trees, {stands.Count} clear of the rock, highest {stands.Max(p => p.at.y):0} m");
        Assert.Greater(stands.Count, 300);
        foreach (var p in stands) Assert.Less(isle.Shape.Rock(p.at + Vector3.up * 3f), 0f, $"a tree in the rock at {p.at}");
    }

    [Test]
    public void TheIslandsPlanHoldsItWithItsRockAndItsWind()
    {
        var world = new IslandWorld();
        var isles = new RingIslesHanded(world);
        try
        {
            isles.HandIn();
            var ring = isles.Of(1)[0];
            var near = new List<IslandPlan>();
            world.NearInWorld(1, ring.place.centre, 500f, near);
            var plan = near.Single(p => ReferenceEquals(p.made, ring.Ground));
            Assert.IsNotNull(RockHanded.Of(plan));
            Assert.IsNull(RockHanded.Of(world.Wreck(1)));
            var winds = new RingWinds(isles);
            var open = new Vector3(9f, 0f, 0f);
            Vector2 lies = ring.place.centre + ring.Shape.berth, off = ring.place.centre + Vector2.one * 5000f;
            Assert.AreEqual(0.9f, winds.At(1, new Vector3(lies.x, 0f, lies.y), open, open, 0.0).magnitude, 0.05f);
            Assert.AreEqual(open, winds.At(1, new Vector3(off.x, 0f, off.y), open, open, 0.0));
        }
        finally
        {
            RockHanded.Beside(null);
        }
    }
}
