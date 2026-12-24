using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;

// The drifting ice drawn (W05): the pieces IceDrift lays round the eye, made on a worker at a moment of the world's clock (IceDriftMake) and handed to the card a sixth a frame into a second set of meshes, shown when whole (W06, no hitch), again every Every seconds or MoveBy of sailing, and moved on west by Boat/IceDrift between, those within RideWithin riding the sea's own swell (IceFaces.Surface, their heights a texture), each sinking from sight as its drift carries it near the face or the land; the pieces near an eye solid (IceDriftSolids); made again at once when a meteor bites the wall or shatters a piece (IceBreaks.Changes, W07), the broken piece gone and its fragments, or the bite's chunks, in its place.
public class IceDriftDrawn : MonoBehaviour
{
    public Shader shader;

    public const float Every = 90f, MoveBy = 300f, SolidEvery = 1f, RideFade = 80f;

    static readonly int SinceId = Shader.PropertyToID("_IceDriftSince");
    static readonly int EveryId = Shader.PropertyToID("_IceDriftEvery");
    static readonly int SpeedId = Shader.PropertyToID("_IceDriftSpeed");
    static readonly int RideId = Shader.PropertyToID("_IceRide");

    sealed class Drawn
    {
        public readonly Mesh[] meshes = new Mesh[IceDriftMake.Parts];
        public readonly MeshRenderer[] shown = new MeshRenderer[IceDriftMake.Parts];
        public Material material;
    }

    readonly Drawn[] sets = new Drawn[2];
    int front = -1, staged;
    IceDriftMake drawn, pending;
    Task<IceDriftMake> making;
    Texture2D rideTexture;
    readonly List<Vector3> land = new();
    readonly List<IslandSeen> islands = new();
    IceDriftSolids solids;
    float nextSolid;
    bool cameraNear;
    readonly List<Vector2> eyes = new();
    readonly float[] rideHeights = new float[IceDriftMake.RideMost];
    readonly Vector3[] ridePlaces = new Vector3[IceDriftMake.RideMost];
    readonly float[] rideSampled = new float[IceDriftMake.RideMost];
    readonly Vector3[] rideFlow = new Vector3[IceDriftMake.RideMost];
    readonly int[] rideOf = new int[IceDriftMake.RideMost];

    public int Broken
    {
        get
        {
            int n = 0;
            if (drawn != null) foreach (var p in drawn.pieces) if (p.column < 0) n++;
            return n;
        }
    }

    public bool Has(long key)
    {
        if (drawn != null) foreach (var p in drawn.pieces) if (IceBreaks.KeyOf(p) == key) return true;
        return false;
    }

    public int Solids => solids?.Count ?? 0;

    void Update()
    {
        using var cost = Cost.Of("IceDriftDrawn.Update");
        var cam = Camera.main;
        if (cam == null || !FarFaces.Filled || shader == null) return;
        transform.position = World.InScene(Vector3.zero);
        var at = World.Of(new Vector2(cam.transform.position.x, cam.transform.position.z));
        double now = GameClock.World;
        bool near = IceWall.Line - at.y < IceDrift.FirstFrom + IceDrift.BergReach;
        cameraNear = near;
        if (front >= 0) foreach (var r in sets[front].shown) r.enabled = near;
        if (!near) return;
        int seed = FarFaces.Islands.Seed;
        if (making != null && making.IsCompleted)
        {
            if (making.Status == TaskStatus.RanToCompletion) { pending = making.Result; staged = 0; }
            making = null;
        }
        if (pending != null) Stage();
        else if (making == null && Stale(seed, at, now)) Make(seed, at, now);
        if (drawn != null && front >= 0)
        {
            sets[front].material.SetFloat(SinceId, (float)(now - drawn.world));
            Ride(at, now);
        }
    }

    void Ride(Vector2 at, double now)
    {
        int n = 0;
        var surface = IceFaces.Surface?.Invoke();
        System.Array.Clear(rideHeights, 0, IceDriftMake.RideMost);
        if (surface != null)
        {
            var riders = drawn.riders;
            for (int i = 0; i < riders.Count && n < IceDriftMake.RideMost; i++)
            {
                var p = drawn.pieces[riders[i]];
                float x = IceDrift.XAt(p.u, now);
                if (World.Distance(at, new Vector2(x, p.z)) > IceDriftMake.RideWithin) continue;
                ridePlaces[n] = new Vector3(x, 0f, p.z);
                rideOf[n] = i;
                n++;
            }
            if (n > 0) surface.SampleMany(ridePlaces, n, rideSampled, rideFlow);
            for (int k = 0; k < n; k++)
            {
                float d = World.Distance(at, new Vector2(ridePlaces[k].x, ridePlaces[k].z));
                rideHeights[rideOf[k]] = rideSampled[k] * Mathf.Clamp01((IceDriftMake.RideWithin - d) / RideFade);
            }
        }
        rideTexture.SetPixelData(rideHeights, 0);
        rideTexture.Apply(false);
    }

