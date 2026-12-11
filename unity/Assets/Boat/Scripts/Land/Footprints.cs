using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Footprints in the sand (B94): every player walking on a beach leaves a line of prints, left and right, kept until the sea reaches them or some minutes have gone. Each machine lays its own player's and tells the others where (NetSailor.SharePrint), so everyone in a session sees everyone's prints in the same places; they are for looks and are not saved. Drawn as one mesh that darkens the ground under it (Footprint.shader), built again only when a print is laid, taken or forgotten (T86): each print fades in the shader by its own times, as FootprintBook.Shown has it. FootprintBook holds the numbers.
public class Footprints : MonoBehaviour
{
    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    public const int Mine = -1;

    public Shader shader;
    [Tooltip("How long a print lasts (s), and how long it then takes to fade.")]
    public float life = 300f, fades = 30f;
    [Tooltip("How long the sea takes to smooth a print it reaches (s).")]
    public float washes = 1.2f;
    [Tooltip("Prints kept at most; the oldest go first.")]
    public int most = 600;
    [Tooltip("How often the prints are held against the sea's height (s of the game's clock).")]
    public float seaEvery = 0.2f;
    [Tooltip("A print's length and width (m).")]
    public float length = 0.27f, width = 0.11f;
    [Tooltip("Off: the prints are kept but not drawn (a picture to compare).")]
    public bool drawn = true;

    public static Footprints Instance { get; private set; }

    public FootprintBook Book { get; } = new();
    public int Laid { get; private set; }
    public int Taken { get; private set; }

    readonly Dictionary<int, FootprintTrail> trails = new();
    readonly List<int> seen = new();
    readonly RaycastHit[] hits = new RaycastHit[8];
    Material material;
    Mesh mesh;
    bool dirty;
    float seaAt;
    int softSeen = -1;
    Vector3[] places = new Vector3[0];
    float[] heights = new float[0];
    Vector3[] velocities = new Vector3[0];
    readonly List<Vector3> verts = new();
    readonly List<Vector2> uvs = new();
    readonly List<Color> colors = new();
    readonly List<Vector2> times = new();
    static readonly int NowId = Shader.PropertyToID("_PrintNow"), LifeId = Shader.PropertyToID("_PrintLife"), FadesId = Shader.PropertyToID("_PrintFades"), WashesId = Shader.PropertyToID("_PrintWashes");
    public int Rebuilt { get; private set; }
    readonly List<int> tris = new();

    void OnEnable()
    {
        Instance = this;
        if (shader != null) material = new Material(shader) { hideFlags = HideFlags.DontSave };
        mesh = new Mesh { name = "Footprints", hideFlags = HideFlags.DontSave };
        mesh.MarkDynamic();
    }

    void OnDisable()
    {
        if (Instance == this) Instance = null;
        if (material != null) DestroyImmediate(material);
        if (mesh != null) DestroyImmediate(mesh);
    }

    void Update()
    {
        using var cost = Cost.Of("Footprints.Update");
        Book.life = life;
        Book.fades = fades;
        Book.washes = washes;
        Book.most = most;
        float now = GameClock.Time;
        float dt = GameClock.Step;
        seen.Clear();
        var me = Crews.Here;
        if (me != null) Walk(Mine, me.transform.position, !me.Aboard && !me.Swimming && !me.InAir && !me.Diving, now, dt);
        if (trails.Count > seen.Count)
        {
            var gone = new List<int>();
            foreach (var key in trails.Keys) if (!seen.Contains(key)) gone.Add(key);
            foreach (var key in gone) trails.Remove(key);
        }
        if (now >= seaAt)
        {
            seaAt = now + seaEvery;
            Wash(now);
        }
        if (Book.Forget(now) > 0) dirty = true;
        var soft = SandPatch.Instance;
        int softNow = soft != null ? soft.Version : -1;
        if (softNow != softSeen) { softSeen = softNow; dirty = true; }
        if (dirty) Rebuild(now);
        dirty = false;
        if (drawn && material != null && Book.prints.Count > 0)
        {
            material.SetFloat(NowId, now);
            material.SetFloat(LifeId, life);
            material.SetFloat(FadesId, fades);
            material.SetFloat(WashesId, washes);
            var rp = new RenderParams(material) { worldBounds = mesh.bounds, shadowCastingMode = ShadowCastingMode.Off, receiveShadows = false, layer = gameObject.layer };
            Graphics.RenderMesh(rp, mesh, 0, Matrix4x4.identity);
        }
    }

