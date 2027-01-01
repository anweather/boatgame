// A stone cut out of a box by planes (667): its flat faces, each a ring of corners seen from outside, for RockForm.
using System.Collections.Generic;
using UnityEngine;

sealed class HewnFace
{
    public readonly List<Vector3> rim;
    public bool whole;

    public HewnFace(List<Vector3> rim) => this.rim = rim;

    public int Triangles => whole && rim.Count > 3 ? rim.Count : rim.Count - 2;

    public static Vector3 Mean(List<Vector3> of)
    {
        var sum = Vector3.zero;
        foreach (var p in of) sum += p;
        return sum / of.Count;
    }

    public float Area
    {
        get
        {
            var sum = Vector3.zero;
            for (int k = 1; k + 1 < rim.Count; k++) sum += Vector3.Cross(rim[k] - rim[0], rim[k + 1] - rim[0]);
            return sum.magnitude;
        }
    }
}

sealed class HewnStone
{
    public readonly List<HewnFace> faces = new();
    readonly List<Vector3> kept = new(16), lid = new(16);

    public HewnStone(float x, float z, float from, float to)
    {
        Vector3 P(int k) => new((k & 1) == 0 ? -x : x, (k & 2) == 0 ? from : to, (k & 4) == 0 ? -z : z);
        foreach (var f in new[] { new[] { 0, 4, 6, 2 }, new[] { 1, 3, 7, 5 }, new[] { 2, 6, 7, 3 }, new[] { 0, 1, 5, 4 }, new[] { 0, 2, 3, 1 }, new[] { 4, 5, 7, 6 } }) faces.Add(new HewnFace(new List<Vector3> { P(f[0]), P(f[1]), P(f[2]), P(f[3]) }));
    }

    public void By(Vector3 way, float off)
    {
        way = way.normalized;
        const float near = 1e-4f;
        lid.Clear();
        for (int f = faces.Count - 1; f >= 0; f--)
        {
            var rim = faces[f].rim;
            kept.Clear();
            for (int k = 0; k < rim.Count; k++)
            {
                Vector3 a = rim[k], b = rim[(k + 1) % rim.Count];
                float da = Vector3.Dot(way, a) - off, db = Vector3.Dot(way, b) - off;
                if (da <= near) kept.Add(a);
                if (da > near && db < -near || da < -near && db > near) kept.Add(da < 0f ? Vector3.Lerp(a, b, da / (da - db)) : Vector3.Lerp(b, a, db / (db - da)));
            }
            Close(kept);
            if (kept.Count < 3)
            {
                faces.RemoveAt(f);
                continue;
            }
            rim.Clear();
            rim.AddRange(kept);
            foreach (var p in kept)
                if (Mathf.Abs(Vector3.Dot(way, p) - off) < near * 4f && !Has(lid, p)) lid.Add(p);
        }
        if (lid.Count < 3) return;
        var middle = HewnFace.Mean(lid);
        var side = Vector3.Cross(way, Mathf.Abs(way.y) < 0.9f ? Vector3.up : Vector3.right).normalized;
        var up = Vector3.Cross(way, side);
        lid.Sort((p, q) => Mathf.Atan2(Vector3.Dot(p - middle, up), Vector3.Dot(p - middle, side)).CompareTo(Mathf.Atan2(Vector3.Dot(q - middle, up), Vector3.Dot(q - middle, side))));
        var face = new HewnFace(new List<Vector3>(lid));
        if (Vector3.Dot(Vector3.Cross(lid[1] - lid[0], lid[2] - lid[0]), way) < 0f) face.rim.Reverse();
        faces.Add(face);
    }

    static bool Has(List<Vector3> corners, Vector3 p)
    {
        foreach (var q in corners)
            if ((q - p).sqrMagnitude < 1e-6f) return true;
        return false;
    }

    public static void Close(List<Vector3> rim)
    {
        for (int k = rim.Count - 1; k >= 0 && rim.Count > 0; k--)
            if (rim.Count > 1 && (rim[k] - rim[(k + 1) % rim.Count]).sqrMagnitude < 1e-6f) rim.RemoveAt(k);
    }

    public void Moved(System.Func<Vector3, Vector3> by)
    {
        foreach (var f in faces)
            for (int k = 0; k < f.rim.Count; k++) f.rim[k] = by(f.rim[k]);
    }
}
