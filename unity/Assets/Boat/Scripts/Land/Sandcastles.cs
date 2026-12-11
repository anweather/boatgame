using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Sandcastles (B99, GLOSSARY: mound, sandcastle): on a beach, an empty hand held down looking at the sand within reach scoops a mound there a scoop at a time; a mould let go looking at a mound tall enough, or at soft sand heaped as high by hand (SandPatch.PeakNear), stamps a castle on it (LooseThings, Moulds); a player's feet in a castle knock it down to its mound; the sea standing on a heap knocks its castle down and wears the mound away; a castle's foot follows the soft sand under it down (SandPatch.SandUnder) and it slumps past half its tower (L19). The host keeps them (SandcastleBook) and shares them (Net/NetWorld: heaps, ScoopRpc, StampRpc); every machine draws them as one mesh of damp sand. Not saved.
public struct HeapShared : System.IEquatable<HeapShared>
{
    public int id;
    public Vector3 at;
    public float height, yaw, sunk;
    public bool castle, poured;

    public bool Equals(HeapShared o) => id == o.id && at == o.at && height == o.height && yaw == o.yaw && sunk == o.sunk && castle == o.castle && poured == o.poured;

    public static HeapShared Of(in Heap h) => new() { id = h.id, at = h.at, height = h.height, yaw = h.yaw, sunk = h.sunk, castle = h.castle, poured = h.poured };

    public Heap Heap => new() { id = id, at = at, height = height, yaw = yaw, sunk = sunk, castle = castle, poured = poured };
}

public class Sandcastles : MonoBehaviour
{
    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    public Material material;
    [Tooltip("While an empty hand is held on the sand, a scoop this often (s of the game's clock).")]
    public float scoopEvery = 0.45f;
    [Tooltip("How often the heaps are held against the sea's height (s of the game's clock).")]
    public float seaEvery = 0.2f;
    [Tooltip("Heaps kept at most; the oldest go first.")]
    public int most = 40;
    [Tooltip("Off: the heaps are kept but not drawn (a picture to compare).")]
    public bool drawn = true;

    public const float PouredWithin = 0.6f;

    public static Sandcastles Instance { get; private set; }

    public SandcastleBook Book { get; } = new();
    public int Scooped { get; private set; }
    public int Stamped { get; private set; }
    public int Knocked { get; private set; }
    public int Washed { get; private set; }
    public Vector3 KnockedFrom { get; private set; }

    readonly float[] nextScoop = new float[2];
    readonly RaycastHit[] hits = new RaycastHit[8];
    readonly List<Heap> following = new();
    readonly List<Vector3> verts = new();
    readonly List<int> tris = new();
    Vector3[] places = new Vector3[0];
    float[] heights = new float[0];
    Vector3[] velocities = new Vector3[0];
    readonly Dictionary<int, Vector2> under = new();
    readonly HashSet<int> settled = new();
    readonly List<int> gone = new();
    Mesh mesh;
    int drawnVersion = -1, softSeen = -1, lookNext;
    float seaAt, lookAt;
    bool underChanged;

    public const int LooksAtOnce = 4;
    public int Slumped { get; private set; }

    void OnEnable()
    {
        Instance = this;
        mesh = new Mesh { name = "Sandcastles", hideFlags = HideFlags.DontSave };
        mesh.MarkDynamic();
    }

    void OnDisable()
    {
        if (Instance == this) Instance = null;
        if (mesh != null) DestroyImmediate(mesh);
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("Sandcastles.LateUpdate");
        Book.most = most;
        bool keeper = LooseThings.Keeper;
        float now = GameClock.Time;
        var s = LandCrew.Mine;
        var cam = Camera.main;
        if (s != null && cam != null)
        {
            Hands(s, cam.transform, keeper, now);
            WatchForMould(s, cam.transform);
        }
        if (keeper && Book.heaps.Count > 0)
        {
            Knocks();
            if (now >= seaAt)
            {
                seaAt = now + seaEvery;
                Wash();
            }
        }
        var soft = SandPatch.Instance;
        if (now >= lookAt && Book.heaps.Count > 0)
        {
            lookAt = now + seaEvery;
            LookUnder(soft);
        }
        int softNow = soft != null ? soft.Version : -1;
        if (Book.Version != drawnVersion || softNow != softSeen || underChanged) Rebuild();
        softSeen = softNow;
        if (drawn && material != null && Book.heaps.Count > 0)
        {
            var rp = new RenderParams(material) { worldBounds = mesh.bounds, shadowCastingMode = ShadowCastingMode.On, receiveShadows = true, layer = gameObject.layer };
            Graphics.RenderMesh(rp, mesh, 0, Matrix4x4.identity);
        }
    }

