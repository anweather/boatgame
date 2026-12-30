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

    public override IEnumerable RaiseInParts(RaisedIsland island)
    {
        var g = island.Of<Made>();
        if (g.brooks == null) yield break;
        raised++;
        if (water == null)
        {
            (water, things) = (new Material(Resources.Load<Material>("River water")) { name = "Brook water", hideFlags = HideFlags.DontSave }, Resources.Load<Material>("River things"));
            water.SetFloat(GlintId, GlintLess);
        }
        int many = g.brooks.stretches.Count;
        (g.near, g.far, g.middles) = (new Mesh[many], new Mesh[many], new Vector3[many]);
        g.waters = new Mesh[many];
        for (int k = 0; k < many; k++)
        {
            var (s, w) = (g.brooks.stretches[k], g.brooks.water[k]);
            (g.middles[k], g.near[k], g.far[k]) = (s.middle, BedOf(s.near), BedOf(s.far));
            g.waters[k] = MeshOf("Brook's water", w.at, w.tris, w.run, w.more, w.way);
            yield return null;
        }
        if (island.owner.forestTree is { } material)
        {
            foreach (var laid in g.stood)
                foreach (var _ in IslandPlantStand.MeshesInParts(laid, PlantsStep.MeshesMsAFrame)) yield return null;
            g.stands = System.Array.ConvertAll(g.stood, laid => new IslandPlantStand(island.plan, laid, material));
        }
        (g.brooks, g.stood) = (null, null);
    }

    public override IEnumerable<Mesh> Solids(RaisedIsland island) => island.Of<Made>().far ?? System.Array.Empty<Mesh>();

    public override IEnumerable CollideInParts(RaisedIsland island)
    {
        if (island.Of<Made>().far is not { } solid) yield break;
        var on = new GameObject("Brooks' stones and planks, solid") { hideFlags = HideFlags.DontSave | HideFlags.NotEditable };
        on.transform.SetParent(island.root.transform, false);
        foreach (var mesh in solid)
        {
            var c = on.AddComponent<MeshCollider>();
            c.sharedMesh = mesh;
            island.colliders.Add(c);
            yield return null;
        }
    }

    public override void EveryFrame(Islands islands)
    {
        if (raised > 0) RiverClock.Tick();
    }

    public override void Draw(RaisedIsland island, Camera eye)
    {
        var g = island.Of<Made>();
        if (g.waters == null || water == null || !island.shown || island.root == null) return;
        var from = eye.transform.position - island.root.transform.position;
        var m = island.root.transform.localToWorldMatrix;
        for (int k = 0; k < g.waters.Length; k++)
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

    public override void Drop(RaisedIsland island)
    {
        var g = island.Of<Made>();
        if (g.land == null) return;
        if (g.waters != null) raised--;
        RiverHeard.Forget(GorgeRaisingStep.KeyOf(island) ^ HeardApart);
        foreach (var stand in g.stands ?? System.Array.Empty<IslandPlantStand>()) stand.Release();
        foreach (var meshes in new[] { g.waters, g.near, g.far })
            foreach (var mesh in meshes ?? System.Array.Empty<Mesh>()) RaisedIsland.Destroy(mesh);
        (g.waters, g.near, g.far, g.stands, g.land) = (null, null, null, null, null);
    }
}
