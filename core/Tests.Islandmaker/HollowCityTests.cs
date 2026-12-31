using System;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using NUnit.Framework;
using UnityEngine;

// The city in the cave as the game has it (-hollow): what is kept in its file is read again the same, light and all, each light on its own corner; every corner's record lies as Unity lays it; no mesh is so large that handing it over holds a frame; a body walks it on what it meets in the game, from the dark way to the last hung house, and nowhere is there nothing underfoot; it stands where the noon sun is as low as its Light needs, clear of the made islands.
public class HollowCityTests
{
    const float PlacesReached = 0.92f;
    const int CornersMost = 90000, PartMost = 90000;

    static readonly Lazy<HollowKept> city = new(() =>
    {
        string file = Path.Combine(Path.GetTempPath(), $"hollow-{Guid.NewGuid():N}.town");
        try
        {
            new HollowMade(() => 0.0).Kept().Write(file);
            var kept = HollowKept.Read(file, () => 0.0);
            Numbered(kept);
            kept.Write(file);
            return HollowKept.Read(file, () => 0.0);
        }
        finally { if (File.Exists(file)) File.Delete(file); }
    });

    static LaidCorner Number(int i) => new() { first = new Color32((byte)i, (byte)(i >> 8), (byte)(i >> 16), 9), second = new Color32(1, 2, 3, 200), way = new Color32((byte)(1 + i % 255), 130, (byte)(i % 128), 1), thrown = new Color32(0, 4, 8, (byte)(i * 7)) };

    static LaidCorner[] Numbers(int many) => Enumerable.Range(0, many).Select(Number).ToArray();

    static void Numbered(HollowKept kept)
    {
        foreach (var p in kept.rock)
            foreach (var part in new[] { p.near, p.far }) part.light = Numbers(part.at.Length);
        foreach (var c in kept.cells)
        {
            c.near = c.town.near.Select(l => Numbers(l.shape.vertices.Count)).ToArray();
            c.rooms = c.town.rooms.Select(l => Numbers(l.shape.vertices.Count)).ToArray();
            c.plain = Numbers(c.town.plain?.shape.vertices.Count ?? 0);
        }
    }

    static void Same(LaidCorner[] light, int corners, string what)
    {
        Assert.AreEqual(corners, light.Length, what);
        for (int i = 0; i < light.Length; i += 1 + light.Length / 50) Assert.AreEqual(LaidKept.Kept(Number(i)), light[i], $"{what}, corner {i}");
    }

    [Test]
    public void EveryCornerIsReadAgainWithItsOwnLight()
    {
        foreach (var p in city.Value.rock)
        {
            Same(p.near.light, p.near.at.Length, "rock " + p.foot);
            Same(p.far.light, p.far.at.Length, "rock from far " + p.foot);
        }
        foreach (var c in city.Value.cells)
        {
            foreach (var (lot, light) in c.Near.Concat(c.Rooms)) Same(light, lot.shape.vertices.Count, lot.shape.look);
            if (c.town.plain != null) Same(c.plain, c.town.plain.shape.vertices.Count, "from far");
        }
    }

    [Test]
    public void ARecordLiesAsUnityLaysIt()
    {
        static int At<T>(string field) => (int)Marshal.OffsetOf<T>(field);
        Assert.AreEqual((0, 12, 16, HollowCounted.RockCorner - LaidCorner.Bytes), (At<CliffPiece.Corner>("at"), At<CliffPiece.Corner>("look"), At<CliffPiece.Corner>("way"), Marshal.SizeOf<CliffPiece.Corner>()), "place, colour, then the texture's");
        Assert.AreEqual((0, 12, 24, TownCorner.Bytes), (At<TownCorner>("at"), At<TownCorner>("way"), At<TownCorner>("uv"), Marshal.SizeOf<TownCorner>()), "place, normal, then the texture's");
        Assert.AreEqual((0, 4, 8, 12, LaidCorner.Bytes), (At<LaidCorner>("first"), At<LaidCorner>("second"), At<LaidCorner>("way"), At<LaidCorner>("thrown"), Marshal.SizeOf<LaidCorner>()), "TEXCOORD4 to 7");
    }

