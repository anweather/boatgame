using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// A river made to be followed in Unity (#1756): its water a mesh a square, its falls, its stones and wood in squares at three finenesses, the middle one stood on; what grows on its banks as the islands' own plants are; and its fresh water for whoever wades there. With the switch off no island has one, and nothing is asked or drawn.
public sealed partial class RiverRaisingStep
{
    public sealed partial class Made
    {
        internal Mesh[] waters;
        internal bool[] falling;
        internal Mesh[][] lying;
        internal Vector2[][] corners;
        internal IslandPlantStand[] stands;
    }

    public const float WaterWithin = 1600f;
    const int SolidLevel = 1;

    static readonly int ClockId = Shader.PropertyToID("_RiverClock");

    static class WhenAsked
    {
        internal static readonly RiverRaisingStep step = System.Linq.Enumerable.First(System.Linq.Enumerable.OfType<RiverRaisingStep>(All));
    }

    RaisedIsland near;
    readonly RiverPieces.Piece living = new();
    Mesh livingMesh;
    int rivers;
    Material water, falls, things;

    void Looks()
    {
        rivers++;
        if (water != null) return;
        water = Resources.Load<Material>("River water");
        falls = Resources.Load<Material>("River fall");
        things = Resources.Load<Material>("River things");
    }

    static Mesh Empty(string name, int corners) => new() { name = name, hideFlags = HideFlags.DontSave, indexFormat = corners > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };

    static Mesh WaterOf(RiverWater.Piece p)
    {
        var mesh = Empty("River water", p.at.Count);
        mesh.SetVertices(p.at);
        mesh.SetUVs(0, p.run);
        mesh.SetUVs(1, p.more);
        mesh.SetUVs(2, p.way);
        mesh.SetTriangles(p.tris, 0);
        return mesh;
    }

    static Mesh ThingsOf(RiverPieces.Piece p)
    {
        var mesh = Empty("River stones and wood", p.at.Count);
        mesh.SetVertices(p.at);
        mesh.SetNormals(p.normal);
        mesh.SetUVs(0, p.tint);
        mesh.SetUVs(1, p.more);
        mesh.SetTriangles(p.tris, 0);
        return mesh;
    }

    public override IEnumerable RaiseInParts(RaisedIsland island)
    {
        var g = island.Of<Made>();
        if (g.land == null) yield break;
        Looks();
        g.waters = new Mesh[g.river.water.pieces.Count];
        g.falling = new bool[g.waters.Length];
        for (int k = 0; k < g.waters.Length; k++)
        {
            g.waters[k] = WaterOf(g.river.water.pieces[k]);
            g.falling[k] = g.river.water.pieces[k].falls;
            yield return null;
        }
        g.lying = new Mesh[g.river.laid.Length][];
        g.corners = new Vector2[g.river.laid.Length][];
        for (int level = 0; level < RiverMade.Finenesses; level++)
        {
            g.corners[level] = g.river.laid[level].ConvertAll(p => p.corner).ToArray();
            g.lying[level] = new Mesh[g.corners[level].Length];
        }
        for (int level = 0; level < RiverMade.Finenesses; level++)
            for (int k = 0; k < g.lying[level].Length; k++)
            {
                g.lying[level][k] = ThingsOf(g.river.laid[level][k]);
                yield return null;
            }
        if (island.owner.forestTree is { } material)
        {
            foreach (var laid in g.stood)
                foreach (var _ in IslandPlantStand.MeshesInParts(laid, PlantsStep.MeshesMsAFrame)) yield return null;
            g.stands = System.Array.ConvertAll(g.stood, laid => new IslandPlantStand(island.plan, laid, material));
        }
        foreach (var p in g.river.grown)
            if (p.stem > 0f) SolidTrunks.Add(g.land, IslandPlantsStep.SolidIslandTrees, island.Centre + p.at, island.Centre + p.at + Vector3.up * (SolidTrunks.High + 0.5f), p.stem, p.kind.ToString());
        (g.river, g.stood) = (null, null);
    }

    public override IEnumerable<Mesh> Solids(RaisedIsland island) => island.Of<Made>().lying?[SolidLevel] ?? System.Array.Empty<Mesh>();

