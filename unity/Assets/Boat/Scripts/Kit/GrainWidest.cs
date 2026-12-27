using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// A mesh's skins given their stuff's picture where it shows most (KitGrain): the widest looks, so many and no narrower than a share of the whole, each a draw of its own; the rest stay in one plain colour and one draw.
public static class GrainWidest
{
    public static void Laid(List<KitMesh.Skin> skins, float least, int most)
    {
        var wide = skins.Select(Area).ToArray();
        float all = wide.Sum();
        foreach (int i in Enumerable.Range(0, skins.Count).Where(i => wide[i] >= least * all && KitGrain.StuffOf(skins[i].look) != null).OrderByDescending(i => wide[i]).Take(most).ToList()) skins[i] = KitGrain.Laid(skins[i]);
    }

    static float Area(KitMesh.Skin k)
    {
        float sum = 0f;
        for (int t = 0; t + 2 < k.triangles.Count; t += 3)
        {
            var a = k.vertices[k.triangles[t]];
            sum += 0.5f * Vector3.Cross(k.vertices[k.triangles[t + 1]] - a, k.vertices[k.triangles[t + 2]] - a).magnitude;
        }
        return sum;
    }
}
