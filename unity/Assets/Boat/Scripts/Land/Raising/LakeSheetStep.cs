using UnityEngine;
using UnityEngine.Rendering;

// The face of a planted isle's lakes in Unity (#1770, LakeSheet): one mesh, drawn by Boat/Lake Water over the river's own sheet while the island is shown and near enough for its water to be drawn.
public sealed partial class LakeSheetStep
{
    public sealed partial class Made
    {
        internal Mesh mesh;
    }

    Material look;

    public override void Raise(RaisedIsland island)
    {
        var g = island.Of<Made>();
        if (g.sheet == null || g.sheet.tris.Count == 0) return;
        if (look == null) look = Resources.Load<Material>("Lake water");
        g.mesh = new Mesh { name = "Lake water", hideFlags = HideFlags.DontSave, indexFormat = IndexFormat.UInt16 };
        g.mesh.SetVertices(g.sheet.at);
        g.mesh.SetUVs(0, g.sheet.water);
        g.mesh.SetTriangles(g.sheet.tris, 0);
        g.sheet = null;
    }

    public override void Draw(RaisedIsland island, Camera eye)
    {
        var g = island.Of<Made>();
        if (g.mesh == null || look == null || !island.shown || island.root == null) return;
        var from = eye.transform.position - island.root.transform.position;
        if (g.mesh.bounds.SqrDistance(from) < RiverNear.WaterWithin * RiverNear.WaterWithin) Graphics.DrawMesh(g.mesh, island.root.transform.localToWorldMatrix, look, 0, eye, 0, null, false, true);
    }

    public override void Drop(RaisedIsland island)
    {
        var g = island.Of<Made>();
        RaisedIsland.Destroy(g.mesh);
        g.mesh = null;
    }
}
