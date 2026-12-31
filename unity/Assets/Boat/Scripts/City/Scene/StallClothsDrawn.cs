using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// The cloths over a city's stalls while it rains (#578), drawn: one small sheet a stall within Reach of the eye, in the kit's own cloth, laid anew only while the cloth is thrown on or taken off (StallCloth). With no rain nothing is made or drawn.
public sealed class StallClothsDrawn : IDisposable
{
    public const float Reach = 45f;

    readonly Dictionary<StallCloth, (Mesh mesh, float share)> sheets = new();
    readonly Vector3[] points = new Vector3[StallCloth.Points], both = new Vector3[StallCloth.Points * 2];
    Material look;
    RainFound of;

    public void Draw(ICityPeople people, Vector3 middle, Vector2 eye, int layer)
    {
        var found = people.Rained(out double from, out double until);
        if (found != of) Dispose();
        of = found;
        if (found == null) return;
        double world = people.World;
        foreach (var cloth in found.cloths)
        {
            float share = cloth.Share(world, from, until);
            if (share <= 0f || (cloth.at - eye).sqrMagnitude > Reach * Reach) continue;
            if (look == null) look = KitDrawn.Material(CityLooks.Cloth);
            if (look == null) return;
            var lit = new RenderParams(look) { shadowCastingMode = ShadowCastingMode.On, receiveShadows = true, layer = layer };
            Graphics.RenderMesh(lit, Sheet(cloth, share), 0, Matrix4x4.Translate(middle));
        }
    }

    Mesh Sheet(StallCloth cloth, float share)
    {
        bool had = sheets.TryGetValue(cloth, out var sheet);
        if (had && sheet.share == share) return sheet.mesh;
        var mesh = had ? sheet.mesh : new Mesh { name = "Cloth over a stall" };
        cloth.Lay(share, points);
        points.CopyTo(both, 0);
        points.CopyTo(both, StallCloth.Points);
        mesh.vertices = both;
        if (!had)
        {
            var square = new Vector2[both.Length];
            for (int i = 0; i < square.Length; i++) square[i] = new Vector2(i % StallCloth.Points % StallCloth.Across, i % StallCloth.Points / StallCloth.Across) * 0.18f;
            mesh.uv = square;
            mesh.triangles = StallCloth.Both();
        }
        mesh.RecalculateNormals();
        mesh.RecalculateTangents();
        mesh.RecalculateBounds();
        sheets[cloth] = (mesh, share);
        return mesh;
    }

    public void Dispose()
    {
        foreach (var (mesh, _) in sheets.Values) UnityEngine.Object.Destroy(mesh);
        sheets.Clear();
    }
}
