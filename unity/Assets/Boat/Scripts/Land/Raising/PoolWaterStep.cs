using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

// The water of an island of pools in Unity (brief 419): a mesh a square of the island, raised one a frame, drawn while the island itself is; and the level of the basin one stands in, for whoever wades there (Water). With no such island near by nothing is looked up and nothing drawn.
public sealed partial class PoolWaterStep
{
    public sealed partial class Made
    {
        internal Mesh[] meshes;
    }

    public const float DrawnWithin = 4000f;

    static readonly VertexAttributeDescriptor[] Layout = { new(VertexAttribute.Position, VertexAttributeFormat.Float32, 3), new(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, 2) };

    static readonly PoolWaterStep step = System.Linq.Enumerable.First(System.Linq.Enumerable.OfType<PoolWaterStep>(All));

    RaisedIsland near;
    Material look;

    public override void Begin(Islands islands)
    {
        if (IslandWorld.Current.PoolsFrom == null || look != null) return;
        look = Resources.Load<Material>("Pool water");
    }

    public override IEnumerable RaiseInParts(RaisedIsland island)
    {
        var g = island.Of<Made>();
        if (g.waters == null) yield break;
        g.meshes = new Mesh[g.waters.Count];
        for (int k = 0; k < g.meshes.Length; k++)
        {
            var piece = g.waters[k];
            var mesh = new Mesh { name = "Pool water", hideFlags = HideFlags.DontSave, indexFormat = IndexFormat.UInt32 };
            mesh.SetVertexBufferParams(piece.corners.Length, Layout);
            mesh.SetVertexBufferData(piece.corners, 0, 0, piece.corners.Length);
            mesh.SetTriangles(piece.tris, 0, false);
            mesh.bounds = new Bounds((piece.lo + piece.hi) * 0.5f, piece.hi - piece.lo + Vector3.one * 0.2f);
            g.meshes[k] = mesh;
            yield return null;
        }
        g.waters = null;
        near = island;
    }

    public override void EveryFrame(Islands islands)
    {
        if (IslandWorld.Current.PoolsFrom == null) return;
        using var cost = Cost.Of("PoolWaterStep.EveryFrame");
        near = null;
        if (Crews.Here is not { } me) return;
        foreach (var island in islands.Raised)
        {
            if (island.Of<Made>().rock == null || island.root == null) continue;
            var off = me.transform.position - island.root.transform.position;
            if (new Vector2(off.x, off.z).magnitude < island.plan.half) near = island;
        }
    }

    public static bool Water(Vector3 at, out float level) => step.WaterNear(at, out level);

    bool WaterNear(Vector3 at, out float level)
    {
        level = -1000f;
        if (near == null || near.root == null) return false;
        var root = near.root.transform.position;
        if (!near.Of<Made>().rock.WaterAt(at - root, out level)) return false;
        level += root.y;
        return true;
    }

    public override void Draw(RaisedIsland island, Camera eye)
    {
        var g = island.Of<Made>();
        if (g.meshes == null || look == null || !island.shown || island.root == null) return;
        if ((eye.transform.position - island.root.transform.position).magnitude > DrawnWithin) return;
        var m = island.root.transform.localToWorldMatrix;
        foreach (var mesh in g.meshes)
            if (mesh != null) Graphics.DrawMesh(mesh, m, look, 0, eye, 0, null, false, true);
    }

    public override void Drop(RaisedIsland island)
    {
        var g = island.Of<Made>();
        if (near == island) near = null;
        if (g.meshes == null) return;
        foreach (var mesh in g.meshes) RaisedIsland.Destroy(mesh);
        g.meshes = null;
    }
}
