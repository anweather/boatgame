using System.Collections.Generic;
using System.Text;
using UnityEngine;

// The birds in the scene (D14). Where each bird should be and what it is doing is its colony's to say
// (Colony.cs: plain arithmetic from the seed, the hour and the clock). This gives the birds near the
// view bodies that fly after those places: they keep apart from their flock-mates, bank into their
// turns, beat or glide by their kind, sit when they should be sitting, and splash when they dive.
//
// Two things happen only here, between bodies that meet:
//   - a pirate (the frigatebird) that has gone hungry long enough picks a bird near it that has just
//     caught a fish and chases it; if it closes, the bird drops its catch and the pirate has eaten;
//   - a bird with a pirate close behind it flees.
// Neither changes where anyone should be: the chase over, each flies back to its place.
//
// The birds are drawn many at a time (one draw a kind), and only within sight of the view.
public class Birds : MonoBehaviour
{
    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    public Material material;
    [Tooltip("The world's seed (D2).")]
    public int seed = 1;
    [Tooltip("How far from the view birds are given bodies and drawn (m).")]
    public float drawWithin = 1500f;
    [Tooltip("Birds are drawn this much larger than life, so they can be read at a distance.")]
    public float larger = 1.7f;

    public static Birds Instance { get; private set; }

    sealed class Flock
    {
        public Colony colony;
        public float storm;
        public Colony robs;
        public Vector3[] at, speed;
        public Quaternion[] facing;
        public float[] beat, carrying, hungry, chased, taken, eating;
        public bool[] live, perched, under;
        public BirdAt[] plan;
        public int[] after;
        public Flock[] afterIn;
    }

    readonly List<Colony> colonies = new();
    readonly List<IslandPlan> islands = new(), scratchIslands = new();
    readonly List<Colony> scratch = new();
    readonly Dictionary<int, Flock> flocks = new();
    readonly List<int> gone = new();
    readonly List<Vector3> chasers = new();
    readonly Dictionary<BirdKind, Mesh> meshes = new();
    readonly Dictionary<BirdKind, Material> materials = new();
    readonly Matrix4x4[] matrices = new Matrix4x4[1023];
    readonly Vector4[] wings = new Vector4[1023];
    MaterialPropertyBlock block;
    float nextLook;
    int frame;

    const int UnseenEvery = 8;

    static readonly int WingsId = Shader.PropertyToID("_BirdWings"), TopId = Shader.PropertyToID("_Top"), UnderId = Shader.PropertyToID("_Under");

    void OnEnable()
    {
        Instance = this;
        block = new MaterialPropertyBlock();
        Sky.Framed += KeepHour;
        if (material == null) return;
        foreach (var kind in BirdKind.All)
        {
            meshes[kind] = BirdShape.Build(kind);
            var m = new Material(material) { hideFlags = HideFlags.DontSave, enableInstancing = true };
            m.SetColor(TopId, kind.top);
            m.SetColor(UnderId, kind.under);
            materials[kind] = m;
        }
    }

    void OnDisable()
    {
        Sky.Framed -= KeepHour;
        Colony.hourStandsStill = true;
        if (Instance == this) Instance = null;
        foreach (var m in meshes.Values) Destroy(m);
        foreach (var m in materials.Values) Destroy(m);
        meshes.Clear();
        materials.Clear();
        flocks.Clear();
    }

    static void KeepHour(WeatherHereNow now) => Colony.hourStandsStill = now.hourByHand;

    public static float Hour => SkyInScene.Handed.Here ? SkyInScene.Handed.Hour : 12f;

    public const string Looking = "Birds.Look", Flying = "Birds.Fly", Drawing = "Birds.Draw";

    void Update()
    {
        using var cost = Cost.Of("Birds.Update");
        var cam = Camera.main;
        if (cam == null || materials.Count == 0) return;
        var eye = cam.transform.position;
        float hour = Hour, dt = GameClock.StepAtMost(0.05f);
        double clock = GameClock.World;
        if (GameClock.Reached(nextLook))
        {
            using var looking = Cost.Of(Looking);
            nextLook = GameClock.Next(2f);
            Look(new Vector2(eye.x, eye.z), hour, clock);
        }
        frame++;
        using (Cost.Of(Flying))
        {
            GatherChasers();
            foreach (var flock in flocks.Values) Fly(flock, eye, hour, clock, dt);
        }
        using (Cost.Of(Drawing)) Draw();
    }

