using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using NUnit.Framework;
using UnityEngine;

// The city under the sea as the game keeps and lays it (-the-deep, brief 361): read again it is what was made; its corners are records in Unity's order; the page's own test of every way holds for the body's solid and for the collision shapes too: round the ring, in at every door, from every room to air by somebody's hand, never through a wall, and no hole in the shapes to fall through.
public class DeepStandsTests
{
    static DeepMade made;
    static DeepKept kept;
    static DeepOpened opened;
    static DeepTriangles met;
    static long bytes;

    const float BodyKept = 0.12f, ShapesApart = 0.2f;

    [OneTimeSetUp]
    public void Makes()
    {
        string file = Path.Combine(Path.GetTempPath(), $"deep-{Guid.NewGuid():N}.town");
        made = DeepTool.Make(_ => { });
        DeepKept.Write(made, file);
        bytes = new FileInfo(file).Length;
        kept = DeepKept.Read(file, () => 0.0);
        File.Delete(file);
    }

    static DeepTriangles Met => met ??= new DeepTriangles(Opened);

    static DeepOpened Opened => opened ??= new DeepOpened(DeepKeptAgain());

    static DeepKept DeepKeptAgain()
    {
        string file = Path.Combine(Path.GetTempPath(), $"deep-{Guid.NewGuid():N}.town");
        DeepKept.Write(made, file);
        var again = DeepKept.Read(file, () => 0.0);
        File.Delete(file);
        return again;
    }

    [Test, Order(0)]
    public void ItIsReadAgainTheSame()
    {
        Assert.That(DeepTool.Differs(made, kept), Is.Null);
        Assert.That(bytes, Is.LessThan(40_000_000));
        Assert.That(kept.souls.Length, Is.EqualTo(made.souls.Count));
    }

    [Test]
    public void ACornersRecordLiesAsUnityLaysIt()
    {
        static int At<T>(string field) => (int)Marshal.OffsetOf<T>(field);
        Assert.That(new[] { At<DeepCorner>("at"), At<DeepCorner>("way"), At<DeepCorner>("colour"), At<DeepCorner>("light"), At<DeepCorner>("what"), Marshal.SizeOf<DeepCorner>() }, Is.EqualTo(new[] { 0, 12, 16, 20, 24, 28 }));
        Assert.That(new[] { At<DeepRockCorner>("at"), At<DeepRockCorner>("colour"), At<DeepRockCorner>("way"), At<DeepRockCorner>("light"), At<DeepRockCorner>("what"), Marshal.SizeOf<DeepRockCorner>() }, Is.EqualTo(new[] { 0, 12, 16, 20, 24, 28 }));
        var c = DeepRockCorner.Of(new DeepCorner { way = DeepCorner.Way(new Vector3(0f, 1f, -1f)) });
        Assert.That((c.way.r / 255f * 2f - 1f, c.way.g / 255f * 2f - 1f, c.way.b / 255f * 2f - 1f), Is.EqualTo((0f, 1f, -1f)).Using<(float, float, float)>((a, b) => Mathf.Abs(a.Item1 - b.Item1) + Mathf.Abs(a.Item2 - b.Item2) + Mathf.Abs(a.Item3 - b.Item3) < 0.03f));
    }

    static void Went(List<string> wrong, string where, Vector3 was, Vector3 now)
    {
        if (kept.solid.Off(now) < DeepSwim.Wide - BodyKept) wrong.Add($"{where}: {kept.solid.Off(now):0.00} m off the solid at {now}");
        if ((now - was).magnitude > 1e-3f && Met.Crossed(was, now, out _)) wrong.Add($"{where}: through a shape at {now}");
        if (Met.Off(now, 0.4f) < ShapesApart - 0.1f) wrong.Add($"{where}: in a shape's way, {Met.Off(now, 0.4f):0.00} m, at {now}");
    }

    [Test]
    public void ASwimmerWhoDoesNothingIsCarriedRoundTheWholeRing()
    {
        var s = new DeepSwim(kept.solid, kept.solid.lines[0][0]);
        var seen = new HashSet<int>();
        var wrong = new List<string>();
        float back = 0f;
        for (int i = 0; i < 60 * 400 && back == 0f; i++)
        {
            var was = s.at;
            s.Step(1f / 60f, default);
            if (i % 6 == 0) Went(wrong, "carried", was, s.at);
            seen.Add(s.run.line);
            Assert.That(s.run.off, Is.LessThan(3.4f), $"put out of street {s.run.line} at {s.at}");
            if (seen.Count == 3 && s.run.line == 0) back = i / 60f;
        }
        Assert.That(back, Is.GreaterThan(60f));
        Assert.That(wrong, Is.Empty);
    }

