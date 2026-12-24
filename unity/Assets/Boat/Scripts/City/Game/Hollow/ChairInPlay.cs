using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using UnityEngine;

// The chair in the hollow's Light in the played world (-the-chair beside -hollow; off, and then nothing here is made, loaded or sent): once a day an old one sits by the quay in the dark, and whoever gives them an arm may carry their chair to where the sun comes through the roof, and on. The hall's noon is drawn out (ChairHour), the rules decide on the host's machine (ChairKeeping), a friend's hands ask and are told; every machine steps the same rules between two tellings and shows what comes of them (ChairFolk): the chair, the old one, the people who go with the Light, the hands on the rails. Nothing is written on the screen but what the old one says.
public sealed class ChairInPlay : MonoBehaviour
{
    public const string Flag = "-the-chair", Folder = "HollowFolk/", Said = "Go on. I have had eleven thousand.";
    public const float TellsNear = 0.5f, TellsFar = 3f, WholeTo = 16f, SaysWithin = 6f, SaysAfter = 0.6f, SaysFor = 4.4f, GlowReach = 7f, Mouth = 1.45f;
    public const int Rows = 154, GlowIs = -373;

    public static readonly Vector3 Begins = new(-39.5f, HollowPlan.Quay, 30.6f);
    public const float BeginsYaw = 111f;

    public static bool On => HollowInWorld.On && CommandLine.Has(Flag);

    public static ChairInPlay Instance { get; private set; }

    sealed class Made
    {
        public PeopleRows rows;
        public PersonActing acting;
        public ChairFolk folk;
        public readonly Dictionary<string, CrowdPacked> packed = new();
        public readonly Dictionary<string, CrowdBake> bakes = new();
        public readonly Dictionary<string, PersonShape> near = new();
        public List<KitMesh.Skin> chair, line, seat;
    }

    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    readonly List<ChairOne> crew = new();
    readonly List<TownWalk.Rest> rests = new();
    readonly List<Vector3> solid = new();
    readonly List<FaceNear> faces = new();
    readonly OneSpeaks speaks = new();
    readonly ChairHands hands = new();
    readonly Dictionary<int, VillagerShown> whole = new();
    ChairKeeping keeping;
    Task<Made> making;
    Made made;
    VillageCrowd drawn;
    Material look, letters;
    Shader crowdLook;
    Transform chair;
    BoxCollider chairSolid;
    string arrived;
    float nextTell, spokeFor = -1f, told = -1f;
    bool pointed, changed;
    Vector3 lastFeet;
    int day = int.MinValue;

    static Vector3 Middle => HollowLaying.Middle;

    static Vector2 Place => World.Of(new Vector2(Middle.x, Middle.z));

    public ChairKeeping Keeping => keeping;

    float SkyHour => theSky.Here ? theSky.HourAt(GameClock.World, Place) : 6f;

    public float Seconds => ChairHour.Seconds(SkyHour, Pace.HourSeconds);

    public float Hour => ChairHour.Hour(SkyHour, Pace.HourSeconds);

    public static ChairInPlay Begin(Transform town)
    {
        var go = new GameObject("The chair in the Light");
        go.transform.SetParent(town, false);
        return go.AddComponent<ChairInPlay>();
    }

    void Awake()
    {
        Instance = this;
        keeping = new ChairKeeping(Today) { ground = Ground };
        Shared.ChairAsked = Asked;
        Shared.ChairTold = text => arrived = text;
        CarriedElse.Now.Holds = Grip;
        TownWalk.Rests = Seats;
        MenuRows.Place(Rows, true, add =>
        {
            if (Instance == null || LandCrew.Mine is not { } me) return;
            add("The chair: to the old one by the quay", () => me.Strand(Middle + Begins + Vector3.up * 0.1f, BeginsYaw));
            if (Shared.Keeper && theSky.Here) add("The chair: a minute before the Light", () => theSky.ShiftHour(ToTheLight()));
        });
    }

    void OnDestroy()
    {
        if (Instance != this) return;
        Instance = null;
        Shared.ChairAsked = null;
        Shared.ChairTold = null;
        CarriedElse.Forget();
        if (TownWalk.Rests == Seats) TownWalk.Rests = null;
        SolidFolk.Stand(this, null);
        drawn?.Dispose();
        speaks.Dispose();
        foreach (var b in whole.Values) b.Dispose();
        if (look != null) Destroy(look);
    }

    static int Today => (int)TalkSettings.Default.Day(GameClock.World);