    void Look(Vector2 eye, float hour, double clock)
    {
        Colony.Near(seed, eye, drawWithin, colonies, islands);
        gone.Clear();
        foreach (int key in flocks.Keys) gone.Add(key);
        foreach (var colony in colonies)
        {
            gone.Remove(colony.seed);
            if (!flocks.TryGetValue(colony.seed, out var flock))
            {
                int n = colony.count;
                flocks[colony.seed] = flock = new Flock
                {
                    colony = colony, at = new Vector3[n], speed = new Vector3[n], facing = new Quaternion[n], beat = new float[n],
                    carrying = new float[n], hungry = new float[n], chased = new float[n], taken = new float[n], eating = new float[n], live = new bool[n], perched = new bool[n],
                    under = new bool[n], plan = new BirdAt[n], after = new int[n], afterIn = new Flock[n],
                };
                for (int i = 0; i < n; i++)
                {
                    flock.after[i] = -1;
                    flock.hungry[i] = (i * 7919 % 40);
                    flock.facing[i] = Quaternion.Euler(0f, i * 137.5f, 0f);
                }
            }
            flock.storm = Storm(new Vector2(colony.roost.x, colony.roost.z));
            flock.robs = colony.kind.pirate ? Colony.Robbed(seed, colony, hour, clock, Storm, scratch, scratchIslands) : null;
        }
        foreach (int key in gone) flocks.Remove(key);
    }

    void GatherChasers()
    {
        chasers.Clear();
        foreach (var other in flocks.Values)
        {
            if (!other.colony.kind.pirate && !other.colony.kind.hunter) continue;
            for (int j = 0; j < other.colony.count; j++)
                if (other.live[j]) chasers.Add(other.at[j]);
        }
    }

    static float Storm(Vector2 xz) => SkyInScene.Handed.Here ? SkyInScene.Handed.WeatherAt(xz).storm : 0f;

