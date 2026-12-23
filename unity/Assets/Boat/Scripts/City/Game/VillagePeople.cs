using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// The home village's people in the sailing world (#149, behind the people's switch and the made village's, whose places they stand at; HomeVillageAlive, VillageLife): made on a worker as the world begins and again as each game day does; each frame everybody's act read from the clock, the nearest few as whole bodies (VillagerShown), the rest and every shadow by the baked crowd (VillageCrowd). Nothing is sent. Weather is the day's sky by the hour as the people read it, for whoever knows it to fill; left empty every day is fair.
public class VillagePeople : MonoBehaviour
{
    public const float Lets = 1.5f, ThingsTo = 25f;

    [Tooltip("People/people.txt, parts.txt and bodies.txt: who there is and how they are built.")]
    public TextAsset rows, parts, bodies;
    [Tooltip("People/Moves, People/Crowd (the far figures) and People/Whole (the near ones), each named as its file.")]
    public TextAsset[] moves = new TextAsset[0], crowd = new TextAsset[0], whole = new TextAsset[0];
    [Tooltip("Boat/Crowd Person, for the baked crowd.")]
    public Shader crowdLook;
    [Tooltip("The words of a talk in the air (behind -talk): the street signs' letters, seen through, no depth written.")]
    public Material talkLetters;

    public static System.Func<int, DaySky> Weather;
    public static System.Func<LiveVillage, int, Vector3?> Watches;
    public static bool Elsewhere;

    public int shownWhole, shownBaked, shownPlain;

    sealed class Made
    {
        public LiveVillage alive;
        public Dictionary<string, PersonShape> far, near;
        public Dictionary<string, CrowdBake> bakes;
        public PersonActing acting;
        public PeopleRows rows;
        public int day, stamp;
        public List<LivePost> stools;
        public VillageTalk talk;
        public VillageSings sings;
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
    VillageCrowd drawn;
    readonly Dictionary<int, VillagerShown> bodiesNear = new();
    readonly List<LiveNow> now = new();
    readonly List<float> metres = new();
    readonly HashSet<int> wasWhole = new();
    readonly Dictionary<int, PersonPose> laid = new();
    readonly Dictionary<int, float> struck = new();
    int seed;
    Vector2 centre;

    void Start()
    {
        if (!Wanted)
        {
            enabled = false;
            return;
        }
        centre = Middle;
        seed = Islands.Instance != null ? Islands.Instance.seed : Islands.FirstSeed;
    }

    protected virtual void OnDestroy()
    {
        made?.talk?.Dispose();
        drawn?.Dispose();
        foreach (var b in bodiesNear.Values) b.Dispose();
        bodiesNear.Clear();
        if (unpainted != null) Destroy(unpainted);
        Gone();
    }

    protected virtual void Gone() { }

    protected virtual bool Wanted => CommandLine.Has(PeoplePicked.Flag) && HomeVillageLaid.Made;

    protected virtual LiveVillage Living(int world, PeopleRows people, IReadOnlyDictionary<string, PersonFrame> frames, int day, DaySky sky, System.Func<Vector2, string> names) => HomeVillageAlive.Of(IslandPlan.Home(world), people, frames, day, sky, names);

    protected virtual bool Talks => CommandLine.Has(VillageTalk.Flag);

    protected virtual void Before(LiveVillage village, float t) { }

    protected virtual bool Shares => false;

    protected virtual Vector2 Middle => Vector2.zero;

    static Made stock;

    static Dictionary<string, CrowdBake> Baked(Dictionary<string, CrowdBake> had, LiveVillage alive, PersonActing acting)
    {
        var all = had;
        foreach (var p in alive.life.people)
        {
            if (all.ContainsKey(p.row.model)) continue;
            if (all == had) all = new Dictionary<string, CrowdBake>(had);
            all[p.row.model] = new CrowdBake(p.frame, acting);
        }
        return all;
    }

    protected virtual int Stamp => 0;

    protected virtual void Dawns(double world, float hour) { }

    protected virtual LiveNow Stands(int person, LiveNow n) => made.alive is HomeVillageAlive && NewHomeInPlay.HasLeft(HomeCast.All[person].hut) ? default : n;

    protected virtual float? Voice(int person, float t) => null;

    protected virtual void MouthIs(int person, Vector3 at) { }

    protected virtual bool Away => Elsewhere;

    protected virtual IEnumerable<PersonAct> Acts => null;

    protected virtual List<CrowdLevel> LevelsOf(IReadOnlyList<float> far) => CrowdCost.Levels(far);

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
    }

    static (string name, byte[] data)[] Read(TextAsset[] all) => System.Array.ConvertAll(all, a => (a.name, a.bytes));

