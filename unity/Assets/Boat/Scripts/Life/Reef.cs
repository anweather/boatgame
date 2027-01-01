using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// What grows on the sea bed round an island (D13, D14): coral on the reef (branching, boulders of
// brain coral, tables, sea fans), coral heads on rocks scattered over the lagoon's sand, sea grass in
// beds, weed and boulders on the rocks; and the roofs of the tunnels that run under the reef
// (IslandPlan.Tunnels: the ground has a channel cut through the reef; the reef's own rock is laid over
// it here, so from above the reef is whole and from below there is a way through).
//
// Where each thing stands, its kind, size and colour are the island's seed's (IslandPlan says what the
// bed is at each place: coral, rock or sand), so the same reef is there for everyone, every time.
// Everything stands on the bed as it is drawn (found by looking down onto the island's own ground, once
// that is built), and coral grows on a rock sunk into the bed, never on bare sand or in mid water.
// Built a patch of sea bed at a time as the view comes near, and seen from under the water and,
// through it, from a boat over the shallows.
public class Reef : MonoBehaviour
{
    public Shader shader;
    public int seed = 1;
    [Tooltip("A patch's side (m), and how near the view a patch must be to be built and drawn (m).")]
    public float patch = 28f;
    public float within = 70f;
    [Tooltip("How thick the reef grows: the chance of something at each step of a patch's grid (0 to 1).")]
    [Range(0f, 1f)] public float thick = 0.85f;
    [Tooltip("How thick a tunnel's roof of rock is (m): the reef is cut away under it.")]
    public float roofThick = 0.75f;

    class Patch
    {
        public Mesh growth, roofMesh;
        public GameObject roof;
        public float shown;
    }

    readonly Dictionary<(int island, int x, int z), Patch> patches = new();
    List<IslandPlan> islands = new(), foundIslands = new();
    System.Threading.Tasks.Task looking;
    readonly List<(int island, int x, int z)> far = new();
    static readonly RaycastHit[] hits = new RaycastHit[16];
    Material material;
    MaterialPropertyBlock comesIn;
    float nextLook;

    public const int RowsAFrame = 6, GrownRowsAFrame = 1;
    public const int MostStepsAFrame = 64;
    static readonly object NextFrame = new();
    IEnumerator growing;
    (int island, int x, int z) growingKey;
    Patch growingPatch;
    bool growingGrown;

    static readonly int AsInLifeId = Shader.PropertyToID("_ReefAsInLife"), ShownId = Shader.PropertyToID("_ReefShown");
    static readonly Color ReefRock = ReefGrowing.AsInLife ? ReefShape.FootInLife(false) : new(0.46f, 0.33f, 0.22f);

    void OnEnable()
    {
        if (shader == null) { enabled = false; return; }
        material = new Material(shader) { hideFlags = HideFlags.DontSave };
        Shader.SetGlobalFloat(AsInLifeId, ReefGrowing.AsInLife ? 1f : 0f);
    }

    void OnDisable()
    {
        foreach (var p in patches.Values) Drop(p);
        patches.Clear();
        Drop(growingPatch);
        growing = null;
        growingPatch = null;
        if (material != null) Destroy(material);
    }

    static void Drop(Patch p)
    {
        if (p == null) return;
        if (p.growth != null) Destroy(p.growth);
        if (p.roof != null) Destroy(p.roof);
        if (p.roofMesh != null) Destroy(p.roofMesh);
    }