    void Hands(ILandCrew s, Transform eye, bool keeper, float now)
    {
        var things = LooseThings.Instance;
        bool afoot = !s.Aboard && !s.Swimming && !s.Diving && !s.InAir && !s.Hanging && s.Carrying == 0 && !s.Reaching && s.LookedAt == null && !s.CanBoard && !s.LooseAt.HasValue;
        for (int h = 0; h < 2; h++)
        {
            if (!s.Down(h))
            {
                nextScoop[h] = 0f;
                continue;
            }
            if (!afoot || s.Digging || s.Holds(h) || s.Laden[h] || (things != null && things.InHand(h) != null) || now < nextScoop[h]) continue;
            if (!SandLooked(s, eye, out var at)) continue;
            nextScoop[h] = now + scoopEvery;
            if (keeper) Scoop(at);
            else if (Shared.Joined) Shared.Send.Scoop(at);
        }
    }

    void WatchForMould(ILandCrew s, Transform eye)
    {
        var things = LooseThings.Instance;
        var soft = SandPatch.Instance;
        if (things == null || soft == null || !soft.Live) return;
        var a = things.InHand(0);
        var b = things.InHand(1);
        if ((a == null || !a.IsMould) && (b == null || !b.IsMould)) return;
        if (SandLooked(s, eye, out var at)) soft.Watch(new Vector2(at.x, at.z));
    }

    bool SandLooked(ILandCrew s, Transform eye, out Vector3 at)
    {
        at = Vector3.zero;
        var isles = Islands.Instance;
        var sea = theSea;
        if (isles == null || !sea.Here) return false;
        int n = Physics.RaycastNonAlloc(eye.position, eye.forward, hits, s.ArmsReach + 0.6f, ~0, QueryTriggerInteraction.Ignore);
        float best = float.MaxValue;
        RaycastHit ground = default;
        bool found = false;
        for (int i = 0; i < n; i++)
        {
            if (hits[i].distance >= best || hits[i].collider.attachedRigidbody != null) continue;
            best = hits[i].distance;
            found = isles.IsGround(hits[i].collider);
            ground = hits[i];
        }
        if (!found || ground.normal.y < 0.8f) return false;
        if (SandcastleBook.Flat(ground.point, s.transform.position) < 0.6f) return false;
        var local = ground.collider.transform.InverseTransformPoint(ground.point);
        if (LandLook.SandOn(isles.PlanAt(new Vector2(ground.point.x, ground.point.z)), new Vector2(local.x, local.z), ground.point.y, ground.normal.y) < 0.5f) return false;
        if (sea.HeightAt(ground.point) > ground.point.y) return false;
        at = ground.point;
        return true;
    }

