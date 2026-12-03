using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// A stay at a great city in the sailing world, saved and loaded there (C75, a measurer; tools/measure/city/stay.mjs): with -sail-in-save the sail-in measure (CityVisit) makes the boat fast at the quay by the painter as a player does at the village's dock (Moor: the boat laid along the quay only so far that her bow comes within the painter's easy reach of the nearest quay post when it is out of it, as a helmsman brings her in, C81; the painter taken, the post looked at, let go), steps ashore, walks the city's way from the quay to the market (CityNetwork.Route), saves (PauseMenu.SaveNow) and writes where the boat, its tie and the player were (<folder>/saved.txt); a game started with -sail-in-loaded <folder> loads that save once its start is ready, waits for the city to be laid round the saved place (PauseMenu.AtTheCity) and says how far the boat and the player are from where they were saved, the boat's tie, and again after LoadedSettle seconds (CITY STAY lines), pictures it and quits.
public class CityStay : MonoBehaviour
{
    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    public const string SaveFlag = "-sail-in-save", LoadedFlag = "-sail-in-loaded", LoadAfterFlag = "-sail-in-load-after", SavedFile = "saved.txt";
    public const float SlidWithin = 1.5f, MarketWithin = 12f, WalkFor = 240f, LoadedSettle = 10f, ReadyWithin = 120f, CityWithin = 180f;

    static readonly System.Globalization.CultureInfo Inv = System.Globalization.CultureInfo.InvariantCulture;

