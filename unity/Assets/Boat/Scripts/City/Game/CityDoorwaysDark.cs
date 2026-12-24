using System.Collections.Generic;
using UnityEngine;

// The dark in a city's doorways seen from afar, where the leaves are not drawn: a flat square over each doorway, DarkIn inside its leaves (or its recipe's door where it has none), all one mesh.
public static class CityDoorwaysDark
{
    const float DarkIn = 0.03f;

    public static void Lay(CityIndoors indoors, Vector3 o, Transform parent, Shader dark)
    {
        if (dark == null) return;
        var verts = new List<Vector3>();
        var tris = new List<int>();
        foreach (var d in indoors.doorways) Fill(indoors.kits[d.kit], d, o, verts, tris);
        var mesh = new Mesh { name = "Doorways' dark", indexFormat = verts.Count > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16 };
        mesh.SetVertices(verts);
        mesh.SetTriangles(tris, 0);
        mesh.RecalculateBounds();
        var go = new GameObject("Doorways' dark from afar");
        go.transform.SetParent(parent, false);
        go.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        var r = go.AddComponent<MeshRenderer>();
        r.sharedMaterial = new Material(dark) { name = "Doorways' dark" };
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        r.receiveShadows = false;
    }

    static void Fill(CityIndoors.Kit k, CityIndoors.Doorway d, Vector3 o, List<Vector3> verts, List<int> tris)
    {
        float x0 = float.MaxValue, x1 = float.MinValue, y0 = float.MaxValue, y1 = float.MinValue, z = d.face;
        foreach (var l in d.leaves)
        {
            l.Bounds(0f, out var lo, out var hi);
            x0 = Mathf.Min(x0, lo.x); x1 = Mathf.Max(x1, hi.x); y0 = Mathf.Min(y0, lo.y); y1 = Mathf.Max(y1, hi.y); z = Mathf.Max(z, hi.z);
        }
        if (x0 > x1)
            foreach (var door in k.recipe.doors)
                if (Mathf.Abs(door.at.x - d.middle) < door.wide)
                {
                    x0 = door.at.x - door.wide * 0.5f; x1 = door.at.x + door.wide * 0.5f; y0 = door.at.y; y1 = door.at.y + door.high;
                }
        if (x0 > x1) return;
        z += DarkIn;
        Vector3 World(float x, float y)
        {
            var w = k.Placed(x, z);
            return new Vector3(w.x + o.x, k.corner.y + y, w.y + o.z);
        }
        int at = verts.Count;
        verts.Add(World(x0, y0));
        verts.Add(World(x1, y0));
        verts.Add(World(x1, y1));
        verts.Add(World(x0, y1));
        var n = Vector3.Cross(verts[at + 1] - verts[at], verts[at + 3] - verts[at]);
        var outward = new Vector3(k.Front.x, 0f, k.Front.y);
        if (Vector3.Dot(n, outward) > 0f) tris.AddRange(new[] { at, at + 1, at + 2, at, at + 2, at + 3 });
        else tris.AddRange(new[] { at, at + 2, at + 1, at, at + 3, at + 2 });
    }
}
