using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// The home village's people in the sailing world (#149, behind the people's switch and the made village's, whose places they stand at; HomeVillageAlive, VillageLife): made on a worker as the world begins and again as each game day does; each frame everybody's act read from the clock, the nearest few as whole bodies (VillagerShown), the rest and every shadow by the baked crowd (VillageCrowd). Nothing is sent. Storm is the great storm at home if it has begun (HomeStormInPlay), and the days it touches are laid through it (HomeStormLife), over whatever the weather asked of them. Weather is the day's sky by the hour as the people read it, for whoever knows it to fill; left empty every day is fair. When the hour is moved (the first day's wait laid, a save opened) the day is made again, for its rain falls at another hour of it. With -people-make-way they step aside for the players near (PeopleMakeWay).
public class VillagePeople : MonoBehaviour
{
    public const float Lets = 1.5f, ThingsTo = 25f, DarkFrom = 18.7f, DarkTo = 5.5f;

    [Tooltip("People/people.txt, parts.txt and bodies.txt: who there is and how they are built.")]
    public TextAsset rows, parts, bodies;
    [Tooltip("People/Moves, People/Crowd (the far figures) and People/Whole (the near ones), each named as its file.")]
    public TextAsset[] moves = new TextAsset[0], crowd = new TextAsset[0], whole = new TextAsset[0];
    [Tooltip("Boat/Crowd Person, for the baked crowd.")]
    public Shader crowdLook;
    [Tooltip("The words of a talk in the air (behind -talk): the street signs' letters, seen through, no depth written.")]
    public Material talkLetters;
    [Tooltip("Boat/Ashore, for the animals people keep (behind -village-animals).")]
    public Material beastLook;

    public static System.Func<int, DaySky> Weather;
    public static System.Func<LiveVillage, int, Vector3?> Watches;
    public static bool Elsewhere;

    public static System.Func<StormOverHome> Storm;

    public int shownWhole, shownBaked, shownPlain;

    public static (LiveVillage alive, float t) Home { get; private set; }

