using System.Collections;
using System.Collections.Generic;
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
// For playing it again and again there are five ways past the beginning (the debug panel's buttons,
// or F6 to F9 and F11): the raft already built, with you aboard it at the beach; the village already
// found, aboard the raft off its dock; the open sea in the weather as it is, with nothing in sight;
// a storm at sea, aboard the raft far from any land with a
// hurricane's sea running and the storm overhead; and the flax, aboard the raft off a stand of it on
// the first island it grows on (Land/Flax). In a session they are the host's, and its crew
// goes with it. The parts themselves are loose things (Land/LooseThings), which this ticks each frame.
//
// A played build begins this way. The Editor's Play mode and the tools begin aboard the raft off the
// village, as the sailing test always has (a build too, with -aboard).
public class Castaway : MonoBehaviour
{
    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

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
    public const float GustAt = StartingWind.GustAt, GustStrength = StartingWind.GustStrength, GustLeaves = StartingWind.GustLeaves;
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
    ILandBoat raft;
    Transform[] laid;
    Transform parts, frame;
    float logThick = 0.4f, logLength = 4f, mastForward = 0.3f;
    public float LogThick => logThick;
    public float LogLength => logLength;

    Loose[] items = new Loose[0];
    LooseThings things;

    static bool Keeper => LooseThings.Keeper;

    public int PartCount => items.Length;
    public Vector4 PartPlace(int i) { var p = items[i].transform.position; return new Vector4(p.x, p.y, p.z, StateOf(items[i])); }
    public Quaternion PartTurn(int i) => items[i].transform.rotation;
    public int HeldPart => things != null && things.HeldPart != null ? System.Array.IndexOf(items, things.HeldPart) : -1;
    public int PartKind(int i) => (int)items[i].Kind;

    static int StateOf(Loose x) => x.State == LooseState.Held ? 2 + x.Who : x.State == LooseState.Used ? 1 : 0;

    public void LayPart(Loose part)
    {
        if (!Begun || Done || part == null || part.State == LooseState.Used) return;
        if (part.Kind == LooseKind.Log && LogsPlaced < Logs) LogsPlaced++;
        else if (part.Kind == LooseKind.Mast && LogsPlaced >= Logs) MastPlaced = true;
        else
        {
            things.DropAt(part, part.transform.position, part.transform.rotation, Vector3.zero);
            return;
        }
        part.State = LooseState.Used;
        Wake.Splash(Site, 0.5f, 0.2f);
    }

    public const float LogsLaidWithin = 3.6f, MastSteppedWithin = 1.8f, LooksWithin = 30f, PlacesShownWithin = 25f, CrossingOff = 60f;

    public Vector3 LogPlace(int i) => laid != null ? laid[i].position : Site;
    public Vector3 LogPlace(int i, float along) => LogPlace(i) + (frame != null ? frame.forward : Vector3.forward) * (along * logLength);
    public Vector3 Socket => frame != null ? frame.TransformPoint(new Vector3(0f, logThick * 0.5f, mastForward)) : Site;

    public bool LaysAt(ILandCrew s, Transform eye, LooseKind kind, out Vector3 at)
    {
        at = Site;
        if (laid == null || eye == null) return false;
        bool log = kind == LooseKind.Log;
        if (log ? LogsPlaced >= Logs : LogsPlaced < Logs) return false;
        at = log ? LogPlace(LogsPlaced) : Socket;
        var flat = s.transform.position - (log ? Site : at);
        flat.y = 0f;
        var to = at - eye.position;
        bool looked = to.magnitude < s.ArmsReach + 2.5f && Vector3.Angle(eye.forward, to) < LooksWithin;
        return looked || flat.magnitude < (log ? LogsLaidWithin : MastSteppedWithin);
    }

    public bool ShowsEmptyPlaces(ILandCrew s)
    {
        if (!Begun || Waiting || Done || laid == null || s == null || s.Carrying == 0 || LogsPlaced >= Logs) return false;
        var flat = s.transform.position - Site;
        flat.y = 0f;
        return flat.magnitude < PlacesShownWithin;
    }

