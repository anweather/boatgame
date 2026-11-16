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
// The parts are counted, not tracked one by one: a log taken is a log off the pile, one let go
// anywhere but at the raft is back on it. So in a session only the count is shared (Net/NetWorld),
// and what each crew member has in hand (Net/NetSailor).
//
// For playing it again and again there are three ways past the beginning (the debug panel's buttons,
// or F6, F7 and F8): the raft already built, with you aboard it at the beach; the village already
// found, aboard the raft off its dock; and a storm at sea, aboard the raft far from any land with a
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

    IslandPlan plan;
    Quaternion siteTurn;
    Boat raft;
    int carrying; // 0 nothing, 1 a log, 2 the mast
    Transform[] pile, laid;
    Transform pileMast, heldLog, heldMast, parts, frame;

    void Awake()
    {
        Instance = this;
        var args = System.Environment.GetCommandLineArgs();
        Wanted = !Application.isEditor && System.Array.IndexOf(args, "-aboard") < 0 && System.Array.IndexOf(args, "-bench") < 0;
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
        StartCoroutine(Run());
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
            waited += Time.unscaledDeltaTime;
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
        pile = new Transform[Logs - AtStart];
        for (int i = 0; i < pile.Length; i++)
        {
            var at = Shore(round[i] + (Hash(i) - 0.5f) * 14f, out var along);
            at.y += thick * 0.4f;
            pile[i] = Log("Log", at, Quaternion.LookRotation(along, Vector3.up) * Quaternion.Euler(0f, (Hash(i + 10) - 0.5f) * 40f, 0f), thick, length);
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
        var mastAt = Shore(-142f, out var mastAlong) + Vector3.up * 0.12f;
        pileMast = Mast("Mast and sail", mastAt, Quaternion.LookRotation(mastAlong, Vector3.up));
        heldLog = Log("Log in hand", Vector3.zero, Quaternion.identity, thick, length);
        heldMast = Mast("Mast in hand", Vector3.zero, Quaternion.identity);
        heldLog.gameObject.SetActive(false);
        heldMast.gameObject.SetActive(false);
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

    Transform Log(string name, Vector3 at, Quaternion turn, float thick, float length)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        go.name = name;
        Destroy(go.GetComponent<Collider>());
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

    /// <summary>A part laid at the raft (on the machine that keeps the count).</summary>
    public void Lay(int kind)
    {
        if (!Begun || Done) return;
        if (kind == 1 && LogsPlaced < Logs) LogsPlaced++;
        else if (kind == 2 && LogsPlaced >= Logs) MastPlaced = true;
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
        humidity = 1f, storm = 1f, overcast = 1f, tops = 1f, high = 0.6f, mid = 0.8f, rainSheet = 1f, stratus = 0.6f, cirrus = 0.5f,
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
        var home = IslandPlan.Home(seed);
        var way = new Vector3(home.villageWay.x, 0f, home.villageWay.y);
        Put(new Vector3(home.dockFrom.x, 0.2f, home.dockFrom.y) + way * (home.dockLength + 12f), Quaternion.LookRotation(-way, Vector3.up));
    }

    /// <summary>A storm at sea: aboard the raft far from any land, a hurricane's sea running, the storm overhead.</summary>
    public void SkipToStorm()
    {
        if (!CanSkip) return;
        SkipToRaft();
        Storm(true);
        // (Bow to the seas, as a raft lying to them would be.)
        var sea = Sea.Instance;
        var from = sea != null ? -new Vector3(sea.weather.windToward.x, 0f, sea.weather.windToward.y) : Vector3.forward;
        Put(StormAt, Quaternion.LookRotation(from.sqrMagnitude > 0.01f ? from.normalized : Vector3.forward, Vector3.up));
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
        if (!Begun || Waiting || parts == null) return;
        var kb = UnityEngine.InputSystem.Keyboard.current;
        if (kb != null && kb.f6Key.wasPressedThisFrame) SkipToRaft();
        if (kb != null && kb.f7Key.wasPressedThisFrame) SkipToVillage();
        if (kb != null && kb.f8Key.wasPressedThisFrame) SkipToStorm();
        var s = Sailor.Mine;
        if (Done || s == null)
        {
            if (s != null) s.LooseAt = null;
            return;
        }
        if (LogsPlaced >= Logs && MastPlaced)
        {
            Finish(s);
            return;
        }

        // What the others have in hand comes off the pile too.
        int othersLogs = 0;
        bool othersMast = false;
        foreach (var other in NetSailor.All)
        {
            if (other == null || other.IsOwner) continue;
            if (other.Carrying == 1) othersLogs++;
            else if (other.Carrying == 2) othersMast = true;
        }
        int left = Mathf.Max(0, Logs - LogsPlaced - othersLogs - (carrying == 1 ? 1 : 0));
        for (int i = 0; i < pile.Length; i++) pile[i].gameObject.SetActive(i < left);
        for (int i = 0; i < laid.Length; i++) laid[i].gameObject.SetActive(i < LogsPlaced);
        pileMast.gameObject.SetActive(!MastPlaced && !othersMast && carrying != 2);
        // (The frame floats where it lies: on the water as it is.)
        var sea = Sea.Instance;
        if (sea != null) frame.position = new Vector3(Site.x, sea.HeightAt(Site) - 0.03f, Site.z);

        var cam = Camera.main;
        bool afoot = !s.Aboard && s.HangingOn == null && !s.Diving;
        s.LooseAt = null;
        if (!afoot || cam == null)
        {
            carrying = 0;
        }
        else if (carrying == 0)
        {
            // A part looked at, within a reach: a hand closed on it takes it up.
            float best = 22f;
            int kind = 0;
            for (int i = 0; i <= left && i <= pile.Length; i++)
            {
                bool mast = i == left;
                if (mast && !pileMast.gameObject.activeSelf) continue;
                if (!mast && i >= pile.Length) continue;
                var at = mast ? pileMast.position : pile[i].position;
                var to = at - cam.transform.position;
                float angle = Vector3.Angle(cam.transform.forward, to);
                if (to.magnitude < s.reach + 1.2f && angle < best)
                {
                    best = angle;
                    kind = mast ? 2 : 1;
                    s.LooseAt = at;
                }
            }
            if (kind != 0 && s.HandClosed) carrying = kind;
        }
        else
        {
            // Carried: let go by the logs in the water and it is laid with them (the logs first, then
            // the mast); let go anywhere else and it is back where it lay.
            var here = s.transform.position - Site;
            here.y = 0f;
            bool fits = carrying == 1 ? LogsPlaced < Logs : LogsPlaced >= Logs;
            bool atRaft = here.magnitude < 3.6f && fits;
            if (atRaft) s.LooseAt = Site + Vector3.up * 0.25f;
            if (!s.HandHeld)
            {
                if (atRaft)
                {
                    if (NetWorld.Instance != null && NetWorld.Instance.IsSpawned && !NetWorld.Instance.IsServer) NetWorld.Instance.LayRpc(carrying);
                    Lay(carrying);
                    Wake.Splash(Site, 0.5f, 0.2f);
                }
                carrying = 0;
            }
        }
        s.Carrying = carrying;
        // In the hands: held across the body, low.
        heldLog.gameObject.SetActive(carrying == 1);
        heldMast.gameObject.SetActive(carrying == 2);
        if (carrying != 0 && cam != null)
        {
            var flat = Vector3.ProjectOnPlane(cam.transform.forward, Vector3.up).normalized;
            var at = cam.transform.position + flat * 1.0f - Vector3.up * 0.85f;
            var across = Quaternion.LookRotation(Vector3.Cross(Vector3.up, flat), Vector3.up);
            if (carrying == 1) heldLog.SetPositionAndRotation(at, across * Quaternion.Euler(90f, 0f, 0f));
            else heldMast.SetPositionAndRotation(at, across);
        }
    }

    // The raft is made: the boat itself where the logs lay, afloat, its sail down.
    void Finish(Sailor s)
    {
        Done = true;
        carrying = 0;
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
