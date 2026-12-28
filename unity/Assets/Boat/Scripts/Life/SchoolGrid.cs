using System;
using UnityEngine;

// The fish of a school sorted in space (#1603): counted into cells side by side in memory, so each fish finds its true nearest few by looking only in the cells within a distance known to hold them (last step's nearest few, wherever they are now). The cells grow when the school is spread far, so their count stays small. It allocates nothing once warm. Plain C#, built in the core.
public sealed class SchoolGrid
{
    const int MostCells = 8192;

    int[] cellOf = Array.Empty<int>(), order = Array.Empty<int>(), start = Array.Empty<int>();
    Vector3[] sorted = Array.Empty<Vector3>();
    int ox, oy, oz, w, h, d;
    float cell;
    readonly int[] best;
    readonly float[] bestD;

    public int Found { get; private set; }

    public SchoolGrid(int most)
    {
        best = new int[most];
        bestD = new float[most];
    }

    public int this[int k] => best[k];

    public void Sort(Vector3[] at, int count, float cellSize)
    {
        if (cellOf.Length < count)
        {
            cellOf = new int[count];
            order = new int[count];
            sorted = new Vector3[count];
        }
        Vector3 lo = at[0], hi = at[0];
        for (int i = 1; i < count; i++)
        {
            lo = Vector3.Min(lo, at[i]);
            hi = Vector3.Max(hi, at[i]);
        }
        cell = cellSize;
        while (true)
        {
            ox = Mathf.FloorToInt(lo.x / cell); oy = Mathf.FloorToInt(lo.y / cell); oz = Mathf.FloorToInt(lo.z / cell);
            w = Mathf.FloorToInt(hi.x / cell) - ox + 1;
            h = Mathf.FloorToInt(hi.y / cell) - oy + 1;
            d = Mathf.FloorToInt(hi.z / cell) - oz + 1;
            if ((long)w * h * d <= MostCells) break;
            cell *= 2f;
        }
        int cells = w * h * d;
        if (start.Length < cells + 1) start = new int[Math.Max(cells + 1, start.Length * 2)];
        Array.Clear(start, 0, cells + 1);
        for (int i = 0; i < count; i++)
        {
            cellOf[i] = Mathf.FloorToInt(at[i].x / cell) - ox + (Mathf.FloorToInt(at[i].y / cell) - oy) * w + (Mathf.FloorToInt(at[i].z / cell) - oz) * w * h;
            int next = cellOf[i] + 1;
            start[next] += 1;
        }
        for (int c = 0; c < cells; c++) start[c + 1] += start[c];
        for (int i = 0; i < count; i++)
        {
            int c = cellOf[i], place = start[c];
            start[c] = place + 1;
            order[place] = i;
            sorted[place] = at[i];
        }
        for (int c = cells; c > 0; c--) start[c] = start[c - 1];
        start[0] = 0;
    }

    public void Nearest(Vector3 p, int self, float sqrWithin)
    {
        int most = best.Length, found = 0;
        float px = p.x, py = p.y, pz = p.z, furthest = sqrWithin, reach = Mathf.Min(Mathf.Sqrt(sqrWithin), MostCells * cell);
        int x0 = Math.Max(Mathf.FloorToInt((px - reach) / cell) - ox, 0), x1 = Math.Min(Mathf.FloorToInt((px + reach) / cell) - ox, w - 1);
        int y0 = Math.Max(Mathf.FloorToInt((py - reach) / cell) - oy, 0), y1 = Math.Min(Mathf.FloorToInt((py + reach) / cell) - oy, h - 1);
        int z0 = Math.Max(Mathf.FloorToInt((pz - reach) / cell) - oz, 0), z1 = Math.Min(Mathf.FloorToInt((pz + reach) / cell) - oz, d - 1);
        for (int z = z0; z <= z1; z++)
            for (int y = y0; y <= y1; y++)
            {
                int row = (y + z * h) * w, to = start[row + x1 + 1];
                for (int j = start[row + x0]; j < to; j++)
                {
                    ref readonly var q = ref sorted[j];
                    float x = q.x - px, up = q.y - py, on = q.z - pz, dd = x * x + up * up + on * on;
                    if (dd >= furthest) continue;
                    int o = order[j];
                    if (o == self) continue;
                    int m = found < most ? found++ : most - 1;
                    for (; m > 0 && bestD[m - 1] > dd; m--)
                    {
                        best[m] = best[m - 1];
                        bestD[m] = bestD[m - 1];
                    }
                    best[m] = o;
                    bestD[m] = dd;
                    if (found == most) furthest = bestD[most - 1];
                }
            }
        Found = found;
    }
}
