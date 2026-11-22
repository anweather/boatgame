using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Rendering;

// Sandcastles (B99, GLOSSARY: mound, sandcastle): on a beach, an empty hand held down looking at the sand within reach scoops a mound there a scoop at a time; a mould let go looking at a mound tall enough, or at soft sand heaped as high by hand (SandPatch.PeakNear), stamps a castle on it (LooseThings, Moulds); a player's feet in a castle knock it down to its mound; the sea standing on a heap knocks its castle down and wears the mound away. The host keeps them (SandcastleBook) and shares them (Net/NetWorld: heaps, ScoopRpc, StampRpc); every machine draws them as one mesh of damp sand. Not saved.
public struct HeapShared : INetworkSerializeByMemcpy, System.IEquatable<HeapShared>
{
    public int id;
    public Vector3 at;
    public float height, yaw;
    public bool castle, poured;

    public bool Equals(HeapShared o) => id == o.id && at == o.at && height == o.height && yaw == o.yaw && castle == o.castle && poured == o.poured;

    public static HeapShared Of(in Heap h) => new() { id = h.id, at = h.at, height = h.height, yaw = h.yaw, castle = h.castle, poured = h.poured };

    public Heap Heap => new() { id = id, at = at, height = height, yaw = yaw, castle = castle, poured = poured };
}

public class Sandcastles : MonoBehaviour
{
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
    Mesh mesh;
    int drawnVersion = -1, softSeen = -1;
    float seaAt;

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
        var s = Sailor.Mine;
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
        int softNow = soft != null ? soft.Version : -1;
        if (Book.Version != drawnVersion || softNow != softSeen) Rebuild();
        softSeen = softNow;
        if (drawn && material != null && Book.heaps.Count > 0)
        {
            var rp = new RenderParams(material) { worldBounds = mesh.bounds, shadowCastingMode = ShadowCastingMode.On, receiveShadows = true, layer = gameObject.layer };
            Graphics.RenderMesh(rp, mesh, 0, Matrix4x4.identity);
        }
    }

    void Hands(Sailor s, Transform eye, bool keeper, float now)
    {
        var things = LooseThings.Instance;
        bool afoot = !s.Aboard && !s.Swimming && !s.Diving && !s.InAir && s.HangingOn == null && s.Carrying == 0 && !s.Reaching && s.LookingAt == null && s.CouldBoard == null && !s.LooseAt.HasValue;
        for (int h = 0; h < 2; h++)
        {
            if (!s.Down(h))
            {
                nextScoop[h] = 0f;
                continue;
            }
            if (!afoot || s.Digging || s.Holding[h] != null || s.Laden[h] || (things != null && things.InHand(h) != null) || now < nextScoop[h]) continue;
            if (!SandLooked(s, eye, out var at)) continue;
            nextScoop[h] = now + scoopEvery;
            if (keeper) Scoop(at);
            else if (NetWorld.Instance != null && NetWorld.Instance.IsSpawned) NetWorld.Instance.ScoopRpc(at);
        }
    }

    void WatchForMould(Sailor s, Transform eye)
    {
        var things = LooseThings.Instance;
        var soft = SandPatch.Instance;
        if (things == null || soft == null || !soft.Live) return;
        var a = things.InHand(0);
        var b = things.InHand(1);
        if ((a == null || !a.IsMould) && (b == null || !b.IsMould)) return;
        if (SandLooked(s, eye, out var at)) soft.Watch(new Vector2(at.x, at.z));
    }

    bool SandLooked(Sailor s, Transform eye, out Vector3 at)
    {
        at = Vector3.zero;
        var isles = Islands.Instance;
        var sea = Sea.Instance;
        if (isles == null || sea == null) return false;
        int n = Physics.RaycastNonAlloc(eye.position, eye.forward, hits, s.reach + 0.6f, ~0, QueryTriggerInteraction.Ignore);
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
        if (LandLook.SandAt(new Vector2(local.x, local.z), ground.point.y, ground.normal.y) < 0.5f) return false;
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

    public bool Looked(Sailor s, Transform eye, out int id, out Vector3 top, out Vector3 beside)
    {
        id = -1;
        top = beside = Vector3.zero;
        float angle = 22f;
        foreach (var h in Book.heaps)
        {
            if (!Book.Stamps(h.id)) continue;
            var to = h.at + Vector3.up * h.height - eye.position;
            float a = Vector3.Angle(eye.forward, to);
            if (to.magnitude > s.reach + 1.2f || a >= angle) continue;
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

    bool PouredLooked(Sailor s, Transform eye, out Vector3 top, out Vector3 beside)
    {
        top = beside = Vector3.zero;
        var soft = SandPatch.Instance;
        if (soft == null || !SandLooked(s, eye, out var at)) return false;
        if (!soft.PeakNear(new Vector2(at.x, at.z), PouredWithin, out top, out float height) || height < SandcastleBook.StampsFrom) return false;
        var to = top - eye.position;
        if (to.magnitude > s.reach + 1.2f || Vector3.Angle(eye.forward, to) >= 22f) return false;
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
        var me = Sailor.Mine;
        if (me != null && !me.Aboard && !me.Swimming) KnockAt(me.transform.position, "this machine's player");
        foreach (var other in NetSailor.All)
            if (other != null && other.IsSpawned && !other.IsOwner && other.OnBoat == null && !other.InWater) KnockAt(other.Feet, "player " + other.OwnerClientId);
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
        var sea = Sea.Instance;
        int n = Book.heaps.Count;
        if (sea == null || n == 0) return;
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

    public void Follow(NetworkList<HeapShared> shared)
    {
        bool same = shared.Count == Book.heaps.Count;
        for (int i = 0; same && i < shared.Count; i++) same = shared[i].Equals(HeapShared.Of(Book.heaps[i]));
        if (same) return;
        following.Clear();
        foreach (var h in shared) following.Add(h.Heap);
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
        SandcastleShape.Build(Book.heaps, xz => isles != null ? isles.HeightAt(xz) : -100f, verts, tris, h => soft == null || !soft.Shows(h.at));
        mesh.Clear();
        mesh.SetVertices(verts);
        mesh.SetTriangles(tris, 0, true);
        mesh.RecalculateNormals();
    }
}
