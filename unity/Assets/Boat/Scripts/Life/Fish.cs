using System.Collections.Generic;
using UnityEngine;

// The fish near the view (D14; Shoal.cs is where each school and pack should be, and when a pack
// strikes). Each fish here is a body that follows its school: it keeps with the others (toward the
// school's middle, the way the school is going, not too close to its neighbours), stays between the
// surface and the bed, and bolts from a hunter or a swimmer that comes near, so a school opens round
// whatever drives through it and closes again behind. Hunters follow their pack's middle, loosely
// when they lurk, flat out on a strike. Drawn many at a time (one draw a kind).
//
// Bodies are for the eye, on each machine; where the schools are and when they are struck is the
// same for everyone.
public class Fish : MonoBehaviour
{
    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    public Shader shader;
    public int seed = 1;
    [Tooltip("Schools whose home water is within this of the view have bodies (m): a little further than the water lets you see, and than you can make out a fish from a boat.")]
    public float within = 70f;
    [Tooltip("Fish are drawn this many times their real length (as the birds are): a hand's length of fish is lost in the water at ten paces.")]
    public float larger = 1.7f;

    class School
    {
        public Shoal shoal;
        public Vector3[] at, going;
        public float[] beat;
        public Vector3 middle, was, heading;
        public bool placed, striking;
    }

    List<Shoal> near = new(), found = new();
    readonly List<IslandPlan> islands = new(), foundIslands = new();
    System.Threading.Tasks.Task looking;

    void Gather()
    {
        gone.Clear();
        foreach (int key in schools.Keys) gone.Add(key);
        foreach (var shoal in near)
        {
            gone.Remove(shoal.seed);
            if (schools.ContainsKey(shoal.seed)) continue;
            int n = shoal.kind.count;
            schools[shoal.seed] = new School { shoal = shoal, at = new Vector3[n], going = new Vector3[n], beat = new float[n] };
        }
        foreach (int key in gone) schools.Remove(key);
    }
    readonly Dictionary<int, School> schools = new();
    readonly List<int> gone = new();
    readonly List<Vector3> threats = new();
    readonly Dictionary<FishKind, Mesh> meshes = new();
    readonly Dictionary<FishKind, Material> materials = new();
    readonly Matrix4x4[] matrices = new Matrix4x4[1023];
    readonly Vector4[] swims = new Vector4[1023];
    MaterialPropertyBlock block;
    float nextLook;

    static readonly int SwimId = Shader.PropertyToID("_FishSwim"), BackId = Shader.PropertyToID("_Back"), BellyId = Shader.PropertyToID("_Belly");

    /// <summary>The fish in the scene, if there are any.</summary>
    public static Fish Instance { get; private set; }

    void OnEnable()
    {
        Instance = this;
        block = new MaterialPropertyBlock();
        if (shader == null) return;
        foreach (var kind in FishKind.All)
        {
            meshes[kind] = FishShape.Build(kind);
            var m = new Material(shader) { hideFlags = HideFlags.DontSave, enableInstancing = true };
            m.SetColor(BackId, kind.back);
            m.SetColor(BellyId, kind.belly);
            materials[kind] = m;
        }
    }

    void OnDisable()
    {
        if (Instance == this) Instance = null;
        foreach (var m in meshes.Values) Destroy(m);
        foreach (var m in materials.Values) Destroy(m);
        meshes.Clear();
        materials.Clear();
        schools.Clear();
    }

    /// <summary>What is in the water near the view, in words (for the debug panel).</summary>
    public string Seen()
    {
        int prey = 0, packs = 0;
        bool strike = false;
        foreach (var s in schools.Values)
        {
            if (s.shoal.kind.hunter) packs++; else prey++;
            strike |= s.striking;
        }
        return prey + packs == 0 ? "none near" : $"{prey} school{(prey == 1 ? "" : "s")}, {packs} hunter{(packs == 1 ? "" : "s")}{(strike ? ", one striking" : "")}";
    }

