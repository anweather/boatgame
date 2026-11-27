using System.Collections.Generic;
using UnityEngine;

// A great city's buildings as plain shapes (C39): every plot of its plan (CityPlot) a block of its building's footprint (BuildingWidth by BuildingDepth, at the plot's Building, turned to its front) and its floors' height (FloorHigh a floor) standing on the lowest ground under it with its floor at the plan's (CityPlot.floor, raised to the shore's line by the water, C41; a step up to a door the floor lifts over the ground), with a roof (pitched along its frontage, flat on the great building and the market's) and a door on its front, the street the plan fronts it to; a plot that holds water (a shipyard, a floating or wading building) a roof on posts and no walls, so the water stays open. Mesh data in the island's frame, a skin each for walls, roofs and doors, and a box a block for its collider. How much of a block lies on a street (OnStreets, against each street's own width) is counted, to be none.
public sealed class CityBlocks
{
    public const float FloorHigh = 3f, RoofPitch = 0.55f, DoorWide = 1.2f, DoorHigh = 2.2f, PostThick = 0.3f, OpenHigh = 5f, FootSink = 0.5f, StepOver = 0.25f, StepDeep = 1.2f;

    public sealed class Skin
    {
        public readonly List<Vector3> vertices = new();
        public readonly List<int> triangles = new();
    }

    public readonly struct Block
    {
        public readonly Vector3 centre, size;
        public readonly float yaw;
        public readonly bool open;

        public Block(Vector3 centre, Vector3 size, float yaw, bool open)
        {
            this.centre = centre;
            this.size = size;
            this.yaw = yaw;
            this.open = open;
        }
    }

    public readonly Skin walls = new(), roofs = new(), doors = new();
    public readonly List<Block> blocks = new();
    public int open, steps;
    public float onStreets;

    public static bool HoldsWater(CityPlot p) => p.type.water || p.type.floating || p.type.wades || p.type.role == BuildingRole.Shipyard;

    public static bool FlatRoof(CityPlot p) => p.type.role == BuildingRole.Great || p.type.role == BuildingRole.Market;

    public static bool Drawn(CityPlot p) => p.type.role != BuildingRole.Street && p.type.role != BuildingRole.Furniture;

    public void Add(CityPlot p, System.Func<Vector2, float> ground, float seaLevel)
    {
        if (!Drawn(p)) return;
        float w = p.BuildingWidth, d = p.BuildingDepth;
        if (w < 0.5f || d < 0.5f) return;
        var front = p.front.sqrMagnitude > 1e-6f ? p.front.normalized : Vector2.up;
        var side = new Vector2(front.y, -front.x);
        var mid = p.Building;
        float low = float.MaxValue;
        foreach (var c in Corners(mid, side, front, w, d)) low = Mathf.Min(low, ground(c));
        low = Mathf.Min(low, ground(mid));
        bool water = HoldsWater(p) || low < seaLevel;
        float foot = water ? Mathf.Max(low, seaLevel - 1f) : low - FootSink;
        float floorAt = water ? Mathf.Max(seaLevel, low) : Mathf.Max(low, p.floor);
        float top = floorAt + Mathf.Max(1, p.type.floors) * FloorHigh;
        float yaw = Mathf.Atan2(side.x, side.y) * Mathf.Rad2Deg;
        if (water)
        {
            open++;
            top = Mathf.Max(top, seaLevel + OpenHigh);
            foreach (var c in Corners(mid, side, front, w - PostThick, d - PostThick)) Box(walls, new Vector3(c.x, (foot + top) * 0.5f, c.y), side, front, PostThick, top - foot, PostThick);
            Roof(p, mid, side, front, w, d, top);
            blocks.Add(new Block(new Vector3(mid.x, (foot + top) * 0.5f, mid.y), new Vector3(w, top - foot, d), yaw, true));
            return;
        }
        Box(walls, new Vector3(mid.x, (foot + top) * 0.5f, mid.y), side, front, w, top - foot, d);
        Roof(p, mid, side, front, w, d, top);
        var door = mid + front * (d * 0.5f + 0.02f);
        float doorFoot = ground(door);
        Quad(doors, new Vector3(door.x, Mathf.Max(floorAt, doorFoot), door.y), side, DoorWide, DoorHigh, front);
        if (floorAt - doorFoot > StepOver)
        {
            var step = mid + front * (d * 0.5f + StepDeep * 0.5f);
            Box(walls, new Vector3(step.x, (doorFoot + floorAt) * 0.5f, step.y), side, front, DoorWide + 0.4f, floorAt - doorFoot, StepDeep);
            steps++;
        }
        blocks.Add(new Block(new Vector3(mid.x, (foot + top) * 0.5f, mid.y), new Vector3(w, top - foot, d), yaw, false));
    }

