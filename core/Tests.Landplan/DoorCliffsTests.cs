using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The Evening Door's ring in broken rock as the game holds it (#1660): its file as chunks that stream one piece of work a frame, light enough for one; the ground left out only where rock stands over it and tucked under the rock beside; the arch open to a hull; the way up walked on the feet's own skin; loose stones that grow in; plants moved to ledges; and what is drawn where, in counts.
public sealed class DoorCliffsTests
{
    const float Half = EveningDoorPlace.Half;

    static readonly Lazy<DoorRock> rock = new(() => DoorRock.Read(Folder()));
    static readonly Lazy<(DoorCliffs cliffs, float[] heights, float[] was, int n, float step)> laid = new(Lay);

    static string Folder()
    {
        for (var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory); d != null; d = d.Parent)
        {
            var at = Path.Combine(d.FullName, "unity", "Assets", "StreamingAssets", EveningDoorHanded.FolderName);
            if (Directory.Exists(at)) return at;
        }
        throw new DirectoryNotFoundException(EveningDoorHanded.FolderName);
    }

    static (DoorCliffs, float[], float[], int, float) Lay()
    {
        var isle = EveningDoorHanded.Read(Folder(), rock.Value);
        int n = new IslandPlan { half = Half }.GridPoints(out float step);
        var heights = new float[n * n];
        for (int k = 0; k < heights.Length; k++) heights[k] = isle.Height(new Vector2(k % n * step - Half, k / n * step - Half));
        var was = (float[])heights.Clone();
        var door = new DoorCliffs(rock.Value, heights, n, step, Half);
        return (door, heights, was, n, step);
    }

    static readonly (string name, Vector3 at)[] Eyes =
    {
        ("2.4 km off", new(-2390f, 6f, 66f)), ("a kilometre off", new(-1350f, 6f, 60f)), ("330 m off", new(-690f, 6f, -60f)), ("the arch's foot", new(-440f, 3.2f, -44f)), ("under the arch", new(-330f, 6f, -10f)), ("in the bay", new(-30f, 5f, 90f)), ("the village's fire", new(300f, 10f, -12f)), ("the way up", new(-287f, 120f, -141f)),
    };

    [Test]
    public void WhatIsDrawnFromEachEyeAndNoChunkIsTooMuchForAFrame()
    {
        var door = laid.Value.cliffs;
        var pieces = new Dictionary<CliffKey, CliffPiece>();
        int most = 0;
        foreach (var (name, eye) in Eyes)
        {
            var s = new CliffStream(door.Chunks);
            foreach (var key in door.Chunks.At(0)) s.Standing(key);
            Assert.That(CliffHeadland.Settle(s, eye, 20000), Is.GreaterThanOrEqualTo(0));
            var shown = s.Holding.Where(s.Shown).ToList();
            foreach (var p in shown.Where(k => !pieces.ContainsKey(k)).AsParallel().Select(k => (k, door.Piece(k, out _))).ToList()) pieces[p.k] = p.Item2;
            var by = Enumerable.Range(0, CliffKey.Levels).Select(l => shown.Where(k => k.level == l).Sum(k => pieces[k].rock.curtain / 3)).ToArray();
            int curtains = shown.Sum(k => pieces[k].Triangles - pieces[k].rock.curtain / 3), draws = shown.Count(k => !pieces[k].Empty);
            var seen = Enumerable.Range(0, door.Stones.Kinds).Select(_ => new List<Matrix4x4>()).ToArray();
            int stones = door.Stones.Seen(eye, Vector3.zero, seen);
            TestContext.Out.WriteLine($"{name}: {by.Sum()} faces ({string.Join(", ", by)} from coarse to fine), {curtains} of curtain, {draws} chunks drawn; {stones} loose stones in {seen.Count(l => l.Count > 0)} draws, {seen.Select((l, k) => l.Count * door.Stones.FacesOf(k)).Sum()} faces");
            most = Mathf.Max(most, shown.Max(k => pieces[k].Bytes));
            Assert.That(by.Sum(), Is.LessThan(320000), name);
            Assert.That(draws, Is.LessThan(600), name);
        }
        TestContext.Out.WriteLine($"the most a chunk {most / 1024} KB");
        Assert.That(most, Is.LessThan(320 * 1024));
        Assert.That(pieces.Values.All(p => p.rock.corners.Length < CliffPacked.MostCorners));
    }

    [Test]
    public void ItIsOffUnlessAskedFor()
    {
        Assert.That(DoorRockSwitch.On(null), Is.False);
        Assert.That(DoorRockSwitch.On(new[] { "-broken-cliffs" }), Is.False);
        Assert.That(DoorRockSwitch.On(new[] { "-evening-door-rock" }));
    }

    [Test]
    public void TheSkinIsClosedOverEverySquareOfGroundLeftOut()
    {
        var (door, _, _, n, step) = laid.Value;
        int left = 0, bare = 0;
        for (int j = 0; j < n - 1; j++)
            for (int i = 0; i < n - 1; i++)
            {
                if (!door.Hole(i, j)) continue;
                left++;
                float x = (i + 0.5f) * step - Half, z = (j + 0.5f) * step - Half;
                for (int c = 0; c < 4; c++)
                {
                    float u = x + (c % 2 - 0.5f) * 0.53f * step, v = z + (c / 2 - 0.5f) * 0.47f * step;
                    if (door.FlapLeftOut(i, j) ? !door.RockAt(u, v) : !door.Rocky(u, v)) bare++;
                }
            }
        TestContext.Out.WriteLine($"{left} squares of {step} m left out, {bare} places of {4 * left} in them with no rock's top");
        Assert.That(left, Is.GreaterThan(3000));
        Assert.That(bare, Is.LessThan(left / 100));
    }

    [Test]
    public void TheGroundThatMayShowBetweenTheRockIsKnown()
    {
        var (door, heights, _, n, step) = laid.Value;
        int among = 0, bare = 0, plain = 0;
        for (int j = 1; j < n - 1; j++)
            for (int i = 1; i < n - 1; i++)
            {
                int k = j * n + i;
                if (door.AmongRock(k)) among++;
                else plain++;
                if (!door.Hole(i, j) || door.FlapLeftOut(i, j)) continue;
                foreach (int o in new[] { k, k + 1, k + n, k + n + 1 }) if (!door.AmongRock(o)) bare++;
            }
        TestContext.Out.WriteLine($"{among} corners of the ground lie among the rock, {plain} do not");
        Assert.That(bare, Is.Zero, "a corner of a square left out lies under the rock");
        Assert.That(plain, Is.GreaterThan(n * n / 3));
        Assert.That(among, Is.LessThan(n * n / 2));
    }

    [Test]
    public void TheGroundBesideTheRockGoesUnderIt()
    {
        var (door, heights, was, n, step) = laid.Value;
        int kept = 0, tucked = 0, out_ = 0, asked = 0;
        var over = new List<float>();
        for (int k = 0; k < heights.Length; k++)
            if (heights[k] == was[k]) kept++;
            else tucked++;
        for (int j = 0; j < n - 1; j++)
            for (int i = 0; i < n - 1; i++)
            {
                if (door.Hole(i, j)) continue;
                int k = j * n + i;
                if (heights[k] == was[k] && heights[k + 1] == was[k + 1] && heights[k + n] == was[k + n] && heights[k + n + 1] == was[k + n + 1]) continue;
                for (int c = 0; c < 4; c++)
                {
                    float x = (i + 0.3f + 0.4f * (c & 1)) * step - Half, z = (j + 0.3f + 0.4f * (c >> 1)) * step - Half;
                    if (!door.Rocky(x, z)) continue;
                    asked++;
                    float by = door.Drawn(x, z) - door.TopAt(x, z, 1000f);
                    over.Add(by);
                    if (by > 1f) out_++;
                }
            }
        TestContext.Out.WriteLine($"{tucked} corners of ground tucked under the rock, {kept} as they were; of {asked} places at its edge {out_} show ground over a metre above the rock");
        Assert.That(asked, Is.GreaterThan(1000));
        Assert.That(out_, Is.LessThan(asked / 20));
    }

    [Test]
    public void AHullUnderTheArchHasTheSeaUnderItAndAWalkerOnTopHasTheRock()
    {
        var door = laid.Value.cliffs;
        int open = 0, asked = 0;
        for (float x = -400f; x <= -262f; x += 6f)
        {
            asked++;
            if (door.StandsAt(x, EveningDoorIsle.SeawayNorth) < -4f && door.TopAt(x, EveningDoorIsle.SeawayNorth, 1f) < -4f) open++;
        }
        Assert.That(open, Is.EqualTo(asked), "the way in is sea all along");
        Assert.That(door.TopAt(EveningDoorIsle.High.x, EveningDoorIsle.High.y), Is.GreaterThan(100f));
        Assert.That(door.StandsAt(EveningDoorIsle.VillageFire.x, EveningDoorIsle.VillageFire.y), Is.EqualTo(door.Drawn(EveningDoorIsle.VillageFire.x, EveningDoorIsle.VillageFire.y)));
    }

    [Test]
    public void TheWayUpIsWalkedOnTheFeetsOwnSkin()
    {
        var (door, _, _, _, _) = laid.Value;
        var solids = door.Standing().Select(s => s.solid).ToList();
        var way = EveningDoorIsle.WayUp;
        var isle = EveningDoorHanded.Read(Folder(), rock.Value);
        float before = float.NaN, steepest = 0f, worst = 0f;
        int steps = 0, under = 0, over = 0;
        for (int k = 1; k < way.Length; k++)
            for (float t = 0f; t < (way[k] - way[k - 1]).magnitude; t += 1f)
            {
                var p = way[k - 1] + (way[k] - way[k - 1]).normalized * t;
                float ground = rock.Value.Ground(p, out float laid, out _) ? laid : isle.Height(p), top = float.MinValue, roof = float.MaxValue;
                foreach (var s in solids)
                {
                    if (p.x < s.lo.x || p.x > s.hi.x || p.y < s.lo.z || p.y > s.hi.z) continue;
                    Column(s, p, ground + 2f, ref top, ref roof);
                }
                float stands = door.InHole(p.x, p.y) ? top : Mathf.Max(top, door.Drawn(p.x, p.y));
                steps++;
                if (stands < ground - 3f) under++;
                if (roof < stands + CliffFeet.Head) over++;
                worst = Mathf.Max(worst, Mathf.Abs(stands - ground));
                if (!float.IsNaN(before)) steepest = Mathf.Max(steepest, Mathf.Abs(stands - before));
                before = stands;
            }
        TestContext.Out.WriteLine($"the way up, {steps} m: at most {worst:0.00} m off its ground, a step of {steepest:0.00} m at most in a metre, {under} places with nothing to stand on, {over} with stone over a walker's head");
        Assert.That(under, Is.Zero);
        Assert.That(over, Is.Zero);
        Assert.That(steepest, Is.LessThan(1.2f));
    }

    static void Column(CliffSolid s, Vector2 p, float from, ref float top, ref float roof)
    {
        for (int t = 0; t < s.tris.Length; t += 3)
        {
            Vector3 a = s.at[s.tris[t]], b = s.at[s.tris[t + 1]], c = s.at[s.tris[t + 2]];
            float ux = b.x - a.x, uz = b.z - a.z, vx = c.x - a.x, vz = c.z - a.z, det = uz * vx - ux * vz;
            if (Mathf.Abs(det) < 1e-7f) continue;
            float px = p.x - a.x, pz = p.y - a.z, u = (pz * vx - px * vz) / det, v = (uz * px - ux * pz) / det;
            if (u < 0f || v < 0f || u + v > 1f) continue;
            float y = a.y + (b.y - a.y) * u + (c.y - a.y) * v;
            if (det > 0f && y <= from) top = Mathf.Max(top, y);
            if (det < 0f && y > from - 1.9f) roof = Mathf.Min(roof, y);
        }
    }

    [Test]
    public void TheStepsOfTheFlowsAreGreenRightRound()
    {
        var plants = LedgePlants.On(rock.Value);
        var flows = plants.GroupBy(p => LavaFlows.At(new Vector3(p.at.x, p.at.y, p.at.z - RockColumns.North), 0f).flow).ToDictionary(g => g.Key, g => g.Count());
        var quarters = plants.GroupBy(p => (p.at.x > 0f, p.at.z > 0f)).ToDictionary(g => g.Key, g => g.Count());
        TestContext.Out.WriteLine($"{plants.Count} plants; by flow {string.Join(", ", flows.OrderBy(f => f.Key).Select(f => $"{f.Key}: {f.Value}"))}; by quarter {string.Join(", ", quarters.Select(q => q.Value))}");
        Assert.That(plants.Count, Is.InRange(600, LedgePlants.Most));
        Assert.That(flows.Count(f => f.Value >= 20), Is.GreaterThanOrEqualTo(6));
        foreach (var p in plants) Assert.That(p.at.y, Is.GreaterThan(9f - 2f * LedgePlants.Sunk), $"{p.at}");
        Assert.That(LedgePlants.On(rock.Value).Select(p => p.at), Is.EqualTo(plants.Select(p => p.at)));
    }

    [Test]
    public void AStoneGrowsInAndNoneComesAtOnce()
    {
        var stones = laid.Value.cliffs.Stones;
        var into = Enumerable.Range(0, stones.Kinds).Select(_ => new List<Matrix4x4>()).ToArray();
        float most = 0f;
        foreach (var s in rock.Value.stones.Where((_, k) => k % 40 == 0))
            for (float away = DoorRock.StonesShown * s.size * 1.05f; away > DoorRock.StonesShown * s.size * 0.7f; away -= LooseStones.MovedBy)
            {
                float wide = 2f * stones.Round(s) / (away * 0.00107f);
                most = Mathf.Max(most, wide * (LooseStones.Grown(away - LooseStones.MovedBy, s.size) - LooseStones.Grown(away, s.size)));
            }
        var met = stones.Met();
        TestContext.Out.WriteLine($"{rock.Value.stones.Length} stones, {met.Count} big and low enough to be met; as an eye moves {LooseStones.MovedBy} m one grows by at most {most:0.0} dots of a 1080 screen");
        Assert.That(most, Is.LessThan(4f));
        Assert.That(met.Count, Is.InRange(50, 6600));
    }

    [Test]
    public void PlantsWhoseGroundTheRockTookStandOnLedgesNoTwoOnOne()
    {
        var (door, _, _, _, _) = Lay();
        var stood = new HashSet<Vector3>();
        int moved = 0, dropped = 0, stayed = 0;
        for (int k = 0; k < 4000; k++)
        {
            var p = new Vector2((Seeded.Unit(k, 1, 88) - 0.5f) * 2f * 520f, (Seeded.Unit(k, 2, 88) - 0.5f) * 2f * 520f);
            var at = new Vector3(p.x, door.Drawn(p.x, p.y), p.y);
            var from = at;
            if (!door.Seated(ref at)) dropped++;
            else if (at == from) stayed++;
            else
            {
                moved++;
                Assert.That(stood.Add(at), $"two plants at {at}");
                Assert.That(Mathf.Abs(door.TopAt(at.x, at.z, at.y + 0.3f) - at.y), Is.LessThan(0.7f), $"a plant at {at} is off its ledge");
            }
        }
        TestContext.Out.WriteLine($"{stayed} plants stayed, {moved} moved to ledges, {dropped} left out");
        Assert.That(moved, Is.GreaterThan(200));
    }
}
