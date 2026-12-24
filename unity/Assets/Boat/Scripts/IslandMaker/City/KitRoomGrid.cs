using System.Collections.Generic;
using UnityEngine;

// A room as a grid of small squares (KitRoomPlan): which are floor, which are taken, how high each is clear, and which a body walks to from the door.
public static partial class KitRoomPlan
{
    sealed class Grid
    {
        public float x0, z0, floorY;
        public int nx, nz;
        public bool[] floor, room, keep, taken, walkable;
        public int[] near;
        public float[] clear;
        public int Index(int i, int j) => j * nx + i;
        public float X(int i) => x0 + (i + 0.5f) * Cell;
        public float Z(int j) => z0 + (j + 0.5f) * Cell;
        public int I(float x) => Mathf.FloorToInt((x - x0) / Cell);
        public int J(float z) => Mathf.FloorToInt((z - z0) / Cell);
        public bool In(int i, int j) => i >= 0 && j >= 0 && i < nx && j < nz;
    }

    public static bool InSolid(KitSolid s, Vector3 p)
    {
        var local = new Quaternion(-s.turn.x, -s.turn.y, -s.turn.z, s.turn.w) * (p - s.at);
        float hx = s.size.x * 0.5f, hy = s.size.y * 0.5f, hz = s.size.z * 0.5f;
        if (Mathf.Abs(local.y) > hy) return false;
        bool round = s.shape == SolidShape.Round || s.shape == SolidShape.Smooth || s.shape == SolidShape.Cone || s.shape == SolidShape.Dome || s.shape == SolidShape.RoundThatch;
        if (!round) return Mathf.Abs(local.x) <= hx && Mathf.Abs(local.z) <= hz;
        float u = local.x / Mathf.Max(hx, 1e-4f), v = local.z / Mathf.Max(hz, 1e-4f);
        return u * u + v * v <= 1f;
    }

    public static List<KitRoom> Walled(KitRecipe r)
    {
        var w = r.rooms.FindAll(q => q.walled);
        return w.Count > 0 ? w : new List<KitRoom>(r.rooms);
    }

    static Grid GridOf(KitRecipe r, List<int> dropped)
    {
        var walled = Walled(r);
        if (walled.Count == 0 || r.thresholds.Count == 0) return null;
        float floorY = walled[0].lo.y;
        float x0 = float.MaxValue, z0 = float.MaxValue, x1 = float.MinValue, z1 = float.MinValue;
        foreach (var q in walled)
        {
            x0 = Mathf.Min(x0, q.lo.x - FloorReach); z0 = Mathf.Min(z0, q.lo.z - FloorReach);
            x1 = Mathf.Max(x1, q.hi.x + FloorReach); z1 = Mathf.Max(z1, q.hi.z + FloorReach);
        }
        var g = new Grid { x0 = x0, z0 = z0, floorY = floorY, nx = Mathf.CeilToInt((x1 - x0) / Cell), nz = Mathf.CeilToInt((z1 - z0) / Cell) };
        int n = g.nx * g.nz;
        g.floor = new bool[n]; g.room = new bool[n]; g.keep = new bool[n]; g.taken = new bool[n]; g.walkable = new bool[n]; g.clear = new float[n]; g.near = new int[n];
        var floors = new List<KitSolid>();
        var gone = new HashSet<int>(dropped);
        var solids = new List<KitSolid>();
        foreach (var s in r.near) solids.Add(s);
        foreach (var s in r.within) solids.Add(s);
        for (int k = 0; k < r.inside.Count; k++) if (!gone.Contains(k)) solids.Add(r.inside[k]);
        var over = new List<KitSolid>();
        foreach (var s in solids)
        {
            s.Bounds(out var lo, out var hi);
            if (hi.y <= floorY + LowestFloor && hi.y >= floorY - 0.05f && s.part >= 0 && s.part < r.parts.Count && r.parts[s.part] == KitPart.Floor) floors.Add(s);
            else if (hi.y > floorY + LowestFloor && lo.y < floorY + Highest) over.Add(s);
        }
        MarkFloor(r, walled, g, floors);
        MarkClear(r, floorY, g, gone, over);
        return g;
    }

    static readonly List<(int di, int dj)> WalkerCells = Disc(Walker);

    static List<(int, int)> Disc(float radius)
    {
        var list = new List<(int, int)>();
        int n = Mathf.CeilToInt(radius / Cell);
        for (int dj = -n; dj <= n; dj++)
            for (int di = -n; di <= n; di++)
                if ((di * di + dj * dj) * Cell * Cell <= radius * radius) list.Add((di, dj));
        return list;
    }

    static bool[] Reached(Grid g, out int count) => Reached(g, out count, out _);

    static bool[] Reached(Grid g, out int count, out int walkable)
    {
        walkable = 0;
        for (int j = 0; j < g.nz; j++)
            for (int i = 0; i < g.nx; i++)
            {
                int k = g.Index(i, j);
                bool w = g.room[k] && g.near[k] == 0;
                g.walkable[k] = w;
                if (w) walkable++;
            }
        var seen = new bool[g.nx * g.nz];
        var todo = new Queue<int>();
        for (int j = 0; j < g.nz; j++)
            for (int i = 0; i < g.nx; i++)
            {
                int k = g.Index(i, j);
                if (g.walkable[k] && g.keep[k]) { seen[k] = true; todo.Enqueue(k); }
            }
        count = 0;
        while (todo.Count > 0)
        {
            int k = todo.Dequeue();
            count++;
            int i = k % g.nx, j = k / g.nx;
            foreach (var (a, b) in new[] { (i + 1, j), (i - 1, j), (i, j + 1), (i, j - 1) })
            {
                if (!g.In(a, b)) continue;
                int m = g.Index(a, b);
                if (seen[m] || !g.walkable[m]) continue;
                seen[m] = true;
                todo.Enqueue(m);
            }
        }
        return seen;
    }

    static bool ReachedNear(Grid g, bool[] seen, Vector3 p)
    {
        int ci = g.I(p.x), cj = g.J(p.z), n = Mathf.CeilToInt(UseReach / Cell);
        for (int dj = -n; dj <= n; dj++)
            for (int di = -n; di <= n; di++)
            {
                int a = ci + di, b = cj + dj;
                if (!g.In(a, b) || (di * di + dj * dj) * Cell * Cell > UseReach * UseReach) continue;
                if (seen[g.Index(a, b)]) return true;
            }
        return false;
    }

    static bool Fits(Grid g, int i0, int j0, int ni, int nj, float need, out int inRoom)
    {
        inRoom = 0;
        for (int j = j0; j < j0 + nj; j++)
            for (int i = i0; i < i0 + ni; i++)
            {
                int k = g.Index(i, j);
                if (!g.floor[k] || g.keep[k] || g.taken[k] || g.clear[k] < need) return false;
                if (g.room[k]) inRoom++;
            }
        return true;
    }

    static void Take(Grid g, int k, bool on)
    {
        if (g.taken[k] == on) return;
        g.taken[k] = on;
        int i = k % g.nx, j = k / g.nx;
        foreach (var (di, dj) in WalkerCells)
        {
            int a = i + di, b = j + dj;
            if (g.In(a, b)) g.near[g.Index(a, b)] += on ? 1 : -1;
        }
    }

    static void Mark(Grid g, int i0, int j0, int ni, int nj, bool on)
    {
        for (int j = j0; j < j0 + nj; j++)
            for (int i = i0; i < i0 + ni; i++) Take(g, g.Index(i, j), on);
    }
}
