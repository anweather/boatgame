using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// The water's own small waves round the view (D12): hulls, oar blades, a swimmer and anything that
// falls in push ripples into a texture that follows the camera, and leave foam that fades. The sea's
// shader bends its surface by them and whitens it with the foam, so a boat has a bow wave and a wake
// and a dropped thing leaves rings.
//
// How: each frame every body is drawn from above into a texture as "how much of the water here does
// it take up" (Wake.shader, Body). Where that changes, water is pushed (a bow coming) or let fall (a
// stern leaving), and a wave equation carries the push outward (Step). The ripples run slower than a
// boat sails, so they trail off the bow in a V.
//
// For looks only, on each machine: the ripples never move a boat, so the sea stays one function (D3).
public class Wake : MonoBehaviour
{
    public Shader shader;
    [Tooltip("The texture's side (texels) and the square of sea it covers (m).")]
    public int size = 1024;
    public float span = 128f;
    [Tooltip("How fast the ripples run (m/s): slower than a boat, so a wake is a V.")]
    public float speed = 1f;
    [Tooltip("How much of a ripple's motion is lost a second.")]
    public float damping = 0.9f;
    [Tooltip("How high the water heaps (m) where a body comes into it.")]
    public float push = 0.035f;
    [Tooltip("How long foam lasts (s).")]
    public float foamLife = 7f;
    [Tooltip("How long the foam of a slam, a splash or a hull heaving in place lasts (s): a burst, not a trail.")]
    public float burstLife = 1.2f;
    [Tooltip("A hull leaves a faint lasting trail as wide as itself from this speed (m/s), as white as trailWhite this much faster.")]
    public float trailFrom = 0.3f, trailFull = 1.5f, trailWhite = 0.4f;

    const float StepTime = 1f / 60f;

    struct Splashed
    {
        public Vector3 at;
        public float radius, depth;
    }

    static readonly List<Splashed> splashes = new();

    /// <summary>Something hit the water: a round push down of a radius and a depth (m), which runs out in rings.</summary>
    public static void Splash(Vector3 at, float radius, float depth) =>
        splashes.Add(new Splashed { at = at, radius = radius, depth = depth });

    RenderTexture now, next, bodies, burstNow, burstNext;
    readonly RenderTargetIdentifier[] stepTargets = new RenderTargetIdentifier[2];
    Material material;
    CommandBuffer cmd;
    MaterialPropertyBlock block, whole, thin;
    Mesh quad, cube;
    Vector2 corner;
    bool placed;
    float owed, nextLook;
    public const float BladesLookedEvery = 10f;
    IReadOnlyList<ISeaHull> hulls = new List<ISeaHull>();
    IReadOnlyList<ISwimmer> sailors = new List<ISwimmer>();
    float bladesFound = float.NegativeInfinity;
    readonly List<Transform> blades = new();
    readonly Dictionary<ISeaHull, (MaterialPropertyBlock block, Rigidbody body)> churns = new();
    static readonly int ChurnId = Shader.PropertyToID("_WakeChurn"), LastsId = Shader.PropertyToID("_WakeLasts"),
        BurstId = Shader.PropertyToID("_WakeBurst"), BurstPrevId = Shader.PropertyToID("_WakeBurstPrev"), Step3Id = Shader.PropertyToID("_WakeStep3");

    static readonly int RectId = Shader.PropertyToID("_WakeRect"), TexId = Shader.PropertyToID("_WakeTex"),
        TexelId = Shader.PropertyToID("_WakeTexel"), PrevId = Shader.PropertyToID("_WakePrev"),
        BodiesId = Shader.PropertyToID("_WakeBodies"), StepId = Shader.PropertyToID("_WakeStep"),
        Step2Id = Shader.PropertyToID("_WakeStep2"), BodyId = Shader.PropertyToID("_WakeBody"), SplashId = Shader.PropertyToID("_WakeSplash");

    public static Wake Here { get; private set; }

    public void Calm()
    {
        var was = RenderTexture.active;
        foreach (var t in new[] { now, next, burstNow, burstNext })
        {
            if (t == null) continue;
            RenderTexture.active = t;
            GL.Clear(false, true, Color.clear);
        }
        RenderTexture.active = was;
        splashes.Clear();
        owed = 0f;
    }