    void Walk(int walker, Vector3 feet, bool onFoot, float now, float dt)
    {
        seen.Add(walker);
        if (!trails.TryGetValue(walker, out var trail)) trails[walker] = trail = new FootprintTrail();
        if (!onFoot || !Ground(feet, 0.35f, out _, out _)) { trail.Lift(); return; }
        if (!trail.Step(feet, dt, out var at, out var forward, out bool left)) return;
        if (!Ground(at, 0.6f, out var hit, out float sand) || sand < 0.35f) return;
        Lay(walker, hit, forward, left, sand, now);
        foreach (var mine in Crews.Shared)
            if (Crews.Alive(mine) && mine.IsOwner && mine.IsSpawned) mine.SharePrint(hit.point, forward, left);
    }

    public void Remote(int walker, Vector3 at, Vector3 forward, bool left)
    {
        if (!Ground(at, 0.6f, out var hit, out float sand) || sand < 0.35f) return;
        Lay(walker, hit, forward, left, sand, GameClock.Time);
    }

    void Lay(int walker, RaycastHit hit, Vector3 forward, bool left, float sand, float now)
    {
        Book.Add(new Footprint { at = hit.point, up = hit.normal, forward = Vector3.ProjectOnPlane(forward, hit.normal).normalized, left = left, walker = walker, id = Laid, made = now, sand = Mathf.Clamp01((sand - 0.35f) / 0.4f) });
        Laid++;
        dirty = true;
    }

    bool Ground(Vector3 near, float within, out RaycastHit ground, out float sand)
    {
        ground = default;
        sand = 0f;
        var isles = Islands.Instance;
        if (isles == null) return false;
        int n = Physics.RaycastNonAlloc(near + Vector3.up * within, Vector3.down, hits, within * 2f, ~0, QueryTriggerInteraction.Ignore);
        float best = float.MaxValue;
        bool found = false;
        for (int i = 0; i < n; i++)
        {
            if (hits[i].distance >= best) continue;
            if (hits[i].collider.attachedRigidbody != null) continue;
            best = hits[i].distance;
            found = isles.IsGround(hits[i].collider);
            ground = hits[i];
        }
        if (!found) return false;
        var local = ground.collider.transform.InverseTransformPoint(ground.point);
        sand = LandLook.SandOn(isles.PlanAt(new Vector2(ground.point.x, ground.point.z)), new Vector2(local.x, local.z), ground.point.y, ground.normal.y);
        return true;
    }

    void Wash(float now)
    {
        var sea = theSea;
        int n = Book.prints.Count;
        if (!sea.Here || n == 0) return;
        if (places.Length < n)
        {
            places = new Vector3[n * 2];
            heights = new float[n * 2];
            velocities = new Vector3[n * 2];
        }
        for (int i = 0; i < n; i++) places[i] = Book.prints[i].at;
        sea.SampleMany(places, n, heights, velocities);
        for (int i = 0; i < n; i++)
            if (float.IsNaN(Book.prints[i].taken) && heights[i] > Book.prints[i].at.y + 0.01f)
            {
                Book.Take(i, now);
                Taken++;
                dirty = true;
            }
    }

    void Rebuild(float now)
    {
        verts.Clear();
        uvs.Clear();
        colors.Clear();
        times.Clear();
        tris.Clear();
        Rebuilt++;
        var soft = SandPatch.Instance;
        foreach (var p in Book.prints)
        {
            if (p.sand <= 0f || soft != null && soft.Shows(p.at)) continue;
            var right = Vector3.Cross(p.up, p.forward).normalized;
            var lift = p.up * 0.012f;
            var back = p.at - p.forward * (length * 0.5f) + lift;
            var front = p.at + p.forward * (length * 0.5f) + lift;
            var side = right * (width * 0.5f);
            int k = verts.Count;
            verts.Add(back - side);
            verts.Add(back + side);
            verts.Add(front + side);
            verts.Add(front - side);
            float l = p.left ? 1f : 0f, r = 1f - l;
            uvs.Add(new Vector2(l, 0f));
            uvs.Add(new Vector2(r, 0f));
            uvs.Add(new Vector2(r, 1f));
            uvs.Add(new Vector2(l, 1f));
            var c = new Color(1f, 1f, 1f, p.sand);
            var t = new Vector2(p.made, float.IsNaN(p.taken) ? -1f : p.taken);
            for (int j = 0; j < 4; j++)
            {
                colors.Add(c);
                times.Add(t);
            }
            tris.Add(k); tris.Add(k + 2); tris.Add(k + 1);
            tris.Add(k); tris.Add(k + 3); tris.Add(k + 2);
        }
        mesh.Clear();
        mesh.SetVertices(verts);
        mesh.SetUVs(0, uvs);
        mesh.SetColors(colors);
        mesh.SetUVs(1, times);
        mesh.SetTriangles(tris, 0, true);
    }
}
