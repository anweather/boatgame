using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// What is solid of a place laid as depth alone before it is painted (582, SolidSquares, DepthFirst.shader): a village merged by its looks is painted a look at a time over all of it, so a floor was worked out, then the wall before it, then the post before that. A renderer a square, for whoever draws the place to hang and to leave out. Not on Metal, whose cards sort what is solid themselves; -no-depth-first leaves it out, to compare.
public static class DepthFirst
{
    public const string Off = "-no-depth-first", Named = "Depth first", Painted = "Boat/Kit";
    static readonly int CullId = Shader.PropertyToID("_Cull");
    static readonly Material[] looks = new Material[2];

    public static bool Pays => SystemInfo.graphicsDeviceType != GraphicsDeviceType.Metal && !CommandLine.Has(Off);

    public static bool Hides(Material look) => look != null && look.shader.name == Painted && look.renderQueue < (int)RenderQueue.AlphaTest && !look.IsKeywordEnabled("_ALPHATEST_ON") && !look.IsKeywordEnabled("_SURFACE_TYPE_TRANSPARENT");

    public static bool BothSides(Material look) => look.GetFloat(CullId) == (float)CullMode.Off;

    static Material Look(bool bothSides)
    {
        int side = bothSides ? 1 : 0;
        if (looks[side] == null && Resources.Load<Material>(Named) is { } from)
        {
            looks[side] = new Material(from) { name = Named, hideFlags = HideFlags.DontSave };
            looks[side].SetFloat(CullId, (float)(bothSides ? CullMode.Off : CullMode.Back));
        }
        return looks[side];
    }

    public static MeshRenderer Hung(Transform on, SolidSquares.Square square, bool bothSides)
    {
        if (Look(bothSides) is not { } look) return null;
        var mesh = new Mesh { name = Named, hideFlags = HideFlags.DontSave, indexFormat = square.at.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
        mesh.SetVertices(square.at);
        mesh.SetTriangles(square.tris, 0);
        mesh.UploadMeshData(true);
        var go = new GameObject(Named) { hideFlags = HideFlags.DontSave };
        go.transform.SetParent(on, false);
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        var drawn = go.AddComponent<MeshRenderer>();
        drawn.sharedMaterial = look;
        drawn.shadowCastingMode = ShadowCastingMode.Off;
        drawn.receiveShadows = false;
        return drawn;
    }

    public static void Drop(List<MeshRenderer> hung)
    {
        foreach (var r in hung)
        {
            if (r == null) continue;
            RaisedIsland.Destroy(r.GetComponent<MeshFilter>().sharedMesh);
            RaisedIsland.Destroy(r.gameObject);
        }
        hung.Clear();
    }
}