    static DeepWish Toward(Vector3 way) => new() { ahead = 1f, yaw = Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg, pitch = Mathf.Asin(Mathf.Clamp(way.y, -1f, 1f)) * Mathf.Rad2Deg };

    static List<Vector3> Water(DeepSolid solid, Vector3 from, Vector3 to)
    {
        const float Step = 1f, Room = DeepSwim.Wide + 0.12f;
        Vector3 At((int x, int y, int z) c) => from + new Vector3(c.x, c.y, c.z) * Step;
        var came = new Dictionary<(int, int, int), (int, int, int)> { [(0, 0, 0)] = (0, 0, 0) };
        var next = new Queue<(int x, int y, int z)>();
        next.Enqueue((0, 0, 0));
        while (next.Count > 0)
        {
            var c = next.Dequeue();
            var at = At(c);
            if ((at - to).sqrMagnitude < 3f && solid.Clear(at, to, Room))
            {
                var way = new List<Vector3> { to };
                for (; c != (0, 0, 0); c = came[c]) way.Insert(0, At(c));
                return way;
            }
            for (int k = 0; k < 6; k++)
            {
                int s = k % 2 * 2 - 1;
                var n = (c.x + (k / 2 == 0 ? s : 0), c.y + (k / 2 == 1 ? s : 0), c.z + (k / 2 == 2 ? s : 0));
                var p = At(n);
                if (came.ContainsKey(n) || p.y > -1f || Mathf.Abs(p.x) > 110f || Mathf.Abs(p.z) > 70f || !solid.Clear(at, p, Room)) continue;
                came[n] = c;
                next.Enqueue(n);
            }
        }
        return null;
    }

    [Test]
    public void FromTheBellOneSwimsToEveryEyeAndBackAndNothingIsInTheWay()
    {
        var still = Still();
        var ride = new DeepSwum(Apart(kept.solid.bells, kept.solid.pace), Vector3.zero).ride;
        ride.FromTheTop();
        var bell = new Vector3(ride.at.x, DeepRide.Below - 1.5f, ride.at.z);
        var wrong = new List<string>();
        foreach (var e in DeepEyes.All)
        {
            var eye = kept.solid.AirAt(e.from, out var air) ? new Vector3(air.at.x, air.at.y - 1.6f, air.at.z) : e.from;
            var there = Water(still, bell, eye);
            if (there == null)
            {
                wrong.Add($"no open water from the bell to {e.name}");
                continue;
            }
            var way = there.Concat(Enumerable.Reverse(there)).Append(bell).ToList();
            var s = new DeepSwim(still, bell);
            int at = 0, i = 0;
            for (; at < way.Count && i < 30 * 900; i++)
            {
                var was = s.at;
                s.Step(1f / 30f, Toward((way[at] - s.at).normalized));
                if (i % 3 == 0) Went(wrong, e.name, was, s.at);
                if ((way[at] - s.at).magnitude < 0.45f) at++;
            }
            TestContext.Out?.WriteLine($"{e.name}: {there.Count} m there, {i / 30f:0} s there and back");
            if (at < way.Count) wrong.Add($"{e.name}: held at {s.at}, on the way to {way[at]}");
        }
        Assert.That(wrong.Take(12), Is.Empty);
    }

    [Test]
    public void EveryDoorLetsOneThroughAndNoShapeIsInTheWay()
    {
        var still = Still();
        var wrong = new List<string>();
        int doors = 0;
        foreach (var h in kept.solid.homes)
            for (int d = 0; d < h.doors.Length; d++)
            {
                var s = new DeepSwim(still, h.doors[d] + h.ways[d] * 0.75f);
                for (int i = 0; i < 300; i++)
                {
                    var was = s.at;
                    s.Step(1f / 60f, Toward(-h.ways[d]));
                    if (i % 6 == 0) Went(wrong, $"{h.kind}, door {d} at {h.doors[d]}", was, s.at);
                }
                doors++;
                float through = Vector3.Dot(h.doors[d] - s.at, h.ways[d]);
                if (through < 0.4f) wrong.Add($"{h.kind} at {h.at}, door {d}: {through:0.00} m through");
            }
        Assert.That(doors, Is.GreaterThan(40));
        Assert.That(wrong.Take(12), Is.Empty);
    }

    static DeepSolid Still() => Apart(new DeepAir[0], 0f);

