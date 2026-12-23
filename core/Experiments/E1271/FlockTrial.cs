// The trial steering for a roost up in alarm, in the bodies: each bird keeps apart from its nearest seven (found by count, whatever the distance), matches their heading and speed, keeps its pace, is pulled weakly to where the seed says and flies from a hawk near it, mixed with today's steering by how strong the alarm is where it flies. Later rounds also hold it to the flock's own middle, have it leave away from the coming hawk and fly nearly level with the flock.
using System;
using UnityEngine;

public sealed class FlockRules
{
    public string name;
    public int nearest = 7;
    public float apart = 4.5f, apartPush = 9f, match = 3f, pace = 1.2f, keepPace = 1.5f, most = 40f;
    public float pull = 0.3f, pullAtMost = 8f, hold = 0f, holdAtMost = 12f, flat = 0f;
    public float fright = 22f, frightWithin = 40f, leave = 0f, leaveWithin = 120f;
    public bool toOwnRing = true, sooner = false, grid = true;
}

public sealed class FlockTrial
{
    readonly FlockRules r;
    readonly Vector3[] at, going;
    readonly NeighbourGrid grid;
    readonly int[] slot, best;
    readonly float[] bestD;
    int gathered, found;
    Vector3 middle;

    public FlockTrial(FlockRules rules, int count)
    {
        r = rules;
        at = new Vector3[count];
        going = new Vector3[count];
        slot = new int[count];
        best = new int[rules.nearest];
        bestD = new float[rules.nearest];
        grid = new NeighbourGrid(rules.nearest);
    }

    public static float Near(Vector3 at, Vector3 roost) => Mathf.SmoothStep(0f, 1f, (260f - new Vector2(at.x - roost.x, at.z - roost.z).magnitude) / 220f);

    public void Gather(Vector3[] birds, Vector3[] speeds, bool[] sits, float[] taken)
    {
        gathered = 0;
        middle = Vector3.zero;
        for (int i = 0; i < birds.Length; i++)
        {
            slot[i] = -1;
            if (sits[i] || taken[i] > 0f) continue;
            slot[i] = gathered;
            at[gathered] = birds[i];
            going[gathered++] = speeds[i];
            middle += birds[i];
        }
        if (gathered == 0) return;
        middle /= gathered;
        if (r.grid) grid.Sort(at, gathered, r.apart);
    }

    void Nearest(int self)
    {
        if (r.grid)
        {
            found = grid.Nearest(at, self, best, bestD);
            return;
        }
        found = 0;
        for (int j = 0; j < gathered; j++)
            if (j != self) found = NeighbourGrid.Keep(best, bestD, found, j, (at[j] - at[self]).sqrMagnitude);
    }

    public Vector3 Push(int bird, Vector3 today, Vector3 plan, Vector3 roost, float alarm, Vector3 hawk, bool hawkScares, BirdKind kind)
    {
        int self = slot[bird];
        if (self < 0) return today;
        var p = at[self];
        var v = going[self];
        float share = alarm * Near(p, roost);
        if (share <= 0f) return today;
        if (r.sooner) share = 1f - (1f - share) * (1f - share);
        Nearest(self);
        var push = Vector3.zero;
        var way = Vector3.zero;
        for (int k = 0; k < found; k++)
        {
            way += going[best[k]];
            if (bestD[k] >= r.apart * r.apart || bestD[k] < 1e-4f) continue;
            float d = Mathf.Sqrt(bestD[k]);
            push += (p - at[best[k]]) * (r.apartPush * (1f - d / r.apart) / d);
        }
        if (found > 0) push += (way * (1f / found) - v) * r.match;
        push += Vector3.ClampMagnitude(((r.toOwnRing ? plan : roost) - p) * r.pull, r.pullAtMost);
        push += Vector3.ClampMagnitude((middle - p) * r.hold, r.holdAtMost);
        float speed = v.magnitude;
        if (speed > 1e-3f) push += v * ((kind.speed * r.pace - speed) / speed * r.keepPace);
        if (hawkScares) push += From(hawk, p, r.fright, r.frightWithin);
        if (r.leave > 0f) push += From(hawk, roost, r.leave, r.leaveWithin);
        push.y = r.flat > 0f ? (Mathf.Clamp((Mathf.Lerp(plan.y, middle.y, r.flat) - p.y) * 0.9f, -kind.speed, kind.speed) - v.y) * 2.4f : today.y;
        return Vector3.Lerp(today, Vector3.ClampMagnitude(push, r.most), share);
    }

