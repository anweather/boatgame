using System.Collections.Generic;
using UnityEngine;

// What a body stands on and cannot walk through at the home village's long houses, on its pads and by its shore, as boxes in the world's place: a long house's walls and floor, a stilt house's deck round its walls and the slope a body climbs over its steps, from the deck's edge down to where the steps are drawn to end (laid from the door itself it stood 12 cm over the floor within, and one could walk in and not out: 24 December), the doorsteps, the pads' floors, the flights through the pads' walls, the boats, the rack posts and the woodpiles. Plain, so that the walk in and out of every house is tried without the game (core/Islands/HomeFeet); HomeVillageDrawn lays each as a solid nobody sees. What stops one of the shapes that are drawn (Stopping: the great tree, the gate, the sail walk, the sail house) is their own faces, from both sides, for thatch and a sail are one sheet and have a body under them as well as over them; petals, leaves and ropes give way.
public static class HomeVillageSolids
{
    public const float WallThick = 0.07f, DoorWide = 0.9f, FloorUnder = 0.3f, StepsWide = 1.16f, DeckPast = 0.42f, StepsPast = 0.5f, StepsThick = 0.08f;
    public const float RampFrom = 0.02f, RampSlope = 0.3f, RampLeast = 0.6f, RampThick = 0.1f, PadFloorDeep = 0.5f, FlightLanding = 1.2f, FlightRun = 0.7f;
    public const float WoodpileHigh = 0.8f, RackPost = 0.14f, RackHigh = 2.2f;

    public static List<PlaceSolids.Box> Of(HomeVillagePlan plan)
    {
        var all = new List<PlaceSolids.Box>();
        foreach (var h in plan.huts)
        {
            if (h.form == HomeForm.Long) LongHouse(all, h);
            if (h.form == HomeForm.Long && h.raise == HomeRaise.Stilts) Steps(all, plan, h);
            Threshold(all, plan, h);
        }
        if (plan.works != null)
        {
            foreach (var p in plan.pads) all.Add(new PlaceSolids.Box("Pad's floor, walked", new Vector3(p.pad.centre.x, p.pad.floor - PadFloorDeep * 0.5f, p.pad.centre.y), new Vector3(p.pad.wide, PadFloorDeep, p.pad.deep), Quaternion.Euler(0f, p.pad.turn, 0f)));
            Flights(all, plan);
        }
        Shore(all, plan);
        return all;
    }

    static readonly HashSet<string> givesWay = new() { CityLooks.Flame, CityLooks.FlameDeep, CityLooks.FlameGold, CityLooks.Leaf, CityLooks.LeafLight, CityLooks.LeafDeep, CityLooks.CrownTop, CityLooks.CrownUnder, CityLooks.Rope };

    public static bool GivesWay(string look) => givesWay.Contains(KitMesh.Outdoors(look));

    public static List<KitMesh.Skin> Stopping(KitMesh mesh)
    {
        var some = new List<KitMesh.Skin>();
        foreach (var k in mesh.skins)
        {
            if (k.Triangles == 0 || GivesWay(k.look)) continue;
            var s = new KitMesh.Skin(k.look, k.part, k.cell);
            s.vertices.AddRange(k.vertices);
            for (int i = 0; i < k.triangles.Count; i += 3)
            {
                int a = k.triangles[i], b = k.triangles[i + 1], c = k.triangles[i + 2];
                s.triangles.AddRange(new[] { a, b, c, a, c, b });
            }
            some.Add(s);
        }
        return some;
    }

