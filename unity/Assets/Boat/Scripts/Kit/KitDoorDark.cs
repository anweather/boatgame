using System.Collections.Generic;
using UnityEngine;

// The dark that stands in a building's doorways when its door leaves are not drawn (#477, C66): for each doorway a flat oblong just behind its leaves, facing the street, in the recipe's own frame; what the game lays over a city's doorways, and what a house seen from afar is painted with.
public static class KitDoorDark
{
    public const float DarkIn = 0.03f;

    public static IEnumerable<(int doorway, Vector3 lo, Vector3 hi)> Of(KitRecipe r)
    {
        if (r.role == BuildingRole.Furniture || r.Doorways == 0) yield break;
        var by = new SortedDictionary<int, (Vector3 lo, Vector3 hi)>();
        foreach (var l in r.Leaves)
        {
            l.Bounds(0f, out var lo, out var hi);
            hi.z = Mathf.Max(hi.z, l.face);
            by[l.doorway] = by.TryGetValue(l.doorway, out var with) ? (Vector3.Min(lo, with.lo), Vector3.Max(hi, with.hi)) : (lo, hi);
        }
        foreach (var d in by) yield return (d.Key, new Vector3(d.Value.lo.x, d.Value.lo.y, d.Value.hi.z + DarkIn), new Vector3(d.Value.hi.x, d.Value.hi.y, d.Value.hi.z + DarkIn));
    }

    public static void Lay(KitMesh into, KitRecipe r, Vector3 corner, bool mirrored = false)
    {
        foreach (var (_, from, to) in Of(r))
        {
            Vector3 lo = from, hi = to;
            if (mirrored) (lo.x, hi.x) = (r.frontage - to.x, r.frontage - from.x);
            var k = into.Of(CityLooks.Opening + KitMesh.Farthest + KitMesh.Indoors);
            int first = k.vertices.Count;
            foreach (var p in new[] { lo, new Vector3(lo.x, hi.y, lo.z), hi, new Vector3(hi.x, lo.y, hi.z) })
            {
                k.vertices.Add(corner + p);
                k.normals.Add(Vector3.back);
            }
            k.triangles.AddRange(new[] { first, first + 1, first + 2, first, first + 2, first + 3 });
        }
    }
}