    [Test]
    public void ThePavingsEdgeIsKeptAtItsOwnCornersAndHandedInTheWaysFourthByte()
    {
        var solid = new HollowSolid();
        int asked = 0;
        foreach (var p in city.Value.rock.Where(p => p.foot.y < HollowRock.Cube))
        {
            Assert.AreEqual((p.near.at.Length, p.far.at.Length), (p.near.edge.Length, p.far.edge.Length));
            var corners = p.near.Corners();
            for (int i = 0; i < corners.Length; i += 37, asked++)
            {
                Assert.AreEqual(HollowStone.Edge(solid, p.near.at[i] + p.foot, p.near.way[i].normalized), p.near.edge[i], 0.08f, $"corner {i} of {p.foot}");
                Assert.AreEqual(p.near.edge[i], (corners[i].way.a / 127.5f - 1f) * HollowRock.EdgeReach, 0.01f);
                Assert.AreEqual(CliffPiece.Rock, corners[i].look.b, "no corner says paved or not");
            }
        }
        Assert.Greater(asked, 1000);
    }

    [Test]
    public void BetweenTheRocksCornersThePavingEndsOnTheStreetsOwnLine()
    {
        var street = HollowPlan.Way("the first street");
        int asked = 0, off = 0;
        foreach (var p in city.Value.rock)
            for (int t = 0; t < p.near.tris.Length; t += 3)
            {
                int a = p.near.tris[t], b = p.near.tris[t + 1], c = p.near.tris[t + 2];
                float[] edge = { p.near.edge[a], p.near.edge[b], p.near.edge[c] };
                var mid = (p.near.at[a] + p.near.at[b] + p.near.at[c]) / 3f + p.foot;
                if (mid.x < -104f || mid.x > -22f || Mathf.Abs(mid.y - 1.6f) > 0.3f || edge.Min() > 0f || edge.Max() < 0f) continue;
                float d = HollowPlan.Off(street.at, mid.x, mid.z, out _), within = edge.Average();
                if (d > street.wide * 0.5f + 1f) continue;
                asked++;
                if (Mathf.Abs(street.wide * 0.5f + 0.07f - d - within) > 0.1f) off++;
            }
        TestContext.Out?.WriteLine($"{off} of {asked} triangles across the edge are more than a hand off the street's line");
        Assert.Greater(asked, 100);
        Assert.Less(off, asked * 0.12f, "where a lane or a pad joins the street its edge is theirs");
    }

    [Test]
    public void TheLooseStonesLieHalfSunkBesideTheStreetAndNoFootKnowsThem()
    {
        var solid = HollowTown.solid = new HollowSolid();
        var s = new HollowShapes { salt = 9019 };
        HollowTown.Loosened(s);
        var stones = s.to;
        TestContext.Out?.WriteLine($"{stones.tris.Count / 3} triangles of loose stones");
        Assert.That(stones.tris.Count / 3, Is.InRange(3000, 40000));
        Assert.AreEqual(stones.tris.Count / 3, stones.fine.Count, "small things all: drawn near by only and never stood on");
        var ways = HollowTown.Loosens.Select(l => HollowPlan.Way(l.way)).ToArray();
        for (int i = 0; i < stones.at.Count; i += 5)
        {
            var p = stones.at[i];
            Assert.Greater(ways.Min(w => HollowPlan.Off(w.at, p.x, p.z, out _) - w.wide * 0.5f), -0.2f, $"in the way at {p}");
            Assert.That(p.y - solid.Ground(p.x, p.z, p.y + 0.5f), Is.InRange(-0.25f, 0.16f), $"over the ground at {p}");
        }
    }

    [Test]
    public void NoWayOfLookingOutButTheHoleTheGateAndTheWayIn()
    {
        var (at, tris) = (new System.Collections.Generic.List<Vector3>(), new System.Collections.Generic.List<int>());
        foreach (var p in city.Value.rock)
            foreach (var part in new[] { p.near, p.bed })
            {
                int first = at.Count;
                at.AddRange(part.at.Select(v => v + p.foot));
                tris.AddRange(part.tris.Select(t => t + first));
            }
        var tree = new RayTree(at.ToArray(), tris.ToArray());
        var stack = new int[RayTree.Deepest];
        var eyes = new[] { new Vector3(-105.4f, 31.62f, -57.4f), new Vector3(14.6f, 6f, 11.9f), new Vector3(-20f, 41.7f, 128.4f), new Vector3(86f, 36f, 60f), new Vector3(-38f, 12f, 2f) };
        var seen = new System.Collections.Generic.List<string>();
        foreach (var eye in eyes)
            for (int i = 0; i < 40000; i++)
            {
                float y = 1f - 2f * (i + 0.5f) / 40000f, r = Mathf.Sqrt(1f - y * y), a = i * 2.39996f;
                var way = new Vector3(Mathf.Cos(a) * r, y, Mathf.Sin(a) * r);
                if (tree.Free(eye, way, 500f, stack) && !Known(eye, way)) seen.Add($"{eye} toward {way}: past {eye + way * 60f} {eye + way * 120f}");
            }
        Assert.AreEqual(0, seen.Count, string.Join("\n", seen.Take(12)));
    }