    void OnEnable()
    {
        Here = this;
        if (shader == null) return;
        material = new Material(shader) { hideFlags = HideFlags.DontSave };
        now = Target("Wake");
        next = Target("Wake");
        bodies = Target("Wake bodies");
        burstNow = Target("Wake bursts", RenderTextureFormat.RHalf);
        burstNext = Target("Wake bursts", RenderTextureFormat.RHalf);
        cmd = new CommandBuffer { name = "Wake" };
        block = new MaterialPropertyBlock();
        whole = new MaterialPropertyBlock();
        thin = new MaterialPropertyBlock();
        cube = Resources.GetBuiltinResource<Mesh>("Cube.fbx");
        // A flat square in x and z, a metre on a side.
        quad = new Mesh { hideFlags = HideFlags.DontSave };
        quad.vertices = new[] { new Vector3(-0.5f, 0f, -0.5f), new Vector3(0.5f, 0f, -0.5f), new Vector3(-0.5f, 0f, 0.5f), new Vector3(0.5f, 0f, 0.5f) };
        quad.uv = new[] { new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0f, 1f), new Vector2(1f, 1f) };
        quad.triangles = new[] { 0, 2, 1, 1, 2, 3 };
        placed = false;
    }

    RenderTexture Target(string name, RenderTextureFormat format = RenderTextureFormat.ARGBHalf)
    {
        var t = new RenderTexture(size, size, 0, format, RenderTextureReadWrite.Linear)
        {
            name = name, filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.DontSave,
        };
        t.Create();
        return t;
    }

    void OnDisable()
    {
        if (Here == this) Here = null;
        Shader.SetGlobalVector(RectId, Vector4.zero);
        foreach (var t in new[] { now, next, bodies, burstNow, burstNext })
            if (t != null)
            {
                t.Release();
                Destroy(t);
            }
        if (material != null) Destroy(material);
        if (quad != null) Destroy(quad);
        cmd?.Release();
        now = next = bodies = burstNow = burstNext = null;
    }

    // After the boats have moved.
    void LateUpdate()
    {
        using var cost = Cost.Of("Wake.LateUpdate");
        var cam = Camera.main;
        if (material == null || cam == null) return;
        owed = Mathf.Min(owed + GameClock.Step, 3f * StepTime);
        int steps = Mathf.FloorToInt(owed / StepTime);
        if (steps == 0) return;
        owed -= steps * StepTime;
        if (GameClock.Reached(nextLook)) Look();

        // The square under the view, on whole texels, so the ripples don't swim as it moves.
        float texel = span / size;
        var middle = new Vector2(Mathf.Round(cam.transform.position.x / texel) * texel, Mathf.Round(cam.transform.position.z / texel) * texel);
        var to = middle - Vector2.one * (span * 0.5f);
        var moved = placed ? (to - corner) / span : Vector2.zero;
        cmd.Clear();
        if (!placed || Mathf.Abs(moved.x) >= 1f || Mathf.Abs(moved.y) >= 1f)
        {
            cmd.SetRenderTarget(now);
            cmd.ClearRenderTarget(false, true, Color.clear);
            cmd.SetRenderTarget(burstNow);
            cmd.ClearRenderTarget(false, true, Color.clear);
            moved = Vector2.zero;
        }
        corner = to;
        placed = true;
        var rect = new Vector4(corner.x, corner.y, 1f / span, 1f);
        cmd.SetGlobalVector(RectId, rect);

        // The bodies from above: hulls, oar blades, anyone in the water; and this frame's splashes.
        cmd.SetRenderTarget(bodies);
        cmd.ClearRenderTarget(false, true, Color.clear);
        whole.SetFloat(BodyId, 1f);
        thin.SetFloat(BodyId, 0.3f);
        thin.SetFloat(ChurnId, 0f);
        whole.SetFloat(LastsId, 1f);
        thin.SetFloat(LastsId, 1f);
        for (int h = 0; h < hulls.Count; h++)
        {
            var hull = hulls[h];
            if (!SeaFaces.Gone(hull) && hull.isActiveAndEnabled && hull.Shape != null)
            {
                // (The faster a hull goes, the whiter the track it leaves: none at a walk, thick at a motor's speed.)
                if (!churns.TryGetValue(hull, out var mine))
                {
                    churns[hull] = mine = (new MaterialPropertyBlock(), hull.transform.GetComponentInParent<Rigidbody>());
                    mine.block.SetFloat(BodyId, 1f);
                }
                var v = mine.body != null ? mine.body.linearVelocity : Vector3.zero;
                v.y = 0f;
                mine.block.SetFloat(ChurnId, Mathf.Max(Mathf.Clamp01((v.magnitude - 2.5f) / 5f) * 0.9f, Mathf.Clamp01((v.magnitude - trailFrom) / trailFull) * trailWhite));
                mine.block.SetFloat(LastsId, 0f);
                cmd.DrawMesh(hull.Shape, hull.transform.localToWorldMatrix, material, 0, 1, mine.block);
            }
        }
        whole.SetFloat(ChurnId, 0f);
        foreach (var blade in blades)
            if (blade != null && blade.gameObject.activeInHierarchy) cmd.DrawMesh(cube, blade.localToWorldMatrix, material, 0, 1, thin);
        for (int i = 0; i < sailors.Count; i++)
        {
            var sailor = sailors[i];
            if (!SeaFaces.Gone(sailor))
                cmd.DrawMesh(cube, Matrix4x4.TRS(sailor.transform.position + Vector3.up * 0.9f, sailor.transform.rotation, new Vector3(0.45f, 1.8f, 0.3f)), material, 0, 1, whole);
        }
        foreach (var s in splashes)
        {
            block.SetFloat(SplashId, s.depth);
            cmd.DrawMesh(quad, Matrix4x4.TRS(s.at, Quaternion.identity, Vector3.one * (s.radius * 2f)), material, 0, 2, block);
        }
        splashes.Clear();

        // The ripples' steps: the first moves the water with the square and takes the bodies' push.
        float run = speed * StepTime / texel;
        cmd.SetGlobalTexture(BodiesId, bodies);
        for (int i = 0; i < steps; i++)
        {
            cmd.SetGlobalTexture(PrevId, now);
            cmd.SetGlobalTexture(BurstPrevId, burstNow);
            cmd.SetGlobalVector(StepId, new Vector4(i == 0 ? moved.x : 0f, i == 0 ? moved.y : 0f, run * run, damping * StepTime));
            cmd.SetGlobalVector(Step2Id, new Vector4(1f / size, push, Mathf.Exp(-StepTime / (foamLife * HurryStretch.Of(GameClock.Multiplier))), i == 0 ? 1f : 0f));
            cmd.SetGlobalVector(Step3Id, new Vector4(Mathf.Exp(-StepTime / burstLife), 0f, 0f, 0f));
            stepTargets[0] = next;
            stepTargets[1] = burstNext;
            cmd.SetRenderTarget(stepTargets, next);
            cmd.DrawProcedural(Matrix4x4.identity, material, 0, MeshTopology.Triangles, 3);
            (now, next) = (next, now);
            (burstNow, burstNext) = (burstNext, burstNow);
        }
        Graphics.ExecuteCommandBuffer(cmd);

        // To the sea's shader.
        Shader.SetGlobalTexture(TexId, now);
        Shader.SetGlobalTexture(BurstId, burstNow);
        Shader.SetGlobalVector(RectId, rect);
        Shader.SetGlobalVector(TexelId, new Vector4(1f / size, texel, 0f, 0f));
    }

    // What there is to push the water: looked for now and then.
    void Look()
    {
        nextLook = GameClock.Next(1f);
        sailors = SeaFaces.SwimmersHere;
        var all = SeaFaces.HullsHere;
        if (ReferenceEquals(hulls, all) && GameClock.Time - bladesFound < BladesLookedEvery) return;
        hulls = all;
        bladesFound = GameClock.Time;
        blades.Clear();
        for (int h = 0; h < hulls.Count; h++)
            foreach (var t in hulls[h].transform.root.GetComponentsInChildren<Transform>())
                if (t.name == "Blade" && !blades.Contains(t)) blades.Add(t);
    }
}