    void Update()
    {
        using var cost = Cost.Of("Fish.Update");
        var cam = Camera.main;
        var sea = theSea;
        if (cam == null || !sea.Here || materials.Count == 0) return;
        var eye = cam.transform.position;
        float dt = GameClock.StepAtMost(0.05f);
        double clock = GameClock.World;
        if (GameClock.Reached(nextLook) && looking == null)
        {
            nextLook = GameClock.Next(2f);
            var xz = new Vector2(eye.x, eye.z);
            if (GameClock.Scripted)
            {
                Shoal.Near(seed, xz, within, near, islands);
                Gather();
            }
            else
            {
                int worldSeed = seed;
                float reach = within;
                looking = System.Threading.Tasks.Task.Run(() => Shoal.Near(worldSeed, xz, reach, found, foundIslands));
            }
        }
        if (looking != null && looking.IsCompleted)
        {
            if (!looking.IsFaulted) (near, found) = (found, near);
            looking = null;
            Gather();
        }

        // Where every school and pack is now; and what the prey must keep clear of: the hunters, and a swimmer.
        threats.Clear();
        foreach (var s in schools.Values)
        {
            s.was = s.placed ? s.middle : Vector3.zero;
            s.striking = false;
            s.middle = s.shoal.kind.hunter ? s.shoal.PackMiddle(clock, near) : s.shoal.Middle(clock);
            if (s.shoal.kind.hunter) s.striking = s.shoal.Striking(clock, near, out _, out _);
            s.middle.y += sea.Level;
            if (!s.placed)
            {
                // Laid out round the middle on a fixed scatter.
                for (int i = 0; i < s.at.Length; i++)
                {
                    float a = i * 2.39996f, r = s.shoal.kind.apart * Mathf.Sqrt(i + 0.5f) * 0.8f;
                    s.at[i] = s.middle + new Vector3(Mathf.Cos(a) * r, Mathf.Sin(i * 1.7f) * r * 0.35f, Mathf.Sin(a) * r);
                    s.going[i] = new Vector3(Mathf.Cos(a + 1.5f), 0f, Mathf.Sin(a + 1.5f)) * s.shoal.kind.cruise;
                    s.beat[i] = i * 0.73f;
                }
                s.was = s.middle;
                s.placed = true;
            }
            var moved = (s.middle - s.was) / Mathf.Max(dt, 1e-4f);
            s.heading = Vector3.Lerp(s.heading, moved, 1f - Mathf.Exp(-dt / 1.5f));
        }
        foreach (var s in schools.Values)
            if (s.shoal.kind.hunter)
                foreach (var p in s.at) threats.Add(p);
        var swimmer = Crews.Here;
        bool inWater = swimmer is Behaviour shown && shown.isActiveAndEnabled && !swimmer.Aboard && swimmer.Swimming;
        var diver = inWater ? swimmer.transform.position + Vector3.up * 1.2f : Vector3.zero;

        foreach (var s in schools.Values)
        {
            if (s.shoal.kind.hunter) Hunt(s, dt);
            else Swim(s, sea, inWater, diver, dt);
        }
        Draw(eye);
    }