    static bool Known(Vector3 eye, Vector3 way)
    {
        float up = (HollowSun.Mouth.y - eye.y) / Mathf.Max(way.y, 1e-3f);
        var hole = eye + way * up - HollowSun.Mouth;
        return way.y > 0f && new Vector2(hole.x, hole.z).magnitude < HollowSun.MouthRadius * 2f;
    }

    [Test]
    public void NoMeshIsSoLargeThatHandingItOverHoldsAFrame()
    {
        int rock = city.Value.rock.Max(p => Math.Max(p.near.at.Length, p.far.at.Length)), town = city.Value.cells.SelectMany(c => c.Near.Concat(c.Rooms)).Max(l => l.lot.shape.vertices.Count);
        TestContext.Out?.WriteLine($"the largest: {rock} corners of rock, {town} of town");
        Assert.Less(Math.Max(rock, town), CornersMost);
        Assert.Less(city.Value.cells.Max(c => c.town.near.Length), 9 + TownMade.GrainedMost, "looks of one sheen are laid together");
        Assert.LessOrEqual(city.Value.looks.Count, TownLot.MostLooks);
    }

    [Test]
    public void ABodyWalksItOnWhatItMeetsInTheGame()
    {
        var walked = new HollowWalked(city.Value);
        foreach (var (kind, (tried, wrong)) in walked.counted)
        {
            TestContext.Out?.WriteLine($"{kind}: {tried - wrong} of {tried}");
            if (kind == "somebody's place") Assert.GreaterOrEqual(tried - wrong, PlacesReached * tried, "upper rooms where the rock comes into the stair are not reached");
            else Assert.AreEqual(0, wrong, $"{kind}: {string.Join("; ", walked.faults.Where(f => f.StartsWith(kind)).Take(6))}");
        }
        Assert.AreEqual(city.Value.ladders.Count, walked.climbed);
    }

    [Test]
    public void TheChairIsCarriedToTheWallOnWhatABodyMeetsInTheGame()
    {
        var walked = new HollowWalked(city.Value);
        var faults = new System.Collections.Generic.List<string>();
        void Free(float x, float z, string what)
        {
            var p = new Vector3(x, walked.feet.Over(new Vector3(x, 0f, z), 0.5f, 5f)?.y ?? 3f, z);
            if (!walked.feet.Been(p, 0.3f, 0.7f)) faults.Add(FormattableString.Invariant($"{what} {x:0.0} {z:0.0}: {walked.feet.Stopped(p)}"));
        }
        var way = ChairNeighbour.Street;
        for (int k = 1; k < way.Length; k++)
            for (float u = 0f; u <= 1f; u += 0.05f) Free(Mathf.Lerp(way[k - 1].x, way[k].x, u), Mathf.Lerp(way[k - 1].y, way[k].y, u), "home");
        for (float x = -7f; x <= 23f; x += 0.5f)
            foreach (float z in new[] { 20.2f, 21f, 22.1f, 23.2f, 24.2f }) Free(x, z, "the line");
        Free(ChairKeeping.QuayX, ChairKeeping.QuayZ, "the quay");
        Free(HollowChair.SeatX, HollowChair.SeatZ, "the last seat");
        Assert.IsEmpty(faults, string.Join("\n", faults));
    }

    [Test]
    public void SomebodyIsAboutAtEveryHourAndTheLightHasItsCrowd()
    {
        var folk = city.Value.folk;
        Assert.That(folk.Select(h => h.Count), Has.All.GreaterThan(120));
        var spot = HollowSun.Spot(0f, HollowPlan.MarketHigh);
        int Round(PlaceHour h) => folk[(int)h].Count(p => (p.who.at - spot).magnitude < 14f);
        Assert.Greater(Round(PlaceHour.Noon), 40);
        Assert.Less(Round(PlaceHour.Dusk), 20);
        Assert.AreEqual(PlaceHour.Noon, HollowLaying.FolkAt(12.1f));
        Assert.AreEqual(PlaceHour.Dusk, HollowLaying.FolkAt(2f));
    }

