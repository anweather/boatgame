using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

// The birds in the scene (D14). Where each bird should be and what it is doing is its colony's to say
// (Colony.cs: plain arithmetic from the seed, the hour and the clock). Flocks.cs, plain too, gives the
// birds near the view bodies that fly after those places: they keep apart from their flock-mates, bank into their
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

    public float Scale => TrueSize.On ? 1f : larger;

    readonly Flocks flocks = new(Storm, (at, radius) => Wake.Splash(at, radius, 0.05f));
    readonly Dictionary<BirdKind, Mesh> meshes = new();
    readonly Dictionary<BirdKind, Material> materials = new();
    readonly Matrix4x4[] matrices = new Matrix4x4[1023];
    readonly Vector4[] wings = new Vector4[1023];
    MaterialPropertyBlock block;
    float nextLook, nextHeard;
    Task<BirdsAround> looking;
    readonly BirdDots dots = new();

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
        looking = null;
        flocks.Clear();
        dots.Clear();
        BirdStartle.Forget();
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
            using var asking = Cost.Of(Looking);
            nextLook = GameClock.Next(2f);
            var from = new Vector2(eye.x, eye.z);
            if (GameClock.Scripted) flocks.Look(seed, from, drawWithin, hour, clock);
            else looking ??= Asked(seed, from, drawWithin);
        }
        if (looking != null && looking.IsCompleted) TakeUp(hour, clock);
        if (TrueSize.On && GameClock.Reached(nextHeard))
        {
            nextHeard = GameClock.Next(0.5f);
            Hear(clock);
        }
        using (Cost.Of(Flying)) flocks.Fly(eye, drawWithin, theSea.Level, hour, clock, dt);
        using (Cost.Of(Drawing)) Draw(cam, clock);
    }

    static Task<BirdsAround> Asked(int seed, Vector2 from, float within) => LowWork.First(() => BirdsAround.Of(seed, from, within));

    void TakeUp(float hour, double clock)
    {
        using var taking = Cost.Of(Looking);
        var asked = looking;
        looking = null;
        if (asked.IsFaulted) Debug.LogException(asked.Exception);
        else if (asked.Result.StillStands) flocks.Take(asked.Result, drawWithin, hour, clock);
        else nextLook = 0f;
    }

    void Hear(double clock)
    {
        foreach (var f in flocks.All)
        {
            if (f.colony.kind.pirate || f.colony.kind.hunter) continue;
            foreach (var one in Crews.Shared)
            {
                if (!Crews.Alive(one)) continue;
                BirdStartle.Hears(f.colony.seed, f.colony.roost, one.Feet, WaterCalls.Calling.Contains(one.Who) ? BirdStartle.Shout : one.Deck != null ? BirdStartle.Boat : BirdStartle.Foot, clock);
            }
            if (Crews.Shared.Count == 0 && Crews.Here is { } here) BirdStartle.Hears(f.colony.seed, f.colony.roost, here.transform.position, here.Aboard ? BirdStartle.Boat : BirdStartle.Foot, clock);
        }
    }

    static float Storm(Vector2 xz) => SkyInScene.Handed.Here ? Mathf.Max(SkyInScene.Handed.WeatherAt(xz).storm, StormsAtHome.BirdsIn(SkyInScene.Handed.Seed, World.Of(xz), GameClock.World, Pace.Settings)) : 0f;

    static Color FarOff(BirdKind kind) => Color.Lerp(kind.top, kind.under, 0.5f) * 0.6f;

    void Draw(Camera cam, double clock)
    {
        if (TrueSize.On) dots.Begin(cam);
        foreach (var kind in BirdKind.All)
        {
            int n = 0;
            foreach (var f in flocks.All)
            {
                if (f.colony.kind != kind) continue;
                for (int i = 0; i < f.colony.count; i++)
                {
                    if (!f.live[i]) continue;
                    bool sits = f.perched[i];
                    if (dots.Takes(f.at[i], kind.span, FarOff(kind))) continue;
                    matrices[n] = Matrix4x4.TRS(f.at[i] + (sits ? Vector3.up * (kind.span * 0.08f) : Vector3.zero), sits ? Quaternion.Euler(-12f, i * 137.5f, 0f) : f.facing[i], Vector3.one * (kind.span * Scale));
                    if (sits && f.plan[i].doing == BirdDoing.Flat) matrices[n] = matrices[n] * Matrix4x4.Scale(new Vector3(Hushes.FlatWide, Hushes.FlatHigh, Hushes.FlatWide));
                    bool stoops = kind.hunter && f.plan[i].doing == BirdDoing.Stooping;
                    float depth = sits ? 0f : BirdWings.Depth(kind, f.plan[i].doing, f.plan[i].diving, f.after[i] >= 0, i, clock);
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
        if (TrueSize.On) dots.Draw();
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
            foreach (var f in flocks.All)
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
        foreach (var f in flocks.All)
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
            foreach (var f in flocks.All)
                for (int i = 0; i < f.colony.count; i++)
                    if (f.live[i]) n++;
            return n;
        }
    }
}