    void Fly(Flock f, Vector3 eye, float hour, double clock, float dt)
    {
        var colony = f.colony;
        var kind = colony.kind;
        Vector2? prey = f.robs != null ? f.robs.Ground(clock) : null;
        var shared = colony.Now(hour, clock, f.storm, prey, Hushes.Over(colony.island, clock));
        float within = drawWithin * drawWithin, sea = theSea.Level;
        for (int i = 0; i < colony.count; i++)
        {
            if (f.taken[i] > 0f)
            {
                f.taken[i] -= dt;
                f.live[i] = false;
                continue;
            }
            if (!f.live[i] && (frame + i) % UnseenEvery != 0) continue;
            var plan = colony.At(i, hour, clock, f.storm, shared);
            f.plan[i] = plan;
            float away = (plan.at - eye).sqrMagnitude;
            if (!f.live[i])
            {
                if (away > within) continue;
                f.live[i] = true;
                f.at[i] = plan.at;
                f.speed[i] = Vector3.zero;
                f.perched[i] = plan.perched;
            }
            else if (away > within * 1.3f)
            {
                f.live[i] = false;
                f.after[i] = -1;
                continue;
            }

            var goal = plan.at;
            var to = goal - f.at[i];
            if (plan.perched && to.sqrMagnitude < 2.5f)
            {
                f.perched[i] = true;
                f.at[i] = goal;
                f.speed[i] = Vector3.zero;
                continue;
            }
            f.perched[i] = false;
            float fastest = kind.speed * (plan.doing == BirdDoing.Alarmed ? 2.2f : 1.5f);

            if (kind.hunter)
            {
                if (f.eating[i] > 0f)
                {
                    f.eating[i] -= dt;
                    goal = colony.At(i, 0f, clock, 0f, shared).at;
                    to = goal - f.at[i];
                    if (to.sqrMagnitude < 2.5f)
                    {
                        f.perched[i] = true;
                        f.at[i] = goal;
                        f.speed[i] = Vector3.zero;
                        continue;
                    }
                }
                else if (plan.doing == BirdDoing.Stooping)
                {
                    fastest = kind.speed * 2.6f;
                    float best = 45f * 45f;
                    Flock quarry = null;
                    int which = -1;
                    foreach (var other in flocks.Values)
                    {
                        if (other.colony.kind.hunter || other.colony.kind.pirate) continue;
                        for (int j = 0; j < other.colony.count; j++)
                        {
                            if (!other.live[j] || other.perched[j]) continue;
                            float sq = (other.at[j] - f.at[i]).sqrMagnitude;
                            if (sq < best)
                            {
                                best = sq;
                                quarry = other;
                                which = j;
                            }
                        }
                    }
                    if (quarry != null)
                    {
                        goal = quarry.at[which];
                        to = goal - f.at[i];
                        if (best < 9f)
                        {
                            quarry.taken[which] = 90f;
                            f.eating[i] = 30f;
                        }
                    }
                }
            }
            else if (kind.pirate)
            {
                f.hungry[i] += dt;
                if (f.after[i] < 0 && f.hungry[i] > 28f && plan.doing == BirdDoing.Soaring) Pick(f, i);
                if (f.after[i] >= 0)
                {
                    var prey2 = f.afterIn[i];
                    int j = f.after[i];
                    f.chased[i] += dt;
                    if (prey2 == null || j >= prey2.live.Length || !prey2.live[j] || prey2.carrying[j] <= 0f || f.chased[i] > 16f) f.after[i] = -1;
                    else
                    {
                        goal = prey2.at[j];
                        to = goal - f.at[i];
                        fastest = kind.speed * 2.3f;
                        if (to.sqrMagnitude < 14f)
                        {
                            prey2.carrying[j] = 0f;
                            f.hungry[i] = 0f;
                            f.after[i] = -1;
                        }
                    }
                }
            }
            else if (f.carrying[i] > 0f) f.carrying[i] -= dt;

            if (to.sqrMagnitude > 600f * 600f)
            {
                f.at[i] = goal;
                f.speed[i] = Vector3.zero;
                continue;
            }
            var want = Vector3.ClampMagnitude(to * 0.9f, fastest);
            var push = (want - f.speed[i]) * 2.4f;
            float apart = kind.apart;
            for (int k = 0, near = Colony.NeighbourCount(colony.count); k < near; k++)
            {
                int j = Colony.Neighbour(i, k, colony.count);
                if (!f.live[j] || f.perched[j]) continue;
                var d = f.at[i] - f.at[j];
                float sq = d.sqrMagnitude;
                if (sq < apart * apart && sq > 1e-4f) push += d * ((apart - Mathf.Sqrt(sq)) / Mathf.Sqrt(sq) * 5f);
            }
            if (!kind.pirate && !kind.hunter)
                foreach (var chaser in chasers)
                {
                    var d = f.at[i] - chaser;
                    float sq = d.sqrMagnitude;
                    if (sq < 40f * 40f && sq > 0.01f) push += d.normalized * (22f * (1f - Mathf.Sqrt(sq) / 40f)) + Vector3.down * 3f;
                }
            f.speed[i] += push * dt;
            f.at[i] += f.speed[i] * dt;
            float floor = sea + (plan.diving ? 0.1f : 0.8f);
            if (f.at[i].y < floor)
            {
                f.at[i].y = floor;
                f.speed[i].y = Mathf.Max(f.speed[i].y, 0f);
            }
            bool down = plan.diving && f.at[i].y < sea + 0.6f;
            if (down && !f.under[i])
            {
                Wake.Splash(new Vector3(f.at[i].x, sea, f.at[i].z), 0.3f + kind.span * 0.25f, 0.05f);
                if ((i * 31 + (int)(clock / 7.0)) % 3 != 0) f.carrying[i] = 18f;
            }
            f.under[i] = down;

            if (f.speed[i].sqrMagnitude > 1f)
            {
                var ahead = f.speed[i].normalized;
                var right = Vector3.Cross(Vector3.up, ahead);
                float bank = right.sqrMagnitude > 1e-4f ? Mathf.Clamp(Vector3.Dot(push, right.normalized) * -0.05f, -0.9f, 0.9f) : 0f;
                var look = Quaternion.LookRotation(ahead, Vector3.up) * Quaternion.Euler(0f, 0f, bank * Mathf.Rad2Deg);
                f.facing[i] = Quaternion.Slerp(f.facing[i], look, 1f - Mathf.Exp(-dt * 6f));
            }
            f.beat[i] += dt * (kind.pirate ? 3f : kind.hunter ? 9f : kind == BirdKind.Booby ? 17f : 26f) * (0.85f + 0.3f * ((i * 37 % 10) / 10f));
        }
    }

    void Pick(Flock f, int i)
    {
        float best = 320f * 320f;
        foreach (var other in flocks.Values)
        {
            if (other.colony.kind.pirate) continue;
            for (int j = 0; j < other.colony.count; j++)
            {
                if (!other.live[j] || other.carrying[j] <= 0f) continue;
                float sq = (other.at[j] - f.at[i]).sqrMagnitude;
                if (sq < best)
                {
                    best = sq;
                    f.after[i] = j;
                    f.afterIn[i] = other;
                    f.chased[i] = 0f;
                }
            }
        }
    }

