using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// An island's brooks in Unity (#1819, -gravel-streams): their water, their beds with the stones and planks in them near by and plainer farther off, stretch by stretch, and what grows at them as the islands' own plants are; the plainer stones and the planks are stood on. With the switch off no island has one, and nothing is asked or drawn.
public sealed partial class BrookRaisingStep
{
    public sealed partial class Made
    {
        internal Mesh[] waters, near, far;
        internal Vector3[] middles;
        internal IslandPlantStand[] stands;
        internal GameObject solid;
        internal IEnumerator arriving;
        internal System.Threading.Tasks.Task baking;
        internal int laid;
        internal bool up;
    }

    static readonly int GlintId = Shader.PropertyToID("_GlintLess");

    int raised;
    Material water, things;

    static Mesh MeshOf(string name, List<Vector3> at, List<int> tris, params List<Vector4>[] told)
    {
        var mesh = new Mesh { name = name, hideFlags = HideFlags.DontSave, indexFormat = at.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
        mesh.SetVertices(at);
        for (int k = 0; k < told.Length; k++) mesh.SetUVs(k, told[k]);
        mesh.SetTriangles(tris, 0);
        return mesh;
    }

    static Mesh BedOf(RiverPieces.Piece p)
    {
        var mesh = MeshOf("Brook's bed and stones", p.at, p.tris, p.tint, p.more);
        mesh.SetNormals(p.normal);
        return mesh;
    }

    public override void Raise(RaisedIsland island)
    {
        var g = island.Of<Made>();
        if (g.land == null) return;
        raised++;
        g.up = true;
        if (water == null)
        {
            (water, things) = (new Material(Resources.Load<Material>("River water")) { name = "Brook water", hideFlags = HideFlags.DontSave }, Resources.Load<Material>("River things"));
            water.SetFloat(GlintId, GlintLess);
        }
        g.solid = new GameObject("Brooks' stones and planks, solid") { hideFlags = HideFlags.DontSave | HideFlags.NotEditable };
        g.solid.transform.SetParent(island.root.transform, false);
    }

    public override bool Busy(RaisedIsland island) => island.Of<Made>().arriving != null;

    public override IEnumerable Later(RaisedIsland island)
    {
        var g = island.Of<Made>();
        if (!g.up) yield break;
        var arriving = Arriving(island, g);
        if (!Application.isPlaying || GameClock.Scripted)
            foreach (var wait in arriving) yield return wait;
        else g.arriving = arriving.GetEnumerator();
    }

    static IEnumerable Arriving(RaisedIsland island, Made g)
    {
        var making = LowWork.First(g.make);
        while (!making.IsCompleted) yield return null;
        if (making.IsFaulted)
        {
            Debug.LogException(making.Exception);
            yield break;
        }
        var (brooks, stood) = (making.Result.brooks, making.Result.stood);
        int many = brooks.stretches.Count;
        var order = new int[many];
        for (int k = 0; k < many; k++) order[k] = k;
        if (Camera.main is { } eye)
        {
            var from = eye.transform.position - island.root.transform.position;
            System.Array.Sort(System.Array.ConvertAll(brooks.stretches.ToArray(), s => (s.middle - from).sqrMagnitude), order);
        }
        (g.waters, g.near, g.far, g.middles) = (new Mesh[many], new Mesh[many], new Mesh[many], new Vector3[many]);
        for (int k = 0; k < many; k++)
        {
            var (s, w) = (brooks.stretches[order[k]], brooks.water[order[k]]);
            (g.middles[k], g.near[k], g.far[k]) = (s.middle, BedOf(s.near), BedOf(s.far));
            g.waters[k] = MeshOf("Brook's water", w.at, w.tris, w.run, w.more, w.way);
            g.laid = k + 1;
            yield return null;
            var id = g.far[k].GetEntityId();
            g.baking = LowWork.Run(() => Physics.BakeMesh(id, false));
            while (!g.baking.IsCompleted) yield return null;
            var solid = g.solid.AddComponent<MeshCollider>();
            solid.sharedMesh = g.far[k];
            island.colliders.Add(solid);
            yield return null;
        }
        if (island.owner.forestTree is not { } material) yield break;
        foreach (var laid in stood)
            foreach (var _ in IslandPlantStand.MeshesInParts(laid, PlantsStep.MeshesMsAFrame)) yield return null;
        g.stands = System.Array.ConvertAll(stood, laid => new IslandPlantStand(island.plan, laid, material));
    }

    public override void EveryFrame(Islands islands)
    {
        if (raised == 0) return;
        RiverClock.Tick();
        foreach (var island in islands.Raised)
        {
            if (island.root == null || island.Of<Made>() is not { arriving: { } arriving } g || !FrameShare.Now.Begin("BrookStep.Arriving", GameClock.Frame, GameClock.WorkerSeconds)) continue;
            if (!arriving.MoveNext()) g.arriving = null;
            FrameShare.Now.End(GameClock.WorkerSeconds);
        }
    }

    public override void Draw(RaisedIsland island, Camera eye)
    {
        var g = island.Of<Made>();
        if (g.waters == null || water == null || !island.shown || island.root == null) return;
        var from = eye.transform.position - island.root.transform.position;
        var m = island.root.transform.localToWorldMatrix;
        for (int k = 0; k < g.laid; k++)
        {
            int level = BrookMade.LevelAt(g.middles[k], from);
            if (level < 0) continue;
            Graphics.DrawMesh(g.waters[k], m, water, 0, eye, 0, null, false, true);
            Graphics.DrawMesh(level == 0 ? g.near[k] : g.far[k], m, things, 0, eye, 0, null, level == 0, true);
        }
        foreach (var stand in g.stands ?? System.Array.Empty<IslandPlantStand>())
        {
            stand.hills = island.Of<LandShownStep.Made>().hills;
            stand.Draw(eye);
        }
    }

    public override bool InHand(RaisedIsland island) => island.Of<Made>().baking is { IsCompleted: false };

    public override void Drop(RaisedIsland island)
    {
        var g = island.Of<Made>();
        if (g.land == null) return;
        g.baking?.Wait();
        if (g.up) raised--;
        (g.up, g.arriving, g.laid) = (false, null, 0);
        RaisedIsland.Destroy(g.solid);
        TakeBack(island);
        foreach (var stand in g.stands ?? System.Array.Empty<IslandPlantStand>()) stand.Release();
        foreach (var meshes in new[] { g.waters, g.near, g.far })
            foreach (var mesh in meshes ?? System.Array.Empty<Mesh>()) RaisedIsland.Destroy(mesh);
        (g.waters, g.near, g.far, g.stands, g.land) = (null, null, null, null, null);
    }
}
