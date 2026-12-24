using System.Collections.Generic;
using UnityEngine;

// What wears and lies about the field village (C145): the worn paths from each door to its plot's gate and between a farm's doors, the cart tracks into the farmyards, and the clutter left out by each building's use (woodpiles at gable ends, carts, muck, barrels, washing), each nudged by a fixed hash of its place.
public static partial class FieldVillage
{
    public const float PathWidth = 0.9f, CartGate = 3.6f, FootGate = 1.1f;

    static bool Dwelling(Use u) => u is Use.Farmhouse or Use.Cottage or Use.MillHouse or Use.Manor or Use.Smithy or Use.Mill;

    static void LayPaths(Plan plan)
    {
        FarmTracks(plan);
        FieldTracks(plan);
        GreensPath(plan);
        DoorPaths(plan);
    }

    static void FarmTracks(Plan plan)
    {
        foreach (var p in plan.plots)
        {
            if (p.holder != Holder.Farm) continue;
            var yard = plan.yards.Find(y => y.plot == p && y.kind == YardKind.Farmyard);
            var middle = (yard.corners[0] + yard.corners[2]) * 0.5f;
            float u = cartGates[p.name];
            var gate = p.Place(u, 0f);
            p.gates.Add(new Gate(gate, CartGate));
            plan.lanes.Add(new Lane { name = $"{p.name} track", kind = LaneKind.Track, width = 3f, line = new[] { p.Place(u, -p.front), gate, p.Place(u, yard.v0), middle } });
            foreach (var b in plan.buildings)
            {
                var door = b.Door + b.face * 0.6f;
                if (b.plot == p && b.use is Use.Farmhouse or Use.Barn or Use.Byre or Use.Stable && !Blocked(plan, middle, door))
                    plan.lanes.Add(new Lane { name = $"{b.name} yard path", kind = LaneKind.Path, width = PathWidth, line = new[] { middle, door } });
            }
        }
        foreach (var p in plan.plots)
            if (p.holder == Holder.Croft) p.gates.Add(new Gate(p.Place((p.s1 - p.s0) * 0.5f, 0f), CartGate));
    }

    static void FieldTracks(Plan plan)
    {
        foreach (var p in plan.plots)
        {
            if (p.holder != Holder.Farm) continue;
            var yard = plan.yards.Find(y => y.plot == p && y.kind == YardKind.Stackyard) ?? plan.yards.Find(y => y.plot == p && y.kind == YardKind.Farmyard);
            var to = (yard.corners[0] + yard.corners[2]) * 0.5f;
            Vector2 best = Vector2.zero;
            float least = float.MaxValue;
            for (int side = 1; side < 4; side++)
            {
                var line = p.sides[side].line;
                for (int i = 1; i < line.Length; i++)
                    for (float t = 0.2f; t <= 0.8f; t += 0.1f)
                    {
                        var at = Vector2.Lerp(line[i - 1], line[i], t);
                        float d = Vector2.Distance(at, to);
                        if (d < least && !Blocked(plan, to, at))
                        {
                            least = d;
                            best = at;
                        }
                    }
            }
            p.gates.Add(new Gate(best, CartGate));
            plan.lanes.Add(new Lane { name = $"{p.name} field track", kind = LaneKind.Path, width = 2.4f, line = new[] { to, best } });
        }
    }

    static void GreensPath(Plan plan)
    {
        var worn = new Vector2[9];
        var from = plan.ground.Marks.PointOf(PathFrom);
        var ab = plan.ground.Marks.PointOf(PathTo) - from;
        for (int i = 0; i < worn.Length; i++)
        {
            float t = i / (worn.Length - 1f);
            worn[i] = from + ab * t + new Vector2(-ab.y, ab.x).normalized * 2.2f * Mathf.Sin(t * Mathf.PI * 1.7f);
        }
        plan.lanes.Add(new Lane { name = "the green's path", kind = LaneKind.Path, width = PathWidth, line = worn });
    }

