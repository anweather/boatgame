using System.Collections.Generic;
using UnityEngine;

// A great city's paved streets handed to Unity (#1769, PavedStreets): the map of its stones a small texture read dot by dot, one material made from the one kept in Resources (so that a build has its form, cut stones with near depth) given the paving's numbers and the island's own earth and green, and each tile of the paving a mesh, its corners' distance to the edge and far look in the first texture coordinates and their place among the stones in the second. The texture and the material go with the city (PavingKept).
public sealed class CityPaved
{
    public const string Kept = "Paving cut";
    static readonly int StonesId = Shader.PropertyToID("_PavingStones");

    readonly Transform root;
    readonly PavedStreets paved;
    readonly (Color worn, Color lush) ground;
    Material material;

    public static readonly List<(Transform of, Vector3[] at, int[] triangles, Bounds box)> Measured = new();

    public CityPaved(Transform root, PavedStreets paved, (Color worn, Color lush) ground)
    {
        this.root = root;
        this.paved = paved;
        this.ground = ground;
    }

    public void Look()
    {
        var kept = Resources.Load<Material>(Kept);
        if (kept == null)
        {
            Debug.LogError("CITY no material " + Kept + " in Resources: its streets stay unpaved");
            return;
        }
        var stones = new Texture2D(paved.laid.wide, paved.laid.deep, TextureFormat.RGBA32, false, true) { name = "The streets' stones", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.DontSave };
        stones.SetPixelData(paved.laid.cells, 0);
        stones.Apply(false, true);
        material = new Material(kept) { name = "The streets' paving", hideFlags = HideFlags.DontSave };
        material.SetTexture(StonesId, stones);
        foreach (var (name, value) in paved.laid.Numbers(ground.worn.linear * 0.9f, ground.lush.linear * 0.85f)) material.SetVector(name, value);
        root.gameObject.AddComponent<PavingKept>().Keep(material, stones);
    }

    public void Draw(PavedStreets.Cut cut)
    {
        if (material == null) return;
        int n = cut.corners.Count;
        var at = new Vector3[n];
        var normals = new Vector3[n];
        List<Vector4> lies = new(n), way = new(n);
        for (int k = 0; k < n; k++)
        {
            at[k] = cut.corners[k].at;
            normals[k] = cut.corners[k].normal;
            lies.Add(cut.corners[k].lies);
            way.Add(cut.corners[k].way);
        }
        var go = new GameObject("City ground, flags");
        go.transform.SetParent(root, false);
        var mesh = new Mesh { name = go.name, indexFormat = n > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16 };
        mesh.SetVertices(at);
        mesh.SetNormals(normals);
        mesh.SetUVs(0, lies);
        mesh.SetUVs(1, way);
        mesh.SetTriangles(cut.triangles, 0);
        mesh.RecalculateBounds();
        if (CommandLine.Has("-city-walk-shots")) Measured.Add((go.transform, at, cut.triangles.ToArray(), mesh.bounds));
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        var r = go.AddComponent<MeshRenderer>();
        r.sharedMaterial = material;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
    }
}
