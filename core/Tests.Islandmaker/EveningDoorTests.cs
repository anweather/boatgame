// The Evening Door (#1625, D64) as the game holds it, read from its island file and its arch: the study's numbers on the ground (its size, the landing, the camp, the village's level ground and as much again, the row, the way in, the way up on foot, fresh water), its sand, stone and what grows; the arch closed at every fineness with the stone's thickness, joined to the cliffs it stands in, its collider and far shape true to it; and the wind squeezed in the gap, still behind the ring, with its sign on the water.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class EveningDoorTests
{
    static readonly Lazy<EveningDoorIsle> isle = new(() => EveningDoorHanded.Read(Folder()));

    public static EveningDoorIsle Isle => isle.Value;

    static string Folder()
    {
        for (var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory); d != null; d = d.Parent)
        {
            var at = Path.Combine(d.FullName, "unity", "Assets", "StreamingAssets", EveningDoorHanded.FolderName);
            if (Directory.Exists(at)) return at;
        }
        throw new DirectoryNotFoundException(EveningDoorHanded.FolderName);
    }

    static void Say(FormattableString line) => TestContext.Out?.WriteLine(line.ToString(System.Globalization.CultureInfo.InvariantCulture));

    static (float metres, float steepest, float climb) Walk(IReadOnlyList<Vector2> way, Func<Vector2, float> height)
    {
        var at = new List<Vector2>();
        for (int k = 1; k < way.Count; k++)
        {
            int n = Mathf.Max(1, Mathf.RoundToInt((way[k] - way[k - 1]).magnitude));
            for (int i = 0; i < n; i++) at.Add(Vector2.Lerp(way[k - 1], way[k], i / (float)n));
        }
        at.Add(way[^1]);
        float metres = 0f, steepest = 0f, climb = 0f;
        for (int k = 1; k < at.Count; k++)
        {
            metres += (at[k] - at[k - 1]).magnitude;
            climb += Mathf.Max(0f, height(at[k]) - height(at[k - 1]));
            if (k >= 8) steepest = Mathf.Max(steepest, Mathf.Abs(height(at[k]) - height(at[k - 8])) / 8f);
        }
        return (metres, steepest, climb);
    }

    [Test]
    public void ItsGroundIsTheStudys()
    {
        int land = 0;
        float highest = 0f;
        for (float z = -636f; z <= 636f; z += 4f)
            for (float x = -636f; x <= 636f; x += 4f)
            {
                float h = Isle.Height(new Vector2(x, z));
                if (h > 0f) land++;
                highest = Mathf.Max(highest, h);
            }
        Say($"land {land * 16f / 10000f:0.0} ha, highest {highest:0} m");
        Assert.That(land * 16f / 10000f, Is.InRange(63f, 67f));
        Assert.That(highest, Is.InRange(296f, 299.1f));
        Assert.That(Isle.Height(EveningDoorIsle.Landing), Is.InRange(0.2f, 0.8f), "the landing at the water's edge");
        Assert.That(Isle.Height(EveningDoorIsle.Camp), Is.GreaterThan(2.5f), "the camp over the tide line");
        var home = Isle.Home(1);
        Assert.That(home.ground.share, Is.GreaterThan(0.9f), "level ground for the village");
        Assert.That(home.ground.growShare, Is.GreaterThan(0.9f), "and as much again");
        Assert.That(home.ground.room && home.ground.roomToGrow);
        Assert.That(home.anchorage.row, Is.LessThan(210f), "the row");
        Assert.That(home.anchorage.depth, Is.GreaterThan(12f), "the water at her anchor");
        for (int k = 0; k < 16; k++)
        {
            var p = EveningDoorIsle.Anchorage + IslandShape.Compass(k * 22.5f) * ShipAccess.Swing;
            Assert.That(-Isle.Height(p), Is.GreaterThan(ShipAccess.Deep), "room to swing");
        }
    }

    [Test]
    public void TheHighPlaceIsAQuarterOfAnHourUpAndNoWayIsTooSteep()
    {
        var (metres, steepest, climb) = Walk(EveningDoorIsle.WayUp, Isle.Surface);
        Say($"the way up: {metres:0} m, {metres / 1.5f / 60f:0.0} min at 1.5 m/s, climbs {climb:0} m, steepest {steepest:0.00} over 8 m, to {Isle.Surface(EveningDoorIsle.High):0} m");
        Assert.That(metres / 1.5f / 60f, Is.LessThan(15f));
        Assert.That(steepest, Is.LessThan(0.66f));
        Assert.That(Isle.Surface(EveningDoorIsle.High), Is.InRange(160f, 172f));
        Assert.That(Isle.arch.StoneAt(EveningDoorIsle.High, out _, out _), "the high place is on the arch itself");
        foreach (var to in new[] { EveningDoorIsle.Camp, EveningDoorIsle.VillageFire })
            Assert.That(Walk(new[] { EveningDoorIsle.Landing, to }, Isle.Surface).steepest, Is.LessThan(0.2f));
        Assert.That(Walk(new[] { EveningDoorIsle.Landing, EveningDoorIsle.Camp }, Isle.Surface).metres, Is.LessThan(60f), "landing to camp");
    }

    [Test]
    public void FreshWaterIsAMinuteFromTheCampAndRunsDownhill()
    {
        Assert.That(Isle.ToFreshWater(EveningDoorIsle.WaterDrawn), Is.LessThan(8f));
        Assert.That((EveningDoorIsle.WaterDrawn - EveningDoorIsle.Camp).magnitude, Is.LessThan(70f));
        Assert.That(EveningDoorIsle.FallLip.y - EveningDoorIsle.FallFoot.y, Is.GreaterThan(105f), "the fall");
        int wet = 0, all = 0;
        for (int k = 1; k < EveningDoorIsle.Stream.Length - 2; k++)
            for (float t = 0f; t < 1f; t += 0.2f)
            {
                var p = Vector2.Lerp(EveningDoorIsle.Stream[k - 1], EveningDoorIsle.Stream[k], t);
                all++;
                if (Isle.shape.GroundAt(p) == IslandGround.River) wet++;
            }
        Say($"the stream is water at {wet} of {all} places along it");
        Assert.That(wet / (float)all, Is.GreaterThan(0.85f));
        float last = float.MaxValue;
        foreach (var p in EveningDoorIsle.Stream)
        {
            float h = Isle.Height(p);
            Assert.That(h, Is.LessThan(last + 0.25f), $"the stream's bed at {p}");
            last = Mathf.Min(last, h);
        }
    }

    [Test]
    public void ItsSandIsAtTheLandingAndTheNeckAndItsCliffsAreStone()
    {
        var ground = EveningDoorHanded.Ground(Isle);
        Assert.That(ground.GroundAt(EveningDoorIsle.Landing + new Vector2(6f, 0f)), Is.EqualTo(MadeLook.Beach));
        Assert.That(ground.GroundAt(EveningDoorIsle.VillageFire), Is.EqualTo(MadeLook.Low));
        Assert.That(ground.GroundAt(EveningDoorIsle.Anchorage), Is.EqualTo(MadeLook.Sea));
        int stone = 0, all = 0;
        for (float turn = 120f; turn <= 240f; turn += 2f)
            for (float r = 200f; r < 380f; r += 4f)
            {
                var p = new Vector2(Mathf.Cos(turn * Mathf.Deg2Rad), Mathf.Sin(turn * Mathf.Deg2Rad)) * r;
                if (Isle.Height(p) is < 15f or > 90f) continue;
                all++;
                if (ground.GroundAt(p) == MadeLook.Cliff) stone++;
            }
        Say($"{stone} of {all} places on the western cliffs are stone");
        Assert.That(stone / (float)all, Is.GreaterThan(0.85f));
    }

    [Test]
    public void PalmsStandLowAndWoodHigherAndNothingInTheWaterOrOnTheArch()
    {
        var growth = EveningDoorHanded.Growth(Isle, 1);
        var tiles = growth.Every();
        var palms = tiles.SelectMany(t => t.palms).ToList();
        var trees = tiles.SelectMany(t => t.trees).ToList();
        Say($"{palms.Count} palms, {trees.Count} trees and plants; {palms.Count(p => p.Foot.x > 150f)} palms on the eastern ground; trees of 6 m or more {trees.Count(t => t.height > 6f)}");
        Assert.That(palms.Count, Is.GreaterThan(400));
        Assert.That(trees.Count(t => t.height > 6f), Is.GreaterThan(1000));
        Assert.That(trees.Where(t => t.foot.y > EveningDoorIsle.ClippedTo).Select(t => t.height), Is.Not.Empty.And.All.LessThan(7f), "the wind keeps the crest's trees small");
        foreach (var p in palms)
        {
            Assert.That(p.foot.y, Is.LessThan(EveningDoorIsle.Biome.palmsBelow + 0.5f));
            Assert.That(Isle.ToFreshWater(p.Foot), Is.GreaterThan(-1.5f), "a palm in the stream");
            Assert.That(Isle.arch.StoneAt(p.Foot, out _, out _), Is.False, "a palm under the arch");
        }
    }

    [Test, NonParallelizable]
    public void TheWindKeepsTheTreesOnItsRimLowAndMovesNone()
    {
        var was = EveningDoorHanded.Growth(Isle, 1).Every().SelectMany(t => t.trees).ToList();
        TrueSize.On = true;
        try
        {
            var now = EveningDoorHanded.Growth(Isle, 1).Every().SelectMany(t => t.trees).ToList();
            CollectionAssert.AreEqual(was.Select(t => (t.kind, t.foot, t.turn)), now.Select(t => (t.kind, t.foot, t.turn)));
            float Middle(IEnumerable<ForestTrees.Tree> of) => of.Select(t => t.height).OrderBy(h => h).ElementAt(of.Count() / 2);
            bool Rim(ForestTrees.Tree t) => !ForestTrees.Low(t.kind) && t.foot.x < -200f && t.foot.y > 150f;
            bool Foot(ForestTrees.Tree t) => !ForestTrees.Low(t.kind) && t.foot.y < 60f;
            var from = PrevailingWind.From(1, EveningDoorPlace.Centre).normalized;
            var blown = now.Where(t => Rim(t) && t.blown > 0.5f).ToList();
            Say($"the rim's middle tree {Middle(was.Where(Rim)):0.0} m, now {Middle(now.Where(Rim)):0.0}; low down {Middle(was.Where(Foot)):0.0}, now {Middle(now.Where(Foot)):0.0}; {now.Count(t => t.height >= 18f)} trees of 18 m still, {was.Count(t => t.height >= 18f)} before");
            Assert.That(Middle(now.Where(Rim)), Is.InRange(4.5f, 9f), "low by the wind alone, not by the height too");
            Assert.That(now.Where(t => Rim(t) && t.kept > 0f).Select(t => t.kept).Min(), Is.GreaterThan(0.1f), "a tree, not a slab");
            Assert.That(Middle(now.Where(Foot)), Is.GreaterThan(0.93f * Middle(was.Where(Foot))));
            Assert.That(now.Count(t => t.height >= 18f), Is.GreaterThan(200), "masts in the lee");
            Assert.That(blown.Count(t => (t.tip.x - t.foot.x) * from.x + (t.tip.z - t.foot.z) * from.y < 0f), Is.EqualTo(blown.Count), "every one leans away from the wind");
        }
        finally
        {
            TrueSize.On = false;
        }
    }

    static float ToFace(Vector3 p, Vector3 a, Vector3 b, Vector3 c)
    {
        static float ToEdge(Vector3 p, Vector3 a, Vector3 b)
        {
            var ab = b - a;
            return (p - a - ab * Mathf.Clamp01(Vector3.Dot(p - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-9f))).magnitude;
        }
        var n = Vector3.Cross(b - a, c - a);
        float edges = Mathf.Min(ToEdge(p, a, b), Mathf.Min(ToEdge(p, b, c), ToEdge(p, c, a)));
        if (n.sqrMagnitude < 1e-9f) return edges;
        n = n.normalized;
        var on = p - n * Vector3.Dot(p - a, n);
        bool within = Vector3.Dot(Vector3.Cross(b - a, on - a), n) >= 0f && Vector3.Dot(Vector3.Cross(c - b, on - b), n) >= 0f && Vector3.Dot(Vector3.Cross(a - c, on - c), n) >= 0f;
        return within ? Mathf.Abs(Vector3.Dot(p - a, n)) : edges;
    }

    static IEnumerable<(string name, (int round, int through) fine)> Finenesses => new[] { ("drawn", DoorArch.Drawn), ("solid", DoorArch.Solid), ("far", DoorArch.Far) };

    [TestCaseSource(nameof(Finenesses))]
    public void TheArchIsOneClosedStone((string name, (int round, int through) fine) of)
    {
        var shell = Isle.arch.Shell(of.fine);
        var edges = new Dictionary<(int, int), int>();
        for (int t = 0; t < shell.triangles.Length; t += 3)
            for (int e = 0; e < 3; e++)
            {
                var edge = (shell.triangles[t + e], shell.triangles[t + (e + 1) % 3]);
                Assert.That(edges.ContainsKey(edge), Is.False, "two faces turned opposite ways");
                edges[edge] = 1;
            }
        foreach (var (a, b) in edges.Keys) Assert.That(edges.ContainsKey((b, a)), "an open edge");
        float worst = 0f;
        if (of.name != "drawn")
        {
            var fine = Isle.arch.Shell(DoorArch.Drawn);
            var skin = new List<(Vector3 a, Vector3 b, Vector3 c, Vector3 middle, float reach)>();
            for (int t = 0; t < fine.triangles.Length; t += 3)
            {
                Vector3 a = fine.vertices[fine.triangles[t]], b = fine.vertices[fine.triangles[t + 1]], c = fine.vertices[fine.triangles[t + 2]], m = (a + b + c) / 3f;
                if (m.y > -4f) skin.Add((a, b, c, m, Mathf.Max((a - m).magnitude, Mathf.Max((b - m).magnitude, (c - m).magnitude))));
            }
            var offs = new float[shell.triangles.Length / 3];
            System.Threading.Tasks.Parallel.For(0, offs.Length / 5, n =>
            {
                int t = 5 * n;
                var m = (shell.vertices[shell.triangles[3 * t]] + shell.vertices[shell.triangles[3 * t + 1]] + shell.vertices[shell.triangles[3 * t + 2]]) / 3f;
                if (m.y < 0f) return;
                float best = float.MaxValue;
                foreach (var s in skin)
                    if ((s.middle - m).magnitude - s.reach < best) best = Mathf.Min(best, ToFace(m, s.a, s.b, s.c));
                offs[t] = best;
            });
            worst = offs.Max();
        }
        Say($"{of.name}: {shell.triangles.Length / 3} faces, {shell.vertices.Length} places, {DoorArch.Volume(shell):0} m3 of stone, no face's middle more than {worst:0.00} m off the drawn stone");
        Assert.That(DoorArch.Volume(shell), Is.GreaterThan(100000f));
        Assert.That(worst, Is.LessThan(of.name == "solid" ? 2f : 6.5f));
    }

    [Test]
    public void TheArchIsThickOverheadAndGrownIntoTheCliffs()
    {
        float thinnest = float.MaxValue;
        for (float z = -40f; z <= 20f; z += 2f)
        {
            float most = 0f;
            for (float x = -372f; x < -262f; x += 1f)
                if (Isle.arch.StoneAt(new Vector2(x, z), out float low, out float high)) most = Mathf.Max(most, high - low);
            thinnest = Mathf.Min(thinnest, most);
        }
        Say($"stone over the way in at least {thinnest:0} m thick at its thickest, across the whole way");
        Assert.That(thinnest, Is.GreaterThan(55f));
        var steps = new List<float>();
        foreach (int side in new[] { 0, Isle.arch.round - 1 })
            for (int i = 0; i < Isle.arch.through; i++)
            {
                var p = Isle.arch.over[side, i];
                if (p.y > 40f && p.x is > -345f and < -285f) steps.Add(Mathf.Abs(p.y - Isle.Height(new Vector2(p.x, p.z))));
            }
        steps.Sort();
        Say($"the arch's top meets the cliffs' at {steps.Count} places along its two sides, half within {steps[steps.Count / 2]:0.00} m, the worst {steps[^1]:0.0} m");
        Assert.That(steps.Count, Is.GreaterThan(30));
        Assert.That(steps[^1], Is.LessThan(6f));
        foreach (int side in new[] { 0, Isle.arch.round - 1 })
            for (int i = 10; i < Isle.arch.through - 10; i++) Assert.That(Isle.arch.under[side, i].y, Is.LessThan(-13f), "its feet under the sea's bed");
    }

    [Test]
    public void NoGroundShowsInTheWayInOnTheGamesOwnGridAndTheStoneMeetsWholeGround()
    {
        var ground = EveningDoorHanded.Ground(Isle);
        int asked = 0;
        float highest = float.MinValue;
        for (float x = -385f; x <= -250f; x += 1f)
            for (float z = -70f; z <= 50f; z += 1f)
            {
                var p = new Vector2(x, z);
                if (!Isle.arch.StoneAt(p, out float low, out _) || low < 1f) continue;
                asked++;
                highest = Mathf.Max(highest, Mathf.Max(ground.Shape(p, out _, out _, out _), Isle.Height(p)));
            }
        Say($"{asked} places in the way in, the ground nowhere over {highest:0.0} m");
        Assert.That(asked, Is.GreaterThan(5000));
        Assert.That(highest, Is.LessThan(0f), "ground through the arch's wall");
        var under = new List<float>();
        foreach (int side in new[] { 0, Isle.arch.round - 1 })
            for (int i = 0; i < Isle.arch.through; i++)
            {
                var p = Isle.arch.over[side, i];
                if (p.y > 60f && p.x is > -340f and < -290f) under.Add(p.y - ground.Shape(new Vector2(p.x, p.z), out _, out _, out _));
            }
        Say($"on the drawn ground the stone's sides end within {under.Max(u => Mathf.Abs(u)):0.0} m of it at {under.Count} places");
        Assert.That(under.Count, Is.GreaterThan(30));
        Assert.That(under.Max(u => Mathf.Abs(u)), Is.LessThan(5f));
    }

    [Test]
    public void AWalkerOnTheHighPlaceStandsOnTheCollidersTop()
    {
        var solid = Isle.arch.Shell(DoorArch.Solid);
        int half = solid.triangles.Length;
        float worst = 0f;
        int stood = 0;
        for (float x = -330f; x <= -296f; x += 2f)
            for (float z = -40f; z <= 20f; z += 2f)
            {
                if (!Isle.arch.StoneAt(new Vector2(x, z), out _, out float top)) continue;
                var here = new Vector2(x, z);
                float leans = new Vector2(Isle.Surface(here + Vector2.right * 2f) - Isle.Surface(here - Vector2.right * 2f), Isle.Surface(here + Vector2.up * 2f) - Isle.Surface(here - Vector2.up * 2f)).magnitude / 4f;
                if (leans > 1f) continue;
                float hit = float.MinValue;
                for (int t = 0; t < half; t += 3)
                {
                    Vector3 a = solid.vertices[solid.triangles[t]], b = solid.vertices[solid.triangles[t + 1]], c = solid.vertices[solid.triangles[t + 2]];
                    float whole = (b.x - a.x) * (c.z - a.z) - (c.x - a.x) * (b.z - a.z);
                    if (Mathf.Abs(whole) < 1e-6f) continue;
                    float u = ((x - a.x) * (c.z - a.z) - (c.x - a.x) * (z - a.z)) / whole, v = ((b.x - a.x) * (z - a.z) - (x - a.x) * (b.z - a.z)) / whole;
                    if (u >= 0f && v >= 0f && u + v <= 1f) hit = Mathf.Max(hit, a.y + (b.y - a.y) * u + (c.y - a.y) * v);
                }
                stood++;
                worst = Mathf.Max(worst, Mathf.Abs(hit - top));
            }
        Say($"{stood} places on top of the arch a person can stand on, the collider no more than {worst:0.00} m off");
        Assert.That(stood, Is.GreaterThan(200));
        Assert.That(worst, Is.LessThan(0.6f));
    }

    [Test]
    public void TheWindIsSqueezedUnderTheArchAndStillBehindTheRing()
    {
        var wind = new DoorWind(Isle);
        Vector2 gap = new(-310f, -10f), mouth = new(-230f, -10f), outside = new(-900f, -10f), west = new(-170f, 90f), east = new(-430f, -10f);
        var fromWest = new Vector2(8f, 0f);
        Assert.That(wind.Share(gap, fromWest), Is.EqualTo(1.4f).Within(0.01f), "a gust at the mouth");
        Assert.That(wind.Ruffled(mouth, fromWest), "dark water inside, in the tongue");
        Assert.That(wind.Smooth(west, fromWest), "smooth under the western cliffs");
        Assert.That(wind.Share(outside, fromWest), Is.EqualTo(1f).Within(0.02f));
        Assert.That(wind.Ruffled(east, new Vector2(-8f, 0f)), "with the wind from the east the tongue comes out to meet her");
        foreach (var across in new[] { new Vector2(0f, 8f), new Vector2(0f, -8f) })
        {
            Assert.That(wind.Share(gap, across), Is.LessThan(0.2f), "still under the arch");
            Assert.That(wind.Smooth(gap, across));
        }
        for (int k = 0; k < 16; k++)
        {
            var w = IslandShape.Compass(k * 22.5f) * 8f;
            float anchorage = wind.Share(EveningDoorIsle.Anchorage, w), landing = wind.Share(EveningDoorIsle.Landing, w), most = 0f;
            for (float x = -640f; x <= 640f; x += 40f)
                for (float z = -640f; z <= 640f; z += 40f) most = Mathf.Max(most, wind.Share(new Vector2(x, z), w));
            Say($"wind toward {k * 22.5f:0}: in the gap {wind.Share(gap, w):0.00}, at her anchor {anchorage:0.00}, at the landing {landing:0.00}");
            Assert.That(most, Is.LessThan(DoorWind.Squeezed + 0.001f));
            Assert.That(anchorage, Is.LessThan(1.01f));
        }
        for (float x = -520f; x < 100f; x += 1f)
            foreach (var w in new[] { fromWest, new Vector2(-6f, 3f) })
                Assert.That((wind.At(new Vector2(x + 1f, -10f), w) - wind.At(new Vector2(x, -10f), w)).magnitude / w.magnitude, Is.LessThan(0.08f), $"no wall in the wind at {x}");
    }
}
