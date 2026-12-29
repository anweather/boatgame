using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

// Any place of the list in the played world (-town <place>; without it nothing here runs): the place read from its file beside the game (TownKept, Towns/<place>.town, written by the core's town-keep) on the workers before the scene loads, its isle handed to the islands' plan (TownSpots; the home village, on the home island, has its own switch, -home-village-made), the town laid on it once it is raised and somebody is near and given back once everybody is far (TownLaid, CityNear), lit by the world's hour, walked as a town (TownWalk) and whoever falls through its ground set back on it, and a row on the Debug page that puts one on its quay; -town-start begins the game there with the raft made fast. The town in the caps' own way (-cap-town, CapTownInWorld) comes first where both are asked for.
public sealed class TownInWorld : MonoBehaviour
{
    public const string Flag = StartPlace.Town, StartFlag = StartPlace.TownFlag, StormFlag = "-town-storm", KeptIn = "Towns", Kind = ".town";
    public const int Rows = 151;
    public const float LaysMs = 3.5f, HurriesMs = 28f, LitEvery = 0.12f;

    public static TownInWorld Instance { get; private set; }

    public static string Asked => CommandLine.Has(StartPlace.Caps) ? null : After(Flag);

    public static string After(string flag)
    {
        var given = CommandLine.Given;
        int i = System.Array.IndexOf(given, flag);
        return i >= 0 && i + 1 < given.Length ? given[i + 1] : null;
    }

    public static bool StartsHere => Asked != null && CommandLine.Has(StartFlag);

    sealed class Opened
    {
        public TownKept town;
        public TownFolkMade[][] folk;
        public Vector3 corner;
        public IMadeGround isle;
        public MadePlace place;
        public TownLift.Shapes lift;
        public TownTold told;
        public Folk talk;
        public WayUpInPlay.Opened wayUp;
        public KitMesh[] wings;
        public System.Func<Task<Opened>> again;

        public Opened Light()
        {
            town.WithoutItsShapes();
            folk = System.Array.Empty<TownFolkMade[]>();
            return this;
        }
    }

    static Task<Opened> opening;
    static string called;
    static bool overTheCloud;
    static Vector2 middle;
    static Task<MountainCloud> mountain;

    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    TownStart start;
    TownLand land;
    IMadeGround isle;
    readonly CityNear near = new();
    RopeInPlay rope;
    float[] ropeKept;
    TownHandsInWorld hands;
    bool stale = !StartsHere;
    Task<Opened> again;
    TownLaid laid;
    IEnumerator<int> laying;
    OverTheEdge edge;
    TownLift lift;
    TownHeard heard;
    TownTalkInPlay talk;
    WayUpInPlay wayUp;
    WingsInPlay wings;
    float nextLit, laidFrom;
    OpeningVeil veil;

    public static IReadOnlyList<TownPerson> Folk(float hour) => opening.Result.town.folk[(int)TownHours.FolkAt(hour)];

    public bool Laid => laid != null && laid.Done;
    public bool Arriving { get; private set; }
    public Vector3 Corner => transform.position;
    public TownStart Begins => start;
    public IEnumerable<Vector3> Eyes => start.eyes.Select(e => Corner + e).Concat(TownUpon.Eyes);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void HandIn()
    {
        opening = null;
        if (Asked is not { } key) return;
        if (TownSpots.Of(key) is not { } spot)
        {
            Debug.LogError($"TOWN no isle for {key} in TownSpots (the home village has its own switch, -home-village-made)");
            return;
        }
        string file = Path.GetFullPath(Path.Combine(Application.dataPath, "..", KeptIn, key + Kind));
        if (!File.Exists(file))
        {
            Debug.LogError($"TOWN no file {file}: write it with the core's town-keep {key}");
            return;
        }
        called = TownTalkInPlay.Told(key)?.name is { } name ? name.StartsWith("the ") ? name.Substring(4) : name : key.Replace('-', ' ');
        var seat = spot.key == PeakHanging.Key && SpireSwitch.On ? SpireIslesHanded.Current?.Nearest(GroundHere.Seed, SpireSize.Great, World.HomeCentre) : null;
        if (seat != null) spot = seat.Seats(spot);
        var up = WayUpInPlay.Open(k => Path.Combine(Path.GetDirectoryName(file), k + Kind));
        opening = LowWork.Run(() => StartsHere ? Open(file, spot, up, seat) : Open(file, spot, up, seat).Light());
        TownUpon.HandIn(key, Path.GetDirectoryName(file), StartsHere);
        overTheCloud = spot.OverTheCloud;
        middle = spot.centre;
        mountain = seat != null ? LowWork.Run(() => SeaStarts.CloudOver(seat)) : PlaceRocks.Mountain(spot) is { } m ? LowWork.Run(() => MountainCloud.Of(spot.centre + m.off, m.reach, m.high)) : null;
        if (mountain != null || StartsHere) Sky.Waking = SkyWakes;
        if (StartsHere)
        {
            StartPlace.Eye = spot.centre;
            StartPlace.FairHeld = true;
        }
        if (seat == null)
        {
            IslandWorld.Current.StandTown(spot, opening.Result.isle);
            RockHanded.HandIn(PlaceRocks.Handed(spot, opening.Result.isle));
        }
        if (StartsHere) TownLaid.CookAhead(opening.Result.town);
        MenuRows.Place(Rows, true, add =>
        {
            if (Instance != null && QuayStart.MayGo) add("Go to the " + called, () => Instance.StartCoroutine(Instance.ToTheQuay()));
        });
    }

