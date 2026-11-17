using System.Collections;
using UnityEngine;

// How the game begins (GLOSSARY: castaway): wrecked on a small sandy island with nothing but what the
// sea threw up after you: logs along the beach, and the wreck's mast with its sail rolled round it. One
// frame of a raft already lies in the shallows on the beach that faces the smoke: its two outer logs
// with the cross beams lashed over them, the gaps between plain to see, and a spar stood in the sand
// beside it with a strip of sailcloth on it, to be seen from anywhere on the island. The rest lie
// where the sea left them, round the island's shore. Find them and carry them to the frame, one at a time, in your hands (take hold of
// one you look at; it is yours while your hand stays closed; let go beside the logs in the water and
// it is laid with them), then the mast: that is a raft. Over the water, the way the beach faces, smoke
// stands on the horizon: the village (Land/Village). Sail to it.
//
// Each part is a thing of its own (as a board is in crew-build's lumber yard): the one you look at is
// the one your hand takes, it is carried in front of you while the hand stays closed, and let go it
// falls where you are, to lie or roll or float there; let go at the frame, it is laid. In a session
// the host keeps where each lies and who holds it (Net/NetWorld); a held part is shown by every
// machine in front of its holder.
//
// For playing it again and again there are three ways past the beginning (the debug panel's buttons,
// or F6 to F9): the raft already built, with you aboard it at the beach; the village already
// found, aboard the raft off its dock; the open sea in the weather as it is, with nothing in sight;
// and a storm at sea, aboard the raft far from any land with a
// hurricane's sea running and the storm overhead. In a session they are the host's, and its crew
// goes with it.
//
// A played build begins this way. The Editor's Play mode and the tools begin aboard the raft off the
// village, as the sailing test always has (a build too, with -aboard).
public class Castaway : MonoBehaviour
{
    /// <summary>How many logs make the raft, and how many of them are in its frame from the start (the two outer ones).</summary>
    public const int Logs = 6, AtStart = 2;

    public Material bark, cloth, wood;
    public int seed = 1;

    public static Castaway Instance { get; private set; }
    /// <summary>Whether this run begins wrecked.</summary>
    public static bool Wanted { get; private set; }

    /// <summary>Begun (wrecked, this run); still waiting for the island's ground; the raft is built.</summary>
    public bool Begun { get; private set; }
    public bool Waiting { get; private set; }
    public bool Done { get; private set; }
    public int LogsPlaced { get; private set; }
    public bool MastPlaced { get; private set; }
    /// <summary>Where the raft is being built (in the shallows), and where you come to on the beach.</summary>
    public Vector3 Site { get; private set; }
    public Vector3 Camp { get; private set; }
    /// <summary>The first breeze (B35; GLOSSARY: first breeze): a steady wind from the wreck island straight to the
    /// village's dock, from the moment you are wrecked until the raft arrives there, so no weather can stop the first
    /// crossing. The world's time it blows until: for ever while it blows, the moment of arriving once it has been let
    /// go (it gives way over Sky.BreezeFades), never when there is none (a jump ahead, an older save). The keeper's
    /// to decide; a crew member's machine follows (Net/NetWorld).</summary>
    public double BreezeUntil { get; private set; } = double.NegativeInfinity;
    public bool Breezing => double.IsPositiveInfinity(BreezeUntil);
    public const float GustAt = 120f, GustStrength = 5f, GustLeaves = 0.5f;
    public static bool GustSparesLowered = true;
    public bool GustDue { get; private set; }
    public double GustStrikes { get; private set; } = double.NaN;
    public Vector2 GustPlace { get; private set; }
    public float SignFrom { get; private set; } = -1f;
    public float StruckFrom { get; private set; } = -1f;
    public float MastBrokeFrom { get; private set; } = -1f;
    public double MastBrokeAt { get; private set; } = double.NaN;
    public string LandedBy { get; private set; }
    IslandPlan home;
    bool gustSaid, gustTook, mastWas;

    IslandPlan plan;
    Quaternion siteTurn;
    Boat raft;
    Transform[] laid;
    Transform parts, frame;

    // A part of the raft lying loose: a log (kind 1) or the mast (2). Its state: 0 lying free, 1 laid in
    // the raft, 2 and up held (by the session's client 0, 1, ...; alone, by 0).
    sealed class Part
    {
        public Transform t;
        public Rigidbody body;
        public int kind, state;
        public float taken;
        public bool moved; // (it lies as the sea left it until a hand has had it: it doesn't roll off down the beach by itself)
    }
    Part[] items = new Part[0];
    int held = -1;
    static readonly RaycastHit[] hits = new RaycastHit[16];

    // Whether this machine keeps the parts (alone, or the host), and who it is in the session.
    static bool Keeper => NetWorld.Instance == null || !NetWorld.Instance.IsSpawned || NetWorld.Instance.IsServer;
    static int Me => NetWorld.Instance != null && NetWorld.Instance.IsSpawned ? (int)NetWorld.Instance.NetworkManager.LocalClientId : 0;

