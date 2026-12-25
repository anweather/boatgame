// A building is made to be entered (C59, the user: "let's do that now before we get too far on chalk buildings"): every kind of the bone city is entered or says why not; every room is reached from a door by its threshold, its floor clear of every drawn thing from a hand over the floor to a 1.9 m figure's head and a body's width in from its walls, every threshold clear to its lintel; each of those with every door leaf (C62) open, and shut and unlocked (the room clear, the threshold clear but for its leaf, which a hand swings open clear of all drawn); every walled room's shell holds a walker in, out only by a threshold, with walls Thick through and never under a room or threshold; and the rooms' floors are drawn only near; a walled room's walls and roof are drawn in their indoor look from inside (C61), and no sky shows from the screen-house's or the inn's room between its walls and its roof.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class KitRoomTests
{
    static readonly int[] Seeds = { 1, 2, 3, 5, 8, 13, 21, 34 };
    const float RoomLeast = 0.599f;

    public static IEnumerable<KitRecipe> Every(KitCity city, string only = null)
    {
        foreach (var t in city.types)
        {
            if (only != null && t.name != only) continue;
            if (KitBlueprints.Has(t.name))
            {
                for (int b = 0; b < KitBlueprints.Count; b++)
                    foreach (int seed in Seeds)
                    {
                        var p = KitBlueprints.PlotFor(t.name, b, t.frontage, t.depth);
                        yield return KitBlueprints.Make(city.id, t.name, p.x, p.y, seed, b);
                    }
                continue;
            }
            foreach (int seed in Seeds) yield return KitBuildings.Make(city, t, seed, KitBuildings.Variants(seed, 1)[0]);
        }
    }

    public enum Leaves { Hung, Open, ShutUnlocked }

    public static KitRecipe Drawn(KitRecipe r, Leaves leaves)
    {
        if (leaves == Leaves.Hung) return r;
        var c = r.Restyled(x => x);
        foreach (var l in c.Leaves.Where(l => !l.store)) c.near.AddRange(leaves == Leaves.Open ? l.Open : l.Shut);
        return c;
    }

    static string Named(KitRecipe r) => $"{r.type} ({r.variant}, seed {r.seed}, {r.frontage:0.0} x {r.depth:0.0})";

    [Test]
    public void EveryBoneKindIsEnteredOrSaysWhyNot()
    {
        foreach (var r in Every(BoneKit.City))
            Assert.That(r.Entered != !string.IsNullOrEmpty(r.shut), Is.True, $"{Named(r)}: entered {r.Entered}, shut \"{r.shut}\"");
    }

    [Test]
    public void EveryRoomIsReachedFromADoorByItsThreshold()
    {
        foreach (var r in Every(BoneKit.City))
        {
            if (!r.Entered) continue;
            Assert.That(r.thresholds.Count, Is.GreaterThan(0), $"{Named(r)}: no threshold");
            foreach (var room in r.rooms) Assert.That(KitShell.Reached(r, room), Is.True, $"{Named(r)}: a room at {room.Middle} no threshold reaches");
            foreach (var t in r.thresholds)
            {
                Assert.That(t.hi.x - t.lo.x, Is.GreaterThanOrEqualTo(0.45f), $"{Named(r)}: a threshold {t.hi.x - t.lo.x:0.00} m wide");
                Assert.That(t.hi.y - t.lo.y, Is.GreaterThanOrEqualTo(KitRecipe.HeadRoom - 0.01f), $"{Named(r)}: a threshold {t.hi.y - t.lo.y:0.00} m high");
            }
        }
    }

    public static bool InSolid(KitSolid s, Vector3 p)
    {
        var local = new Quaternion(-s.turn.x, -s.turn.y, -s.turn.z, s.turn.w) * (p - s.at);
        float hx = s.size.x * 0.5f, hy = s.size.y * 0.5f, hz = s.size.z * 0.5f;
        if (Mathf.Abs(local.y) > hy) return false;
        bool round = s.shape == SolidShape.Round || s.shape == SolidShape.Cone || s.shape == SolidShape.Dome || s.shape == SolidShape.RoundThatch;
        if (!round) return Mathf.Abs(local.x) <= hx && Mathf.Abs(local.z) <= hz;
        float u = local.x / Mathf.Max(hx, 1e-4f), v = local.z / Mathf.Max(hz, 1e-4f);
        return u * u + v * v <= 1f;
    }

    public static string FirstInTheWay(KitRecipe r, Vector3 lo, Vector3 hi, float step = 0.1f)
    {
        var solids = r.near.Concat(r.within).Where(s =>
        {
            s.Bounds(out var a, out var b);
            return b.y > lo.y && a.y < hi.y && b.x > lo.x && a.x < hi.x && b.z > lo.z && a.z < hi.z;
        }).ToList();
        for (float y = lo.y; y <= hi.y + 1e-4f; y += step)
            for (float x = lo.x; x <= hi.x + 1e-4f; x += step)
                for (float z = lo.z; z <= hi.z + 1e-4f; z += step)
                {
                    var p = new Vector3(x, y, z);
                    foreach (var s in solids)
                        if (InSolid(s, p)) return $"{s.look} (part {(s.part >= 0 && s.part < r.parts.Count ? r.parts[s.part].ToString() : "?")}) at {p.x:0.00}, {p.y:0.00}, {p.z:0.00}";
                }
        return null;
    }

    [Test]
    public void EveryRoomIsClearToAFiguresHeadAndABodyInFromItsWalls([Values] Leaves leaves)
    {
        foreach (var r in Every(BoneKit.City).Select(x => Drawn(x, leaves)))
            foreach (var room in r.rooms)
            {
                Assert.That(room.hi.x - room.lo.x, Is.GreaterThanOrEqualTo(RoomLeast), $"{Named(r)}: a room {room.hi.x - room.lo.x:0.00} m across its feet");
                Assert.That(room.hi.z - room.lo.z, Is.GreaterThanOrEqualTo(RoomLeast), $"{Named(r)}: a room {room.hi.z - room.lo.z:0.00} m deep at its feet");
                float b = KitRecipe.Body;
                var hit = FirstInTheWay(r, new Vector3(room.lo.x - b, room.lo.y + 0.1f, room.lo.z - b), new Vector3(room.hi.x + b, room.lo.y + KitRecipe.HeadRoom, room.hi.z + b));
                Assert.That(hit, Is.Null, $"{Named(r)}: in its room: {hit}");
            }
    }

    [Test]
    public void EveryThresholdIsClearToItsLintel([Values] Leaves leaves)
    {
        foreach (var r in Every(BoneKit.City))
        {
            var drawn = Drawn(r, leaves == Leaves.ShutUnlocked ? Leaves.Hung : leaves);
            foreach (var t in r.thresholds)
            {
                var hit = FirstInTheWay(drawn, new Vector3(t.lo.x, t.lo.y + 0.1f, t.lo.z), new Vector3(t.hi.x, t.hi.y - 0.02f, t.hi.z), 0.05f);
                Assert.That(hit, Is.Null, $"{Named(r)}: in its doorway: {hit}");
            }
            if (leaves != Leaves.ShutUnlocked) continue;
            foreach (var l in r.Leaves.Where(l => !l.store))
                Assert.That(l.ClearTo(r), Is.GreaterThanOrEqualTo(l.opens), $"{Named(r)}: its leaf shut cannot be swung open");
        }
    }

    [Test]
    public void AWalledRoomsShellHoldsAWalkerInAndLetsOutOnlyByItsThresholds()
    {
        foreach (var r in Every(BoneKit.City))
        {
            if (!r.Walled) continue;
            var shell = KitShell.Of(r);
            var walls = shell.Where(s => !s.floor).ToList();
            Assert.That(walls.Count, Is.GreaterThan(0), Named(r));
            foreach (var w in walls)
            {
                foreach (var q in r.rooms.Concat(r.thresholds))
                    Assert.That(w.hi.x <= q.lo.x + 0.01f || w.lo.x >= q.hi.x - 0.01f || w.hi.z <= q.lo.z + 0.01f || w.lo.z >= q.hi.z - 0.01f, Is.True, $"{Named(r)}: a wall over a room or threshold");
                Assert.That(w.hi.y - r.rooms[0].lo.y, Is.LessThan(2.9f), $"{Named(r)}: a wall a walker's look down would start in");
            }
            float c = 0.1f;
            float x0 = walls.Min(w => w.lo.x) - 0.5f, z0 = walls.Min(w => w.lo.z) - 0.5f, x1 = walls.Max(w => w.hi.x) + 0.5f, z1 = walls.Max(w => w.hi.z) + 0.5f;
            int nx = Mathf.CeilToInt((x1 - x0) / c), nz = Mathf.CeilToInt((z1 - z0) / c);
            bool Wall(float x, float z) => walls.Any(w => x > w.lo.x && x < w.hi.x && z > w.lo.z && z < w.hi.z);
            bool Door(float x, float z) => r.thresholds.Any(t => t.Holds(x, z));
            var seen = new bool[nx, nz];
            var todo = new Queue<(int, int)>();
            foreach (var room in r.rooms.Where(q => q.walled))
            {
                int i = Mathf.FloorToInt((room.Middle.x - x0) / c), j = Mathf.FloorToInt((room.Middle.z - z0) / c);
                if (!seen[i, j]) { seen[i, j] = true; todo.Enqueue((i, j)); }
            }
            while (todo.Count > 0)
            {
                var (i, j) = todo.Dequeue();
                float x = x0 + (i + 0.5f) * c, z = z0 + (j + 0.5f) * c;
                Assert.That(i > 0 && j > 0 && i < nx - 1 && j < nz - 1, Is.True, $"{Named(r)}: a walker in its room reaches outside its shell but by a threshold at {x:0.00}, {z:0.00}");
                foreach (var (di, dj) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
                {
                    int a = i + di, b = j + dj;
                    if (seen[a, b]) continue;
                    float ax = x0 + (a + 0.5f) * c, az = z0 + (b + 0.5f) * c;
                    if (Wall(ax, az) || Door(ax, az)) continue;
                    seen[a, b] = true;
                    todo.Enqueue((a, b));
                }
            }
        }
    }

    [Test]
    public void ARoomsFloorIsDrawnNearButNotInTheFarShape()
    {
        var r = KitBlueprints.Make(BoneKit.City.id, "rib house", 5f, 9f, 13, BoneCityHouses.LowEndOn);
        Assert.That(r.within.Count, Is.GreaterThan(0));
        var near = new KitMesh();
        near.Add(r, Vector3.zero, Quaternion.identity);
        var far = new KitMesh { plainBones = true, leavesWithin = true };
        far.Add(r, Vector3.zero, Quaternion.identity);
        Assert.That(near.solids - far.solids, Is.EqualTo(r.within.Count + r.Leaves.Sum(l => l.Open.Count())));
    }

    [Test]
    public void AWalledRoomsWallsAndRoofAreDrawnInTheirIndoorLookAndTheirOuterFacesAreNot()
    {
        var r = KitBuildings.Make(BoneKit.City, BoneKit.City.types.First(t => t.name == "oil seller"), 13, KitBuildings.Variants(13, 1)[0]);
        var near = new KitMesh();
        near.Add(r, Vector3.zero, Quaternion.identity);
        var inner = near.skins.Where(k => k.look.EndsWith(KitMesh.Indoors) && k.look != "bone.shingle" + KitMesh.Indoors).Sum(k => k.Triangles);
        var outer = near.skins.Where(k => !k.look.EndsWith(KitMesh.Indoors)).Sum(k => k.Triangles);
        TestContext.Out?.WriteLine($"oil seller: {inner} triangles indoors, {outer} out of doors");
        Assert.That(inner, Is.GreaterThan(near.Triangles / 10));
        Assert.That(outer, Is.GreaterThan(near.Triangles / 3));
        var far = new KitMesh { plainBones = true, leavesWithin = true };
        far.Add(r, Vector3.zero, Quaternion.identity);
        Assert.That(far.skins.Any(k => k.look.EndsWith(KitMesh.Indoors)), Is.False);
        var room = r.rooms.First(x => x.walled);
        var middle = (room.lo + room.hi) * 0.5f;
        Assert.That(KitMesh.Indoor(room, new Vector3(room.lo.x - 0.5f, 1.5f, middle.z), Vector3.right), Is.True, "a wall's inner face");
        Assert.That(KitMesh.Indoor(room, new Vector3(room.lo.x - 0.7f, 1.5f, middle.z), Vector3.left), Is.False, "a wall's outer face");
        Assert.That(KitMesh.Indoor(room, new Vector3(middle.x, 3f, middle.z), Vector3.down), Is.True, "the roof's underside");
        Assert.That(KitMesh.Indoor(room, new Vector3(middle.x, 3.2f, middle.z), Vector3.up), Is.False, "the roof's top");
    }

    [TestCase("baleen screen-house")]
    [TestCase("inn")]
    [TestCase("rib house")]
    [TestCase("baleen maker")]
    public void NoSkyShowsFromAWalledRoomBetweenItsWallsAndItsRoof(string type)
    {
        foreach (var r in Every(BoneKit.City, type))
            foreach (var room in r.rooms.Where(x => x.walled))
            {
                var eye = new Vector3((room.lo.x + room.hi.x) * 0.5f, room.lo.y + 1.6f, (room.lo.z + room.hi.z) * 0.5f);
                var open = new List<string>();
                for (int up = 15; up <= 80; up += 13)
                    for (int round = 0; round < 360; round += 10)
                    {
                        float e = up * Mathf.Deg2Rad, a = round * Mathf.Deg2Rad;
                        var way = new Vector3(Mathf.Cos(e) * Mathf.Cos(a), Mathf.Sin(e), Mathf.Cos(e) * Mathf.Sin(a));
                        if (Escapes(r, eye, way)) open.Add($"{up} up, {round} round");
                    }
                Assert.That(open, Is.Empty, $"{Named(r)}: sky seen from its room's middle at {string.Join("; ", open.Take(6))}");
            }
    }

    static bool Escapes(KitRecipe r, Vector3 eye, Vector3 way, float step = 0.025f)
    {
        float far = Mathf.Max(r.frontage, r.depth) + 2f;
        var end = eye + way * far;
        var lo = Vector3.Min(eye, end);
        var hi = Vector3.Max(eye, end);
        var solids = r.near.Where(s =>
        {
            s.Bounds(out var a, out var b);
            return b.x > lo.x && a.x < hi.x && b.y > lo.y && a.y < hi.y && b.z > lo.z && a.z < hi.z;
        }).ToList();
        for (float t = 0.3f; t < far; t += step)
        {
            var p = eye + way * t;
            if (p.x < -0.5f || p.x > r.frontage + 0.5f || p.z < -0.5f || p.z > r.depth + 0.5f) return true;
            foreach (var s in solids)
                if (InSolid(s, p)) return false;
        }
        return true;
    }
}
