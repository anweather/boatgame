using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// The crew's ship growing on the slip of the great city that builds her, and her launch, in play (-ship-on-the-slip with -ship-made, #1655). In a city that builds ships the kit's own yard is cleared (KitBuildings.YardCleared) and this one laid in its plot: the plain half says all of it (SlipLie where, SlipDays what stands by the world's clock and her story, SlipSeen what may change while somebody looks, SlipLaid her meshes on a worker, SlipWalk what a body meets, SlipFolk who is at work, SlipWords what the wright says); here the meshes are put up a few a frame behind the old ones and swapped at once, a plank goes on under the eyes of those who stay, a tally is cut when a piece is paid. The coins laid on the bench are the trade's (Bench, CrewAsks.bench); here they are only shown and answered. Whole, by day, a hand raised near her or on her deck launches her: the machine the city stands on tells how she lies (SlipTold), the keeper, wherever it is, sees the hand and writes the moment and where she comes to rest into her story, and every machine plays the same launch from it: props, rollers, cradle, the waves in the sea (LaunchRing); the ship herself is the crew's own boat, held to the launch's way by the machine that runs her (BoatAfloat.Carried), and whoever stood on her decks is taken aboard and rides down. Then she lies made fast to a post at the slip's side, and the wright holds out the last wedge for a hand to take.
public sealed class SlipInPlay : MonoBehaviour
{
    public const float LooksEvery = 0.4f, RaisedWithin = 45f, SpeaksWithin = 9f, WedgeAfter = 48f, PostOut = 9.2f;
    public const int SkinsAFrame = 6, PostNumber = Bollard.FirstNumbered + 1655;