    static Opened Open(string file, TownSpot spot, WayUpInPlay.Opened up, SpireIslesHanded.Isle seat)
    {
        var town = TownKept.Read(file, () => GameClock.WorkerSeconds, TownHandsInWorld.On);
        var place = PlaceList.All.First(p => p.key == town.key);
        var told = TownTalkInPlay.On ? TownTalkInPlay.Told(town.key) : null;
        var corner = spot.CornerAt(town.land.sea);
        return new Opened
        {
            town = town, folk = TownTold.Hours(told, town.folk).Select(f => TownFolkMade.Parted(place, RopeInPlay.On ? PeakTold.ClearOfTheRope(f) : f, told != null, HandsOpened.In(FarTown.Peak, told))).ToArray(), corner = corner, isle = seat != null ? seat.Ground : new TownIsle(town.land), place = place, lift = TownLift.Shapes.Of(place),
            told = told, talk = TownTalking.PeopleOf(told, corner, town.folk), wayUp = up,
            wings = place.wings != null ? WingsDrawn.Shapes() : null, again = () => LowWork.Run(() => Open(file, spot, up, seat)),
        };
    }

    public static readonly WeatherCells.Local CloudUnderOne = new() { humidity = 0.6f, overcast = 0.95f, cirrus = 0.55f };

    static void SkyWakes(Sky sky)
    {
        if (mountain != null) sky.Raise(mountain.Result);
        if (StartsHere) HoldTheEvening(sky);
    }

    static (float km, float bearing, float size)? StormAsked()
    {
        var said = After(StormFlag)?.Split('@', ':') ?? new string[0];
        float Of(int k) => float.Parse(said[k], CultureInfo.InvariantCulture);
        return said.Length == 3 ? (Of(0), Of(1), Of(2)) : null;
    }

    static TalkSign? SignHeld() => !StartsHere ? null : StormAsked() != null ? TalkSign.Storm : TalkSign.Fair;