    // A school of prey: each keeps with the rest, and clear of what would eat it.
    void Swim(School s, ISea sea, bool inWater, Vector3 diver, float dt)
    {
        var kind = s.shoal.kind;
        int n = s.at.Length;
        float top = sea.Level - 0.45f, bottom = s.shoal.bed + 0.4f;
        float hold = kind.apart * Mathf.Sqrt(n) * 0.75f; // about how far the school reaches from its middle
        for (int i = 0; i < n; i++)
        {
            var p = s.at[i];
            var v = s.going[i];
            // Toward the middle, the harder the further out; and along the school's own way.
            var toMiddle = s.middle - p;
            var want = toMiddle * (0.35f * Mathf.Max(toMiddle.magnitude / Mathf.Max(hold, 0.1f) - 0.35f, 0f)) + s.heading * 0.6f;
            // Round the middle, each in its own place in the wheel, so a school at rest still moves.
            want += Vector3.Cross(Vector3.up, toMiddle).normalized * (kind.cruise * 0.7f);
            // Not too near its neighbours (the next few in the list are near enough to count).
            for (int k = 1; k <= 5; k++)
            {
                var away = p - s.at[(i + k * 7) % n];
                float d = away.magnitude;
                if (d < kind.apart && d > 1e-4f) want += away / d * ((kind.apart - d) / kind.apart * 2.5f);
            }
            // Away from a hunter, or a swimmer: the nearer, the harder, and at a fleeing speed.
            float fear = 0f;
            foreach (var t in threats) Flee(p, t, 5.5f, ref want, ref fear);
            if (inWater) Flee(p, diver, 3f, ref want, ref fear);
            float fastest = Mathf.Lerp(kind.cruise * 1.6f, kind.burst, fear);
            v += want * (dt * Mathf.Lerp(1.6f, 6f, fear));
            // Between the surface and the bed.
            if (p.y > top) v.y -= (p.y - top) * 8f * dt + 0.5f * dt;
            if (p.y < bottom) v.y += (bottom - p.y) * 8f * dt + 0.5f * dt;
            v.y *= 1f - 1.5f * dt; // fish swim level, mostly
            float speed = v.magnitude;
            if (speed > fastest) v *= Mathf.Lerp(1f, fastest / speed, 1f - Mathf.Exp(-dt / 0.3f));
            if (speed < kind.cruise * 0.5f) v += (speed > 1e-3f ? v / speed : Vector3.forward) * (kind.cruise * dt);
            s.going[i] = v;
            s.at[i] = p + v * dt;
            s.beat[i] += dt * (5f + 9f * v.magnitude / kind.cruise);
        }
    }

    static void Flee(Vector3 p, Vector3 from, float within, ref Vector3 want, ref float fear)
    {
        var away = p - from;
        float d = away.magnitude;
        if (d >= within || d < 1e-4f) return;
        float near = 1f - d / within;
        want += away / d * (near * 9f);
        fear = Mathf.Max(fear, near);
    }

    // A pack: each hunter makes for its own place about the pack's middle, fast when the pack strikes.
    void Hunt(School s, float dt)
    {
        var kind = s.shoal.kind;
        float fastest = s.striking ? kind.burst : kind.cruise * 1.5f;
        for (int i = 0; i < s.at.Length; i++)
        {
            float a = i * 2.1f;
            var place = s.middle + new Vector3(Mathf.Cos(a), 0.3f * Mathf.Sin(a * 1.3f), Mathf.Sin(a)) * (kind.apart * (s.at.Length > 1 ? 1f : 0f));
            var to = place - s.at[i];
            var v = s.going[i] + to * (dt * (s.striking ? 4f : 1.2f));
            float speed = v.magnitude;
            if (speed > fastest) v *= fastest / speed;
            v *= 1f - 0.4f * dt;
            s.going[i] = v;
            s.at[i] += v * dt;
            s.beat[i] += dt * (3f + 7f * v.magnitude / kind.cruise);
        }
    }

    void Draw(Vector3 eye)
    {
        foreach (var kind in FishKind.All)
        {
            int n = 0;
            foreach (var s in schools.Values)
            {
                if (s.shoal.kind != kind || !s.placed) continue;
                if ((s.middle - eye).sqrMagnitude > (within + 30f) * (within + 30f)) continue;
                for (int i = 0; i < s.at.Length; i++)
                {
                    var v = s.going[i];
                    var facing = v.sqrMagnitude > 1e-4f ? Quaternion.LookRotation(v.normalized, Vector3.up) : Quaternion.identity;
                    matrices[n] = Matrix4x4.TRS(s.at[i], facing, Vector3.one * (kind.length * larger * (0.85f + 0.3f * ((i * 37) % 10) / 10f)));
                    swims[n] = new Vector4(s.beat[i], Mathf.Clamp(0.5f + v.magnitude / kind.cruise * 0.5f, 0.5f, 1.6f), 0f, 0f);
                    if (++n == matrices.Length)
                    {
                        Flush(kind, n);
                        n = 0;
                    }
                }
            }
            if (n > 0) Flush(kind, n);
        }
    }

    void Flush(FishKind kind, int n)
    {
        block.SetVectorArray(SwimId, swims);
        Graphics.DrawMeshInstanced(meshes[kind], 0, materials[kind], matrices, n, block, UnityEngine.Rendering.ShadowCastingMode.Off, false);
    }
}