    static void LongHouse(List<PlaceSolids.Box> all, HomeHut h)
    {
        var turn = Quaternion.Euler(0f, h.doorTo, 0f);
        var origin = new Vector3(h.at.x, h.floor, h.at.y);
        float w = h.wide * 0.5f, d = h.deep * 0.5f, wall = h.wall, dw = DoorWide * 0.5f;
        void Solid(string what, Vector3 lo, Vector3 hi) => all.Add(new PlaceSolids.Box(what, origin + turn * ((lo + hi) * 0.5f), hi - lo, turn));
        Solid("Wall, solid", new Vector3(-w, 0f, -d), new Vector3(w, wall, -d + WallThick));
        Solid("Wall, solid", new Vector3(-w, 0f, -d), new Vector3(-w + WallThick, wall, d));
        Solid("Wall, solid", new Vector3(w - WallThick, 0f, -d), new Vector3(w, wall, d));
        Solid("Wall, solid", new Vector3(-w, 0f, d - WallThick), new Vector3(-dw, wall, d));
        Solid("Wall, solid", new Vector3(dw, 0f, d - WallThick), new Vector3(w, wall, d));
        Solid("House floor, walked", new Vector3(-w, -FloorUnder, -d), new Vector3(w, 0f, d + 0.02f));
    }

    static void Steps(List<PlaceSolids.Box> all, HomeVillagePlan plan, HomeHut h)
    {
        var turn = Quaternion.Euler(0f, h.doorTo, 0f);
        all.Add(new PlaceSolids.Box("House deck, walked", new Vector3(h.at.x, h.floor - FloorUnder * 0.5f, h.at.y), new Vector3(h.wide + 2f * DeckPast, FloorUnder, h.deep + 2f * DeckPast), turn));
        var edge = h.Door + h.Front * (DeckPast - 0.02f);
        var foot = h.stepFoot + h.Front * StepsPast;
        var top = new Vector3(edge.x, h.floor, edge.y);
        var low = new Vector3(foot.x, plan.Ground(foot) - 0.03f, foot.y);
        var lies = Quaternion.LookRotation(low - top, Vector3.up);
        all.Add(new PlaceSolids.Box("Steps to the house, walked", (top + low) * 0.5f - lies * Vector3.up * (StepsThick * 0.5f), new Vector3(StepsWide, StepsThick, (low - top).magnitude), lies));
    }

    static void Ramp(List<PlaceSolids.Box> all, string what, Vector2 from, float fromY, Vector2 to, float toY, float wide)
    {
        var a = new Vector3(from.x, fromY - RampThick * 0.5f, from.y);
        var b = new Vector3(to.x, toY - RampThick * 0.5f, to.y);
        all.Add(new PlaceSolids.Box(what, (a + b) * 0.5f, new Vector3(wide, RampThick, (b - a).magnitude), Quaternion.LookRotation(b - a, Vector3.up)));
    }

    static void Threshold(List<PlaceSolids.Box> all, HomeVillagePlan plan, HomeHut h)
    {
        if (h.kept || h.form == HomeForm.Shed || h.raise == HomeRaise.Stilts) return;
        float floor = h.Round ? h.floor - HutPlan.FloorUp : h.floor;
        float inAt = h.Round ? 0.6f : 0f;
        var start = h.Door + h.Front * inAt;
        float rise = floor - plan.Ground(h.Door + h.Front * (inAt + 0.4f));
        if (rise < RampFrom) return;
        var foot = start + h.Front * Mathf.Max(RampLeast, rise / RampSlope);
        Ramp(all, "Doorstep, walked", start - h.Front * 0.05f, floor, foot, plan.Ground(foot), h.Round ? 1.2f : DoorWide + 0.2f);
    }

    static void Flights(List<PlaceSolids.Box> all, HomeVillagePlan plan)
    {
        foreach (var (wi, from, to) in Flights(plan))
        {
            var wall = plan.works.walls[wi];
            var dir = (wall.to - wall.from).normalized;
            var mid = wall.from + dir * ((from + to) * 0.5f);
            float wide = to - from;
            var top = mid + wall.outward * (GroundWorks.WallBack - 0.05f);
            var foot = mid + wall.outward * (GroundWorks.WallThick + WorkedGround.PastTheFace + FlightRun);
            Ramp(all, "Steps up the wall, walked", mid - wall.outward * FlightLanding, wall.top, top, wall.top, wide);
            Ramp(all, "Steps up the wall, walked", top, wall.top, foot, plan.Ground(foot), wide);
        }
    }