    /// <summary>How many loose parts there are; and each one's place, with its state as the fourth number, and how it lies.</summary>
    public int PartCount => items.Length;
    public Vector4 PartPlace(int i) { var p = items[i].t.position; return new Vector4(p.x, p.y, p.z, items[i].state); }
    public Quaternion PartTurn(int i) => items[i].t.rotation;
    /// <summary>The part in this machine's player's hands (-1: none), and a part's kind (1 a log, 2 the mast).</summary>
    public int HeldPart => held;
    public int PartKind(int i) => items[i].kind;

    /// <summary>A part as the host has it (a crew member's machine shows it so, but for the one in its own hands).</summary>
    public void ShowPart(int i, Vector4 place, Quaternion turn)
    {
        if (i < 0 || i >= items.Length) return;
        var part = items[i];
        int state = Mathf.RoundToInt(place.w);
        if (i == held)
        {
            // (Mine by my own taking, until the host has had time to say otherwise.)
            if (state == 2 + Me || GameClock.Time - part.taken < 1.5f) return;
            held = -1;
        }
        part.state = state;
        if (state != 0) return;
        var to = (Vector3)place;
        bool far = (to - part.t.position).sqrMagnitude > 9f;
        float k = far ? 1f : 1f - Mathf.Exp(-GameClock.Step * 14f);
        part.t.SetPositionAndRotation(Vector3.Lerp(part.t.position, to, k), Quaternion.Slerp(part.t.rotation, turn, k));
    }

    /// <summary>(The keeper's.) A crew member takes a part up, if it is lying free.</summary>
    public void TakeBy(int i, int who)
    {
        if (i >= 0 && i < items.Length && items[i].state == 0) items[i].state = 2 + who;
    }

    /// <summary>(The keeper's.) A part let go somewhere: it falls from there.</summary>
    public void DropAt(int i, Vector3 at, Quaternion turn, Vector3 going)
    {
        if (i < 0 || i >= items.Length || items[i].state == 1) return;
        var part = items[i];
        part.state = 0;
        part.moved = true;
        part.t.SetPositionAndRotation(at, turn);
        part.body.isKinematic = false;
        part.body.position = at;
        part.body.rotation = turn;
        part.body.linearVelocity = going;
        part.body.angularVelocity = Vector3.zero;
    }

    /// <summary>(The keeper's.) A part let go at the raft's frame: laid in it if it is its turn (the logs, then the
    /// mast); else it is only dropped there.</summary>
    public void LayPart(int i)
    {
        if (!Begun || Done || i < 0 || i >= items.Length || items[i].state == 1) return;
        var part = items[i];
        if (part.kind == 1 && LogsPlaced < Logs) LogsPlaced++;
        else if (part.kind == 2 && LogsPlaced >= Logs) MastPlaced = true;
        else
        {
            DropAt(i, part.t.position, part.t.rotation, Vector3.zero);
            return;
        }
        part.state = 1;
        Wake.Splash(Site, 0.5f, 0.2f);
    }

    // Where a held part is: across the body of whoever holds it, low, in front.
    static void Carry(Part part, Vector3 eyes, float yaw)
    {
        var flat = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
        var at = eyes + flat * 1.0f - Vector3.up * 0.85f;
        var across = Quaternion.LookRotation(Vector3.Cross(Vector3.up, flat), Vector3.up);
        part.t.SetPositionAndRotation(at, part.kind == 1 ? across * Quaternion.Euler(90f, 0f, 0f) : across);
    }

