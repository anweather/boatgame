using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// Hold the rope in the played world (-hold-the-rope with -town peak-hanging; off, and then nothing here is made, loaded or sent): at the head of the plank street, by day, a woman of the Tied ties a rope round herself and holds its end out to whoever comes; what comes of it the rule says (RopeKeeping over RopeRound). The rule decides on the host's machine; a friend's hands are told to it and it tells everybody; each machine steps its own feet and a fall under way between two tellings, and shows what comes of it: her and three children (RopeFolk), the ropes as a boat's sheets are drawn, a line renderer each in the kit's rope (RopeLines), the loose gutter, the nets and the kite (RopeShapes), and in one's own arms, eyes and ears what the rope does (RopeFelt). Nothing is written on the screen but what she says.
public sealed class RopeInPlay : MonoBehaviour
{
    public const string Flag = "-hold-the-rope", Folder = "PeakFolk/";
    public const int Rows = 155;
    public const float TellsOut = 0.1f, TellsNear = 0.4f, TellsFar = 3f, NearTo = 60f, Mouth = 1.35f, HoldsUpFrom = 2.4f, HoldsUpTo = 1.6f, SeesNets = 160f;

    public static readonly Vector3 Stand = new(118.9f, 12.1f, 93.4f);
    public const float StandYaw = 200f;

    public static bool On => TownInWorld.Asked == PeakHanging.Key && CommandLine.Has(Flag);

    public static RopeInPlay Instance { get; private set; }

    public static TownStart Begins(TownStart usual) => On ? new TownStart { stand = Stand, yaw = StandYaw, berth = usual.berth, berthYaw = usual.berthYaw, post = usual.post, eyes = usual.eyes } : usual;

    sealed class Rope
    {
        public RopeFolk folk;
        public List<KitMesh.Skin> gutter, kite;
        public KitMesh.Skin nets;
    }

    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    readonly RopeLines lines = new();
    readonly RopeFelt felt = new();
    readonly List<RopeOne> crew = new();
    readonly List<Vector3> net = new();
    readonly List<LineRenderer> drawn = new();
    readonly OneSpeaks speaks = new();
    RopeKeeping keeping;
    DeedFolk<Rope> people;
    Rope made;
    Transform gutter, kite;
    MeshRenderer nets;
    Mesh netMesh;
    LineRenderer kiteLine;
    float[] arrived;
    RopeHands sent;
    float nextTell, clock, thread;
    Vector3 tiedFrom;
    RopeStage said = (RopeStage)(-1);
    bool pointed, tells, wasOut, palm;
    int tubs;

    static Vector3 Corner => TownInWorld.Instance.Corner;

    public RopeKeeping Keeping => keeping;

    static int Today => (int)TalkSettings.Default.Day(GameClock.World);

    float Hour => theSky.Here ? theSky.Hour : 12f;

    public static RopeInPlay Begin(Transform town)
    {
        var go = new GameObject("Hold the rope");
        go.transform.SetParent(town, false);
        return go.AddComponent<RopeInPlay>();
    }

    void Awake()
    {
        Instance = this;
        keeping = new RopeKeeping(Today);
        Shared.RopeAsked = (who, hands) => keeping.Hand(who, (RopeHands)hands);
        Shared.RopeTold = told => arrived = told;
        var carried = CarriedElse.Now;
        (carried.Holds, carried.Steps, carried.Wears) = (Grip, Steps, Wears);
        MenuRows.Place(Rows, true, add =>
        {
            if (Instance == null || LandCrew.Mine is not { } me) return;
            add("The rope: to the one who ties herself on", () => me.Strand(Corner + Stand, StandYaw));
            if (Shared.Keeper && theSky.Here) add("The rope: on to the next noon", () => theSky.ShiftHour(Mathf.Repeat(12f - Hour, 24f) + 24f));
        });
    }

