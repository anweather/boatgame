using System.Collections.Generic;
using UnityEngine;

// The dark in a city's doorways seen from afar, where the leaves are not drawn: a flat square over each doorway, just inside its leaves (KitDoorDark), all one mesh.
public static class CityDoorwaysDark
{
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
        foreach (var (doorway, lo, hi) in KitDoorDark.Of(k.recipe))
            if (doorway == d.of) Fill(k, lo, hi, o, verts, tris);
    }

    static void Fill(CityIndoors.Kit k, Vector3 lo, Vector3 hi, Vector3 o, List<Vector3> verts, List<int> tris)
    {
        Vector3 World(float x, float y)
        {
            var w = k.Placed(x, lo.z);
            return new Vector3(w.x + o.x, k.corner.y + y, w.y + o.z);
        }
        int at = verts.Count;
        verts.Add(World(lo.x, lo.y));
        verts.Add(World(hi.x, lo.y));
        verts.Add(World(hi.x, hi.y));
        verts.Add(World(lo.x, hi.y));
        var n = Vector3.Cross(verts[at + 1] - verts[at], verts[at + 3] - verts[at]);
        var outward = new Vector3(k.Front.x, 0f, k.Front.y);
        if (Vector3.Dot(n, outward) > 0f) tris.AddRange(new[] { at, at + 1, at + 2, at, at + 2, at + 3 });
        else tris.AddRange(new[] { at, at + 2, at + 1, at, at + 3, at + 2 });
    }
}
