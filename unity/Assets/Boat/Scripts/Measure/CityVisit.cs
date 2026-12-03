using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// A visit to the nearest great city in the sailing world (C68, a measurer; tools/measure/city/visit.mjs): a game started with the island maker's islands on, aboard, and -city-visit <folder> carries the raft, the player aboard, to FarOff past the reach of the great city nearest home (NearestCity; or -city-visit-at <theme>:<seed>, the world's islands and sky put on that seed first, as the city's own scene does, so a city of another seed is laid in the sailing world: Mawas, bone:13), waits for its island to be made whole and weighs the game's memory there (CityWeighed.Memory); carries it to OffQuay off the quay's end, waits for the island to be raised and the city laid round it (CitiesInWorld), its people and its doors and furnished rooms made, says how long after its island was raised it was laid and weighs the city's meshes and the memory again; takes pictures from the sea 1 km and 300 m off the quay's end and from the quay (<folder>/*.png); in the second round stands the player on the quay and walks the city's route (CityWalk.RouteOf, as the city's own scene walks it); carries the raft back to FarOff, waits for the city to be let go with its island and weighs again, after a collection and the unused assets let go; three rounds (Rounds), the pictures and the walk only in the second (WalkedIn), so the first and third weigh a lay and a letting go alone and each return lays the city again. Each step a CITY VISIT line; the lay's long frames are the city's own CITY HITCH lines. Then the game quits. A game started with -sail-in <theme>:<seed> and -sail-in-measure <folder> (the Debug page's sailing in, CitiesInWorld) instead sails the boat the jump brought (CitiesInWorld.SailInBoat) in from where it was put, its helm put over so the way it makes over the water (its bow while slower than SailInTracks) points at the quay's end, its leeway allowed for (C71: steering the bow, the raft slid onto the beach beside the quay), and its sheet trimmed by the Autopilot, and says each SailInSays the metres left and the speed, and at the end the minutes of the game's clock to within SailInArrived of the quay's end, the slowest frame on the way and how the city was laid (CITY VISIT SAIL IN); pictures sail-in-start and sail-in-arrived; arrived, the boat laid alongside the quay (CityBoats.LayAtQuay: the last AshoreWithin metres or so are not sailed) and the player walked and jumped from it onto the quay's deck (sail-in-ashore, SAIL IN stepped onto the quay); with -sail-in-film a picture every SailInFilmEvery of the game's clock from the jump to the quay (<folder>/film/), for a film. With -city-visit-night <hour> (F53) the first round, once laid, holds the sky fair and takes the city from the sea at NightFrom (1, 5 and 10 km off its quay's end) at that hour, its windows and skyline said, and ends.
public class CityVisit : MonoBehaviour
{
    public const string Flag = "-city-visit", AtFlag = "-city-visit-at", NightFlag = "-city-visit-night";
    public const float FarSettle = 14f;
    public static readonly float[] NightFrom = { 1000f, 5000f, 10000f };
    public const int Rounds = 3, WalkedIn = 2;
    public const float FarOff = 5000f, OffQuay = 150f, Settle = 6f, LayWithin = 180f, ReadyWithin = 240f, WalkWithin = 1500f, LetGoWithin = 90f, Eye = 4f;

    string folder;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Listen()
    {
        var args = System.Environment.GetCommandLineArgs();
        int i = System.Array.IndexOf(args, Flag);
        if (i < 0 || CityStart.In) return;
        var v = new GameObject("City visit").AddComponent<CityVisit>();
        v.folder = i + 1 < args.Length && !args[i + 1].StartsWith("-") ? args[i + 1] : GameFolder.ForTool("city-visit");
    }

    public const string SailInFlag = "-sail-in-measure";
    public const float SailInArrived = 30f, SailInLongest = 1800f, SailInSays = 20f, SailInTracks = 0.6f, SailInFilmEvery = 1f, AshoreWithin = 25f;
    public const string FilmFlag = "-sail-in-film", HurryFlag = "-sail-in-hurry";

    int filmed;
    float nextFilm;