    void Begin(int day)
    {
        (string name, byte[] data)[] m = Read(moves), c = Read(crowd), w = Read(whole);
        string people = rows.text, pictures = parts.text, frames = bodies.text;
        var was = made ?? (Shares ? stock : null);
        bool own = made != null;
        int world = seed, stamp = Stamp;
        Dawns(GameClock.World, Hour(GameClock.World));
        var sky = Weather?.Invoke(day);
        bool talks = Talks;
        var acts = Acts;
        var pace = Pace.Settings;
        var names = talks ? PlacesTold.NameOf : null;
        Made Make()
        {
            if (talks) sky ??= TalkTowns.SkyOf(world, World.Of(HomeVillageLaid.PlanOf(IslandPlan.Home(world)).site.middle), day, TalkSettings.Default, pace);
            if (was != null)
            {
                var again = Living(world, was.rows, own ? was.alive.life.Frames : PersonFrame.Read(frames), day, sky, names);
                return new Made { alive = again, far = was.far, near = was.near, bakes = Baked(was.bakes, again, was.acting), acting = was.acting, rows = was.rows, day = day, stamp = stamp };
            }
            var all = new PersonMoves();
            foreach (var (name, data) in m) all.Add(name, data);
            var o = new Made { rows = new PeopleRows(people, pictures), acting = new PersonActing(all), far = new(), near = new(), bakes = new(), day = day, stamp = stamp };
            foreach (var (name, data) in c) o.far[name] = new PersonShape(name, data);
            foreach (var (name, data) in w) o.near[name] = new PersonShape(name, data);
            o.alive = Living(world, o.rows, PersonFrame.Read(frames), day, sky, names);
            foreach (var p in o.alive.life.people)
                if (!o.bakes.ContainsKey(p.row.model)) o.bakes[p.row.model] = new CrowdBake(p.frame, o.acting, acts);
            return o;
        }
        making = Shares ? LowWork.Run(Make) : Task.Run(Make);
    }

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
        if (making == null && (made == null || made.day != day || made.stamp != Stamp)) Begin(day);
        if (making is { IsCompleted: true })
        {
            if (making.Exception != null)
            {
                Debug.LogException(making.Exception);
                enabled = false;
                return;
            }
            made?.talk?.Dispose();
            made = making.Result;
            if (Talks && talkLetters != null && made.alive is HomeVillageAlive home) made.talk = new VillageTalk(home, made.acting, talkLetters, seed);
            if (Shares) stock = made;
            if (SongPieces.InPlay && made.alive is HomeVillageAlive singing) made.sings = new VillageSings(singing, made.talk);
            made.stools = Stools(made.alive.life);
            making = null;
            OnLaid(made.alive);
            centre = made.alive.middle;
            drawn ??= new VillageCrowd(crowdLook, WholeLook, made.far, made.bakes, made.rows, made.alive.life.people);
            foreach (var b in bodiesNear.Values) b.Dispose();
            bodiesNear.Clear();
        }
        var cam = Camera.main;
        if (made == null || cam == null) return;
        var eye = cam.transform.position;
        float t = made.alive.SecondsAt(Hour(world));
        if (Away)
        {
            foreach (var b in bodiesNear.Values) b.Show(false);
            return;
        }
        Before(made.alive, t);
        bool gone = made.alive is HomeVillageAlive && NewHomeInPlay.HasLeft(HomeVillageData.Kept);
        if (!gone) made.sings?.Step(t);
        Everybody(eye, t);
        if (!gone) made.talk?.Step(t, eye, cam.transform.forward);
    }

    void Strikes(int person, in LiveNow n, Vector3 eye)
    {
        if (!n.seen || n.act == null || n.act.thing != PersonThing.Mallet) return;
        float was = struck.TryGetValue(person, out float then) ? then : float.MaxValue;
        struck[person] = n.actTime;
        if (ActsHeard.Strikes(n.act, was, n.actTime, out int nth)) HeardHere.Play(ActsHeard.Blow(seed, person, nth, n.at, n.Turned), eye);
    }

    void Everybody(Vector3 eye, float t)
    {
        var people = made.alive.life.people;
        now.Clear();
        metres.Clear();
        foreach (var p in people)
        {
            var n = made.talk != null ? made.talk.Now(p.index, t, eye) : made.alive.life.Now(p, made.sings != null ? made.sings.shown.Own(p.index, t) : t);
            if (made.sings != null) n = made.sings.Now(p.index, n, t);
            n = Stands(p.index, n);
            if (n.seen && !n.walks && Watches != null && Watches(made.alive, p.index) is { } watched) n.looks = watched;
            now.Add(n);
            float far = n.seen ? (n.at - eye).magnitude : float.PositiveInfinity;
            Strikes(p.index, n, eye);
            metres.Add(wasWhole.Contains(p.index) ? far - Lets : far);
        }
        var levels = LevelsOf(metres);
        shownWhole = shownBaked = shownPlain = 0;
        wasWhole.Clear();
        drawn.Begin();
        for (int i = 0; i < people.Count; i++)
        {
            bool near = now[i].seen && levels[i] == CrowdLevel.Whole;
            if (bodiesNear.TryGetValue(i, out var body)) body.Show(near);
            if (!now[i].seen || levels[i] == CrowdLevel.None) continue;
            bool hat = made.alive.hats[i] && t < made.alive.SecondsAt(17f);
            if (near)
            {
                shownWhole++;
                wasWhole.Add(people[i].index);
                if (body == null) bodiesNear[i] = body = new VillagerShown(transform, people[i], made.near[people[i].row.model], made.rows, made.acting, WholeLook, seed);
                body.Step(now[i], t, GameClock.Step, eye, hat, made.talk != null && made.talk.shown.Speaking(i, t) ? made.talk.shown.Voice(i, t) : made.sings != null ? made.sings.Voice(i, t) : Voice(i, t));
                made.talk?.MouthIs(i, body.Mouth);
                MouthIs(i, body.Mouth);
                drawn.Shadow(i, now[i], hat);
                drawn.Things(body.Now, body.Pose);
            }
            else if (levels[i] == CrowdLevel.Baked)
            {
                shownBaked++;
                drawn.Person(i, now[i], hat);
                if (now[i].act.thing != PersonThing.None && metres[i] < ThingsTo)
                {
                    if (!laid.TryGetValue(i, out var pose)) laid[i] = pose = new PersonPose(people[i].frame);
                    drawn.Things(now[i], made.acting.Lay(pose, now[i].act, now[i].actTime, now[i].seat));
                }
            }
            else
            {
                shownPlain++;
                drawn.Plain(i, now[i]);
            }
        }
        foreach (var post in made.stools) drawn.Stool(post);
        Also(drawn);
        drawn.Draw(gameObject.layer);
    }
}
