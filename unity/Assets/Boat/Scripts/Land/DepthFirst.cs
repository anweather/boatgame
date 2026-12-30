using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// What is solid of a place laid as depth alone before it is painted (582, SolidSquares, DepthFirst.shader): a village merged by its looks is painted a look at a time over all of it, so a floor was worked out, then the wall before it, then the post before that. A renderer a square, for whoever draws the place to hang and to leave out. A shape may also throw the shade of all it stands for in one draw (Thrown), with a way a corner as its looks have it. Not on Metal, whose cards sort what is solid themselves; -no-depth-first leaves it out, to compare.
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

    public static bool Here => Look(false) != null;

    public static MeshRenderer Hung(Transform on, SolidSquares.Square square, bool bothSides) => Hung(on, square.at, null, square.tris, bothSides, ShadowCastingMode.Off);

    public static MeshRenderer Laid(Transform on, List<Vector3> at, List<int> tris) => Hung(on, at, null, tris, false, ShadowCastingMode.Off);

    public static MeshRenderer Thrown(Transform on, List<Vector3> at, List<Vector3> ways, List<int> tris) => Hung(on, at, ways, tris, false, Pays ? ShadowCastingMode.On : ShadowCastingMode.ShadowsOnly);

    static MeshRenderer Hung(Transform on, List<Vector3> at, List<Vector3> ways, List<int> tris, bool bothSides, ShadowCastingMode shades)
    {
        if (Look(bothSides) is not { } look) return null;
        var mesh = new Mesh { name = Named, hideFlags = HideFlags.DontSave, indexFormat = at.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
        mesh.SetVertices(at);
        if (ways != null) mesh.SetNormals(ways);
        mesh.SetTriangles(tris, 0);
        mesh.UploadMeshData(true);
        var go = new GameObject(Named) { hideFlags = HideFlags.DontSave };
        go.transform.SetParent(on, false);
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        var drawn = go.AddComponent<MeshRenderer>();
        drawn.sharedMaterial = look;
        drawn.shadowCastingMode = shades;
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
