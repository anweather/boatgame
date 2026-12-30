using System;
using System.Collections.Generic;
using UnityEngine;

// Many meshes that each lie all over a place (a village merged by its looks, a mesh a paint) boxed by its squares (#1647): the engine leaves a mesh out of a picture only by its one box, and the eye always stands inside the village's, so with the houses all behind it every triangle of them was handed over, twice a frame. Here each mesh has a box for every square its triangles lie in, and is in the picture only while one of them is. Its triangles are put in the order of their squares round the place's middle, and that ring laid twice in a row (Ring), so that whichever way one looks what is seen of a mesh is one unbroken stretch of its list (602, Look): the widest stretch of the ring with nothing of the picture in it is left out. Plain, made on a worker.
public sealed class SquaresBoxed
{
    public const float Square = 6f, Slack = 0.5f;

    readonly Vector3[] lo, hi;
    readonly int[] from, starts, whole;
    readonly int[][] rings;

    public int Meshes => from.Length - 1;
    public int Boxes => lo.Length;

    public SquaresBoxed(IReadOnlyList<(Vector3[] at, int[] tris)> meshes, Vector3 middle)
    {
        List<Vector3> low = new(), high = new();
        var begins = new List<int>();
        from = new int[meshes.Count + 1];
        rings = new int[meshes.Count][];
        whole = new int[meshes.Count];
        for (int m = 0; m < meshes.Count; m++)
        {
            var (at, tris) = meshes[m];
            whole[m] = tris.Length;
            var ring = rings[m] = new int[tris.Length * 2];
            int n = 0;
            foreach (var own in Round(at, tris, middle))
            {
                begins.Add(n);
                Vector3 least = Vector3.one * float.MaxValue, most = Vector3.one * float.MinValue;
                foreach (int v in own)
                {
                    ring[n] = ring[n + tris.Length] = v;
                    n++;
                    least = Vector3.Min(least, at[v]);
                    most = Vector3.Max(most, at[v]);
                }
                low.Add(least - Vector3.one * Slack);
                high.Add(most + Vector3.one * Slack);
            }
            from[m + 1] = low.Count;
        }
        (lo, hi, starts) = (low.ToArray(), high.ToArray(), begins.ToArray());
    }

    static IEnumerable<List<int>> Round(Vector3[] at, int[] tris, Vector3 middle)
    {
        var by = new Dictionary<(int x, int z), List<int>>();
        for (int t = 0; t + 2 < tris.Length; t += 3)
        {
            var sum = at[tris[t]] + at[tris[t + 1]] + at[tris[t + 2]];
            var square = (Mathf.FloorToInt(sum.x / (3f * Square)), Mathf.FloorToInt(sum.z / (3f * Square)));
            if (!by.TryGetValue(square, out var own)) by[square] = own = new List<int>();
            for (int c = 0; c < 3; c++) own.Add(tris[t + c]);
        }
        var order = new List<(int x, int z)>(by.Keys);
        float Turn((int x, int z) s) => Mathf.Atan2((s.z + 0.5f) * Square - middle.z, (s.x + 0.5f) * Square - middle.x);
        order.Sort((a, b) => Turn(a) != Turn(b) ? Turn(a).CompareTo(Turn(b)) : a.x != b.x ? a.x - b.x : a.z - b.z);
        return order.ConvertAll(s => by[s]);
    }

    public int Whole(int mesh) => whole[mesh];

    public int[] Ring(int mesh) => rings[mesh];

    public void LetGo(int mesh) => rings[mesh] = null;

    public void Look(BoxesSeen by, Vector3 eye, (int from, int count)[] seen)
    {
        by.Look(eye, lo, hi, lo.Length);
        for (int m = 0; m < Meshes; m++) seen[m] = Stretch(by, m);
    }

    (int from, int count) Stretch(BoxesSeen by, int m)
    {
        int first = -1, till = 0, gapFrom = 0, gap = -1, all = whole[m];
        for (int k = from[m]; k < from[m + 1]; k++)
        {
            if (!by.InPicture[k]) continue;
            if (first < 0) first = starts[k];
            else if (starts[k] - till > gap) (gapFrom, gap) = (till, starts[k] - till);
            till = k + 1 < from[m + 1] ? starts[k + 1] : all;
        }
        if (first < 0) return (0, 0);
        int round = first + all - till;
        return round >= gap ? (first, till - first) : (gapFrom + gap, all - gap);
    }
}