    static readonly System.Globalization.CultureInfo Inv = System.Globalization.CultureInfo.InvariantCulture;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void ClearYards() => KitBuildings.YardCleared = SlipLaid.On;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (!SlipLaid.On) return;
        var go = new GameObject("The ship on the slip");
        DontDestroyOnLoad(go);
        go.AddComponent<SlipInPlay>();
        FrameShare.Now.Join(Share);
    }

    const string Share = "SlipInPlay.Lay";

    sealed class Figure
    {
        public Transform at;
        public MeshFilter shape;
    }

    sealed class Launching
    {
        public SlipLaunch way;
        public double began;
        public Transform root, cradle;
        public Transform[] props, rollers;
        public bool carrying, boarded, over;
        public double lastSeen;
        public ShipDress whole;
        public LaunchRing[] rings;
    }

    CityScene at;
    SlipLie lie;
    Transform root, frame, shown, coming, tallies, folk, wedge;
    Bollard post;
    SlipTold told;
    const int OwedUnknown = -1;
    int coinsShown, laidWas, owedWas = OwedUnknown;
    SlipSeen seen;
    ShipDress dress, dressing;
    string wants = "", laid = "";
    Task<List<(string name, KitMesh.Skin skin)>> making;
    readonly Queue<(string name, KitMesh.Skin skin)> laying = new();
    readonly List<Figure> figures = new();
    Material[] looks;
    float nextLook, nextFar, nextFolk, cutFrom = -1f, goesFrom = -1f, tallyShown = -1f;
    Transform goesOn;
    ShipStage goesStage;
    float goesSide;
    int paidShown = -1;
    Launching launching;
    WordsShown words;
    TalkShown.Spoken said;
    Person wright;
    readonly HashSet<string> spoken = new();
    readonly List<(TalkShown.Spoken, float)> speaking = new();

    static CityScene Here => CitiesInWorld.Instance != null && CitiesInWorld.Instance.Laid != null && CitiesInWorld.Instance.Laid.Laid ? CitiesInWorld.Instance.Laid : null;

    static Boat Ship => OwnRafts.Instance != null ? OwnRafts.Instance.ship : null;

    static ShipStory Story => OwnRafts.Instance != null ? OwnRafts.Instance.Story : null;

    static float Hour => CityFaces.Hour;

    static bool Builds(CityScene city)
    {
        var theme = CityThemes.Find(city.theme);
        return theme != null && theme.buildsShips && city.Plan.slip != null && !city.Plan.slip.afloat;
    }

    void Update()
    {
        using var cost = Cost.Of("SlipInPlay.Update");
        var city = Here;
        var story = Story;
        if (city != at) Leave();
        double now = GameClock.World;
        if (Shared.Keeper && story != null && (city == null || city.theme != CrewBook.Here.YardTheme)) FromAfar(story, now);
        if (city == null || story == null || !Builds(city)) return;
        if (at == null) Come(city);
        Lay();
        if (GameClock.Reached(nextLook))
        {
            nextLook = GameClock.Next(LooksEvery);
            Look(story, now);
        }
        Tallies(story);
        GoesOn();
        if (launching != null) Goes(story, now);
        Folk(now);
        Speak();
    }

    void OnDestroy() => Leave();

    void Come(CityScene city)
    {
        at = city;
        var slip = city.Plan.slip;
        lie = SlipLie.InAYard(slip.headHeight, CityYard.GradeOf(slip.headHeight, slip.yard.depth), slip.yard.depth, -slip.footHeight);
        var middle = slip.head + slip.along.normalized * SlipLie.Middle;
        root = KitDrawn.Root(city.transform, "The slip");
        root.SetPositionAndRotation(city.World(new Vector3(middle.x, 0f, middle.y)), Quaternion.LookRotation(new Vector3(-slip.along.x, 0f, -slip.along.y), Vector3.up));
        frame = KitDrawn.Root(root, "In her own frame");
        frame.SetLocalPositionAndRotation(lie.World(Vector3.zero), lie.Turn);
        folk = KitDrawn.Root(frame, "The yard's people");
        told = new SlipTold(slip.headHeight, CityYard.GradeOf(slip.headHeight, slip.yard.depth), slip.yard.depth, -slip.footHeight, root.position, root.eulerAngles.y);
        Post();
    }

    void Leave()
    {
        if (launching is { over: false, carrying: true } && Ship is { } ship && !ship.remote && Story is { } story)
        {
            ship.Afloat.Carried = null;
            OwnRafts.Instance.Lay(ship, story.RestsAt, Quaternion.Euler(0f, story.RestsTurn, 0f));
        }
        EndLaunch();
        if (root != null) Destroy(root.gameObject);
        root = frame = shown = coming = tallies = folk = goesOn = wedge = null;
        told = null;
        coinsShown = laidWas = 0;
        owedWas = OwedUnknown;
        at = null;
        post = null;
        making = null;
        laying.Clear();
        figures.Clear();
        wants = laid = "";
        seen = default;
        paidShown = -1;
        tallyShown = cutFrom = goesFrom = -1f;
        said = null;
        words?.Dispose();
        words = null;
        spoken.Clear();
    }

    void Post()
    {
        float z = -12f, y = Mathf.Max(lie.Ground(z), CityPlans.Freeboard);
        var go = new GameObject("The post at the slip's side");
        go.SetActive(false);
        go.transform.SetParent(root, false);
        go.transform.localPosition = new Vector3(PostOut, y, z);
        post = go.AddComponent<Bollard>();
        post.numbered = PostNumber;
        post.above = CitiesInWorld.PostHead;
        go.SetActive(true);
        BuildingKit.Post(go.transform, go.transform.position - Vector3.up * 0.3f, go.transform.position + Vector3.up * CitiesInWorld.PostHead, 0.24f);
    }

    static bool SomebodySees(Vector3 her)
    {
        var cam = Camera.main;
        if (cam != null && SlipGrowth.Sees(cam.transform.position, cam.transform.forward, her)) return true;
        foreach (var c in Crews.Shared)
            if (Crews.Alive(c) && c.IsSpawned && !c.IsOwner && SlipGrowth.Sees(c.Eyes, Quaternion.Euler(0f, c.LookYaw, 0f) * Vector3.forward, her)) return true;
        return false;
    }

    void Look(ShipStory story, double now)
    {
        bool mine = Mine;
        if (mine) Shared.TellPlace(SlipTold.Key(Seed), told.Text());
        if (launching == null && story.Launched && mine && now - story.LaunchedAt < SlipLaunch.Lasts) StartLaunch(story);
        if (launching != null)
        {
            if (launching.over && Forgotten(now)) EndLaunch();
            else Wants(launching.whole, launching.carrying);
            Moments(story, default, now);
            return;
        }
        var days = new SlipDays(mine && !story.Launched ? Paid : Nothing, now);
        bool watched = SomebodySees(frame.position);
        int more = seen.more;
        seen.Look(ShipStory.StageOf(days.standing), DoneOf(days), watched, now, days.building, days.Unlaid, GreyedOf(days, now));
        var next = SlipGrowth.Dress(story, seen);
        if (seen.more > more) PutOn(next);
        else if (goesFrom < 0f) Wants(next, false);
        if (Shared.Keeper && mine && told.Launches(story, days.Whole && seen.stage == ShipStage.SailsAndName && !seen.unlaid, Hour, now, GameClock.Time, Raised())) Launched(story, now);
        Moments(story, days, now);
    }

    static int DoneOf(SlipDays days) => days.building && !days.Unlaid ? SlipGrowth.DoneAt(days.rising) : 0;

    static int GreyedOf(SlipDays days, double now) => days.building || days.Unlaid ? 0 : SlipGrowth.Greyed(now - days.lastWork, days.Whole);

    static readonly List<double> Nothing = new();

    static List<double> Paid => CrewBook.Here.Yard?.paidAt ?? Nothing;

    bool Mine => at.theme == CrewBook.Here.YardTheme;

    bool Forgotten(double now)
    {
        if (SomebodySees(frame.position)) launching.lastSeen = now;
        return now - launching.lastSeen > SlipGrowth.UnseenFor;
    }

    void Moments(ShipStory story, SlipDays days, double now)
    {
        if (story.Launched && (launching == null || launching.over)) Moor(story, false);
        Wedge(story, now);
        Pays();
        Says(story, days);
    }

    void Wants(ShipDress next, bool launch)
    {
        wants = string.Join(" ", next.unlaid ? "none" : next.stage.ToString(), next.done, next.more, next.greyed, next.name, launch);
        dressing = next;
        if (making != null || laying.Count > 0 || wants == laid) return;
        laid = wants;
        dress = next;
        var here = lie;
        coming = KitDrawn.Root(frame, "The yard and all of her, " + laid);
        coming.gameObject.SetActive(false);
        Solids(coming, next, launch);
        making = Task.Run(() =>
        {
            var made = new SlipLaid(next, here, launch);
            var all = new List<(string, KitMesh.Skin)>();
            foreach (var (name, mesh) in new[] { ("The yard", made.yard), ("Her", made.ship), ("Her rooms", made.rooms) })
                foreach (var k in mesh.skins) all.Add((name, k));
            return all;
        });
        Debug.Log(string.Format(Inv, "SLIP {0} at {1}: {2}", at.Plan.name, World.Of(new Vector2(root.position.x, root.position.z)), laid));
    }

    static void Solids(Transform under, ShipDress d, bool launch)
    {
        foreach (var s in SlipWalk.Of(d, launch))
        {
            var go = new GameObject(s.name);
            go.transform.SetParent(under, false);
            go.transform.SetLocalPositionAndRotation(s.at, s.turn);
            go.AddComponent<BoxCollider>().size = s.size;
        }
    }

    void Lay()
    {
        if (making is { IsCompleted: true })
        {
            var done = making;
            making = null;
            if (done.IsFaulted) Debug.LogException(done.Exception);
            else foreach (var k in done.Result) laying.Enqueue(k);
            if (laying.Count == 0) Swap();
        }
        if (laying.Count == 0 || coming == null || !FrameShare.Now.Begin(Share, GameClock.Frame, GameClock.WorkerSeconds)) return;
        for (int n = 0; n < SkinsAFrame && laying.Count > 0 && FrameShare.Now.Left(GameClock.WorkerSeconds); n++)
        {
            var (name, skin) = laying.Dequeue();
            var drawn = KitDrawn.Skin(coming, name, skin, false);
            if (drawn != null && name == "Her rooms") drawn.renderingLayerMask = ShipMadeShown.InARoom;
        }
        FrameShare.Now.End(GameClock.WorkerSeconds);
        if (laying.Count == 0) Swap();
    }

    void Swap()
    {
        if (coming == null) return;
        coming.gameObject.SetActive(true);
        if (shown != null) Destroy(shown.gameObject);
        shown = coming;
        coming = null;
        if (goesOn != null) Destroy(goesOn.gameObject);
        goesOn = null;
    }

    static Transform Put(Transform under, string name, KitMesh mesh)
    {
        var t = KitDrawn.Root(under, name);
        foreach (var k in mesh.skins) KitDrawn.Skin(t, name, k, false);
        return t;
    }

    void PutOn(ShipDress next)
    {
        if (goesOn != null || next.unlaid) return;
        goesStage = next.stage;
        if (goesStage == ShipStage.Keel)
        {
            int n = Mathf.Clamp(SlipGrowth.FramesUp(next) - 1, 0, SlipGrowth.Frames.Length - 1);
            goesSide = 0f;
            goesOn = Put(frame, "A frame goes up", SlipLaid.FrameNumbered(n));
        }
        else
        {
            int n = Mathf.Clamp(SlipGrowth.PlanksOn(next) - 1, 0, SlipGrowth.Planks.Length - 1);
            goesSide = SlipGrowth.Planks[n].side;
            goesOn = Put(frame, "A plank goes on", SlipLaid.PlankNumbered(n));
        }
        goesFrom = GameClock.Time;
        dressing = next;
    }

    int knocks;

    void GoesOn()
    {
        if (goesFrom < 0f) return;
        float t = GameClock.Time - goesFrom;
        if (goesOn != null) goesOn.localPosition = SlipLaid.GoesOn(goesStage, goesSide, t);
        if (t > SlipLaid.GoesOnFor * 0.8f && knocks < (int)((t - SlipLaid.GoesOnFor * 0.8f) / 0.42f))
        {
            knocks++;
            Sounds.Once("Peg: knock", frame.position, 0.7f, 0.8f + 0.06f * (knocks % 3), 4f, 160f);
        }
        if (t < SlipLaid.GoesOnFor * 1.3f) return;
        goesFrom = -1f;
        knocks = 0;
        Wants(dressing, false);
    }

    void Tallies(ShipStory story)
    {
        int paid = !Mine ? 0 : story.Launched ? ShipPieces.Count : Paid.Count;
        if (paidShown < 0) paidShown = paid;
        if (paid > paidShown && cutFrom < 0f) cutFrom = GameClock.Time;
        float cutting = cutFrom < 0f ? 0f : Mathf.Clamp01((GameClock.Time - cutFrom) / SlipPayCuts);
        if (cutting >= 1f)
        {
            Say(SlipMoment.Paid, paidShown);
            paidShown++;
            cutFrom = -1f;
            cutting = 0f;
            Sounds.Once("Peg: knock", frame.TransformPoint(SlipYard.Bench), 0.8f, 1.2f, 2f, 40f);
        }
        if (paid < paidShown) paidShown = paid;
        float wanted = paidShown + Mathf.Round(cutting * 12f) / 12f * 0.99f;
        if (tallies != null && Mathf.Approximately(wanted, tallyShown)) return;
        tallyShown = wanted;
        if (tallies != null) Destroy(tallies.gameObject);
        var w = new ShipWright("the tallies");
        SlipTallies.Lay(w, paidShown, cutting, Prices);
        if (coinsShown > 0) SlipTallies.Coins(w, coinsShown / Coins.Gold, coinsShown % Coins.Gold / Coins.Silver, coinsShown % Coins.Silver);
        tallies = Put(frame, "The tallies", KitMesh.Of(w.r));
    }

    const float SlipPayCuts = 2.6f;

    static readonly (int, int, int, int, int)[] Prices = SlipTallies.Of(System.Array.ConvertAll(ShipPieces.Of(ShipPrice.Default), p => (p.coins, p.timber, p.resin, p.sails)));

    static int Seed => Islands.Instance != null ? Islands.Instance.seed : Islands.FirstSeed;

    public static SlipTold Lies() => SlipTold.Heard(Shared.Places, Seed);

    public static Vector3? Bench(CrewAsks asks)
    {
        if (asks?.yard == null || asks.yard.Left == 0 && asks.yard.owed == 0 || Story is not { Launched: false } || !SlipGrowth.AtWork(Hour) || Here is not { } city || city.theme != CrewBook.Here.YardTheme) return null;
        return asks.bench.Laid > 0 || asks.Purse(OwnRafts.MyKey).coins > 0 || asks.yard.Trusts(asks.yard.city) ? Lies()?.Bench : null;
    }

    static IEnumerable<Vector3> Raised()
    {
        foreach (var c in SongInPlay.Crew())
            if (c.raised) yield return c.feet;
    }

    void Launched(ShipStory story, double now)
    {
        CrewBook.Here.Yard.Launch(CrewBook.Here.Yard.city, now);
        KeepSoon.Ask("the ship launched");
        Debug.Log(string.Format(Inv, "SLIP a hand raised: she is launched at {0:0.0}, to lie at ({1:0.0}, {2:0.00}, {3:0.0}){4}", now, story.RestsAt.x, story.RestsAt.y, story.RestsAt.z, at == null ? ", by a friend who is there" : ""));
        if (at != null) StartLaunch(story);
    }

    const float LaidAfter = 1f;

    void FromAfar(ShipStory story, double now)
    {
        if (Lies() is not { } slip) return;
        if (!story.Launched)
        {
            if (!GameClock.Reached(nextFar)) return;
            nextFar = GameClock.Next(LooksEvery);
            var sky = SkyInScene.Handed;
            if (CrewBook.Here.Yard != null && sky.Here && slip.Launches(story, new SlipDays(Paid, now).Whole, sky.HourAt(now, new Vector2(slip.at.x, slip.at.z)), now, GameClock.Time, Raised())) Launched(story, now);
            return;
        }
        double t = now - story.LaunchedAt;
        var ship = Ship;
        if (ship == null || t is < LaidAfter or >= SlipLaunch.Lasts) return;
        if (ship.Stowed)
        {
            var (from, turned) = slip.Pose((float)t);
            OwnRafts.Instance.Lay(ship, from, turned);
        }
        Carry(ship, slip, story.LaunchedAt);
    }

    void StartLaunch(ShipStory story)
    {
        var way = new SlipLaunch(lie);
        launching = new Launching { way = way, began = story.LaunchedAt, root = KitDrawn.Root(root, "The launch"), props = new Transform[SlipLaunch.Props], rollers = new Transform[SlipLaunch.RollersUnder] };
        var whole = launching.whole = SlipGrowth.Dress(story, new SlipSeen { stage = ShipStage.SailsAndName });
        launching.lastSeen = GameClock.World;
        for (int k = 0; k < SlipLaunch.Props; k++)
        {
            var (foot, _) = SlipYard.PropLine(k);
            var hinge = KitDrawn.Root(launching.root, "Prop " + k);
            hinge.SetLocalPositionAndRotation(lie.World(foot), lie.Turn);
            var stick = Put(hinge, "Prop " + k, SlipLaid.Prop(whole, k));
            stick.localPosition = -foot;
            launching.props[k] = hinge;
        }
        var roller = SlipLaid.Roller();
        for (int k = 0; k < launching.rollers.Length; k++) launching.rollers[k] = Put(launching.root, "Roller " + k, roller);
        launching.cradle = Put(launching.root, "Her cradle", SlipLaid.Cradle());
        launching.rings = new LaunchRing[LaunchRing.Many];
        var middle = root.TransformPoint(way.Shore + Vector3.back * 5f);
        for (int k = 0; k < LaunchRing.Many; k++) SeaHeightSources.Add(launching.rings[k] = new LaunchRing(middle, story.LaunchedAt + way.WetAt, k));
        Say(SlipMoment.Call);
    }

    void EndLaunch()
    {
        if (launching == null) return;
        Calm();
        if (launching.root != null) Destroy(launching.root.gameObject);
        launching = null;
        seen = default;
        paidShown = -1;
    }

    void Calm()
    {
        foreach (var r in launching.rings) SeaHeightSources.Remove(r);
    }

    void Goes(ShipStory story, double now)
    {
        if (launching.over) return;
        float t = (float)(now - launching.began);
        var ship = Ship;
        var pose = launching.way.At(t);
        if (!launching.carrying && ship != null)
        {
            if (Shared.Keeper && !ship.remote && ship.Stowed) OwnRafts.Instance.Lay(ship, root.TransformPoint(pose.at), root.rotation * pose.Turn);
            launching.carrying = !ship.Stowed;
        }
        if (ship != null) Carry(ship, told, launching.began);
        bool swapped = shown != null && laid.EndsWith("True") && coming == null;
        if (launching.carrying && !launching.boarded && swapped)
        {
            launching.boarded = true;
            TakeAboard(ship, pose);
        }
        for (int k = 0; k < launching.props.Length; k++)
        {
            var (foot, head) = SlipYard.PropLine(k);
            var stick = head - foot;
            float side = Mathf.Sign(foot.x), lean = Mathf.Atan2(-side * stick.x, stick.y) * Mathf.Rad2Deg, fallen = SlipLaunch.Fallen(k, t);
            launching.props[k].localRotation = lie.Turn * Quaternion.AngleAxis(-side * fallen * (lean + 87f), Vector3.forward);
            if (fallen > 0f && spoken.Add("prop " + k + launching.began)) Sounds.Once("Pole: strike", launching.props[k].position, 1f, 0.7f + 0.02f * k, 6f, 260f);
        }
        int n = 0;
        foreach (var (where, turned) in launching.way.Rollers(t)) launching.rollers[n++].SetLocalPositionAndRotation(where, Quaternion.Euler(turned * Mathf.Rad2Deg, 0f, 0f));
        launching.cradle.gameObject.SetActive(t < launching.way.AfloatAt + 1.5f);
        launching.cradle.SetLocalPositionAndRotation(pose.at, pose.Turn);
        if (t > SlipLaunch.Loosed)
        {
            if (spoken.Add("struck" + launching.began)) Sounds.Once("Pole: strike", frame.TransformPoint(new Vector3(0f, SlipYard.G, 12f)), 1f, 0.55f, 8f, 320f);
            Say(SlipMoment.Goes);
        }
        if (t > launching.way.WetAt && spoken.Add("wet" + launching.began)) Sounds.Once("Ice: roar", root.TransformPoint(launching.way.Shore), 0.8f, 1.25f, 10f, 500f);
        if (t > launching.way.AfloatAt + 6f) Say(SlipMoment.Afloat);
        if (t < SlipLaunch.Lasts) return;
        Calm();
        launching.over = true;
        Moor(story, true);
    }

    static void Carry(Boat ship, SlipTold slip, double began)
    {
        if (ship.remote || ship.Stowed)
        {
            ship.Afloat.Carried = null;
            return;
        }
        if (GameClock.World - began >= SlipLaunch.Lasts) return;
        ship.Afloat.Carried ??= () =>
        {
            float t = (float)(GameClock.World - began);
            return t < SlipLaunch.Lasts ? slip.Pose(t) : null;
        };
    }

    void TakeAboard(Boat ship, SlipLaunch.Pose pose)
    {
        if (Crews.Here is not { } me || me.Aboard || ship == null) return;
        var feet = me.transform.position;
        var inHer = Quaternion.Inverse(root.rotation * pose.Turn) * (feet - root.TransformPoint(pose.at));
        if (inHer.y < ShipPlan.LowerDeck - 0.4f || inHer.z < ShipPlan.Stern || inHer.z > ShipPlan.Bow || Mathf.Abs(inHer.x) > ShipParts.Half(inHer.z)) return;
        if (me is IBoards b) b.Board(ship, feet);
    }

    void Moor(ShipStory story, bool launched)
    {
        var ship = Ship;
        if (ship == null || ship.remote || post == null || !Mine) return;
        if (Shared.Keeper && ship.Stowed && !spoken.Contains("laid")) OwnRafts.Instance.Lay(ship, story.RestsAt, Quaternion.Euler(0f, story.RestsTurn, 0f));
        if (!spoken.Add("laid")) return;
        if (!launched && ship.Crew.Count > 0) return;
        if (ship.Afloat.TiedTo != null && ship.Afloat.TiedTo != post || (ship.transform.position - story.RestsAt).magnitude > 4f) return;
        ship.Afloat.HeldBy = post;
        ship.Afloat.ShowTie(post, (post.Top - ship.transform.TransformPoint(ship.Gear.PainterCleat)).magnitude + 0.5f);
        ship.Afloat.Settle();
        Debug.Log("SLIP she lies still, her line to the post at the slip's side");
    }

    void OnTheCrewsWord(CrewAsks asks)
    {
        int owed = Mine && asks?.yard != null ? asks.yard.owed : OwedUnknown, was = owedWas;
        owedWas = owed;
        if (was == OwedUnknown || owed == OwedUnknown || was == owed) return;
        if (owed == 0)
        {
            Say(SlipMoment.Settled);
            Debug.Log("SLIP what was owed the wright is paid");
            return;
        }
        if (was > 0) return;
        spoken.Remove(SlipMoment.OnYourWord.ToString());
        spoken.Remove(SlipMoment.Settled.ToString());
        Say(SlipMoment.OnYourWord);
        Debug.Log("SLIP the wright begins a piece on the crew's word, " + owed + " owed");
    }

    void Pays()
    {
        var asks = CrewBook.Here.Asks;
        OnTheCrewsWord(asks);
        int laid = Mine && asks != null ? asks.bench.Laid : 0;
        if (laid == laidWas) return;
        if (laid > laidWas && !asks.bench.Bargained)
        {
            var says = asks.bench.StandingLow ? SlipMoment.StandingLow : SlipMoment.NotTheWhole;
            spoken.Remove(says.ToString());
            Say(says);
        }
        Sounds.Once("Peg: knock", told.Bench, 0.4f, laid > laidWas ? 1.8f : 1.6f, 1f, 12f);
        laidWas = laid;
        if (laid == coinsShown) return;
        coinsShown = laid;
        tallyShown = -1f;
    }

    void Wedge(ShipStory story, double now)
    {
        double since = now - story.LaunchedAt;
        bool held = story.Launched && !story.Wedge && Mine && since > WedgeAfter && SlipGrowth.AtWork(Hour);
        if (held == (wedge != null)) return;
        if (!held)
        {
            Destroy(wedge.gameObject);
            wedge = null;
            return;
        }
        var w = new ShipWright("the last wedge");
        w.Bent(CityLooks.ShipOakPale, new[] { new Vector3(-0.17f, 0f, 0f), Vector3.zero, new Vector3(0.17f, 0f, 0f) }, _ => 0.16f, t => 0.11f - 0.09f * t, Vector3.up);
        wedge = Put(frame, "The last wedge", KitMesh.Of(w.r));
        wedge.localPosition = SlipFolk.WrightAt + new Vector3(0f, 1.12f, 0.42f);
        var hand = wedge.gameObject.AddComponent<WorldSwitch>();
        hand.kind = WorldSwitch.Kind.Wedge;
        hand.At = wedge.position;
        hand.worked = () =>
        {
            Ship?.Sharing.Deed(StoryDeed.Wedge);
        };
    }

    static readonly ShipDress Bare = new() { onSlip = true, unlaid = true, stage = ShipStage.Keel };

    List<SlipHand> HandsAt(double now) => launching is { over: false } ? SlipFolk.Launching((float)(now - launching.began)) : SlipFolk.Of(launching != null ? Bare : dress, Hour);

    void Dressed(double now)
    {
        if (!OthersDressed.On || dress == null || folk == null || CityWardrobe.Of(at.Plan.theme.kit) is not { } city) return;
        OthersDressed.AtTheSlip(city, folk, HandsAt(now), said != null);
    }

    void Folk(double now)
    {
        Dressed(now);
        if (!GameClock.Reached(nextFolk) || dress == null) return;
        nextFolk = GameClock.Next(0.08f);
        var hands = HandsAt(now);
        if (OthersDressed.On && CityWardrobe.Of(at.Plan.theme.kit) != null) return;
        looks ??= ShipLook.HandLooks();
        while (figures.Count < hands.Count)
        {
            var go = new GameObject("One of the yard").transform;
            go.SetParent(folk, false);
            go.localScale = Vector3.one * (1.62f + 0.04f * (figures.Count * 3 % 5));
            var f = new Figure { at = go, shape = go.gameObject.AddComponent<MeshFilter>() };
            go.gameObject.AddComponent<MeshRenderer>().sharedMaterials = looks;
            figures.Add(f);
        }
        for (int i = 0; i < figures.Count; i++)
        {
            var f = figures[i];
            bool on = i < hands.Count;
            if (f.at.gameObject.activeSelf != on) f.at.gameObject.SetActive(on);
            if (!on) continue;
            bool moved = (f.at.localPosition - hands[i].at).sqrMagnitude is > 1e-5f and < 1f;
            f.at.SetLocalPositionAndRotation(hands[i].at, Quaternion.Euler(0f, hands[i].facing, 0f));
            var pose = moved ? PeopleShapes.Frame.Walk : hands[i].deed switch
            {
                SlipDeed.Work or SlipDeed.Reach or SlipDeed.Wave => PeopleShapes.Frame.Work,
                SlipDeed.Carry => PeopleShapes.Frame.Carry,
                _ => PeopleShapes.Frame.Stand,
            };
            int steps = pose == PeopleShapes.Frame.Walk ? PeopleShapes.WalkFrames : pose == PeopleShapes.Frame.Work ? PeopleShapes.WorkFrames * 2 : 1;
            f.shape.sharedMesh = ShipLook.HandPose(pose, steps == 1 ? 0 : (int)(GameClock.Time * steps / 1.3f + i * 1.7f) % steps);
        }
    }

    void Says(ShipStory story, SlipDays days)
    {
        var cam = Camera.main;
        if (cam == null || (cam.transform.position - frame.TransformPoint(SlipFolk.WrightAt)).magnitude > SpeaksWithin || Hour < SlipFolk.From || Hour >= SlipFolk.WrightTo) return;
        if (launching is { over: false }) return;
        if (wedge != null) Say(SlipMoment.Wedge);
        else if (story.Launched) return;
        else if (days.Whole && seen.stage == ShipStage.SailsAndName) Say(SlipMoment.Whole);
        else if (days.building) Say(SlipMoment.StillBuilding, Paid.Count);
        else if (Mine && Paid.Count < ShipPieces.Count) Say(SlipMoment.Sticks, Paid.Count, seen.greyed);
    }

    void Say(SlipMoment moment, int piece = 0, int greyed = 0)
    {
        string line = SlipWords.Said(moment, piece, greyed);
        if (line == null || !spoken.Add(moment == SlipMoment.Paid || moment == SlipMoment.Sticks || moment == SlipMoment.StillBuilding ? moment + " " + piece : moment.ToString())) return;
        wright ??= new Person { town = new TalkTown { seed = 1655, place = 7, voice = "chalk", name = at.Plan.name }, index = 3, age = AgeBand.Old };
        var spokenLine = new TalkLine { who = wright, words = line, kind = TalkKind.Greeting, moment = (long)GameClock.World };
        var beats = Murmur.Said(spokenLine);
        said = new TalkShown.Spoken { person = 0, to = 0, line = spokenLine, beats = beats, mouth = TalkHum.Mouthed(beats), from = GameClock.Time, seconds = Murmur.Seconds(beats) + 3f, read = true, moment = moment == SlipMoment.Paid && CrewBook.Here.Yard is { Next: null } ? SpecialMoment.ShipPaidFor : SpecialMoment.None };
        Hums.Said(TalkHum.Of(spokenLine, TalkHum.MouthOf(wright, null)), Mouth, 0f);
        Debug.Log("SLIP the wright: " + line);
    }

    Vector3 Mouth()
    {
        if (frame == null) return Vector3.zero;
        return figures.Count > 0 && figures[0].at.gameObject.activeSelf ? figures[0].at.position + Vector3.up * 1.55f : frame.TransformPoint(SlipFolk.WrightAt + Vector3.up * 1.55f);
    }

    void Speak()
    {
        speaking.Clear();
        var cam = Camera.main;
        if (said != null && cam != null)
        {
            float t = GameClock.Time - said.from;
            if (t > said.seconds) said = null;
            else if ((cam.transform.position - Mouth()).magnitude < RaisedWithin) speaking.Add((said, Mathf.Clamp01((said.seconds - t) / 0.6f)));
        }
        if (words == null)
        {
            if (speaking.Count == 0) return;
            var people = FindFirstObjectByType<VillagePeople>(FindObjectsInactive.Include);
            if (people == null || people.talkLetters == null) return;
            words = new WordsShown(people.talkLetters);
        }
        words.Draw(speaking, GameClock.Time, _ => Mouth(), cam != null ? cam.transform.position : Vector3.zero, cam != null ? cam.transform.forward : Vector3.forward);
    }
}