    static Vector3 From(Vector3 hawk, Vector3 p, float push, float within)
    {
        var d = p - hawk;
        float away = d.magnitude;
        return away < within && away > 0.1f ? d * (push * (1f - away / within) / away) : Vector3.zero;
    }
}

public sealed class NeighbourGrid
{
    int[] cellOf = Array.Empty<int>(), order = Array.Empty<int>(), start = Array.Empty<int>();
    int ox, oy, oz, w, h, d, count;
    float cell;
    readonly int most;

    public NeighbourGrid(int most) => this.most = most;

    public static int Keep(int[] best, float[] bestD, int found, int who, float away)
    {
        int most = best.Length;
        if (found == most && away >= bestD[most - 1]) return found;
        int m = found < most ? found++ : most - 1;
        while (m > 0 && bestD[m - 1] > away)
        {
            best[m] = best[m - 1];
            bestD[m] = bestD[m - 1];
            m--;
        }
        best[m] = who;
        bestD[m] = away;
        return found;
    }

    public void Sort(Vector3[] at, int n, float cellSize)
    {
        count = n;
        cell = cellSize;
        if (cellOf.Length < count)
        {
            cellOf = new int[count];
            order = new int[count];
        }
        int x0 = int.MaxValue, y0 = int.MaxValue, z0 = int.MaxValue, x1 = int.MinValue, y1 = int.MinValue, z1 = int.MinValue;
        for (int i = 0; i < count; i++)
        {
            int cx = Mathf.FloorToInt(at[i].x / cell), cy = Mathf.FloorToInt(at[i].y / cell), cz = Mathf.FloorToInt(at[i].z / cell);
            x0 = Math.Min(x0, cx); y0 = Math.Min(y0, cy); z0 = Math.Min(z0, cz);
            x1 = Math.Max(x1, cx); y1 = Math.Max(y1, cy); z1 = Math.Max(z1, cz);
        }
        if ((long)(x1 - x0 + 1) * (y1 - y0 + 1) * (z1 - z0 + 1) > 4096)
        {
            Sort(at, n, cellSize * 2f);
            return;
        }
        ox = x0; oy = y0; oz = z0;
        w = x1 - x0 + 1; h = y1 - y0 + 1; d = z1 - z0 + 1;
        int cells = w * h * d;
        if (start.Length < cells + 1) start = new int[Math.Max(cells + 1, start.Length * 2)];
        Array.Clear(start, 0, cells + 1);
        for (int i = 0; i < count; i++)
        {
            cellOf[i] = (Mathf.FloorToInt(at[i].x / cell) - ox) + (Mathf.FloorToInt(at[i].y / cell) - oy) * w + (Mathf.FloorToInt(at[i].z / cell) - oz) * w * h;
            start[cellOf[i] + 1]++;
        }
        for (int c = 0; c < cells; c++) start[c + 1] += start[c];
        for (int i = 0; i < count; i++) order[start[cellOf[i]]++] = i;
        for (int c = cells; c > 0; c--) start[c] = start[c - 1];
        start[0] = 0;
    }

    public int Nearest(Vector3[] at, int self, int[] best, float[] bestD)
    {
        var p = at[self];
        int cx = Mathf.FloorToInt(p.x / cell) - ox, cy = Mathf.FloorToInt(p.y / cell) - oy, cz = Mathf.FloorToInt(p.z / cell) - oz;
        for (int ring = 1; ; ring++)
        {
            int found = 0;
            for (int z = Math.Max(cz - ring, 0); z <= Math.Min(cz + ring, d - 1); z++)
                for (int y = Math.Max(cy - ring, 0); y <= Math.Min(cy + ring, h - 1); y++)
                {
                    int row = y * w + z * w * h;
                    int from = start[row + Math.Max(cx - ring, 0)], to = start[row + Math.Min(cx + ring, w - 1) + 1];
                    for (int j = from; j < to; j++)
                        if (order[j] != self) found = Keep(best, bestD, found, order[j], (at[order[j]] - p).sqrMagnitude);
                }
            bool all = cx - ring <= 0 && cy - ring <= 0 && cz - ring <= 0 && cx + ring >= w - 1 && cy + ring >= h - 1 && cz + ring >= d - 1;
            if (all || (found == most && bestD[most - 1] <= ring * ring * cell * cell)) return found;
        }
    }
}
