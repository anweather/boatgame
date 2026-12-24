using System.Collections.Generic;
using UnityEngine;

// The city's rooms checked in play (C66; tools/measure/city/doors.mjs --checks): GrassInFloors counts the walled buildings whose floor the island's grass would grow through, sampling each room's floor every FloorEvery against the grass's own patch (GrassPlan.Builder: a point lies in a drawn triangle whose corners' cover, the ground's grass by its colour and GrassPlan.Clear, interpolates over GrowsOver) and the island's keep-off mask (IslandPlan.built, the grass shader's _GrassOff); CrossedDoorways counts the doorways that anything of another's (a front piece, a plant, another building, a street thing, a door's path) crosses: the doorway's keep is its opening (its threshold or its door, the wider) and OutFront before it, and the whole of each leaf's swing where it swings out (a leaf swinging in sweeps only its own room), from the floor to its head.
public static class CityChecks
{
    public const float FloorEvery = 0.25f, GrowsOver = 0.02f, OutFront = 1.2f, OverFloor = 0.04f, Head = 2f, SwingEvery = 10f, NearBy = 24f;

    public static string GrassInFloors(int most = 0)
    {
        var c = CityScene.Instance;
        var island = Raised(c);
        if (c == null || island == null || island.heights == null) return "no city island raised";
        var plan = island.plan;
        int buildings = 0, grassy = 0, points = 0, through = 0;
        var names = new SortedDictionary<string, int>();
        var first = new List<string>();
        foreach (var k in c.Blocks.kits)
        {
            if (k.recipe.role == BuildingRole.Furniture || k.recipe.rooms.Count == 0) continue;
            buildings++;
            var front = new Vector2(-(k.turn * Vector3.forward).x, -(k.turn * Vector3.forward).z);
            bool any = false;
            foreach (var q in Floor(k.recipe))
            {
                var at = CityBlocks.Placed(k.recipe, k.corner, front, k.mirrored, q.x, q.y);
                points++;
                if (!Grows(island, plan, at)) continue;
                through++;
                if (!any && first.Count < most) first.Add(string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0} at ({1:0.0}, {2:0.0}) its point ({3:0.00}, {4:0.00}) of {5:0.0} by {6:0.0}{7}", k.recipe.type, at.x, at.y, q.x, q.y, k.recipe.frontage, k.recipe.depth, k.plot != null ? string.Format(System.Globalization.CultureInfo.InvariantCulture, ", its plot's building {0:0.0} by {1:0.0}", k.plot.BuildingWidth, k.plot.BuildingDepth) : ", no plot"));
                any = true;
            }
            if (!any) continue;
            grassy++;
            names.TryGetValue(k.recipe.type, out int n);
            names[k.recipe.type] = n + 1;
        }
        var by = new List<string>();
        foreach (var kv in names) by.Add(kv.Key + " " + kv.Value);
        return string.Format(System.Globalization.CultureInfo.InvariantCulture, "grass through floors: {0} of {1} buildings with rooms ({2} of {3} floor points{4}){5}", grassy, buildings, through, points, plan.built != null ? ", the keep-off mask on" : ", no keep-off mask", by.Count > 0 ? ": " + string.Join(", ", by) : "") + (first.Count > 0 ? "; " + string.Join("; ", first) : "");
    }

    static RaisedIsland Raised(CityScene c)
    {
        if (c == null || Islands.Instance == null) return null;
        foreach (var r in Islands.Instance.Raised)
            if (r.heights != null && (r.plan.centre - c.Centre).sqrMagnitude < 1f) return r;
        return null;
    }

    static IEnumerable<Vector2> Floor(KitRecipe r)
    {
        var all = new List<KitRoom>(r.rooms);
        all.AddRange(r.thresholds);
        foreach (var q in all)
            for (float z = q.lo.z; z <= q.hi.z + 1e-3f; z += FloorEvery)
                for (float x = q.lo.x; x <= q.hi.x + 1e-3f; x += FloorEvery)
                    yield return new Vector2(x, z);
    }