    public override IEnumerable CollideInParts(RaisedIsland island)
    {
        if (island.Of<Made>().lying is not { } lying) yield break;
        var on = new GameObject("River stones and wood, solid") { hideFlags = HideFlags.DontSave | HideFlags.NotEditable };
        on.transform.SetParent(island.root.transform, false);
        foreach (var mesh in lying[SolidLevel])
        {
            var c = on.AddComponent<MeshCollider>();
            c.sharedMesh = mesh;
            island.colliders.Add(c);
            yield return null;
        }
    }

    public override void EveryFrame(Islands islands)
    {
        if (rivers == 0) return;
        using var cost = Cost.Of("RiverRaisingStep.EveryFrame");
        Shader.SetGlobalFloat(ClockId, (float)(GameClock.Now % 3600.0));
        near = null;
        if (Crews.Here is not { } me) return;
        foreach (var island in islands.Raised)
        {
            if (island.Of<Made>().waters == null || island.root == null) continue;
            var off = me.transform.position - island.root.transform.position;
            if (Mathf.Abs(off.x) < island.plan.half && Mathf.Abs(off.z) < island.plan.half) near = island;
        }
        if (near != null) Lives(near, me.transform.position - near.root.transform.position);
    }

    void Lives(RaisedIsland island, Vector3 walker)
    {
        var life = island.Of<Made>().life;
        life.Step(Mathf.Min(GameClock.Step, 0.1f), walker);
        if (life.croaker >= 0)
        {
            var root = island.root.transform.position;
            float own = life.frogs[life.croaker].own;
            HeardHere.Play(new HeardThing { name = HeardHere.Frog, at = life.frogs[life.croaker].sits + root, loud = 0.5f + 0.4f * own, pitch = 0.9f + 0.25f * own }, walker + root);
        }
        living.Empty();
        RiverLifeShape.Seen(living, life, walker);
        if (living.tris.Count == 0) return;
        if (livingMesh == null)
        {
            livingMesh = Empty("River life", 0);
            livingMesh.MarkDynamic();
        }
        livingMesh.Clear();
        livingMesh.SetVertices(living.at);
        livingMesh.SetNormals(living.normal);
        livingMesh.SetUVs(0, living.tint);
        livingMesh.SetUVs(1, living.more);
        livingMesh.SetTriangles(living.tris, 0);
    }

    public static bool Water(Vector3 at, out float level, out Vector3 flow) => WhenAsked.step.WaterNear(at, out level, out flow);

    bool WaterNear(Vector3 at, out float level, out Vector3 flow)
    {
        level = -1000f;
        flow = Vector3.zero;
        if (near == null || near.root == null) return false;
        var root = near.root.transform.position;
        if (!RiverWading.At(near.Of<Made>().land, at - root, out level, out flow)) return false;
        level += root.y;
        return true;
    }

    public override void Draw(RaisedIsland island, Camera eye)
    {
        var g = island.Of<Made>();
        if (g.waters == null || water == null || !island.shown || island.root == null) return;
        var from = eye.transform.position - island.root.transform.position;
        var m = island.root.transform.localToWorldMatrix;
        for (int k = 0; k < g.waters.Length; k++)
            if (g.waters[k].bounds.SqrDistance(from) < WaterWithin * WaterWithin) Graphics.DrawMesh(g.waters[k], m, g.falling[k] ? falls : water, 0, eye, 0, null, false, true);
        if (island == near && living.tris.Count > 0) Graphics.DrawMesh(livingMesh, m, things, 0, eye, 0, null, true, true);
        for (int level = 0; level < g.lying.Length; level++)
            for (int k = 0; k < g.lying[level].Length; k++)
            {
                if (RiverThings.LevelAt(g.corners[level][k], from) != level) continue;
                Graphics.DrawMesh(g.lying[level][k], m, things, 0, eye, 0, null, level < 2, true);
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
        if (near == island) near = null;
        g.life = null;
        if (g.land == null) return;
        if (g.waters != null) rivers--;
        RiverHeard.Forget(GorgeRaisingStep.KeyOf(island));
        SolidTrunks.Drop(g.land, IslandPlantsStep.SolidIslandTrees);
        foreach (var stand in g.stands ?? System.Array.Empty<IslandPlantStand>()) stand.Release();
        g.stands = null;
        foreach (var mesh in g.waters ?? System.Array.Empty<Mesh>()) RaisedIsland.Destroy(mesh);
        foreach (var level in g.lying ?? System.Array.Empty<Mesh[]>())
            foreach (var mesh in level) RaisedIsland.Destroy(mesh);
        (g.waters, g.lying) = (null, null);
    }
}