    static DeepSolid Apart(DeepAir[] bells, float pace)
    {
        var s = kept.solid;
        return new DeepSolid { lo = s.lo, airLo = s.airLo, nx = s.nx, ny = s.ny, nz = s.nz, ax = s.ax, ay = s.ay, az = s.az, cell = s.cell, fine = s.fine, airCell = s.airCell, pace = pace, wide = s.wide, rock = s.rock, far = s.far, homes = s.homes, bells = bells, lines = s.lines, edge = s.edge };
    }

    static IEnumerable<Vector3> Places()
    {
        foreach (var h in kept.solid.homes)
        {
            for (int d = 0; d < h.doors.Length; d++) yield return h.doors[d] + h.ways[d];
            if (!h.away && h.kind != DeepKind.Bell) foreach (var r in h.rooms) yield return r;
        }
        foreach (var l in kept.solid.lines) for (int i = 0; i < l.Length; i += 4) yield return l[i];
    }

    [Test]
    public void WhoeverHasNoBreathLeftIsBroughtToAirThroughOpenWater()
    {
        var wrong = new System.Collections.Concurrent.ConcurrentBag<string>();
        var all = Places().ToArray();
        LowWork.For(0, all.Length, n =>
        {
            var r = new DeepRescue(kept.solid, all[n], 57f);
            float t = 0f;
            for (; !r.Done && t < 60f; t += 0.05f)
            {
                r.Step(0.05f);
                if (kept.solid.Off(r.eye) < -0.05f) wrong.Add($"through a wall from {all[n]} at {r.eye}");
            }
            if (t > 30f) wrong.Add($"{t:0} s by the wrist from {all[n]}");
            if (r.bell ? !kept.solid.AirAt(r.eye, out _) : r.eye.y < -0.6f) wrong.Add($"led to no air from {all[n]}: {r.eye}");
        });
        Assert.That(all.Length, Is.GreaterThan(150));
        Assert.That(wrong.Take(12), Is.Empty);
    }

    [Test]
    public void NoHoleInTheShapesToFallThrough()
    {
        var wrong = new System.Collections.Concurrent.ConcurrentBag<string>();
        var all = Places().ToArray();
        int looked = 0;
        LowWork.For(0, all.Length, n =>
        {
            for (int k = 0; k < 40; k++)
            {
                float up = 1f - 2f * (k + 0.5f) / 40f, flat = Mathf.Sqrt(1f - up * up), a = k * 2.39996f;
                var way = new Vector3(flat * Mathf.Cos(a), up, flat * Mathf.Sin(a));
                float gone = 0f;
                while (gone < 24f && kept.solid.Off(all[n] + way * gone) > 0.02f) gone += Mathf.Max(0.04f, kept.solid.Off(all[n] + way * gone) * 0.7f);
                if (gone >= 24f || kept.solid.Off(all[n] + way * (gone + 0.12f)) > -0.05f) continue;
                System.Threading.Interlocked.Increment(ref looked);
                if (!Met.Crossed(all[n], all[n] + way * (gone + 0.8f), out _)) wrong.Add($"from {all[n]} toward {way}: solid at {gone:0.0} m and no shape");
            }
        });
        Assert.That(looked, Is.GreaterThan(2000));
        Assert.That(wrong.Count / (float)looked, Is.LessThan(0.002f), string.Join("\n", wrong.Take(12)));
    }

    [Test]
    public void NobodySwimsOffTheEdgeOfWhatThereIs()
    {
        foreach (float yaw in new[] { 0f, 92f, 178f, -92f })
            foreach (float pitch in new[] { 0f, -69f })
            {
                var s = new DeepSwim(kept.solid, new Vector3(30f, -20f, 40f));
                for (int i = 0; i < 30 * 120; i++) s.Step(1f / 30f, new DeepWish { ahead = 1f, yaw = yaw, pitch = pitch, hurry = true });
                Assert.That(s.at.x > -125f && s.at.x < 119f && s.at.y > -72f && s.at.z < 72f, Is.True, $"{s.at}");
            }
    }

    [Test]
    public void InTheGameOneIsNeverDrownedAndTheBellsHoldOne()
    {
        var corner = new Vector3(-4200f, 0f, 5200f);
        var body = new DeepSwum(Apart(kept.solid.bells, kept.solid.pace), corner);
        var eye = new DeepTurned(corner).World(kept.solid.lines[1][20]);
        bool led = false;
        float least = 1f;
        for (int i = 0; i < 20 * 260 && !(led && body.Rescue == null); i++)
        {
            var now = body.Goes(eye, new SwumWish { ahead = 0.4f, yaw = 20f }, 0.05f);
            eye = now.eye;
            led |= now.led;
            least = Mathf.Min(least, now.breath);
        }
        Assert.That(led && body.Rescue == null && least == 0f, Is.True);
        for (int i = 0; i < 20 * 8; i++) eye = body.Goes(eye, new SwumWish { up = 0.3f }, 0.05f).eye;
        Assert.That(body.breath.left, Is.EqualTo(1f));
    }