    void Draw()
    {
        foreach (var kind in BirdKind.All)
        {
            int n = 0;
            foreach (var f in flocks.Values)
            {
                if (f.colony.kind != kind) continue;
                for (int i = 0; i < f.colony.count; i++)
                {
                    if (!f.live[i]) continue;
                    bool sits = f.perched[i];
                    matrices[n] = Matrix4x4.TRS(f.at[i] + (sits ? Vector3.up * (kind.span * 0.08f) : Vector3.zero), sits ? Quaternion.Euler(-12f, i * 137.5f, 0f) : f.facing[i], Vector3.one * (kind.span * larger));
                    if (sits && f.plan[i].doing == BirdDoing.Flat) matrices[n] = matrices[n] * Matrix4x4.Scale(new Vector3(Hushes.FlatWide, Hushes.FlatHigh, Hushes.FlatWide));
                    bool stoops = kind.hunter && f.plan[i].doing == BirdDoing.Stooping;
                    float depth = sits ? 0f : kind.pirate ? (f.after[i] >= 0 ? 0.5f : 0.1f) : kind.hunter ? (stoops ? 0.1f : 0.3f) : f.plan[i].diving ? 0.2f : 1f;
                    wings[n] = new Vector4(f.beat[i], depth, sits ? 1f : f.plan[i].diving || stoops ? 0.55f : 0f, 0f);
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

    void Flush(BirdKind kind, int n)
    {
        block.SetVectorArray(WingsId, wings);
        Graphics.DrawMeshInstanced(meshes[kind], 0, materials[kind], matrices, n, block, UnityEngine.Rendering.ShadowCastingMode.Off, false);
    }

    public string Seen()
    {
        var cam = Camera.main;
        if (cam == null) return "";
        var text = new StringBuilder();
        foreach (var kind in BirdKind.All)
        {
            int flying = 0, fishing = 0, sitting = 0, homing = 0, soaring = 0, alarmed = 0, stooping = 0;
            var toward = Vector3.zero;
            foreach (var f in flocks.Values)
            {
                if (f.colony.kind != kind) continue;
                for (int i = 0; i < f.colony.count; i++)
                {
                    if (!f.live[i]) continue;
                    if (f.perched[i]) sitting++;
                    else if (f.plan[i].doing == BirdDoing.Fishing) fishing++;
                    else if (f.plan[i].doing == BirdDoing.Soaring || f.plan[i].doing == BirdDoing.Loitering || f.plan[i].doing == BirdDoing.Patrolling) soaring++;
                    else if (f.plan[i].doing == BirdDoing.Stooping) stooping++;
                    else if (f.plan[i].doing == BirdDoing.Alarmed) alarmed++;
                    else
                    {
                        flying++;
                        if (f.plan[i].doing == BirdDoing.Homing || f.plan[i].doing == BirdDoing.Carrying)
                        {
                            homing++;
                            toward += new Vector3(f.speed[i].x, 0f, f.speed[i].z).normalized;
                        }
                    }
                }
            }
            int all = flying + fishing + sitting + soaring + alarmed + stooping;
            if (all == 0) continue;
            if (text.Length > 0) text.Append("; ");
            text.Append($"{all} {kind.name}{(all > 1 ? "s" : "")}");
            var parts = new List<string>();
            if (fishing > 0) parts.Add($"{fishing} fishing");
            if (soaring > 0) parts.Add($"{soaring} {(kind.hunter ? "circling" : "soaring")}");
            if (stooping > 0) parts.Add($"{stooping} coming down on the roost");
            if (alarmed > 0) parts.Add($"{alarmed} up in alarm");
            if (sitting > 0) parts.Add($"{sitting} sitting");
            if (homing > 0 && toward.sqrMagnitude > 0.01f) parts.Add($"{homing} flying home toward {(Mathf.Atan2(toward.x, toward.z) * Mathf.Rad2Deg + 360f) % 360f:000}");
            if (parts.Count > 0) text.Append(" (" + string.Join(", ", parts) + ")");
        }
        return text.Length > 0 ? text.ToString() : "none in sight";
    }

    public bool Find(BirdKind kind, BirdDoing doing, out Vector3 at, out Vector3 heading)
    {
        foreach (var f in flocks.Values)
        {
            if (f.colony.kind != kind) continue;
            for (int i = 0; i < f.colony.count; i++)
                if (f.live[i] && f.plan[i].doing == doing)
                {
                    at = f.at[i];
                    heading = f.speed[i];
                    return true;
                }
        }
        at = heading = Vector3.zero;
        return false;
    }

    public int Live
    {
        get
        {
            int n = 0;
            foreach (var f in flocks.Values)
                for (int i = 0; i < f.colony.count; i++)
                    if (f.live[i]) n++;
            return n;
        }
    }
}
