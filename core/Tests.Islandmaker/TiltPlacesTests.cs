// Where the tilted islands stand and how the game raises them (brief 441): in every world tried two of them, west of home and clear of every other island, the spires and the cuts; every piece of their rock is one the graphics card takes and is solid where people come, no more than a million triangles of it; their far shape is small; wind-bent thorn stands low on them, none in the rock and none by the edge; from the edge one sees many times as far as from a mast; the islands' plan holds them beside the cuts, with their wind.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class TiltPlacesTests
{
    [Test]
    public void EveryWorldHasTwoWestOfHomeAndClearOfEverythingElse([Values(1, 2, 3, 4)] int seed)
    {
        var kept = new IslandWorld().HandMade(seed);
        var placed = IslandLayout.All(seed, kept);
        var sites = WorldSites.Make(seed, placed);
        var others = SpirePlaces.Of(seed, placed, sites, kept);
        others.AddRange(CutPlaces.Of(seed, placed, sites, kept, others).ConvertAll(c => new SpirePlace(SpireSize.Middle, c.seed, c.centre)));
        var all = TiltPlaces.Of(seed, placed, sites, kept, others);
        CollectionAssert.AreEqual(all, TiltPlaces.Of(seed, placed, sites, kept, others));
        Assert.AreEqual(TiltPlaces.Many, all.Count);
        foreach (var c in all)
        {
            float home = World.Distance(c.centre, World.HomeCentre), land = new TiltIsle(c.seed).reach;
            Assert.That(home, Is.InRange(12000f, 85000f));
            Assert.Less(World.Offset(World.HomeCentre, c.centre).x, 0f, "its cliff looks at home");
            foreach (var p in placed) Assert.Greater(World.Distance(c.centre, p.centre), land + p.recipe.LandReach + 200f);
            foreach (var s in others) Assert.Greater(World.Distance(c.centre, s.centre), 8000f);
        }
    }

    [Test]
    public void FromTheEdgeOneSeesManyTimesAsFarAsFromAMast()
    {
        const int seed = 1;
        var placed = IslandLayout.All(seed, new IslandWorld().HandMade(seed));
        var isle = made.Value.isle.Shape;
        var world = new IslandWorld();
        var at = TiltPlaces.Of(seed, placed, WorldSites.Make(seed, placed), world.HandMade(seed), new List<SpirePlace>())[0].centre;
        static float Reaches(float eye) => Mathf.Sqrt(2f * 6371000f * eye);
        int Seen(float eye) => placed.Count(p => World.Distance(at, p.centre) < Reaches(eye) + Reaches(0.5f * p.recipe.peak));
        float Clear(float eye) => eye / Mathf.Tan(15f * Mathf.Deg2Rad);
        TestContext.Out?.WriteLine($"horizon {Reaches(8f) / 1000f:0} km from the mast, {Reaches(isle.lipHigh) / 1000f:0} km from the edge; islands over it {Seen(8f)} and {Seen(isle.lipHigh)}; the bottom is seen to {Clear(8f):0} and {Clear(isle.lipHigh):0} m");
        Assert.Greater(Reaches(isle.lipHigh), 4f * Reaches(8f));
        Assert.Greater(Seen(isle.lipHigh), Seen(8f));
    }

    static readonly System.Lazy<(TiltIslesHanded.Isle isle, CutCliffs rock, float[] high, int n, float step)> made = new(Made);

    static (TiltIslesHanded.Isle, CutCliffs, float[], int, float) Made()
    {
        var isle = new TiltIslesHanded.Isle(new TiltPlace(441, Vector2.zero));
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
    public void FromFarOffItIsTheSameWedge()
    {
        var isle = made.Value.isle.Shape;
        var far = CutFar.Of(isle);
        TestContext.Out?.WriteLine($"{far.tris.Length / 3} triangles");
        Assert.Less(far.tris.Length / 3, 130000);
        Assert.AreEqual(isle.peak, far.at.Max(p => p.y), 14f);
        Assert.Less(far.at.Where(p => p.y > 0.8f * isle.peak).Max(p => p.x), 0f);
    }

    [Test]
    public void ThornStandsLowOnItAndNoneInTheRockOrByTheEdge()
    {
        var (isle, rock, high, n, step) = made.Value;
        var pieces = IslandPlanting.Lay(isle.Wood(1), isle.Ground, high, n, step, isle.Shape.half, new List<Vector3>(), true).pieces;
        var trees = pieces.Where(p => p.stem > 0f && !rock.Changed(p.at.x, p.at.z)).ToList();
        TestContext.Out?.WriteLine($"{pieces.Count} plants, {trees.Count} with a stem, the highest at {trees.Max(p => p.at.y):0} m");
        Assert.Greater(trees.Count, 60);
        Assert.Less(trees.Max(p => p.at.y), 0.5f * isle.Shape.high, "a bush where the wind bites");
        foreach (var p in trees) Assert.Less(isle.Shape.Rock(p.at + Vector3.up * 2f), 0f, $"a tree in the rock at {p.at}");
    }

    [Test]
    public void TheIslandsPlanHoldsThemWithTheirRockAndTheirWind()
    {
        var world = new IslandWorld();
        var isles = new TiltIslesHanded(world);
        try
        {
            isles.HandIn();
            var first = isles.Of(1)[0];
            var near = new List<IslandPlan>();
            world.NearInWorld(1, first.place.centre, 500f, near);
            var plan = near.Single(p => ReferenceEquals(p.made, first.Ground));
            Assert.IsNotNull(RockHanded.Of(plan));
            Assert.IsNull(RockHanded.Of(world.Wreck(1)));
            var winds = new TiltWinds(isles);
            var open = -new Vector3(first.Shape.lipOut.x, 0f, first.Shape.lipOut.y) * 8f;
            Vector2 lip = first.place.centre + first.Shape.lip + first.Shape.lipOut * 25f, off = first.place.centre + Vector2.one * 5000f;
            Assert.Greater(winds.Up(1, new Vector3(lip.x, first.Shape.lipHigh + 4f, lip.y), open), 4f);
            Assert.AreEqual(open, winds.At(1, new Vector3(off.x, 0f, off.y), open));
        }
        finally
        {
            RockHanded.Beside(null);
        }
    }
}