    static float ToTheSun(Vector3 p, Vector3 way)
    {
        float t = 0f;
        while (t < DeepSunReach.Whole && (p + way * t).y < 0f)
        {
            float d = kept.solid.Off(p + way * t);
            if (d < 0.05f) return d;
            t += Mathf.Max(d * 0.8f, 0.1f);
        }
        return 1f;
    }

    [Test]
    public void TheSunsReachSaysWhatALineTowardTheSunSays([Values(0.27f, 0.7f)] float leans)
    {
        var way = DeepSunReach.Bent(new Vector3(0.2f, 0f, 1f).normalized * Mathf.Sin(leans) + Vector3.up * Mathf.Cos(leans));
        var reach = new DeepSunReach().Works(kept.solid, way);
        int asked = 0, wrong = 0, lit = 0;
        for (int i = 0; i < 6000; i++)
        {
            var p = new Vector3(-100f + 200f * (i * 0.754877f % 1f), -10f - 45f * (i * 0.569840f % 1f), -60f + 90f * (i * 0.362437f % 1f));
            if (kept.solid.Off(p) < 0.8f) continue;
            asked++;
            bool sees = ToTheSun(p, way) > 0.5f;
            float said = reach.Lit(p);
            if (sees) lit++;
            if (Mathf.Abs(said - (sees ? 1f : 0f)) > 0.8f) wrong++;
        }
        Assert.That(asked, Is.GreaterThan(1500));
        Assert.That(lit, Is.InRange(asked / 10, asked * 19 / 20));
        Assert.That(wrong / (float)asked, Is.LessThan(0.03f));
        Assert.That(reach.Holds(way), Is.True);
        Assert.That(reach.Holds(DeepSunReach.Bent(new Vector3(0f, 0.5f, 0.8f).normalized)), Is.False);
    }

    [Test]
    public void WhoeverSitsInTheBellRidesDownAndIsHeavedUpAgainByOnePullOnItsCord()
    {
        var corner = new Vector3(-4200f, 0f, 5200f);
        var body = new DeepSwum(Apart(kept.solid.bells, kept.solid.pace), corner);
        var lies = new DeepTurned(corner);
        body.ride.FromTheTop();
        var eye = lies.World(body.ride.at + new Vector3(0f, 0.72f, 0f));
        float least = 1f, stray = 0f, off = 9f, down = 0f;
        Swum Goes(float up)
        {
            var now = body.Goes(eye, new SwumWish { up = up }, 1f / 30f);
            eye = now.eye;
            least = Mathf.Min(least, now.breath);
            var own = lies.Own(eye) - body.ride.at;
            stray = Mathf.Max(stray, new Vector2(own.x, own.z).magnitude);
            foreach (float a in new[] { 0f, 1.57f, 3.14f, 4.71f }) off = Mathf.Min(off, RockOff(body.ride.at + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * DeepRide.Wide));
            return now;
        }
        for (; down < 60f && (body.ride.goes != 0 || down < 1f); down += 1f / 30f) Assert.That(Goes(0f).dry, Is.True, $"after {down:0.0} s");
        Assert.That(down, Is.InRange(20f, 32f));
        Assert.That(body.ride.at.y, Is.EqualTo(DeepRide.Below).Within(0.05f));
        for (int i = 0; i < 60; i++) Goes(1f);
        for (int i = 0; i < 10; i++) Goes(0f);
        Assert.That(body.ride.pulled, Is.EqualTo(0));
        for (int i = 0; i < 90; i++) Goes(1f);
        Assert.That((body.ride.pulled, body.ride.goes), Is.EqualTo((1, -1)));
        for (int i = 0; i < 30 * 40; i++) Assert.That(Goes(0f).dry, Is.True);
        Assert.That(body.ride.at.y, Is.EqualTo(DeepRide.Above).Within(0.05f));
        Assert.That(least, Is.EqualTo(1f));
        Assert.That(stray, Is.LessThan(1f));
        Assert.That(off, Is.GreaterThan(1f));
    }

    static float RockOff(Vector3 p) => kept.solid.Off(p);
}
