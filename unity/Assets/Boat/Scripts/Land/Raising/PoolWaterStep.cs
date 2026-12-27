using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

// The water of an island of pools in Unity (brief 419): a mesh a square of the island, raised one a frame, drawn while the island itself is; the sheets that run over the rims near by only; and the level of the basin one stands in, for whoever wades there (Water). With no such island near by nothing is looked up and nothing drawn.
public sealed partial class PoolWaterStep
{
    public sealed partial class Made
    {
        internal Mesh[] meshes;
        internal bool[] runs;
        internal Mesh steamed;
    }

    public const float DrawnWithin = 4000f, RunsWithin = 220f, SteamsWithin = 1500f;

    static readonly VertexAttributeDescriptor[] Layout = { new(VertexAttribute.Position, VertexAttributeFormat.Float32, 3), new(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, 4) };

    static class WhenAsked
    {
        internal static readonly PoolWaterStep step = System.Linq.Enumerable.First(System.Linq.Enumerable.OfType<PoolWaterStep>(All));
    }

    RaisedIsland near;
    Material look, mist;

    public override void Begin(Islands islands)
    {
        if (IslandWorld.Current.PoolsFrom == null || look != null) return;
        look = Resources.Load<Material>("Pool water");
        if (islands.fallsMist != null) mist = new Material(islands.fallsMist) { hideFlags = HideFlags.DontSave };
    }

    public override IEnumerable RaiseInParts(RaisedIsland island)
    {
        var g = island.Of<Made>();
        if (g.waters == null) yield break;
        g.meshes = new Mesh[g.waters.Count];
        g.runs = g.waters.ConvertAll(w => w.runs).ToArray();
        for (int k = 0; k < g.meshes.Length; k++)
        {
            var piece = g.waters[k];
            if (piece.tris.Length == 0) continue;
            var mesh = new Mesh { name = "Pool water", hideFlags = HideFlags.DontSave, indexFormat = IndexFormat.UInt32 };
            mesh.SetVertexBufferParams(piece.corners.Length, Layout);
            mesh.SetVertexBufferData(piece.corners, 0, 0, piece.corners.Length);
            mesh.SetTriangles(piece.tris, 0, false);
            mesh.bounds = new Bounds((piece.lo + piece.hi) * 0.5f, piece.hi - piece.lo + Vector3.one * 0.2f);
            g.meshes[k] = mesh;
            yield return null;
        }
        g.steamed = g.steam.ToMesh("Pool steam");
        g.steam = null;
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

    public static bool Water(Vector3 at, out float level) => WhenAsked.step.WaterNear(at, out level);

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
        var from = eye.transform.position - island.root.transform.position;
        for (int k = 0; k < g.meshes.Length; k++)
            if (g.meshes[k] is { } mesh && mesh != null && (!g.runs[k] || mesh.bounds.SqrDistance(from) < RunsWithin * RunsWithin)) Graphics.DrawMesh(mesh, m, look, 0, eye, 0, null, false, true);
        if (mist != null && g.steamed != null && g.steamed.bounds.SqrDistance(from) < SteamsWithin * SteamsWithin) Graphics.DrawMesh(g.steamed, m, mist, 0, eye, 0, null, false, false);
    }

    public override void Drop(RaisedIsland island)
    {
        var g = island.Of<Made>();
        if (near == island) near = null;
        for (int k = 0; k < g.roars; k++) GorgeHeard.Forget(KeyOf(island, k));
        RaisedIsland.Destroy(g.steamed);
        g.steamed = null;
        if (g.meshes == null) return;
        foreach (var mesh in g.meshes) RaisedIsland.Destroy(mesh);
        g.meshes = null;
    }
}
