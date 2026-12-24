using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The floors laid on a worked ground (WorkedGround), found by the square of ground they lie on.
public sealed partial class WorkedGround
{
    public const float FloorProud = 0.012f, FloorIn = 0.1f, FloorCell = 4f, WayHalf = 0.22f, WayReach = 0.55f, WayDark = 0.55f, FloorDamp = 0.08f;
    List<(Vector2[] line, float floor, float turning)> floors;
    Dictionary<long, List<int>> floorCells;

    static long FloorKey(int i, int j) => ((long)i << 32) ^ (uint)j;

    public float FloorUnder(float x, float z)
    {
        if (floorCells == null) Floors();
        if (!floorCells.TryGetValue(FloorKey(Mathf.FloorToInt(x / FloorCell), Mathf.FloorToInt(z / FloorCell)), out var near)) return float.NaN;
        var p = new Vector2(x, z);
        foreach (int k in near)
        {
            var (line, floor, turning) = floors[k];
            float out_ = float.MinValue;
            for (int i = 0; i < line.Length; i++)
            {
                var a = line[i];
                var e = line[(i + 1) % line.Length] - a;
                out_ = Mathf.Max(out_, -(e.x * (p.y - a.y) - e.y * (p.x - a.x)) / Mathf.Max(e.magnitude, 1e-4f) * turning);
            }
            if (out_ < -FloorIn) return floor;
        }
        return float.NaN;
    }

    void Floors()
    {
        var all = new List<(Vector2[] line, float floor, float turning)>();
        var cells = new Dictionary<long, List<int>>();
        foreach (var (line, floor) in floored(ground))
        {
            if (line.Length < 3) continue;
            int k = all.Count;
            all.Add((line, floor, Turning(line)));
            var lo = line.Aggregate(Vector2.Min);
            var hi = line.Aggregate(Vector2.Max);
            for (int i = Mathf.FloorToInt(lo.x / FloorCell); i <= Mathf.FloorToInt(hi.x / FloorCell); i++)
                for (int j = Mathf.FloorToInt(lo.y / FloorCell); j <= Mathf.FloorToInt(hi.y / FloorCell); j++)
                {
                    long key = FloorKey(i, j);
                    if (!cells.TryGetValue(key, out var list)) cells[key] = list = new List<int>();
                    list.Add(k);
                }
        }
        floors = all;
        System.Threading.Volatile.Write(ref floorCells, cells);
    }
}