    void Update()
    {
        using var cost = Cost.Of("Reef.Update");
        var cam = Camera.main;
        if (cam == null || material == null) return;
        var eye = new Vector2(cam.transform.position.x, cam.transform.position.z);
        bool looked = false;
        if (GameClock.Reached(nextLook) && looking == null)
        {
            nextLook = GameClock.Next(1f);
            if (GameClock.Scripted)
            {
                using (Cost.Of("Reef.Near")) IslandPlan.Near(seed, eye, within, islands);
                looked = true;
            }
            else
            {
                int worldSeed = seed;
                float reach = within;
                var found = foundIslands;
                looking = LowWork.Run(() => IslandPlan.Near(worldSeed, eye, reach, found));
            }
        }
        if (looking != null && looking.IsCompleted)
        {
            if (!looking.IsFaulted) (islands, foundIslands) = (foundIslands, islands);
            looking = null;
            looked = true;
        }
        if (looked)
        {
            far.Clear();
            foreach (var key in patches.Keys)
                if (!islands.Exists(p => p.seed == key.island)) far.Add(key);
            foreach (var key in far)
            {
                Drop(patches[key]);
                patches.Remove(key);
            }
            if (growing != null && !islands.Exists(p => p.seed == growingKey.island))
            {
                Drop(growingPatch);
                growing = null;
                growingPatch = null;
            }
        }

        bool ground = GroundHere.Now != null && GroundHere.Now.Ready;
        (IslandPlan plan, int x, int z) make = default;
        float nearest = float.MaxValue;
        foreach (var plan in islands)
        {
            var anchor = plan.Anchor;
            int x0 = Mathf.FloorToInt((eye.x - within - anchor.x) / patch), x1 = Mathf.FloorToInt((eye.x + within - anchor.x) / patch);
            int z0 = Mathf.FloorToInt((eye.y - within - anchor.y) / patch), z1 = Mathf.FloorToInt((eye.y + within - anchor.y) / patch);
            Laying.Patches(plan, patch, 20f, out int xLow, out int xHigh, out int zLow, out int zHigh);
            for (int z = Mathf.Max(z0, zLow); z <= Mathf.Min(z1, zHigh); z++)
                for (int x = Mathf.Max(x0, xLow); x <= Mathf.Min(x1, xHigh); x++)
                {
                    var middle = anchor + new Vector2((x + 0.5f) * patch, (z + 0.5f) * patch);
                    float away = (middle - eye).magnitude;
                    if (away > within + patch) continue;
                    if (patches.TryGetValue((plan.seed, x, z), out var p))
                    {
                        if (p.growth == null) continue;
                        p.shown = ReefComesIn.Shown(p.shown, away, within, patch, GameClock.Scripted ? float.MaxValue : GameClock.Step);
                        comesIn ??= new MaterialPropertyBlock();
                        comesIn.SetFloat(ShownId, p.shown);
                        Graphics.DrawMesh(p.growth, Matrix4x4.identity, material, 0, null, 0, comesIn, false, false);
                    }
                    else if (ground && away < nearest && (growing == null || growingKey != (plan.seed, x, z)))
                    {
                        nearest = away;
                        make = (plan, x, z);
                    }
                }
        }
        if (growing == null && make.plan != null && (guessing == null || guessing.IsCompleted))
        {
            growingKey = (make.plan.seed, make.x, make.z);
            growingGrown = make.plan.Grown != null;
            growingPatch = new Patch();
            growing = Grow(make.plan, make.x, make.z, growingPatch);
        }
        if (growing == null) return;
        int most = GameClock.Scripted ? (growingGrown ? GrownRowsAFrame : RowsAFrame) : MostStepsAFrame;
        using var rows = Cost.Of("Reef.Grow");
        if (!GameClock.Scripted && !FrameShare.Now.Begin("Reef.Grow", GameClock.Frame, GameClock.WorkerSeconds)) return;
        for (int row = 0; row < most && (row == 0 || GameClock.Scripted || FrameShare.Now.Left(GameClock.WorkerSeconds)); row++)
        {
            if (growing.MoveNext())
            {
                if (growing.Current == NextFrame) break;
                continue;
            }
            patches[growingKey] = growingPatch;
            growing = null;
            growingPatch = null;
            break;
        }
        if (!GameClock.Scripted) FrameShare.Now.End(GameClock.WorkerSeconds);
    }

    readonly ReefShape shaper = new ReefShape(0);
    System.Threading.Tasks.Task<bool> guessing;