    public static List<(int wall, float from, float to)> Flights(HomeVillagePlan plan)
    {
        var made = new List<(int wall, float from, float to)>();
        if (plan.works == null) return made;
        for (int wi = 0; wi < plan.works.walls.Count; wi++)
        {
            var wall = plan.works.walls[wi];
            float length = wall.Length;
            if (length < 0.3f) continue;
            var dir = (wall.to - wall.from) / length;
            foreach (var way in plan.ways)
            {
                var walked = WaysThroughWalls.Walked(way.line);
                for (int k = 1; k < walked.Count; k++)
                {
                    if (!WaysThroughWalls.Crosses(walked[k - 1], walked[k], wall.from, wall.to, out var at)) continue;
                    var step = (walked[k] - walked[k - 1]).normalized;
                    float sin = Mathf.Abs(dir.x * step.y - dir.y * step.x);
                    float least = Mathf.Max(WorkedGround.FlightLeast, way.wide * 0.5f + WorkedGround.FlightClear);
                    float open = Mathf.Min(least / Mathf.Max(0.5f, sin), least + WorkedGround.FlightSlantMost);
                    float mid = Vector2.Dot(at - wall.from, dir);
                    made.Add((wi, Mathf.Max(0f, mid - open), Mathf.Min(length, mid + open)));
                }
            }
        }
        made.Sort((a, b) => a.wall != b.wall ? a.wall - b.wall : a.from < b.from ? -1 : a.from > b.from ? 1 : 0);
        var joined = new List<(int wall, float from, float to)>();
        foreach (var f in made)
        {
            int last = joined.Count - 1;
            if (last >= 0 && joined[last].wall == f.wall && f.from <= joined[last].to + WorkedGround.FlightApartLeast) joined[last] = (f.wall, joined[last].from, Mathf.Max(joined[last].to, f.to));
            else joined.Add(f);
        }
        return joined;
    }

    static void Shore(List<PlaceSolids.Box> all, HomeVillagePlan plan)
    {
        void Box(string what, Vector3 at, float yaw, Vector3 size) => all.Add(new PlaceSolids.Box(what, at, size, Quaternion.Euler(0f, yaw, 0f)));
        foreach (var s in plan.shore)
        {
            var along = s.Along;
            float yaw = Mathf.Atan2(along.x, along.y) * Mathf.Rad2Deg, ground = plan.Ground(s.at);
            var turn = Quaternion.Euler(0f, yaw, 0f);
            var at = new Vector3(s.at.x, ground, s.at.y);
            if (s.kind == HomeShoreKind.Canoe)
            {
                float beam = 0.62f + 0.04f * s.lng;
                Box("Canoe, solid", at + Vector3.up * 0.3f, yaw, new Vector3(beam, 0.6f, s.lng));
                if (!s.upturned) Box("Outrigger, solid", at + turn * new Vector3(1.75f, 0.2f, 0f), yaw, new Vector3(0.25f, 0.4f, s.lng * 0.62f));
            }
            else if (s.kind == HomeShoreKind.NetRack)
                for (int k = -1; k <= 1; k += 2)
                {
                    var p = s.at + along * (k * s.lng * 0.5f);
                    Box("Rack post, solid", new Vector3(p.x, plan.Ground(p) + RackHigh * 0.5f, p.y), yaw, new Vector3(RackPost, RackHigh, RackPost));
                }
        }
        foreach (var t in plan.things)
            if (t.kind == ThingKind.Woodpile && !t.inside)
                Box("Woodpile, solid", new Vector3(t.at.x, t.y + WoodpileHigh * 0.5f, t.at.y), t.turn, new Vector3(t.half.x * 2f, WoodpileHigh, t.half.y * 2f));
    }
}
