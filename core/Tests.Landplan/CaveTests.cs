// A cave as a plan (#211): home's cave by the pool under the falls and twenty seeds of its numbers on the same hill, each walked in and out by a body, under 2 m of rock, meshed closed but for its door and within its cost; a hill too low refused, a hollow one gone into deeper; and the walker itself, held to a pit, a ramp and a step.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class CaveTests
{
    const int Seeds = 20;

    static readonly Lazy<IslandPlan> Island = new(() => IslandPlan.MakeGrownHome(1));
    static readonly Lazy<HomeCave> Home = new(() => HomeCave.Of(Island.Value));
    static readonly Lazy<HomeCave[]> Caves = new(() => Enumerable.Range(1, Seeds).Select(seed => HomeCave.Of(Island.Value, CaveNumbers.Home, seed)).ToArray());

    static Vector2 Flat(Vector3 p) => new(p.x, p.z);

    static Dictionary<(int, int), int> Edges(List<int> tris)
    {
        var uses = new Dictionary<(int, int), int>();
        for (int t = 0; t < tris.Count; t += 3)
            for (int e = 0; e < 3; e++)
            {
                int a = tris[t + e], b = tris[t + (e + 1) % 3];
                var key = (Math.Min(a, b), Math.Max(a, b));
                uses[key] = uses.TryGetValue(key, out int n) ? n + 1 : 1;
            }
        return uses;
    }

    static int Loops(List<(int a, int b)> open)
    {
        var beside = new Dictionary<int, List<int>>();
        foreach (var (a, b) in open)
        {
            (beside.TryGetValue(a, out var la) ? la : beside[a] = new List<int>()).Add(b);
            (beside.TryGetValue(b, out var lb) ? lb : beside[b] = new List<int>()).Add(a);
        }
        Assert.IsTrue(beside.Values.All(list => list.Count == 2), "the open edge crosses itself");
        var seen = new HashSet<int>();
        int loops = 0;
        foreach (int from in beside.Keys)
        {
            if (!seen.Add(from)) continue;
            loops++;
            var next = new Stack<int>();
            next.Push(from);
            while (next.Count > 0)
                foreach (int to in beside[next.Pop()])
                    if (seen.Add(to)) next.Push(to);
        }
        return loops;
    }

    [Test, Category("Smoke")]
    public void TheDoorIsBesideThePoolDryAndTheSizeAsked()
    {
        var cave = Home.Value;
        var plan = cave.plan;
        var from = Flat(cave.door.at) - Flat(cave.pool);
        Console.WriteLine($"the door is {from.magnitude:0.0} m from the pool's middle, {cave.door.at.y - cave.pool.y:0.00} m over its water");
        Assert.Less(from.magnitude, 14f);
        Assert.Greater(cave.door.at.y, cave.pool.y + 0.3f);
        Assert.AreEqual(3f, plan.numbers.doorWide);
        Assert.AreEqual(2.5f, plan.numbers.doorHigh);
        foreach (float side in new[] { -1.5f, 0f, 1.5f })
        {
            var foot = cave.door.World(new Vector2(side, 0f));
            Assert.Greater((foot - Flat(cave.pool)).magnitude, FallsShape.GrownPool);
            Assert.Greater(GrownHome.Nearest(Island.Value.Grown.falls, foot + Island.Value.centre, out _), GrownHome.StreamHalf + 1f);
        }
        float wide = 0f, high = 0f;
        for (float x = -3f; x <= 3f; x += 0.05f)
        {
            var at = cave.door.World(new Vector2(x, 0.2f));
            if (plan.field.Distance(new Vector3(at.x, cave.door.at.y + 1f, at.y)) > 0f) wide += 0.05f;
        }
        var middle = cave.door.World(new Vector2(0f, 0.2f));
        for (float y = -1f; y <= 4f; y += 0.05f)
            if (plan.field.Distance(new Vector3(middle.x, cave.door.at.y + y, middle.y)) > 0f) high += 0.05f;
        Console.WriteLine($"as cut it is {wide:0.00} m wide and {high:0.00} m high");
        Assert.AreEqual(3f, wide, 0.5f);
        Assert.AreEqual(2.5f, high, 0.4f);
    }

    [Test]
    public void ThePoolIsWhereTheFallsWaterLies()
    {
        var island = Island.Value;
        var water = FallsShape.OfGrown(island, island.Height);
        var pool = FallsShape.GrownPoolAt(island.Grown, out float level);
        Assert.AreEqual(water.poolLevel, level, 1e-3f);
        Assert.Less((new Vector2(water.strikes.x, water.strikes.z) + island.centre - pool).magnitude, 0.01f);
    }

    [Test]
    public void TheStreamsBankIsWalkedUpToTheDoor()
    {
        var cave = Home.Value;
        var g = Island.Value.Grown;
        var bank = g.falls.at[g.fallsLip + 14] - Island.Value.centre;
        var front = cave.door.World(new Vector2(0f, -1f));
        const float grade = 1f;
        (int, int) Cell(Vector2 v) => (Mathf.RoundToInt(v.x), Mathf.RoundToInt(v.y));
        var seen = new HashSet<(int, int)> { Cell(bank) };
        var next = new Queue<(int, int)>(seen);
        while (next.Count > 0)
        {
            var (x, z) = next.Dequeue();
            float here = cave.Drawn(new Vector2(x, z));
            for (int i = -1; i <= 1; i++)
                for (int j = -1; j <= 1; j++)
                {
                    var to = new Vector2(x + i, z + j);
                    if ((to - bank).magnitude > 90f || cave.Drawn(to) - here > grade * new Vector2(i, j).magnitude) continue;
                    if (seen.Add((x + i, z + j))) next.Enqueue((x + i, z + j));
                }
        }
        Console.WriteLine($"from the stream's bank {(bank - front).magnitude:0} m off and {cave.Drawn(front) - cave.Drawn(bank):0} m below, at no grade over {grade} (the sailor climbs 1.5)");
        Assert.IsTrue(seen.Contains(Cell(front)));
        float step = Mathf.Abs(cave.door.at.y - cave.Drawn(cave.door.World(new Vector2(0f, -0.25f))));
        Assert.Less(step, 0.45f, "the doorstep is a scramble at the most");
    }

    [Test]
    public void ABodyWalksIntoEveryChamberAndOutOfEveryPlaceItReaches()
    {
        System.Threading.Tasks.Parallel.ForEach(Caves.Value.Prepend(Home.Value), cave =>
        {
            Assert.IsNotNull(cave);
            var walk = new CaveWalk(cave.plan);
            foreach (var room in cave.plan.chambers) Assert.IsTrue(walk.Reaches(room.middle, 0.5f), $"seed {cave.plan.seed}: a chamber at {room.middle} is not reached");
            Assert.IsEmpty(walk.trapped, $"seed {cave.plan.seed}: no way back from");
            Assert.Greater(walk.reached.Count, 800);
        });
    }

    [Test]
    public void TwoMetresOfRockLieOverEveryHollowButTheDoors()
    {
        float least = float.MaxValue;
        foreach (var cave in Caves.Value.Prepend(Home.Value))
        {
            var field = cave.plan.field;
            var ground = new Dictionary<(int, int), float>();
            for (float x = Mathf.Floor(field.low.x); x <= field.high.x; x += 0.5f)
                for (float z = Mathf.Floor(field.low.z); z <= field.high.z; z += 0.5f)
                {
                    var xz = new Vector2(x, z);
                    if (cave.door.Local(xz).y < 0f || cave.plan.FromDoor(xz) <= 3f) continue;
                    float top = float.MinValue;
                    for (float y = field.low.y; y <= field.high.y; y += 0.5f)
                        if (field.Distance(new Vector3(x, y, z)) > 0f) top = y;
                    if (top == float.MinValue) continue;
                    float over = cave.Ground(xz) - top;
                    least = Mathf.Min(least, over);
                    Assert.GreaterOrEqual(over, 2f, $"seed {cave.plan.seed}: {over:0.00} m of rock at {xz}");
                }
        }
        Console.WriteLine($"the least rock over a hollow, on a half-metre grid, home's and {Seeds} seeds: {least:0.00} m");
    }

    [Test]
    public void TheMeshIsClosedButForOneLoopAtTheDoor()
    {
        foreach (var cave in Caves.Value.Prepend(Home.Value))
            foreach (float cell in new[] { 0.5f, 1f })
            {
                var mesh = CaveMesh.Of(cave.plan, cell);
                var uses = Edges(mesh.tris);
                var open = uses.Where(e => e.Value == 1).Select(e => e.Key).ToList();
                Assert.IsFalse(uses.Values.Any(n => n > 2), $"seed {cave.plan.seed}, {cell} m: an edge of more than two triangles");
                Assert.AreEqual(1, Loops(open), $"seed {cave.plan.seed}, {cell} m");
                foreach (var (a, b) in open) Assert.Less(Mathf.Abs(cave.door.Local(Flat(mesh.verts[a])).y), cell + 0.01f, "the open edge is at the door");
                Assert.Less(mesh.Triangles, 10000);
            }
    }

    [Test]
    public void TheMeshFacesTheHollowAndIsPaintedByWhereItLies()
    {
        var cave = Home.Value;
        var mesh = CaveMesh.Of(cave.plan, 0.5f);
        int wrong = 0;
        for (int t = 0; t < mesh.tris.Count; t += 3)
        {
            Vector3 a = mesh.verts[mesh.tris[t]], b = mesh.verts[mesh.tris[t + 1]], c = mesh.verts[mesh.tris[t + 2]];
            var facing = Vector3.Cross(b - a, c - a);
            if (facing.sqrMagnitude < 1e-8f) continue;
            var middle = (a + b + c) / 3f;
            if (cave.plan.field.Distance(middle + facing.normalized * 0.1f) < cave.plan.field.Distance(middle - facing.normalized * 0.1f)) wrong++;
        }
        var parts = mesh.paint.GroupBy(p => (CliffPart)Mathf.FloorToInt(p.a * 4f)).ToDictionary(g => g.Key, g => g.Count());
        Console.WriteLine($"{mesh.Triangles} triangles, {wrong} turned wrong; {string.Join(", ", parts.Select(p => $"{p.Value} {p.Key}"))}; samples {mesh.samples}");
        Assert.Less(wrong, mesh.Triangles / 50);
        foreach (var part in new[] { CliffPart.Face, CliffPart.Floor, CliffPart.Block }) Assert.IsTrue(parts.ContainsKey(part), $"no {part}");
        for (int v = 0; v < mesh.verts.Count; v++)
        {
            if (mesh.inward[v] < 12f) continue;
            Assert.Less(mesh.paint[v].b, 0.01f, "nothing green grows in the dark");
            Assert.Less(mesh.paint[v].r, 0.05f, "no daylight past the first bend");
        }
        Assert.Greater(mesh.paint.Max(p => p.b), 0.4f, "green by the door");
        Assert.Greater(mesh.paint.Max(p => p.r), 0.6f, "daylight by the door");
    }

    static double CpuMs() => Process.GetCurrentProcess().TotalProcessorTime.TotalMilliseconds;

    [Test]
    public void ItIsPlannedAndMeshedWithinItsCost()
    {
        double best = double.MaxValue;
        for (int k = 0; k < 6; k++)
        {
            double before = CpuMs();
            CaveMesh.Of(HomeCave.Of(Island.Value).plan, 0.5f);
            best = Math.Min(best, CpuMs() - before);
        }
        Console.WriteLine($"planned and meshed at 0.5 m in {best:0} ms of the processor, the best of six");
        Assert.Less(best, 200d);
    }

    [Test]
    public void TheFieldIsNeverMoreThanTheTrueDistance()
    {
        var field = Home.Value.plan.field;
        var random = new System.Random(211);
        float Next() => (float)random.NextDouble();
        for (int k = 0; k < 60000; k++)
        {
            var p = new Vector3(Mathf.Lerp(field.low.x, field.high.x, Next()), Mathf.Lerp(field.low.y, field.high.y, Next()), Mathf.Lerp(field.low.z, field.high.z, Next()));
            float d = field.Distance(p);
            var way = new Vector3(Next() - 0.5f, Next() - 0.5f, Next() - 0.5f).normalized;
            Assert.AreEqual(d > 0f, field.Distance(p + way * (Mathf.Abs(d) * 0.99f)) > 0f, $"at {p} the field says {d:0.00} m");
        }
    }

    [Test]
    public void TheThingsAreInTheInnermostChamberOutOfTheDoorsSight()
    {
        foreach (var cave in Caves.Value.Prepend(Home.Value))
        {
            var plan = cave.plan;
            var hands = plan.things.Where(t => t.kind is CaveThingKind.LeftHand or CaveThingKind.RightHand).ToList();
            Assert.AreEqual(CavePlan.Hands, hands.Count);
            Assert.AreEqual(1, plan.things.Count(t => t.kind == CaveThingKind.Hearth));
            var pots = plan.things.Where(t => t.kind > CaveThingKind.Hearth).ToList();
            Assert.AreEqual(4, pots.Count);
            var room = plan.Innermost;
            foreach (var hand in hands)
            {
                Assert.Less(Mathf.Abs(hand.facing.y), 0.6f, $"seed {plan.seed}: a hand on a wall");
                Assert.AreEqual(1.45f, hand.at.y - room.middle.y, 0.75f);
                Assert.Greater(plan.field.Distance(hand.at + hand.facing * 0.3f), 0f);
            }
            foreach (var pot in pots)
            {
                Assert.AreEqual(CavePlan.ShelfHigh, pot.at.y - room.middle.y, 0.15f, $"seed {plan.seed}: a pot on the shelf");
                for (float up = 0.05f; up < 0.45f; up += 0.05f) Assert.Greater(plan.field.Distance(pot.at + Vector3.up * up), 0f, $"seed {plan.seed}: room over a pot");
            }
            foreach (var thing in plan.things)
            {
                Assert.Less((Flat(thing.at) - Flat(room.middle)).magnitude, room.length * 0.5f + 1f);
                foreach (float side in new[] { -1f, 0f, 1f })
                {
                    var door = cave.door.World(new Vector2(side, 0f));
                    var eye = new Vector3(door.x, cave.door.at.y + 1.5f, door.y);
                    var to = thing.at + thing.facing * 0.2f;
                    bool hidden = false;
                    for (float s = 0f; s < 1f && !hidden; s += 0.005f) hidden = plan.field.Distance(Vector3.Lerp(eye, to, s)) < 0f;
                    Assert.IsTrue(hidden, $"seed {plan.seed}: the {thing.kind} is seen from the door");
                }
            }
        }
    }

    [Test]
    public void ItsNumbersAreTheSiteKindsOwnAndAThirdRoomFits()
    {
        var kind = SiteTypes.Find("cave");
        Assert.GreaterOrEqual(CaveNumbers.Home.rooms, kind.rooms.x);
        Assert.LessOrEqual(CaveNumbers.Home.rooms, kind.rooms.y);
        for (int seed = 1; seed <= 5; seed++)
        {
            var cave = HomeCave.Of(Island.Value, new CaveNumbers { rooms = kind.rooms.y }, seed);
            Assert.IsNotNull(cave, $"seed {seed} refused");
            Assert.AreEqual(3, cave.plan.chambers.Count);
            var walk = new CaveWalk(cave.plan);
            foreach (var room in cave.plan.chambers) Assert.IsTrue(walk.Reaches(room.middle, 0.5f), $"seed {seed}");
            Assert.IsEmpty(walk.trapped);
        }
        foreach (var cave in Caves.Value.Prepend(Home.Value))
        {
            var size = cave.plan.field.high - cave.plan.field.low;
            Assert.Less(new Vector2(size.x, size.z).magnitude * 0.5f, kind.radius, "inside the kind's radius");
        }
    }

    [Test]
    public void EveryWorldsHomeHasTheSameCave()
    {
        var other = HomeCave.Of(IslandPlan.MakeGrownHome(13));
        Assert.Less((other.door.at - Home.Value.door.at).magnitude, 0.01f);
        Assert.Less((other.plan.Innermost.middle - Home.Value.plan.Innermost.middle).magnitude, 0.01f);
    }

    static readonly CaveDoor Plain = new(Vector3.zero, new Vector2(0f, 1f));

    [Test]
    public void AHillTooLowIsRefusedAndNeverCutOff()
    {
        Assert.IsNull(CavePlan.Lay(CaveNumbers.Home, 1, Plain, xz => 0f));
        Assert.IsNull(CavePlan.Lay(CaveNumbers.Home, 1, Plain, xz => Mathf.Min(5f, xz.y * 3f)));
        Assert.IsNotNull(CavePlan.Lay(CaveNumbers.Home, 1, Plain, xz => Mathf.Min(12f, xz.y * 3f)));
    }

    [Test]
    public void ADellOverTheChamberSendsItDeeper()
    {
        float Hill(Vector2 xz) => Mathf.Min(12f, xz.y * 3f);
        var first = CavePlan.Lay(CaveNumbers.Home, 1, Plain, Hill);
        Assert.AreEqual(0f, first.deeper);
        float Dell(Vector2 xz) => xz.y > 4f && xz.y < 9.5f && Mathf.Abs(xz.x) > 1.7f ? 4f : Hill(xz);
        var moved = CavePlan.Lay(CaveNumbers.Home, 1, Plain, Dell);
        Assert.IsNotNull(moved);
        Console.WriteLine($"past the dell: {moved.deeper} m deeper, at try {moved.tries}, {moved.leastOver:0.00} m of rock");
        Assert.Greater(moved.deeper, 0f);
        Assert.GreaterOrEqual(moved.leastOver, CavePlan.RockOver);
    }

    static CaveWalk Corridor(Func<float, float> floor)
    {
        float Field(Vector3 p) => Mathf.Min(Mathf.Min(p.y - floor(p.z), 6f - p.y), Mathf.Min(1.2f - Mathf.Abs(p.x), Mathf.Min(p.z + 1f, 12f - p.z))) * 0.3f;
        return new CaveWalk(Field, new Vector3(-2f, -4f, -2f), new Vector3(2f, 7f, 13f), Vector2.zero, _ => true);
    }

    [Test]
    public void TheWalkerKnowsAPitARampAndAStep()
    {
        var far = new Vector3(0f, 0f, 11f);
        var level = Corridor(_ => 0f);
        Assert.IsTrue(level.Reaches(far, 0.5f));
        Assert.IsEmpty(level.trapped);
        var pit = Corridor(z => z > 5f && z < 7f ? -1f : 0f);
        Assert.IsNotEmpty(pit.trapped, "a pit a metre deep is not climbed out of");
        Assert.IsFalse(pit.Reaches(far, 0.5f));
        Assert.IsTrue(Corridor(z => z > 5f ? 0.3f : 0f).Reaches(far + Vector3.up * 0.3f, 0.5f), "a step of 0.3 m");
        Assert.IsFalse(Corridor(z => z > 5f ? 0.45f : 0f).Reaches(far + Vector3.up * 0.45f, 0.5f), "a step of 0.45 m");
        Assert.IsTrue(Corridor(z => Mathf.Clamp(z - 4f, 0f, 5f) * 0.4f).Reaches(far + Vector3.up * 2f, 0.5f), "a slope of 0.4");
        Assert.IsFalse(Corridor(z => Mathf.Clamp(z - 4f, 0f, 3f) * 0.7f).Reaches(far + Vector3.up * 2.1f, 0.5f), "a slope of 0.7");
    }
}
