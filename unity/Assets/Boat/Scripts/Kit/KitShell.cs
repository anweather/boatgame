using System.Collections.Generic;
using UnityEngine;

// The walls a body is held by in a kit recipe's walled rooms (C59, the rule that every building is made to be entered): on a grid of Cell, the rooms (an open one too) and the thresholds are free; the rest of the building's footprint as its block draws it from the ground (a block that starts OnTheGround or higher, an awning, is no wall) (a box, prism or pyramid its rectangle, a cone, dome or round its ellipse) and a ring Thick round every walled room's cell is wall; the wall cells merged into boxes, each cut round any room or threshold it reaches into by part of a cell (C61: the part over it taken out, the rest kept, where trimming the whole box left a slit a walker passed), from Under below the floor to High over it, never so tall that a walker's look down from 3 m over its feet starts inside one, and Thick (0.4 m) or more through, so no step of a running walker (0.29 m at the longest frame) lands past one; a door's threshold (always through a street-side wall, along z) kept clear Past its ends; each room and threshold (from its door's face in) (an open room of a walled building too: its threshold's slab would else stand a step over its ground) also a floor slab FloorThick deep with its top at the room's floor, reaching FloorUnder under the walls round it so no crack is left between a wall's cells and the floor for a foot to drop into. In the plot's frame (x along the street, z back, y up); plain sums, the city's Unity half makes the colliders.
public static class KitShell
{
    public const float OnTheGround = 1f, FloorUnder = 0.15f, Cell = 0.1f, Thick = 0.4f, High = 2.2f, Under = 1.5f, FloorThick = 0.3f, Past = 0.6f;

    public readonly struct Box
    {
        public readonly Vector3 lo, hi;
        public readonly bool floor;

        public Box(Vector3 lo, Vector3 hi, bool floor)
        {
            this.lo = lo;
            this.hi = hi;
            this.floor = floor;
        }
    }

    public static List<Box> Of(KitRecipe r)
    {
        var boxes = new List<Box>();
        var walled = r.rooms.FindAll(x => x.walled);
        if (walled.Count == 0) return boxes;
        float floor = float.MaxValue;
        foreach (var q in walled) floor = Mathf.Min(floor, q.lo.y);
        var free = new List<KitRoom>(r.rooms);
        free.AddRange(r.thresholds);
        float x0 = float.MaxValue, x1 = float.MinValue, z0 = float.MaxValue, z1 = float.MinValue;
        void Take(float ax, float az, float bx, float bz)
        {
            x0 = Mathf.Min(x0, ax); z0 = Mathf.Min(z0, az);
            x1 = Mathf.Max(x1, bx); z1 = Mathf.Max(z1, bz);
        }
        foreach (var q in free) Take(q.lo.x, q.lo.z, q.hi.x, q.hi.z);
        foreach (var b in r.block)
        {
            b.Bounds(out var lo, out var hi);
            Take(lo.x, lo.z, hi.x, hi.z);
        }
        foreach (var q in r.besides) Take(q.lo.x, q.lo.z, q.hi.x, q.hi.z);
        x0 -= Thick + Cell; z0 -= Thick + Cell; x1 += Thick + Cell; z1 += Thick + Cell;
        int nx = Mathf.CeilToInt((x1 - x0) / Cell), nz = Mathf.CeilToInt((z1 - z0) / Cell);
        var isFree = new bool[nx, nz];
        var isWalled = new bool[nx, nz];
        var isWall = new bool[nx, nz];
        for (int i = 0; i < nx; i++)
            for (int j = 0; j < nz; j++)
            {
                float x = x0 + (i + 0.5f) * Cell, z = z0 + (j + 0.5f) * Cell;
                foreach (var q in free)
                    if (q.Holds(x, z)) { isFree[i, j] = true; break; }
                foreach (var q in walled)
                    if (q.Holds(x, z)) { isWalled[i, j] = true; break; }
            }
        int ring = Mathf.RoundToInt(Thick / Cell);
        for (int i = 0; i < nx; i++)
            for (int j = 0; j < nz; j++)
            {
                if (isFree[i, j]) continue;
                float x = x0 + (i + 0.5f) * Cell, z = z0 + (j + 0.5f) * Cell;
                bool wall = InFootprint(r, x, z);
                for (int di = -ring; di <= ring && !wall; di++)
                    for (int dj = -ring; dj <= ring && !wall; dj++)
                    {
                        int a = i + di, b = j + dj;
                        if (a >= 0 && b >= 0 && a < nx && b < nz && isWalled[a, b]) wall = true;
                    }
                isWall[i, j] = wall && !PastAThreshold(r, x, z);
            }
        var open = new Dictionary<(int, int), int>();
        for (int j = 0; j <= nz; j++)
        {
            var runs = new HashSet<(int, int)>();
            if (j < nz)
                for (int i = 0; i < nx; i++)
                {
                    if (!isWall[i, j]) continue;
                    int a = i;
                    while (i + 1 < nx && isWall[i + 1, j]) i++;
                    runs.Add((a, i));
                }
            foreach (var run in new List<(int, int)>(open.Keys))
            {
                if (runs.Contains(run)) continue;
                int from = open[run];
                var lo = new Vector3(x0 + run.Item1 * Cell, floor - Under, z0 + from * Cell);
                var hi = new Vector3(x0 + (run.Item2 + 1) * Cell, floor + High, z0 + j * Cell);
                var pieces = new List<(Vector3 lo, Vector3 hi)> { (lo, hi) };
                foreach (var q in free) pieces = Cut(pieces, q);
                foreach (var (a, b) in pieces)
                    if (b.x - a.x > 0.01f && b.z - a.z > 0.01f) boxes.Add(new Box(a, b, false));
                open.Remove(run);
            }
            foreach (var run in runs)
                if (!open.ContainsKey(run)) open[run] = j;
        }
        foreach (var q in r.rooms) boxes.Add(new Box(new Vector3(q.lo.x - FloorUnder, q.lo.y - FloorThick, q.lo.z - FloorUnder), new Vector3(q.hi.x + FloorUnder, q.lo.y, q.hi.z + FloorUnder), true));
        foreach (var q in r.thresholds) boxes.Add(new Box(new Vector3(q.lo.x - FloorUnder, q.lo.y - FloorThick, Mathf.Max(q.lo.z, q.Face)), new Vector3(q.hi.x + FloorUnder, q.lo.y, q.hi.z + FloorUnder), true));
        return boxes;
    }

