// The island on a stem (brief 420), of many seeds: a land in the air over water a raft lies on; two seeds are two islands; a raft comes into its crack; one's own raft in sight from there; a wood on the rock and none in the shaft or the hole; nothing of it hangs in the air but the land; a free place in every world, and nothing at all without being asked.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class StemIsleTests
{
    static readonly Dictionary<int, StemIsle> kept = new();

    static StemIsle Of(int seed)
    {
        lock (kept) return kept.TryGetValue(seed, out var isle) ? isle : kept[seed] = new StemIsle(seed);
    }

    [Test]
    public void ItsLandStandsOverWaterARaftLiesOn([Values(1, 7, 12, 420, 90210)] int seed)
    {
        var isle = Of(seed);
        int land = 0, over = 0;
        for (float x = -isle.reach; x <= isle.reach; x += 14f)
            for (float z = -isle.reach; z <= isle.reach; z += 14f)
            {
                var q = new Vector2(x, z);
                if (isle.Inside(q) < 20f || isle.Open(q, 6f)) continue;
                land++;
                Assert.Greater(isle.Rock(new Vector3(x, isle.Top(q) - 5f, z)), 0f, $"no land under the wood at {q}");
                bool open = isle.Land(q) < -3f;
                for (float y = 1f; y < 24f && open; y += 2f) open = isle.Rock(new Vector3(x, y, z)) < 0f;
                if (open) over++;
            }
        Assert.Greater(over, land / 2, "most of its land has no sea a mast goes under");
        Assert.That(isle.peak, Is.InRange(120f, 340f));
        Assert.LessOrEqual(isle.half, IslandRecipe.Square * 0.5f);
        Assert.LessOrEqual(isle.half, StemIsle.WidestHalf);
    }

    [Test]
    public void TheSameSeedMakesTheSameIslandAndAnotherAnother()
    {
        StemIsle a = new(7), b = new(7), c = new(8);
        int differ = 0, asked = 0;
        for (float x = -300f; x < 300f; x += 60f)
            for (float z = -300f; z < 300f; z += 60f)
                for (float y = 3f; y < 200f; y += 40f, asked++)
                {
                    var p = new Vector3(x, y, z);
                    Assert.AreEqual(a.Rock(p), b.Rock(p));
                    if (a.Rock(p) > 0f != c.Rock(p) > 0f) differ++;
                }
        Assert.Greater(differ, asked / 20);
    }

    [Test]
    public void ARaftComesIntoTheCrack([Values(1, 7, 12, 420, 90210)] int seed)
    {
        var isle = Of(seed);
        const float half = 2.4f, mast = 8.8f;
        var aside = new Vector2(-isle.crackWay.y, isle.crackWay.x);
        for (float down = 6f; down < isle.stem + 30f; down += 1.5f)
        {
            bool fits = false;
            for (float off = -3f; off <= 3f && !fits; off += 0.5f)
            {
                fits = true;
                for (int side = -1; side <= 1 && fits; side++)
                {
                    var q = isle.crackWay * down + aside * (off + side * half);
                    fits = isle.Rock(new Vector3(q.x, 0.4f, q.y)) < 0f && isle.Rock(new Vector3(q.x, -1f, q.y)) < 0f && (isle.Land(q) < -1f || q.magnitude < isle.stem);
                }
                var m = isle.crackWay * down + aside * off;
                for (float y = 1f; y < mast && fits; y += 1f) fits = isle.Rock(new Vector3(m.x, y, m.y)) < 0f;
            }
            Assert.IsTrue(fits, $"a raft sticks {down:0} m from the shaft");
        }
    }

    [Test]
    public void FromTheHoleOneSeesOnesOwnRaft([Values(1, 7, 12, 420, 90210)] int seed)
    {
        var isle = Of(seed);
        var spot = isle.Spot;
        var in_ = new Vector3(isle.hole.x - spot.x, 0f, isle.hole.y - spot.z).normalized;
        var eye = spot + Vector3.up * 1.5f + in_ * 0.8f;
        int seen = 0;
        for (int k = 0; k < 40; k++)
        {
            var on = isle.Moored + new Vector3(4f * Mathf.Cos(k), 0.5f, 4f * Mathf.Sin(k));
            bool clear = true;
            for (float t = 0f; t < 1f && clear; t += 0.004f) clear = isle.Rock(Vector3.Lerp(eye, on, t)) < 0f;
            if (clear) seen++;
        }
        Assert.Greater(seen, 20, "the raft lies out of sight");
        Assert.Greater(spot.y, 80f);
    }

    [Test]
    public void ItIsDryUnderTheBrimAndWetOutsideAndInTheHole([Values(1, 7, 12, 420)] int seed)
    {
        var shape = Of(seed);
        var rock = new StemCliffs(shape, new float[4], 2, shape.half * 2f, shape.half);
        var land = new OverheadHere(rock, new Vector3(5000f, 0f, -3000f));
        var place = new Vector3(5000f, 1.7f, -3000f);
        Vector3 At(Vector2 q) => place + new Vector3(q.x, 0f, q.y);
        Assert.IsFalse(LandOverhead.Any);
        LandOverhead.Give(land);
        try
        {
            var fall = Vector3.down * 11f;
            Assert.IsTrue(LandOverhead.Dry(At(shape.crackWay * (shape.stem + 14f)), fall), "it rains by the crack");
            Assert.IsFalse(LandOverhead.Dry(At(shape.hole), fall), "no rain comes down the hole");
            Assert.IsFalse(LandOverhead.Dry(At(shape.crackWay * (shape.reach + 40f)), fall), "it is dry out at sea");
            Assert.IsFalse(LandOverhead.Dry(At(shape.crackWay * (shape.stem + 14f)) + Vector3.up * 400f, fall), "it is dry over the land");
            var lip = new Vector2(shape.lips[0].at.x, shape.lips[0].at.z);
            var within = At(lip - shape.lips[0].outward * 8f);
            var o = shape.lips[0].outward;
            Assert.IsTrue(LandOverhead.Dry(within, fall));
            Assert.IsFalse(LandOverhead.Dry(within, fall - new Vector3(o.x, 0f, o.y) * 9f), "a wind does not blow the rain in under the brim");
        }
        finally
        {
            LandOverhead.Take(land);
        }
        Assert.IsFalse(LandOverhead.Any);
    }

    [Test]
    public void AfterRainTheBrimDripsForAnHourAndFallsRunThatAreDryInDryWeather()
    {
        var pace = PaceSettings.Default;
        double hour = pace.dayMinutes * 60.0 / 24.0;
        var systems = new WeatherCells.Systems();
        var place = new Vector2(21000f, -14000f);
        float Rain(double t)
        {
            var now = WeatherAhead.At(1, place, t, pace, 0f, Sky.DefaultLatitude, systems).local;
            return Mathf.Max(now.Rain, now.rainSheet);
        }
        double stops = -1.0;
        for (double t = hour * 3.0; t < hour * 24.0 * 40.0 && stops < 0.0; t += hour / 6.0)
        {
            if (Rain(t) < 0.4f) continue;
            double end = t;
            while (Rain(end) >= BrimWet.FromRain) end += hour / 60.0;
            bool stays = true;
            for (double after = end; after < end + 1.3 * hour && stays; after += hour / 30.0) stays = Rain(after) < BrimWet.FromRain;
            if (stays) stops = end;
            else t = end;
        }
        Assert.Greater(stops, 0.0, "no shower in forty days");
        float Wet(double t) => StemAirStep.WetAt(1, place, t, pace, 0f, Sky.DefaultLatitude);
        float soon = Wet(stops + 0.05 * hour), later = Wet(stops + 0.6 * hour), dry = Wet(stops + 1.2 * hour);
        TestContext.Out?.WriteLine($"wet {soon:0.00} soon after, {later:0.00} later, {dry:0.00} after an hour and more");
        Assert.Greater(soon, later);
        Assert.Greater(later, 0f);
        Assert.AreEqual(0f, dry);
        var asks = StemAir.Water(Of(420)).more.Select(m => m.z).ToList();
        Assert.Greater(asks.Count(a => a > 0f && a < 1f && BrimWet.Runs(soon, a) > 0f), 0, "no fall more runs after rain");
        Assert.Greater(asks.Count(a => a <= 0f), 0);
        Assert.AreEqual(0, asks.Count(a => a > 0f && BrimWet.Runs(dry, a % 1f) > 0f), "it drips in dry weather");
        int drips = asks.Count(a => a >= 1f && BrimWet.Runs(soon, a - 1f) > 0f), fewer = asks.Count(a => a >= 1f && BrimWet.Runs(later, a - 1f) > 0f);
        Assert.Greater(drips, fewer);
    }

    static StemCliffs Rock(StemIslesHanded.Isle isle, out float[] high, out int n, out float step)
    {
        var plan = IslandPlan.MakeSpireIsle(isle.Stood(1), 1);
        n = plan.GridPoints(out step);
        int wide = n;
        float every = step;
        var all = new float[n * n];
        LowWork.For(0, n, j =>
        {
            for (int i = 0; i < wide; i++) all[j * wide + i] = isle.Ground.Shape(new Vector2(i * every - plan.half, j * every - plan.half), out _, out _, out _);
        });
        high = all;
        return new StemCliffs(isle.Shape, high, n, step, plan.half);
    }

    [Test]
    public void AWoodStandsOnTheRockAndNoneInTheShaftOrTheHole()
    {
        var isle = new StemIslesHanded.Isle(new StemPlace(420, Vector2.zero));
        var rock = Rock(isle, out var high, out int n, out float step);
        var above = isle.Wood(1);
        var heights = new float[n * n];
        LowWork.For(0, n, j =>
        {
            for (int i = 0; i < n; i++) heights[j * n + i] = above.over.Shape(new Vector2(i * step - isle.Shape.half, j * step - isle.Shape.half), out _, out _, out _);
        });
        var trees = IslandPlanting.Lay(above, above.over, heights, n, step, isle.Shape.half, new List<Vector3>(), true).pieces.Where(p => p.stem > 0f).ToList();
        int stood = 0;
        foreach (var t in trees)
        {
            var at = t.at;
            if (!rock.Seated(ref at)) continue;
            stood++;
            var q = new Vector2(at.x, at.z);
            Assert.IsFalse(isle.Shape.Open(q, 0f), $"a tree over the shaft or the hole at {at}");
            Assert.Greater(isle.Shape.Rock(at - Vector3.up * 0.6f), 0f, $"a tree in the air at {at}");
            Assert.Less(isle.Shape.Rock(at + Vector3.up * 0.6f), 0f, $"a tree in the rock at {at}");
        }
        TestContext.Out?.WriteLine($"{trees.Count} trees asked, {stood} stand");
        Assert.Greater(stood, 2000);
        Assert.Less(high.Max(), 12f, "the ground the sea asks is not the sea's bed");
    }

    [Test]
    public void ItsRockIsWithinTheGreatIslandOfSpiresCost()
    {
        var isle = new StemIslesHanded.Isle(new StemPlace(420, Vector2.zero));
        var rock = Rock(isle, out _, out _, out _);
        long all = 0;
        foreach (int level in new[] { CliffKey.Coarsest, CliffKey.Feet })
        {
            var keys = rock.Chunks.At(level);
            long tris = 0;
            LowWork.For(0, keys.Count, k =>
            {
                var piece = rock.Piece(keys[k], out var met);
                Assert.Less(piece.rock.corners.Length, CliffPacked.MostCorners);
                if (level == CliffKey.Feet && !piece.rock.Empty) Assert.AreEqual(piece.rock.curtain, met.tris.Length, "drawn and not solid");
                System.Threading.Interlocked.Add(ref tris, piece.Triangles);
            });
            all = System.Math.Max(all, tris);
        }
        Assert.Less(all, 1_000_000);
        Assert.Less(StemFar.Of(isle.Shape).tris.Length / 3, 60000);
        Assert.Less(StemAir.Water(isle.Shape).tris.Count / 3, 40000);
    }

    [Test]
    public void EveryWorldHasAFreePlaceForThemAndTheyMoveNobody([Values(1, 2, 3, 4)] int world)
    {
        var kept_ = new IslandWorld().HandMade(world);
        var placed = IslandLayout.All(world, kept_);
        var sites = WorldSites.Make(world, placed);
        var spires = SpirePlaces.Of(world, placed, sites, kept_);
        var all = StemPlaces.Of(world, placed, sites, kept_, spires);
        Assert.AreEqual(StemPlaces.Many, all.Count);
        foreach (var s in all)
        {
            Assert.Greater(World.Distance(s.centre, World.HomeCentre), 15000f);
            foreach (var p in placed) Assert.Greater(World.Distance(s.centre, p.centre), p.recipe.LandReach + 600f);
            foreach (var o in spires) Assert.GreaterOrEqual(World.Distance(s.centre, o.centre), SpirePlaces.Apart - 1f);
        }
        var near = StemPlaces.Of(world, placed, sites, kept_, spires, new List<SpireAsked> { new SpireAsked(SpireSize.Small, 90f, 25f) });
        Assert.AreEqual(1, near.Count);
        Assert.IsEmpty(new IslandWorld().Spires(world), "one stands without being asked for");
    }
}