    public void Scoop(Vector3 at)
    {
        if (!LooseThings.Keeper) return;
        int before = Book.heaps.Count;
        int id = Book.Scoop(at);
        if (id < 0) return;
        Scooped++;
        int i = Book.Find(id);
        if (Book.heaps.Count > before) Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "SANDCASTLE mound {0} begun at {1:0.0}, {2:0.00}, {3:0.0} at {4:0.0} s of the world's clock", id, at.x, at.y, at.z, GameClock.World));
        else if (i >= 0 && Book.heaps[i].height >= SandcastleBook.Tallest) Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "SANDCASTLE mound {0} heaped to {1:0.00} m", id, Book.heaps[i].height));
    }

    public bool StampAt(int id, Vector3 top, float yaw)
    {
        if (id >= 0) return Stamp(id, yaw);
        if (!LooseThings.Keeper) return false;
        float ground = Islands.Instance != null ? Islands.Instance.HeightAt(new Vector2(top.x, top.z)) : top.y - SandcastleBook.StampsFrom;
        int made = Book.Pour(new Vector3(top.x, ground, top.z), top.y - ground, yaw);
        if (made < 0) return false;
        Stamped++;
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "SANDCASTLE castle {0} stamped on a heap poured by hand, {1:0.00} m high, at {2:0.0} s of the world's clock", made, top.y - ground, GameClock.World));
        return true;
    }

    public bool Stamp(int id, float yaw)
    {
        if (!LooseThings.Keeper || !Book.Stamp(id, yaw)) return false;
        Stamped++;
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "SANDCASTLE castle stamped on mound {0} at {1:0.0} s of the world's clock", id, GameClock.World));
        return true;
    }

    public bool Looked(ILandCrew s, Transform eye, out int id, out Vector3 top, out Vector3 beside)
    {
        id = -1;
        top = beside = Vector3.zero;
        float angle = 22f;
        foreach (var h in Book.heaps)
        {
            if (!Book.Stamps(h.id)) continue;
            var to = h.at + Vector3.up * h.height - eye.position;
            float a = Vector3.Angle(eye.forward, to);
            if (to.magnitude > s.ArmsReach + 1.2f || a >= angle) continue;
            angle = a;
            id = h.id;
            top = h.at + Vector3.up * h.height;
            var right = Vector3.Cross(Vector3.up, new Vector3(eye.forward.x, 0f, eye.forward.z)).normalized;
            beside = h.at + right * (SandcastleBook.Radius(h.height) + 0.2f);
            float ground = Islands.Instance != null ? Islands.Instance.HeightAt(new Vector2(beside.x, beside.z)) : h.at.y;
            beside.y = Mathf.Max(ground, h.at.y - 0.3f) + Moulds.Height * 0.5f + 0.05f;
        }
        return id >= 0 || PouredLooked(s, eye, out top, out beside);
    }

    bool PouredLooked(ILandCrew s, Transform eye, out Vector3 top, out Vector3 beside)
    {
        top = beside = Vector3.zero;
        var soft = SandPatch.Instance;
        if (soft == null || !SandLooked(s, eye, out var at)) return false;
        if (!soft.PeakNear(new Vector2(at.x, at.z), PouredWithin, out top, out float height) || height < SandcastleBook.PouredFrom) return false;
        var to = top - eye.position;
        if (to.magnitude > s.ArmsReach + 1.2f || Vector3.Angle(eye.forward, to) >= 22f) return false;
        foreach (var h in Book.heaps)
            if (h.castle && SandcastleBook.Flat(h.at, top) < SandcastleBook.Joins) return false;
        var right = Vector3.Cross(Vector3.up, new Vector3(eye.forward.x, 0f, eye.forward.z)).normalized;
        beside = top + right * (SandcastleBook.Radius(height) + 0.2f);
        float ground = Islands.Instance != null ? Islands.Instance.HeightAt(new Vector2(beside.x, beside.z)) : at.y;
        beside.y = ground + Moulds.Height * 0.5f + 0.05f;
        return true;
    }

    void Knocks()
    {
        var me = LandCrew.Mine;
        if (me != null && !me.Aboard && !me.Swimming) KnockAt(me.transform.position, "this machine's player");
        foreach (var other in Crews.Shared)
            if (Crews.Alive(other) && other.IsSpawned && !other.IsOwner && other.Deck == null && !other.InWater) KnockAt(other.Feet, "player " + other.Who);
    }

    void KnockAt(Vector3 feet, string by)
    {
        foreach (var h in Book.heaps)
        {
            if (!SandcastleBook.Inside(h, feet)) continue;
            Book.Knock(h.id);
            Knocked++;
            KnockedFrom = feet;
            Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "SANDCASTLE castle {0} knocked down by {1} at {2:0.0} s of the world's clock", h.id, by, GameClock.World));
            return;
        }
    }

    void Wash()
    {
        var sea = theSea;
        int n = Book.heaps.Count;
        if (!sea.Here || n == 0) return;
        if (places.Length < n)
        {
            places = new Vector3[n * 2];
            heights = new float[n * 2];
            velocities = new Vector3[n * 2];
        }
        for (int i = 0; i < n; i++) places[i] = Book.heaps[i].at;
        sea.SampleMany(places, n, heights, velocities);
        for (int i = n - 1; i >= 0; i--)
        {
            if (heights[i] <= Book.heaps[i].at.y + 0.01f) continue;
            int id = Book.heaps[i].id;
            bool gone = Book.Wash(i, seaEvery, out bool fell);
            if (fell) Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "SANDCASTLE castle {0} knocked down by the sea at {1:0.0} s of the world's clock", id, GameClock.World));
            if (!gone) continue;
            Washed++;
            Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "SANDCASTLE mound {0} taken by the sea at {1:0.0} s of the world's clock", id, GameClock.World));
        }
    }

    void LookUnder(SandPatch soft)
    {
        if (soft == null || !soft.Live) return;
        int n = Book.heaps.Count, asked = 0;
        for (int k = 0; k < n && asked < LooksAtOnce; k++)
        {
            var h = Book.heaps[(lookNext + k) % n];
            if (!h.castle || !soft.Shows(h.at)) continue;
            int id = h.id;
            if (soft.SandUnder(new Vector2(h.at.x, h.at.z), SandcastleBook.TowerRadius, SandcastleBook.TowerRadius * SandcastleBook.SkirtOut, (high, low) => SandIs(id, high, low))) asked++;
        }
        lookNext = n > 0 ? (lookNext + LooksAtOnce) % n : 0;
    }

    void SandIs(int id, float high, float low)
    {
        int i = Book.Find(id);
        if (i < 0 || !Book.heaps[i].castle) return;
        under[id] = new Vector2(high, low);
        underChanged = true;
        if (!LooseThings.Keeper) return;
        bool first = settled.Add(id);
        if (!Book.Settle(i, high, !first, out bool slumped) || !slumped) return;
        Slumped++;
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "SANDCASTLE castle {0} slumped, the sand under it taken away, at {1:0.0} s of the world's clock", id, GameClock.World));
    }

    public Vector2 Under(int id) => under.TryGetValue(id, out var u) ? u : new Vector2(float.NaN, float.NaN);

    public void Follow(int count, System.Func<int, HeapShared> shared)
    {
        bool same = count == Book.heaps.Count;
        for (int i = 0; same && i < count; i++) same = shared(i).Equals(HeapShared.Of(Book.heaps[i]));
        if (same) return;
        following.Clear();
        for (int i = 0; i < count; i++) following.Add(shared(i).Heap);
        Book.Follow(following);
    }

    public void Clear() => Book.Clear();

    public void Make(Vector3 at, bool castle, float yaw)
    {
        int id = -1;
        for (int i = 0; i < 8; i++)
        {
            int got = Book.Scoop(at);
            if (got >= 0) id = got;
        }
        if (castle) Book.Stamp(id, yaw);
    }

    void Rebuild()
    {
        drawnVersion = Book.Version;
        var isles = Islands.Instance;
        var soft = SandPatch.Instance;
        underChanged = false;
        gone.Clear();
        foreach (var id in under.Keys) if (Book.Find(id) < 0) gone.Add(id);
        foreach (var id in gone)
        {
            under.Remove(id);
            settled.Remove(id);
        }
        SandcastleShape.Build(Book.heaps, xz => isles != null ? isles.HeightAt(xz) : -100f, verts, tris, h => soft == null || !soft.Shows(h.at), h => soft != null && soft.Shows(h.at) ? Under(h.id) : new Vector2(float.NaN, float.NaN));
        mesh.Clear();
        mesh.SetVertices(verts);
        mesh.SetTriangles(tris, 0, true);
        mesh.RecalculateNormals();
    }
}