    static bool Grows(RaisedIsland island, IslandPlan plan, Vector2 local)
    {
        if (plan.built != null && plan.built.Kept(local)) return false;
        int n = island.n;
        float step = island.step, half = plan.half;
        float fx = (local.x + half) / step, fz = (local.y + half) / step;
        int i = Mathf.FloorToInt(fx), j = Mathf.FloorToInt(fz);
        if (i < 0 || j < 0 || i >= n - 1 || j >= n - 1) return false;
        float u = fx - i, v = fz - j;
        int a = j * n + i, b = a + 1, cc = a + n, d = cc + 1;
        float ca = Cover(island, plan, a), cb = Cover(island, plan, b), cd = Cover(island, plan, cc), dd = Cover(island, plan, d);
        float g = u + v <= 1f ? ca * (1f - u - v) + cb * u + cd * v : cb * (1f - v) + cd * (1f - u) + dd * (u + v - 1f);
        return g > GrowsOver;
    }

    static float Cover(RaisedIsland island, IslandPlan plan, int k)
    {
        var p = GrassPlan.GroundPoint(island.heights, island.n, island.step, plan.half, k);
        if (p.y < GrassPlan.Lowest) return 0f;
        float clear = GrassPlan.Clear(plan, plan.centre + new Vector2(p.x, p.z), island.step);
        float red = island.colorBytes != null ? island.colorBytes[k].r / 255f : 0f;
        return clear * (1f - red);
    }

    public static string CrossedDoorways(int most = 8, float outFront = OutFront)
    {
        var c = CityScene.Instance;
        var doors = CityIndoorsShown.Instance;
        if (c == null || doors == null || !doors.Ready) return "the doors not made";
        var indoors = doors.Indoors;
        int crossed = 0;
        var what = new SortedDictionary<string, int>();
        var first = new List<string>();
        foreach (var d in indoors.doorways)
        {
            var k = indoors.kits[d.kit];
            Keep(k.recipe, d, outFront, out var lo, out var hi);
            var said = new List<string>();
            said.AddRange(BuildingsBefore(c, k, d, lo, hi));
            for (int n = PathsBefore(c, k, d, lo, hi); n > 0; n--) said.Add("another door's path");
            for (int n = StreetThingsBefore(c, k, lo, hi); n > 0; n--) said.Add("a street thing");
            if (said.Count == 0) continue;
            crossed++;
            foreach (var s in said)
            {
                what.TryGetValue(s, out int n);
                what[s] = n + 1;
            }
            if (first.Count < most) first.Add(string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0} {1} at ({2:0.0}, {3:0.0}): {4}", k.recipe.type, d.index, d.at.x, d.at.y, string.Join(", ", said)));
        }
        var by = new List<string>();
        foreach (var kv in what) by.Add(kv.Key + " " + kv.Value);
        return string.Format(System.Globalization.CultureInfo.InvariantCulture, "doorways crossed within {4:0.0} m before them: {0} of {1}{2}{3}", crossed, indoors.doorways.Count, by.Count > 0 ? " (" + string.Join(", ", by) + ")" : "", first.Count > 0 ? "; " + string.Join("; ", first) : "", outFront);
    }

    static List<string> BuildingsBefore(CityScene c, CityIndoors.Kit k, CityIndoors.Doorway d, Vector3 lo, Vector3 hi)
    {
        var said = new List<string>();
        var mid = k.Placed(d.middle, d.face);
        foreach (var other in c.Blocks.kits)
        {
            if (other.recipe == k.recipe || (new Vector2(other.corner.x, other.corner.z) - mid).sqrMagnitude > NearBy * NearBy) continue;
            var front = new Vector2(-(other.turn * Vector3.forward).x, -(other.turn * Vector3.forward).z);
            foreach (var s in other.recipe.near)
            {
                s.Bounds(out var slo, out var shi);
                if (shi.y - slo.y < 0.01f || other.corner.y + shi.y - k.corner.y < lo.y || other.corner.y + slo.y - k.corner.y > hi.y) continue;
                Vector2 Corner(float x, float z) => InTheKit(k, CityBlocks.Placed(other.recipe, other.corner, front, other.mirrored, x, z));
                if (!Overlaps(new[] { Corner(slo.x, slo.z), Corner(shi.x, slo.z), Corner(shi.x, shi.z), Corner(slo.x, shi.z) }, lo, hi)) continue;
                said.Add(other.recipe.type);
                break;
            }
        }
        return said;
    }