    IEnumerator Grow(IslandPlan plan, int x, int z, Patch made)
    {
        var corner = Laying.PatchCorner(plan, patch, x, z);
        var roofing = Roof(plan, corner, made, $"{plan.seed} {x} {z}");
        while (roofing.MoveNext()) yield return roofing.Current;

        var shape = shaper;
        var points = new ReefGrowing(plan, corner, patch, thick, x, z);
        if (GameClock.Scripted)
        {
            var rows = points.Rows(shape, Bed);
            while (rows.MoveNext()) yield return null;
        }
        else
            while (true)
            {
                guessing = LowWork.Run(() => points.Guess(shape));
                while (!guessing.IsCompleted) yield return NextFrame;
                if (guessing.IsFaulted) yield break;
                if (guessing.Result) break;
                using (Cost.Of("Reef.Beds")) Cast(points);
            }
        if (shape.verts.Count == 0) yield break;
        if (GameClock.Scripted)
        {
            using (Cost.Of("Reef.Build")) made.growth = shape.Build($"Reef {plan.seed} {x} {z}");
            yield break;
        }
        var building = shape.Building($"Reef {plan.seed} {x} {z}", m => made.growth = m);
        while (building.MoveNext()) yield return NextFrame;
    }

    static void Cast(ReefGrowing growing)
    {
        var points = growing.guessed;
        var commands = new Unity.Collections.NativeArray<RaycastCommand>(points.Count, Unity.Collections.Allocator.TempJob);
        var results = new Unity.Collections.NativeArray<RaycastHit>(points.Count * MostHits, Unity.Collections.Allocator.TempJob);
        try
        {
            var asked = new QueryParameters(~0, false, QueryTriggerInteraction.Ignore, false);
            for (int i = 0; i < points.Count; i++)
                commands[i] = new RaycastCommand(new Vector3(points[i].x, 4f, points[i].y), Vector3.down, asked, 30f);
            RaycastCommand.ScheduleBatch(commands, results, 16, MostHits).Complete();
            for (int i = 0; i < points.Count; i++)
            {
                float height = ReefGrowing.NoBed;
                for (int k = 0; k < MostHits; k++)
                {
                    var hit = results[i * MostHits + k];
                    if (hit.colliderInstanceID == 0) break;
                    if (hit.rigidbody == null && hit.point.y > height) height = hit.point.y;
                }
                growing.Found(points[i], height);
            }
        }
        finally
        {
            commands.Dispose();
            results.Dispose();
        }
    }

    const int MostHits = 16;

    static bool Bed(Vector2 xz, float guess, out float height)
    {
        int n = Physics.RaycastNonAlloc(new Vector3(xz.x, 4f, xz.y), Vector3.down, hits, 30f, ~0, QueryTriggerInteraction.Ignore);
        height = ReefGrowing.NoBed;
        for (int i = 0; i < n; i++)
            if (hits[i].rigidbody == null && hits[i].point.y > height) height = hits[i].point.y;
        return height > ReefGrowing.NoBed + 1f;
    }

    public sealed class RoofGrid
    {
        public float[,] top;
        public bool[,] cut;
        public bool any;
    }

    public static RoofGrid RoofHeights(IslandPlan plan, Vector2 corner, int n, float g, float roofThick)
    {
        var grid = new RoofGrid { top = new float[n + 3, n + 3], cut = new bool[n + 3, n + 3] };
        if (!TunnelsMayReach(plan, corner, n, g)) return grid;
        LowWork.For(0, n + 3, row =>
        {
            int j = row - 1;
            for (int i = -1; i <= n + 1; i++)
            {
                var xz = corner + new Vector2(i * g, j * g);
                float whole = plan.Shape(xz, out _, out _, out _, false);
                grid.top[i + 1, j + 1] = whole;
                grid.cut[i + 1, j + 1] = whole - plan.Shape(xz, out _, out _, out _) >= roofThick && whole < -0.3f;
            }
        });
        foreach (bool c in grid.cut) grid.any |= c;
        return grid;
    }

