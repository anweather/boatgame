using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// A plank walk in Unity (703, -plank-walks): its pieces put on the card once and drawn in three forms by how far off they are, one solid under all the boards and the stair, the boards and beams sinking under everybody who stands on them (PlankTread), what one hears of that, the cloths in the wind that blows there, and the fog bell (PlankBell), pulled by an empty hand and heard by everybody.
public sealed partial class PlankWalkStep
{
    public sealed partial class Made
    {
        internal Mesh[] nearMeshes, middleMeshes;
        internal Mesh farMesh, solidMesh;
        internal PlankTread tread;
        internal readonly List<PlankLoad> loads = new();
        internal readonly Dictionary<int, float> strides = new();
        internal readonly Dictionary<int, Vector3> feet = new();
    }

    const string Look = "Plank things";
    const float RopeReach = 1.5f, RopeRound = 0.4f, StrideLong = 0.68f, Presses = 1e-4f;
    const int BeamsTold = 64, PressedTold = 6;

    static readonly int BeamsId = Shader.PropertyToID("_PlankBeams"), PressedId = Shader.PropertyToID("_PlankPressed"), WindId = Shader.PropertyToID("_PlankWind"), RockId = Shader.PropertyToID("_PlankRock"), AtId = Shader.PropertyToID("_PlankAt");

    static class Only
    {
        internal static readonly PlankWalkStep step = System.Linq.Enumerable.First(System.Linq.Enumerable.OfType<PlankWalkStep>(All));
    }

    public static PlankWalkStep Here => Only.step;

    readonly ISea theSea = SeaInScene.Handed;
    readonly ISky theSky = SkyInScene.Handed;
    readonly Vector4[] beams = new Vector4[BeamsTold / 4], pressed = new Vector4[PressedTold];
    readonly Dictionary<string, PlankBell> ringing = new();
    readonly Dictionary<string, int> rung = new();
    Material look;
    MaterialPropertyBlock block;
    RaisedIsland near;
    bool pointed;
    int heard = -1;