    void FixedUpdate()
    {
        using var cost = Cost.Of("IceDriftDrawn.FixedUpdate");
        var cam = Camera.main;
        if (cam == null || !FarFaces.Filled) return;
        double now = GameClock.World;
        solids ??= new IceDriftSolids(transform);
        if (GameClock.Reached(nextSolid))
        {
            nextSolid = GameClock.Time + SolidEvery;
            IceSolidNear.Eyes(World.Of(new Vector2(cam.transform.position.x, cam.transform.position.z)), IceFaces.HullsRunHere, eyes);
            solids.Set(FarFaces.Islands.Seed, now, eyes, cameraNear ? drawn : null, land);
        }
        solids.Follow(now);
    }

    bool Stale(int seed, Vector2 at, double now)
    {
        if (drawn == null || drawn.seed != seed || drawn.changes != IceBreaks.Changes) return true;
        double since = now - drawn.world;
        return since < -1.0 || since > Every || World.Distance(at, drawn.at) > MoveBy;
    }

    void Make(int seed, Vector2 at, double now)
    {
        IceDrift.LandNear(seed, at, IceDrift.BergReach + 3000f, islands, land);
        var landNow = new List<Vector3>(land);
        var seen = IceBreaks.SeenNow(seed, at.x, IceDrift.BergReach, now);
        int changes = IceBreaks.Changes;
        making = Task.Run(() => IceDriftMake.Of(seed, at, now, landNow, seen, changes));
    }

    Drawn SetOf(int i)
    {
        if (sets[i] != null) return sets[i];
        if (rideTexture == null) rideTexture = new Texture2D(IceDriftMake.RideMost, 1, TextureFormat.RFloat, false, true) { name = "Drifting ice ride", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
        var d = new Drawn { material = new Material(shader) { name = "Drifting ice " + i } };
        d.material.SetFloat(EveryId, Every);
        d.material.SetFloat(SpeedId, IceDrift.Speed);
        d.material.SetTexture(RideId, rideTexture);
        for (int k = 0; k < IceDriftMake.Parts; k++)
        {
            d.meshes[k] = new Mesh { name = "Drifting ice", indexFormat = IndexFormat.UInt32 };
            var go = new GameObject("Drifting ice " + i + "." + k);
            go.transform.SetParent(transform, false);
            go.AddComponent<MeshFilter>().sharedMesh = d.meshes[k];
            var r = go.AddComponent<MeshRenderer>();
            r.sharedMaterial = d.material;
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.enabled = false;
            d.shown[k] = r;
        }
        sets[i] = d;
        return d;
    }

    void Stage()
    {
        int back = front < 0 ? 0 : 1 - front;
        var d = SetOf(back);
        var m = pending;
        const MeshUpdateFlags quiet = MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontNotifyMeshUsers;
        var mesh = d.meshes[staged];
        var v = m.vertices[staged];
        var t = m.triangles[staged];
        mesh.SetVertexBufferParams(v.Length, IceDriftMake.Layout);
        mesh.SetVertexBufferData(v, 0, 0, v.Length, 0, quiet);
        mesh.SetIndexBufferParams(t.Length, IndexFormat.UInt32);
        mesh.SetIndexBufferData(t, 0, 0, t.Length, quiet);
        var bounds = new Bounds(new Vector3(m.at.x, 0f, m.at.y), new Vector3(2f * IceDrift.BergReach + 200f, 200f, 2f * IceDrift.BergReach + 200f));
        mesh.subMeshCount = 1;
        mesh.SetSubMesh(0, new SubMeshDescriptor(0, t.Length) { vertexCount = v.Length, bounds = bounds }, quiet);
        mesh.bounds = bounds;
        if (++staged < IceDriftMake.Parts) return;
        d.material.SetFloat(SinceId, (float)(GameClock.World - m.world));
        foreach (var r in d.shown) r.enabled = true;
        if (front >= 0 && front != back) foreach (var r in sets[front].shown) r.enabled = false;
        front = back;
        drawn = m;
        pending = null;
        nextSolid = 0f;
    }

    void OnDestroy() => solids?.LetGo();
}