    void Film()
    {
        if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), FilmFlag) < 0 || !GameClock.Reached(nextFilm)) return;
        nextFilm = GameClock.Time + SailInFilmEvery;
        Directory.CreateDirectory(Path.Combine(folder, "film"));
        ScreenCapture.CaptureScreenshot(Path.Combine(folder, "film", (filmed++).ToString("0000") + ".png"));
    }

    static bool OnQuay(CityScene c, Sailor s, float sea)
    {
        var f = s.transform.position;
        var loc = new Vector2(f.x - c.Centre.x, f.z - c.Centre.y);
        var (qf, qt) = CityPaving.QuayLine(c.Plan);
        var dir = (qt - qf).normalized;
        float along = Vector2.Dot(loc - qf, dir), across = Mathf.Abs(Vector2.Dot(loc - qf, new Vector2(dir.y, -dir.x)));
        return !s.Aboard && !s.Swimming && along >= 0f && along <= (qt - qf).magnitude && across <= CityPaving.QuayWide * 0.5f && f.y > CityPaving.QuayDeck(sea) - 0.3f;
    }

    public bool Ashore { get; private set; }
    public int Jumps { get; private set; }
    public string JumpsSaid { get; private set; } = "";
    public const int SaidJumps = 6;

    static string Under(Sailor s)
    {
        string state = s.Aboard ? "aboard" : s.Swimming ? "swimming" : "on its feet";
        var from = s.transform.position + Vector3.up * 0.5f;
        return Physics.Raycast(from, Vector3.down, out var hit, 3f, ~0, QueryTriggerInteraction.Ignore)
            ? string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0} on {1} at {2:0.00}", state, hit.collider.name, hit.point.y)
            : state + " over nothing";
    }

    IEnumerator StepAshore(CityScene c, Boat b)
    {
        var s = Sailor.Mine;
        if (s == null || c == null || b == null) yield break;
        CityBoats.LayAtQuay(c, b);
        float settle = GameClock.Time + 1.5f;
        while (GameClock.Time < settle)
        {
            Film();
            yield return null;
        }
        float sea = Sea.Instance != null ? Sea.Instance.level : 0f;
        s.Board(b, b.transform.position + Vector3.up * 0.3f);
        if (CityStay.Asked) yield return CityStay.Moor(b);
        var (qf, qt) = CityPaving.QuayLine(c.Plan);
        var dir = (qt - qf).normalized;
        var at = c.Berth(0f, out _) - c.World(Vector3.zero);
        var mid = new Vector2(at.x, at.z) - new Vector2(dir.y, -dir.x) * (CityPaving.QuayWide * 0.5f);
        var aim = c.World(new Vector3(mid.x, CityPaving.QuayDeck(sea) + 1.6f, mid.y));
        s.TestLook(() => aim);
        s.TestMove(Vector2.up);
        float until = GameClock.Time + AshoreWithin, jump = 0f;
        var jumps = new System.Text.StringBuilder();
        Jumps = 0;
        while (GameClock.Time < until && !OnQuay(c, s, sea))
        {
            Film();
            if (!s.InAir && GameClock.Reached(jump))
            {
                if (Jumps < SaidJumps) jumps.Append(Jumps == 0 ? "" : ", ").Append(Under(s));
                s.TestJump();
                Jumps++;
                jump = GameClock.Time + 0.7f;
            }
            yield return null;
        }
        Ashore = OnQuay(c, s, sea);
        JumpsSaid = Jumps + " jumps, from " + jumps;
        s.TestMove(Vector2.zero);
        float look = GameClock.Time + 2f;
        var inland = c.World(new Vector3(c.Plan.centre.x, c.GroundLocal(c.Plan.centre) + 1.7f, c.Plan.centre.y));
        s.TestLook(() => inland);
        while (GameClock.Time < look)
        {
            Film();
            yield return null;
        }
        s.TestLook(() => null);
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void ListenSailIn()
    {
        var args = System.Environment.GetCommandLineArgs();
        int i = System.Array.IndexOf(args, SailInFlag);
        if (i < 0 || CityStart.In) return;
        var v = new GameObject("City sail in").AddComponent<CityVisit>();
        v.folder = i + 1 < args.Length && !args[i + 1].StartsWith("-") ? args[i + 1] : GameFolder.ForTool("city-sail-in");
        v.sailIn = true;
    }

    bool sailIn;

    IEnumerator SailInMeasured()
    {
        Directory.CreateDirectory(folder);
        float wait = GameClock.Time + 240f;
        while (GameClock.Time < wait && (CitiesInWorld.Instance == null || CitiesInWorld.Instance.SailInMetres <= 0f || CitiesInWorld.Instance.SailingIn)) yield return null;
        var cities = CitiesInWorld.Instance;
        var raft = cities != null ? cities.SailInBoat : null;
        if (cities == null || cities.SailInMetres <= 0f || raft == null)
        {
            Say("SAIL IN FAILED: no sailing in (start with -made-islands -aboard -sail-in <theme>:<seed>)");
            Quit();
            yield break;
        }
        Say("SAIL IN begun: " + cities.SailInSaid);
        bool hurried = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), HurryFlag) >= 0;
        if (hurried)
        {
            yield return CityPassage.Sit();
            Say(string.Format(System.Globalization.CultureInfo.InvariantCulture, "SAIL IN sat to hurry: {0:0.00} times", GameClock.Multiplier));
        }
        float most = 1f;
        var pilot = raft.GetComponent<Autopilot>() ?? raft.gameObject.AddComponent<Autopilot>();
        pilot.steers = false;
        pilot.trim = true;
        var quay = cities.QuayEnd;
        float began = GameClock.Time, real = 0f, slowest = 0f, nextSay = GameClock.Time + SailInSays;
        string slowestWhen = "";
        long[] since = new long[0];
        bool pictured = false;
        float left = float.MaxValue;
        while (GameClock.Time - began < SailInLongest)
        {
            yield return null;
            float ms = GameClock.FrameTookSeconds * 1000f;
            string parts = Cost.InAFrame(ref since, 3, 1.0, true);
            real += GameClock.FrameTookSeconds;
            most = Mathf.Max(most, GameClock.Multiplier);
            if (ms > slowest)
            {
                slowest = ms;
                slowestWhen = string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0:0.0} ms {1:0} s in at {3:0.00} times ({2})", ms, GameClock.Time - began, parts, GameClock.Multiplier);
            }
            var sea = Sea.Instance;
            var to = quay - raft.transform.position;
            to.y = 0f;
            left = to.magnitude;
            if (sea != null)
            {
                var w = sea.weather.Wind;
                var from = -new Vector3(w.x, 0f, w.z).normalized;
                pilot.offWind = Vector3.SignedAngle(from, to.normalized, Vector3.up);
            }
            var bow = Vector3.ProjectOnPlane(raft.transform.forward, Vector3.up).normalized;
            var made = raft.Body.linearVelocity;
            made.y = 0f;
            var going = made.magnitude > SailInTracks ? made : bow;
            raft.steer = Mathf.Clamp(Vector3.SignedAngle(going, to, Vector3.up) / 25f - raft.Body.angularVelocity.y * Mathf.Rad2Deg / 40f, -1f, 1f);
            Film();
            if (!pictured && GameClock.Time - began > 5f)
            {
                pictured = true;
                ScreenCapture.CaptureScreenshot(Path.Combine(folder, "sail-in-start.png"));
            }
            if (GameClock.Reached(nextSay))
            {
                nextSay = GameClock.Time + SailInSays;
                var fwd = Vector3.ProjectOnPlane(raft.transform.forward, Vector3.up);
                var vel = raft.Body.linearVelocity;
                vel.y = 0f;
                Say(string.Format(System.Globalization.CultureInfo.InvariantCulture, "SAIL IN {0:0.0} min: {1:0} m to the quay's end, {2:0.00} m/s; the bow {3:0} degrees off the way to it, the way made {4:0} degrees off it, the way to it {5:0} degrees off the wind's way (0 dead before it), the wind toward {7:0} degrees at {8:0.0} m/s{6}", (GameClock.Time - began) / 60f, left, vel.magnitude, Vector3.SignedAngle(to, fwd, Vector3.up), vel.sqrMagnitude > 0.01f ? Vector3.SignedAngle(to, vel, Vector3.up) : 0f, 180f - Mathf.Abs(pilot.offWind), CitiesInWorld.Instance.Laid != null && CitiesInWorld.Instance.Laid.Laid ? ", the city laid" : "", sea != null ? Mathf.Atan2(sea.weather.Wind.x, sea.weather.Wind.z) * Mathf.Rad2Deg : float.NaN, sea != null ? sea.weather.Wind.magnitude : float.NaN));
            }
            if (left < SailInArrived || raft.Aground) break;
        }
        Object.Destroy(pilot);
        ScreenCapture.CaptureScreenshot(Path.Combine(folder, "sail-in-arrived.png"));
        yield return Wait(1f);
        var city = CitiesInWorld.Instance.Laid;
        float sailed = (GameClock.Time - began) / 60f;
        if (hurried) Say(string.Format(System.Globalization.CultureInfo.InvariantCulture, "SAIL IN hurried at most {0:0.00} times", most));
        if (left < SailInArrived && city != null && city.Laid)
        {
            if (hurried) yield return CityPassage.Stand();
            yield return StepAshore(city, raft);
            ScreenCapture.CaptureScreenshot(Path.Combine(folder, "sail-in-ashore.png"));
            yield return Wait(1f);
            Say("SAIL IN " + (Ashore ? "stepped onto the quay" : "NOT ashore") + string.Format(System.Globalization.CultureInfo.InvariantCulture, " from the {0} laid alongside it, {1:0.0} minutes after the jump ({2})", raft.design.name, (GameClock.Time - began) / 60f, JumpsSaid) + (filmed > 0 ? "; " + filmed + " pictures filmed" : ""));
            var me = Sailor.Mine;
            if (!Ashore && me != null) Say(string.Format(System.Globalization.CultureInfo.InvariantCulture, "SAIL IN the player at ({0:0.0}, {1:0.00}, {2:0.0}), {3}, the quay's deck at {4:0.00}", me.transform.position.x, me.transform.position.y, me.transform.position.z, me.Aboard ? "aboard" : me.Swimming ? "swimming" : "on their feet", CityPaving.QuayDeck(Sea.Instance != null ? Sea.Instance.level : 0f)));
            if (CityStay.Asked && me != null && !me.Aboard && !me.Swimming) yield return CityStay.Saving(folder, city, raft, Film);
        }
        Say(string.Format(System.Globalization.CultureInfo.InvariantCulture, "SAIL IN {0}: {1:0.0} minutes of the game's clock ({2:0.0} real) from {3:0} m off to {4:0} m from the quay's end{5}; the slowest frame on the way {6}; the city {7}", left < SailInArrived ? "arrived" : raft.Aground ? "AGROUND" : "NOT arrived", sailed, real / 60f, cities.SailInMetres, left, raft.Aground ? " aground" : "", slowestWhen, city != null && city.Laid ? string.Format(System.Globalization.CultureInfo.InvariantCulture, "laid {0:0.0} s after its island was raised, its slowest frame arriving {1}", city.LaidAfterRaisedReally, city.SlowestArriving) : "NOT laid"));
        Say("done");
        Quit();
    }

    static void Say(string line) => Debug.Log("CITY VISIT " + line);

    static IEnumerator Wait(float seconds)
    {
        float until = GameClock.Time + seconds;
        while (GameClock.Time < until) yield return null;
    }

    static void Carry(Vector3 at, Vector3 facing)
    {
        var raft = CityBoats.Raft;
        var s = Sailor.Mine;
        if (raft == null) return;
        if (s != null) s.Fly(false);
        float sea = Sea.Instance != null ? Sea.Instance.level : 0f;
        CityBoats.LayRaft(new Vector3(at.x, sea, at.z), Quaternion.LookRotation(new Vector3(facing.x, 0f, facing.z)));
        LandCrew.Mine?.BoardAt(raft, raft.transform.position);
    }

    IEnumerator Start()
    {
        if (sailIn)
        {
            yield return SailInMeasured();
            yield break;
        }
        Directory.CreateDirectory(folder);
        float wait = GameClock.Time + 60f;
        while (GameClock.Time < wait && (Sailor.Mine == null || CityBoats.Raft == null || Islands.Instance == null || CitiesInWorld.Instance == null)) yield return null;
        yield return Wait(3f);
        var made = IslandPlan.Source as MadeIslands;
        var isles = Islands.Instance;
        if (made == null || isles == null || CitiesInWorld.Instance == null || !CitiesInWorld.Instance.enabled)
        {
            Say("FAILED: the island maker's islands are not on (start with -made-islands)");
            Quit();
            yield break;
        }
        int seed = isles.seed;
        string theme = null;
        PlacedIsland placed = null;
        var args = System.Environment.GetCommandLineArgs();
        int at = System.Array.IndexOf(args, AtFlag);
        var asked = at >= 0 && at + 1 < args.Length ? args[at + 1].Split(':') : null;
        if (asked != null && asked.Length == 2 && int.TryParse(asked[1], out int askedSeed))
        {
            seed = askedSeed;
            isles.seed = seed;
            if (Sky.Instance != null) Sky.Instance.seed = seed;
            IslandPlan.Changed();
            placed = made.CityOf(seed, asked[0]);
            theme = asked[0];
        }
        else if (new NearestCity().Find(seed, World.HomeCentre, out var nearest)) placed = made.CityAt(seed, nearest, out theme);
        if (placed == null)
        {
            Say("FAILED: no such great city on seed " + seed);
            Quit();
            yield break;
        }
        var centre = placed.centre;
        float reach = placed.recipe.Reach;
        var home = (World.HomeCentre - centre).normalized;
        Say(string.Format(System.Globalization.CultureInfo.InvariantCulture, (asked != null ? "the great city asked for" : "the nearest great city to home") + " on seed {0}: the city of {1} at ({2:0}, {3:0}), {4:0.0} km from home, its reach {5:0} m", seed, theme, centre.x, centre.y, (World.HomeCentre - centre).magnitude / 1000f, reach));
        Carry(new Vector3(centre.x + home.x * (reach + 4000f), 0f, centre.y + home.y * (reach + 4000f)), new Vector3(-home.x, 0f, -home.y));
        wait = GameClock.Time + 120f;
        IslandSites sites = null;
        while (GameClock.Time < wait && (sites = made.SitesOf(seed, placed.key)) == null) yield return null;
        if (sites == null || sites.city == null)
        {
            Say("FAILED: its island not made whole within 120 s");
            Quit();
            yield break;
        }
        var plan = sites.city;
        var seaward = new Vector3(plan.seaward.x, 0f, plan.seaward.y).normalized;
        var quayEnd = new Vector3(centre.x + plan.quayEnd.x, 0f, centre.y + plan.quayEnd.y);
        var far = new Vector3(centre.x, 0f, centre.y) + seaward * (reach + FarOff);
        Say(string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0}'s plan made: the quay's end at ({1:0}, {2:0}), facing ({3:0.00}, {4:0.00})", plan.name, quayEnd.x, quayEnd.z, seaward.x, seaward.z));
        for (int round = 1; round <= Rounds; round++)
        {
            Carry(far, -seaward);
            yield return Wait(Settle);
            yield return Collected();
            long before = CityWeighed.Allocated;
            Say(string.Format(System.Globalization.CultureInfo.InvariantCulture, "round {0}, {1:0} m off its reach before: {2}", round, FarOff, CityWeighed.Memory()));
            Carry(quayEnd + seaward * OffQuay, -seaward);
            float carried = GameClock.Time;
            wait = GameClock.Time + LayWithin;
            while (GameClock.Time < wait && (CitiesInWorld.Instance.Laid == null || !CitiesInWorld.Instance.Laid.Laid)) yield return null;
            var city = CitiesInWorld.Instance.Laid;
            if (city == null || !city.Laid)
            {
                Say("FAILED: the city not laid within " + LayWithin + " s of arriving");
                Quit();
                yield break;
            }
            Say(string.Format(System.Globalization.CultureInfo.InvariantCulture, "round {0}: {1} laid {2:0.0} s after its island was raised ({7:0.0} s of the game's clock, which a long frame holds short; {3:0.0} s of it after the raft was carried off its quay), over {4} frames; the slowest frame laying it: {5}; hitches over 33 ms while laying {6}", round, city.Plan.name, city.LaidAfterRaisedReally, city.LaidAt - carried, city.LaidFrames, city.SlowestArriving, city.Hitches.Count, city.LaidAfterRaised));
            wait = GameClock.Time + ReadyWithin;
            while (GameClock.Time < wait && (CityFaces.People == null || !CityFaces.People.Ready || CityIndoorsShown.Instance == null || !CityIndoorsShown.Instance.Ready)) yield return null;
            yield return Wait(Settle);
            var weight = CityWeighed.Of(city.transform);
            long laid = CityWeighed.Allocated;
            Say(string.Format(System.Globalization.CultureInfo.InvariantCulture, "round {0}, laid with its people ({1}) and its doors and rooms ({2}): its meshes {3}; {4}", round, CityFaces.People != null ? CityFaces.People.Said : "none", CityIndoorsShown.Instance != null ? CityIndoorsShown.Instance.Said : "none", weight, CityWeighed.Memory()));
            if (Night(out float hour))
            {
                yield return NightPictures(city, seaward, hour);
                Say("done");
                Quit();
                yield break;
            }
            if (round == WalkedIn)
            {
                yield return Pictures(city, seaward);
                yield return Walk(city);
            }
            Carry(far, -seaward);
            wait = GameClock.Time + LetGoWithin;
            while (GameClock.Time < wait && CitiesInWorld.Instance.Laid != null) yield return null;
            bool gone = CitiesInWorld.Instance.Laid == null;
            yield return Wait(Settle);
            yield return Collected();
            long after = CityWeighed.Allocated;
            int objects = 0;
            foreach (var t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (t.GetComponentInParent<CityScene>(true) != null) objects++;
            float share = laid > before ? (float)(laid - after) / (laid - before) : float.NaN;
            Say(string.Format(System.Globalization.CultureInfo.InvariantCulture, "round {0}, carried {1:0} m off its reach: the city {2}, its objects left {3}; given back {4:0.0}% of what laying it took in Unity's count ({5:0.0} MB before, {6:0.0} laid, {7:0.0} after); {8}", round, FarOff, gone ? "let go" : "NOT let go", objects, share * 100f, before / 1048576.0, laid / 1048576.0, after / 1048576.0, CityWeighed.Memory()));
        }
        Say("done");
        Quit();
    }

    static IEnumerator Collected()
    {
        System.GC.Collect();
        System.GC.WaitForPendingFinalizers();
        var unloading = Resources.UnloadUnusedAssets();
        while (!unloading.isDone) yield return null;
        System.GC.Collect();
        yield return Wait(1f);
    }

    IEnumerator Pictures(CityScene city, Vector3 seaward)
    {
        var s = Sailor.Mine;
        if (s == null) yield break;
        float sea = Sea.Instance != null ? Sea.Instance.level : 0f;
        var p = city.Plan;
        var quayEnd = city.World(new Vector3(p.quayEnd.x, 0f, p.quayEnd.y));
        var middle = city.World(new Vector3(p.centre.x, 0f, p.centre.y));
        var market = city.World(new Vector3(p.market.x, city.GroundLocal(p.market) + 3f, p.market.y));
        var quay = city.QuayMiddle();
        var shots = new List<(string name, Vector3 eye, Vector3 at)>
        {
            ("sea-1km", quayEnd + seaward * 1000f + Vector3.up * (sea + Eye), middle + Vector3.up * (sea + 10f)),
            ("sea-300m", quayEnd + seaward * 300f + Vector3.up * (sea + Eye), middle + Vector3.up * (sea + 10f)),
            ("quay", quay + Vector3.up * s.standHeight, market),
        };
        foreach (var (name, eye, at) in shots)
        {
            s.Fly(true);
            var look = at - eye;
            s.Strand(eye - Vector3.up * s.standHeight, Mathf.Atan2(look.x, look.z) * Mathf.Rad2Deg);
            s.TestLook(() => at);
            yield return Wait(Settle);
            string file = Path.Combine(folder, name + ".png");
            ScreenCapture.CaptureScreenshot(file);
            yield return Wait(1f);
            Say("picture " + name + ": " + file);
        }
        s.TestLook(() => null);
        s.Fly(false);
    }

    static bool Night(out float hour)
    {
        hour = 0f;
        var args = System.Environment.GetCommandLineArgs();
        int i = System.Array.IndexOf(args, NightFlag);
        return i >= 0 && i + 1 < args.Length && float.TryParse(args[i + 1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out hour);
    }

    IEnumerator NightPictures(CityScene city, Vector3 seaward, float hour)
    {
        var s = Sailor.Mine;
        var sky = Sky.Instance;
        if (s == null || sky == null) yield break;
        var fair = ViewWeather.Fair(2f, 0.2f);
        var heldBefore = sky.held;
        sky.held = (at, into) => fair.Hold(sky.seed, at, into);
        float sea = Sea.Instance != null ? Sea.Instance.level : 0f;
        var p = city.Plan;
        var quayEnd = city.World(new Vector3(p.quayEnd.x, 0f, p.quayEnd.y));
        var middle = city.World(new Vector3(p.centre.x, 0f, p.centre.y));
        foreach (float off in NightFrom)
        {
            var eye = quayEnd + seaward * off + Vector3.up * (sea + Eye);
            var at = middle + Vector3.up * (sea + 10f);
            s.Fly(true);
            var look = at - eye;
            s.Strand(eye - Vector3.up * s.standHeight, Mathf.Atan2(look.x, look.z) * Mathf.Rad2Deg);
            s.TestLook(() => at);
            sky.ShiftHour(Mathf.Repeat(hour - sky.hour, 24f));
            yield return Wait(off > 2500f ? FarSettle : Settle);
            sky.ShiftHour(Mathf.Repeat(hour - sky.hour, 24f));
            yield return Wait(0.5f);
            string name = "night-" + (off / 1000f).ToString("0", System.Globalization.CultureInfo.InvariantCulture) + "km";
            string file = Path.Combine(folder, name + ".png");
            ScreenCapture.CaptureScreenshot(file);
            yield return Wait(1f);
            Say(string.Format(System.Globalization.CultureInfo.InvariantCulture, "picture {0} at {1:0.00} h: {2}; windows {3}; skyline {4}", name, sky.hour, file, CityWindowsShown.Instance != null ? CityWindowsShown.Instance.LitNow + " lit of " + CityWindowsShown.Instance.Buildings : "none", CitiesInWorld.Instance != null ? CitiesInWorld.Instance.SkylineSaid : "none"));
        }
        sky.held = heldBefore;
        s.TestLook(() => null);
        s.Fly(false);
    }

    static IEnumerator Walk(CityScene city)
    {
        var s = Sailor.Mine;
        if (s == null) yield break;
        LandCrew.Mine?.Strand(city.QuayMiddle(), city.FacingInland);
        yield return Wait(2f);
        var walk = CityWalk.Logged(CityWalk.RouteOf(city));
        float wait = GameClock.Time + WalkWithin;
        while (GameClock.Time < wait && walk != null && !walk.Done && !walk.Stuck) yield return null;
        Say(walk == null ? "the walk not begun" : string.Format(System.Globalization.CultureInfo.InvariantCulture, "the walk from the quay {0}: {1:0} m walked of {2} points, off the streets {3} of {4} half-seconds, in the water {5}", walk.Done ? "reached its end" : walk.Stuck ? "STUCK at " + walk.StuckAt : "NOT ended in " + WalkWithin + " s", walk.walked, walk.way.Count, walk.offStreet, walk.samples, walk.wet));
        if (walk != null) Destroy(walk.gameObject);
    }

    static void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