    void Awake()
    {
        Instance = this;
        var args = System.Environment.GetCommandLineArgs();
        Wanted = !Application.isEditor && System.Array.IndexOf(args, "-aboard") < 0 && System.Array.IndexOf(args, "-bench") < 0;
        int spares = System.Array.IndexOf(args, "-gust-spares-lowered");
        GustSparesLowered = spares < 0 || spares + 1 >= args.Length || args[spares + 1] != "0";
        // (The screen's size and full screen or not are the player's settings: Play/Settings, from PauseMenu.)
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    void Start()
    {
        if (Wanted) Begin();
    }

    /// <summary>Begin wrecked on the island (a played build does at its start; a test may call it).</summary>
    public void Begin()
    {
        if (Begun) return;
        Begun = Waiting = true;
        LogsPlaced = AtStart;
        plan = IslandPlan.Wreck(seed);
        var way = new Vector3(plan.villageWay.x, 0f, plan.villageWay.y);
        Site = new Vector3(plan.dockFrom.x, 0.02f, plan.dockFrom.y);
        Camp = new Vector3(plan.village.x, plan.Height(plan.village) + 0.05f, plan.village.y);
        siteTurn = Quaternion.LookRotation(way, Vector3.up);
        BreezeUntil = double.PositiveInfinity;
        GustDue = true;
        Blow();
        StartCoroutine(Run());
    }

    // The first breeze, into the sky's wind; and let go when the raft has arrived off the village (the keeper's).
    void Blow()
    {
        var sky = Sky.Instance;
        if (sky == null || plan == null) return;
        home ??= IslandPlan.Home(seed);
        var inv = System.Globalization.CultureInfo.InvariantCulture;
        float dock = raft != null ? (new Vector2(raft.transform.position.x, raft.transform.position.z) - home.DockHead).magnitude : -1f;
        if (Breezing && Done && raft != null && !raft.Stowed && Keeper)
        {
            string landed = Landed();
            if (landed != null)
            {
                BreezeUntil = GameClock.World;
                GustDue = false;
                LandedBy = landed;
                Debug.Log(string.Format(inv, "BREEZE let go at {0:0.0} s of the world's clock: {1}, the raft {2:0} m from the dock's head", BreezeUntil, landed, dock));
            }
            else if (GustDue && dock < GustAt)
            {
                GustDue = false;
                var going = raft.Body.linearVelocity;
                GustStrikes = GameClock.World + Sky.GustWarns;
                GustPlace = new Vector2(raft.transform.position.x + going.x * Sky.GustWarns, raft.transform.position.z + going.z * Sky.GustWarns);
                SignFrom = dock;
                Debug.Log(string.Format(inv, "GUST the warning sign at {0:0.00} s of the world's clock, the raft {1:0.0} m from the dock's head: the gust strikes at {2:0.00} s", GameClock.World, dock, GustStrikes));
            }
        }
        bool blowing = !double.IsNaN(GustStrikes) && GameClock.World < GustStrikes + Sky.GustHolds;
        if (raft != null && blowing && !gustSaid && GameClock.World >= GustStrikes)
        {
            gustSaid = true;
            StruckFrom = dock;
            Debug.Log(string.Format(inv, "GUST strikes at {0:0.00} s of the world's clock, the raft {1:0.0} m from the dock's head, the sail {2:0%} up", GameClock.World, dock, raft.Sail != null ? raft.Sail.set : 0f));
        }
        if (raft != null && Keeper && blowing && !GustSparesLowered && !gustTook && !raft.MastBroken && GameClock.World >= GustStrikes + Sky.GustRises)
        {
            gustTook = true;
            raft.BreakMast();
        }
        if (raft != null && raft.MastBroken != mastWas)
        {
            mastWas = raft.MastBroken;
            if (mastWas)
            {
                MastBrokeAt = GameClock.World;
                MastBrokeFrom = dock;
            }
            Debug.Log(string.Format(inv, "MAST {0} at {1:0.00} s of the world's clock, the raft {2:0.0} m from the dock's head", mastWas ? "the mast broke" : "a mast stepped again", GameClock.World, dock));
        }
        sky.breezeToward = plan.villageWay;
        sky.breezeStrength = IslandPlan.BreezeStrength;
        sky.breezeUntil = BreezeUntil;
        sky.gustStrikes = GustStrikes;
        sky.gustPlace = GustPlace;
        sky.gustStrength = GustStrength;
        sky.gustLeaves = GustLeaves;
    }

    string Landed()
    {
        if (raft.TiedTo != null) return "the raft made fast to post " + raft.TiedTo.Index;
        var s = Sailor.Mine;
        if (s != null && !s.Aboard && !s.Swimming && s.HangingOn == null && !s.Diving && AtHome(s.transform.position)) return "this machine's player stepped ashore";
        foreach (var o in NetSailor.All)
            if (o != null && !o.IsOwner && o.OnBoat == null && !o.InWater && AtHome(o.Feet)) return "player " + o.OwnerClientId + " stepped ashore";
        return null;
    }

    bool AtHome(Vector3 at) => (new Vector2(at.x, at.z) - home.centre).magnitude < (home.dockFrom - home.centre).magnitude + home.dockLength + 8f;

    public void GustFollow(double strikes, Vector2 place)
    {
        if (!Begun) return;
        GustStrikes = strikes;
        GustPlace = place;
    }

    public void SkipTheGust()
    {
        GustDue = false;
        GustStrikes = double.NaN;
        if (raft == null || raft.remote) return;
        if (raft.MastBroken) raft.StepMast();
        raft.Spare(true);
    }

    public void StartingWindLetGoAt(double at)
    {
        BreezeUntil = at;
        SkipTheGust();
    }

    /// <summary>The first breeze as the host has it (a crew member's machine).</summary>
    public void BreezeFollow(double until)
    {
        if (Begun) BreezeUntil = until;
    }

    IEnumerator Run()
    {
        // The boats of the sailing test: the raft is not built yet (it waits, unseen, where it will be);
        // the others are not in this game.
        foreach (var b in FindObjectsByType<Boat>(FindObjectsSortMode.None))
        {
            if (raft == null && b.design.awash) raft = b;
            else b.gameObject.SetActive(false);
        }
        if (raft != null)
        {
            raft.Stow(true);
            raft.Spare(false);
            raft.transform.SetPositionAndRotation(Site + Vector3.up * 0.15f, siteTurn);
        }
        // Onto the beach, looking out to sea, where the smoke is. (The island's ground is still being
        // made when the game starts: held there until it is.)
        float facing = siteTurn.eulerAngles.y;
        float waited = 0f;
        while (Sailor.Mine == null) yield return null;
        do
        {
            Sailor.Mine.Strand(Camp, facing);
            waited += GameClock.Step;
            yield return null;
        }
        while (waited < 30f && (waited < 0.6f || Islands.Instance == null || !Islands.Instance.Ready
            || !Physics.Raycast(Camp + Vector3.up * 5f, Vector3.down, 12f)));
        Sailor.Mine.Strand(Camp, facing);
        BuildParts();
        Waiting = false;
    }

    // What lies on the beach: the logs in a row above the water's edge to one side, the mast and its
    // sail to the other, a few of the wreck's planks; the first log in the shallows; and the ones a
    // hand carries.
    void BuildParts()
    {
        parts = new GameObject("Wreck's parts").transform;
        parts.SetParent(transform, false);
        var way = siteTurn * Vector3.forward;
        var side = siteTurn * Vector3.right;
        // The water's edge: back up the beach from the raft to ground half a metre above the sea.
        var edge = Site;
        for (int i = 0; i < 80 && plan.Height(new Vector2(edge.x, edge.z)) < 0.5f; i++) edge -= way * 0.5f;
        float length = raft != null ? raft.design.length : 4f, thick = raft != null ? raft.design.beam / Logs : 0.4f;

        // The logs: round the shore, where the sea left them (how far round from the raft's place, in
        // degrees: the first two near, the rest further, one most of the way round).
        float[] round = { -32f, 40f, -85f, 150f };
        items = new Part[Logs - AtStart + 1];
        for (int i = 0; i < Logs - AtStart; i++)
        {
            var at = Shore(round[i] + (Hash(i) - 0.5f) * 14f, out var along);
            at.y += thick * 0.42f;
            var log = Log("Log", at, Quaternion.LookRotation(along, Vector3.up) * Quaternion.Euler(0f, (Hash(i + 10) - 0.5f) * 40f, 0f), thick, length, true);
            items[i] = Loose(log, 1, 45f, thick * 0.5f);
        }
        // The raft's frame, afloat in the shallows: the logs in the order they are laid (the two outer
        // ones first, which are there from the start, then inward), and the two cross beams over them.
        frame = new GameObject("Raft's frame").transform;
        frame.SetParent(parts, false);
        frame.SetPositionAndRotation(Site, siteTurn);
        int[] order = { 0, Logs - 1, 1, Logs - 2, 2, Logs - 3 };
        laid = new Transform[Logs];
        for (int i = 0; i < Logs; i++)
        {
            laid[i] = Log("Laid log", Site + side * ((order[i] - (Logs - 1) * 0.5f) * thick), siteTurn, thick, length);
            laid[i].SetParent(frame, true);
            laid[i].gameObject.SetActive(false);
        }
        for (int i = 0; i < 2; i++)
            Log("Cross beam", Site + way * ((i == 0 ? -0.3f : 0.3f) * length) + Vector3.up * (thick * 0.55f), Quaternion.LookRotation(side, Vector3.up), 0.13f, thick * Logs + 0.35f).SetParent(frame, true);
        // The sign of it: a spar stood in the sand at the water's edge, a strip of sailcloth at its head.
        var post = edge + side * 2.6f;
        post.y = plan.Height(new Vector2(post.x, post.z));
        var spar = Log("Spar in the sand", post + Vector3.up * 1.6f, Quaternion.LookRotation(Vector3.up, way) * Quaternion.Euler(0f, 0f, 4f), 0.09f, 3.6f);
        var rag = GameObject.CreatePrimitive(PrimitiveType.Cube);
        rag.name = "Strip of sailcloth";
        Destroy(rag.GetComponent<Collider>());
        rag.transform.SetParent(parts, false);
        rag.transform.SetPositionAndRotation(post + Vector3.up * 3.0f - side * 0.45f, Quaternion.LookRotation(way, Vector3.up));
        rag.transform.localScale = new Vector3(0.9f, 0.5f, 0.02f);
        rag.GetComponent<MeshRenderer>().sharedMaterial = cloth;
        // The mast and its sail: on the far side of the island.
        var mastAt = Shore(-142f, out var mastAlong) + Vector3.up * 0.13f;
        var mast = Mast("Mast and sail", mastAt, Quaternion.LookRotation(mastAlong, Vector3.up));
        var solid = mast.gameObject.AddComponent<CapsuleCollider>();
        solid.direction = 2;
        solid.radius = 0.13f;
        solid.height = 4f;
        items[items.Length - 1] = Loose(mast, 2, 30f, 0.13f);
        // The wreck: what is left of it, in the sand.
        for (int i = 0; i < 5; i++)
        {
            var at = edge + side * (9f + i * 0.7f + Hash(i + 20)) - way * (1.5f + Hash(i + 30) * 2.5f);
            at.y = plan.Height(new Vector2(at.x, at.z)) + 0.25f;
            var plank = GameObject.CreatePrimitive(PrimitiveType.Cube);
            plank.name = "Wreck's plank";
            Destroy(plank.GetComponent<Collider>());
            plank.transform.SetParent(parts, false);
            plank.transform.SetPositionAndRotation(at, Quaternion.Euler(Hash(i + 40) * 50f - 10f, Hash(i + 50) * 360f, Hash(i + 60) * 40f - 20f));
            plank.transform.localScale = new Vector3(0.28f, 0.05f, 1.2f + Hash(i + 70) * 1.4f);
            plank.GetComponent<MeshRenderer>().sharedMaterial = wood;
        }
    }

    // A place on the beach, a little above the water's edge, so many degrees round the island from the
    // raft's place; and the way the shore runs there.
    Vector3 Shore(float degrees, out Vector3 along)
    {
        var out_ = Quaternion.Euler(0f, degrees, 0f) * (siteTurn * Vector3.forward);
        var middle = new Vector3(plan.centre.x, 0f, plan.centre.y);
        float r = 2f;
        while (r < plan.radius * 2f && plan.Height(new Vector2(middle.x + out_.x * r, middle.z + out_.z * r)) > 0.6f) r += 0.5f;
        var at = middle + out_ * r;
        at.y = plan.Height(new Vector2(at.x, at.z));
        along = Vector3.Cross(Vector3.up, out_);
        return at;
    }

    // A loose part: a body that lies, rolls and floats where it is let go.
    static Part Loose(Transform t, int kind, float mass, float radius)
    {
        var body = t.gameObject.AddComponent<Rigidbody>();
        body.mass = mass;
        body.linearDamping = 0.4f;
        body.angularDamping = 3f;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        t.gameObject.AddComponent<Flotsam>().radius = radius;
        return new Part { t = t, body = body, kind = kind };
    }

    Transform Log(string name, Vector3 at, Quaternion turn, float thick, float length, bool solid = false)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        go.name = name;
        if (!solid) Destroy(go.GetComponent<Collider>());
        go.transform.SetParent(parts, false);
        go.transform.SetPositionAndRotation(at, turn * Quaternion.Euler(90f, 0f, 0f));
        go.transform.localScale = new Vector3(thick, length * 0.5f, thick);
        go.GetComponent<MeshRenderer>().sharedMaterial = bark;
        return go.transform;
    }

