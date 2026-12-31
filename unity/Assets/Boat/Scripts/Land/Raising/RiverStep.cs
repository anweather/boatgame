using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// A river made to be followed in Unity (#1756): the island stands first, then its water a mesh a square, its falls, its stones and wood in squares at three finenesses are taken up from the workers as one comes near (RiverNear), the middle fineness stood on; what grows on its banks as the islands' own plants are; and its fresh water for whoever wades there. With the switch off no island has one, and nothing is asked or drawn.
public sealed partial class RiverRaisingStep
{
    public sealed partial class Made
    {
        internal readonly Dictionary<RiverKey, Shown> shown = new();
        internal readonly List<Shown> hardening = new();
        internal readonly List<RiverKey> waters = new();
        internal GameObject solid;
        internal IslandPlantStand[] stands;
        internal System.Threading.Tasks.Task<Grown> growing;
        internal Vector3 looked = Vector3.one * float.MaxValue;
        internal IEnumerator arriving;
        internal RiverHeard heard;
        internal bool up;
    }

    internal sealed class Shown
    {
        public int burnsFrom, burnsTo;
        public Mesh mesh;
        public MeshCollider solid;
        public System.Threading.Tasks.Task baking;
    }

    public const double TakesMsAFrame = 1.2;
    public const float LooksPast = 3f, LooksFrom = RiverNear.WaterWithin + 200f;

    static class WhenAsked
    {
        internal static readonly RiverRaisingStep step = System.Linq.Enumerable.First(System.Linq.Enumerable.OfType<RiverRaisingStep>(All));
    }

    RaisedIsland near;
    readonly RiverPieces.Piece living = new();
    Mesh livingMesh;
    int rivers;
    Material water, falls, things, greatFall, greatThings, greatWater;
    static readonly int TornId = Shader.PropertyToID("_TornPicture");
    System.Threading.Tasks.Task<byte[]> tearing;

    void Looks()
    {
        rivers++;
        if (water != null) return;
        water = Resources.Load<Material>("River water");
        falls = Resources.Load<Material>("River fall");
        if (IslandWorld.Current.TornFalls && falls != null)
        {
            water = new Material(water) { hideFlags = HideFlags.DontSave };
            water.EnableKeyword("_RIVER_POOL");
            falls = new Material(falls) { hideFlags = HideFlags.DontSave };
            falls.DisableKeyword("_RIVER_FALL");
            falls.EnableKeyword("_RIVER_TORN");
            Shader.SetGlobalTexture(TornId, Texture2D.blackTexture);
            tearing = LowWork.First(TornPicture.Made);
            if (AtOnce) Torn();
        }
        things = Resources.Load<Material>("River things");
        if (IslandWorld.Current.GreatFalls && IslandWorld.Current.TornFalls && falls != null && things != null)
        {
            greatFall = new Material(falls) { hideFlags = HideFlags.DontSave };
            greatFall.DisableKeyword("_RIVER_TORN");
            greatFall.EnableKeyword("_RIVER_GREAT");
            greatWater = new Material(water) { hideFlags = HideFlags.DontSave };
            greatWater.DisableKeyword("_RIVER_POOL");
            greatWater.EnableKeyword("_RIVER_BROWN");
            greatThings = new Material(things) { hideFlags = HideFlags.DontSave };
            greatThings.EnableKeyword("_RIVER_HOLLOWED");
        }
        if (!IslandWorld.Current.TornFalls || things == null) return;
        things = new Material(things) { hideFlags = HideFlags.DontSave };
        things.EnableKeyword("_RIVER_SPRAYED");
    }

    void Torn()
    {
        var picture = new Texture2D(TornPicture.Side, TornPicture.Side, TextureFormat.RGBA32, true, true) { name = "Torn water", wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Trilinear, hideFlags = HideFlags.HideAndDontSave };
        picture.SetPixelData(tearing.Result, 0);
        picture.Apply(true, true);
        Shader.SetGlobalTexture(TornId, picture);
        tearing = null;
    }

    static Mesh Empty(string name, int corners) => new() { name = name, hideFlags = HideFlags.DontSave, indexFormat = corners > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };

    static Mesh WaterOf(RiverWater.Piece p)
    {
        var mesh = Empty("River water", p.at.Count);
        mesh.SetVertices(p.at);
        mesh.SetUVs(0, p.run);
        mesh.SetUVs(1, p.more);
        mesh.SetUVs(2, p.way);
        if (p.pool.Count > 0) mesh.SetUVs(3, p.pool);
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

    public override void Raise(RaisedIsland island)
    {
        var g = island.Of<Made>();
        if (g.land == null) return;
        Looks();
        g.up = true;
        g.solid = new GameObject("River stones and wood, solid") { hideFlags = HideFlags.DontSave | HideFlags.NotEditable };
        g.solid.transform.SetParent(island.root.transform, false);
        g.river.Begin();
    }

    public override bool Busy(RaisedIsland island) => island.Of<Made>().arriving != null;

    static bool AtOnce => !Application.isPlaying || GameClock.Scripted;

    public override IEnumerable Later(RaisedIsland island)
    {
        var g = island.Of<Made>();
        if (!g.up) yield break;
        var arriving = Arriving(island, g);
        if (AtOnce)
            foreach (var wait in arriving) yield return wait;
        else g.arriving = arriving.GetEnumerator();
    }

    static IEnumerable Arriving(RaisedIsland island, Made g)
    {
        var making = g.river.Begin();
        while (!making.IsCompleted) yield return null;
        if (making.IsFaulted)
        {
            Debug.LogException(making.Exception);
            yield break;
        }
        g.life = making.Result.things.life;
        g.heard = new RiverHeard(g.land, g.life);
        RiverHeard.Tell(GorgeRaisingStep.KeyOf(island), g.heard, new Vector3(island.plan.centre.x, 0f, island.plan.centre.y));
        var (made, centre) = (making.Result, island.Centre);
        g.growing = LowWork.First(() => GrownAt(made, centre));
        while (!g.growing.IsCompleted) yield return null;
        if (g.growing.IsFaulted)
        {
            Debug.LogException(g.growing.Exception);
            yield break;
        }
        var grown = g.growing.Result;
        g.growing = null;
        if (island.owner.forestTree is { } material)
        {
            foreach (var laid in grown.stood)
                foreach (var _ in IslandPlantStand.MeshesInParts(laid, PlantsStep.MeshesMsAFrame)) yield return null;
            g.stands = System.Array.ConvertAll(grown.stood, laid => new IslandPlantStand(island.plan, laid, material));
        }
        foreach (var p in grown.pieces)
            if (p.stem > 0f) SolidTrunks.Add(g.land, IslandPlantsStep.SolidIslandTrees, island.Centre + p.at, island.Centre + p.at + Vector3.up * (SolidTrunks.High + 0.5f), p.stem, p.kind.ToString());
    }

    static void Arrives(Made g)
    {
        if (!FrameShare.Now.Begin("RiverStep.Arriving", GameClock.Frame, GameClock.WorkerSeconds)) return;
        if (!g.arriving.MoveNext()) g.arriving = null;
        FrameShare.Now.End(GameClock.WorkerSeconds);
    }

    static bool Hardens(RaisedIsland island, Made g)
    {
        int k = g.hardening.FindIndex(static s => s.baking.IsCompleted);
        if (k >= 0) Harden(island, g, k);
        return k >= 0;
    }

    static void Takes(RaisedIsland island, Made g, Vector3 eye)
    {
        if ((eye - g.looked).sqrMagnitude > LooksPast * LooksPast || g.river.Working < RiverNear.AtOnce)
        {
            g.looked = eye;
            g.river.Look(eye);
            if (g.river.ToSay(GameClock.RealSeconds) is { } why) Debug.LogException(why);
        }
        while (g.river.LetGo(out var gone)) Lets(island, g, gone);
        if (g.hardening.Count == 0 && !g.river.Ready || !FrameShare.Now.Begin("RiverStep.Takes", GameClock.Frame, GameClock.WorkerSeconds)) return;
        double from = GameClock.WorkerSeconds;
        while ((GameClock.WorkerSeconds - from) * 1000.0 < TakesMsAFrame && FrameShare.Now.Left(GameClock.WorkerSeconds))
        {
            if (Hardens(island, g)) continue;
            if (!g.river.Take(out var laid)) break;
            Take(g, laid);
        }
        FrameShare.Now.End(GameClock.WorkerSeconds);
    }

    static void Take(Made g, RiverNear.Laid laid)
    {
        var shown = new Shown { mesh = laid.things != null ? laid.things.tris.Count > 0 ? ThingsOf(laid.things) : null : laid.water.tris.Count > 0 ? WaterOf(laid.water) : null };
        if (laid.things != null) (shown.burnsFrom, shown.burnsTo) = (laid.things.burnsFrom, laid.things.burnsTo);
        g.shown[laid.key] = shown;
        if (shown.mesh == null) return;
        if (laid.key.kind >= RiverKey.Water) g.waters.Add(laid.key);
        if (laid.key.kind != RiverKey.Solid) return;
        var id = shown.mesh.GetEntityId();
        shown.baking = LowWork.Run(() => Physics.BakeMesh(id, false));
        g.hardening.Add(shown);
    }

    static void Harden(RaisedIsland island, Made g, int k)
    {
        var shown = g.hardening[k];
        g.hardening.RemoveAt(k);
        shown.baking = null;
        shown.solid = g.solid.AddComponent<MeshCollider>();
        shown.solid.sharedMesh = shown.mesh;
        island.colliders.Add(shown.solid);
    }

    static void Lets(RaisedIsland island, Made g, RiverKey key)
    {
        if (!g.shown.Remove(key, out var shown)) return;
        g.waters.Remove(key);
        g.hardening.Remove(shown);
        Lets(island, shown);
    }

    static void Lets(RaisedIsland island, Shown shown)
    {
        shown.baking?.Wait();
        if (shown.solid != null)
        {
            island.colliders.Remove(shown.solid);
            RaisedIsland.Destroy(shown.solid);
        }
        RaisedIsland.Destroy(shown.mesh);
    }

    public override void EveryFrame(Islands islands)
    {
        OldFireKeeps();
        if (rivers == 0) return;
        using var cost = Cost.Of("RiverRaisingStep.EveryFrame");
        RiverClock.Tick();
        if (tearing is { IsCompleted: true }) Torn();
        near = null;
        var eye = Camera.main;
        var me = Crews.Here;
        foreach (var island in islands.Raised)
        {
            var g = island.Of<Made>();
            if (!g.up || island.root == null) continue;
            if (g.arriving != null) Arrives(g);
            var root = island.root.transform.position;
            if (eye != null && Off(island, eye.transform.position - root) < LooksFrom) Takes(island, g, eye.transform.position - root);
            if (eye != null) OldFires(island, eye.transform.position - root);
            if (me != null && g.life != null && Off(island, me.transform.position - root) < 0f) near = island;
        }
        if (near != null) Lives(near, me.transform.position - near.root.transform.position);
    }

    static float Off(RaisedIsland island, Vector3 from) => Mathf.Max(Mathf.Abs(from.x), Mathf.Abs(from.z)) - island.plan.half;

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
        if (!g.up || water == null || !island.shown || island.root == null) return;
        var from = eye.transform.position - island.root.transform.position;
        var m = island.root.transform.localToWorldMatrix;
        var (own, lying, runs) = g.land.great != null && greatFall != null ? (greatFall, greatThings, greatWater) : (falls, things, water);
        foreach (var key in g.waters)
        {
            var mesh = g.shown[key].mesh;
            if (mesh.bounds.SqrDistance(from) < RiverNear.WaterWithin * RiverNear.WaterWithin) Graphics.DrawMesh(mesh, m, key.kind == RiverKey.Fall ? own : runs, 0, eye, 0, null, false, true);
        }
        if (island == near && living.tris.Count > 0) Graphics.DrawMesh(livingMesh, m, things, 0, eye, 0, null, true, true);
        for (int lot = 0; g.river.Made is { } made && lot < made.lots.Count; lot++)
        {
            int level = g.river.Shown(lot, from);
            if (level >= 0 && g.shown.TryGetValue(new RiverKey(level, lot), out var shown) && shown.mesh != null) Graphics.DrawMesh(shown.mesh, m, lying, 0, eye, 0, null, level < 2, true);
        }
        foreach (var stand in g.stands ?? System.Array.Empty<IslandPlantStand>())
        {
            stand.hills = island.Of<LandShownStep.Made>().hills;
            stand.Draw(eye);
        }
    }

    public override bool InHand(RaisedIsland island)
    {
        foreach (var shown in island.Of<Made>().hardening)
            if (!shown.baking.IsCompleted) return true;
        return false;
    }

    public override void Drop(RaisedIsland island)
    {
        var g = island.Of<Made>();
        if (near == island) near = null;
        g.life = null;
        if (g.land == null) return;
        PutsAway(g);
        g.river.Stop();
        if (g.up) rivers--;
        (g.up, g.arriving) = (false, null);
        RiverHeard.Forget(GorgeRaisingStep.KeyOf(island), g.heard);
        SolidTrunks.Drop(g.land, IslandPlantsStep.SolidIslandTrees);
        foreach (var stand in g.stands ?? System.Array.Empty<IslandPlantStand>()) stand.Release();
        g.stands = null;
        foreach (var shown in g.shown.Values) Lets(island, shown);
        g.shown.Clear();
        g.waters.Clear();
        g.hardening.Clear();
        RaisedIsland.Destroy(g.solid);
    }
}