    static void DoorPaths(Plan plan)
    {
        int k = 0;
        foreach (var b in plan.buildings)
        {
            k++;
            if (!Dwelling(b.use) || b.use is Use.Smithy or Use.Mill) continue;
            var p = b.plot;
            var door = b.Door + b.face * 0.6f;
            var gate = FrontNear(p, door);
            if (Blocked(plan, door, gate))
            {
                var yard = plan.yards.Find(y => y.plot == p && y.kind == YardKind.Farmyard);
                var cart = p.gates.Find(g => g.width == CartGate);
                if (yard != null && cart.width > 0f)
                {
                    var middle = (yard.corners[0] + yard.corners[2]) * 0.5f;
                    plan.lanes.Add(new Lane { name = $"{b.name} path", kind = LaneKind.Path, width = PathWidth, line = new[] { door, middle, p.Place(cartGates[p.name], yard.v0), cart.at } });
                    continue;
                }
            }
            p.gates.Add(new Gate(gate, FootGate));
            var mid = Vector2.Lerp(door, gate, 0.5f) + new Vector2(-(gate - door).y, (gate - door).x).normalized * 0.6f * Hashed(k, 0, 1471);
            plan.lanes.Add(new Lane { name = $"{b.name} path", kind = LaneKind.Path, width = PathWidth, line = new[] { door, mid, gate } });
        }
    }

    static bool Blocked(Plan plan, Vector2 a, Vector2 b)
    {
        foreach (var o in plan.buildings)
        {
            var foot = o.Footprint(0.3f);
            for (float t = 0f; t <= 1f; t += 0.02f)
                if (Inside(foot, Vector2.Lerp(a, b, t))) return true;
        }
        return false;
    }

    static Vector2 FrontNear(Plot p, Vector2 at)
    {
        var front = p.sides[0].line;
        var best = front[0];
        float least = float.MaxValue;
        for (int i = 1; i < front.Length; i++)
        {
            var a = front[i - 1];
            var ab = front[i] - a;
            float t = Mathf.Clamp(Vector2.Dot(at - a, ab) / ab.sqrMagnitude, 0.15f, 0.85f);
            var q = a + ab * t;
            float d = Vector2.Distance(q, at);
            if (d < least)
            {
                least = d;
                best = q;
            }
        }
        return best;
    }

    static readonly Dictionary<Use, (Thing kind, float x, float z)[]> leftOut = new()
    {
        [Use.Farmhouse] = new[] { (Thing.Woodpile, 0.55f, -0.1f), (Thing.WaterButt, -0.45f, 0.62f), (Thing.Bench, 0.2f, 0.7f), (Thing.WashLine, 0f, -1.6f), (Thing.Bucket, -0.3f, 0.75f) },
        [Use.Barn] = new[] { (Thing.Cart, 0.1f, 1.1f), (Thing.Ladder, -0.35f, 0.56f), (Thing.Sacks, 0.3f, 0.65f), (Thing.Hurdles, -0.6f, -0.2f) },
        [Use.Byre] = new[] { (Thing.Muckheap, 0.3f, 1.5f), (Thing.Trough, -0.3f, 0.8f), (Thing.Barrow, 0.45f, 0.8f) },
        [Use.Stable] = new[] { (Thing.Trough, 0.2f, 0.75f), (Thing.MountingBlock, -0.4f, 0.7f) },
        [Use.Cartshed] = new[] { (Thing.Cart, 0f, 0.1f), (Thing.Plough, 0.3f, 0.3f), (Thing.Harrow, -0.62f, 0.4f) },
        [Use.Granary] = new[] { (Thing.Ladder, 0f, 0.6f), (Thing.Sacks, 0.6f, 0.4f) },
        [Use.Pigsty] = new[] { (Thing.Trough, 0f, 0.9f), (Thing.Muckheap, 0.8f, 0.5f) },
        [Use.Henhouse] = new[] { (Thing.HenCoop, 0.9f, 0.8f) },
        [Use.Cottage] = new[] { (Thing.Woodpile, 0.6f, -0.1f), (Thing.WaterButt, -0.5f, 0.6f), (Thing.Bench, 0.25f, 0.65f), (Thing.Beehives, 0.3f, -2.4f), (Thing.HenCoop, -0.4f, -1.9f), (Thing.WashLine, -0.1f, -2.8f) },
        [Use.Smithy] = new[] { (Thing.Quench, 0.2f, 0.72f), (Thing.Wheels, -0.45f, 0.62f), (Thing.Logs, 0.6f, 0.1f), (Thing.Cart, 0.9f, 1.2f), (Thing.Barrels, -0.6f, -0.2f) },
        [Use.Mill] = new[] { (Thing.Sacks, 0.4f, 0.7f), (Thing.Millstone, -0.62f, 0.35f), (Thing.Cart, 0.15f, 1.35f), (Thing.Barrels, 0.62f, 0.2f) },
        [Use.MillHouse] = new[] { (Thing.Woodpile, 0.6f, -0.1f), (Thing.WaterButt, -0.5f, 0.6f), (Thing.WashLine, 0f, -1.7f) },
        [Use.Manor] = new[] { (Thing.Bench, 0.3f, 1.2f), (Thing.Bench, -0.3f, 1.2f) },
        [Use.CoachHouse] = new[] { (Thing.MountingBlock, 0.6f, 0.65f), (Thing.Pump, -0.62f, 0.8f) },
        [Use.Woodshed] = new[] { (Thing.Logs, 0f, 0.8f), (Thing.Sledge, 0.7f, 0.6f) },
        [Use.Privy] = System.Array.Empty<(Thing, float, float)>(),
        [Use.Shelter] = new[] { (Thing.Hurdles, 0.62f, 0.3f), (Thing.Trough, 0f, 1.1f) },
    };