    [Test]
    public void EverybodyWearsTheHollowsOwnClothesAndNobodyHoldsTheArmsUp()
    {
        var kept = city.Value;
        foreach (var hour in kept.folk)
        {
            var parts = HollowLaying.Parted(hour);
            Assert.AreEqual(hour.Count, parts.Sum(p => p.Count));
            Assert.IsTrue(parts[0].All(p => p.Walks) && parts.Skip(1).All(p => p.All(q => !q.Walks)));
            var made = parts.Select(p => new TownFolkMade(kept.wardrobe.place, p)).ToArray();
            var before = new TownFolkMade(new MadePlace("before", () => null, () => null) { dress = PersonDress.Tunic, body = (p, into, step) => PersonBody.Drawn(p, into, step, PersonDress.Tunic) }, hour);
            TestContext.Out?.WriteLine($"{hour.Count} people: {made.Sum(m => m.still.vertices.Count)} corners and {made.Sum(m => m.still.triangles.Count) / 3} triangles in {parts.Length - 1} parts, the largest {made.Max(m => m.still.vertices.Count)}, steps {made[0].walkers.SelectMany(w => w.steps).Distinct().Sum(s => s.vertices.Count)}; as they were {before.still.vertices.Count} and {before.still.triangles.Count / 3}, steps {before.walkers.SelectMany(w => w.steps).Distinct().Sum(s => s.vertices.Count)}");
            Assert.Less(made.Max(m => m.still.vertices.Count), PartMost);
            Assert.Less(made.Max(m => m.palette.Count), 4000);
        }
        foreach (string act in HollowWardrobe.Acts) Assert.IsTrue(PersonActs.Has(act), act);
        string[] raised = { "hopping", "cheering, standing", "hailing, standing" };
        Assert.IsFalse(HollowWardrobe.Acts.Any(raised.Contains));
        var sitter = kept.folk[0].First(p => !p.Walks && p.who.pose == PlacePose.Sit).who;
        var skins = new PersonSkins();
        kept.wardrobe.place.body(sitter, skins, float.NaN);
        var all = skins.all.Values.SelectMany(s => s.vertices).ToList();
        Assert.That(all.Max(v => v.y) - sitter.at.y, Is.InRange(0.5f, 1.1f), "a head over the seat");
        Assert.That(all.Min(v => v.y) - sitter.at.y, Is.InRange(-0.6f, -0.3f), "and feet under it");
        Assert.AreEqual(skins.all.Values.Sum(s => s.normals.Count), all.Count);
    }

    [Test]
    public void ABuildHasTheRockTheLakeAndTheBeamForAFileAsksForThem()
    {
        var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (!Directory.Exists(Path.Combine(d.FullName, "unity", "Assets", "Resources"))) d = d.Parent;
        string assets = Path.Combine(d.FullName, "unity", "Assets"), scripts = Path.Combine(assets, "Boat", "Scripts");
        foreach (var (kept, shader, word) in new[] { ("Hollow rock", "Land/Shaders/BrokenCliff.shader", "_ROCK_PAVED"), ("Hollow rock", "Land/Shaders/BrokenCliff.shader", "_ROCK_PAVED_DEEP"), ("Still water", "Dark/Shaders/StillWater.shader", ""), ("Dark beam", "Dark/Shaders/DarkBeam.shader", "") })
        {
            string file = File.ReadAllText(Path.Combine(assets, "Resources", kept + ".mat")), guid = File.ReadLines(Path.Combine(scripts, shader + ".meta")).First(l => l.StartsWith("guid: ")).Substring(6);
            Assert.IsTrue(file.Contains(guid), $"{kept} wears {shader}");
            int asked = file.IndexOf("m_ValidKeywords"), unknown = file.IndexOf("m_InvalidKeywords");
            Assert.IsTrue(file.Substring(asked, unknown - asked).Contains(word), $"{kept} asks for {word}");
        }
        foreach (string code in Directory.GetFiles(Path.Combine(scripts, "City", "Game", "Hollow"), "*.cs"))
            Assert.IsFalse(File.ReadAllText(code).Contains("Shader.Find("), $"{code} finds a shader by its name alone: a build may not have it");
    }