    float ToTheLight()
    {
        float to = 12f + (HollowChair.Before - 60f - ChairHour.Noon) / Pace.HourSeconds, by = to - SkyHour;
        return by < 0f ? by + 24f : by;
    }

    static float? Ground(Vector3 at) => Physics.Raycast(Middle + at + Vector3.up * 0.7f, Vector3.down, out var hit, 4f, ~0, QueryTriggerInteraction.Ignore) ? hit.point.y - Middle.y : null;

    void Start()
    {
        var bodies = FindObjectsByType<VillagePeople>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        string rows = Text("people"), frames = Text("bodies");
        if (bodies.Length == 0 || rows == null || frames == null)
        {
            Debug.LogError($"CHAIR nobody can be drawn: {bodies.Length} peoples in the scene, Resources/{Folder}");
            enabled = false;
            return;
        }
        (crowdLook, letters) = (bodies[0].crowdLook, bodies[0].talkLetters);
        var moves = System.Array.ConvertAll(bodies[0].moves, a => (a.name, a.bytes));
        var shapes = System.Array.ConvertAll(Resources.LoadAll<TextAsset>(Folder), a => (a.name, a.bytes));
        making = LowWork.Run(() => Make(rows, frames, moves, shapes));
    }

    static string Text(string name) => Resources.Load<TextAsset>(Folder + name) is { } t ? t.text : null;

    static Made Make(string rows, string frames, (string name, byte[] data)[] moves, (string name, byte[] data)[] shapes)
    {
        const string near = "near-";
        var all = new PersonMoves();
        foreach (var (name, data) in moves) all.Add(name, data);
        var m = new Made { rows = new PeopleRows(rows, ""), acting = new PersonActing(all) };
        m.folk = new ChairFolk(m.rows, PersonFrame.Read(frames), m.acting);
        var wear = m.folk.people.ConvertAll(p => p.row);
        var acts = new List<PersonAct>(ChairFolk.Every());
        foreach (var (name, data) in shapes)
        {
            if (name is "people" or "bodies") continue;
            if (name.StartsWith(near))
            {
                string model = name.Substring(near.Length);
                VillagerMeshes.Pack(m.near[model] = new PersonShape(model, data), m.folk.people.Find(p => p.row.model == model).frame);
                continue;
            }
            if (!wear.Exists(r => r.model == name)) continue;
            m.packed[name] = new CrowdPacked(new PersonShape(name, data), m.rows, wear);
            m.bakes[name] = new CrowdBake(m.folk.people.Find(p => p.row.model == name).frame, m.acting, acts);
        }
        var floor = new HollowSolid();
        (m.chair, m.line, m.seat) = (ChairShapes.Chair(), ChairShapes.Line((x, z) => floor.Ground(x, z, HollowPlan.MarketHigh + 1f)), ChairShapes.LastSeat());
        return m;
    }

    Transform Laid(string name, List<KitMesh.Skin> skins, bool firm)
    {
        var at = new GameObject(name).transform;
        at.SetParent(transform, false);
        KitDrawn.Skins(at, name, skins, firm);
        return at;
    }

    void Raise()
    {
        made = making.Result;
        look = PeopleLooks.Unpainted(KitDrawn.Paint(KitLook.Cloth));
        drawn = new VillageCrowd(crowdLook, look, made.packed, made.bakes, made.folk.people);
        chair = Laid("The old one's chair", made.chair, false);
        chairSolid = chair.gameObject.AddComponent<BoxCollider>();
        (chairSolid.center, chairSolid.size) = (new Vector3(0f, 0.45f, -0.03f), new Vector3(0.5f, 0.9f, 0.5f));
        Laid("The line of the day", made.line, false);
        var seat = Laid("The last seat", made.seat, true);
        (seat.localPosition, seat.localRotation) = (ChairShapes.SeatStands.at, Quaternion.Euler(0f, ChairShapes.SeatStands.turn, 0f));
    }

    ChairOne? Mine()
    {
        var s = LandCrew.Mine;
        if (s == null || s.Aboard || s.Swimming || s.Diving || s.Hanging) return null;
        var at = s.transform.position - Middle;
        return Here(at) ? new ChairOne { who = Shared.Me, at = at, yaw = s.Yaw * Mathf.Deg2Rad, sits = keeping.InTheSeat(at) } : null;
    }

    static bool Here(Vector3 at) => new Vector2(at.x, at.z).magnitude < HollowLaying.Reach;