    void OnDestroy()
    {
        if (Instance != this) return;
        Instance = null;
        Shared.RopeAsked = null;
        Shared.RopeTold = null;
        if (palm && LandCrew.Mine is { } me) me.PurseHand = -1;
        CarriedElse.Forget();
        people?.Dispose();
        speaks.Dispose();
        if (netMesh != null) Destroy(netMesh);
    }

    void Start()
    {
        people = DeedFolk<Rope>.Begin(transform, Folder, RopeFolk.Seed, this, Cast);
        if (people == null) enabled = false;
    }

    static (Rope, List<LivePerson>, IEnumerable<PersonAct>) Cast(PeopleRows rows, IReadOnlyDictionary<string, PersonFrame> frames, PersonActing acting)
    {
        var rope = new Rope { folk = new RopeFolk(rows, frames, acting), gutter = RopeShapes.Gutter(), kite = RopeShapes.Kite(RopeShapes.TheKite.size), nets = RopeShapes.NetsAtRest() };
        return (rope, rope.folk.people, RopeFolk.Every());
    }

    Transform Laid(string name, List<KitMesh.Skin> skins)
    {
        var at = KitDrawn.Root(transform, name);
        KitDrawn.Skins(at, name, skins, false);
        return at;
    }

    void Raise()
    {
        made = people.made.deed;
        gutter = Laid("The loose gutter", made.gutter);
        gutter.localPosition = PeakHanging.RopeSwings;
        kite = Laid("The blue kite", made.kite);
        kite.localRotation = Quaternion.LookRotation(RopeShapes.TheKite.toward.normalized, Vector3.up);
        nets = KitDrawn.Skin(transform, "The nets", made.nets, false);
        netMesh = nets.GetComponent<MeshFilter>().sharedMesh;
        netMesh.MarkDynamic();
        netMesh.bounds = new Bounds(netMesh.bounds.center, netMesh.bounds.size + Vector3.one * 6f);
        kiteLine = Line("The kite's string");
        kiteLine.widthMultiplier = 0.03f;
        kiteLine.sharedMaterial = KitDrawn.Material(CityLooks.Rope);
        kiteLine.positionCount = 2;
        Debug.Log($"ROPE stands: day {keeping.day}, {Hour:0.0} o'clock");
    }

    LineRenderer Line(string name)
    {
        var line = new GameObject(name).AddComponent<LineRenderer>();
        line.transform.SetParent(transform, false);
        line.useWorldSpace = false;
        line.generateLightingData = true;
        line.numCapVertices = 2;
        line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
        return line;
    }

    RopeOne? Mine()
    {
        var s = LandCrew.Mine;
        return s == null || s.Aboard || s.Swimming || s.Diving || s.Hanging ? null : RopeGround.One(Shared.Me, s.transform.position - Corner, s.Yaw * Mathf.Deg2Rad);
    }

    static bool Level(in RopeOne o) => o.high > -7f && o.high < 3f;

    void Crew()
    {
        crew.Clear();
        if (Mine() is { } me && Level(me)) crew.Add(me);
        foreach (var c in Crews.Shared)
        {
            if (!Crews.Alive(c) || !c.IsSpawned || c.IsOwner || c.InWater || c.Deck != null) continue;
            var o = RopeGround.One(c.Who, c.Feet - Corner, c.LookYaw * Mathf.Deg2Rad);
            if (Level(o)) crew.Add(o);
        }
    }

