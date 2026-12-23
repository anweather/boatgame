using System.Collections.Generic;
using UnityEngine;

// The raft made a home, drawn over the game's own raft in play (#1656) behind -raft-made: every step at once, or as many as the number after the switch, to be looked at; what a crew has earned is not kept yet. Never compiled in Unity by its maker.
public static class RaftMadeShown
{
    const float DaysShown = 14f;
    const string Name = "Raft made";

    static readonly int CullId = Shader.PropertyToID("_Cull");
    static readonly Dictionary<string, Material> thin = new();

    public static void Draw(Transform look, BoatDesign design)
    {
        if (!RaftSteps.On || !design.awash || design.carved || design.rowers <= 0) return;
        var anchorsPost = look.Find("Anchor/Post");
        if (anchorsPost != null) anchorsPost.gameObject.SetActive(false);
        var root = KitDrawn.Root(look, Name);
        foreach (var (id, piece) in RaftMade.Over(RaftDressed.After(RaftSteps.Shown, DaysShown)).skins)
        {
            if (piece.triangles.Count == 0) continue;
            var go = new GameObject(id);
            go.transform.SetParent(root, false);
            var mesh = new Mesh { name = id };
            mesh.SetVertices(piece.vertices);
            mesh.SetNormals(piece.normals);
            mesh.SetUVs(0, piece.uvs);
            mesh.SetTriangles(piece.triangles, 0);
            mesh.RecalculateBounds();
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<MeshRenderer>().sharedMaterial = Painted(id);
        }
    }

    public static void Redraw(Boat boat, int steps)
    {
        RaftSteps.Shown = steps;
        foreach (var t in boat.GetComponentsInChildren<Transform>(true))
        {
            if (t.name != Name) continue;
            var look = t.parent;
            t.name = "Raft made before";
            Object.Destroy(t.gameObject);
            Draw(look, boat.design);
            return;
        }
    }

    static Material Painted(string id)
    {
        var own = KitDrawn.Material(id);
        if (own == null || !RaftSkins.SeenFromBothSides.Contains(id)) return own;
        if (thin.TryGetValue(id, out var made) && made != null) return made;
        made = new Material(own) { name = own.name + " from both sides" };
        made.SetFloat(CullId, 0f);
        return thin[id] = made;
    }
}