    void Awake()
    {
        Instance = this;
        things = GetComponent<LooseThings>();
        if (things == null) things = gameObject.AddComponent<LooseThings>();
        var args = System.Environment.GetCommandLineArgs();
        Wanted = !Application.isEditor && System.Array.IndexOf(args, "-aboard") < 0 && System.Array.IndexOf(args, "-bench") < 0;
        int spares = System.Array.IndexOf(args, "-gust-spares-lowered");
        GustSparesLowered = spares < 0 || spares + 1 >= args.Length || args[spares + 1] != "0";
        Flax.Hidden = System.Array.IndexOf(args, "-no-flax") >= 0;
        Torches.ReadFlags(args);
        IslandWorld.Current.Options = IslandWorld.Current.Options.WithRocksHidden(System.Array.IndexOf(args, "-no-rocks") >= 0);
        GrassShells.Hidden = System.Array.IndexOf(args, "-no-grass") >= 0;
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
        Storm(false);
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
        var sky = theSky.InScene;
        if (sky == null || plan == null) return;
        home ??= IslandPlan.Home(seed);
        var inv = System.Globalization.CultureInfo.InvariantCulture;
        float dock = !LandFaces.Gone(raft) ? (new Vector2(raft.transform.position.x, raft.transform.position.z) - home.DockHead).magnitude : -1f;
        if (Breezing && Done && !LandFaces.Gone(raft) && !raft.Stowed && Keeper)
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
        if (!LandFaces.Gone(raft) && blowing && !gustSaid && GameClock.World >= GustStrikes)
        {
            gustSaid = true;
            StruckFrom = dock;
            Debug.Log(string.Format(inv, "GUST strikes at {0:0.00} s of the world's clock, the raft {1:0.0} m from the dock's head, the sail {2:0%} up", GameClock.World, dock, raft.HasSail ? raft.SailSet : 0f));
        }
        if (!LandFaces.Gone(raft) && Keeper && blowing && !GustSparesLowered && !gustTook && !raft.MastBroken && GameClock.World >= GustStrikes + Sky.GustRises)
        {
            gustTook = true;
            raft.BreakMast();
        }
        if (!LandFaces.Gone(raft) && raft.MastBroken != mastWas)
        {
            mastWas = raft.MastBroken;
            if (mastWas)
            {
                MastBrokeAt = GameClock.World;
                MastBrokeFrom = dock;
            }
            Debug.Log(string.Format(inv, "MAST {0} at {1:0.00} s of the world's clock, the raft {2:0.0} m from the dock's head", mastWas ? "the mast broke" : "a mast stepped again", GameClock.World, dock));
        }
        sky.breezeToward = FairToward.sqrMagnitude > 0.01f && !Breezing ? FairToward : plan.villageWay;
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
        var s = LandCrew.Mine;
        if (s != null && !s.Aboard && !s.Swimming && !s.InAir && !s.Hanging && !s.Diving && AtHome(s.transform.position)) return "this machine's player stepped ashore";
        foreach (var o in Crews.Shared)
            if (Crews.Alive(o) && !o.IsOwner && o.Deck == null && !o.InWater && AtHome(o.Feet)) return "player " + o.Who + " stepped ashore";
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
        if (LandFaces.Gone(raft) || raft.remote) return;
        if (raft.MastBroken) raft.StepMast();
        raft.Spare(true);
    }

    public void StartingWindLetGoAt(double at)
    {
        BreezeUntil = at;
        SkipTheGust();
    }

    public const float FairWindFor = 600f;
    public Vector2 FairToward { get; private set; }