    void Hands()
    {
        var s = LandCrew.Mine;
        if (s == null) return;
        if (pointed) s.LooseAt = null;
        int me = Shared.Me;
        bool tied = keeping.Tied(me), mayTake = s.HandsEmpty || tied;
        var mine = Mine();
        var reach = !tied && mine is { } here && s.HandsEmpty && s.LooseAt == null ? keeping.Reaches(here) : null;
        pointed = reach != null;
        if (reach is { } on) s.LooseAt = Corner + RopeGround.Town(on.x, on.y, on.z);
        var hands = RopeHands.None;
        if (mine != null && mayTake && (tied || pointed || sent != RopeHands.None && s.HandHeld))
        {
            if (s.Down(0)) hands |= RopeHands.Left;
            if (s.Down(1)) hands |= RopeHands.Right;
        }
        var carried = CarriedElse.Now;
        bool outThere = keeping.Out(me), holds = keeping.Holds(me);
        if (holds && s.Sits) hands |= RopeHands.Sits;
        if (holds && leaned) hands |= RopeHands.Leans;
        if (outThere)
        {
            if (s.Crouches) hands |= RopeHands.Crouches;
            hands |= carried.wants.z < -0.2f ? RopeHands.Out : carried.wants.z > 0.2f ? RopeHands.In : 0;
        }
        keeping.Hand(me, hands);
        if (hands != sent)
        {
            if (!Shared.Keeper) Shared.Send.RopeHand((int)hands);
            if (((hands ^ sent) & (RopeHands.Left | RopeHands.Right)) != 0) Debug.Log(string.Format(CultureInfo.InvariantCulture, "ROPE hands {0}: {1}, slack {2:0.00}, out {3:0.0}", hands, keeping.round.stage, keeping.round.Slack, keeping.round.outBy));
            sent = hands;
        }
        carried.Carries(tied, float.PositiveInfinity);
        carried.sitsDown = keeping.DraggedDown(me);
        carried.staysSeated = holds && s.Sits && keeping.StaysSeated(me, carried.wants.z > 0.2f);
        Out(s, outThere);
        ShowsTheWrist(s);
    }

    void Out(ILandCrew s, bool outThere)
    {
        if (outThere && !wasOut) tiedFrom = s.transform.position - Corner;
        if (outThere)
        {
            var feet = RopeGround.Feet(keeping);
            if (keeping.Ties) feet = Vector3.Lerp(tiedFrom, feet, RopeGround.Soft((keeping.round.since - 2.6f) / 1.4f));
            CarriedElse.Now.stands = Corner + feet;
        }
        else if (wasOut)
        {
            CarriedElse.Now.stands = null;
            s.Strand(Corner + RopeGround.Town(0.85f, 0.05f, 1.1f), s.Yaw);
        }
        wasOut = outThere;
    }

    void ShowsTheWrist(ILandCrew s)
    {
        var r = keeping.round;
        bool shows = keeping.Has(Shared.Me) && (r.stage == RopeStage.Thread && r.since > HoldsUpFrom || r.stage == RopeStage.Done && r.since < HoldsUpTo);
        if (shows && s.PurseHand < 0) (s.PurseHand, palm) = (0, true);
        if (!shows && palm) (s.PurseHand, palm) = (-1, false);
        if (r.stage == RopeStage.Thread && keeping.Has(Shared.Me)) thread = Mathf.Clamp01((r.since - 3.6f) / 3.6f);
    }

    float Wears(int who)
    {
        if (who < 0) who = Shared.Me;
        if (keeping.threads.Contains(who)) return 1f;
        return keeping.round.stage == RopeStage.Thread && keeping.Has(who) ? thread : 0f;
    }

    bool leaned;

    Vector3 Steps(Vector3 step, float dt)
    {
        if (dt <= 0f || Mine() is not { } me) return step;
        var by = keeping.Walks(me, new Vector2(step.x, step.z) / dt, LandCrew.Mine is { } s && s.Sits, dt, out leaned) * dt;
        return new Vector3(by.x, step.y, by.y);
    }

    Vector3? Friend()
    {
        if (keeping.round.outer < 0) return null;
        foreach (var o in crew)
            if (o.who == keeping.round.outer) return keeping.Ties ? RopeGround.Town(o.aside, o.high, o.back) : RopeGround.Feet(keeping);
        return null;
    }

