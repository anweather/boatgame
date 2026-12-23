using System.Collections.Generic;
using UnityEngine;

// The raft made a home, drawn over the game's own raft in play (#1656) behind -raft-made: every step at once, to be looked at; what a crew has earned is not kept yet. Her dressing is made once, on a worker beside the loading, and shared by every raft.
public static class RaftMadeShown
{
    const float DaysShown = 14f;

    static readonly int CullId = Shader.PropertyToID("_Cull");
    static readonly Dictionary<string, Material> thin = new();

    static readonly List<(string id, Mesh mesh)> laid = new();
    static System.Threading.Tasks.Task<RaftSkins> ahead;

    static RaftSkins Dressing() => RaftMade.Over(RaftDressed.After(RaftSteps.All.Length, DaysShown));

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Ahead()
    {
        if (RaftSteps.On) ahead = LowWork.Run(Dressing);
    }

    static List<(string id, Mesh mesh)> Laid()
    {
        if (laid.Count > 0 && laid[0].mesh != null) return laid;
        laid.Clear();
        foreach (var (id, piece) in (ahead ?? LowWork.Run(Dressing)).Result.skins)
        {
            if (piece.triangles.Count == 0) continue;
            var mesh = new Mesh { name = id };
            mesh.SetVertices(piece.vertices);
            mesh.SetNormals(piece.normals);
            mesh.SetUVs(0, piece.uvs);
            mesh.SetTriangles(piece.triangles, 0);
            mesh.RecalculateBounds();
            laid.Add((id, mesh));
        }
        return laid;
    }

    public static void Draw(Transform look, BoatDesign design)
    {
        if (!RaftSteps.On || !design.awash || design.carved || design.rowers <= 0) return;
        var anchorsPost = look.Find("Anchor/Post");
        if (anchorsPost != null) anchorsPost.gameObject.SetActive(false);
        var root = KitDrawn.Root(look, "Raft made");
        foreach (var (id, mesh) in Laid())
        {
            var go = new GameObject(id);
            go.transform.SetParent(root, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<MeshRenderer>().sharedMaterial = Painted(id);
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
