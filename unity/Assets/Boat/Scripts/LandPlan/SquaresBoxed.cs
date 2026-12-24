using System.Collections.Generic;
using UnityEngine;

// Many meshes that each lie all over a place (a village merged by its looks, a mesh a paint) boxed by its squares (#1647): the engine leaves a mesh out of a picture only by its one box, and the eye always stands inside the village's, so with the houses all behind it every triangle of them was handed over, twice a frame. Here each mesh has a box for every square its triangles lie in, and is in the picture only while one of them is. Plain, made on a worker.
public sealed class SquaresBoxed
{
    public const float Square = 12f, Slack = 0.5f;

    readonly Vector3[] lo, hi;
    readonly int[] from;

    public int Meshes => from.Length - 1;
    public int Boxes => lo.Length;

    public SquaresBoxed(IReadOnlyList<(Vector3[] at, int[] tris)> meshes)
    {
        List<Vector3> low = new(), high = new();
        from = new int[meshes.Count + 1];
        var known = new Dictionary<(int, int), int>();
        for (int m = 0; m < meshes.Count; m++)
        {
            known.Clear();
            var (at, tris) = meshes[m];
            for (int t = 0; t + 2 < tris.Length; t += 3)
            {
                Vector3 a = at[tris[t]], b = at[tris[t + 1]], c = at[tris[t + 2]];
                var square = (Mathf.FloorToInt((a.x + b.x + c.x) / (3f * Square)), Mathf.FloorToInt((a.z + b.z + c.z) / (3f * Square)));
                Vector3 least = Vector3.Min(a, Vector3.Min(b, c)), most = Vector3.Max(a, Vector3.Max(b, c));
                if (!known.TryGetValue(square, out int k))
                {
                    known[square] = low.Count;
                    low.Add(least);
                    high.Add(most);
                    continue;
                }
                low[k] = Vector3.Min(low[k], least);
                high[k] = Vector3.Max(high[k], most);
            }
            from[m + 1] = low.Count;
        }
        lo = low.ToArray();
        hi = high.ToArray();
        for (int k = 0; k < lo.Length; k++)
        {
            lo[k] -= Vector3.one * Slack;
            hi[k] += Vector3.one * Slack;
        }
    }

    public void Look(BoxesSeen by, Vector3 eye, bool[] inPicture)
    {
        by.Look(eye, lo, hi, lo.Length);
        for (int m = 0; m < Meshes; m++)
        {
            bool any = false;
            for (int k = from[m]; k < from[m + 1] && !any; k++) any = by.InPicture[k];
            inPicture[m] = any;
        }
    }
}
