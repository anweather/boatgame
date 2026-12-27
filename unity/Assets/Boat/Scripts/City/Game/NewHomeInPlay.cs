using System.Globalization;
using System.Threading.Tasks;
using UnityEngine;

// The new home rising on the Evening Door in the sailing world (#1631, D8), behind -new-home with -evening-door-rock, off: its deeds (RisingDeeds) are kept by the machine that decides, told to the others whenever they change and every few seconds besides, and saved; everything else each machine works out for itself from them and the world's clock (VillageRising), so a post stands in the same place for everybody and a crew that stays away for a week finds a week's work done. The people come ashore when somebody says so (NewHomeKept.Land: whoever carries them there, or the Debug page); a log let go by the camp's stack is timber brought (Take). While the island is raised the village is drawn on it (NewHomeShown) with its people (NewHomePeople), and from the first fire on its smoke stands over the island, seen from as far as home's was. -new-home-day 14 begins with the village so many days ashore, and -new-home-bare with no timber brought.
public sealed class NewHomeInPlay : MonoBehaviour
{
    public const float LooksEvery = 0.5f, TellsEvery = 3f, StackWithin = 9f, StackUp = 3f, SmokeWithin = 16000f, CampPuffs = 4f, VillagePuffs = 6.5f, SmokeFromFire = 1.4f;
    public const string DayFlag = "-new-home-day", BareFlag = "-new-home-bare";
    public const int Rows = 460, LoadsBrought = 6, TimberALoad = 4;
    public static readonly int[] Days = { 0, 1, 3, 7, 14, 40 };
    public const float FirstEvening = 0.18f;

    public static NewHomeInPlay Instance { get; private set; }

    public NewHomeLaid Laid { get; private set; }
    public HomeVillagePlan LaidVillage => Laid.Plan.village;
    public RisingDeeds Deeds { get; private set; } = new();
    public VillageRising Rising { get; private set; }
    public NewHomeShown Shown { get; private set; }

    static bool bare;

    string arrived;
    bool changed;
    float nextLook, nextTell;
    Task<NewVillagePlan> laying;
    RaisedIsland raised;
    ParticleSystem smoke;
    bool smokeAtCamp;

    public static double FirstLanding => Instance != null ? Instance.Deeds.FirstLanding : double.PositiveInfinity;

    public static FireBy By => Instance != null ? Instance.Deeds.fireBy : FireBy.Nobody;

    public static double LitAt => Instance != null ? Instance.Deeds.fireAt : double.NaN;

    public static bool HasLeft(int hut) => Instance != null && Instance.Rising != null && Instance.Deeds.LandedAt(hut) <= GameClock.World;