    public (LiveVillage alive, float t) Here { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Forget() => (Home, Says, shared) = (default, null, default);

    public static System.Action<int, string> Says { get; private set; }

    ShelfKept.InHand? HandOf(int person)
    {
        if (person < 0 || person >= now.Count || !now[person].seen) return null;
        var n = now[person];
        var ahead = Quaternion.Euler(0f, n.turn, 0f);
        bool whole = bodiesNear.TryGetValue(person, out var body) && wasWhole.Contains(person);
        var one = made.alive.life.people[person];
        return new ShelfKept.InHand(whole ? body.Palm.at : n.at + Vector3.up * VillageTalking.HandUp + ahead * Vector3.forward * VillageTalking.HandAhead, n.at + Vector3.up * one.frame.height * 0.96f, n.turn);
    }

    protected virtual bool IsHome => GetType() == typeof(VillagePeople);

    protected virtual bool HandsTheWall => IsHome && !NewHomeInPlay.AllHaveLeft;

    protected static int WallStamp => ShelfKept.Now.book?.Invoke() is { } wall ? wall.Stamp : 0;

    protected virtual bool Weathers => true;

    protected virtual HomeStormDue DueNow(int world, int day, double now, PaceSettings pace, bool boatOut, HomeVillageRuin great) => VillageStormWatch.Due(world, day, now, pace, boatOut, great);

    sealed class Made
    {
        public readonly MadeApart apart = new();
        public LiveVillage alive;
        public PeopleRead files;
        public Dictionary<string, CrowdBake> bakes;
        public Dictionary<string, CrowdPacked> packed;
        public PersonActing acting;
        public IReadOnlyDictionary<string, PersonFrame> frames;
        public PeopleRows rows => files.rows;
        public int day;
        public string took;
        public float shift;
        public StormOverHome greatStorm;
        public List<LivePost> stools;
        public VillageTalk talk;
        public VillageSings sings;
        public WayGround ground;
        public LiveWay folk;
        public PeopleMakeWay way;
        public Vector3[] clock;
        public Beasts herd;
        public BeastsDrawn beasts;
        public LastBoatHome lastBoat;
        public double behind;
    }

    static List<LivePost> Stools(VillageLife life)
    {
        var all = new List<LivePost>();
        foreach (var p in life.people)
            foreach (var s in p.stays)
                if (!s.Walks && s.post.stool && !all.Exists(o => (o.at - s.post.at).sqrMagnitude < 0.01f)) all.Add(s.post);
        return all;
    }

    Material unpainted;

    Material WholeLook => unpainted != null ? unpainted : unpainted = PeopleLooks.Unpainted(KitDrawn.Paint(KitLook.Cloth));

    Made made;
    Task<Made> making;
    DayAsked laidFor;
    VillageCrowd drawn;
    readonly Dictionary<int, VillagerShown> bodiesNear = new();
    readonly List<LiveNow> now = new();
    readonly List<float> metres = new();
    readonly List<Vector3> abed = new();
    readonly HashSet<int> wasWhole = new();
    readonly Dictionary<int, PersonPose> laid = new();
    float spoken;
    readonly WayPlayersNear near = new();
    float last = float.NaN;
    bool makesWay;
    readonly Dictionary<int, float> struck = new();
    int seed;
    Vector2 centre;

    void Start()
    {
        gameObject.AddComponent<WaterCallsShown>().letters = talkLetters;
        if (!Wanted)
        {
            enabled = false;
            return;
        }
        makesWay = CommandLine.Has(PeopleMakeWay.Flag) || VillageDay.On;
        centre = Middle;
        seed = GroundHere.Seed;
    }

    protected virtual void OnDestroy()
    {
        SolidFolk.Stand(this, null);
        Sleepers.Lie(this, null);
        FacesNear.Stand(this, null);
        if (IsHome) Home = default;
        made?.talk?.Dispose();
        made?.beasts?.Dispose();
        lastBoat?.Dispose();
        if (ownBeastLook != null) Destroy(ownBeastLook);
        drawn?.Dispose();
        foreach (var b in bodiesNear.Values) b.Dispose();
        bodiesNear.Clear();
        if (unpainted != null) Destroy(unpainted);
        if (living != null) global::Living.Gone(living);
        Gone();
    }

    protected virtual void Gone() { }

    LivingVillage living;
    LastBoatInPlay lastBoat;

    protected virtual bool Wanted => CommandLine.Has(PeoplePicked.Flag) && HomeVillageLaid.Made;

    protected virtual LiveVillage Living(int world, PeopleRows people, IReadOnlyDictionary<string, PersonFrame> frames, int day, DaySky sky, System.Func<Vector2, string> names, HomeStormDue due) => HomeVillageAlive.Of(IslandPlan.Home(world), people, frames, day, VillageDay.On ? VillageDay.Dry(sky) : sky, names, due);

    protected virtual bool Talks => CommandLine.Has(VillageTalk.Flag);

    protected virtual void Before(LiveVillage village, float t) { }

    protected VillageTalk Talk => made?.talk;

    protected float ArmOff(int person) => made == null ? 0f : ShowsTheWay.ArmOff(made.acting, made.alive.life.people[person].frame);
    protected virtual Beasts Keeps(LiveVillage village, int day) => village is HomeVillageAlive home ? new VillageBeasts(home) : null;

    Material ownBeastLook;

    Material BeastLook
    {
        get
        {
            if (beastLook != null || ownBeastLook != null) return beastLook != null ? beastLook : ownBeastLook;
            var shader = Shader.Find("Boat/Ashore");
            if (shader == null) Debug.LogError("BEASTS: no Boat/Ashore shader in this build: build the scene again (VillagePeoplePart)");
            else ownBeastLook = new Material(shader) { hideFlags = HideFlags.DontSave };
            return ownBeastLook;
        }
    }

    protected virtual bool Shares => false;

    protected virtual Vector2 Middle => Vector2.zero;

    static (Made stock, Task<PeopleRead> files) shared;

    protected virtual Task<PeopleRead> Files() => shared.files ??= ReadOnce();

    protected Task<PeopleRead> ReadOnce()
    {
        string people = rows.text, pictures = parts.text;
        (string name, byte[] data)[] m = Read(moves), c = Read(crowd), w = Read(whole);
        byte[] lighter = CityWardrobe.On && Resources.Load<TextAsset>(LighterFolk.File) is { } kept ? kept.bytes : null;
        return Task.Run(() => new PeopleRead(people, pictures, m, c, w, lighter));
    }

    static Dictionary<string, CrowdBake> Baked(Dictionary<string, CrowdBake> had, LiveVillage alive, PersonMoves moves, IEnumerable<PersonAct> acts)
    {
        var due = new Dictionary<string, PersonFrame>();
        foreach (var p in alive.life.people)
            if (!had.ContainsKey(p.row.model)) due[p.row.model] = p.frame;
        if (due.Count == 0) return had;
        var models = new List<string>(due.Keys);
        var made = new CrowdBake[models.Count];
        LowWork.For(0, made.Length, k => made[k] = new CrowdBake(due[models[k]], new PersonActing(moves), acts));
        var all = new Dictionary<string, CrowdBake>(had);
        for (int k = 0; k < made.Length; k++) all[models[k]] = made[k];
        return all;
    }

    protected virtual bool KeepsAnimals => VillageAnimals.On;

    protected virtual bool May(int person, float t, Vector3 eye) => true;

    protected virtual void Sees(int person, in LiveNow n) { }

    protected PersonPose PoseOf(int person, in LiveNow n)
    {
        if (!laid.TryGetValue(person, out var pose)) laid[person] = pose = new PersonPose(made.alive.life.people[person].frame);
        return made.acting.Lay(pose, n.act, n.actTime, n.seat);
    }

    protected IReadOnlyList<LiveNow> Everyone => now;

    protected virtual int Stamp => IsHome ? WallStamp : 0;

    protected virtual float Late(LiveVillage village, float t, int days) => t;

    protected virtual void Dawns(double world, float hour) { }

    protected virtual LiveNow Stands(int person, LiveNow n) => made.alive is HomeVillageAlive && NewHomeInPlay.HasLeft(HomeCast.All[person].hut) ? default : n;

    protected virtual float? Voice(int person, float t) => null;

    protected virtual void MouthIs(int person, Vector3 at) { }

    protected virtual bool GetsWet => false;

    protected virtual bool Away => Elsewhere;

    protected virtual bool MeetsWhoSails => IsHome;

    static readonly string[] meets = { "swinging a child round, standing", "holding each other by the arms, standing", "handing over, standing", "hands given, standing", "a bundle held, standing" }, paddles = { PaddlingHands.Paddling, PaddlingHands.LightUp };

    protected virtual IEnumerable<PersonAct> Acts
    {
        get
        {
            bool paddling = IsHome && LastBoatSwitch.On, meeting = SomebodyComesSwitch.On && MeetsWhoSails;
            if (!paddling && !meeting) return null;
            var all = new List<PersonAct>(PersonActs.All);
            if (paddling) foreach (string a in paddles) all.Add(PersonActs.Of(a));
            if (meeting) foreach (string a in meets) all.Add(PersonActs.Of(a));
            return all;
        }
    }

    protected virtual List<CrowdLevel> LevelsOf(IReadOnlyList<float> far) => byDistance.Of(far, Settings.LowDetail);

    readonly CrowdLevels byDistance = new();

    protected virtual void OnLaid(LiveVillage village) { }

    protected virtual void Also(VillageCrowd drawn) { }

    public void Like(VillagePeople other)
    {
        rows = other.rows;
        parts = other.parts;
        bodies = other.bodies;
        moves = other.moves;
        crowd = other.crowd;
        whole = other.whole;
        crowdLook = other.crowdLook;
        talkLetters = other.talkLetters;
        beastLook = other.beastLook;
    }

    static (string name, byte[] data)[] Read(TextAsset[] all) => System.Array.ConvertAll(all, a => (a.name, a.bytes));

    void Begin(int day)
    {
        var was = made ?? (Shares ? shared.stock : null);
        bool own = made != null, first = was == null, undrawn = drawn == null, wet = GetsWet;
        string frames = own ? null : bodies.text;
        var files = first ? Files() : null;
        int world = seed, stamp = Stamp;
        bool ways = makesWay && Weathers;
        Dawns(GameClock.World, Hour(GameClock.World));
        var sky = Weather?.Invoke(day);
        bool talks = Talks, home = IsHome, keeps = KeepsAnimals;
        var (acts, late) = (Acts, home && LastBoatSwitch.On ? LastBoatInPlay.Standing : null);
        bool his = late != null && WhoseEvening.Boats(day, late);
        var pace = Pace.Settings;
        laidFor = new DayAsked(day, stamp, pace);
        var (behind, shift) = (BehindNow = SlowSun.Now.behind, ShiftNow = SkyInScene.Handed.HourShift);
        var storm = due;
        bool weather = VillageDay.On && Weathers;
        var place = World.Of(own ? made.alive.middle : Middle);
        var names = talks ? PlacesTold.NameOf : null;
        var great = StormHere;
        var hours = great != null ? StormHours(day) : null;
        bool ruined = great != null && hours != null && HomeStormLife.Touches(great.ruin, hours);
        weather &= !ruined;
        Made Through(Made o)
        {
            (o.greatStorm, o.behind, o.shift) = (great, behind, shift);
            if (great != null && hours != null && o.alive is HomeVillageAlive ruinedHome) o.apart.Try("the day through the great storm", () => ShelfAfterTheStorm.Through(ruinedHome, great.morning, hours));
            return o;
        }
        double begun = GameClock.WorkerSeconds;
        Made Make()
        {
            var o = Folk();
            if (o.alive is HomeVillageAlive village) o.apart.left.AddRange(village.apart.left);
            if (late != null && o.alive is HomeVillageAlive at) o.lastBoat = o.apart.Try("the last boat", () => LastBoatHome.Of(at, late, null, his));
            if (!keeps) return o;
            o.herd = o.apart.Try("the animals", () => Keeps(o.alive, day));
            if (o.herd is VillageBeasts beasts) o.apart.left.AddRange(beasts.apart.left);
            return o;
        }
        Made Folk()
        {
            if (talks || keeps && !Shares) sky ??= TalkTowns.SkyOf(world, home ? World.Of(HomeVillageLaid.PlanOf(IslandPlan.Home(world)).site.middle) : place, day, TalkSettings.Default, pace, shift);
            if (was != null)
            {
                var known = own ? was.frames : PersonFrame.Read(frames);
                var again = Living(world, was.rows, known, day, sky, names, storm);
                return Packed(undrawn, wet, Through(Weathered(world, day, pace, weather, behind, shift, Ways(ways, own ? was.ground : null, new Made { greatStorm = great, alive = again, files = was.files, frames = known, acting = new PersonActing(was.files.moves), bakes = Baked(own || acts == null ? was.bakes : new(), again, was.files.moves, acts), day = day }))));
            }
            var o = new Made { files = files.Result, frames = PersonFrame.Read(frames), bakes = new(), day = day, greatStorm = great };
            o.acting = new PersonActing(o.files.moves);
            o.alive = Living(world, o.rows, o.frames, day, sky, names, storm);
            double alive = GameClock.WorkerSeconds;
            o.bakes = Baked(o.bakes, o.alive, o.files.moves, acts);
            o.took = $"alive in {alive - begun:0.0} s, their moves baked in {GameClock.WorkerSeconds - alive:0.0}";
            return Packed(undrawn, wet, Through(Weathered(world, day, pace, weather, behind, shift, Ways(ways, null, o))));
        }
        making = Shares ? LowWork.OutOfSight(Make) : Task.Run(Make);
    }

    static Made Packed(bool undrawn, bool wet, Made o)
    {
        var people = o.alive.life.people;
        if (undrawn) o.packed = CrowdPacked.All(o.files.far, o.rows, people.ConvertAll(p => p.row), wet, o.files.lighter);
        foreach (var p in people)
            if (!VillagerMeshes.Has(p.row.model)) VillagerMeshes.Pack(o.files.Whole(p.row.model), p.frame);
        foreach (var p in people) o.alive.life.Now(p, o.alive.SecondsAt(FirstAskedAt));
        return o;
    }

    const float FirstAskedAt = 12f;
    public const string Turn = "VillagePeople.Hand";
    const double HandsFor = 0.001;

    void HandOver()
    {
        if (!drawn.Waits && !VillagerMeshes.Waits) return;
        if (GameClock.Scripted)
        {
            while (drawn.Waits) drawn.Step();
            return;
        }
        if (!FrameShare.Now.Begin(Turn, GameClock.Frame, GameClock.WorkerSeconds)) return;
        double from = GameClock.WorkerSeconds;
        using (Cost.Of(Turn))
            do
            {
                if (drawn.Waits) drawn.Step();
                else VillagerMeshes.Step();
            }
            while ((drawn.Waits || VillagerMeshes.Waits) && GameClock.WorkerSeconds - from < HandsFor && FrameShare.Now.Left(GameClock.WorkerSeconds));
        FrameShare.Now.End(GameClock.WorkerSeconds);
    }

    static Made Weathered(int world, int day, PaceSettings pace, bool on, double behind, float shift, Made o)
    {
        if (on) o.apart.Try("the day's weather", () => VillageDay.Lay(o.alive, VillageSky.Of(world, World.Of(o.alive.middle), day, TalkSettings.Default, pace, behind, shift), o.ground));
        o.apart.Try("the night", o.alive.NightLaid);
        return o;
    }

    HomeStormDue due;
    Task<HomeStormDue> asking;
    float nextAsk;
    const float AsksEvery = 20f;

    void Storms(double world, int day)
    {
        if (!VillageDay.On || !IsHome || !HomeVillageLaid.Made) return;
        if (asking is { IsCompleted: true })
        {
            if (asking.Exception != null) Debug.LogException(asking.Exception);
            else if (making == null && asking.Result is { } comes != (due != null))
            {
                due = asking.Result;
                Begin(day);
            }
            asking = null;
        }
        if (asking != null || !GameClock.Reached(nextAsk)) return;
        nextAsk = GameClock.Next(AsksEvery);
        var pace = Pace.Settings;
        int of = seed;
        bool boatOut = VillageStormWatch.BoatOut(made.alive);
        var great = StormHere?.ruin;
        asking = LowWork.Run(() => DueNow(of, day, world, pace, boatOut, great));
    }

    static Made Ways(bool on, WayGround ground, Made o)
    {
        if (!on) return o;
        o.ground = ground ?? o.alive.WaysGround();
        if (o.ground == null) return o;
        o.folk = new LiveWay(o.alive.life);
        o.clock = new Vector3[o.folk.Count];
        o.way = new PeopleMakeWay(o.alive.life.seed, o.folk.Count, o.ground);
        return o;
    }

    void MakeWay(float t, List<LivePerson> people, Vector3 eye)
    {
        float dt = float.IsNaN(last) ? 0f : t - last;
        last = t;
        if (made.way == null || dt <= 0f) return;
        near.Look(Vector3.zero, dt);
        for (int i = 0; i < people.Count; i++) made.clock[i] = now[i].seen ? now[i].at : Vector3.down * 1e5f;
        made.way.Step(made.folk, made.clock, t, dt, near.players, near.Count, t > DarkFrom * made.alive.secondsAnHour || t < DarkTo * made.alive.secondsAnHour);
        for (int i = 0; i < people.Count; i++)
        {
            ref readonly var aside = ref made.way.Of(i);
            if (!aside.on || !now[i].seen || now[i].Abed) continue;
            now[i] = WayBody.Laid(NowOf(people[i], t - aside.behind, eye), aside, people[i].frame);
        }
    }

    readonly List<Vector3> solid = new();
    readonly List<FaceNear> facesNear = new(), solidFaces = new();
    readonly Dictionary<int, float> bumped = new();
    public const float Bumps = 0.72f, SaysAgain = 25f;
    static readonly string[] sorry = { "Oh! That was you. I was faster.", "Sorry! I did not look.", "Ow. You are hard.", "No, you bumped me!" };

    void Solid(float t, List<LivePerson> people)
    {
        if (!makesWay) return;
        solid.Clear();
        solidFaces.Clear();
        var me = Crews.Here;
        if (me != null && !me.Aboard && !me.Swimming)
            for (int i = 0; i < people.Count; i++)
            {
                if (!now[i].seen) continue;
                var off = now[i].at - me.transform.position;
                float far = new Vector2(off.x, off.z).magnitude;
                if (far > SolidFolk.Near || Mathf.Abs(off.y) > 2f) continue;
                solid.Add(now[i].at);
                solidFaces.Add(FaceOf(i, people[i]));
                if (far > Bumps || now[i].pace < 1.2f || !LiveWay.Child(people[i]) || made.talk == null || bumped.TryGetValue(i, out float said) && t - said < SaysAgain) continue;
                bumped[i] = t;
                made.talk.Aside(i, sorry[(people[i].index * 7 + (int)(t / SaysAgain)) % sorry.Length], t, me.transform.position);
            }
        SolidFolk.Stand(this, solid, solidFaces);
    }

    readonly HashSet<int> stormSaid = new();
    float stormSaidOf = float.NaN, stormSaidAt;
    const float StormSaysEvery = 5f;

    void StormAsks(float t, List<LivePerson> people)
    {
        var me = Crews.Here;
        if (made.talk == null || me == null || me.Aboard || me.Swimming || made.alive.Due is not { company: true } storm) return;
        if (storm.comes != stormSaidOf)
        {
            stormSaid.Clear();
            (stormSaidOf, stormSaidAt) = (storm.comes, float.NegativeInfinity);
        }
        if (t - stormSaidAt < StormSaysEvery && t >= stormSaidAt) return;
        var state = storm.At(t);
        for (int i = 0; i < people.Count; i++)
        {
            if (!now[i].seen || (now[i].at - me.transform.position).magnitude > StormSays.Within) continue;
            int line = StormSays.Next(people[i].index, state, StormAtHomeInPlay.LiesLow, stormSaid);
            if (line < 0) continue;
            stormSaid.Add(line);
            stormSaidAt = t;
            made.talk.Aside(i, StormSays.Lines[line].words, t, me.transform.position);
            return;
        }
    }

    FaceNear FaceOf(int i, LivePerson who)
    {
        bool whole = bodiesNear.TryGetValue(i, out var body) && wasWhole.Contains(who.index);
        return new FaceNear { at = whole ? body.Mouth : made.alive.life.Middle(who, now[i]), turn = now[i].turn, size = LiveWay.Child(who) ? 0.86f : 1f, who = who.index };
    }

    void Faces(Vector3 eye, List<LivePerson> people)
    {
        facesNear.Clear();
        if (made.talk != null || made.sings != null)
            for (int i = 0; i < people.Count; i++)
                if (now[i].seen && metres[i] < FacesNear.Within) facesNear.Add(FaceOf(i, people[i]));
        FacesNear.Stand(this, facesNear);
    }

    Vector3? ChildBy(int i)
    {
        if (made.way == null || made.way.Of(i).sign != WaySign.ChildHand) return null;
        int child = made.way.ChildOf(i);
        return child < 0 ? null : now[child].at + Vector3.up * made.alive.life.people[child].frame.height;
    }

    StormOverHome StormHere => IsHome ? Storm?.Invoke() : null;

    const float LooksEvery = 20f;

    protected HomeStormDay StormHours(int day)
    {
        List<float> since = new(), clock = new();
        var settings = TalkSettings.Default;
        double now = GameClock.World;
        float hour = (float)(settings.daySeconds / 24.0), last = -1f;
        var pace = Pace.Settings;
        for (double at = now - settings.daySeconds * 1.2; at < now + settings.daySeconds * 1.2; at += LooksEvery)
        {
            if (Day(at) != day) continue;
            float t = WalkedTime.Clock(Hour(at)) * hour;
            if (t <= last) continue;
            last = t;
            clock.Add(t);
            since.Add(RuiningStorm.Since(pace, at));
        }
        return clock.Count < 2 ? null : new HomeStormDay(since.ToArray(), clock.ToArray());
    }

    const float Moved = 0.05f;

    protected float ShiftNow { get; private set; }
    protected double BehindNow { get; private set; }

    bool HourMoved => Mathf.Abs(made.shift - SkyInScene.Handed.HourShift) > Moved;

    int Day(double world) => (int)TalkSettings.Default.Day(world, World.Of(centre));

    float Hour(double world)
    {
        var sky = SkyInScene.Handed;
        return sky.Here ? sky.HourAt(world, centre) : TalkSettings.Default.HourAt(world, World.Of(centre));
    }

    void Update()
    {
        using var cost = Cost.Of("VillagePeople.Update");
        double world = GameClock.World;
        int day = Day(world);
        if (making == null && (made == null || !laidFor.Is(day, Stamp, Pace.Settings) || made.greatStorm != StormHere || HourMoved || lastBoat is { Again: true } || NightWaits.Wanted && NightWaits.MadeAgain(Hour(world), made.behind, SlowSun.Now.behind))) Begin(day);
        if (making is { IsCompleted: true })
        {
            if (making.Exception != null)
            {
                Debug.LogException(making.Exception);
                enabled = false;
                return;
            }
            made?.talk?.Dispose();
            made?.beasts?.Dispose();
            made = making.Result;
            making = null;
            if (IsHome && LastBoatInPlay.Wanted) (lastBoat ??= new LastBoatInPlay(transform)).Lives(made.lastBoat);
            var apart = made.apart;
            if (made.took != null) Debug.Log($"PEOPLE {GetType().Name}: {made.alive.life.people.Count} of them, {made.took}");
            if (made.herd != null) made.beasts = apart.Try("the animals drawn", () => new BeastsDrawn(made.herd, made.alive, BeastLook, seed, transform));
            if (Talks && talkLetters != null && made.alive.Folk != null) made.talk = apart.Try("the talk", () => new VillageTalk(made.alive, made.acting, talkLetters, seed));
            if (Shares) shared.stock = made;
            if (SongPieces.InPlay && made.alive is HomeVillageAlive singing) made.sings = apart.Try("the song", () => new VillageSings(singing, made.talk));
            made.stools = Stools(made.alive.life);
            apart.Try("what else is laid with the people", () => OnLaid(made.alive));
            if (NewSounds.Ears) apart.Try("the sounds of the people living", Hear);
            foreach (string line in apart.ToSay(GetType().Name, seed)) Debug.LogError(line);
            centre = made.alive.middle;
            drawn ??= new VillageCrowd(crowdLook, WholeLook, made.packed, made.bakes, made.alive.life.people, GetsWet, !Shares);
            made.packed = null;
            foreach (var p in made.alive.life.people) VillagerMeshes.Ready(p.row.model);
            foreach (var b in bodiesNear.Values) b.Dispose();
            bodiesNear.Clear();
        }
        var cam = Camera.main;
        if (made == null || cam == null) return;
        HandOver();
        var eye = cam.transform.position;
        float t = made.alive.SecondsAt(Hour(world));
        if (day != made.day) t = Late(made.alive, t, day - made.day);
        if (Away)
        {
            foreach (var b in bodiesNear.Values) b.Show(false);
            SolidFolk.Stand(this, null);
            Sleepers.Lie(this, null);
            if (IsHome) Home = default;
            if (IsHome && Shared.Keeper && !(made.alive is HomeVillageAlive && NewHomeInPlay.HasLeft(HomeVillageData.Kept))) GoesOnUnseen(world, t, cam);
            return;
        }
        Before(made.alive, t);
        bool gone = made.alive is HomeVillageAlive && NewHomeInPlay.HasLeft(HomeVillageData.Kept);
        if (gone && made.talk != null)
        {
            made.talk.Dispose();
            made.talk = null;
        }
        if (gone && made.beasts != null)
        {
            made.beasts.Dispose();
            (made.beasts, made.herd) = (null, null);
        }
        if (IsHome)
        {
            Home = gone ? default : (made.alive, t);
            Says = made.talk == null || gone ? null : (who, words) => made.talk.Aside(who, words, t, eye);
        }
        if (!gone) Storms(world, day);
        if (OurShelf.On && HandsTheWall) ShelfKept.Now.hand = HandOf;
        Here = (made.alive, t);
        if (!gone) made.sings?.Step(t);
        if (!gone) lastBoat?.Step(world, t, made.herd as VillageBeasts);
        made.beasts?.Before();
        Everybody(cam, t);
        if (!gone && made.talk != null && made.alive.weather != null)
            foreach (var (at, who, words) in made.alive.weather.rain.said)
                if (at <= t && at > spoken && t - at < 2f) made.talk.Aside(who, words, t, eye);
        spoken = t;
        made.beasts?.Step(world, t, cam, gameObject.layer);
        if (!gone) made.talk?.Step(t, eye, cam.transform.forward);
    }

    void GoesOnUnseen(double world, float t, Camera cam)
    {
        lastBoat?.Watches(world, t, made.herd as VillageBeasts);
        made.beasts?.Watches(world, t, cam, cam.transform.position);
    }

    void Hear()
    {
        global::Living.Gone(living);
        living = LivingVillage.Of(made.alive);
        var talk = made.talk;
        if (talk != null) living.busy = i => talk.shown.Talks(i);
        global::Living.Laid(living);
    }

    LiveNow OnTheirSoles(LivePerson p, LiveNow n)
    {
        if (n.seen && made.files.lighter is { } lighter && n.act.posture is Posture.Stand or Posture.Go or Posture.Own) n.at += Vector3.up * lighter.SoleOf(p.row.model);
        return n;
    }

    LiveNow NowOf(LivePerson p, float t, Vector3 eye)
    {
        if (PassengersKept.Now.Away(made.alive, p.index)) return default;
        var n = made.talk != null ? made.talk.Now(p.index, t, eye) : made.alive.life.Now(p, made.sings != null ? made.sings.shown.Own(p.index, t) : t);
        if (made.sings != null) n = made.sings.Now(p.index, n, t);
        n = Stands(p.index, n);
        if (lastBoat != null) n = lastBoat.Seated(p.index, n);
        if (n.seen && !n.walks && Watches != null && Watches(made.alive, p.index) is { } watched) n.looks = watched;
        if (n.seen && PassengersKept.Now.MetBy(made.alive, p.index) is { } met) n = met;
        if (n.seen && !n.walks && PassengersKept.Now.LooksAt(made.alive, p.index) is { } came) n.looks = came;
        return n.seen && HandsTheWall ? ShelfVisits.Reaches(p.index, n) : n;
    }

    void Strikes(int person, in LiveNow n, Vector3 eye)
    {
        if (!n.seen || n.act == null || n.act.thing != PersonThing.Mallet) return;
        float was = struck.TryGetValue(person, out float then) ? then : float.MaxValue;
        struck[person] = n.actTime;
        if (ActsHeard.Strikes(n.act, was, n.actTime, out int nth)) HeardHere.Play(ActsHeard.Blow(seed, person, nth, n.at, n.Turned), eye);
    }

    void Baked(int i, LivePerson who, bool hat, bool low, bool sleeps)
    {
        shownBaked++;
        drawn.Person(i, now[i], hat, metres[i], !sleeps && metres[i] < (low ? CrowdCost.LowShades : CrowdCost.Shades));
        if (now[i].act.thing == PersonThing.None || metres[i] >= ThingsTo) return;
        if (!laid.TryGetValue(i, out var pose)) laid[i] = pose = new PersonPose(who.frame);
        drawn.Things(now[i], made.acting.Lay(pose, now[i].act, now[i].actTime, now[i].seat));
    }

    void Covered(int i, LivePerson who)
    {
        var n = now[i];
        if (n.stay.post.covered && n.share >= 1f) drawn.Lies(PersonThings.BlanketOver(n.act), n.at, n.Turned, who.frame.share);
    }

    readonly Plane[] inPicture = new Plane[6];

    bool SleepsOutOfPicture(Vector3 at) => !GeometryUtility.TestPlanesAABB(inPicture, new Bounds(at, Vector3.one * SleeperRound));

    const float SleeperRound = 4f;

    void Everybody(Camera cam, float t)
    {
        var eye = cam.transform.position;
        GeometryUtility.CalculateFrustumPlanes(cam, inPicture);
        using (Cost.Of("VillagePeople.Where")) Where(eye, t);
        using (Cost.Of("VillagePeople.Round")) Round(eye, t);
        using (Cost.Of("VillagePeople.Drawn")) Drawn(eye, t);
    }

    void Where(Vector3 eye, float t)
    {
        var people = made.alive.life.people;
        now.Clear();
        metres.Clear();
        abed.Clear();
        foreach (var p in people)
        {
            var n = May(p.index, t, eye) ? OnTheirSoles(p, NowOf(p, t, eye)) : default;
            Sees(p.index, n);
            (made.herd as VillageBeasts)?.Seen(p.index, ref n, t);
            made.beasts?.Sees(n);
            now.Add(n);
            if (n.seen && n.walks) Walkers.Is(p.index, n.at);
            float far = n.seen ? (n.at - eye).magnitude : float.PositiveInfinity;
            Strikes(p.index, n, eye);
            if (lastBoat != null) far = lastBoat.Metres(p.index, far);
            far = wasWhole.Contains(p.index) ? far - Lets : far;
            metres.Add(n.Abed ? CrowdCost.Abed(far) : far);
            if (n.Abed) abed.Add(n.at);
        }
        Sleepers.Lie(this, abed);
    }

    void Round(Vector3 eye, float t)
    {
        var people = made.alive.life.people;
        MakeWay(t, people, eye);
        Solid(t, people);
        living?.Stands(now, t);
        StormAsks(t, people);
    }

    void Drawn(Vector3 eye, float t)
    {
        var people = made.alive.life.people;
        var levels = LevelsOf(metres);
        bool bodied = false, low = Settings.LowDetail;
        shownWhole = shownBaked = shownPlain = 0;
        wasWhole.Clear();
        drawn.Begin();
        made.talk?.NobodysHands();
        for (int i = 0; i < people.Count; i++)
        {
            bool near = now[i].seen && levels[i] == CrowdLevel.Whole;
            if (near && !bodiesNear.ContainsKey(i))
            {
                near = (GameClock.Scripted || !bodied) && VillagerMeshes.Wanted(people[i].row.model, GameClock.Scripted);
                bodied |= near;
            }
            if (bodiesNear.TryGetValue(i, out var body)) body.Show(near);
            if (!now[i].seen || levels[i] == CrowdLevel.None) continue;
            bool sleeps = now[i].Abed, hat = !sleeps && made.alive.hats[i] && t < made.alive.SecondsAt(17f);
            if (sleeps && !near && SleepsOutOfPicture(now[i].at)) continue;
            if (near)
            {
                shownWhole++;
                wasWhole.Add(people[i].index);
                if (body == null) bodiesNear[i] = body = new VillagerShown(transform, people[i], made.files.Painted(people[i].row.model), made.rows, made.acting, WholeLook, seed, made.way != null, GetsWet);
                body.Step(now[i], t, GameClock.Step, eye, hat, made.talk != null && made.talk.shown.Speaking(i, t) ? made.talk.shown.Voice(i, t) : made.sings != null ? made.sings.Voice(i, t) : Voice(i, t), made.way == null ? default : made.way.Of(i), ChildBy(i));
                made.talk?.MouthIs(i, body.Mouth);
                MouthIs(i, body.Mouth);
                made.talk?.HandIs(i, body);
                if (!sleeps) drawn.Shadow(i, now[i], hat);
                drawn.Things(body.Now, body.Pose);
            }
            else if (levels[i] is CrowdLevel.Baked or CrowdLevel.Whole && drawn.Whole(i))
            {
                Baked(i, people[i], hat, low, sleeps);
            }
            else
            {
                shownPlain++;
                drawn.Plain(i, now[i]);
            }
            if (sleeps) Covered(i, people[i]);
        }
        Faces(eye, people);
        foreach (var post in made.stools) drawn.Stool(post);
        Also(drawn);
        drawn.Draw(gameObject.layer);
    }
}
