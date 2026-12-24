// The loose parts of a mesh that holds many things in one (#1647): its triangles joined wherever their corners lie in one place, whether or not they share them, so each stone of a hundred, each plank of a village, is told from the next and measured.
using System;
using System.Collections.Generic;
using UnityEngine;

public static class LooseParts
{
    public sealed class Part
    {
        public int[] tris;
        public Vector3 lo, hi;

        public float Size => Mathf.Max(hi.x - lo.x, Mathf.Max(hi.y - lo.y, hi.z - lo.z));
    }

    readonly struct Place : IEquatable<Place>
    {
        readonly int x, y, z;

        public Place(Vector3 p) => (x, y, z) = (Mathf.RoundToInt(p.x * 2048f), Mathf.RoundToInt(p.y * 2048f), Mathf.RoundToInt(p.z * 2048f));

        public bool Equals(Place o) => x == o.x && y == o.y && z == o.z;

        public override bool Equals(object o) => o is Place p && Equals(p);

        public override int GetHashCode() => unchecked((x * 73856093) ^ (y * 19349663) ^ (z * 83492791));
    }

    public static int[] Joined(IReadOnlyList<Vector3> at, out List<Vector3> points)
    {
        var known = new Dictionary<Place, int>(at.Count);
        var of = new int[at.Count];
        points = new List<Vector3>();
        for (int k = 0; k < of.Length; k++)
        {
            var place = new Place(at[k]);
            if (!known.TryGetValue(place, out of[k]))
            {
                known[place] = of[k] = points.Count;
                points.Add(at[k]);
            }
        }
        return of;
    }

    public static List<Part> Of(IReadOnlyList<Vector3> at, IReadOnlyList<int> tris)
    {
        var of = Joined(at, out var points);
        var over = new int[points.Count];
        for (int k = 0; k < over.Length; k++) over[k] = k;
        int Root(int k)
        {
            while (over[k] != k) k = over[k] = over[over[k]];
            return k;
        }
        for (int t = 0; t + 2 < tris.Count; t += 3)
        {
            int a = Root(of[tris[t]]);
            over[Root(of[tris[t + 1]])] = a;
            over[Root(of[tris[t + 2]])] = a;
        }
        var by = new Dictionary<int, List<int>>();
        var order = new List<List<int>>();
        for (int t = 0; t + 2 < tris.Count; t += 3)
        {
            int r = Root(of[tris[t]]);
            if (!by.TryGetValue(r, out var own))
            {
                by[r] = own = new List<int>();
                order.Add(own);
            }
            own.Add(tris[t]);
            own.Add(tris[t + 1]);
            own.Add(tris[t + 2]);
        }
        var parts = new List<Part>(order.Count);
        foreach (var own in order)
        {
            var part = new Part { tris = own.ToArray(), lo = at[own[0]], hi = at[own[0]] };
            foreach (int v in own)
            {
                part.lo = Vector3.Min(part.lo, at[v]);
                part.hi = Vector3.Max(part.hi, at[v]);
            }
            parts.Add(part);
        }
        return parts;
    }
}