    static void HoldTheEvening(Sky sky)
    {
        int seed = sky.seed;
        var weather = overTheCloud ? CloudUnderOne : QuayStart.FairEvening;
        if (StormAsked() is { } storm)
        {
            float b = storm.bearing * Mathf.Deg2Rad;
            var from = middle + new Vector2(Mathf.Sin(b), Mathf.Cos(b)) * (storm.km * 1000f);
            sky.held = (at, into) =>
            {
                WeatherCells.Hold(seed, at, weather, into);
                Storms.Hold(seed, from, storm.size, into);
            };
            sky.driveSea = false;
            return;
        }
        QuayStart.Hold(sky, weather);
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (opening == null) return;
        SceneManager.sceneLoaded -= Loaded;
        SceneManager.sceneLoaded += Loaded;
        Loaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    static void Loaded(Scene scene, LoadSceneMode mode)
    {
        if (Instance != null || GroundHere.Now == null) return;
        var go = new GameObject("The town: " + called);
        SceneManager.MoveGameObjectToScene(go, scene);
        go.AddComponent<TownInWorld>();
    }

    void Awake()
    {
        Instance = this;
        useGUILayout = false;
        var o = opening.Result;
        transform.position = o.corner;
        (start, land, isle) = (WayUpInPlay.Begins(RopeInPlay.Begins(o.town.start), o.wayUp), o.town.land, o.isle);
        Arriving = StartsHere;
        veil = new OpeningVeil(Arriving);
        edge = new OverTheEdge(o.place.lostUnder);
        if (o.wayUp != null) wayUp = WayUpInPlay.Begin(transform, o.place, o.wayUp);
        else if (o.lift != null)
        {
            lift = new GameObject("The lift").AddComponent<TownLift>();
            lift.transform.SetParent(transform, false);
            lift.Begin(o.lift);
            FairPlace.Knows(Fair);
        }
        TownUpon.Begin(transform);
        if (o.wings != null) (wings = gameObject.AddComponent<WingsInPlay>()).Begin(o.place.wings, PlaceRocks.Mountain(TownSpots.Of(o.place.key).Value), middle, land.size * 0.5f, o.wings);
        TownWalk.Here = InTown;
        TownWalk.Ground = at => land.Height(at.x - Corner.x, at.z - Corner.z) + Corner.y;
        heard = TownInEarshot.Of(o.place.key, Corner, o.town.lamps.rooms, lift);
        if (wayUp != null) wayUp.Walked();
    }

    void OnDestroy()
    {
        if (Instance != this) return;
        Instance = null;
        (TownWalk.Here, TownWalk.Ground) = (null, null);
        FairPlace.Forgets(Fair);
        if (Sounds.LandBetween == LandBetween) Sounds.LandBetween = null;
        TownInEarshot.Gone(heard);
    }

    Vector3? Fair(int who, Vector3 feet) => opening.Result.lift.lift.OnItsWay(feet - Corner) ? Corner + start.stand : null;

    static float LandBetween(Vector3 ear, Vector3 from) => InTown(ear) ? Instance.land.LandBetween(ear - Instance.Corner, from - Instance.Corner, Sounds.ShelterStep) : 0f;

    const float Grey = 0.62f, Under = 1.2f, OnIt = 0.3f, Dry = 0.6f, LooksEvery = 0.25f;
    Vector3 lastStood;
    float nextFooting;

    void Footing()
    {
        nextFooting = GameClock.Next(LooksEvery);
        var s = Crews.Here;
        if (s == null || WingHeld.Aloft || !InTown(s.transform.position)) return;
        Sounds.LandBetween ??= LandBetween;
        if (s.Aboard) return;
        var at = s.transform.position - Corner;
        float ground = land.Height(at.x, at.z);
        if (at.y > ground - OnIt) lastStood = at;
        if (ground < land.sea + Dry || at.y > ground - Under) return;
        var back = (lastStood - at).sqrMagnitude < 900f && lastStood != Vector3.zero ? lastStood : new Vector3(at.x, ground, at.z);
        s.Strand(Corner + back + Vector3.up * 0.1f, s.Yaw);
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "TOWN put back on the ground from under it at {0:0.0} {1:0.0} {2:0.0}", at.x, at.y, at.z));
    }

    void Edge()
    {
        if (WingHeld.Aloft || wings != null && wings.Falls) return;
        var s = Crews.Here;
        if (s != null && !Arriving) TownUpon.Edge(s);
        if (s == null || Arriving || lift != null && lift.Bears(s.transform.position) || wayUp != null && !edge.Falls && wayUp.Bears(s.transform.position) || !edge.Falls && (s.Aboard || !Laid || !InTown(s.transform.position))) return;
        if (!edge.Step(s.transform.position.y - Corner.y, GameClock.FrameTookSeconds)) return;
        s.Strand(Corner + start.stand, start.yaw);
        if (talk != null) talk.Fell();
        Debug.Log("TOWN set back where one begins from over the edge");
    }

    static bool InTown(Vector3 at)
    {
        if (Instance == null || Instance.laid == null) return false;
        if (TownUpon.Holds(at)) return true;
        var from = at - Instance.Corner;
        return Instance.land.Within(from.x, from.z) > 0f;
    }

    void OnGUI()
    {
        using var cost = Cost.Of("TownInWorld.OnGUI");
        if (!edge.Falls && !TownUpon.Falls && (wings == null || !wings.Falls)) veil.Draw(called);
        else if (Event.current.type == EventType.Repaint) OpeningVeil.Cover(new Color(Grey, Grey, Grey * 1.04f, Mathf.Max(veil.Dark, Mathf.Max(edge.Dark, Mathf.Max(TownUpon.Dark, wings != null ? wings.Dark : 0f)))));
    }

    IEnumerator Start()
    {
        if (!StartsHere) yield break;
        Arriving = true;
        float hour = Pace.Settings.startHour;
        while (Crews.Here == null || !SeaInScene.Handed.Here) yield return null;
        SeaInScene.Handed.InScene.weather = QuayStart.QuietSea;
        yield return Standing();
        StartPlace.Eye = null;
        if (lift != null && !RopeInPlay.BeginsThere && TownUpon.Stand(Corner) == null) lift.Take(Crews.Here);
        QuayStart.Moor(transform, start.post, start.berth, start.berthYaw);
        if (theSky.Here) theSky.ShiftHour(QuayStart.HoursTo(hour, theSky.Hour));
    }

    public IEnumerator ToTheQuay()
    {
        if (!QuayStart.Goes) yield break;
        yield return Standing();
        QuayStart.Moor(transform, start.post, start.berth, start.berthYaw);
    }

    IEnumerator Standing()
    {
        Arriving = true;
        var (stand, yaw) = StartsHere && TownUpon.Stand(Corner) is { } upon ? upon : (Corner + start.stand, start.yaw);
        yield return QuayStart.Stand(stand, yaw, () => Laid && TownUpon.Laid, "TOWN");
        Arriving = false;
    }

    bool Raised()
    {
        if (Islands.Instance == null) return false;
        foreach (var b in Islands.Instance.Raised)
            if (b.plan.made == isle) return b.Stands;
        return false;
    }

    void Update()
    {
        using var cost = Cost.Of("TownInWorld.Update");
        veil.Step(Arriving);
        Edge();
        var eye = Camera.main;
        if (eye == null) return;
        var at = eye.transform.position;
        if (!near.Step(Corner, at, Arriving))
        {
            if (laid != null) LetGo();
            RopeForAFriend();
            return;
        }
        if (laid == null)
        {
            if (!Raised())
            {
                RopeForAFriend();
                return;
            }
            if (stale && !ReadAgain()) return;
            var o = opening.Result;
            Debug.Log("TOWN read: " + o.town.took);
            laidFrom = GameClock.RealFrameTime;
            laid = new GameObject("Laid").AddComponent<TownLaid>();
            laid.colours = o.place.colours;
            laid.transform.SetParent(transform, false);
            laying = laid.Laying(o.town, o.folk, at, o.told?.ids).GetEnumerator();
            if (wayUp != null) wayUp.Stands(laid);
        }
        if (laying != null) Lay();
        else TownUpon.Lay(at, GameClock.WorkerSeconds + (Arriving ? HurriesMs : LaysMs) * 0.001);
        laid.Cooked();
        laid.Round(at);
        if (talk != null && lift != null && lift.Rides) talk.Rode();
        if (GameClock.Reached(nextLit)) Light(at);
        if (Laid && GameClock.Reached(nextFooting)) Footing();
        KitLevels.FollowTheView();
    }

    void LetGo()
    {
        Destroy(laid.gameObject);
        opening.Result.Light();
        if (talk != null) Destroy(talk.gameObject);
        if (hands != null) Destroy(hands);
        TownUpon.LetGo();
        if (wayUp != null) wayUp.LetGo();
        (laid, laying, talk, hands, stale) = (null, null, null, null, true);
        Debug.Log("TOWN let go: everybody is far from it");
    }

    void RopeForAFriend()
    {
        if (Shared.Together && Shared.Keeper && AFriendIsThere()) Ropes();
        else if (rope != null)
        {
            ropeKept = rope.Keeping.Told();
            Destroy(rope.gameObject);
            rope = null;
        }
    }

    void Ropes()
    {
        if (rope == null && RopeInPlay.On) rope = RopeInPlay.Begin(transform, ropeKept);
    }

    bool AFriendIsThere()
    {
        foreach (var c in Crews.Shared)
            if (Crews.Alive(c) && c.IsSpawned && !c.IsOwner && c.Deck == null && land.Within(c.Feet.x - Corner.x, c.Feet.z - Corner.z) > 0f) return true;
        return false;
    }

    bool ReadAgain()
    {
        again ??= opening.Result.again();
        if (!again.IsCompleted) return false;
        (opening, again, stale) = (again, null, false);
        return true;
    }

    void Lay()
    {
        double until = GameClock.WorkerSeconds + (Arriving ? HurriesMs : LaysMs) * 0.001;
        while (GameClock.WorkerSeconds < until)
        {
            if (laying.MoveNext())
            {
                if (laying.Current == 6) return;
                continue;
            }
            laying = null;
            Ropes();
            if (opening.Result is { told: { } told } o) talk = TownTalkInPlay.Begin(transform, told, o.talk, () => laid != null ? laid.Folk : null, SignHeld);
            if (TownHandsInWorld.On) (hands = gameObject.AddComponent<TownHandsInWorld>()).Begin(opening.Result.town, laid);
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "TOWN laid in {0:0.0} s, {1} solids", GameClock.RealFrameTime - laidFrom, laid.Solids));
            return;
        }
    }

    void Light(Vector3 at)
    {
        nextLit = GameClock.Next(LitEvery);
        float hour = theSky.Here ? theSky.Hour : 12f;
        var burns = TownHours.At(hour);
        laid.At(opening.Result.told?.day is { } day ? day.PartAt(hour) : (int)TownHours.FolkAt(hour));
        TownUpon.At((int)TownHours.FolkAt(hour));
        CanopyLight.Burn(wayUp == null ? burns.lamps : wayUp.Burns(burns.lamps), burns.small, TownDaylight.Now() * burns.windows, burns.bounce);
        if (wayUp == null || !wayUp.Elsewhere) TownUpon.Shining(laid, at).Lit(at, burns.fire, burns.lamp);
    }
}
