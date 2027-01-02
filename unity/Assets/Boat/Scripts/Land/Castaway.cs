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
    public const int SkipRows = 100;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void PlaceRows() => MenuRows.Place(SkipRows, true, add =>
    {
        var cast = Instance;
        if (cast == null || !cast.CanSkip) return;
        add("Go to the village", cast.SkipToVillage);
        add("Go to the forest island", cast.SkipToForest);
        if (CastawayPlaces.ValleyHere(cast.seed)) add("Go to the valley isle", cast.SkipToValley);
        add("Go to the open sea", cast.SkipToOpenSea);
    });

    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    public const int Logs = RaftBuilding.Logs, AtStart = RaftBuilding.AtStart;

    readonly RaftBuilding raftBuilt = new();

    public Material bark, cloth, wood;
    public int seed = 1;

    public static Castaway Instance { get; private set; }
    public static bool HasBegun => Instance != null && Instance.Begun;
    public static bool MaySkip => Instance != null && Instance.CanSkip;
    public static bool Wanted { get; private set; }
    public static bool StartsWrecked => !Application.isEditor && !CommandLine.Has("-aboard") && !CommandLine.Has("-bench");

    public bool Begun { get; private set; }
    public bool Waiting { get; private set; }
    public StartHold Hold { get; } = new();
    public bool Done { get; private set; }
    public int LogsPlaced => raftBuilt.LogsPlaced;
    public bool MastPlaced => raftBuilt.MastPlaced;
    public Vector3 Site { get; private set; }

    public Quaternion SiteTurn => siteTurn;
    public Vector3 Camp { get; private set; }
    public double BreezeUntil { get; private set; } = double.NegativeInfinity;
    public bool Breezing => double.IsPositiveInfinity(BreezeUntil);
    public const float GustAt = StartingWind.GustAt, GustStrength = StartingWind.GustStrength, GustLeaves = StartingWind.GustLeaves;
    public static bool GustSparesLowered = true;
    public bool GustDue { get; private set; }
    public double GustStrikes { get; private set; } = double.NaN;
    public Vector2 GustPlace { get; private set; }
    public double SmallGust { get; private set; } = double.NaN;
    public Vector2 SmallGustPlace { get; private set; }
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
        if (!raftBuilt.Lay(part.Kind))
        {
            things.DropAt(part, part.transform.position, part.transform.rotation, Vector3.zero);
            return;
        }
        part.State = LooseState.Used;
        Wake.Splash(Site, 0.5f, 0.2f);
    }

    public const float LogsLaidWithin = CastawayPlaces.LogsLaidWithin, PlacesShownWithin = 25f;

    public static readonly bool HandShown = CommandLine.Has("-hand-shown");

    public Vector3 LogPlace(int i) => laid != null ? laid[i].position : Site;
    public Vector3 LogPlace(int i, float along) => LogPlace(i) + (frame != null ? frame.forward : Vector3.forward) * (along * logLength);
    public Vector3 Socket => frame != null ? frame.TransformPoint(RaftBuilding.SocketAt(logThick, mastForward)) : Site;

    public bool LaysAt(ILandCrew s, Transform eye, LooseKind kind, out Vector3 at)
    {
        at = Site;
        if (laid == null || eye == null) return false;
        bool log = kind == LooseKind.Log;
        if (!raftBuilt.Takes(kind)) return false;
        at = log ? LogPlace(LogsPlaced) : Socket;
        return CastawayPlaces.Lays(log, s.transform.position, Site, at, eye.position, eye.forward, s.ArmsReach, HandShown);
    }

    public bool ShowsEmptyPlaces(ILandCrew s)
    {
        if (!Begun || Waiting || Done || laid == null || s == null || !raftBuilt.ShowsWhatIsMissing(s.Carrying != 0, HandShown, AtStart)) return false;
        return CastawayPlaces.Within(s.transform.position, Site, PlacesShownWithin);
    }

    void Awake()
    {
        Instance = this;
        things = GetComponent<LooseThings>();
        if (things == null) things = gameObject.AddComponent<LooseThings>();
        var args = CommandLine.Given;
        Wanted = StartsWrecked;
        int spares = System.Array.IndexOf(args, "-gust-spares-lowered");
        GustSparesLowered = spares < 0 || spares + 1 >= args.Length || args[spares + 1] != "0";
        Flax.Hidden = System.Array.IndexOf(args, "-no-flax") >= 0;
        Torches.ReadFlags(args);
        IslandWorld.Current.Options = IslandWorld.Current.Options.WithRocksHidden(System.Array.IndexOf(args, "-no-rocks") >= 0);
        GrassShells.Hidden = System.Array.IndexOf(args, "-no-grass") >= 0;
    }

    void OnDestroy()
    {
        if (Instance != this) return;
        Instance = null;
        FrameShare.Now.InTheDark = LowWork.InTheDark = false;
        CoresLeft.PlayIsAwaited();
    }

    void Start()
    {
        if (Wanted) Begin();
        else CoresLeft.PlayBegins();
    }

    public void Begin()
    {
        Storm(false);
        if (Begun) return;
        Begun = Waiting = true;
        begunFrom = GameClock.RealSeconds;
        raftBuilt.Set(AtStart, false);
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

    void Blow()
    {
        var sky = theSky.InScene;
        if (sky == null || plan == null) return;
        if (Keeper) FirstDay(sky);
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
            else if (GustDue && StartingWind.Comes(dock))
            {
                GustDue = false;
                var going = raft.Body.linearVelocity;
                GustStrikes = GameClock.World + Sky.GustWarns;
                GustPlace = StartingWind.StrikesAt(new Vector2(raft.transform.position.x, raft.transform.position.z), new Vector2(going.x, going.z));
                SignFrom = dock;
                Debug.Log(string.Format(inv, "GUST the warning sign at {0:0.00} s of the world's clock, the raft {1:0.0} m from the dock's head: the gust strikes at {2:0.00} s", GameClock.World, dock, GustStrikes));
            }
        }
        TellsOfTheGust(dock);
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
            else if (Keeper && OurShelf.On && LooseThings.Instance != null) LooseThings.Instance.TheOldMast(raft);
            Debug.Log(string.Format(inv, "MAST {0} at {1:0.00} s of the world's clock, the raft {2:0.0} m from the dock's head", mastWas ? "the mast broke" : "a mast stepped again", GameClock.World, dock));
        }
        sky.breezeToward = FairToward.sqrMagnitude > 0.01f && !Breezing ? FairToward : plan.villageWay;
        sky.breezeStrength = IslandPlan.BreezeStrength;
        sky.breezeUntil = BreezeUntil;
        sky.gustStrikes = GustStrikes;
        sky.gustPlace = GustPlace;
        sky.gustStrength = GustStrength;
        sky.smallGust = SmallGust;
        sky.smallGustPlace = SmallGustPlace;
        sky.gustLeaves = GustLeaves;
    }

    public const float UnderWayFrom = 15f;

    bool UnderWay => Done && !LandFaces.Gone(raft) && !raft.Stowed && (raft.transform.position - Site).sqrMagnitude > UnderWayFrom * UnderWayFrom;

    void FirstDay(Sky sky)
    {
        if (Sky.FirstDayWaiting && FirstDayWaits.Holds(GameClock.World, sky.HourShift, UnderWay))
        {
            sky.DayWaits = FirstDayWaits.Waits(GameClock.World, Pace.Settings.startHour, Pace.Settings.DaySeconds);
            return;
        }
        if (!Sky.FirstDayWaiting || sky.HourShift != 0f && sky.DayWaits == 0f) return;
        sky.HourShift += FirstDayWaits.Laid(sky.DayWaits);
        sky.DayWaits = 0f;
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

    bool AtHome(Vector3 at) => CastawayPlaces.AtHome(home, at);

    public void GustFollow(double strikes, Vector2 place)
    {
        if (!Begun) return;
        GustStrikes = strikes;
        GustPlace = place;
        GustDue = double.IsNaN(strikes);
    }

    void TellsOfTheGust(float dock)
    {
        if (!Sky.SquallWarns || !GustDue || !Breezing || !Done || !double.IsNaN(SmallGust) || LandFaces.Gone(raft) || raft.Stowed || !Keeper || !SquallSigns.GustComes(dock)) return;
        var going = raft.Body.linearVelocity;
        SmallGust = GameClock.World + SquallSigns.GustWarns;
        SmallGustPlace = new Vector2(raft.transform.position.x + going.x * SquallSigns.GustWarns, raft.transform.position.z + going.z * SquallSigns.GustWarns);
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "GUST a small one first: the raft {0:0.0} m from the dock's head, it passes at {1:0.00} s", dock, SmallGust));
    }

    public void SmallGustFollow(double passes, Vector2 place)
    {
        if (!Begun) return;
        SmallGust = passes;
        SmallGustPlace = place;
    }

    public void SkipTheGust()
    {
        GustDue = false;
        GustStrikes = SmallGust = double.NaN;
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
        float facing = siteTurn.eulerAngles.y;
        var saved = SavedStart.Now;
        bool opensElsewhere = StartPlace.Eye != null && saved == null;
        FrameShare.Now.InTheDark = !opensElsewhere;
        while (LandCrew.Mine == null) yield return null;
        do
        {
            Wakes(facing, saved);
            yield return null;
        }
        while (saved != null ? HeldAt(saved) : Held(opensElsewhere));
        Wakes(facing, saved);
        using (Cost.Of("Castaway.BuildParts")) BuildParts();
        Waiting = false;
        FrameShare.Now.InTheDark = false;
        CoresLeft.PlayBegins();
        if (GameClock.FramesFixed) Hold.CoversNothing();
        else yield return Uncovered();
        var under = saved?.Flat ?? new Vector2(Camp.x, Camp.z);
        for (float waited = 0f; waited < OutOfSightWaits && Islands.Instance != null && !Islands.Instance.SeenFrom(under, out _, onLand); waited += GameClock.FrameTookSeconds) yield return null;
        LowWork.InTheDark = false;
    }

    IEnumerator Uncovered()
    {
        float from = GameClock.RealSeconds;
        int pictures = 0;
        do
        {
            yield return null;
            pictures++;
        }
        while (!Hold.Uncovers(GameClock.FrameTookSeconds));
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "START uncovered {0:0.00} s and {1} pictures after one was let go", GameClock.RealSeconds - from, pictures));
    }

    public const float OutOfSightWaits = 60f;

    float begunFrom = float.NaN, solidFrom = float.NaN;

    static double BeforeTheEngine()
    {
        try { return System.Math.Max(0.0, (GameClock.WallNow - System.Diagnostics.Process.GetCurrentProcess().StartTime).TotalSeconds - GameClock.RealSeconds); }
        catch (System.Exception) { return 0.0; }
    }

    bool Held(bool opensElsewhere)
    {
        var islands = Islands.Instance;
        var under = new Vector2(Camp.x, Camp.z);
        if (islands != null)
        {
            var (done, all) = islands.Work;
            Hold.Worked(done, all);
        }
        bool ground = islands != null && islands.SolidAt(under) && Physics.Raycast(Camp + Vector3.up * 5f, Vector3.down, 12f);
        bool standsIn = false, seen = ground && islands.SeenFrom(under, out standsIn);
        bool holds = Hold.Step(GameClock.FramesFixed ? GameClock.Step : GameClock.FrameTookSeconds, ground || opensElsewhere, opensElsewhere ? ground && islands.Standing : seen, standsIn && !opensElsewhere, islands != null && islands.CannotBeMadeAt(under));
        if (ground && float.IsNaN(solidFrom)) solidFrom = GameClock.RealSeconds;
        if (!holds && ground) Debug.Log(StartHold.FromTheClick(BeforeTheEngine(), begunFrom, solidFrom, GameClock.RealSeconds));
        if (!holds) Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "START held for {0:0.0} s while the islands were made{1}{2}", Hold.Seconds, seen ? "" : opensElsewhere ? ", the game opening elsewhere" : ", home coming up behind its far shape", Hold.WaitedForForms > 0f ? string.Format(System.Globalization.CultureInfo.InvariantCulture, "; the last {0:0.00} s for the shaders' forms alone{1}", Hold.WaitedForForms, Hold.FormsInHand ? ", not all made" : "") : ""));
        return holds;
    }

    bool onLand = true;

    bool HeldAt(OpensAtTheSave saved)
    {
        var islands = Islands.Instance;
        if (islands == null) return true;
        var xz = saved.Flat;
        float took = GameClock.FramesFixed ? GameClock.Step : GameClock.FrameTookSeconds;
        var (done, all) = islands.Work;
        Hold.Worked(done, all);
        Hold.SightFor = OpensAtTheSave.SightFor;
        var (known, under) = islands.Planned(xz);
        bool solid = islands.SolidAt(xz), laid = islands.LaidAt(xz);
        if (!known || solid && !laid) LowWork.InTheDark = false;
        float? land = under?.Height(xz);
        onLand = saved.NeedsLand(land);
        bool there = saved.There(new OpensAtTheSave.Under { known = known, land = land, solid = solid, laid = laid, cannot = islands.CannotBeMadeAt(xz) }, took, Hold.Seconds);
        bool standsIn = false, seen = there && islands.SeenFrom(xz, out standsIn, onLand);
        if (there && float.IsNaN(solidFrom)) solidFrom = GameClock.RealSeconds;
        if (Hold.Step(took, there, seen, standsIn, false)) return true;
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "START at the save: {0} there {1:0.0} s after the scene, let in {2:0.0} s after that{3}", onLand ? "the ground" : "the sea", solidFrom - begunFrom, GameClock.RealSeconds - solidFrom, seen || standsIn ? "" : ", the rest still coming up"));
        return false;
    }

    void Wakes(float facing, OpensAtTheSave saved)
    {
        if (saved != null) LandCrew.Mine.Strand(saved.at, saved.yaw);
        else if (plan.cay != null) LandCrew.Mine.WakeLying(Camp, facing);
        else LandCrew.Mine.Strand(Camp, facing);
    }

    Vector3 OnTheCay(CayPlan.Spot s, float up, out Quaternion turn)
    {
        var own = plan.cay.Dry(s, l => plan.Height(plan.centre + l));
        var at = plan.centre + plan.cay.Local(own);
        turn = Quaternion.Euler(0f, plan.cay.Bearing(s.turn), 0f);
        return new Vector3(at.x, plan.Height(at) + up, at.y);
    }

    void BuildParts()
    {
        parts = new GameObject("Wreck's parts").transform;
        parts.SetParent(transform, false);
        var way = siteTurn * Vector3.forward;
        var side = siteTurn * Vector3.right;
        var edge = Site;
        for (int i = 0; i < 80 && plan.Height(new Vector2(edge.x, edge.z)) < 0.5f; i++) edge -= way * 0.5f;
        float length = !LandFaces.Gone(raft) ? raft.design.length : 4f, thick = !LandFaces.Gone(raft) ? raft.design.beam / Logs : 0.4f;
        logThick = thick;
        logLength = length;
        mastForward = !LandFaces.Gone(raft) ? raft.design.mastForward : 0.3f;

        float[] round = { -32f, 40f, -85f, 150f };
        items = new Loose[Logs - AtStart + 1];
        for (int i = 0; i < Logs - AtStart; i++)
        {
            var at = Shore(round[i] + (Hash(i) - 0.5f) * 14f, out var along);
            at.y += thick * 0.42f;
            var lies = Quaternion.LookRotation(along, Vector3.up) * Quaternion.Euler(0f, (Hash(i + 10) - 0.5f) * 40f, 0f);
            if (plan.cay != null) at = OnTheCay(CayPlan.LogsLie[i], thick * 0.42f, out lies);
            var log = Log("Log", at, lies, thick, length, true);
            items[i] = things.Add(log, LooseKind.Log, 45f, thick * 0.5f, i);
        }
        frame = new GameObject("Raft's frame").transform;
        frame.SetParent(parts, false);
        frame.SetPositionAndRotation(Site, siteTurn);
        laid = new Transform[Logs];
        for (int i = 0; i < Logs; i++)
        {
            laid[i] = Log("Laid log", Site + side * RaftBuilding.Across(i, thick), siteTurn, thick, length);
            laid[i].SetParent(frame, true);
            laid[i].gameObject.SetActive(false);
        }
        for (int i = 0; i < 2; i++)
        {
            Log("Cross beam", Site + way * ((i == 0 ? -0.3f : 0.3f) * length) + Vector3.up * (thick * 0.55f), Quaternion.LookRotation(side, Vector3.up), 0.13f, thick * Logs + 0.35f).SetParent(frame, true);
            foreach (int outer in new[] { 0, Logs - 1 })
            {
                float x = (outer - (Logs - 1) * 0.5f) * thick, z = (i == 0 ? -0.3f : 0.3f) * length;
                PartsDrawn.Draw(frame, "Lashing", WreckParts.CrossLashing(new Vector3(x, thick * 0.55f, z), 0.13f, new Vector3(x, 0f, z), thick), BuildingKit.Of(KitLook.Rope));
            }
        }
        var post = edge + side * 2.6f;
        post.y = plan.Height(new Vector2(post.x, post.z));
        var spar = Log("Spar in the sand", post + Vector3.up * 1.6f, Quaternion.LookRotation(Vector3.up, way) * Quaternion.Euler(0f, 0f, 4f), 0.09f, 3.6f);
        var ragAt = post + Vector3.up * 3.0f - side * 0.45f;
        var ragSize = new Vector3(0.9f, 0.5f, 0.02f);
        var strip = PartsDrawn.Draw(parts, "Strip", CarriedParts.ClothStrip(ragSize), BuildingKit.Of(KitLook.Cloth));
        strip.name = "Strip of sailcloth";
        strip.SetPositionAndRotation(ragAt, Quaternion.LookRotation(way, Vector3.up));
        var mastAt = Shore(-142f, out var mastAlong) + Vector3.up * 0.13f;
        var mastTurn = Quaternion.LookRotation(mastAlong, Vector3.up);
        if (plan.cay != null) mastAt = OnTheCay(CayPlan.MastLies, 0.14f, out mastTurn);
        var mast = Mast("Mast and sail", mastAt, mastTurn);
        var solid = mast.gameObject.AddComponent<CapsuleCollider>();
        solid.direction = 2;
        solid.radius = 0.13f;
        solid.height = 4f;
        items[items.Length - 1] = things.Add(mast, LooseKind.Mast, 30f, 0.13f, items.Length - 1);
        var mouldAt = edge + side * 7.2f - way * 2.6f;
        if (plan.cay != null) mouldAt = OnTheCay(CayPlan.Mould, 0f, out _);
        mouldAt.y = plan.Height(new Vector2(mouldAt.x, mouldAt.z)) + Moulds.Height * 0.5f + 0.05f;
        Moulds.SetPlace(Moulds.ByTheWreck, mouldAt);
        things.MakeMoulds();
        things.MakeTheCampsLamp(plan);
        for (int i = 0; i < 5 && plan.cay == null; i++)
        {
            var at = edge + side * (9f + i * 0.7f + Hash(i + 20)) - way * (1.5f + Hash(i + 30) * 2.5f);
            at.y = plan.Height(new Vector2(at.x, at.z)) + 0.25f;
            var plank = new GameObject("Wreck's plank");
            plank.transform.SetParent(parts, false);
            plank.transform.SetPositionAndRotation(at, Quaternion.Euler(Hash(i + 40) * 50f - 10f, Hash(i + 50) * 360f, Hash(i + 60) * 40f - 20f));
            PartsDrawn.Draw(plank.transform, "Broken plank", WreckParts.BrokenPlank(1.2f + Hash(i + 70) * 1.4f, 0.28f, 0.05f, i), BuildingKit.Of(KitLook.WornPlank));
        }
    }

    Vector3 Shore(float degrees, out Vector3 along) => CastawayPlaces.Shore(plan, siteTurn, degrees, out along);

    Transform Log(string name, Vector3 at, Quaternion turn, float thick, float length, bool solid = false)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        go.name = name;
        if (!solid) Destroy(go.GetComponent<Collider>());
        go.transform.SetParent(parts, false);
        go.transform.SetPositionAndRotation(at, turn * Quaternion.Euler(90f, 0f, 0f));
        go.transform.localScale = new Vector3(thick, length * 0.5f, thick);
        go.GetComponent<MeshRenderer>().sharedMaterial = bark;
        var drawn = new GameObject("Drawn").transform;
        drawn.SetParent(go.transform, false);
        drawn.localRotation = Quaternion.Euler(-90f, 0f, 0f);
        drawn.localScale = new Vector3(1f / thick, 1f / thick, 2f / length);
        PartsDrawn.Draw(drawn, "Hewn log", WreckParts.Log(thick, length), BuildingKit.Of(KitLook.Log));
        DestroyImmediate(go.GetComponent<MeshRenderer>());
        DestroyImmediate(go.GetComponent<MeshFilter>());
        return go.transform;
    }

    Transform Mast(string name, Vector3 at, Quaternion turn)
    {
        var mast = new GameObject(name).transform;
        mast.SetParent(parts, false);
        mast.SetPositionAndRotation(at, turn);
        PartsDrawn.Draw(mast, "Spar and rolled sail", WreckParts.RolledSail(0.11f, 0.26f, 2.2f, 0.5f), BuildingKit.Of(KitLook.Log));
        return mast;
    }

    float Hash(int i) => Seeded.Sine(seed * 977 + i);

    Vector3 Beside() => raft.transform.TransformPoint(new Vector3(0.75f, 0f, 0.7f));

    public void Follow(int logs, bool mast, int jumps)
    {
        if (!Begun) return;
        if (logs < LogsPlaced || MastPlaced && !mast)
        {
            if (Done) Unbuild(LandCrew.Mine);
            raftBuilt.Set(logs, mast);
        }
        raftBuilt.Set(Mathf.Max(LogsPlaced, logs), MastPlaced || mast);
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
        raftBuilt.Set(Mathf.Clamp(saved.logs, AtStart, Logs), saved.mast);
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
        SmallGust = double.NaN;
        gustSaid = gustTook = saved.gustHad && GameClock.World >= GustStrikes;
        Storm(saved.storm);
    }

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

    public bool CanSkip => Begun && !Waiting && parts != null && !LandFaces.Gone(raft) && SharedRoles.MaySkipAhead(Keeper) && LandCrew.Mine != null;

    bool Skips()
    {
        if (!CanSkip) return false;
        if (SharedRoles.TakesTheRaftBackFirst(Keeper, !raft.remote)) Peers.Net.TakeBoatBack(raft.transform);
        return !raft.remote;
    }

    public int Jumps { get; private set; }
    public bool Storming { get; private set; }

    public static double BreezeLoaded(SaveGame.Beginning saved) => saved != null && saved.breeze ? double.PositiveInfinity : double.NegativeInfinity;

    public void SkipToRaft()
    {
        if (!Skips()) return;
        FinishRaft();
        var s = LandCrew.Mine;
        if (s.Deck != raft) s.BoardAt(raft.Deck, raft.transform.position);
    }

    void FinishRaft()
    {
        var s = LandCrew.Mine;
        if (!Done)
        {
            raftBuilt.Set(Logs, true);
            Finish(s);
            var sea = theSea;
            var at = raft.Floating(sea, raft.transform.position);
            raft.transform.SetPositionAndRotation(at, raft.Level(sea, at, raft.transform.rotation));
            raft.LayOnSeaAgain();
        }
    }

    public void SkipToVillage()
    {
        if (!Skips()) return;
        SkipToRaft();
        InTheWeatherAsItIs();
        var home = IslandPlan.Home(seed);
        var way = new Vector3(home.villageWay.x, 0f, home.villageWay.y);
        PutOnSea(new Vector3(home.dockFrom.x, 0.2f, home.dockFrom.y) + way * (home.dockLength + 12f), Quaternion.LookRotation(-way, Vector3.up));
    }

    public void SkipToForest()
    {
        if (!Skips()) return;
        SkipToRaft();
        InTheWeatherAsItIs();
        var t = IslandPlan.Forest(seed).tall;
        var at = CastawayPlaces.ForestLanding(seed);
        var to = new Vector3(t.landing.x - at.x, 0f, t.landing.y - at.z);
        PutAboard(TheCrossingsBoat(raft), at, Heading(to));
    }

    public void SkipToValley()
    {
        if (!CastawayPlaces.ValleyHere(seed) || !Skips()) return;
        SkipToRaft();
        InTheWeatherAsItIs();
        var at = CastawayPlaces.ValleyLanding(seed);
        var to = CastawayPlaces.ValleyShore(seed) - at;
        to.y = 0f;
        PutAboard(TheCrossingsBoat(raft), at, Quaternion.LookRotation(to.normalized, Vector3.up));
        FairWind(new Vector2(to.x, to.z));
    }

    public void SkipToCrossing()
    {
        if (!Skips()) return;
        SkipToRaft();
        InTheWeatherAsItIs();
        var from = CastawayPlaces.CrossingFrom(seed);
        var to = CastawayPlaces.ForestLanding(seed);
        var way = to - from;
        way.y = 0f;
        PutAboard(TheCrossingsBoat(raft), Vector3.Lerp(from, to, 0.5f), Quaternion.LookRotation(way.normalized, Vector3.up));
    }

    public void SkipToStorm()
    {
        if (!Skips()) return;
        SkipToRaft();
        BreezeUntil = double.NegativeInfinity;
        SkipTheGust();
        Storm(true);
        var sea = theSea;
        var from = sea.Here ? -new Vector3(sea.Weather.windToward.x, 0f, sea.Weather.windToward.y) : Vector3.forward;
        PutOnSea(CastawayPlaces.StormAt, Heading(from));
    }

    public void SkipToSea()
    {
        if (!Skips()) return;
        SkipToRaft();
        InTheWeatherAsItIs();
        var with = WindToward(CastawayPlaces.StormAt);
        PutOnSea(CastawayPlaces.StormAt, Heading(with));
    }

    public void SkipToOpenSea()
    {
        if (!Skips()) return;
        SkipToRaft();
        InTheWeatherAsItIs();
        var at = CastawayPlaces.OpenSeaAt(seed, Pace.Settings);
        var to = new Vector3(at.x, CastawayPlaces.StormAt.y, at.y);
        var with = WindToward(to);
        PutOnSea(to, Heading(with));
    }

    public void SkipTo(Vector3 at, Quaternion turned, bool sailSet)
    {
        if (!Skips()) return;
        SkipToRaft();
        ClearTheSky();
        PutAboard(raft, at, turned);
        if (sailSet) raft.SetSails(1f);
    }

    public bool ReadyToJump()
    {
        if (!Skips()) return false;
        FinishRaft();
        ClearTheSky();
        return true;
    }

    void ClearTheSky()
    {
        InTheWeatherAsItIs();
        FairToward = Vector2.zero;
    }

    void InTheWeatherAsItIs()
    {
        Storm(false);
        BreezeUntil = double.NegativeInfinity;
        SkipTheGust();
    }

    static Quaternion Heading(Vector3 way) => Quaternion.LookRotation(way.sqrMagnitude > 0.01f ? way.normalized : Vector3.forward, Vector3.up);

    public Vector3 WindToward(Vector3 at)
    {
        var sky = theSky;
        var sea = theSea;
        var felt = sea.Here ? new Vector3(sea.Weather.windToward.x, 0f, sea.Weather.windToward.y) : Vector3.forward;
        if (!sky.Here || !sky.DrivesSea) return felt;
        var m = WeatherAhead.At(seed, new Vector2(at.x, at.z), GameClock.World, Pace.Settings, sky.HourShift, Warmth.Latitude(at.z), new WeatherCells.Systems());
        return m.wind.sqrMagnitude > 0.01f ? new Vector3(m.wind.x, 0f, m.wind.y).normalized : felt;
    }

    int glassLight = -1, glassJump = -1;
    public int GlassNext => glassJump == Jumps ? (glassLight + 1) % CastawayPlaces.GlassHours.Length : 0;

    public Vector2 GlassAt { get; private set; }

    public void SkipToGlass()
    {
        if (!Skips()) return;
        int light = GlassNext;
        bool found = CastawayPlaces.GlassPlace(seed, GameClock.World, Pace.Settings, out var at);
        GlassAt = at;
        SkipToRaft();
        InTheWeatherAsItIs();
        var sky = theSky;
        if (sky.Here) sky.ShiftHour(Mathf.Repeat(CastawayPlaces.GlassHours[light] - sky.HourAt(GameClock.World, GlassAt), 24f));
        bool calm = found && WeatherAhead.CalmIn(seed, at, -CastawayPlaces.GlassInto);
        CalmWater.Again();
        var sea = theSea;
        var with = sea.Here ? new Vector3(sea.Weather.windToward.x, 0f, sea.Weather.windToward.y) : Vector3.forward;
        PutOnSea(new Vector3(at.x, CastawayPlaces.StormAt.y, at.y), Heading(with));
        glassLight = light;
        glassJump = Jumps;
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "GLASS the glass sea by {0} at ({1:0}, {2:0}): {3}", CastawayPlaces.GlassNames[light], at.x, at.y,
            calm ? "the calm " + CastawayPlaces.GlassInto.ToString("0", System.Globalization.CultureInfo.InvariantCulture) + " s in" : "no calm found"));
    }

    public Vector3 FlaxStandAt { get; private set; }

    public void SkipToFlax()
    {
        if (!Skips()) return;
        var isle = Flax.FirstIsland(seed);
        if (!Flax.Landing(isle, out var stand, out var water)) return;
        SkipToRaft();
        InTheWeatherAsItIs();
        FlaxStandAt = stand;
        var toShore = new Vector3(stand.x - water.x, 0f, stand.z - water.z);
        PutOnSea(water, Heading(toShore));
    }

    public void Storm(bool on)
    {
        if (on == Storming) return;
        Storming = on;
        Debug.Log(on ? "NET STORM the storm is overhead" : "NET STORM the storm is let go");
        var sky = theSky.InScene;
        var sea = theSea;
        if (sky != null)
        {
            sky.force = on ? CastawayPlaces.StormSky : (WeatherCells.Local?)null;
            sky.driveSea = !on;
        }
        if (sea.InScene != null) sea.InScene.SeaBelowByHand = on ? ForcedStorm.SeaBelow : 0f;
        if (on && sea.Here && Shared.Keeper) sea.InScene.weather = ForcedStorm.Over(sea.Weather);
    }

    void Put(Vector3 at, Quaternion turned) => Put(raft, at, turned);

    void Put(ILandBoat b, Vector3 at, Quaternion turned)
    {
        b.TakeInAnchors();
        b.ShowTie(null, 0f);
        b.Body.position = at;
        b.Body.rotation = turned;
        b.transform.SetPositionAndRotation(at, turned);
        b.Jump(at, turned);
        if (!b.Body.isKinematic) b.Body.linearVelocity = b.Body.angularVelocity = Vector3.zero;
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
            if (building && raftBuilt.Whole)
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
        else if ((raft.transform.position - s.transform.position).magnitude > 40f && !s.Aboard)
            s.BoardAt(raft.Deck, Beside());
    }
}