    public void FairWind(Vector2 toward)
    {
        FairToward = toward.normalized;
        BreezeUntil = GameClock.World + FairWindFor;
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "FAIR WIND toward {0:0} degrees at strength {1:0.0} until {2:0.0} s of the world's clock, then the weather's own over {3:0} s",
            Mathf.Repeat(Mathf.Atan2(FairToward.x, FairToward.y) * Mathf.Rad2Deg, 360f), IslandPlan.BreezeStrength, BreezeUntil, Sky.BreezeFades));
    }

    public void FairWindFollow(double until, Vector2 toward)
    {
        if (!Begun) return;
        BreezeUntil = until;
        FairToward = toward;
    }

    IEnumerator Run()
    {
        // The boats of the sailing test: the raft is not built yet (it waits, unseen, where it will be);
        // the others are not in this game.
        foreach (var b in LandFaces.BoatsHere)
        {
            if (LandFaces.Gone(raft) && b.IsTheRaft) raft = b;
            else if (b.name != CanoeYard.CanoeName && !b.ownRaft && !b.stowedAtStart && !b.Lashed && !b.LashedAtStart) b.gameObject.SetActive(false);
        }
        if (!LandFaces.Gone(raft))
        {
            raft.Stow(true);
            raft.Spare(false);
            raft.transform.SetPositionAndRotation(Site + Vector3.up * 0.15f, siteTurn);
        }
        // Onto the beach, looking out to sea, where the smoke is. (The island's ground is still being
        // made when the game starts: held there until it is.)
        float facing = siteTurn.eulerAngles.y;
        float waited = 0f;
        while (LandCrew.Mine == null) yield return null;
        do
        {
            LandCrew.Mine.Strand(Camp, facing);
            waited += GameClock.Step;
            yield return null;
        }
        while (waited < 30f && (waited < 0.6f || Islands.Instance == null || !Islands.Instance.Ready
            || !Physics.Raycast(Camp + Vector3.up * 5f, Vector3.down, 12f)));
        LandCrew.Mine.Strand(Camp, facing);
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
        float length = !LandFaces.Gone(raft) ? raft.design.length : 4f, thick = !LandFaces.Gone(raft) ? raft.design.beam / Logs : 0.4f;
        logThick = thick;
        logLength = length;
        mastForward = !LandFaces.Gone(raft) ? raft.design.mastForward : 0.3f;

        // The logs: round the shore, where the sea left them (how far round from the raft's place, in
        // degrees: the first two near, the rest further, one most of the way round).
        float[] round = { -32f, 40f, -85f, 150f };
        items = new Loose[Logs - AtStart + 1];
        for (int i = 0; i < Logs - AtStart; i++)
        {
            var at = Shore(round[i] + (Hash(i) - 0.5f) * 14f, out var along);
            at.y += thick * 0.42f;
            var log = Log("Log", at, Quaternion.LookRotation(along, Vector3.up) * Quaternion.Euler(0f, (Hash(i + 10) - 0.5f) * 40f, 0f), thick, length, true);
            items[i] = things.Add(log, LooseKind.Log, 45f, thick * 0.5f, i);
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
        items[items.Length - 1] = things.Add(mast, LooseKind.Mast, 30f, 0.13f, items.Length - 1);
        var mouldAt = edge + side * 7.2f - way * 2.6f;
        mouldAt.y = plan.Height(new Vector2(mouldAt.x, mouldAt.z)) + Moulds.Height * 0.5f + 0.05f;
        Moulds.SetPlace(Moulds.ByTheWreck, mouldAt);
        things.MakeMoulds();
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

    float Hash(int i) => Seeded.Sine(seed * 977 + i);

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
            if (Done) Unbuild(LandCrew.Mine);
            LogsPlaced = logs;
            MastPlaced = mast;
        }
        LogsPlaced = Mathf.Max(LogsPlaced, logs);
        MastPlaced |= mast;
        // The host has jumped ahead: its crew goes with it, aboard the raft.
        if (jumps != Jumps && Done && !LandFaces.Gone(raft) && LandCrew.Mine != null)
        {
            Jumps = jumps;
            following = true;
            followFrom = GameClock.Time;
        }
        if (following && LandCrew.Mine != null) FollowTheHost(LandCrew.Mine);
    }

    public const float FollowWaits = 1.5f;

    bool following;
    float followFrom;

    static ILandBoat HostsBoat()
    {
        foreach (var o in Crews.Shared)
            if (Crews.Alive(o) && o.IsOwnedByServer && o.Deck != null) return o.Deck.GetComponentInParent<ILandBoat>();
        return null;
    }

    void FollowTheHost(ILandCrew s)
    {
        var to = HostsBoat();
        if ((to == null || to == raft) && GameClock.Time - followFrom < FollowWaits) return;
        following = false;
        var boat = to != null && !to.Stowed ? to : raft;
        if (s.Deck != boat)
        {
            s.Strand(s.transform.position, s.Yaw);
            s.BoardAt(boat.Deck, boat == raft ? Beside() : boat.transform.TransformPoint(new Vector3(0f, 0f, -0.9f)));
        }
        Debug.Log("NET WARPED with the host, aboard the " + boat.design.name);
    }

    /// <summary>A part of a kind laid at the raft, whichever is nearest to hand (for a test: 1 a log, 2 the mast).</summary>
    public void Lay(int kind)
    {
        for (int i = 0; i < items.Length; i++)
            if ((int)items[i].Kind == kind && items[i].State != LooseState.Used)
            {
                things.Forget(items[i]);
                LayPart(items[i]);
                return;
            }
    }

    // Not built after all (a save from before it was, loaded): the frame and the parts again, and the raft put by
    // where it will be (a crew member's machine has its raft put by as the host's is: Net/NetBoat).
    void Unbuild(ILandCrew s)
    {
        Done = false;
        parts.gameObject.SetActive(true);
        if (LandFaces.Gone(raft)) return;
        if (s != null && s.Deck == raft) s.Strand(Camp, s.Yaw);
        if (raft.remote) return;
        raft.TakeInAnchors();
        raft.Stow(true);
        raft.transform.SetPositionAndRotation(Site + Vector3.up * 0.15f, siteTurn);
    }

    public static double BreezeLoaded(SaveGame.Beginning saved) => saved != null && saved.breeze ? double.PositiveInfinity : double.NegativeInfinity;

    public SaveGame.Beginning Save()
    {
        var saved = new SaveGame.Beginning { begun = Begun, done = Done, storm = Storming, mast = MastPlaced, logs = LogsPlaced, breeze = Breezing, gusted = !GustDue, gustHad = !double.IsNaN(GustStrikes), gustAt = double.IsNaN(GustStrikes) ? 0.0 : GustStrikes, gustPlace = GustPlace };
        saved.partAt = new Vector3[items.Length];
        saved.partTurn = new Quaternion[items.Length];
        saved.partLaid = new bool[items.Length];
        for (int i = 0; i < items.Length; i++)
        {
            saved.partAt[i] = items[i].transform.position;
            saved.partTurn[i] = items[i].transform.rotation;
            saved.partLaid[i] = items[i].State == LooseState.Used;
        }
        return saved;
    }

    public void Load(SaveGame.Beginning saved)
    {
        if (!Begun || Waiting || parts == null || saved == null || !Keeper) return;
        var s = LandCrew.Mine;
        things.ForgetParts();
        if (s != null) s.Carrying = 0;
        LogsPlaced = Mathf.Clamp(saved.logs, AtStart, Logs);
        MastPlaced = saved.mast;
        if (Done && !saved.done) Unbuild(s);
        for (int i = 0; i < items.Length && saved.partAt != null && i < saved.partAt.Length; i++)
        {
            if (saved.partLaid[i]) { items[i].State = LooseState.Used; continue; }
            items[i].State = LooseState.Free;
            things.DropAt(items[i], saved.partAt[i], saved.partTurn[i], Vector3.zero);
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
        if (LandFaces.Gone(raft) || raft.remote || raft.Stowed) return;
        Put(at, turned);
    }

    public void Place(ILandBoat b, Vector3 at, Quaternion turned)
    {
        if (LandFaces.Gone(b) || b.remote || b.Stowed) return;
        Put(b, at, turned);
    }

    /// <summary>Whether the ways past the beginning can be taken here (begun, the island under you, and the raft this machine's to move).</summary>
    public bool CanSkip => Begun && !Waiting && parts != null && !LandFaces.Gone(raft) && !raft.remote && LandCrew.Mine != null;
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
        FinishRaft();
        var s = LandCrew.Mine;
        if (s.Deck != raft) s.BoardAt(raft.Deck, raft.transform.position);
    }

    void FinishRaft()
    {
        var s = LandCrew.Mine;
        if (!Done)
        {
            LogsPlaced = Logs;
            MastPlaced = true;
            Finish(s);
            var sea = theSea;
            var at = raft.Floating(sea, raft.transform.position);
            raft.transform.SetPositionAndRotation(at, raft.Level(sea, at, raft.transform.rotation));
            raft.LayOnSeaAgain();
        }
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
        PutOnSea(new Vector3(home.dockFrom.x, 0.2f, home.dockFrom.y) + way * (home.dockLength + 12f), Quaternion.LookRotation(-way, Vector3.up));
    }

    public static Vector3 CrossingFrom(int seed)
    {
        var home = IslandPlan.Home(seed);
        var way = new Vector3(home.villageWay.x, 0f, home.villageWay.y).normalized;
        return new Vector3(home.dockFrom.x, 0.2f, home.dockFrom.y) + way * (home.dockLength + CrossingOff);
    }

    public static Vector3 ForestOff(int seed)
    {
        var t = IslandPlan.Forest(seed).tall;
        var off = t.landingWater - (t.landing - t.landingWater).normalized * CrossingOff;
        return new Vector3(off.x, 0.2f, off.y);
    }

    public static List<Vector3> CrossingWay(int seed, bool outbound)
    {
        var t = IslandPlan.Forest(seed).tall;
        var home = CrossingFrom(seed);
        var marks = t.Approach(new Vector2(home.x, home.z));
        var way = new List<Vector3>(marks.Count + 1);
        foreach (var m in marks) way.Add(new Vector3(m.x, 0.2f, m.y));
        if (outbound) return way;
        way.Reverse();
        way.RemoveAt(0);
        way.Add(home);
        return way;
    }

    public static Vector3 ForestLanding(int seed)
    {
        var t = IslandPlan.Forest(seed).tall;
        return new Vector3(t.landingWater.x, 0.2f, t.landingWater.y);
    }

    public void SkipToForest()
    {
        if (!CanSkip) return;
        SkipToRaft();
        Storm(false);
        BreezeUntil = double.NegativeInfinity;
        SkipTheGust();
        var t = IslandPlan.Forest(seed).tall;
        var at = ForestLanding(seed);
        var to = new Vector3(t.landing.x - at.x, 0f, t.landing.y - at.z);
        PutAboard(TheCrossingsBoat(raft), at, Quaternion.LookRotation(to.sqrMagnitude > 0.01f ? to.normalized : Vector3.forward, Vector3.up));
    }

    public void SkipToCrossing()
    {
        if (!CanSkip) return;
        SkipToRaft();
        Storm(false);
        BreezeUntil = double.NegativeInfinity;
        SkipTheGust();
        var from = CrossingFrom(seed);
        var to = ForestLanding(seed);
        var way = to - from;
        way.y = 0f;
        PutAboard(TheCrossingsBoat(raft), Vector3.Lerp(from, to, 0.5f), Quaternion.LookRotation(way.normalized, Vector3.up));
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
        var sea = theSea;
        var from = sea.Here ? -new Vector3(sea.Weather.windToward.x, 0f, sea.Weather.windToward.y) : Vector3.forward;
        PutOnSea(StormAt, Quaternion.LookRotation(from.sqrMagnitude > 0.01f ? from.normalized : Vector3.forward, Vector3.up));
    }

    /// <summary>Out at sea in the weather as it is: aboard the raft four kilometres from any land, nothing in sight.</summary>
    public void SkipToSea()
    {
        if (!CanSkip) return;
        SkipToRaft();
        Storm(false);
        BreezeUntil = double.NegativeInfinity;
        SkipTheGust();
        var with = WindToward(StormAt);
        PutOnSea(StormAt, Quaternion.LookRotation(with.sqrMagnitude > 0.01f ? with.normalized : Vector3.forward, Vector3.up));
    }

    public const float OpenSeaPastHomeWaters = 2000f;

    public static Vector2 OpenSeaAt(int seed, PaceSettings pace)
    {
        var home = IslandPlan.Home(seed).centre;
        var first = new Vector2(StormAt.x, StormAt.z) - home;
        float from = Mathf.Max(first.magnitude, (pace[Storms.HomeKm] + pace[Storms.HomeFadeKm]) * 1000f + OpenSeaPastHomeWaters);
        float bearing = Mathf.Atan2(first.x, first.y);
        for (int ring = 0; ring < GlassRings; ring++)
            for (int k = 0; k < GlassBearings; k++)
            {
                float r = from + ring * GlassRingStep, a = bearing + k * 2f * Mathf.PI / GlassBearings;
                var at = home + new Vector2(Mathf.Round(r * Mathf.Sin(a)), Mathf.Round(r * Mathf.Cos(a)));
                IslandPlan.Near(seed, at, GlassFromLand, glassNear);
                if (glassNear.Count == 0) return at;
            }
        return home + first.normalized * from;
    }

    public void SkipToOpenSea()
    {
        if (!CanSkip) return;
        SkipToRaft();
        Storm(false);
        BreezeUntil = double.NegativeInfinity;
        SkipTheGust();
        var at = OpenSeaAt(seed, Pace.Settings);
        var to = new Vector3(at.x, StormAt.y, at.y);
        var with = WindToward(to);
        PutOnSea(to, Quaternion.LookRotation(with.sqrMagnitude > 0.01f ? with.normalized : Vector3.forward, Vector3.up));
    }

    public void SkipTo(Vector3 at, Quaternion turned, bool sailSet)
    {
        if (!CanSkip) return;
        SkipToRaft();
        ClearTheSky();
        PutAboard(raft, at, turned);
        if (sailSet) raft.SetSails(1f);
    }

    public bool ReadyToJump()
    {
        if (!CanSkip) return false;
        FinishRaft();
        ClearTheSky();
        return true;
    }

    void ClearTheSky()
    {
        Storm(false);
        BreezeUntil = double.NegativeInfinity;
        FairToward = Vector2.zero;
        SkipTheGust();
    }

    public Vector3 WindToward(Vector3 at)
    {
        var sky = theSky;
        var sea = theSea;
        var felt = sea.Here ? new Vector3(sea.Weather.windToward.x, 0f, sea.Weather.windToward.y) : Vector3.forward;
        if (!sky.Here || !sky.DrivesSea) return felt;
        var m = WeatherAhead.At(seed, new Vector2(at.x, at.z), GameClock.World, Pace.Settings, sky.HourShift, sky.Latitude, new WeatherCells.Systems());
        return m.wind.sqrMagnitude > 0.01f ? new Vector3(m.wind.x, 0f, m.wind.y).normalized : felt;
    }

    public static readonly float[] GlassHours = { 13f, 17.9f, 0f };
    public static readonly string[] GlassNames = { "day", "dusk", "night" };
    public const float GlassInto = 30f, GlassFromLand = 4000f, GlassRingStep = 2500f;
    public const int GlassBearings = 12, GlassRings = 4;
    public const double GlassLooks = 6 * 3600.0;
    int glassLight = -1, glassJump = -1;
    static readonly List<IslandPlan> glassNear = new();

    public int GlassNext => glassJump == Jumps ? (glassLight + 1) % GlassHours.Length : 0;

    public Vector2 GlassAt { get; private set; }

    public static bool GlassPlace(int seed, double world, PaceSettings pace, out Vector2 at)
    {
        var first = new Vector2(StormAt.x, StormAt.z);
        float from = first.magnitude, bearing = Mathf.Atan2(first.x, first.y);
        for (int ring = 0; ring < GlassRings; ring++)
            for (int k = 0; k < GlassBearings; k++)
            {
                float r = from + ring * GlassRingStep, a = bearing + k * 2f * Mathf.PI / GlassBearings;
                at = new Vector2(Mathf.Round(r * Mathf.Sin(a)), Mathf.Round(r * Mathf.Cos(a)));
                IslandPlan.Near(seed, at, GlassFromLand, glassNear);
                if (glassNear.Count > 0) continue;
                if (!double.IsNaN(WeatherKinds.Next(Calm.Weather, seed, at, world, -GlassInto, pace, GlassLooks))) return true;
            }
        at = first;
        return false;
    }

    public void SkipToGlass()
    {
        if (!CanSkip) return;
        int light = GlassNext;
        bool found = GlassPlace(seed, GameClock.World, Pace.Settings, out var at);
        GlassAt = at;
        SkipToRaft();
        Storm(false);
        BreezeUntil = double.NegativeInfinity;
        SkipTheGust();
        var sky = theSky;
        if (sky.Here) sky.ShiftHour(Mathf.Repeat(GlassHours[light] - sky.HourAt(GameClock.World), 24f));
        bool calm = found && WeatherAhead.CalmIn(seed, at, -GlassInto);
        CalmWater.Again();
        var sea = theSea;
        var with = sea.Here ? new Vector3(sea.Weather.windToward.x, 0f, sea.Weather.windToward.y) : Vector3.forward;
        PutOnSea(new Vector3(at.x, StormAt.y, at.y), Quaternion.LookRotation(with.sqrMagnitude > 0.01f ? with.normalized : Vector3.forward, Vector3.up));
        glassLight = light;
        glassJump = Jumps;
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "GLASS the glass sea by {0} at ({1:0}, {2:0}): {3}", GlassNames[light], at.x, at.y,
            calm ? "the calm " + GlassInto.ToString("0", System.Globalization.CultureInfo.InvariantCulture) + " s in" : "no calm found"));
    }

    public Vector3 FlaxStandAt { get; private set; }

    public void SkipToFlax()
    {
        if (!CanSkip) return;
        var isle = Flax.FirstIsland(seed);
        if (!Flax.Landing(isle, out var stand, out var water)) return;
        SkipToRaft();
        Storm(false);
        BreezeUntil = double.NegativeInfinity;
        SkipTheGust();
        FlaxStandAt = stand;
        var toShore = new Vector3(stand.x - water.x, 0f, stand.z - water.z);
        PutOnSea(water, Quaternion.LookRotation(toShore.sqrMagnitude > 0.01f ? toShore.normalized : Vector3.forward, Vector3.up));
    }

    /// <summary>The storm's weather, forced or let go (on a crew member's machine too: Net/NetWorld).</summary>
    public void Storm(bool on)
    {
        if (on == Storming) return;
        Storming = on;
        Debug.Log(on ? "NET STORM the storm is overhead" : "NET STORM the storm is let go");
        var sky = theSky.InScene;
        var sea = theSea;
        if (sky != null)
        {
            sky.force = on ? StormSky : (WeatherCells.Local?)null;
            sky.driveSea = !on;
        }
        if (on && sea.Here && Shared.Keeper)
        {
            // A hurricane's sea: waves some ten metres high and more, a long heavy swell under them.
            var w = sea.Weather;
            w.windStrength = 5.4f;
            w.gusts = 1f;
            w.swellHeight = 6f;
            w.swellLength = 260f;
            if (w.windToward.sqrMagnitude < 0.01f) w.windToward = new Vector2(-0.6f, -0.8f);
            w.swellToward = w.windToward;
            sea.InScene.weather = w;
        }
    }

    // The raft somewhere else at once, still, its sail down and its anchor aboard; the crew's machines jump it too.
    void Put(Vector3 at, Quaternion turned) => Put(raft, at, turned);

    void Put(ILandBoat b, Vector3 at, Quaternion turned)
    {
        b.TakeInAnchors();
        b.ShowTie(null, 0f);
        b.Body.position = at;
        b.Body.rotation = turned;
        b.transform.SetPositionAndRotation(at, turned);
        b.Jump(at, turned);
        b.Body.linearVelocity = Vector3.zero;
        b.Body.angularVelocity = Vector3.zero;
        b.Jumped();
        b.SetSails(0f);
        Jumps++;
    }

    void PutOnSea(Vector3 at, Quaternion turned) => PutOnSea(raft, at, turned);

    void PutOnSea(ILandBoat b, Vector3 at, Quaternion turned)
    {
        var sea = theSea;
        var floating = b.Floating(sea, at);
        Put(b, floating, b.Level(sea, floating, turned));
        b.LayOnSeaAgain();
    }

    public static ILandBoat TheCrossingsBoat(ILandBoat raft)
    {
        var canoe = CanoeYard.Instance != null ? CanoeYard.Instance.LaunchNow() : null;
        return !LandFaces.Gone(canoe) ? canoe : raft;
    }

    void PutAboard(ILandBoat b, Vector3 at, Quaternion turned)
    {
        PutOnSea(b, at, turned);
        var s = LandCrew.Mine;
        if (s != null && s.Deck != b) s.BoardAt(b.Deck, b.transform.position);
    }

    void Update()
    {
        using var cost = Cost.Of("Castaway.Update");
        if (Begun) Blow();
        var s = LandCrew.Mine;
        bool building = Begun && !Waiting && parts != null && !Done && s != null;
        if (Begun && !Waiting && parts != null)
        {
            var kb = UnityEngine.InputSystem.Keyboard.current;
            if (kb != null && kb.f6Key.wasPressedThisFrame) SkipToRaft();
            if (kb != null && kb.f7Key.wasPressedThisFrame)
            {
                if (kb.shiftKey.isPressed) SkipToForest();
                else SkipToVillage();
            }
            if (kb != null && kb.f8Key.wasPressedThisFrame)
            {
                if (kb.shiftKey.isPressed) SkipToCrossing();
                else SkipToStorm();
            }
            if (kb != null && kb.f9Key.wasPressedThisFrame)
            {
                if (kb.shiftKey.isPressed) SkipToGlass();
                else SkipToOpenSea();
            }
            if (kb != null && kb.f11Key.wasPressedThisFrame) SkipToFlax();
            if (building && LogsPlaced >= Logs && MastPlaced)
            {
                Finish(s);
                building = false;
            }
            else if (building)
            {
                for (int i = 0; i < laid.Length; i++) laid[i].gameObject.SetActive(i < LogsPlaced);
                var sea = theSea;
                if (sea.Here) frame.position = new Vector3(Site.x, sea.HeightAt(Site) - 0.03f, Site.z);
            }
        }
        things.Tick(building);
    }

    // The raft is made: the boat itself where the logs lay, afloat, its sail down.
    void Finish(ILandCrew s)
    {
        Done = true;
        things.ForgetParts();
        s.Carrying = 0;
        s.LooseAt = null;
        parts.gameObject.SetActive(false);
        if (LandFaces.Gone(raft)) return;
        if (!raft.remote)
        {
            raft.transform.SetPositionAndRotation(Site + Vector3.up * 0.15f, siteTurn);
            raft.Stow(false);
            if (raft.HasSail) raft.SailSet = 0f;
            Wake.Splash(Site, 1.5f, 0.3f);
        }
        // (One who joins a crew whose raft is long built and gone comes aboard it, not onto an empty beach.)
        else if ((raft.transform.position - s.transform.position).magnitude > 40f && !s.Aboard)
            s.BoardAt(raft.Deck, Beside());
    }
}