    public static bool AllHaveLeft
    {
        get
        {
            for (int i = 0; i < HomeVillageData.Huts.Length; i++)
                if (i != HomeVillageData.Shed && !HasLeft(i)) return false;
            return true;
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (!NewHomeLaid.On || NewHomeLaid.Handed == null || Instance != null || Islands.Instance == null) return;
        var go = new GameObject("The new home");
        DontDestroyOnLoad(go);
        go.AddComponent<NewHomeInPlay>();
        MenuRows.Place(Rows, true, add =>
        {
            if (Instance == null || !Shared.Keeper) return;
            foreach (int day in Days)
            {
                int asked = day;
                add($"The new home, day {day}{(bare ? ", no timber brought" : ", timber brought")}", () => Instance.OnDay(asked, bare));
            }
            add(bare ? "The new home: bring timber" : "The new home: bring no timber", () => bare = !bare);
        });
    }

    void Awake()
    {
        Instance = this;
        Laid = NewHomeLaid.Handed;
        NewHomeKept.Text = () => Deeds.ashore.Count == 0 && Deeds.timber.Count == 0 ? "" : Deeds.Text;
        NewHomeKept.Told += Arrived;
        NewHomeKept.Lands += Land;
        Shared.SailAsked = TakesBack;
        NewHomeLaid.Now = () => Rising;
        laying = LowWork.OutOfSight(() => Laid.Plan);
    }

    void OnDestroy()
    {
        if (Instance != this) return;
        Instance = null;
        NewHomeKept.Told -= Arrived;
        NewHomeKept.Lands -= Land;
        Shared.SailAsked = null;
        NewHomeLaid.Now = null;
        Yards(0);
    }

    void Arrived(string text) => arrived = text;

    void Land(double world, int households)
    {
        if (!Shared.Keeper) return;
        Deeds.Land(world, households);
        changed = true;
        KeepSoon.Ask("the village come to its new home");
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "NEW HOME households {0} ashore at {1:0} s of the world's clock", households, world));
    }

    public void Lit(double world, FireBy by)
    {
        if (!Shared.Keeper) return;
        Deeds.Lights(world, by);
        changed = true;
    }

    public Vector3 Hearth => InTheWorld(Laid.Plan.camp.fire, Laid.Plan.village.Ground(Laid.Plan.camp.fire));

    void TakesBack(int mast)
    {
        if (!Shared.Keeper || Rising == null || !Rising.CanGoBack(mast) || !Deeds.TakeBack(GameClock.World, mast)) return;
        changed = true;
        Debug.Log($"NEW HOME her sail {mast} goes back to her; whoever lay under it goes under palm leaves");
    }

    bool sailPointed, sailWasClosed;

    void HandOnASail()
    {
        var me = Crews.Here;
        if (sailPointed && me != null) me.LooseAt = null;
        sailPointed = false;
        var cam = Camera.main;
        if (me == null || cam == null || Rising == null || Rising.BareYards == 0) return;
        bool closed = me.HandClosed;
        if (!me.Aboard && !me.Swimming && !me.Diving && !me.Hanging && me.HandsEmpty && me.LooseAt == null)
            for (int mast = 0; mast < VillageRising.Yards && !sailPointed; mast++)
            {
                if (!Rising.CanGoBack(mast)) continue;
                var sail = Laid.Plan.camp.sails.Find(s => Rising.Under(s.huts[0]) == Rising.SailOf(mast));
                var edge = sail.at + sail.Front * (sail.deep * 0.5f);
                var at = InTheWorld(edge, Laid.Plan.village.Ground(edge) + sail.high);
                if (!Pointing.AtPoint(cam.transform.position, cam.transform.forward, me.ArmsReach + SailReaches, at, SailReaches)) continue;
                me.LooseAt = at;
                sailPointed = true;
                if (!closed || sailWasClosed) continue;
                if (Shared.Crew) Shared.Send.SailTaken(mast);
                else TakesBack(mast);
            }
        sailWasClosed = closed;
    }

    public const float SailReaches = 1.1f;

    static RisingDeeds Told(double landed, bool none)
    {
        var d = new RisingDeeds().Land(landed);
        for (int k = 0; k < LoadsBrought && !none; k++) d.Bring(landed + (k + 1) * RisingSettings.Default.daySeconds, TimberALoad);
        return d;
    }

    public void OnDay(int day, bool none)
    {
        Deeds = Told(GameClock.World - (day + FirstEvening) * RisingSettings.Default.daySeconds, none);
        changed = true;
        if (AboardInPlay.Instance != null) AboardInPlay.Instance.AllHome(Deeds.FirstLanding);
        var cast = Castaway.Instance;
        if (cast != null && cast.CanSkip) cast.SkipTo(InTheWorld(OffTheLanding, 0f), Quaternion.Euler(0f, 90f, 0f), false);
        Debug.Log($"NEW HOME on day {day}{(none ? ", no timber brought" : "")}: {Deeds.Text}");
    }

    static readonly Vector2 OffTheLanding = EveningDoorIsle.Landing + new Vector2(-46f, -4f);

    static Vector3 InTheWorld(Vector2 local, float up) => new(EveningDoorPlace.Centre.x + local.x, up, EveningDoorPlace.Centre.y + local.y);

    void Start()
    {
        float day = CommandLine.Strength(CommandLine.Given, DayFlag, -1f);
        if (day < 0f || !Shared.Keeper) return;
        bare = CommandLine.Has(BareFlag);
        Deeds = Told(GameClock.World - (day + FirstEvening) * RisingSettings.Default.daySeconds, bare);
        changed = true;
    }

    void Update()
    {
        using var cost = Cost.Of("NewHomeInPlay.Update");
        if (laying != null)
        {
            if (!laying.IsCompleted) return;
            if (laying.IsFaulted)
            {
                Debug.LogException(laying.Exception);
                enabled = false;
                return;
            }
            laying = null;
        }
        Hears();
        HandOnASail();
        if (Shown != null) Shown.ShowAll(Islands.Instance != null && raised != null && Islands.Instance.ShowsNear(raised.plan));
        if (!GameClock.Reached(nextLook)) return;
        nextLook = GameClock.Next(LooksEvery);
        if (Shared.Keeper) Take();
        Tells();
        double now = GameClock.World;
        Rising = double.IsInfinity(Deeds.FirstLanding) || Deeds.FirstLanding > now ? null : VillageRising.At(now, Deeds, null, Laid.Plan.places);
        NewHomeKept.Where = Rising is { FireLit: true } ? NewHomeKept.Where ?? new NewHomeAt(EveningDoorPlace.Centre + Laid.Plan.village.site.middle, EveningDoorPlace.Centre + EveningDoorIsle.Landing) : null;
        Drawn();
        Smokes();
        Yards(Rising?.BareYards ?? 0);
    }

    static bool Awaited => AboardInPlay.Instance != null && AboardInPlay.Instance.ComingAshore;

    static void Yards(int bare)
    {
        var ship = CityBoats.Ship;
        if (ship == null) return;
        var at = ship.transform.position;
        ship.bareYards = EveningDoorPlace.Off(World.Of(new Vector2(at.x, at.z))) < EveningDoorPlace.Half ? bare : 0;
    }

    void Hears()
    {
        if (NewHomeKept.Loaded != null)
        {
            string loaded = NewHomeKept.Loaded;
            NewHomeKept.Loaded = null;
            if (!RisingDeeds.TryRead(loaded, out var read)) Debug.Log("SAVE the new home's deeds would not read: nobody has landed there");
            Deeds = read;
            changed = true;
        }
        if (arrived == null) return;
        if (!Shared.Keeper && arrived != Deeds.Text && RisingDeeds.TryRead(arrived, out var told)) Deeds = told;
        arrived = null;
    }

    void Tells()
    {
        if (!Shared.Keeper || !Shared.Together || !changed && !GameClock.Reached(nextTell)) return;
        changed = false;
        nextTell = GameClock.Next(TellsEvery);
        Shared.Send.NewHomeText(Deeds.Text);
    }

    void Take()
    {
        var things = LooseThings.Instance;
        if (things == null || Rising == null) return;
        var stack = InTheWorld(Laid.Plan.camp.timber, Laid.Plan.village.Ground(Laid.Plan.camp.timber));
        for (int i = things.All.Count - 1; i >= 0; i--)
        {
            var x = things.All[i];
            if (x == null || !x.IsTimber || x.State != LooseState.Free) continue;
            var off = x.transform.position - stack;
            if (new Vector2(off.x, off.z).sqrMagnitude > StackWithin * StackWithin || Mathf.Abs(off.y) > StackUp || !x.Body.isKinematic && x.Body.linearVelocity.sqrMagnitude > 0.04f) continue;
            things.Remove(x);
            Deeds.Bring(GameClock.World, 1);
            changed = true;
            Debug.Log($"NEW HOME a log laid on the stack: {Deeds.timber.Count} loads brought");
        }
    }

    void Drawn()
    {
        var isles = Islands.Instance;
        bool here = false;
        if (isles != null)
            foreach (var b in isles.Raised)
                if (b.root != null && (b.plan.centre - EveningDoorPlace.Centre).sqrMagnitude < 1f && b.plan.made != null)
                {
                    here = true;
                    raised = b;
                }
        if (Shown != null && (!here || Rising == null && !Awaited))
        {
            Destroy(Shown.gameObject);
            Shown = null;
        }
        if (!here || Rising == null && !Awaited || Shown != null) return;
        var go = new GameObject("The new village");
        go.transform.SetParent(transform, false);
        go.transform.position = InTheWorld(Vector2.zero, 0f);
        Shown = go.AddComponent<NewHomeShown>();
        VillagePeople bodies = null;
        foreach (var p in FindObjectsByType<VillagePeople>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (p.GetType() == typeof(VillagePeople)) bodies = p;
        if (bodies == null) Debug.LogWarning("NEW HOME no people's files in this scene: it rises with nobody seen at it");
        Shown.Begin(this, bodies);
        Shown.ShowAll(false);
    }

    void Smokes()
    {
        var home = Village.Instance;
        var cam = Camera.main;
        bool wanted = home != null && cam != null && Rising != null && (Rising.SmokeOverTheCamp || Rising.SmokeOverTheVillage) && World.Distance(new Vector2(cam.transform.position.x, cam.transform.position.z), EveningDoorPlace.Centre) < SmokeWithin;
        bool camp = Rising is { SmokeOverTheCamp: true };
        if (smoke != null && (!wanted || camp != smokeAtCamp))
        {
            if (home != null) home.NoSmoke(smoke);
            else Destroy(smoke.gameObject);
            smoke = null;
        }
        if (!wanted || smoke != null) return;
        smokeAtCamp = camp;
        var plan = Laid.Plan;
        var fire = camp ? plan.camp.fire : plan.village.site.middle;
        smoke = home.SmokeOver(transform, InTheWorld(fire, plan.village.Ground(fire) + SmokeFromFire), camp ? CampPuffs : VillagePuffs);
    }
}