    [Test]
    public void ItStandsWhereTheNoonSunMakesItsLight()
    {
        float latitude = Warmth.Latitude(HollowLaying.Middle.z);
        foreach (float minutes in new[] { -17f, 0f, 9f })
        {
            var spot = HollowLaying.Beam.Spot(Sky.SunDirection(12f + minutes / 60f, latitude), HollowPlan.MarketHigh);
            Assert.Less((spot - HollowSun.Spot(minutes, HollowPlan.MarketHigh)).magnitude, 1.5f, $"{minutes} minutes from noon");
        }
        Assert.Greater(HollowLaying.Beam.Open(Sky.SunDirection(12f, latitude)), 0.9f);
        Assert.AreEqual(0f, HollowLaying.Beam.Open(Sky.SunDirection(9f, latitude)));
    }

    [Test]
    public void NoIslandOfTheFirstWorldsStandsInIt([Values(1, 2, 3, 4, 7)] int seed)
    {
        var near = new System.Collections.Generic.List<IslandPlan>();
        var at = new Vector2(HollowLaying.Middle.x, HollowLaying.Middle.z);
        new IslandWorld().NearInWorld(seed, at, 1500f, near);
        foreach (var p in near) Assert.Greater((p.centre - at).magnitude - p.half, HollowLaying.Reach, $"an island at {p.centre}");
    }

    [Test]
    public void ItsLampsAreLiddedByNight()
    {
        Assert.AreEqual(1f, HollowLaying.Burn(9f));
        Assert.AreEqual(HollowLaying.LidsDown, HollowLaying.Burn(2f), 1e-3f);
        Assert.AreEqual(HollowLaying.InTheLight, HollowLaying.Burn(12f), 1e-3f);
    }

    [Test]
    public void ABoxOfLightIsKeptAsItWasLaid()
    {
        var cells = Enumerable.Range(0, 2 * 3 * 4).Select(i => LaidCorner.Of(new LaidOne { first = new Vector3(0.1f * i, 0.2f, 0.05f), way = new Vector3(0.6f, 0.2f, -0.3f), firstGroup = i, sky = 0.02f * i })).ToArray();
        var box = new DarkBox(Vector3.zero, new Vector3(2f, 3f, 4f), 2, 3, 4, cells);
        var again = new DarkBox(box.low, box.size, box.across, box.up, box.deep, box.Cells());
        for (int i = 0; i < cells.Length; i++)
        {
            var (a, b) = (box.At(box.Middle(i)), again.At(again.Middle(i)));
            Assert.AreEqual(a.firstGroup, b.firstGroup);
            Assert.Less((a.first - b.first).magnitude + Mathf.Abs(a.sky - b.sky), 0.03f);
        }
    }

    [Test]
    public void TheLakeIsSeenOverItAndNotFromBehindAWall()
    {
        Vector3[] at = { new(20f, -5f, -200f), new(20f, 60f, -200f), new(20f, 60f, 200f), new(20f, -5f, 200f) };
        var tree = new RayTree(at, new[] { 0, 1, 2, 0, 2, 3 });
        var box = new DarkBox(new Vector3(0f, 0f, -20f), new Vector3(60f, 20f, 40f), 12, 4, 8, new LaidCorner[12 * 4 * 8]);
        var seen = LakeSeen.Of(box, tree, p => p.x < 0f && p.x > -60f, _ => false);
        Assert.IsTrue(seen.From(new Vector3(4f, 8f, 0f)));
        Assert.IsFalse(seen.From(new Vector3(50f, 8f, 0f)));
    }

    [Test]
    public void TheShaftIsLitByTheSunItWasJudgedUnder()
    {
        var text = System.IO.File.ReadAllText(System.IO.Path.Combine(TestContext.CurrentContext.TestDirectory, "../../../../../unity/Assets/Boat/Scripts/Sky/Editor/SkyPart.cs"));
        var said = System.Text.RegularExpressions.Regex.Match(text, @"sun\.intensity = ([0-9.]+)f");
        Assert.IsTrue(said.Success, "the scene's sun");
        Assert.AreEqual(3.4f, float.Parse(said.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture) * HollowLaying.SunWeighs, 0.05f, "the bench and the page lit the hall by a sun of 3.4");
    }
}