    public void CountOnStreets(CityPlan plan)
    {
        foreach (var p in plan.plots)
        {
            if (!Drawn(p) || HoldsWater(p)) continue;
            var front = p.front.sqrMagnitude > 1e-6f ? p.front.normalized : Vector2.up;
            var side = new Vector2(front.y, -front.x);
            float w = p.BuildingWidth, d = p.BuildingDepth;
            for (float u = -w * 0.5f + 0.25f; u < w * 0.5f; u += 0.5f)
                for (float v = -d * 0.5f + 0.25f; v < d * 0.5f; v += 0.5f)
                {
                    var q = p.Building + side * u + front * v;
                    foreach (var s in plan.streets)
                        if (s.way.Nearest(q, out _) < s.way.halfWidth)
                        {
                            onStreets += 0.25f;
                            break;
                        }
                }
        }
    }

    static IEnumerable<Vector2> Corners(Vector2 mid, Vector2 side, Vector2 front, float w, float d)
    {
        yield return mid - side * (w * 0.5f) - front * (d * 0.5f);
        yield return mid + side * (w * 0.5f) - front * (d * 0.5f);
        yield return mid + side * (w * 0.5f) + front * (d * 0.5f);
        yield return mid - side * (w * 0.5f) + front * (d * 0.5f);
    }

    void Roof(CityPlot p, Vector2 mid, Vector2 side, Vector2 front, float w, float d, float top)
    {
        if (FlatRoof(p))
        {
            Box(roofs, new Vector3(mid.x, top + 0.2f, mid.y), side, front, w + 0.4f, 0.4f, d + 0.4f);
            return;
        }
        float ridge = top + d * 0.5f * RoofPitch;
        var e = 0.3f;
        Vector3 P(Vector2 at, float y) => new Vector3(at.x, y, at.y);
        var l0 = mid - side * (w * 0.5f + e) - front * (d * 0.5f + e);
        var r0 = mid + side * (w * 0.5f + e) - front * (d * 0.5f + e);
        var l1 = mid - side * (w * 0.5f + e) + front * (d * 0.5f + e);
        var r1 = mid + side * (w * 0.5f + e) + front * (d * 0.5f + e);
        var lm = mid - side * (w * 0.5f + e);
        var rm = mid + side * (w * 0.5f + e);
        Face(roofs, P(l0, top), P(r0, top), P(rm, ridge), P(lm, ridge));
        Face(roofs, P(r1, top), P(l1, top), P(lm, ridge), P(rm, ridge));
        Tri(roofs, P(l1, top), P(l0, top), P(lm, ridge));
        Tri(roofs, P(r0, top), P(r1, top), P(rm, ridge));
    }

    static void Box(Skin k, Vector3 c, Vector2 side, Vector2 front, float w, float h, float d)
    {
        var x = new Vector3(side.x, 0f, side.y) * (w * 0.5f);
        var z = new Vector3(front.x, 0f, front.y) * (d * 0.5f);
        var y = Vector3.up * (h * 0.5f);
        Face(k, c - x - z - y, c + x - z - y, c + x - z + y, c - x - z + y);
        Face(k, c + x + z - y, c - x + z - y, c - x + z + y, c + x + z + y);
        Face(k, c - x + z - y, c - x - z - y, c - x - z + y, c - x + z + y);
        Face(k, c + x - z - y, c + x + z - y, c + x + z + y, c + x - z + y);
        Face(k, c - x - z + y, c + x - z + y, c + x + z + y, c - x + z + y);
    }

    static void Quad(Skin k, Vector3 foot, Vector2 side, float w, float h, Vector2 facing)
    {
        var x = new Vector3(side.x, 0f, side.y) * (w * 0.5f);
        var a = foot + x;
        var b = foot - x;
        var f = new Vector3(facing.x, 0f, facing.y);
        if (Vector3.Dot(Vector3.Cross(b - a, Vector3.up), f) > 0f) (a, b) = (b, a);
        Face(k, a, b, b + Vector3.up * h, a + Vector3.up * h);
    }

    static void Face(Skin k, Vector3 a, Vector3 b, Vector3 c, Vector3 d)
    {
        int i = k.vertices.Count;
        k.vertices.Add(a); k.vertices.Add(b); k.vertices.Add(c); k.vertices.Add(d);
        k.triangles.Add(i); k.triangles.Add(i + 2); k.triangles.Add(i + 1);
        k.triangles.Add(i); k.triangles.Add(i + 3); k.triangles.Add(i + 2);
    }

    static void Tri(Skin k, Vector3 a, Vector3 b, Vector3 c)
    {
        int i = k.vertices.Count;
        k.vertices.Add(a); k.vertices.Add(b); k.vertices.Add(c);
        k.triangles.Add(i); k.triangles.Add(i + 2); k.triangles.Add(i + 1);
    }
}