    public static bool Asked => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), SaveFlag) >= 0;

    static void Say(string line) => Debug.Log("CITY STAY " + line);

    static IEnumerator Wait(float seconds)
    {
        float until = GameClock.Time + seconds;
        while (GameClock.Time < until) yield return null;
    }

    static Bollard NearestPost(Boat b)
    {
        Bollard best = null;
        float d = float.MaxValue;
        var bow = b.transform.TransformPoint(b.Gear.PainterCleat);
        foreach (var post in Bollard.All)
            if (post.numbered >= Bollard.FirstNumbered && (post.Top - bow).magnitude < d) { d = (post.Top - bow).magnitude; best = post; }
        return best;
    }

    public static IEnumerator Moor(Boat b)
    {
        var s = Sailor.Mine;
        if (s == null || b == null) yield break;
        var post = NearestPost(b);
        float off = post != null ? (post.Top - b.transform.TransformPoint(b.Gear.PainterCleat)).magnitude : -1f;
        if (post != null && off > BoatAfloat.PainterReach - SlidWithin && OwnRafts.Instance != null)
        {
            var bow = b.transform.TransformPoint(b.Gear.PainterCleat);
            var along = Vector3.ProjectOnPlane(b.transform.forward, Vector3.up).normalized;
            var toPost = post.Top - bow;
            float ahead = Vector3.Dot(toPost, along), aside = Vector3.ProjectOnPlane(toPost - along * ahead, Vector3.up).magnitude;
            float reach = Mathf.Sqrt(Mathf.Max(0f, (BoatAfloat.PainterReach - SlidWithin) * (BoatAfloat.PainterReach - SlidWithin) - aside * aside));
            var shift = along * (ahead - Mathf.Sign(ahead) * Mathf.Min(Mathf.Abs(ahead), reach));
            OwnRafts.Instance.Lay(b, b.transform.position + shift, b.transform.rotation);
            yield return Wait(1f);
            float was = off;
            off = (post.Top - b.transform.TransformPoint(b.Gear.PainterCleat)).magnitude;
            Say(string.Format(Inv, "the {0} laid {1:0.0} m along the quay so her bow lies by quay post {2}: {3:0.0} m from it, {4:0.0} before", b.design.name, shift.magnitude, post.Index, off, was));
        }
        if (post == null || off > BoatAfloat.PainterReach)
        {
            Say(string.Format(Inv, "NOT moored: {0}", post == null ? "no quay post laid" : string.Format(Inv, "the nearest quay post {0:0.0} m from the bow, past the painter's {1:0.0}", off, BoatAfloat.PainterReach)));
            yield break;
        }
        s.TestTake(null, Vector2.zero);
        s.TestClose(false);
        yield return Wait(0.3f);
        s.TestTake(Grip.Painter, Vector2.zero);
        yield return Wait(0.5f);
        s.TestLookAndHold(() => post.Top);
        yield return Wait(0.5f);
        s.TestTake(null, Vector2.zero);
        s.TestClose(false);
        yield return Wait(1f);
        s.TestLook(() => null);
        Say(b.Afloat.TiedTo != null
            ? string.Format(Inv, "moored: the {0} made fast to quay post {1} on a {2:0.0} m line, its bow {3:0.0} m from it", b.design.name, b.Afloat.TiedTo.Index, b.Afloat.TieLength, off)
            : string.Format(Inv, "NOT moored: the painter let go {0:0.0} m from quay post {1} and not made fast", off, post.Index));
    }

    static List<Vector3> ToTheMarket(CityScene c, Vector3 from)
    {
        var p = c.Plan;
        var net = new CityNetwork(p);
        var route = net.Route(net.Nearest(p.quay), net.Nearest(p.market));
        var way = new List<Vector3>();
        var (qf, qt) = CityPaving.QuayLine(p);
        var dir = (qt - qf).normalized;
        var standing = new Vector2(from.x - c.Centre.x, from.z - c.Centre.y);
        var onLine = qf + dir * Mathf.Clamp(Vector2.Dot(standing - qf, dir), 0f, (qt - qf).magnitude);
        float deck = CityPaving.QuayDeck(SeaInScene.Handed.Level);
        way.Add(c.World(new Vector3(onLine.x, deck, onLine.y)));
        way.Add(c.World(new Vector3(qf.x, Mathf.Max(deck, c.GroundLocal(qf)), qf.y)));
        foreach (var r in route)
            if (!c.Blocks.InMarket(r)) way.Add(c.World(new Vector3(r.x, c.GroundLocal(r), r.y)));
        foreach (var w in c.Blocks.MarketWayIn()) way.Add(c.World(new Vector3(w.x, c.GroundLocal(w), w.y)));
        return way;
    }

    static string Where(Vector3 v) => string.Format(Inv, "{0:0.00} {1:0.00} {2:0.00}", v.x, v.y, v.z);

    static Vector3 Read(string line)
    {
        var n = line.Split(' ');
        return new Vector3(float.Parse(n[0], Inv), float.Parse(n[1], Inv), float.Parse(n[2], Inv));
    }

    public static IEnumerator Saving(string folder, CityScene c, Boat b, System.Action film)
    {
        var s = Sailor.Mine;
        if (s == null || c == null || b == null) yield break;
        var walk = CityWalk.Logged(ToTheMarket(c, s.transform.position));
        float until = GameClock.Time + WalkFor;
        var market = c.World(new Vector3(c.Blocks.marketAt.x, 0f, c.Blocks.marketAt.y));
        while (GameClock.Time < until && walk != null && !walk.Done && !walk.Stuck)
        {
            film?.Invoke();
            yield return null;
        }
        var feet = s.transform.position;
        float fromMarket = new Vector2(feet.x - market.x, feet.z - market.z).magnitude;
        Say(string.Format(Inv, "walked from the quay to the market: {0}, {1:0} m walked, {2:0.0} m from the market's middle", walk == null ? "not begun" : walk.Done ? "reached" : walk.Stuck ? "STUCK at " + walk.StuckAt : "NOT reached", walk != null ? walk.walked : 0f, fromMarket));
        if (walk != null) Object.Destroy(walk.gameObject);
        yield return Wait(2f);
        ScreenCapture.CaptureScreenshot(Path.Combine(folder, "stay-market.png"));
        yield return Wait(1f);
        var menu = FindAnyObjectByType<PauseMenu>();
        if (menu == null)
        {
            Say("NOT saved: no menu");
            yield break;
        }
        menu.SaveNow();
        var lines = new[] { Where(b.transform.position), b.Afloat.TiedTo != null ? b.Afloat.TiedTo.Index.ToString(Inv) : "-1", Where(s.transform.position), b.design.name, s.Aboard ? "aboard" : "ashore" };
        File.WriteAllLines(Path.Combine(folder, SavedFile), lines);
        Say(string.Format(Inv, "saved at {0}: the {1} at ({2}) tied to {3}, the player {4} at ({5}), {6:0.0} m from the market's middle", c.Plan.name, b.design.name, lines[0], lines[1], lines[4], lines[2], fromMarket));
    }

    string folder;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Listen()
    {
        var args = System.Environment.GetCommandLineArgs();
        int i = System.Array.IndexOf(args, LoadedFlag);
        if (i < 0 || i + 1 >= args.Length || CityStart.In) return;
        new GameObject("City stay loaded").AddComponent<CityStay>().folder = args[i + 1];
    }

    int filmed;
    float nextFilm;

    void Film()
    {
        if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), CityVisit.FilmFlag) < 0 || !GameClock.Reached(nextFilm)) return;
        nextFilm = GameClock.Time + CityVisit.SailInFilmEvery;
        Directory.CreateDirectory(Path.Combine(folder, "film-loaded"));
        ScreenCapture.CaptureScreenshot(Path.Combine(folder, "film-loaded", (filmed++).ToString("0000") + ".png"));
    }

    IEnumerator Settle(float seconds)
    {
        float until = GameClock.Time + seconds;
        while (GameClock.Time < until)
        {
            Film();
            yield return null;
        }
    }

    IEnumerator Start()
    {
        var file = Path.Combine(folder, SavedFile);
        if (!File.Exists(file))
        {
            Say("FAILED: nothing saved at " + file);
            Quit();
            yield break;
        }
        var saved = File.ReadAllLines(file);
        var boatAt = Read(saved[0]);
        int tied = int.Parse(saved[1], Inv);
        var standing = Read(saved[2]);
        string boatName = saved[3];
        var args = System.Environment.GetCommandLineArgs();
        int early = System.Array.IndexOf(args, LoadAfterFlag);
        if (early >= 0 && early + 1 < args.Length && float.TryParse(args[early + 1], System.Globalization.NumberStyles.Float, Inv, out float after))
        {
            while (GameClock.RealSeconds < after || Sailor.Mine == null) yield return null;
            Say(string.Format(Inv, "loading {0:0.0} s of real time after the start", GameClock.RealSeconds));
        }
        else
        {
            float ready = GameClock.Time + ReadyWithin;
            while (GameClock.Time < ready && (Sailor.Mine == null || Islands.Instance == null || !Islands.Instance.Ready || Castaway.Instance == null || !Castaway.Instance.CanSkip)) yield return null;
            yield return Wait(3f);
        }
        var menu = FindAnyObjectByType<PauseMenu>();
        if (menu == null)
        {
            Say("FAILED: no menu");
            Quit();
            yield break;
        }
        float took = 0f;
        menu.LoadNow();
        float wait = GameClock.Time + CityWithin;
        var cities = CitiesInWorld.Instance;
        while (GameClock.Time < wait && (cities == null || !cities.LaidHere || menu.LoadingSave))
        {
            Film();
            yield return null;
            took += GameClock.FrameTookSeconds;
        }
        yield return Wait(1f);
        Measure("loaded", boatName, boatAt, tied, standing, took);
        ScreenCapture.CaptureScreenshot(Path.Combine(folder, "stay-loaded.png"));
        yield return Settle(LoadedSettle);
        Measure(string.Format(Inv, "{0:0} s after", LoadedSettle), boatName, boatAt, tied, standing, took);
        ScreenCapture.CaptureScreenshot(Path.Combine(folder, "stay-loaded-after.png"));
        yield return Wait(1f);
        Say("done");
        Quit();
    }

    static void Measure(string when, string boatName, Vector3 boatAt, int tied, Vector3 standing, float took)
    {
        Boat boat = null;
        foreach (var b in Every<Boat>.All)
            if (b != null && !b.Stowed && b.design.name == boatName && (boat == null || (b.transform.position - boatAt).sqrMagnitude < (boat.transform.position - boatAt).sqrMagnitude)) boat = b;
        var s = Sailor.Mine;
        var cities = CitiesInWorld.Instance;
        Say(string.Format(Inv, "{0} ({1:0.0} s real from the load): {2}; the {3} {4:0.00} m from where it was saved, tied to {5} (saved tied to {6}); the player {7:0.00} m from where they stood, {8}",
            when, took, cities != null && cities.LaidHere ? cities.Laid.Plan.name + " laid, " + cities.Posts + " quay posts" : "NO city laid",
            boatName, boat != null ? (boat.transform.position - boatAt).magnitude : float.NaN, boat != null && boat.Afloat.TiedTo != null ? boat.Afloat.TiedTo.Index.ToString(Inv) : "none", tied,
            s != null ? (s.transform.position - standing).magnitude : float.NaN, s == null ? "none" : s.Aboard ? "aboard" : s.Swimming ? "SWIMMING" : "on their feet"));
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