    static float FreeAt(Plan plan, Building own, Vector2 at)
    {
        float least = 50f;
        foreach (var b in plan.buildings)
            if (b != own) least = Mathf.Min(least, Vector2.Distance(b.at, at) - 0.5f * Mathf.Max(b.along, b.across));
        foreach (var l in plan.lanes)
            if (l.kind != LaneKind.Path) least = Mathf.Min(least, l.Off(at) - l.width * 0.5f);
        if (!Inside(own.plot.corners, at)) least = Mathf.Min(least, 0f);
        return least;
    }

    static bool Free(Plan plan, Vector2 at)
    {
        foreach (var b in plan.buildings)
            if (!b.open && Inside(b.Footprint(0.3f), at)) return false;
        foreach (var l in plan.lanes)
            if (l.kind != LaneKind.Path && l.Off(at) < l.width * 0.5f + 1f) return false;
        return true;
    }

    static void LayClutter(Plan plan)
    {
        AboutTheHouses(plan);
        AboutTheGreen(plan);
        AboutTheYards(plan);
    }

    static void AboutTheHouses(Plan plan)
    {
        for (int i = 0; i < plan.buildings.Count; i++)
        {
            var b = plan.buildings[i];
            var list = leftOut[b.use];
            float keep = b.state switch { State.Sound => 0.55f, State.Worn => 0.75f, _ => 1f };
            float mirror = Hashed(i, 0, 1489) > 0f ? 1f : -1f;
            float freer = FreeAt(plan, b, b.Local(b.along * 0.5f + 2.5f, 0f)) >= FreeAt(plan, b, b.Local(-b.along * 0.5f - 2.5f, 0f)) ? 1f : -1f;
            for (int k = 0; k < list.Length; k++)
            {
                if (Hashed(i, k, 1488) * 0.5f + 0.5f > keep) continue;
                var (kind, x, z) = list[k];
                float sx = Mathf.Abs(x) > 0.5f ? freer * (b.along * 0.5f + 0.9f + 0.4f * Hashed(i, k, 1483)) : mirror * x * b.along + 0.6f * Hashed(i, k, 1481);
                var at = b.Local(sx, z * b.across + 0.4f * Hashed(i, k, 1482));
                if (Free(plan, at)) plan.clutter.Add(new Clutter(kind, at, b.Turn + 25f * Hashed(i, k, 1484)));
            }
            if (b.state is State.Sagging or State.Patched && b.use != Use.Manor)
            {
                var junk = new[] { Thing.Logs, Thing.Barrels, Thing.Wheels, Thing.Hurdles, Thing.Barrow };
                int n = b.state == State.Sagging ? 2 : 1;
                for (int k = 0; k < n; k++)
                {
                    var at = b.Local(-freer * (b.along * 0.5f + 1f), -b.across * (0.2f + 0.3f * k));
                    var thing = junk[Mathf.Abs(Mathf.FloorToInt(Hashed(i, k, 1490) * 1000f)) % junk.Length];
                    if (Free(plan, at)) plan.clutter.Add(new Clutter(thing, at, 60f * Hashed(i, k, 1491)));
                }
            }
        }
    }

