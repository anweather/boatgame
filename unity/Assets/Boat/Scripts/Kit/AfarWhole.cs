using System;
using System.Collections.Generic;
using UnityEngine;

// A whole building as it is looked at to paint its shape from afar (#1766): its triangles, and what one shows at a point: its look's colour or its painting's there, its facing, and how dark it is indoors; a look at it is kept for the next shape painted from it (From).
public sealed class AfarWhole
{
    public readonly AfarSolid solid = new();
    public readonly Vector3 lo = Vector3.one * float.MaxValue, hi = Vector3.one * float.MinValue;
    readonly List<(KitMesh.Skin skin, KitPainting painting, Vector3 colour, float shade, int first)> skins = new();

    readonly List<(Vector3 toward, int dots, AfarView view)> looks = new();

    public AfarView From(Vector3 toward, int dots)
    {
        foreach (var look in looks)
            if (look.toward == toward && look.dots == dots) return look.view;
        var view = new AfarView(toward, lo, hi, dots).Draw(solid);
        looks.Add((toward, dots, view));
        return view;
    }

    public AfarWhole(KitMesh mesh, bool placeless = false)
    {
        foreach (var k in mesh.skins)
        {
            if (k.triangles.Count == 0) continue;
            int first = solid.at.Count;
            foreach (var v in k.vertices)
            {
                solid.at.Add(v);
                lo = Vector3.Min(lo, v);
                hi = Vector3.Max(hi, v);
            }
            foreach (int i in k.triangles) solid.triangles.Add(first + i);
            for (int i = 0; i < k.triangles.Count; i += 3) solid.owner.Add(skins.Count);
            skins.Add((k, k.Painted ? KitPaintings.Of(k.look) : null, placeless ? AfarLight.Times(Linear(KitMesh.ColourOf(KitMesh.Outdoors(k.look))), KitFirstDots.Of(k.look)) : Linear(KitMesh.ColourOf(KitMesh.Outdoors(k.look))), k.look.EndsWith(KitMesh.Indoors) ? KitMesh.ShadeOf(k.look) : 0f, first));
        }
    }

    public IEnumerable<List<int>> Looks(float least)
    {
        var by = new Dictionary<int, (List<int> triangles, float area)>();
        float all = 0f;
        for (int t = 0; t < solid.triangles.Count; t += 3)
        {
            int k = solid.owner[t / 3];
            if (skins[k].shade > 0f) continue;
            var (a, b, c) = solid.Corners(t);
            float area = Vector3.Cross(b - a, c - a).magnitude;
            all += area;
            if (!by.TryGetValue(k, out var of)) of = (new List<int>(), 0f);
            of.triangles.Add(t);
            by[k] = (of.triangles, of.area + area);
        }
        foreach (var of in by.Values)
            if (of.area > least * all) yield return of.triangles;
    }

    static Vector3 Linear(Color c)
    {
        var l = c.linear;
        return new Vector3(l.r, l.g, l.b);
    }

    public (Vector3 colour, Vector3 facing, float shade) At(int t, Vector3 shares)
    {
        var (skin, painting, colour, shade, first) = skins[solid.owner[t / 3]];
        int a = solid.triangles[t] - first, b = solid.triangles[t + 1] - first, c = solid.triangles[t + 2] - first;
        var facing = (skin.normals[a] * shares.x + skin.normals[b] * shares.y + skin.normals[c] * shares.z).normalized;
        if (painting == null) return (colour, facing, shade);
        var uv = skin.UvOf(a) * shares.x + skin.UvOf(b) * shares.y + skin.UvOf(c) * shares.z;
        return (Linear(painting.At(uv.x, uv.y)), facing, shade);
    }
}
