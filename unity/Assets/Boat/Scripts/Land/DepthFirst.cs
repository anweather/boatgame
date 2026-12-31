using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// What is solid of a place laid as depth alone before it is painted (582, SolidSquares, DepthFirst.shader): a village merged by its looks is painted a look at a time over all of it, so a floor was worked out, then the wall before it, then the post before that. A renderer a square, for whoever draws the place to hang and to leave out. A mesh that holds all its looks takes it as one material more over its own corners (WithNoShade, CastleDrawn). Not on Metal, whose cards sort what is solid themselves; -no-depth-first leaves it out, to compare.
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

    static Material shadeless;

    public static Material WithNoShade
    {
        get
        {
            if (shadeless != null || !Pays || Look(false) is not { } look) return shadeless;
            shadeless = new Material(look) { name = Named + ", no shade", hideFlags = HideFlags.DontSave };
            shadeless.SetShaderPassEnabled("ShadowCaster", false);
            return shadeless;
        }
    }

    public static MeshRenderer Hung(Transform on, SolidSquares.Square square, bool bothSides) => Hung(on, square.at, square.tris, bothSides);

    static MeshRenderer Hung(Transform on, List<Vector3> at, List<int> tris, bool bothSides)
    {
        if (Look(bothSides) is not { } look) return null;
        var mesh = new Mesh { name = Named, hideFlags = HideFlags.DontSave, indexFormat = at.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
        mesh.SetVertices(at);
        mesh.SetTriangles(tris, 0);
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