    // The mast with its sail rolled round it (it lies along its own z).
    Transform Mast(string name, Vector3 at, Quaternion turn)
    {
        var mast = new GameObject(name).transform;
        mast.SetParent(parts, false);
        mast.SetPositionAndRotation(at, turn);
        for (int i = 0; i < 2; i++)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = i == 0 ? "Spar" : "Rolled sail";
            Destroy(go.GetComponent<Collider>());
            go.transform.SetParent(mast, false);
            go.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            go.transform.localPosition = new Vector3(0f, 0f, i == 0 ? 0f : 0.5f);
            go.transform.localScale = i == 0 ? new Vector3(0.11f, 2f, 0.11f) : new Vector3(0.26f, 1.1f, 0.26f);
            go.GetComponent<MeshRenderer>().sharedMaterial = i == 0 ? bark : cloth;
        }
        return mast;
    }

    float Hash(int i) => Mathf.Abs(Mathf.Sin((seed * 977 + i) * 12.9898f) * 43758.547f) % 1f;

    // A place on the raft for a crew member brought aboard it: to one side of the middle, where the host stands.
    Vector3 Beside() => raft.transform.TransformPoint(new Vector3(0.75f, 0f, 0.7f));

    /// <summary>What the host has (a crew member's machine follows it).</summary>
    public void Follow(int logs, bool mast, int jumps)
    {
        if (!Begun) return;
        // (The host loaded a save from before the raft was built, or from fewer logs: back to that, not only
        // ever onward. B16.)
        if (logs < LogsPlaced || MastPlaced && !mast)
        {
            if (Done) Unbuild(Sailor.Mine);
            LogsPlaced = logs;
            MastPlaced = mast;
        }
        LogsPlaced = Mathf.Max(LogsPlaced, logs);
        MastPlaced |= mast;
        // The host has jumped ahead: its crew goes with it, aboard the raft.
        if (jumps != Jumps && Done && raft != null && Sailor.Mine != null)
        {
            Jumps = jumps;
            var s = Sailor.Mine;
            if (s.boat != raft)
            {
                s.Strand(s.transform.position, s.Yaw); // (off whatever it was on or hanging on to)
                s.Board(raft, Beside());
            }
            Debug.Log("NET WARPED with the host, aboard the " + raft.design.name);
        }
    }

    /// <summary>A part of a kind laid at the raft, whichever is nearest to hand (for a test: 1 a log, 2 the mast).</summary>
    public void Lay(int kind)
    {
        for (int i = 0; i < items.Length; i++)
            if (items[i].kind == kind && items[i].state != 1)
            {
                if (i == held) held = -1;
                LayPart(i);
                return;
            }
    }

    // Not built after all (a save from before it was, loaded): the frame and the parts again, and the raft put by
    // where it will be (a crew member's machine has its raft put by as the host's is: Net/NetBoat).
    void Unbuild(Sailor s)
    {
        Done = false;
        parts.gameObject.SetActive(true);
        if (raft == null) return;
        if (s != null && s.boat == raft) s.Strand(Camp, s.Yaw);
        if (raft.remote) return;
        raft.Anchor.Stow();
        raft.Stow(true);
        raft.transform.SetPositionAndRotation(Site + Vector3.up * 0.15f, siteTurn);
    }

    /// <summary>What a save keeps of the beginning (Play/PauseMenu).</summary>
    [System.Serializable]
    public class Saved
    {
        public bool begun, done, storm, mast;
        /// <summary>The first breeze still blows (B35). A save from before there was one has none.</summary>
        public bool breeze;
        public bool gusted, gustHad;
        public double gustAt;
        public Vector2 gustPlace;
        public int logs;
        public Vector3[] partAt;
        public Quaternion[] partTurn;
        public bool[] partLaid;
    }

    /// <summary>The first breeze as a save brings it back: blowing if it blew when the save was made; none if it had
    /// been let go (the raft had arrived), or the save is from before there was one.</summary>
    public static double BreezeLoaded(Saved saved) => saved != null && saved.breeze ? double.PositiveInfinity : double.NegativeInfinity;

    public Saved Save()
    {
        var saved = new Saved { begun = Begun, done = Done, storm = Storming, mast = MastPlaced, logs = LogsPlaced, breeze = Breezing, gusted = !GustDue, gustHad = !double.IsNaN(GustStrikes), gustAt = double.IsNaN(GustStrikes) ? 0.0 : GustStrikes, gustPlace = GustPlace };
        saved.partAt = new Vector3[items.Length];
        saved.partTurn = new Quaternion[items.Length];
        saved.partLaid = new bool[items.Length];
        for (int i = 0; i < items.Length; i++)
        {
            saved.partAt[i] = items[i].t.position;
            saved.partTurn[i] = items[i].t.rotation;
            saved.partLaid[i] = items[i].state == 1;
        }
        return saved;
    }

    /// <summary>(The keeper's.) The beginning as it was saved: how far the raft's building had got, where each loose
    /// part lay, whether the raft was made, and the storm.</summary>
    public void Load(Saved saved)
    {
        if (!Begun || Waiting || parts == null || saved == null || !Keeper) return;
        var s = Sailor.Mine;
        held = -1;
        if (s != null) s.Carrying = 0;
        LogsPlaced = Mathf.Clamp(saved.logs, AtStart, Logs);
        MastPlaced = saved.mast;
        if (Done && !saved.done) Unbuild(s);
        for (int i = 0; i < items.Length && saved.partAt != null && i < saved.partAt.Length; i++)
        {
            if (saved.partLaid[i]) { items[i].state = 1; continue; }
            items[i].state = 0;
            DropAt(i, saved.partAt[i], saved.partTurn[i], Vector3.zero);
        }
        if (!Done && saved.done && s != null) Finish(s);
        BreezeUntil = BreezeLoaded(saved);
        GustDue = Breezing && !saved.gusted;
        GustStrikes = saved.gustHad ? saved.gustAt : double.NaN;
        GustPlace = saved.gustPlace;
        gustSaid = gustTook = saved.gustHad && GameClock.World >= GustStrikes;
        Storm(saved.storm);
    }

    /// <summary>(The keeper's.) The raft put somewhere at once (a load); its crew's machines jump it too, and they come along.</summary>
    public void Place(Vector3 at, Quaternion turned)
    {
        if (raft == null || raft.remote || raft.Stowed) return;
        Put(at, turned);
    }

    /// <summary>Whether the ways past the beginning can be taken here (begun, the island under you, and the raft this machine's to move).</summary>
    public bool CanSkip => Begun && !Waiting && parts != null && raft != null && !raft.remote && Sailor.Mine != null;
    /// <summary>How many times the raft has been jumped somewhere (the crew of a session follows it each time).</summary>
    public int Jumps { get; private set; }
    /// <summary>The storm has been called up (the third jump), and its weather is forced.</summary>
    public bool Storming { get; private set; }

    /// <summary>The storm's weather overhead: everything a storm has.</summary>
    public static readonly WeatherCells.Local StormSky = new()
    {
        humidity = 1f, storm = 1f, overcast = 1f, tops = 1f, high = 0.6f, mid = 0.8f, rainSheet = 1f, stratus = 0.6f, cirrus = 0.5f, size = 1f,
    };
    /// <summary>Where the storm is met: open sea, four kilometres from any land.</summary>
    public static readonly Vector3 StormAt = new(2600f, 0.3f, -2600f);

    /// <summary>Past the building: the raft made, and you aboard it where it lies.</summary>
    public void SkipToRaft()
    {
        if (!CanSkip) return;
        var s = Sailor.Mine;
        if (!Done)
        {
            LogsPlaced = Logs;
            MastPlaced = true;
            Finish(s);
        }
        if (s.boat != raft) s.Board(raft, raft.transform.position);
    }

    /// <summary>Past the first crossing too: aboard the raft off the village's dock, its sail down.</summary>
    public void SkipToVillage()
    {
        if (!CanSkip) return;
        SkipToRaft();
        Storm(false);
        BreezeUntil = double.NegativeInfinity;
        SkipTheGust();
        var home = IslandPlan.Home(seed);
        var way = new Vector3(home.villageWay.x, 0f, home.villageWay.y);
        Put(new Vector3(home.dockFrom.x, 0.2f, home.dockFrom.y) + way * (home.dockLength + 12f), Quaternion.LookRotation(-way, Vector3.up));
    }

    /// <summary>A storm at sea: aboard the raft far from any land, a hurricane's sea running, the storm overhead.</summary>
    public void SkipToStorm()
    {
        if (!CanSkip) return;
        SkipToRaft();
        BreezeUntil = double.NegativeInfinity;
        SkipTheGust();
        Storm(true);
        // (Bow to the seas, as a raft lying to them would be.)
        var sea = Sea.Instance;
        var from = sea != null ? -new Vector3(sea.weather.windToward.x, 0f, sea.weather.windToward.y) : Vector3.forward;
        Put(StormAt, Quaternion.LookRotation(from.sqrMagnitude > 0.01f ? from.normalized : Vector3.forward, Vector3.up));
    }

    /// <summary>Out at sea in the weather as it is: aboard the raft four kilometres from any land, nothing in sight.</summary>
    public void SkipToSea()
    {
        if (!CanSkip) return;
        SkipToRaft();
        Storm(false);
        BreezeUntil = double.NegativeInfinity;
        SkipTheGust();
        var sea = Sea.Instance;
        var with = sea != null ? new Vector3(sea.weather.windToward.x, 0f, sea.weather.windToward.y) : Vector3.forward;
        Put(StormAt, Quaternion.LookRotation(with.sqrMagnitude > 0.01f ? with.normalized : Vector3.forward, Vector3.up));
    }

    /// <summary>The storm's weather, forced or let go (on a crew member's machine too: Net/NetWorld).</summary>
    public void Storm(bool on)
    {
        if (on == Storming) return;
        Storming = on;
        Debug.Log(on ? "NET STORM the storm is overhead" : "NET STORM the storm is let go");
        var sky = Sky.Instance;
        var sea = Sea.Instance;
        if (sky != null)
        {
            sky.force = on ? StormSky : (WeatherCells.Local?)null;
            sky.driveSea = !on;
        }
        if (on && sea != null && (NetWorld.Instance == null || !NetWorld.Instance.IsSpawned || NetWorld.Instance.IsServer))
        {
            // A hurricane's sea: waves some ten metres high and more, a long heavy swell under them.
            var w = sea.weather;
            w.windStrength = 5.4f;
            w.gusts = 1f;
            w.swellHeight = 6f;
            w.swellLength = 260f;
            if (w.windToward.sqrMagnitude < 0.01f) w.windToward = new Vector2(-0.6f, -0.8f);
            w.swellToward = w.windToward;
            sea.weather = w;
        }
    }

    // The raft somewhere else at once, still, its sail down and its anchor aboard; the crew's machines jump it too.
    void Put(Vector3 at, Quaternion turned)
    {
        raft.Anchor.Stow();
        raft.ShowTie(null, 0f);
        raft.Body.position = at;
        raft.Body.rotation = turned;
        raft.transform.SetPositionAndRotation(at, turned);
        if (raft.TryGetComponent(out NetBoat shared)) shared.Jump(at, turned);
        raft.Body.linearVelocity = Vector3.zero;
        raft.Body.angularVelocity = Vector3.zero;
        if (raft.Sail != null) raft.Sail.set = 0f;
        Jumps++;
    }

    void Update()
    {
        using var cost = Cost.Of("Castaway.Update");
        if (Begun) Blow();
        if (!Begun || Waiting || parts == null) return;
        var kb = UnityEngine.InputSystem.Keyboard.current;
        if (kb != null && kb.f6Key.wasPressedThisFrame) SkipToRaft();
        if (kb != null && kb.f7Key.wasPressedThisFrame) SkipToVillage();
        if (kb != null && kb.f8Key.wasPressedThisFrame) SkipToStorm();
        if (kb != null && kb.f9Key.wasPressedThisFrame) SkipToSea();
        var s = Sailor.Mine;
        if (Done || s == null) return;

        if (LogsPlaced >= Logs && MastPlaced)
        {
            Finish(s);
            return;
        }

        for (int i = 0; i < laid.Length; i++) laid[i].gameObject.SetActive(i < LogsPlaced);
        // (The frame floats where it lies: on the water as it is.)
        var sea = Sea.Instance;
        if (sea != null) frame.position = new Vector3(Site.x, sea.HeightAt(Site) - 0.03f, Site.z);

        var cam = Camera.main;
        bool keeper = Keeper;
        int me = Me;
        // Each part where it is: lying (the keeper's physics; a copy elsewhere), in someone's hands, or gone into the raft.
        for (int i = 0; i < items.Length; i++)
        {
            var part = items[i];
            part.t.gameObject.SetActive(part.state != 1);
            if (part.state == 1) continue;
            if (part.state == 0)
            {
                bool still = !keeper || !part.moved;
                if (part.body.isKinematic != still) part.body.isKinematic = still;
                continue;
            }
            part.moved = true;
            part.body.isKinematic = true;
            if (i == held)
            {
                if (cam != null) Carry(part, cam.transform.position, cam.transform.eulerAngles.y);
                continue;
            }
            NetSailor holder = null;
            foreach (var other in NetSailor.All)
                if (other != null && !other.IsOwner && (int)other.OwnerClientId == part.state - 2) holder = other;
            if (holder != null) Carry(part, holder.Eyes, holder.LookYaw);
            // (Its holder has gone, or it was this machine's and is no longer in hand: it falls where it is.)
            else if (keeper) DropAt(i, part.t.position, part.t.rotation, Vector3.zero);
        }

        bool afoot = !s.Aboard && s.HangingOn == null && !s.Diving;
        s.LooseAt = null;
        if (held >= 0 && (!afoot || cam == null || items[held].state == 1)) Release(false);
        if (afoot && cam != null && held < 0)
        {
            // The part looked at, within a reach: a hand closed on it takes it up.
            int n = Physics.SphereCastNonAlloc(cam.transform.position, 0.3f, cam.transform.forward, hits, s.reach + 1.2f, ~0, QueryTriggerInteraction.Ignore);
            float nearest = float.MaxValue;
            int looked = -1;
            for (int h = 0; h < n; h++)
            {
                if (hits[h].rigidbody == null || hits[h].distance >= nearest) continue;
                for (int i = 0; i < items.Length; i++)
                    if (items[i].body == hits[h].rigidbody && items[i].state == 0)
                    {
                        nearest = hits[h].distance;
                        looked = i;
                        s.LooseAt = hits[h].distance > 0f ? hits[h].point : items[i].t.position;
                    }
            }
            if (looked >= 0 && s.HandClosed)
            {
                held = looked;
                items[held].state = 2 + me;
                items[held].taken = GameClock.Time;
                if (!keeper) NetWorld.Instance.TakeRpc(held);
            }
        }
        else if (held >= 0)
        {
            // Carried: let go by the frame in the water and it is laid in it (the logs first, then the
            // mast); let go anywhere else and it falls where you stand.
            var here = s.transform.position - Site;
            here.y = 0f;
            bool fits = items[held].kind == 1 ? LogsPlaced < Logs : LogsPlaced >= Logs;
            bool atRaft = here.magnitude < 3.6f && fits;
            if (atRaft) s.LooseAt = Site + Vector3.up * 0.25f;
            if (!s.HandHeld) Release(atRaft);
        }
        s.Carrying = held >= 0 ? items[held].kind : 0;
    }

    // The part in hand let go: laid at the raft, or dropped where it is.
    void Release(bool lay)
    {
        int i = held;
        held = -1;
        if (i < 0 || items[i].state == 1) return;
        var part = items[i];
        bool keeper = Keeper;
        if (lay)
        {
            if (keeper) LayPart(i);
            else
            {
                part.state = 1;
                part.taken = GameClock.Time;
                NetWorld.Instance.LayRpc(i);
            }
            return;
        }
        if (keeper) DropAt(i, part.t.position, part.t.rotation, Vector3.zero);
        else
        {
            part.state = 0;
            NetWorld.Instance.DropRpc(i, part.t.position, part.t.rotation, Vector3.zero);
        }
    }

    // The raft is made: the boat itself where the logs lay, afloat, its sail down.
    void Finish(Sailor s)
    {
        Done = true;
        held = -1;
        s.Carrying = 0;
        s.LooseAt = null;
        parts.gameObject.SetActive(false);
        if (raft == null) return;
        if (!raft.remote)
        {
            raft.transform.SetPositionAndRotation(Site + Vector3.up * 0.15f, siteTurn);
            raft.Stow(false);
            if (raft.Sail != null) raft.Sail.set = 0f;
            Wake.Splash(Site, 1.5f, 0.3f);
        }
        // (One who joins a crew whose raft is long built and gone comes aboard it, not onto an empty beach.)
        else if ((raft.transform.position - s.transform.position).magnitude > 40f && !s.Aboard)
            s.Board(raft, Beside());
    }
}
