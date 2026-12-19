// The ship's parts hold their rules (B268, D21, D18): no part stands where a walker must stand or pass (each place of the plan, each doorway, each stair's way up); every floor of the plan is covered by boards with no gap over 2 cm; a rail or wall at least 0.9 m high along every open edge with a drop over 0.5 m but at a stair's or a rope ladder's head and the hatch; the hull's sheer sweeps up toward the bow and the stern; every kind of part the look asks for is there, each in a kit look with a size; and the parts' count and triangles within the budget.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class ShipPartsTests
{
    const float Walker = 0.45f, Low = 0.1f, Head = 1.8f, Gap = 0.02f, Drop = 0.5f, RailHigh = 0.9f, Near = 0.35f;

    static IEnumerable<Vector3> Samples(BuiltParts.Part p)
    {
        int nx = Mathf.Max(1, Mathf.CeilToInt(p.size.x / 0.08f)), ny = Mathf.Max(1, Mathf.CeilToInt(p.size.y / 0.08f)), nz = Mathf.Max(1, Mathf.CeilToInt(p.size.z / 0.08f));
        for (int i = 0; i <= nx; i++)
            for (int j = 0; j <= ny; j++)
                for (int k = 0; k <= nz; k++)
                {
                    if (i != 0 && i != nx && j != 0 && j != ny && k != 0 && k != nz) continue;
                    yield return p.at + p.Right * (p.size.x * (i / (float)nx - 0.5f)) + p.Up * (p.size.y * (j / (float)ny - 0.5f)) + p.Forward * (p.size.z * (k / (float)nz - 0.5f));
                }
    }

    static bool Mine(BuiltParts.Part p, string place) => place.StartsWith(p.owner) || (p.owner == "the hatch down" && place.StartsWith("the hatch down"));

    [Test]
    public void NoPartStandsInAWalkwayOrADoorway()
    {
        var bad = new List<string>();
        var parts = ShipParts.All.Where(p => p.kind != BuiltParts.Kind.Board && p.kind != BuiltParts.Kind.Waterway && p.kind != BuiltParts.Kind.Collar && p.kind != BuiltParts.Kind.Beam).ToList();
        foreach (var room in ShipPlan.Rooms)
            foreach (var (name, at) in room.places)
                foreach (var p in parts)
                {
                    if (Mine(p, name)) continue;
                    if ((p.at - at).magnitude > p.size.magnitude + 3f) continue;
                    foreach (var s in Samples(p))
                        if (s.y > at.y + Low && s.y < at.y + Head && new Vector2(s.x - at.x, s.z - at.z).magnitude < Walker)
                        {
                            bad.Add($"{p.kind} of {p.owner} at {p.at} in {room.name}'s place {name} at {at}");
                            break;
                        }
                }
        foreach (var d in ShipPlan.Doors)
            foreach (var p in parts)
            {
                if (p.owner == d.name && p.kind == BuiltParts.Kind.DoorFrame) continue;
                if ((p.at - new Vector3(d.x, d.one.floor, d.z)).magnitude > p.size.magnitude + 3f) continue;
                foreach (var s in Samples(p))
                    if (Mathf.Abs(s.x - d.x) < d.width * 0.5f - 0.01f && s.y > d.one.floor + Low && s.y < d.one.floor + d.high - 0.01f && Mathf.Abs(s.z - d.z) < 0.5f)
                    {
                        bad.Add($"{p.kind} of {p.owner} at {p.at} in {d.name}");
                        break;
                    }
            }
        foreach (var st in ShipPlan.Stairs)
        {
            var side = new Vector3(st.Way.z, 0f, -st.Way.x);
            foreach (var p in parts)
            {
                if (p.owner == st.name) continue;
                if ((p.at - (st.foot + st.head) * 0.5f).magnitude > p.size.magnitude + st.Run + 3f) continue;
                foreach (var s in Samples(p))
                {
                    var rel = s - st.foot;
                    float along = Vector3.Dot(ShipPlan.Flat(rel), st.Way), across = Vector3.Dot(rel, side);
                    if (along < 0f || along > st.Run || Mathf.Abs(across) > st.width * 0.5f - 0.05f) continue;
                    float tread = st.foot.y + st.Rise * Mathf.Min(st.risers, Mathf.Floor(along / st.Going) + 1f);
                    if (s.y > tread + 0.05f && s.y < tread + Head)
                    {
                        bad.Add($"{p.kind} of {p.owner} at {p.at} in the way up {st.name}");
                        break;
                    }
                }
            }
        }
        foreach (var b in bad.Take(20)) TestContext.Out?.WriteLine(b);
        Assert.That(bad, Is.Empty);
    }

    static List<Vector2> Hull(IEnumerable<Vector2> points)
    {
        var p = points.Distinct().OrderBy(v => v.x).ThenBy(v => v.y).ToList();
        if (p.Count < 3) return p;
        float Cross(Vector2 o, Vector2 a, Vector2 b) => (a.x - o.x) * (b.y - o.y) - (a.y - o.y) * (b.x - o.x);
        var h = new List<Vector2>();
        foreach (var v in p) { while (h.Count >= 2 && Cross(h[h.Count - 2], h[h.Count - 1], v) <= 0f) h.RemoveAt(h.Count - 1); h.Add(v); }
        int lower = h.Count + 1;
        for (int i = p.Count - 2; i >= 0; i--) { var v = p[i]; while (h.Count >= lower && Cross(h[h.Count - 2], h[h.Count - 1], v) <= 0f) h.RemoveAt(h.Count - 1); h.Add(v); }
        h.RemoveAt(h.Count - 1);
        return h;
    }

    static bool Cut(List<Vector2> poly, bool alongZ, float c, out float from, out float to)
    {
        from = float.MaxValue;
        to = float.MinValue;
        for (int i = 0; i < poly.Count; i++)
        {
            var a = poly[i];
            var b = poly[(i + 1) % poly.Count];
            float ca = alongZ ? a.x : a.y, cb = alongZ ? b.x : b.y, oa = alongZ ? a.y : a.x, ob = alongZ ? b.y : b.x;
            if ((ca - c) * (cb - c) > 0f) continue;
            if (Mathf.Abs(cb - ca) < 1e-6f) { from = Mathf.Min(from, Mathf.Min(oa, ob)); to = Mathf.Max(to, Mathf.Max(oa, ob)); continue; }
            float o = oa + (ob - oa) * (c - ca) / (cb - ca);
            from = Mathf.Min(from, o);
            to = Mathf.Max(to, o);
        }
        return to >= from;
    }

    static float Uncovered(List<(float from, float to)> cover, float from, float to, out float at)
    {
        cover.Sort((p, q) => p.from.CompareTo(q.from));
        float reach = from, worst = 0f;
        at = from;
        foreach (var (f, t) in cover)
        {
            if (f > reach && Mathf.Min(f, to) - reach > worst) { worst = Mathf.Min(f, to) - reach; at = reach; }
            reach = Mathf.Max(reach, t);
            if (reach >= to) break;
        }
        if (to - reach > worst) { worst = to - reach; at = reach; }
        return Mathf.Max(0f, worst);
    }

    [Test]
    public void EveryFloorIsCoveredByBoardsWithNoGapOverTwoCentimetres()
    {
        foreach (var room in ShipPlan.Rooms)
            Assert.That(ShipParts.Floors.Any(f => Mathf.Abs(f.y - room.floor) < 1e-3f && f.aft <= room.aft + ShipPlan.Wall + 1e-3f && f.fore >= room.fore - 1e-3f), $"a floor for {room.name}");
        Assert.That(ShipParts.Floors.Any(f => f.Round && Mathf.Abs(f.y - ShipPlan.NestFloor) < 1e-3f), "a floor for the crow's nest");
        var bad = new List<string>();
        foreach (var f in ShipParts.Floors)
        {
            var deck = ShipParts.All.Where(p => (p.kind == BuiltParts.Kind.Board || p.kind == BuiltParts.Kind.Waterway || p.kind == BuiltParts.Kind.Collar)
                && Mathf.Abs(p.at.y + p.size.y * 0.5f - f.y) < 0.03f && p.at.z > f.aft - 1f && p.at.z < f.fore + 1f)
                .Select(p => Hull(p.Corners().Select(c => new Vector2(c.x, c.z)))).ToList();
            int lines = 0;
            for (float z = f.aft + 0.005f; z < f.fore - 0.004f; z += 0.05f)
            {
                float half = f.HalfAt(z);
                if (half < 0.05f) continue;
                var spans = new List<(float, float)> { (-half, half) };
                foreach (var h in f.holes)
                    if (z > h.zMin && z < h.zMax)
                    {
                        var next = new List<(float, float)>();
                        foreach (var (a, b) in spans)
                        {
                            if (h.xMin > a) next.Add((a, Mathf.Min(b, h.xMin)));
                            if (h.xMax < b) next.Add((Mathf.Max(a, h.xMax), b));
                        }
                        spans = next;
                    }
                var cover = new List<(float, float)>();
                foreach (var poly in deck) if (Cut(poly, false, z, out float a, out float b)) cover.Add((a, b));
                foreach (var (a, b) in spans)
                {
                    lines++;
                    float g = Uncovered(cover, a, b, out float at);
                    if (g > Gap) bad.Add($"{f.name}: a gap of {g * 100f:0.0} cm across at z {z:0.00}, from x {at:0.00}");
                }
            }
            for (float x = -3.55f; x <= 3.6f; x += 0.1f)
            {
                var inside = new List<(float, float)>();
                float runFrom = float.NaN;
                for (float z = f.aft + 0.005f; z <= f.fore - 0.004f; z += 0.005f)
                {
                    bool on = f.Holds(x, z) && f.HalfAt(z) - Mathf.Abs(x) > 0.01f;
                    if (on && float.IsNaN(runFrom)) runFrom = z;
                    if (!on && !float.IsNaN(runFrom)) { inside.Add((runFrom, z - 0.005f)); runFrom = float.NaN; }
                }
                if (!float.IsNaN(runFrom)) inside.Add((runFrom, f.fore - 0.004f));
                if (inside.Count == 0) continue;
                var cover = new List<(float, float)>();
                foreach (var poly in deck) if (Cut(poly, true, x, out float a, out float b)) cover.Add((a, b));
                foreach (var (a, b) in inside)
                {
                    lines++;
                    float g = Uncovered(cover, a, b, out float at);
                    if (g > Gap) bad.Add($"{f.name}: a gap of {g * 100f:0.0} cm along at x {x:0.00}, from z {at:0.00}");
                }
            }
            TestContext.Out?.WriteLine($"{f.name}: {deck.Count} boards, waterways and collars, {lines} lines across and along");
        }
        foreach (var b in bad.Take(20)) TestContext.Out?.WriteLine(b);
        Assert.That(bad, Is.Empty);
    }

    static float Below(Vector2 at, float y)
    {
        float best = float.NegativeInfinity;
        foreach (var f in ShipParts.Floors) if (f.y <= y + 0.05f && f.Holds(at.x, at.y)) best = Mathf.Max(best, f.y);
        return best;
    }

    static bool AtAStairHead(Vector3 p)
    {
        foreach (var s in ShipPlan.Stairs)
        {
            if (Mathf.Abs(s.head.y - p.y) > 0.05f) continue;
            var side = new Vector3(s.Way.z, 0f, -s.Way.x);
            var rel = p - s.head;
            if (Mathf.Abs(Vector3.Dot(rel, side)) <= s.width * 0.5f + 0.1f && Mathf.Abs(Vector3.Dot(ShipPlan.Flat(rel), s.Way)) < 0.6f) return true;
        }
        foreach (var l in ShipPlan.Ladders) if (Mathf.Abs(l.head.y - p.y) < ShipPlan.LadderUnderTop + 0.05f && new Vector2(p.x - l.head.x, p.z - l.head.z).magnitude < 0.6f) return true;
        if (Mathf.Abs(p.y - ShipPlan.MainDeck) < 0.05f && Mathf.Abs(p.z - ShipPlan.GangwayPort) <= ShipPlan.GangwayPortHalf + 0.55f) return true;
        return false;
    }

    static bool AtTheHatch(Vector3 p) => Mathf.Abs(p.y - ShipPlan.MainDeck) < 0.05f && Mathf.Abs(p.x) <= ShipPlan.HatchHalf + 0.05f && p.z >= ShipPlan.HatchAft - 0.05f && p.z <= ShipPlan.HatchFore + 0.05f;

    static IEnumerable<(Vector3 at, Vector2 outward)> Edges(ShipParts.Floor f)
    {
        if (f.Round)
        {
            for (int k = 0; k < 96; k++)
            {
                float a = k / 96f * Mathf.PI * 2f;
                var o = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                yield return (new Vector3(o.x * f.radius, f.y, f.centreZ + o.y * f.radius), o);
            }
            yield break;
        }
        for (float z = f.aft; z <= f.fore + 1e-3f; z += 0.25f)
        {
            float zc = Mathf.Min(z, f.fore), h = f.HalfAt(zc);
            float slope = (f.HalfAt(Mathf.Min(zc + 0.05f, f.fore)) - f.HalfAt(Mathf.Max(zc - 0.05f, f.aft))) / 0.1f;
            foreach (float side in new[] { -1f, 1f })
                yield return (new Vector3(side * h, f.y, zc), new Vector2(side, -slope).normalized);
        }
        foreach (var (z, way) in new[] { (f.aft, -1f), (f.fore, 1f) })
            for (float x = -f.HalfAt(z) + 0.1f; x < f.HalfAt(z) - 0.05f; x += 0.2f) yield return (new Vector3(x, f.y, z), new Vector2(0f, way));
        foreach (var h in f.holes)
        {
            for (float x = h.xMin; x <= h.xMax + 1e-3f; x += 0.2f)
            {
                yield return (new Vector3(x, f.y, h.zMin), new Vector2(0f, 1f));
                yield return (new Vector3(x, f.y, h.zMax), new Vector2(0f, -1f));
            }
            for (float z = h.zMin; z <= h.zMax + 1e-3f; z += 0.2f)
            {
                yield return (new Vector3(h.xMin, f.y, z), new Vector2(1f, 0f));
                yield return (new Vector3(h.xMax, f.y, z), new Vector2(-1f, 0f));
            }
        }
    }

    [Test]
    public void ARailOrWallAlongEveryOpenEdgeButAtStairsAndTheHatch()
    {
        var bad = new List<string>();
        int edges = 0, open = 0, excused = 0;
        foreach (var f in ShipParts.Floors)
            foreach (var (at, outward) in Edges(f))
            {
                edges++;
                var beyond = new Vector2(at.x, at.z) + outward * 0.3f;
                float drop = at.y - Below(beyond, at.y);
                if (drop <= Drop) continue;
                open++;
                if (AtAStairHead(at) || AtTheHatch(at)) { excused++; continue; }
                var p = new Vector2(at.x, at.z);
                bool held = ShipParts.Walls.Any(w => w.Distance(p) <= Near && w.bottom <= at.y + 0.3f && w.top >= at.y + RailHigh);
                if (!held) bad.Add($"{f.name}: an open edge at {at} (a drop of {drop:0.0} m) with no rail or wall");
            }
        TestContext.Out?.WriteLine($"{edges} edge points, {open} with a drop over {Drop} m, {excused} at a stair's or ladder's head or the hatch");
        foreach (var b in bad.Take(20)) TestContext.Out?.WriteLine(b);
        Assert.That(open, Is.GreaterThan(100));
        Assert.That(bad, Is.Empty);
    }

    [Test]
    public void TheSheerSweepsUpTowardTheBowAndTheStern()
    {
        float low = ShipParts.Sheer(ShipParts.SweepFrom);
        Assert.That(ShipParts.Sheer(ShipPlan.Stern), Is.GreaterThan(low + 2f));
        Assert.That(ShipParts.Sheer(ShipPlan.Bow), Is.GreaterThan(low + 1.5f));
        for (float z = ShipParts.SweepFrom; z < ShipPlan.Bow; z += 0.5f) Assert.That(ShipParts.Sheer(z + 0.5f), Is.GreaterThanOrEqualTo(ShipParts.Sheer(z)));
        for (float z = ShipParts.SweepFrom; z > ShipPlan.Stern; z -= 0.5f) Assert.That(ShipParts.Sheer(z - 0.5f), Is.GreaterThanOrEqualTo(ShipParts.Sheer(z)));
        foreach (float side in new[] { -1f, 1f })
        {
            var top = ShipParts.All.Where(p => p.kind == BuiltParts.Kind.Strake && Mathf.Sign(p.at.x) == side).GroupBy(p => Mathf.RoundToInt(p.at.z)).ToDictionary(g => g.Key, g => g.Max(p => p.at.y));
            Assert.That(top[-13], Is.GreaterThan(top[0] + 1.5f), "the strakes' top higher at the stern than midships");
            Assert.That(top[12], Is.GreaterThan(top[0] + 1f), "the strakes' top higher at the bow than midships");
        }
    }

    [Test]
    public void EveryKindTheLookAsksForIsThereInAKitLook()
    {
        var kinds = ShipParts.CountByKind();
        foreach (BuiltParts.Kind k in System.Enum.GetValues(typeof(BuiltParts.Kind))) Assert.That(kinds.ContainsKey(k) || k is BuiltParts.Kind.Oar or BuiltParts.Kind.Blade, $"{k} made");
        Assert.That(kinds[BuiltParts.Kind.Flag], Is.EqualTo(ShipPlan.Masts.Length));
        Assert.That(kinds[BuiltParts.Kind.Yard], Is.EqualTo(ShipPlan.Masts.Sum(m => m.yards.Length)));
        Assert.That(kinds[BuiltParts.Kind.FurledSail], Is.EqualTo(kinds[BuiltParts.Kind.Yard]));
        Assert.That(kinds[BuiltParts.Kind.Window], Is.EqualTo(ShipPlan.SternWindows.Length));
        Assert.That(kinds[BuiltParts.Kind.Porthole], Is.EqualTo(ShipPlan.Portholes.Length));
        Assert.That(kinds[BuiltParts.Kind.OarPort], Is.EqualTo(ShipPlan.OarPorts().Count()));
        Assert.That(kinds[BuiltParts.Kind.Door], Is.EqualTo(ShipPlan.Doors.Length));
        Assert.That(kinds[BuiltParts.Kind.Tread], Is.EqualTo(ShipPlan.Stairs.Sum(s => s.risers - 1)));
        foreach (var p in ShipParts.All)
        {
            Assert.That(p.size.x > 0f && p.size.y > 0f && p.size.z > 0f && !float.IsNaN(p.at.x + p.at.y + p.at.z), $"{p.kind} of {p.owner} has a size and a place");
            Assert.That(System.Enum.IsDefined(typeof(KitLook), p.look));
        }
        Assert.That(ShipParts.All.Where(p => p.kind == BuiltParts.Kind.Strake || p.kind == BuiltParts.Kind.Wale).All(p => p.look == KitLook.Tarred), "a dark planked hull");
    }

    [Test]
    public void ThePartsAndTrianglesAreWithinTheBudget()
    {
        foreach (var k in ShipParts.CountByKind()) TestContext.Out?.WriteLine($"{k.Key,-14} {k.Value,5}");
        TestContext.Out?.WriteLine($"{ShipParts.All.Count} parts, about {ShipParts.TrianglesAll} triangles, the budget {ShipParts.BudgetTriangles}");
        TestContext.Out?.WriteLine($"beside: the raft's hull shell {HullPlan.Shell(BoatDesign.Raft).tris.Count / 3} triangles, the canoe's {HullPlan.Shell(BoatDesign.Canoe).tris.Count / 3}, the ship's own shell {HullPlan.Shell(BoatDesign.Ship).tris.Count / 3}");
        Assert.That(ShipParts.All.Count, Is.LessThan(4000));
        Assert.That(ShipParts.TrianglesAll, Is.LessThanOrEqualTo(ShipParts.BudgetTriangles));
    }
}
