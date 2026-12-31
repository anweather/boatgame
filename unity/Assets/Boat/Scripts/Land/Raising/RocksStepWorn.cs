// The worn edges of an island's rocks near the eye (697) in Unity: the near shape of each square carries its edges, and only while the eye is within WornNear of the square does it wear the land's material with the word ROCK_WORN on; every other rock wears the land's own, in which none of it is compiled. At low detail none does.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public sealed partial class RocksStep
{
    public sealed partial class Made
    {
        public readonly List<(MeshRenderer drawn, bool near)> worn = new();
    }

    const string WornWord = "ROCK_WORN";

    static readonly VertexAttributeDescriptor[] NearLayout =
    {
        new(VertexAttribute.Position, VertexAttributeFormat.Float32, 3),
        new(VertexAttribute.Normal, VertexAttributeFormat.Float32, 3),
        new(VertexAttribute.Color, VertexAttributeFormat.Float32, 4),
        new(VertexAttribute.TexCoord1, VertexAttributeFormat.Float32, 4),
        new(VertexAttribute.TexCoord2, VertexAttributeFormat.Float16, 4),
        new(VertexAttribute.TexCoord3, VertexAttributeFormat.Float32, 4),
    };

    static readonly Dictionary<Material, Material> worns = new();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void WornBegins() => worns.Clear();

    static Material WornOf(Material land)
    {
        if (worns.TryGetValue(land, out var known) && known != null) return known;
        var worn = new Material(land) { name = land.name + ", worn rock", hideFlags = HideFlags.DontSave };
        worn.EnableKeyword(WornWord);
        return worns[land] = worn;
    }

    static Mesh Near(Level of)
    {
        const MeshUpdateFlags quick = MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontNotifyMeshUsers;
        var corners = NearRockCorner.Of(of, Mathf.FloatToHalf);
        var mesh = new Mesh { name = "Rocks", indexFormat = IndexFormat.UInt32, hideFlags = HideFlags.DontSave };
        mesh.SetVertexBufferParams(corners.Length, NearLayout);
        mesh.SetVertexBufferData(corners, 0, 0, corners.Length, 0, quick);
        mesh.SetIndexBufferParams(of.tris.Length, IndexFormat.UInt32);
        mesh.SetIndexBufferData(of.tris, 0, 0, of.tris.Length, quick | MeshUpdateFlags.DontRecalculateBounds);
        mesh.subMeshCount = 1;
        mesh.SetSubMesh(0, new SubMeshDescriptor(0, of.tris.Length, MeshTopology.Triangles), quick);
        mesh.RecalculateBounds();
        return mesh;
    }

    public override void Draw(RaisedIsland island, Camera eye)
    {
        var g = island.Of<Made>();
        if (eye == null || g.worn.Count == 0 || !island.shown) return;
        using var cost = Cost.Of("RocksStep.Draw");
        bool shows = UnderfootLook.Drawn(Settings.Detail);
        var at = eye.transform.position;
        var land = island.owner.material;
        for (int k = 0; k < g.worn.Count; k++)
        {
            var (drawn, was) = g.worn[k];
            if (drawn == null) continue;
            var bounds = drawn.bounds;
            bool near = shows && RockEdges.WornFrom(UnderfootNear.Away(at, bounds.min, bounds.max), was);
            if (near == was) continue;
            g.worn[k] = (drawn, near);
            drawn.sharedMaterial = near ? WornOf(land) : land;
        }
    }
}