    static Mesh MeshOf(string name, PlankPieces from)
    {
        var mesh = new Mesh { name = name, hideFlags = HideFlags.DontSave, indexFormat = from.at.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
        var tint = new List<Vector4>(from.at.Count);
        for (int k = 0; k < from.at.Count; k++) tint.Add(new Vector4(from.tint[k].r, from.tint[k].g, from.tint[k].b, from.tint[k].a));
        mesh.SetVertices(from.at);
        mesh.SetNormals(from.normal);
        mesh.SetUVs(0, tint);
        mesh.SetUVs(1, from.more);
        mesh.SetUVs(2, from.sinks);
        mesh.SetTriangles(from.tris, 0);
        var bounds = mesh.bounds;
        bounds.Expand(1f);
        mesh.bounds = bounds;
        mesh.UploadMeshData(true);
        return mesh;
    }

    public override void Raise(RaisedIsland island)
    {
        var g = island.Of<Made>();
        if (g.near == null) return;
        look ??= Resources.Load<Material>(Look);
        g.nearMeshes = System.Array.ConvertAll(g.near, p => MeshOf("Plank walk", p));
        g.middleMeshes = System.Array.ConvertAll(g.middle, p => MeshOf("Plank walk, farther", p));
        g.farMesh = MeshOf("Plank walk, from the sea", g.far);
        var walk = g.hewn.walk;
        g.tread = new PlankTread(walk.boards.ToArray(), walk.beams.ConvertAll(b => b.along).ToArray());
        foreach (var p in walk.pebbles)
        {
            var on = walk.line.Near(p);
            g.tread.pebbles.Add(new PlankPebble { along = on.x, off = on.y, up = p.y });
        }
        g.solidMesh = new Mesh { name = "Plank walk, solid", hideFlags = HideFlags.DontSave };
        g.solidMesh.SetVertices(g.solid.at);
        g.solidMesh.SetTriangles(g.solid.tris, 0);
    }

    public override IEnumerable<Mesh> Solids(RaisedIsland island)
    {
        if (island.Of<Made>().solidMesh is { } solid) yield return solid;
    }

    public override void Collide(RaisedIsland island)
    {
        if (island.Of<Made>().solidMesh is not { } solid) return;
        var on = new GameObject("Plank walk, solid") { hideFlags = HideFlags.DontSave | HideFlags.NotEditable };
        on.transform.SetParent(island.root.transform, false);
        on.AddComponent<MeshCollider>().sharedMesh = solid;
    }

    public override void EveryFrame(Islands islands)
    {
        if (!PlankPlaces.On) return;
        using var cost = Cost.Of("PlankWalkStep.EveryFrame");
        Bells();
        near = null;
        var me = Crews.Here;
        if (pointed && me != null) me.LooseAt = null;
        pointed = false;
        if (me == null) return;
        foreach (var island in islands.Raised)
        {
            var g = island.Of<Made>();
            if (g.tread == null || island.root == null) continue;
            var from = me.transform.position - island.root.transform.position;
            if ((from - g.middles[g.middles.Length / 2]).magnitude > StepsWithin) continue;
            near = island;
            Sinks(island, g, from);
            Pulls(island, g, me);
            return;
        }
    }

    void Sinks(RaisedIsland island, Made g, Vector3 feet)
    {
        g.loads.Clear();
        Stands(g, -1, feet);
        foreach (var mate in Crews.Shared)
            if (Crews.Alive(mate) && mate.IsSpawned && !mate.IsOwner) Stands(g, mate.Who, mate.Feet - island.root.transform.position);
        g.tread.Step(GameClock.StepAtMost(0.05f), g.loads);
        var line = g.hewn.walk.line;
        foreach (var told in g.tread.told) Heard(told, island.root.transform.position + line.Place(told.along, told.up, told.off));
    }

    static void Stands(Made g, int who, Vector3 feet)
    {
        if (!PlankEdge.On(g.hewn.walk, feet, out float along, out float off))
        {
            g.feet.Remove(who);
            return;
        }
        float gone = g.strides.TryGetValue(who, out float had) ? had : StrideLong;
        if (g.feet.TryGetValue(who, out var was)) gone += new Vector2(feet.x - was.x, feet.z - was.z).magnitude;
        bool lands = gone >= StrideLong;
        g.strides[who] = lands ? 0f : gone;
        g.feet[who] = feet;
        g.loads.Add(new PlankLoad { along = along, off = off, weight = 1f, lands = lands });
    }

    static void Heard(in PlankTold told, Vector3 at)
    {
        if (told.what == PlankSaid.Creak) Sounds.Once("Plank: creak", at, 0.45f * told.loud, 0.8f + 0.4f * told.own, 1.5f, 45f);
        else if (told.what == PlankSaid.Knock) Sounds.Once("Peg: knock", at, 0.18f * told.loud, 0.62f + 0.16f * told.own, 1.2f, 30f);
        else if (told.what == PlankSaid.Rolls) Sounds.Once(ScarHeard.Pebble, at, 0.4f, 1.1f, 1.2f, 25f);
        else if (told.what == PlankSaid.Stone) Sounds.Once("Plank: plop", at, 0.5f, 1f, 6f, 90f);
    }

    void Pulls(RaisedIsland island, Made g, IHere me)
    {
        var cam = Camera.main;
        if (cam == null || me.Aboard || me.Hanging || me.Swimming || me.Diving || !me.HandsEmpty) return;
        var root = island.root.transform.position;
        Vector3 rope = root + g.rope + Vector3.up * 0.25f, bell = root + g.bell - Vector3.up * 0.4f;
        bool looks = Pointing.AtPoint(cam.transform.position, cam.transform.forward, me.ArmsReach + RopeReach, rope, RopeRound) || Pointing.AtPoint(cam.transform.position, cam.transform.forward, me.ArmsReach + RopeReach, bell, RopeRound);
        if (!looks) return;
        me.LooseAt = rope;
        pointed = true;
        string key = PlankBell.Key + g.hewn.place.key;
        if (!me.HandClosed || ringing.TryGetValue(key, out var last) && !last.MayPull(GameClock.World)) return;
        Shared.TellPlace(key, new PlankBell(root + g.bell, GameClock.World).Said);
    }

    void Bells()
    {
        double now = GameClock.World;
        if (heard != Shared.Places.Changes)
        {
            heard = Shared.Places.Changes;
            foreach (var (rest, text) in Shared.Places.Under(PlankBell.Key))
            {
                if (!PlankBell.Read(text, out var bell) || ringing.TryGetValue(rest, out var had) && had.pulled == bell.pulled) continue;
                (ringing[rest], rung[rest]) = (bell, 0);
            }
        }
        foreach (var (key, bell) in ringing)
        {
            int due = bell.Rung(now);
            if (due <= rung[key]) continue;
            Strikes(bell, due - 1);
            rung[key] = due;
            break;
        }
    }

    void Strikes(in PlankBell bell, int stroke)
    {
        bool fog = theSky.Here && theSky.InScene.FogAt(new Vector2(bell.at.x, bell.at.z)) >= PlankBell.FogFrom;
        float away = Camera.main is { } eye ? (eye.transform.position - bell.at).magnitude : 0f;
        Sounds.Once("Fog bell: rung", bell.at, PlankBell.Loud(stroke), 1f, PlankBell.Near(fog), PlankBell.Far(fog), PlankBell.Late(away));
    }

    public bool Beneath(Vector3 feet, out PlankWalk walk, out Vector3 at, out Vector3 root)
    {
        (walk, at, root) = (null, default, default);
        if (near == null || near.root == null) return false;
        root = near.root.transform.position;
        at = feet - root;
        walk = near.Of<Made>().hewn.walk;
        return PlankEdge.On(walk, at, out _, out _);
    }

    public static bool Foot(out Vector3 at, out float facing)
    {
        (at, facing) = (default, 0f);
        if (Islands.Instance == null) return false;
        foreach (var island in Islands.Instance.Raised)
        {
            if (island.root == null || !island.Stands || island.Of<Made>() is not { tread: { } } g) continue;
            var (walk, stair) = (g.hewn.walk, g.hewn.stair);
            float on = stair.from + PlankStair.Landing * 0.5f;
            at = island.root.transform.position + walk.line.Place(on, PlankStair.LandingUp + 0.05f, stair.Outer(on) - PlankStair.Wide * 0.5f);
            var way = walk.line.Onward(on);
            facing = Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg;
            return true;
        }
        return false;
    }

    public bool OnBoards(Vector3 feet) => Beneath(feet, out var walk, out var at, out _) && !walk.Hewn(walk.line.Near(at).x);

    public float Gives(Vector3 feet)
    {
        if (!Beneath(feet, out var walk, out var at, out _)) return 0f;
        var on = walk.line.Near(at);
        return near.Of<Made>().tread.Gives(on.x, on.y);
    }

    public Vector3 Chain(Vector3 from)
    {
        var root = near.root.transform.position;
        return root + OnTheChain(near.Of<Made>().chain, from - root);
    }

    public float GustAt(Vector3 at) => theSea.Here ? PlankWind.Gust(GameClock.World, theSea.WindAt(at).magnitude) : 0f;

    public float WetAt(Vector3 at)
    {
        if (!theSky.Here) return 0f;
        var here = theSky.WeatherAt(new Vector2(at.x, at.z));
        return Mathf.Clamp01(Mathf.Max(here.Rain, here.rainSheet));
    }

    public override void Draw(RaisedIsland island, Camera eye)
    {
        var g = island.Of<Made>();
        if (g.farMesh == null || look == null || !island.shown || island.root == null) return;
        var root = island.root.transform.position;
        var from = eye.transform.position - root;
        float away = float.MaxValue;
        foreach (var m in g.middles) away = Mathf.Min(away, (m - from).magnitude);
        if (away > DrawnWithin) return;
        block ??= new MaterialPropertyBlock();
        Told(g, root);
        var put = Matrix4x4.Translate(root);
        if (away > MiddleWithin)
        {
            Graphics.DrawMesh(g.farMesh, put, look, 0, eye, 0, block, false, true);
            return;
        }
        for (int k = 0; k < g.middles.Length; k++)
            Graphics.DrawMesh((g.middles[k] - from).magnitude < NearWithin ? g.nearMeshes[k] : g.middleMeshes[k], put, look, 0, eye, 0, block, true, true);
    }

    void Told(Made g, Vector3 root)
    {
        var tread = g.tread;
        for (int k = 0; k < BeamsTold; k++) beams[k / 4][k % 4] = k < tread.beamAt.Length ? tread.beamAt[k] : 0f;
        System.Array.Clear(pressed, 0, PressedTold);
        int told = 0;
        for (int k = 0; k < tread.boardAt.Length && told < PressedTold; k++)
            if (Mathf.Abs(tread.boardAt[k]) > Presses) pressed[told++] = new Vector4(k + 1f, tread.boardAt[k], 0f, 0f);
        var wind = theSea.Here ? theSea.WindAt(root + g.bell) : Vector3.zero;
        float gust = PlankWind.Gust(GameClock.World, wind.magnitude);
        var way = new Vector2(wind.x, wind.z).normalized;
        block.SetVectorArray(BeamsId, beams);
        block.SetVectorArray(PressedId, pressed);
        block.SetVector(WindId, new Vector4(way.x, way.y, PlankWind.ClothLifts(gust), (float)(GameClock.World % 3600.0)));
        block.SetVector(RockId, g.rock);
        block.SetVector(AtId, root);
    }

    public override void Drop(RaisedIsland island)
    {
        var g = island.Of<Made>();
        if (near == island) near = null;
        if (g.nearMeshes == null) return;
        foreach (var mesh in g.nearMeshes) RaisedIsland.Destroy(mesh);
        foreach (var mesh in g.middleMeshes) RaisedIsland.Destroy(mesh);
        RaisedIsland.Destroy(g.farMesh);
        RaisedIsland.Destroy(g.solidMesh);
        (g.nearMeshes, g.middleMeshes, g.farMesh, g.solidMesh, g.tread) = (null, null, null, null, null);
    }
}