    static Vector2 InTheKit(CityIndoors.Kit k, Vector2 at)
    {
        var l = k.Local(new Vector3(at.x, 0f, at.y));
        return new Vector2(l.x, l.z);
    }

    static int PathsBefore(CityScene c, CityIndoors.Kit k, CityIndoors.Doorway d, Vector3 lo, Vector3 hi)
    {
        int n = 0;
        foreach (var (from, to) in c.Paving.paths)
        {
            var own = InTheKit(k, from);
            if (Mathf.Abs(own.x - d.middle) < 1f && Mathf.Abs(own.y - d.face) < 1.5f) continue;
            var along = to - from;
            if (along.sqrMagnitude < 1e-4f) continue;
            var side = new Vector2(-along.y, along.x).normalized * (CityPaving.PathWide * 0.5f);
            if (Overlaps(new[] { InTheKit(k, from - side), InTheKit(k, to - side), InTheKit(k, to + side), InTheKit(k, from + side) }, lo, hi)) n++;
        }
        return n;
    }

    static int StreetThingsBefore(CityScene c, CityIndoors.Kit k, Vector3 lo, Vector3 hi)
    {
        const float round = 0.3f;
        int n = 0;
        foreach (var p in c.Furniture.placed)
        {
            var l = InTheKit(k, p.at);
            if (l.x > lo.x - round && l.x < hi.x + round && l.y > lo.z - round && l.y < hi.z + round) n++;
        }
        return n;
    }

    public static void Keep(KitRecipe r, CityIndoors.Doorway d, float outFront, out Vector3 lo, out Vector3 hi)
    {
        float half = 0.45f;
        foreach (var t in r.thresholds)
            if (d.middle > t.lo.x - 0.1f && d.middle < t.hi.x + 0.1f) half = Mathf.Max(half, Mathf.Max(d.middle - t.lo.x, t.hi.x - d.middle));
        foreach (var door in r.doors)
            if (Mathf.Abs(door.at.x - d.middle) < door.wide * 0.5f) half = Mathf.Max(half, door.wide * 0.5f);
        lo = new Vector3(d.middle - half, OverFloor, d.face - outFront);
        hi = new Vector3(d.middle + half, Head, d.face);
        if (d.outward)
            foreach (var l in d.leaves)
                for (float a = 0f; a <= l.opens + 1e-3f; a += SwingEvery)
                    foreach (var p in l.Samples(a))
                    {
                        lo = new Vector3(Mathf.Min(lo.x, p.x), lo.y, Mathf.Min(lo.z, p.z));
                        hi = new Vector3(Mathf.Max(hi.x, p.x), hi.y, Mathf.Max(hi.z, p.z));
                    }
        float floor = r.rooms.Count > 0 ? r.rooms[0].lo.y : 0f;
        lo.y += floor;
        hi.y += floor;
    }

    public static bool Overlaps(Vector2[] quad, Vector3 lo, Vector3 hi)
    {
        float x0 = float.MaxValue, x1 = float.MinValue, z0 = float.MaxValue, z1 = float.MinValue;
        foreach (var p in quad)
        {
            x0 = Mathf.Min(x0, p.x); x1 = Mathf.Max(x1, p.x); z0 = Mathf.Min(z0, p.y); z1 = Mathf.Max(z1, p.y);
        }
        if (x1 <= lo.x || x0 >= hi.x || z1 <= lo.z || z0 >= hi.z) return false;
        var box = new[] { new Vector2(lo.x, lo.z), new Vector2(hi.x, lo.z), new Vector2(hi.x, hi.z), new Vector2(lo.x, hi.z) };
        for (int e = 0; e < 2; e++)
        {
            var edge = quad[e + 1] - quad[e];
            var n = new Vector2(-edge.y, edge.x);
            float a0 = float.MaxValue, a1 = float.MinValue, b0 = float.MaxValue, b1 = float.MinValue;
            foreach (var p in quad) { float t = Vector2.Dot(p, n); a0 = Mathf.Min(a0, t); a1 = Mathf.Max(a1, t); }
            foreach (var p in box) { float t = Vector2.Dot(p, n); b0 = Mathf.Min(b0, t); b1 = Mathf.Max(b1, t); }
            if (a1 <= b0 || b1 <= a0) return false;
        }
        return true;
    }
}