    static bool TunnelsMayReach(IslandPlan plan, Vector2 corner, int n, float g)
    {
        for (int j = -1; j <= n + 1; j++)
            for (int i = -1; i <= n + 1; i++)
                if (plan.TunnelsMayReach(corner + new Vector2(i * g, j * g))) return true;
        return false;
    }

    IEnumerator Roof(IslandPlan plan, Vector2 corner, Patch made, string name)
    {
        if (plan.Tunnels == 0) yield break;
        const float g = 0.7f;
        int n = Mathf.CeilToInt(patch / g);
        float thickness = roofThick;
        RoofGrid grid;
        if (GameClock.Scripted) using (Cost.Of("Reef.RoofHeights")) grid = RoofHeights(plan, corner, n, g, thickness);
        else
        {
            var measuring = LowWork.Run(() => RoofHeights(plan, corner, n, g, thickness));
            while (!measuring.IsCompleted) yield return NextFrame;
            grid = measuring.Result;
        }
        if (!grid.any) yield break;
        var top = grid.top;
        var cut = grid.cut;
        bool Roofed(int i, int j) => i >= -1 && j >= -1 && i <= n && j <= n && cut[i + 1, j + 1] && cut[i + 2, j + 1] && cut[i + 1, j + 2] && cut[i + 2, j + 2];

        var verts = new List<Vector3>();
        var colors = new List<Color>();
        var tris = new List<int>();
        void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Color colour)
        {
            int v = verts.Count;
            verts.Add(a); verts.Add(b); verts.Add(c); verts.Add(d);
            for (int k = 0; k < 4; k++) colors.Add(colour);
            tris.Add(v); tris.Add(v + 1); tris.Add(v + 2); tris.Add(v); tris.Add(v + 2); tris.Add(v + 3);
        }
        Vector3 At(int i, int j, float down) => new(corner.x + i * g, top[i + 1, j + 1] - down, corner.y + j * g);
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                if (!Roofed(i, j)) continue;
                var shade = ReefRock * (0.85f + 0.3f * IslandPlan.Noise(new Vector2(corner.x + i * g, corner.y + j * g) * 0.4f));
                Quad(At(i, j, 0f), At(i, j + 1, 0f), At(i + 1, j + 1, 0f), At(i + 1, j, 0f), shade);
                Quad(At(i, j, roofThick), At(i + 1, j, roofThick), At(i + 1, j + 1, roofThick), At(i, j + 1, roofThick), shade * 0.6f);
                if (!Roofed(i - 1, j)) Quad(At(i, j, 0f), At(i, j, roofThick), At(i, j + 1, roofThick), At(i, j + 1, 0f), shade * 0.8f);
                if (!Roofed(i + 1, j)) Quad(At(i + 1, j + 1, 0f), At(i + 1, j + 1, roofThick), At(i + 1, j, roofThick), At(i + 1, j, 0f), shade * 0.8f);
                if (!Roofed(i, j - 1)) Quad(At(i + 1, j, 0f), At(i + 1, j, roofThick), At(i, j, roofThick), At(i, j, 0f), shade * 0.8f);
                if (!Roofed(i, j + 1)) Quad(At(i, j + 1, 0f), At(i, j + 1, roofThick), At(i + 1, j + 1, roofThick), At(i + 1, j + 1, 0f), shade * 0.8f);
            }
        if (verts.Count == 0) yield break;
        var mesh = new Mesh { name = "Tunnel roof " + name, hideFlags = HideFlags.DontSave, indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
        mesh.SetVertices(verts);
        mesh.SetColors(colors);
        mesh.SetUVs(0, new Vector2[verts.Count]);
        mesh.SetTriangles(tris, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        var go = new GameObject("Tunnel roof " + name) { hideFlags = HideFlags.DontSave };
        go.transform.SetParent(transform, false);
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        go.AddComponent<MeshRenderer>().sharedMaterial = material;
        go.AddComponent<MeshCollider>().sharedMesh = mesh;
        Physics.SyncTransforms();
        made.roof = go;
        made.roofMesh = mesh;
    }
}