    (Vector3 on, Vector3 along)? Held(int who, int hand)
    {
        if (made == null) return null;
        bool mine = who == Shared.Me;
        if (keeping.Out(who)) return RopeLines.OutGrip(keeping, hand, clock);
        if (!keeping.Holds(who) || keeping.round.Holder(who) is not { } h || !(hand == 0 ? h.left : h.right)) return null;
        var feet = RopeGround.Town(h.aside, 0f, h.back);
        bool sits = h.sits;
        if (mine && Mine() is { } me) (feet, sits) = (RopeGround.Town(me.aside, me.high, me.back), LandCrew.Mine is { } s && s.Sits);
        return RopeLines.Grip(feet, sits, mine ? felt.leans : h.leans ? 1f : 0f, hand, true, RopeLines.Toward(keeping, made.folk, Friend()), mine ? felt.reach : RopeFelt.Drawn * Mathf.Clamp01(h.pull / RopeFelt.Full));
    }

    CarriedElse.Grip? Grip(int who, int hand) => Held(who < 0 ? Shared.Me : who, hand) is { } g ? new CarriedElse.Grip(Corner + g.on, g.along, keeping.Out(who < 0 ? Shared.Me : who) && keeping.round.drop <= 0f ? RopeLines.Pole : RopeLines.Rope) : null;

    void Update()
    {
        using var cost = Cost.Of("RopeInPlay.Update");
        if (made == null)
        {
            if (people.Ready(out bool failed)) Raise();
            else if (failed) enabled = false;
        }
        if (made == null || TownInWorld.Instance == null) return;
        float dt = GameClock.Step;
        clock += dt;
        Crew();
        if (arrived != null && Shared.Crew && !keeping.Hears(arrived)) Debug.LogError($"ROPE what the host told would not be heard: {arrived.Length} numbers");
        arrived = null;
        Hands();
        if (Shared.Crew) keeping.Follows(dt, Shared.Me);
        else keeping.Step(dt, Today, Hour, crew);
        felt.Step(dt, keeping, Shared.Me, LandCrew.Mine is { } s && s.Sits);
        CarriedElse.Now.eyes = keeping.Tied(Shared.Me) ? felt.eyes : Vector3.zero;
        Tell();
        Show(dt);
        Heard();
    }

