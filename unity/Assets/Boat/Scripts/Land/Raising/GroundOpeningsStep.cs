using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// An island's openings raised (brief 407): each patch of finer ground a mesh of its own beside the island's ground, drawn with the ground's material and stood on, so a cave's mouth is as wide for the feet as it is for the eye.
public sealed partial class GroundOpeningsStep : RaisingStep
{
    public sealed partial class Made
    {
        public Mesh[] meshes;
    }

    public override IEnumerable RaiseInParts(RaisedIsland island)
    {
        var g = island.Of<Made>();
        if (g.patches == null) yield break;
        g.meshes = new Mesh[g.patches.Count];
        for (int k = 0; k < g.meshes.Length; k++)
        {
            var p = g.patches[k];
            var mesh = g.meshes[k] = RaisedIsland.MakeMesh("Ground, " + p.name, p.verts, p.normals, p.colors, p.tris);
            mesh.SetUVs(1, g.looks[k]);
            mesh.SetUVs(2, g.overs[k]);
            mesh.RecalculateBounds();
            island.near.Add(RaisedIsland.Part(island.root.transform, "Ground, " + p.name, mesh, FaceShown.Land(island)));
            yield return null;
        }
        g.looks = g.overs = null;
    }

    public override IEnumerable<Mesh> Solids(RaisedIsland island) => island.Of<Made>().meshes ?? System.Array.Empty<Mesh>();

    public override IEnumerable CollideInParts(RaisedIsland island)
    {
        if (island.Of<Made>().meshes is not { } meshes) yield break;
        var on = new GameObject("Ground at the openings, solid") { hideFlags = HideFlags.DontSave | HideFlags.NotEditable };
        on.transform.SetParent(island.root.transform, false);
        foreach (var mesh in meshes)
        {
            var c = on.AddComponent<MeshCollider>();
            c.sharedMesh = mesh;
            island.colliders.Add(c);
            yield return null;
        }
    }

    public override void Drop(RaisedIsland island)
    {
        if (island.Of<Made>().meshes is not { } meshes) return;
        foreach (var mesh in meshes) RaisedIsland.Destroy(mesh);
    }
}