    void Crew()
    {
        crew.Clear();
        if (Mine() is { } me) crew.Add(me);
        foreach (var c in Crews.Shared)
        {
            if (!Crews.Alive(c) || !c.IsSpawned || c.IsOwner || c.InWater || c.Deck != null) continue;
            var at = c.Feet - Middle;
            if (Here(at)) crew.Add(new ChairOne { who = c.Who, at = at, yaw = c.LookYaw * Mathf.Deg2Rad, sits = keeping.InTheSeat(at) });
        }
    }

    void Asked(int who, bool closes, Vector3 at, float yaw)
    {
        if (closes) keeping.Closes(new ChairOne { who = who, at = at, yaw = yaw });
        else keeping.Opens(who);
        changed = true;
    }

    void Hand(bool closes, ChairOne me)
    {
        if (Shared.Keeper) Asked(me.who, closes, me.at, me.yaw);
        else Shared.Send.ChairHand(closes, me.at, me.yaw);
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "CHAIR a hand {0} at {1:0.0} {2:0.0}: {3}", closes ? "closes" : "opens", me.at.x, me.at.z, keeping.Text()));
    }

    void Hands()
    {
        var s = LandCrew.Mine;
        if (s == null) return;
        if (pointed) s.LooseAt = null;
        var mine = Mine();
        var me = mine ?? new ChairOne { who = Shared.Me, at = s.transform.position - Middle, yaw = s.Yaw * Mathf.Deg2Rad };
        var reach = mine != null && !hands.On && s.HandsEmpty && s.LooseAt == null ? keeping.Reaches(me) : null;
        pointed = reach != null;
        if (reach is { } on) s.LooseAt = Middle + on;
        var (closes, opens) = hands.Step(s.HandHeld, mine != null, pointed);
        if (closes || opens) Hand(closes, me);
        var going = s.transform.position - lastFeet;
        lastFeet = s.transform.position;
        bool both = keeping.Has(Shared.Me);
        CarriedElse.Now.Carries(both, both ? keeping.Pace(Shared.Me, going) : 0f);
    }

    CarriedElse.Grip? Grip(int who, int hand) => made != null && made.folk.chair.Grip(keeping, who < 0 ? Shared.Me : who, hand) is { } g ? new CarriedElse.Grip(Middle + g.on, g.along, g.round) : null;

    IReadOnlyList<TownWalk.Rest> Seats(Vector3 near)
    {
        rests.Clear();
        var c = keeping.chair;
        if (c.old == ChairOld.Shows && !c.over && keeping.sitter == ChairKeeping.Nobody && Ground(new Vector3(c.x, HollowChair.Floor + 0.3f, c.z)) is { } y) rests.Add(new TownWalk.Rest(Middle + new Vector3(c.x, y + ChairShapes.SeatHigh, c.z), c.yaw * Mathf.Rad2Deg, false, 1));
        return rests;
    }

    void Update()
    {
        using var cost = Cost.Of("ChairInPlay.Update");
        if (made == null && making is { IsCompleted: true })
        {
            if (making.IsFaulted)
            {
                Debug.LogException(making.Exception);
                enabled = false;
                return;
            }
            Raise();
        }
        if (made == null || HollowInWorld.Instance is not { Laid: true }) return;
        float seconds = Seconds, dt = GameClock.Step;
        Crew();
        if (arrived != null && Shared.Crew && !keeping.Read(arrived)) Debug.LogError("CHAIR what the host told would not read: " + arrived);
        arrived = null;
        Hands();
        int letDown = keeping.letDown;
        keeping.Step(dt, Shared.Crew ? keeping.day : Today, seconds, crew);
        if (keeping.letDown != letDown) Sounds.Once("Peg: knock", Middle + new Vector3(keeping.chair.x, HollowChair.Floor, keeping.chair.z), 0.55f, 0.62f, 2f, 24f);
        if (keeping.day != day) Debug.Log($"CHAIR day {day = keeping.day}: the old one sits by the quay");
        Tell(seconds);
        Show(dt, seconds);
        Light(seconds);
    }

    void Tell(float seconds)
    {
        if (!Shared.Together || !Shared.Keeper) return;
        bool near = ChairHour.Within(seconds) || !keeping.Home;
        if (!changed && !GameClock.Reached(nextTell)) return;
        changed = false;
        nextTell = GameClock.Next(near ? TellsNear : TellsFar);
        Shared.Send.ChairText(keeping.Text());
    }

    void Show(float dt, float seconds)
    {
        var cam = Camera.main;
        if (cam == null) return;
        var folk = made.folk;
        folk.Step(dt, seconds, keeping, crew);
        chair.SetPositionAndRotation(Middle + folk.chair.at, folk.chair.Turned);
        chairSolid.enabled = !keeping.chair.carried && !keeping.Borne && keeping.chair.old != ChairOld.Shows;
        if (drawn.Waits) drawn.Step();
        else if (VillagerMeshes.Waits) VillagerMeshes.Step();
        drawn.Begin();
        solid.Clear();
        faces.Clear();
        var eye = cam.transform.position;
        for (int i = 0; i < folk.now.Length; i++)
        {
            var n = folk.now[i];
            if (!n.seen) continue;
            n.at += Middle;
            if (n.looks is { } looks) n.looks = looks + Middle;
            float far = (n.at - eye).magnitude;
            if (Whole(i, n, far, dt, eye)) drawn.Shadow(i, n, false);
            else drawn.Person(i, n, false);
            if (far > SolidFolk.Near || i == ChairFolk.Old && (keeping.Borne || keeping.Held(out var one) && one.who == Shared.Me)) continue;
            solid.Add(n.at);
            faces.Add(new FaceNear { at = n.at + Vector3.up * folk.people[i].frame.EyeHeight, turn = n.turn, size = 1f, who = i });
        }
        drawn.Draw(gameObject.layer);
        SolidFolk.Stand(this, solid, faces);
        Says(dt);
    }

    bool Whole(int i, LiveNow n, float far, float dt, Vector3 eye)
    {
        string model = made.folk.people[i].row.model;
        bool wanted = i <= ChairFolk.Child && far < WholeTo && made.near.ContainsKey(model) && VillagerMeshes.Wanted(model, false);
        if (!whole.TryGetValue(i, out var body))
        {
            if (!wanted) return false;
            whole[i] = body = new VillagerShown(transform, made.folk.people[i], made.near[model], made.rows, made.acting, look, ChairFolk.Seed + i, true);
        }
        body.Show(wanted);
        if (!wanted) return false;
        if (i == ChairFolk.Old) body.Lies(made.folk.old.live, Middle, eye, false);
        else body.Step(n, GameClock.Time, dt, eye, false);
        return true;
    }

    void Says(float dt)
    {
        var c = keeping.chair;
        var old = made.folk.now[ChairFolk.Old];
        if (c.old != ChairOld.Shows || c.over) (spokeFor, made.folk.old.speaks) = (-1f, false);
        else if (spokeFor < 0f && LandCrew.Mine is { } me && (me.transform.position - Middle - old.at).magnitude < SaysWithin) spokeFor = 0f;
        else if (spokeFor >= 0f)
        {
            made.folk.old.speaks = spokeFor > SaysAfter && spokeFor < SaysAfter + SaysFor;
            float was = spokeFor;
            spokeFor += dt;
            if (was < SaysAfter && spokeFor >= SaysAfter && told != keeping.day)
            {
                told = keeping.day;
                var who = new Person { town = new TalkTown { seed = ChairFolk.Seed, centre = Place, name = "", voice = "hollow", kind = SettlementKind.City }, index = 0, name = "the old one", trade = "", age = AgeBand.Old };
                speaks.Says(new TalkLine { kind = TalkKind.Reason, who = who, words = Said, moment = TalkSettings.Default.Moment(GameClock.World) }, made.folk.people[ChairFolk.Old].row, GameClock.Time, _ => Middle + made.folk.now[ChairFolk.Old].at + Vector3.up * Mouth);
            }
        }
        speaks.Written(GameClock.Time, letters);
    }

    void Light(float seconds)
    {
        if (!ChairHour.Closing(seconds)) return;
        float minutes = HollowChair.Minutes(seconds), shut = HollowChair.Closed(minutes), up = HollowChair.Climbed(minutes), s = Mathf.Sin(HollowChair.SeatFaces), c = Mathf.Cos(HollowChair.SeatFaces);
        var at = ChairShapes.SeatStands.at + new Vector3(s * 0.7f, Mathf.Clamp(up * 0.5f + 2.4f, 0.6f, 4.6f), c * 0.7f);
        float much = shut * Mathf.Clamp01((HollowChair.WallHigh + 0.4f - up) / 3f);
        if (much > 0.01f) DarkPlaces.InHand(GlowIs, Middle + at, GlowReach, new Vector3(1f, 0.9f, 0.74f) * (1.6f * much));
    }
}