    void Tell()
    {
        if (keeping.round.stage != said)
        {
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "ROPE {0}: day {1}, out {2:0.0}, drop {3:0.0}, {4} hold", keeping.round.stage, keeping.day, keeping.round.outBy, keeping.round.drop, keeping.round.holders.Count));
            said = keeping.round.stage;
            tells = true;
        }
        if (!Shared.Together || !Shared.Keeper || !tells && !GameClock.Reached(nextTell)) return;
        tells = false;
        bool near = crew.Count > 0, goes = keeping.round.stage is > RopeStage.Offers and < RopeStage.Done or RopeStage.Caught or RopeStage.Alone;
        nextTell = GameClock.Next(goes ? TellsOut : near ? TellsNear : TellsFar);
        Shared.Send.RopeSaid(keeping.Told());
    }

    void Show(float dt)
    {
        var cam = Camera.main;
        if (cam == null) return;
        var folk = made.folk;
        var eye = cam.transform.position;
        float far = (eye - Corner - RopeGround.Edge).magnitude;
        folk.wrist = Wrist();
        folk.Step(dt, keeping, crew);
        if (folk.says != null) Says(folk.says);
        speaks.Written(GameClock.Time, people.letters);
        people.Begin(Corner, eye, dt);
        bool here = keeping.Works(Hour) && far < SeesNets;
        for (int i = 0; i < folk.now.Length && here; i++) people.Person(i, folk.now[i], true, i != RopeFolk.Hers || keeping.round.outBy < 0f || keeping.round.stage >= RopeStage.Thread, i == RopeFolk.Hers ? folk.her.live : folk.kids[i - RopeFolk.Child].live);
        people.Draw(gameObject.layer);
        gutter.localRotation = RopeGround.GutterTurn(keeping.round.hung, clock);
        Lines(dt, here && far < NearTo);
        FarSigns(far);
    }

    Vector3? Wrist()
    {
        var r = keeping.round;
        if (r.stage != RopeStage.Thread) return null;
        int whose = r.First?.id ?? r.outer;
        if (whose != Shared.Me)
        {
            foreach (var c in Crews.Shared)
                if (Crews.Alive(c) && !c.IsOwner && c.Who == whose) return c.Palm(0, out _) - Corner;
            return null;
        }
        return LandCrew.Mine is { } s ? s.Palm(0, out _) - Corner : null;
    }

    void Lines(float dt, bool near)
    {
        if (near) lines.Lay(dt, keeping, made.folk, Friend(), keeping.Out(Shared.Me), (who, hand) => who == Shared.Me ? Held(who, hand) : null);
        int n = near ? lines.Used : 0;
        while (drawn.Count < n) drawn.Add(Line("A line of the rope"));
        for (int i = 0; i < drawn.Count; i++)
        {
            var line = drawn[i];
            bool shown = i < n;
            if (line.enabled != shown) line.enabled = shown;
            if (!shown) continue;
            var laid = lines.lines[i];
            line.sharedMaterial = KitDrawn.Material(laid.look);
            line.widthMultiplier = laid.round * 2f;
            line.positionCount = laid.at.Count;
            for (int k = 0; k < laid.at.Count; k++) line.SetPosition(k, laid.at[k]);
        }
    }

    void FarSigns(float far)
    {
        bool seen = far < SeesNets;
        if (nets.enabled != seen) nets.enabled = seen;
        if (kite.gameObject.activeSelf != seen) kite.gameObject.SetActive(seen);
        if (kiteLine.enabled != seen) kiteLine.enabled = seen;
        if (!seen) return;
        var gust = keeping.round.gust;
        RopeShapes.Nets(net, gust, clock);
        netMesh.SetVertices(net);
        kite.localPosition = RopeShapes.KiteAt(gust, clock);
        kiteLine.SetPosition(0, RopeShapes.TheKite.from);
        kiteLine.SetPosition(1, kite.localPosition);
    }

    void Says(string words)
    {
        var at = Corner + RopeGround.Edge;
        var who = new Person { town = new TalkTown { seed = RopeFolk.Seed, centre = World.Of(new Vector2(at.x, at.z)), name = "", voice = "peak", kind = SettlementKind.City }, index = 0, name = "the one who ties herself on", trade = "", age = AgeBand.Grown };
        speaks.Says(new TalkLine { kind = TalkKind.Reason, who = who, words = words, moment = TalkSettings.Default.Moment(GameClock.World) }, made.folk.people[RopeFolk.Hers].row, GameClock.Time, _ => Corner + made.folk.now[RopeFolk.Hers].at + Vector3.up * Mouth);
    }

    void Heard()
    {
        foreach (var c in felt.cues)
        {
            var (name, near, far) = RopeFelt.Sound(c.what);
            var at = c.what switch
            {
                RopeHeard.Creaks => RopeGround.Bend(keeping),
                RopeHeard.Hooked => PeakHanging.RopeHook,
                RopeHeard.Wind => RopeGround.Edge + new Vector3(-30f, 4f, -20f),
                RopeHeard.Snaps when !keeping.Tied(Shared.Me) => RopeGround.Bend(keeping),
                _ => Mine() is { } me ? RopeGround.Town(me.aside, me.high + 1.1f, me.back) : RopeGround.Edge,
            };
            Sounds.Once(name, Corner + at, c.loud, c.pitch, near, far);
        }
        int full = 0;
        foreach (var tub in PeakHanging.RopeTubs)
            if (lines.Full(tub, keeping.round.water)) full++;
        if (full > tubs && keeping.round.water < RopeKeeping.RunsOn) Sounds.Once(RopeFelt.Sound(RopeHeard.Drop).name, Corner + PeakHanging.RopeTubs[full - 1] + Vector3.up * 0.6f, 0.8f, 1f, 2f, 30f);
        tubs = full;
    }
}
