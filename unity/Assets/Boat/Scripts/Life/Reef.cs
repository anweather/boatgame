using System.Collections.Generic;
using UnityEngine;

// What grows on the sea bed round an island (D13, D14): coral on the reef (branching, boulders of
// brain coral, tables, sea fans), sea grass in beds on the lagoon's sand, weed and boulders on the
// rocks. Where each thing stands, its kind, size and colour are the island's seed's (IslandPlan says
// what the bed is at each place: coral, rock or sand, and how deep), so the same reef is there for
// everyone, every time. Built a patch of sea bed at a time as the view comes near (one mesh a patch),
// and seen from under the water and, through it, from a boat over the shallows.
public class Reef : MonoBehaviour
{
    public Shader shader;
    public int seed = 1;
    [Tooltip("A patch's side (m), and how near the view a patch must be to be built and drawn (m).")]
    public float patch = 28f;
    public float within = 70f;
    [Tooltip("How thick the reef grows: the chance of something at each step of a patch's grid (0 to 1).")]
    [Range(0f, 1f)] public float thick = 0.85f;

    readonly Dictionary<(int island, int x, int z), Mesh> patches = new();
    readonly List<IslandPlan> islands = new();
    readonly List<(int, int, int)> far = new();
    Material material;
    float nextLook;

    static readonly Color[] Corals =
    {
        new(0.95f, 0.47f, 0.22f), new(0.92f, 0.42f, 0.55f), new(0.58f, 0.38f, 0.78f), new(0.92f, 0.76f, 0.28f), new(0.62f, 0.82f, 0.9f), new(0.85f, 0.3f, 0.25f),
    };

    void OnEnable()
    {
        if (shader == null) { enabled = false; return; }
        material = new Material(shader) { hideFlags = HideFlags.DontSave };
    }

    void OnDisable()
    {
        foreach (var m in patches.Values) if (m != null) Destroy(m);
        patches.Clear();
        if (material != null) Destroy(material);
    }

    void Update()
    {
        using var cost = Cost.Of("Reef.Update");
        var cam = Camera.main;
        if (cam == null || material == null) return;
        var eye = new Vector2(cam.transform.position.x, cam.transform.position.z);
        if (Time.time >= nextLook)
        {
            nextLook = Time.time + 1f;
            IslandPlan.Near(seed, eye, within, islands);
            // Patches of islands the view has left are let go.
            far.Clear();
            foreach (var key in patches.Keys)
                if (!islands.Exists(p => p.seed == key.island)) far.Add(key);
            foreach (var key in far)
            {
                if (patches[(key.Item1, key.Item2, key.Item3)] != null) Destroy(patches[(key.Item1, key.Item2, key.Item3)]);
                patches.Remove((key.Item1, key.Item2, key.Item3));
            }
        }

        // The patches near the view: drawn; one not yet made is made (one a frame, the nearest first).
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
                    if (patches.TryGetValue((plan.seed, x, z), out var mesh))
                    {
                        if (mesh != null) Graphics.DrawMesh(mesh, Matrix4x4.identity, material, 0, null, 0, null, false, false);
                    }
                    else if (away < nearest)
                    {
                        nearest = away;
                        make = (plan, x, z);
                    }
                }
        }
        if (make.plan != null) patches[(make.plan.seed, make.x, make.z)] = Grow(make.plan, make.x, make.z);
    }

    // One patch of an island's sea bed: what grows at each step of a grid over it, by what the bed is there.
    Mesh Grow(IslandPlan plan, int x, int z)
    {
        var shape = new ReefShape(plan.seed * 7919 + x * 613 + z * 104729);
        const float step = 0.8f;
        var corner = plan.centre + new Vector2(x * patch, z * patch);
        for (float dz = 0f; dz < patch; dz += step)
            for (float dx = 0f; dx < patch; dx += step)
            {
                // (Every step draws its numbers whether or not anything grows there, so a thing's look
                // doesn't depend on its neighbours.)
                float chance = shape.Next(), kind = shape.Next(), big = shape.Next(), tint = shape.Next();
                var xz = corner + new Vector2(dx + (shape.Next() - 0.5f) * step, dz + (shape.Next() - 0.5f) * step);
                float bed = plan.Shape(xz, out float coral, out float rock, out _);
                if (bed > -0.45f || bed < -9f) continue;
                var at = new Vector3(xz.x, bed, xz.y);
                float room = Mathf.Min(-bed - 0.25f, 1.6f); // nothing grows up through the surface
                // On the reef itself; and on the sand, coral heads in clumps here and there (broad patches of
                // the bed have them), where the lagoon is deep enough for big ones.
                float clump = IslandPlan.Noise(xz * 0.045f + new Vector2(plan.seed % 89, 11f)), fine = IslandPlan.Noise(xz * 0.21f + new Vector2(7f, plan.seed % 53));
                bool head = coral <= 0.3f && rock <= 0.5f && clump + fine * 0.6f > 0.22f;
                if (coral > 0.3f || head)
                {
                    if (chance > thick * (head ? 0.75f : 0.5f + 0.5f * coral)) continue;
                    var colour = Corals[(int)(tint * Corals.Length) % Corals.Length] * (0.8f + 0.3f * big);
                    float size = Mathf.Min((head ? 0.6f : 0.45f) + 1.2f * big * big, room);
                    if (kind < 0.36f) shape.Branching(at, size * 1.3f, colour);
                    else if (kind < 0.62f) shape.Boulder(at, size * 0.6f, Color.Lerp(colour, new Color(0.5f, 0.52f, 0.28f), 0.6f), 0.25f);
                    else if (kind < 0.8f) shape.Table(at, size * 1.2f, Color.Lerp(colour, new Color(0.75f, 0.68f, 0.5f), 0.4f));
                    else if (kind < 0.93f) shape.Fan(at, size, Color.Lerp(colour, new Color(0.7f, 0.15f, 0.3f), 0.5f));
                    else shape.Grass(at, Mathf.Min(0.5f + 0.5f * big, room), new Color(0.35f, 0.5f, 0.2f));
                }
                else if (rock > 0.5f)
                {
                    if (chance > thick * 0.7f) continue;
                    if (kind < 0.45f) shape.Boulder(at, Mathf.Min(0.3f + 0.7f * big, room), new Color(0.42f, 0.4f, 0.37f), 0.45f);
                    else shape.Grass(at, Mathf.Min(0.6f + 0.9f * big, room), new Color(0.3f, 0.42f, 0.16f)); // weed on the rocks
                }
                else
                {
                    // Sand: sea grass, in beds (broad patches of the bed have it, the rest is bare).
                    if (IslandPlan.Noise(xz * 0.06f + new Vector2(plan.seed % 97, 3f)) < 0.06f || chance > thick) continue;
                    shape.Grass(at, Mathf.Min(0.45f + 0.6f * big, room), new Color(0.2f, 0.55f, 0.28f));
                }
            }
        return shape.verts.Count == 0 ? null : shape.Build($"Reef {plan.seed} {x} {z}");
    }
}
