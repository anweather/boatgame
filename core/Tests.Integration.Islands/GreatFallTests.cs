// The great fall one can walk behind (634, -great-fall): off by itself, and then the island is what it was; with it at most one island of a world has it, the same each time asked; it is as wide and as high as was asked, with a hollow behind the water deep enough for a path; the rock is drawn from the side one sees; the path goes from the shore behind the water and out onto the moor with a body's room over it all through the gorge, in four worlds; one behind the water is not swimming; and it is louder down the wind.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class GreatFallTests
{
    const float Body = 1.85f, Steepest = 0.95f, Lifts = 0.45f, InTheGorge = 45f;

    static readonly Dictionary<int, RiverLand> known = new();

    static RiverLand Land(int seed, bool great = true)
    {
        if (great && known.TryGetValue(seed, out var land)) return land;
        IslandWorld.Use(new IslandWorld());
        var world = IslandWorld.Current;
        world.TornFalls = true;
        world.GreatFalls = great;
        var source = MadeIslands.Use();
        int key = GreatFallSite.KeyOf(source, seed);
        if (key == 0) return known[seed] = null;
        var (shape, sites) = source.SettledOf(seed, source.PlacedIn(seed).First(p => p.key == key));
        land = IslandRivers.Of(shape, sites, GreatFallSite.GroundOf(shape), null, great)?.land;
        if (great) known[seed] = land;
        return land;
    }

    [OneTimeTearDown]
    public void LetGo()
    {
        known.Clear();
        IslandWorld.Use(new IslandWorld());
    }

    [Test]
    public void ItHasASwitchOfItsOwnAndIsOff()
    {
        Assert.That(GreatFallSwitch.OnIn(null), Is.False);
        Assert.That(GreatFallSwitch.OnIn(new[] { "Boat.exe", TornFallsSwitch.Asked }), Is.False);
        Assert.That(GreatFallSwitch.OnIn(new[] { "Boat.exe", GreatFallSwitch.Asked }), Is.True);
        Assert.That(new IslandWorld().GreatFalls, Is.False);
        var off = Land(1, false);
        Assert.That(off?.great, Is.Null);
    }

    [Test]
    public void AWorldHasAtMostOneAndTheSameEachTime()
    {
        var land = Land(1);
        Assert.That(land.great, Is.Not.Null);
        IslandWorld.Use(new IslandWorld());
        var world = IslandWorld.Current;
        (world.TornFalls, world.GreatFalls) = (true, true);
        var source = MadeIslands.Use();
        var placed = source.PlacedIn(1);
        Assert.That(placed.Count(p => GreatFallSite.Is(source, 1, p)), Is.EqualTo(1));
        var p = placed.First(q => GreatFallSite.Is(source, 1, q));
        Assert.That((p.centre - IslandPlan.Home(1).centre).magnitude, Is.InRange(GreatFallSite.Nearest, GreatFallSite.Farthest));
        var (shape, sites) = source.SettledOf(1, p);
        var again = IslandRivers.Of(shape, sites, GreatFallSite.GroundOf(shape), null, true).land.great;
        Assert.That(again.way, Is.EqualTo(land.great.way));
        Assert.That(again.fall.at, Is.EqualTo(land.great.fall.at));
    }

    [Test]
    public void SomeWorldsHaveOneAndSomeHaveNone()
    {
        Assert.That(new[] { 1, 2, 3 }.Select(s => Land(s) != null), Is.EqualTo(new[] { true, true, false }));
    }

    [TestCase(1)]
    [TestCase(2)]
    [TestCase(8)]
    [TestCase(12)]
    public void ItIsAsWideAndHighAsAskedWithRoomBehind(int seed)
    {
        var great = Land(seed).great;
        Assert.That(great.fall.half * 2f, Is.InRange(12f, 18f));
        Assert.That(great.fall.High, Is.InRange(10f, 15f));
        float middle = Enumerable.Range(0, (int)great.rim.Long).Select(k => (float)k).OrderBy(a => Mathf.Abs(great.rim.Point(a).x)).First();
        Assert.That(great.rim.Under(middle), Is.InRange(4f, 6.2f));
        Assert.That(great.rim.Point(middle).y - great.rim.Point(middle - 6f).y, Is.Not.EqualTo(0f).Within(0.1f), "the lip is straight");
    }

    static RiverPieces.Piece Skin(RiverLand land, int level)
    {
        var piece = new RiverPieces.Piece();
        GreatFallShape.Into(piece, land.great, land, level);
        return piece;
    }

    static List<float> Over(RiverPieces.Piece piece, IReadOnlyList<int> near, Vector2 p)
    {
        var all = new List<float>();
        foreach (int t in near)
        {
            Vector3 a = piece.at[piece.tris[t]], b = piece.at[piece.tris[t + 1]], c = piece.at[piece.tris[t + 2]];
            float area = (b.x - a.x) * (c.z - a.z) - (c.x - a.x) * (b.z - a.z);
            if (Mathf.Abs(area) < 1e-6f) continue;
            float u = ((b.x - p.x) * (c.z - p.y) - (c.x - p.x) * (b.z - p.y)) / area, v = ((c.x - p.x) * (a.z - p.y) - (a.x - p.x) * (c.z - p.y)) / area, w = 1f - u - v;
            if (u >= 0f && v >= 0f && w >= 0f) all.Add(u * a.y + v * b.y + w * c.y);
        }
        return all;
    }

    [Test]
    public void TheRockIsDrawnFromTheSideOneSees()
    {
        var land = Land(1);
        var great = land.great;
        var piece = Skin(land, 1);
        float under = great.fall.foot + 5f;
        int wall = 0, floor = 0, up = 0;
        float right = 0f, all = 0f;
        for (int t = 0; t < piece.tris.Count; t += 3)
        {
            Vector3 a = piece.at[piece.tris[t]], b = piece.at[piece.tris[t + 1]], c = piece.at[piece.tris[t + 2]], faces = Vector3.Cross(b - a, c - a), middle = (a + b + c) / 3f;
            var local = great.In(new Vector2(middle.x, middle.z));
            if (Mathf.Abs(local.x) > 6f || local.y > 0f || local.y < -7f) continue;
            if (middle.y > under && middle.y < under + 2f)
            {
                if (Mathf.Abs(faces.normalized.y) > 0.5f) continue;
                wall++;
                all += faces.magnitude;
                if (Vector2.Dot(new Vector2(faces.x, faces.z), great.fall.way) > 0f) right += faces.magnitude;
            }
            if (middle.y > great.fall.foot + 3f || middle.y < great.fall.foot + 1.6f || local.y < -5f) continue;
            floor++;
            if (faces.y > 0f) up++;
        }
        Assert.That(wall, Is.GreaterThan(50));
        Assert.That(right / all, Is.GreaterThan(0.85f));
        Assert.That(up / (float)floor, Is.GreaterThan(0.8f));
    }

    [Test]
    public void TheRocksBedsAndBlocksHaveEdges()
    {
        var land = Land(1);
        var piece = Skin(land, 0);
        var normals = new Dictionary<Vector3, List<Vector3>>();
        for (int k = 0; k < piece.at.Count; k++)
        {
            if (!normals.TryGetValue(piece.at[k], out var here)) normals[piece.at[k]] = here = new List<Vector3>();
            here.Add(piece.normal[k]);
        }
        int sharp = normals.Values.Count(n => n.Any(a => n.Any(b => Vector3.Dot(a, b) < 0.6f)));
        Assert.That(sharp / (float)normals.Count, Is.InRange(0.15f, 0.7f));
        var column = new GreatFallRock(land.great, p => land.At(p).ground).Column(land.great.rim.Long * 0.5f, 134, 0.27f);
        var beds = column.Where(p => p.bed >= 0).Select(p => p.bed).ToList();
        Assert.That(beds.Distinct().Count(), Is.GreaterThan(6));
        Assert.That(column.Zip(column.Skip(1), (a, b) => a.bed >= 0 && b.bed >= 0 && a.bed != b.bed ? Mathf.Abs(a.at.y - b.at.y) : 0f).Max(), Is.LessThan(0.35f), "a bed's edge is a slope");
    }

    [TestCase(1)]
    [TestCase(8)]
    public void OneStreamIsBroadAndOneMiddlingAndTheGapIsOffTheMiddle(int seed)
    {
        var land = Land(seed);
        var water = TornFall.Of(land.great.fall, land.great.seed);
        float half = land.great.fall.half * 0.93f, last = water.run.Where(r => r.w < TornFall.Mist).Max(r => r.y);
        var across = Enumerable.Range(0, water.run.Count).Where(k => water.run[k].w < TornFall.Mist && Mathf.Abs(water.run[k].y - 0.5f * last) < 0.03f * last).OrderBy(k => water.more[k].x).ToList();
        float from = across.Average(k => water.more[k].x), began = float.NaN;
        var streams = new List<(float wide, float middle)>();
        foreach (int k in across)
        {
            float x = water.more[k].x - from;
            if (water.run[k].x > 0.4f && float.IsNaN(began)) began = x;
            if (water.run[k].x > 0.4f || float.IsNaN(began)) continue;
            streams.Add((x - began, (x + began) * 0.5f));
            began = float.NaN;
        }
        var widest = streams.OrderByDescending(s => s.wide).ToList();
        Assert.That(widest[0].wide, Is.GreaterThan(1.5f * widest[1].wide).And.GreaterThan(0.45f * half));
        Assert.That(widest[1].wide, Is.GreaterThan(1.3f * (widest.Count > 2 ? widest[2].wide : 0f)));
        Assert.That(Mathf.Abs(widest[0].middle + widest[1].middle) * 0.5f, Is.GreaterThan(0.02f * half));
    }

    [TestCase(1)]
    [TestCase(2)]
    [TestCase(8)]
    [TestCase(9)]
    public void ThePathGoesBehindTheWaterAndOutWithABodysRoom(int seed)
    {
        var land = Land(seed);
        var great = land.great;
        var piece = Skin(land, 1);
        float before = float.NaN;
        int behind = 0;
        for (int k = 0; k < great.way.Count; k++)
        {
            var p = great.way[k];
            var near = Enumerable.Range(0, piece.tris.Count / 3).Select(t => t * 3).Where(t => (new Vector2(piece.at[piece.tris[t]].x, piece.at[piece.tris[t]].z) - p).sqrMagnitude < 2.6f).ToList();
            var rock = Over(piece, near, p);
            float feet = great.Stands(p, great.fall.foot + 3f, out float ledge) ? ledge : land.At(p).ground;
            var stood = rock.Where(y => Mathf.Abs(y - feet) < Lifts).ToList();
            if (stood.Count > 0) feet = stood.Max();
            if (great.In(p).y < InTheGorge) Assert.That(rock.Where(y => y > feet + Lifts && y < feet + Body), Is.Empty, $"rock in the way at {great.In(p)}");
            if (k > 0 && great.In(p).y < InTheGorge) Assert.That(Mathf.Abs(feet - before), Is.LessThan(Lifts + Steepest * (p - great.way[k - 1]).magnitude), $"a step too high at {great.In(p)}");
            before = feet;
            var local = great.In(p);
            if (local.y > 0f || Mathf.Abs(local.x) > great.fall.half) continue;
            behind++;
            Assert.That(RiverWading.At(land, new Vector3(p.x, feet + 0.1f, p.y), out _, out _), Is.False, "swims behind the water");
        }
        Assert.That(behind, Is.GreaterThan(8));
        var out_ = great.way[^1];
        Assert.That(land.At(out_).ground, Is.EqualTo(great.natural(out_)).Within(0.6f).And.GreaterThan(great.fall.foot + 6f));
        Assert.That(land.At(great.way[0]).ground, Is.LessThan(great.fall.foot));
    }

    [Test]
    public void ItIsLouderDownTheWindAndTheSameCloseBy()
    {
        var land = Land(1);
        var heard = new RiverHeard(land, null);
        var fall = land.great.fall;
        Vector3 Ear(float off) => new(fall.at.x - fall.way.x * off, fall.top + 20f, fall.at.y - fall.way.y * off);
        float Loud(float off, float wind) => heard.From(Ear(off), RiverHeard.Roar, -fall.way * wind).loud;
        Assert.That(Loud(900f, 9f), Is.GreaterThan(1.4f * Loud(900f, 0f)));
        Assert.That(Loud(900f, -9f), Is.LessThan(0.7f * Loud(900f, 0f)).And.GreaterThan(0f));
        Assert.That(Loud(20f, 9f), Is.EqualTo(Loud(20f, 0f)).Within(0.001f));
        Assert.That(Loud(40f, 0f), Is.GreaterThan(Loud(900f, 0f) * 5f));
    }

    [TestCase(1)]
    [TestCase(2)]
    [TestCase(8)]
    [TestCase(9)]
    [TestCase(12)]
    public void TheShipFloatsBeforeTheShoreItsPathComesFrom(int seed)
    {
        var land = Land(seed);
        var source = (MadeIslands)IslandPlan.Source;
        var p = source.PlacedIn(seed).First(q => q.key == GreatFallSite.KeyOf(source, seed));
        var lies = GreatFallSite.Before(source, seed, 90f);
        Assert.That(lies, Is.Not.Null);
        var shore = p.centre + land.great.way[0];
        TestContext.Out?.WriteLine($"world {seed}, island {p.key}: laid {(lies.Value.at - shore).magnitude:0} m off the path's foot at {source.SettledOf(seed, p).shape.Height(land.great.way[0]):0.0} m, looking {lies.Value.bearing:0}; the fall {(land.great.fall.at - land.great.way[0]).magnitude:0} m up, its water goes {Mathf.Atan2(land.great.fall.way.x, land.great.fall.way.y) * Mathf.Rad2Deg:0}; {World.Distance(p.centre, World.HomeCentre) / 1000f:0.0} km from home");
        Assert.That((lies.Value.at - shore).magnitude, Is.LessThan(500f));
        IslandWorld.Current.GreatFalls = false;
        Assert.That(GreatFallSite.Before(source, seed, 90f), Is.Null, "a game without the switch has none to sail to");
        IslandWorld.Current.GreatFalls = true;
    }

    [Test]
    public void WhereAWorldHasNoneTheShipIsLaidNowhere()
    {
        Land(3);
        Assert.That(GreatFallSite.Before((MadeIslands)IslandPlan.Source, 3, 90f), Is.Null);
    }

    static readonly System.Globalization.CultureInfo Plainly = System.Globalization.CultureInfo.InvariantCulture;

    static List<(string name, Vector3 eye, Vector3 toward, float wide, float hour)> Eyes(RiverLand land, MadeIslands source, PlacedIsland p)
    {
        var great = land.great;
        var fall = great.fall;
        float middle = great.rim.Long * 0.5f, ledge = great.LedgeAt(middle);
        Vector2 On(float along) => great.Out(great.rim.Point(along) + great.rim.Out(along) * great.WayAt(along));
        Vector3 At(Vector2 q, float high) => new(q.x, high, q.y);
        Vector3 Stood(int k, float over = 1.65f) => At(great.way[k], land.At(great.way[k]).ground + over);
        int from = Enumerable.Range(0, great.way.Count).First(k => (great.way[k] - fall.at).magnitude < 75f), near = Enumerable.Range(0, great.way.Count).First(k => (great.way[k] - fall.at).magnitude < 34f);
        var lip = At(fall.at, fall.top - 3f);
        var whole = At(fall.at, (fall.top + fall.foot) * 0.5f);
        var (ship, _) = GreatFallSite.Before(source, 1, 90f).Value;
        var sea = At(ship - p.centre, 5f);
        var behind = At(On(middle), ledge + 1.65f);
        var fireFrom = great.old.On(0.4f, 1.9f);
        var rim = Stood(great.way.Count - 1, 1.65f);
        return new()
        {
            ("great-fall-shore", sea, At(fall.at, fall.top + 6f), 60f, 8.5f),
            ("great-fall-gorge", Stood(from), whole, 60f, 8.5f),
            ("great-fall-close", Stood(near), whole, 70f, 8.5f),
            ("great-fall-behind", behind, At(great.Out(new Vector2(-2f, 24f)), fall.foot + 3f), 70f, 8.5f),
            ("great-fall-old-fire", At(new Vector2(fireFrom.x, fireFrom.z), ledge + 1.5f), great.old.at, 60f, 8.5f),
            ("great-fall-rim", rim, lip, 70f, 8.5f),
            ("great-fall-above", At(great.Out(new Vector2(20f, 60f)), fall.top + 25f), whole, 60f, 12f),
            ("great-fall-low-sun", behind, At(great.Out(new Vector2(-2f, 24f)), fall.foot + 3f), 70f, 18.1f),
            ("great-fall-night", Stood(from), whole, 60f, 21.5f),
        };
    }

    static string Line(string name, Vector3 eye, Vector3 toward, float wide, float hour) => string.Format(Plainly, "see {0} {1:0.0} {2:0.0} {3:0.0} {4:0.0} {5:0.0} {6:0.0} {7:0} {8:0.#}", name, eye.x, eye.y, eye.z, toward.x, toward.y, toward.z, wide, hour);

    static string Listed
    {
        get
        {
            var d = new System.IO.DirectoryInfo(System.AppContext.BaseDirectory);
            while (!System.IO.Directory.Exists(System.IO.Path.Combine(d.FullName, "tools", "measure"))) d = d.Parent;
            return System.IO.Path.Combine(d.FullName, "tools/measure/play/tour/great-fall.isle.txt");
        }
    }

    [Test]
    public void ThePcsPictureListStandsWhereTheFallIs()
    {
        var land = Land(1);
        var source = (MadeIslands)IslandPlan.Source;
        var p = source.PlacedIn(1).First(q => q.key == GreatFallSite.KeyOf(source, 1));
        var eyes = Eyes(land, source, p);
        var lines = new List<string> { "fair", "hour 8.5", string.Format(Plainly, "isle great-fall {0:0.0} {1:0.0} {2:0.0} {3:0.0} {4:0.0}", p.centre.x, p.centre.y, eyes[0].eye.x, eyes[0].eye.y, eyes[0].eye.z) };
        foreach (var (name, eye, toward, wide, hour) in eyes)
        {
            var under = new Vector2(eye.x, eye.z);
            float floor = land.great.UnderTheBed(under, out float along, out _) ? land.great.LedgeAt(along) : land.At(under).ground;
            Assert.That(eye.y - floor, Is.GreaterThan(1.2f), $"{name}: the eye is in the ground");
            lines.Add("place " + name);
            lines.Add(Line(name, eye, toward, wide, hour));
        }
        lines.Add("say done");
        string made = string.Join("\n", lines) + "\n";
        if (System.Environment.GetEnvironmentVariable("GREAT_FALL_LIST") == "1") System.IO.File.WriteAllText(Listed, made);
        Assert.That(System.IO.File.ReadAllText(Listed).Replace("\r", ""), Is.EqualTo(made), "the fall has moved: GREAT_FALL_LIST=1 dotnet test core/Tests.Integration.Islands --filter ThePcsPictureList lays the list anew");
    }
}