    static void AboutTheGreen(Plan plan)
    {
        var smithy = plan.plots.Find(p => p.holder == Holder.Smithy);
        plan.clutter.Add(new Clutter(Thing.Pump, smithy.Place(1.2f, 1.2f), 0f));
        plan.clutter.Add(new Clutter(Thing.Trough, smithy.Place(2.8f, 1.1f), smithy.lane.Frame(smithy.s0, out var along) == Vector2.zero ? 0f : Mathf.Atan2(along.y, along.x) * Mathf.Rad2Deg));
        var oak = plan.ground.Marks.PointOf(Green) + plan.ground.Marks.PointOf(GreenOak);
        var wade = plan.works.Find(w => w.kind == WorkKind.Wade);
        var side = new Vector2(-(wade.shape[1] - wade.shape[0]).y, (wade.shape[1] - wade.shape[0]).x).normalized;
        plan.clutter.Add(new Clutter(Thing.Bench, oak + new Vector2(-2.6f, -2.2f), 130f));
        plan.clutter.Add(new Clutter(Thing.Pump, wade.shape[1] + side * 4.5f, 0f));
        plan.clutter.Add(new Clutter(Thing.Trough, wade.shape[1] + side * 3f, Mathf.Atan2(side.y, side.x) * Mathf.Rad2Deg));
        plan.clutter.Add(new Clutter(Thing.Bucket, wade.shape[1] + side * 4f + (wade.shape[1] - wade.shape[0]).normalized * 0.8f, 0f));
    }

    static void AboutTheYards(Plan plan)
    {
        foreach (var y in plan.yards)
        {
            var mid = (y.corners[0] + y.corners[2]) * 0.5f;
            var u = (y.corners[1] - y.corners[0]) * 0.5f;
            var v = (y.corners[3] - y.corners[0]) * 0.5f;
            int salt = Mathf.RoundToInt(mid.x * 7f + mid.y * 13f);
            switch (y.kind)
            {
                case YardKind.Farmyard:
                    plan.clutter.Add(new Clutter(Thing.Well, mid + u * 0.6f + v * 0.3f, 0f));
                    plan.clutter.Add(new Clutter(Thing.Trough, mid - u * 0.5f + v * 0.5f, Mathf.Atan2(u.y, u.x) * Mathf.Rad2Deg));
                    plan.clutter.Add(new Clutter(Thing.Barrow, mid + u * 0.2f * Hashed(salt, 1, 1485) - v * 0.4f, 40f * Hashed(salt, 2, 1486)));
                    break;
                case YardKind.Stackyard:
                    for (int k = 0; k < 3; k++) plan.clutter.Add(new Clutter(Thing.Haystack, mid + u * (-0.55f + 0.55f * k) + v * 0.25f * Hashed(salt, k, 1487), 0f));
                    break;
                case YardKind.MillYard:
                    plan.clutter.Add(new Clutter(Thing.Sacks, mid + u * 0.4f, 0f));
                    plan.clutter.Add(new Clutter(Thing.Barrels, mid - u * 0.5f + v * 0.4f, 0f));
                    break;
                case YardKind.Apron:
                    plan.clutter.Add(new Clutter(Thing.Wheels, mid + u * 0.7f, 10f));
                    plan.clutter.Add(new Clutter(Thing.Logs, mid - u * 0.7f, 70f));
                    break;
                case YardKind.Paddock:
                    plan.clutter.Add(new Clutter(Thing.Trough, mid + v * 0.6f, 0f));
                    break;
            }
        }
    }
}
