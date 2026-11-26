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
    }

    readonly Dictionary<(int island, int x, int z), Patch> patches = new();
    List<IslandPlan> islands = new(), foundIslands = new();
    System.Threading.Tasks.Task looking;
    readonly List<(int island, int x, int z)> far = new();
    static readonly RaycastHit[] hits = new RaycastHit[16];
    Material material;
    float nextLook;

    public const int RowsAFrame = 6;
    public const int RowWork = 900, FrameWork = 5000, MostStepsAFrame = 64;
    static readonly object NextFrame = new();
    IEnumerator growing;
    (int island, int x, int z) growingKey;
    Patch growingPatch;

    static readonly Color[] Corals =
    {
        new(0.95f, 0.47f, 0.22f), new(0.92f, 0.42f, 0.55f), new(0.58f, 0.38f, 0.78f), new(0.92f, 0.76f, 0.28f), new(0.62f, 0.82f, 0.9f), new(0.85f, 0.3f, 0.25f),
    };
    static readonly Color Rock = new(0.4f, 0.35f, 0.29f), ReefRock = new(0.46f, 0.33f, 0.22f);

    void OnEnable()
    {
        if (shader == null) { enabled = false; return; }
        material = new Material(shader) { hideFlags = HideFlags.DontSave };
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
                IslandPlan.Near(seed, eye, within, islands);
                looked = true;
            }
            else
            {
                int worldSeed = seed;
                float reach = within;
                var found = foundIslands;
                looking = System.Threading.Tasks.Task.Run(() => IslandPlan.Near(worldSeed, eye, reach, found));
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
            // Patches of islands the view has left are let go.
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

        // The patches near the view: drawn; one not yet made is made (one a frame, the nearest first),
        // once the islands' own ground is there to stand things on.
        bool ground = Islands.Instance != null && Islands.Instance.Ready;
        (IslandPlan plan, int x, int z) make = default;
        float nearest = float.MaxValue;
        foreach (var plan in islands)
        {
            int x0 = Mathf.FloorToInt((eye.x - within - plan.centre.x) / patch), x1 = Mathf.FloorToInt((eye.x + within - plan.centre.x) / patch);
            int z0 = Mathf.FloorToInt((eye.y - within - plan.centre.y) / patch), z1 = Mathf.FloorToInt((eye.y + within - plan.centre.y) / patch);
            int reach = Mathf.CeilToInt((plan.half + 20f) / patch);
            for (int z = Mathf.Max(z0, -reach); z <= Mathf.Min(z1, reach); z++)
                for (int x = Mathf.Max(x0, -reach); x <= Mathf.Min(x1, reach); x++)
                {
                    var middle = plan.centre + new Vector2((x + 0.5f) * patch, (z + 0.5f) * patch);
                    float away = (middle - eye).magnitude;
                    if (away > within + patch) continue;
                    if (patches.TryGetValue((plan.seed, x, z), out var p))
                    {
                        if (p.growth != null) Graphics.DrawMesh(p.growth, Matrix4x4.identity, material, 0, null, 0, null, false, false);
                    }
                    else if (ground && away < nearest && (growing == null || growingKey != (plan.seed, x, z)))
                    {
                        nearest = away;
                        make = (plan, x, z);
                    }
                }
        }
        if (growing == null && make.plan != null)
        {
            growingKey = (make.plan.seed, make.x, make.z);
            growingPatch = new Patch();
            growing = Grow(make.plan, make.x, make.z, growingPatch);
        }
        if (growing == null) return;
        int most = GameClock.Scripted ? RowsAFrame : MostStepsAFrame;
        for (int row = 0; row < most; row++)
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
    }

    // One patch of an island's sea bed: the roof over any tunnel that crosses it, then what grows at each
    // step of a grid over it, by what the bed is there.
    readonly ReefShape shaper = new ReefShape(0);

    IEnumerator Grow(IslandPlan plan, int x, int z, Patch made)
    {
        var corner = plan.centre + new Vector2(x * patch, z * patch);
        var roofing = Roof(plan, corner, made, $"{plan.seed} {x} {z}");
        while (roofing.MoveNext()) yield return roofing.Current;

        var shape = shaper;
        shape.Again(plan.seed * 7919 + x * 613 + z * 104729);
        const float step = 0.8f;
        int work = 0;
        for (float dz = 0f; dz < patch; dz += step)
        {
            if (!GameClock.Scripted && work >= FrameWork)
            {
                work = 0;
                yield return NextFrame;
            }
            yield return null;
            int before = shape.verts.Count;
            for (float dx = 0f; dx < patch; dx += step)
            {
                // (Every step draws its numbers whether or not anything grows there, so a thing's look
                // doesn't depend on its neighbours.)
                float chance = shape.Next(), kind = shape.Next(), big = shape.Next(), tint = shape.Next();
                var xz = corner + new Vector2(dx + (shape.Next() - 0.5f) * step, dz + (shape.Next() - 0.5f) * step);
                // What the bed is here (the reef as it stands over its tunnels: their roofs are reef too).
                float plain = plan.Shape(xz, out float coral, out float rock, out _, false);
                if (plain > -0.45f || plain < -9f) continue;
                float clump = IslandPlan.Noise(xz * 0.045f + new Vector2(plan.seed % 89, 11f)), fine = IslandPlan.Noise(xz * 0.21f + new Vector2(7f, plan.seed % 53));
                bool head = coral <= 0.3f && rock <= 0.5f && clump + fine * 0.6f > 0.22f;
                bool grows = coral > 0.3f || head, stone = !grows && rock > 0.5f;
                bool grass = !grows && !stone && IslandPlan.Noise(xz * 0.06f + new Vector2(plan.seed % 97, 3f)) >= 0.06f;
                float most = grows ? thick * (head ? 0.75f : 0.5f + 0.5f * coral) : stone ? thick * 0.7f : grass ? thick : 0f;
                if (chance > most) continue;
                // Where the bed really is, as it is drawn (and a tunnel's roof, where there is one).
                if (!Bed(xz, out float bed) || bed > -0.4f) continue;
                var at = new Vector3(xz.x, bed, xz.y);
                float room = Mathf.Min(-bed - 0.25f, 1.7f); // nothing grows up through the surface

                if (grows)
                {
                    var colour = Corals[(int)(tint * Corals.Length) % Corals.Length] * (0.8f + 0.3f * big);
                    // Coral grows on rock: a boulder sunk in the bed (a big one on the lagoon's sand, where
                    // a head of several corals stands on it; a small one on the reef, which is rock already).
                    float under = head ? 0.45f + 0.55f * big : 0.22f + 0.2f * big;
                    under = Mathf.Min(under, room * 0.6f);
                    shape.Boulder(at - Vector3.up * (under * 0.3f), under, head ? Rock : ReefRock, 0.4f);
                    float top = under * 0.4f;
                    float size = Mathf.Min((head ? 0.6f : 0.45f) + 1.2f * big * big, room - top);
                    if (size < 0.15f) continue;
                    One(shape, at + Vector3.up * top, kind, size, colour, room - top);
                    if (head)
                        for (int more = 0; more < 2; more++)
                        {
                            float a = shape.Next() * 6.28f, off = under * (0.45f + 0.3f * shape.Next());
                            var beside = at + new Vector3(Mathf.Cos(a) * off, top * 0.55f, Mathf.Sin(a) * off);
                            One(shape, beside, shape.Next(), size * (0.45f + 0.35f * shape.Next()), Corals[(int)(shape.Next() * Corals.Length) % Corals.Length], room - top);
                        }
                }
                else if (stone)
                {
                    if (kind < 0.45f) shape.Boulder(at - Vector3.up * 0.1f, Mathf.Min(0.3f + 0.7f * big, room), Rock, 0.45f);
                    else shape.Grass(at, Mathf.Min(0.6f + 0.9f * big, room), new Color(0.3f, 0.42f, 0.16f)); // weed on the rocks
                }
                else shape.Grass(at, Mathf.Min(0.45f + 0.6f * big, room), new Color(0.2f, 0.55f, 0.28f)); // sea grass on the sand, in beds
            }
            work += RowWork + shape.verts.Count - before;
        }
        if (shape.verts.Count == 0) yield break;
        if (GameClock.Scripted)
        {
            made.growth = shape.Build($"Reef {plan.seed} {x} {z}");
            yield break;
        }
        yield return NextFrame;
        var building = shape.Building($"Reef {plan.seed} {x} {z}", m => made.growth = m);
        while (building.MoveNext()) yield return NextFrame;
    }

    static void One(ReefShape shape, Vector3 at, float kind, float size, Color colour, float room)
    {
        if (kind < 0.36f) shape.Branching(at, Mathf.Min(size * 1.3f, room), colour);
        else if (kind < 0.62f) shape.Boulder(at, size * 0.55f, Color.Lerp(colour, new Color(0.5f, 0.52f, 0.28f), 0.6f), 0.25f);
        else if (kind < 0.8f) shape.Table(at, size * 1.2f, Color.Lerp(colour, new Color(0.75f, 0.68f, 0.5f), 0.4f));
        else if (kind < 0.93f) shape.Fan(at, size, Color.Lerp(colour, new Color(0.7f, 0.15f, 0.3f), 0.5f));
        else shape.Grass(at, Mathf.Min(0.5f + 0.5f * size, room), new Color(0.35f, 0.5f, 0.2f));
    }

    // The bed under a place as it is drawn: the island's ground, or a tunnel's roof over it.
    static bool Bed(Vector2 xz, out float height)
    {
        int n = Physics.RaycastNonAlloc(new Vector3(xz.x, 4f, xz.y), Vector3.down, hits, 30f, ~0, QueryTriggerInteraction.Ignore);
        height = -1000f;
        for (int i = 0; i < n; i++)
            if (hits[i].rigidbody == null && hits[i].point.y > height) height = hits[i].point.y;
        return height > -999f;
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
        for (int j = -1; j <= n + 1; j++)
            for (int i = -1; i <= n + 1; i++)
            {
                var xz = corner + new Vector2(i * g, j * g);
                float whole = plan.Shape(xz, out _, out _, out _, false);
                grid.top[i + 1, j + 1] = whole;
                grid.cut[i + 1, j + 1] = whole - plan.Shape(xz, out _, out _, out _) >= roofThick && whole < -0.3f;
                grid.any |= grid.cut[i + 1, j + 1];
            }
        return grid;
    }

    IEnumerator Roof(IslandPlan plan, Vector2 corner, Patch made, string name)
    {
        if (plan.Tunnels == 0) yield break;
        const float g = 0.7f;
        int n = Mathf.CeilToInt(patch / g);
        float thickness = roofThick;
        RoofGrid grid;
        if (GameClock.Scripted) grid = RoofHeights(plan, corner, n, g, thickness);
        else
        {
            var measuring = System.Threading.Tasks.Task.Run(() => RoofHeights(plan, corner, n, g, thickness));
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
                // The top (the reef's own surface), the underside, and a face wherever the roof ends.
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
        mesh.SetUVs(0, new Vector2[verts.Count]); // (it doesn't sway)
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