    static List<(Vector3 lo, Vector3 hi)> Cut(List<(Vector3 lo, Vector3 hi)> pieces, KitRoom q)
    {
        var kept = new List<(Vector3 lo, Vector3 hi)>();
        foreach (var (lo, hi) in pieces)
        {
            if (Mathf.Min(hi.x, q.hi.x) <= Mathf.Max(lo.x, q.lo.x) || Mathf.Min(hi.z, q.hi.z) <= Mathf.Max(lo.z, q.lo.z))
            {
                kept.Add((lo, hi));
                continue;
            }
            if (lo.x < q.lo.x) kept.Add((lo, new Vector3(q.lo.x, hi.y, hi.z)));
            if (hi.x > q.hi.x) kept.Add((new Vector3(q.hi.x, lo.y, lo.z), hi));
            float ax = Mathf.Max(lo.x, q.lo.x), bx = Mathf.Min(hi.x, q.hi.x);
            if (lo.z < q.lo.z) kept.Add((new Vector3(ax, lo.y, lo.z), new Vector3(bx, hi.y, q.lo.z)));
            if (hi.z > q.hi.z) kept.Add((new Vector3(ax, lo.y, q.hi.z), new Vector3(bx, hi.y, hi.z)));
        }
        return kept;
    }

    static bool PastAThreshold(KitRecipe r, float x, float z)
    {
        foreach (var t in r.thresholds)
            if (x >= t.lo.x && x <= t.hi.x && z >= t.lo.z - Past && z <= t.hi.z + Past) return true;
        return false;
    }

    public static bool InFootprint(KitRecipe r, float x, float z)
    {
        foreach (var q in r.besides)
            if (q.Holds(x, z)) return true;
        foreach (var b in r.block)
        {
            b.Bounds(out var lo, out var hi);
            if (lo.y > OnTheGround || x < lo.x || x > hi.x || z < lo.z || z > hi.z) continue;
            bool round = b.shape == SolidShape.Cone || b.shape == SolidShape.Dome || b.shape == SolidShape.Round || b.shape == SolidShape.Smooth || b.shape == SolidShape.RoundThatch;
            if (!round) return true;
            float u = (x - (lo.x + hi.x) * 0.5f) / Mathf.Max(1e-3f, (hi.x - lo.x) * 0.5f), v = (z - (lo.z + hi.z) * 0.5f) / Mathf.Max(1e-3f, (hi.z - lo.z) * 0.5f);
            if (u * u + v * v <= 1f) return true;
        }
        return false;
    }

    public static bool Reached(KitRecipe r, KitRoom room)
    {
        var free = new List<KitRoom>(r.rooms);
        free.AddRange(r.thresholds);
        var seen = new HashSet<int>();
        var todo = new Queue<int>();
        for (int k = 0; k < r.thresholds.Count; k++)
        {
            todo.Enqueue(r.rooms.Count + k);
            seen.Add(r.rooms.Count + k);
        }
        while (todo.Count > 0)
        {
            int k = todo.Dequeue();
            for (int m = 0; m < free.Count; m++)
                if (!seen.Contains(m) && Touch(free[k], free[m]))
                {
                    seen.Add(m);
                    todo.Enqueue(m);
                }
        }
        int at = r.rooms.IndexOf(room);
        return at >= 0 && seen.Contains(at);
    }

    static bool Touch(KitRoom a, KitRoom b) => a.lo.x <= b.hi.x + 0.01f && b.lo.x <= a.hi.x + 0.01f && a.lo.z <= b.hi.z + 0.01f && b.lo.z <= a.hi.z + 0.01f
        && Mathf.Min(a.hi.x, b.hi.x) - Mathf.Max(a.lo.x, b.lo.x) + Mathf.Min(a.hi.z, b.hi.z) - Mathf.Max(a.lo.z, b.lo.z) > 0.3f;
}
