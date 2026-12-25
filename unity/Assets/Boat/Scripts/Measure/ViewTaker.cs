using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

// The game takes its own pictures of a list of views (T52; ViewList, tools/views/views.mjs): started by "-views <file> <folder>" in a build, or by ViewTaker.Run in the Editor's Play mode, the same code either way. For each view it holds the clock and the weather, puts the camera (or the player, flown) at the place, waits for the islands and far shapes to be made, and saves the game's own frame as a PNG; a near thing can be taken away for a second picture and drawn alone for its outline, the camera can rock as on a raft, a layer (far or near) can be drawn alone, and a view can be filmed at 60 frames a second of the game's time, a survey's drifting slowly across its island and in toward it (T130, IslandSurvey) with what the island is drawn as at each frame (SurveyLook), after its arrival if asked: every island let go and the eye coming in from IslandSurvey.ArriveFrom out, filmed from before the island is raised (T131). A view taken alone is the same picture as in the whole set (T65): a raft laid for a deck view is held where it was laid (ViewHeld) however long the view waits for the islands, its sail squared once the view's weather is set, and a storm view's foam is built over the minute before its moment with the clock run up through it (FoamRunUp), as play would have it.
public class ViewTaker : MonoBehaviour
{
    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    const string TheViews = "the views";

    public const int ShownWidth = 1280, ShownHeight = 720;
    public const string SavedFlag = "-views-saved";

    public static int Width { get; private set; } = ShownWidth;
    public static int Height { get; private set; } = ShownHeight;

    public static void SaveAs(int width, int height)
    {
        Width = width;
        Height = height;
    }

    public static void SaveAs(string[] args)
    {
        int k = System.Array.IndexOf(args, SavedFlag);
        var size = k >= 0 && k + 1 < args.Length ? args[k + 1].Split('x') : null;
        if (size != null && size.Length == 2 && int.TryParse(size[0], NumberStyles.Integer, Inv, out int w) && int.TryParse(size[1], NumberStyles.Integer, Inv, out int h)) SaveAs(w, h);
        else SaveAs(ShownWidth, ShownHeight);
    }
    public const double Clock = 2400.0;

    public static double HeldClock(ViewSpec v) => v.clock is float hours ? hours * 3600.0 : Clock;
    public const float SettleSeconds = 3f;
    public const int SettleFrames = 90;
    public const float FoamRunSeconds = 60f;
    public const int FoamRunFrames = 600;
    const int OutlineLayer = 31, AloneLayer = 30;
    public static readonly Color SeaAloneOn = new(1f, 0f, 1f);

    public static bool Finished { get; private set; }
    public static string Said { get; private set; } = "";

    string file, folder;
    bool quit;
    int detailAsSet;
    readonly StringBuilder log = new();
    readonly List<string> pictures = new();
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public static void Run(string file, string folder, bool quit)
    {
        Finished = false;
        Said = "";
        SaveAs(CommandLine.Given);
        var go = new GameObject("View taker");
        var t = go.AddComponent<ViewTaker>();
        t.file = file;
        t.folder = folder;
        t.quit = quit;
    }

    void Say(string line)
    {
        log.AppendLine(line);
        Said = line;
        Debug.Log("VIEWS " + line);
        try { File.WriteAllText(Path.Combine(folder, "views.txt"), log.ToString()); } catch (IOException) { }
    }

    IEnumerator Start()
    {
        Application.runInBackground = true;
        Directory.CreateDirectory(folder);
        List<ViewSpec> views = null;
        try { views = ViewList.Parse(File.ReadAllText(file)); }
        catch (System.Exception e) { Say("could not read the views: " + e.Message); }
        if (views == null)
        {
            yield return Done();
            yield break;
        }
        float waitFrom = GameClock.Time;
        while ((!PlaceReady || Islands.Instance == null || !theSky.Here || !theSea.Here || GameClock.Time < 3f) && GameClock.Time - waitFrom < 120f) yield return null;
        var hud = FindFirstObjectByType<HelmHud>();
        if (hud != null) hud.enabled = false;
        var meter = FindFirstObjectByType<FrameMeter>();
        if (meter != null) meter.show = false;
        int detailWas = detailAsSet = Settings.Detail;
        bool givenWas = Settings.DetailGiven;
        Settings.DetailGiven = true;
        int pictureWas = Settings.PictureSize;
        Settings.PictureSize = PictureSizes.ByItself;
        float fovWas = Settings.Fov;
        float kmWas = Pace.Settings[global::WorldRadius.Km];
        Say($"{views.Count} views from {file}, {Screen.width}x{Screen.height} saved as {Width}x{Height}, {(Application.isEditor ? "the Editor" : "the build")}");
        float began = GameClock.Time;
        HoldWhatFloats();
        NobodyIsLost(true);
        foreach (var v in views)
        {
            float from = GameClock.Time;
            yield return Take(v);
            Say(string.Format(Inv, "  {0:0.0} s", GameClock.Time - from));
        }
        Settings.Detail = detailWas;
        Settings.DetailGiven = givenWas;
        Settings.PictureSize = pictureWas;
        Settings.Fov = fovWas;
        SettingsApplied.Apply(false);
        WorldRadius(kmWas);
        Say(string.Format(Inv, "all {0} views in {1:0.0} s", views.Count, GameClock.Time - began));
        yield return Done();
    }

    readonly List<ViewHeld> afloat = new();

    void HoldWhatFloats()
    {
        foreach (var boat in FindObjectsByType<Boat>(FindObjectsSortMode.None))
            if (!boat.Stowed && boat.Body != null) afloat.Add(ViewHeld.Hold(boat, boat.transform.position, boat.transform.eulerAngles.y, false));
    }

    static void NobodyIsLost(bool pictures)
    {
        if (WashUp.Instance != null) WashUp.Instance.enabled = !pictures;
    }

    IEnumerator Done()
    {
        foreach (var held in afloat)
            if (held != null) held.LetGo();
        NobodyIsLost(false);
        var sky = theSky.InScene;
        if (SeaFoam.Instance != null) SeaFoam.Instance.Free();
        GameClock.Hold(false);
        CloudFeature.Still = false;
        SprayClouds.Still = false;
        GameClock.GiveUpSource(TheViews);
        if (sky != null) { sky.force = null; sky.held = null; sky.heldFog = null; sky.driveSea = true; }
        Lightning.Held = null;
        var body = GameObject.Find("View figure");
        if (body != null) Destroy(body);
        Finished = true;
        if (quit)
        {
            yield return null;
            Application.Quit();
        }
        Destroy(gameObject);
    }

    static void WorldRadius(float km)
    {
        var wp = Pace.Settings;
        if (wp[global::WorldRadius.Km] == km) return;
        wp[global::WorldRadius.Km] = km;
        Pace.Change(wp);
    }

    static bool PlaceReady => CityViews.In ? CityViews.Laid : Village.Instance != null;

    sealed class Where
    {
        public Vector3 eye, island, bow, door, way;
        public Boat raft, ship;
        public Vector3 onRaft, onShip;
        public bool aroundRaft;
        public ViewHeld held;
        public float shipHeading;
        public GameObject thing;
        public SurveyStop survey;
        public FilmWay flight;
    }

    IEnumerator Take(ViewSpec v)
    {
        var sky = theSky.InScene;
        var sea = theSea.InScene;
        var cam = Camera.main;
        double held = HeldClock(v);
        viewClock = held;
        GameClock.AskSource(TheViews, GameClock.Rank.Measurer, () => viewClock);
        sky.SetHour(v.hour);
        Settings.Detail = v.detail ?? detailAsSet;
        Settings.Fov = v.fov;
        SettingsApplied.Apply(false);
        WorldRadius(v.worldKm ?? WorldShapes.NewGameKm);
        yield return null;
        yield return null;
        if (v.Rocks && v.place == "deck")
        {
            sky.driveSea = false;
            var sw = sea.weather;
            sw.swellHeight = v.rock.Value;
            sw.swellLength = 90f;
            sea.weather = sw;
        }
        if (v.place.StartsWith("castaway", System.StringComparison.Ordinal) && Castaway.Instance != null)
        {
            if (!Castaway.Instance.Begun) Castaway.Instance.Begin();
            for (int f = 0; f < 3000 && Castaway.Instance.Waiting; f++) yield return null;
        }
        if (!Place(v, out var w, out string why))
        {
            Say($"{v.name}: {why}");
            yield break;
        }
        if (!Yaw(v.yaw, w, out float yaw, out string noYaw))
        {
            Say($"{v.name}: {noYaw}");
            yield break;
        }
        Put(v, w, yaw, 0);
        Weather(v, w.eye);
        if (v.Rocks && v.place == "deck") sky.driveSea = false;
        GameObject thing = Near(v, w);
        if (v.cells != null) Cells(v, w);
        if (v.front > 0f && Front(v, w, ref yaw)) Put(v, w, yaw, 0);
        int frames = 0;
        float until = GameClock.Time + 60f;
        while (frames++ < 30) yield return null;
        while (FarShapes.Instance != null && !FarShapes.Instance.Ready && GameClock.Time < until) yield return null;
        bool farMade = FarShapes.Instance == null || FarShapes.Instance.Ready;
        until = GameClock.Time + 60f;
        while (Islands.Instance != null && !Islands.Instance.Ready && GameClock.Time < until) yield return null;
        bool islandsMade = Islands.Instance == null || Islands.Instance.Ready;
        if (theSea.InScene != null) theSea.InScene.LookAfresh();
        if (w.held != null) w.held.Again();
        if (SeaFoam.Instance != null && v.storm) yield return FoamRunUp(held);
        else if (SeaFoam.Instance != null) SeaFoam.Instance.Build(SettleFrames, SettleSeconds / SettleFrames);
        yield return Settle(SettleFrames, SettleSeconds);
        var moments = v.Rocks ? ViewSpec.RockMoments : 1;
        for (int m = 0; m < moments; m++)
        {
            string name = v.Rocks ? $"{v.name}-{m + 1}" : v.name;
            if (v.Rocks)
            {
                double at = held + v.RockClock(m);
                GameClock.AskSource(TheViews, GameClock.Rank.Measurer, () => at);
                yield return Settle(10, 0.3f);
            }
            if (!v.swimmer) Put(v, w, yaw, m);
            if (thing != null && (v.with == "figure" || v.with == "beside")) Near(v, w);
            bool apart = v.apart && thing != null;
            if (apart || v.noSea) GameClock.Hold(true);
            if (apart || v.noSea) CloudFeature.Still = true;
            if (SettlesTheSea(v) && theSea.InScene != null) theSea.InScene.SettleWaves();
            SprayClouds.Still = true;
            yield return null;
            if (v.rogue is { } peaksIn && theSea.InScene != null) RogueAt(theSea.InScene, peaksIn, v.rogueAhead);
            if (v.cells != null && ValleyChemShown.Instance != null) Say($"{name}: {ValleyChemShown.Instance.FlamesShown} flames shown, the tongues over {ValleyChemShown.Instance.FlamesSpan}, the eye at {Camera.main.transform.position}");
            yield return Shot(v, name);
            Record(v, name, apart);
            if (v.with.StartsWith("poles") && thing != null)
                foreach (var pole in ViewPoles.Boxes(thing, Camera.main)) Say($"{name}: {pole}");
            if (v.waves) WriteWaves(Path.Combine(folder, name + "-waves.txt"));
            if (v.noSea && theSea.Here)
            {
                if (v.again)
                {
                    yield return null;
                    yield return Shot(v, name + "-again");
                }
                Seen(theSea.InScene.gameObject, false);
                yield return null;
                yield return Shot(v, name + "-nosea");
                Seen(theSea.InScene.gameObject, true);
                if (!apart)
                {
                    CloudFeature.Still = false;
                    GameClock.Hold(false);
                }
            }
            if (apart)
            {
                Seen(thing, false);
                yield return null;
                yield return Shot(v, name + "-without");
                Seen(thing, true);
                yield return null;
                Outline(thing, Path.Combine(folder, name + "-outline.png"));
                CloudFeature.Still = false;
                GameClock.Hold(false);
            }
        }
        SprayClouds.Still = false;
        if (SeaFoam.Instance != null) SeaFoam.Instance.Free();
        if (w.flight != null) yield return Fly(v, w);
        else if (v.Films) yield return Film(v, w, yaw);
        var c = cam.transform.position;
        float up = Mathf.Asin(Mathf.Clamp(cam.transform.forward.y, -1f, 1f)) * Mathf.Rad2Deg;
        Say(string.Format(Inv, "{0}: eye {1:0.0},{2:0.0},{3:0.0} looking {4:0} degrees, {5:0} up; {6}{7}{8}", v.name, c.x, c.y, c.z, yaw, up,
            v.flown ? "the player flown there" : v.swimmer ? "the player swimming there" : "the camera set there", farMade ? "" : "; far shapes NOT all made", islandsMade ? "" : "; islands NOT all made"));
        Say($"{v.name}: {BenchViews.Drawn(SkyInScene.Handed.InScene, SeaInScene.Handed.InScene, c)}");
        if (thing != null && thing.name == "View figure") Seen(thing, false);
        if (thing != null && v.with.StartsWith("poles")) Destroy(thing);
        if (w.raft != null && w.raft.Sail != null) w.raft.Sail.set = 1f;
        if (w.held != null) w.held.LetGo();
        if (v.flown && Sailor.Mine != null) { Sailor.Mine.TestLook(() => null); Sailor.Mine.Fly(false); }
        if (v.swimmer && Sailor.Mine != null) { Sailor.Mine.TestLook(() => null); Sailor.Mine.TestDepth(null); }
        if (v.cells != null && ValleyChemShown.Instance is { } shown)
        {
            shown.Held = false;
            shown.Watched = null;
        }
    }

    void Cells(ViewSpec v, Where w)
    {
        var shown = ValleyChemShown.Instance;
        if (shown == null)
        {
            Say($"{v.name}: no valley chemistry in this scene");
            return;
        }
        shown.Watched = new Vector2(w.eye.x, w.eye.z);
        shown.Held = true;
        shown.Make();
        shown.Step();
        var (x, y) = shown.Valley.CellOf(IslandPlan.ValleyCentre + v.cellsAt);
        string did = "nothing done";
        if (v.cells == "fire" && shown.Valley.MeadowNear(x, y, out var meadow))
        {
            int lit = 0;
            shown.Deed(() => lit = shown.Valley.Light(meadow.x, meadow.y));
            did = $"a fire lit at cell {meadow.x},{meadow.y} ({lit} cells)";
        }
        else if (v.cells == "wet") shown.Deed(() => shown.Valley.Wet(x, y, ValleyChemShown.WetReach, ValleyChemShown.WetPower));
        if (v.cells == "wet") did = $"wet at cell {x},{y}";
        double began = GameClock.WorkerSeconds;
        int ticks = shown.RunAhead(v.cellsSeconds);
        var wind = shown.Valley.Wind;
        Say(string.Format(Inv, "{0}: the valley's cells: {1}, run {2} ticks in {3:0.0} s; {4} chunks awake, {5} cells burning; the wind toward {6:0} degrees at {7:0.0} m/s", v.name, did, ticks, GameClock.WorkerSeconds - began, shown.Valley.Awake, shown.Look.BurningCount, (Mathf.Atan2(wind.x, wind.y) * Mathf.Rad2Deg + 360f) % 360f, wind.magnitude));
    }

    readonly List<(int x, int y)> edge = new();

    public const int FrontAlongFrom = 24, FrontAlong = 32, FrontLeast = 6, FrontFacing = 12;

    bool Front(ViewSpec v, Where w, ref float yaw)
    {
        var shown = ValleyChemShown.Instance;
        if (shown == null || shown.Look == null) return false;
        var eye = new Vector2(w.eye.x, w.eye.z);
        shown.Look.PickEdge(eye, 300f, 100000, 0, edge);
        if (edge.Count == 0)
        {
            Say($"{v.name}: no burning edge to stand before");
            return false;
        }
        var best = edge[0];
        float bestD = float.MaxValue;
        foreach (var c in edge)
        {
            int along = 0;
            foreach (var o in edge)
            {
                int apart = Mathf.Max(Mathf.Abs(o.x - c.x), Mathf.Abs(o.y - c.y));
                if (apart >= FrontAlongFrom && apart <= FrontAlong) along++;
            }
            if (along < FrontLeast) continue;
            var at = shown.Drawn(c.x, c.y);
            float d = (new Vector2(at.x, at.z) - eye).sqrMagnitude;
            if (d < bestD) { bestD = d; best = c; }
        }
        var foot = shown.Drawn(best.x, best.y);
        int dx = 0, dy = 0;
        foreach (var o in edge)
            if (Mathf.Max(Mathf.Abs(o.x - best.x), Mathf.Abs(o.y - best.y)) <= FrontFacing)
            {
                var (ux, uy) = shown.Look.Unburnt(o.x, o.y);
                dx += ux;
                dy += uy;
            }
        float most = Mathf.Max(1f, Mathf.Max(Mathf.Abs(dx), Mathf.Abs(dy)));
        var away = shown.Drawn(best.x + Mathf.RoundToInt(dx / most * 8f), best.y + Mathf.RoundToInt(dy / most * 8f)) - foot;
        away.y = 0f;
        away = away.sqrMagnitude > 1e-4f ? away.normalized : Vector3.forward;
        var (ox, oy) = shown.Valley.CellOf(eye);
        float above = w.eye.y - shown.Drawn(ox, oy).y;
        var to = foot + away * v.front;
        var (tx, ty) = shown.Valley.CellOf(new Vector2(to.x, to.z));
        w.eye = new Vector3(to.x, shown.Drawn(tx, ty).y + above, to.z);
        yaw = Mathf.Atan2(foot.x - to.x, foot.z - to.z) * Mathf.Rad2Deg;
        Say(string.Format(Inv, "{0}: stood {1:0} m before the fire's edge at cell {2},{3}, looking toward {4:0} degrees", v.name, v.front, best.x, best.y, (yaw + 360f) % 360f));
        return true;
    }

    IEnumerator Film(ViewSpec v, Where w, float yaw)
    {
        string dir = Path.Combine(folder, v.FilmFolder);
        Directory.CreateDirectory(dir);
        double from = GameClock.Now;
        int frame = 0;
        float runs = v.dayRuns ?? 1f;
        var sky = theSky.InScene;
        if (v.dayRuns != null && sky != null)
        {
            sky.HourShift = Mathf.Repeat(Pace.Settings.ShiftBy(v.hour - Warmth.LocalHour(Pace.Settings.HourAt(from, 0f), w.eye.x), from, 0f, w.eye.x), Warmth.HoursADay);
            sky.dayByClock = true;
        }
        GameClock.AskSource(TheViews, GameClock.Rank.Measurer, () => from + frame * runs / ViewSpec.FilmRate);
        GameClock.StepEachFrame(runs / ViewSpec.FilmRate);
        var start = w.eye;
        var drifts = v.drift && w.survey != null;
        var state = drifts ? new StringBuilder(SurveyLook.Head + "\n") : null;
        float sea = theSea.Level;
        int arriving = drifts ? v.ArriveFrames : 0;
        if (arriving > 0)
        {
            w.eye = IslandSurvey.Arriving(w.survey, 0f, sea, v.fov);
            Put(v, w, yaw, 0);
            Islands.Instance?.DropAll();
        }
        for (; frame < arriving + v.FilmFrames; frame++)
        {
            if (drifts) w.eye = frame < arriving ? IslandSurvey.Arriving(w.survey, frame / (float)arriving, sea, v.fov) : IslandSurvey.Eye(w.survey, v.FilmFrames > 1 ? (frame - arriving) / (v.FilmFrames - 1f) : 0f, sea, v.fov);
            yield return null;
            if (!drifts) w.eye = start + v.FlownIn(frame, yaw);
            if (drifts || (!v.swimmer && (!v.flown || v.Moves))) Put(v, w, yaw + v.TurnedBy(frame), 0);
            DrawOffScreen();
            yield return new WaitForEndOfFrame();
            Save(Path.Combine(dir, v.FilmFrame(frame)), !v.lossless);
            if (drifts) state.AppendLine(SurveyLook.Line(frame, frame < arriving, w.survey, Village.Instance.seed, Camera.main.transform.position));
        }
        if (drifts) File.WriteAllText(Path.Combine(dir, "state.csv"), state.ToString());
        if (drifts) File.WriteAllText(Path.Combine(dir, "stop.txt"), string.Format(Inv, "{0} at {1:0},{2:0}, reach {3:0} m, seen from {4:0},{5:0}\n", w.survey.name, w.survey.centre.x, w.survey.centre.y, w.survey.reach, w.survey.from.x, w.survey.from.y));
        if (v.dayRuns != null && sky != null)
            Say(string.Format(Inv, "{0}: the day ran {1} times as fast, ended at x {2:0} at {3:0.00} h there, home's {4:0.00} h", v.name, runs, Camera.main.transform.position.x, sky.HourHere, sky.HourAt(GameClock.World)));
        GameClock.StepEachFrame(0f);
        GameClock.AskSource(TheViews, GameClock.Rank.Measurer, () => Clock);
        if (v.dayRuns != null && sky != null)
        {
            sky.dayByClock = false;
            sky.HourShift = 0f;
        }
        Say(string.Format(Inv, "{0}: a film of {1} frames at {2:0} a second of the game's time in {3}", v.name, frame, ViewSpec.FilmRate, v.FilmFolder));
    }

    public const int HeldMost = 3000;

    IEnumerator Fly(ViewSpec v, Where w)
    {
        string dir = Path.Combine(folder, v.FilmFolder);
        Directory.CreateDirectory(dir);
        double from = GameClock.Now;
        int frame = 0, saved = 0, held = 0, inside = 0;
        var cam = Camera.main;
        var sky = theSky.InScene;
        var said = new StringBuilder("frame,seconds,x,y,z,speed,hour,held\n");
        GameClock.AskSource(TheViews, GameClock.Rank.Measurer, () => from + frame / (double)FilmWay.Rate);
        GameClock.StepEachFrame(v.every / FilmWay.Rate);
        for (; frame < w.flight.Frames; frame += v.every, saved++)
        {
            var eye = w.flight.At(frame);
            sky.SetHour(eye.hour);
            cam.transform.SetPositionAndRotation(eye.at, eye.turn);
            cam.fieldOfView = Settings.Fov = eye.fov;
            DrawOffScreen();
            yield return new WaitForEndOfFrame();
            int waited = 0;
            while (waited < HeldMost && !AllMade())
            {
                GameClock.Hold(true);
                waited++;
                yield return new WaitForEndOfFrame();
            }
            if (waited > 0)
            {
                GameClock.Hold(false);
                held++;
            }
            Save(Path.Combine(dir, v.FilmFrame(saved)), !v.lossless);
            if (Physics.CheckSphere(eye.at, 1f, ~0, QueryTriggerInteraction.Ignore)) inside++;
            said.AppendLine(string.Format(Inv, "{0},{1:0.000},{2:0.0},{3:0.0},{4:0.0},{5:0},{6:0.000},{7}", saved, frame / FilmWay.Rate, eye.at.x, eye.at.y, eye.at.z, eye.speed, eye.hour, waited));
            yield return null;
        }
        File.WriteAllText(Path.Combine(dir, "flown.csv"), said.ToString());
        GameClock.StepEachFrame(0f);
        GameClock.AskSource(TheViews, GameClock.Rank.Measurer, () => Clock);
        Say(string.Format(Inv, "{0}: a flight of {1:0.0} s, {2} frames of it saved, one in {3}; {4} held until the land was made, {5} with the eye in something solid", v.name, w.flight.Seconds, saved, v.every, held, inside));
    }

    static bool AllMade() => (Islands.Instance == null || Islands.Instance.Ready) && (FarShapes.Instance == null || FarShapes.Instance.Ready);

    void WriteWaves(string path)
    {
        var sea = theSea.InScene;
        if (sea == null) return;
        var waves = sea.Waves;
        var text = new StringBuilder("toward_deg length_m height_m tag\n");
        var drawn = waves.waves;
        for (int i = 0; i < waves.drawn; i++)
        {
            var wave = drawn[i];
            text.AppendLine(string.Format(Inv, "{0:0.0} {1:0.00} {2:0.0000} {3:0}", (Mathf.Atan2(wave.dir.x, wave.dir.y) * Mathf.Rad2Deg + 360f) % 360f, 2f * Mathf.PI / wave.k, wave.a, wave.tag));
        }
        File.WriteAllText(path, text.ToString());
    }

    void Record(ViewSpec v, string name, bool apart)
    {
        var cam = Camera.main;
        var sea = theSea.InScene;
        float eyeUp = cam.transform.position.y - (sea != null ? sea.level : 0f);
        var rows = HorizonRows(cam, WorldShapes.Now.HorizonDip(eyeUp));
        var sun = RenderSettings.sun != null ? -RenderSettings.sun.transform.forward.y : 0f;
        var sunAt = RenderSettings.sun != null ? cam.WorldToViewportPoint(cam.transform.position - RenderSettings.sun.transform.forward * 1000f) : Vector3.back;
        string Q(string t) => "\"" + t + "\"";
        pictures.Add("{" + string.Join(", ",
            "\"name\": " + Q(name), "\"view\": " + Q(v.name), "\"file\": " + Q(name + ".png"),
            string.Format(Inv, "\"hour\": {0}, \"fov\": {1}, \"pitch\": {2}, \"eye\": {3:0.00}, \"sun\": {4:0.000}, \"world\": {5}", v.hour, cam.fieldOfView, v.pitch, eyeUp, sun, WorldShapes.Now.Radius / 1000f > 1e9f ? 0f : WorldShapes.Now.Radius / 1000f),
            string.Format(Inv, "\"rows\": [{0:0.0000}, {1:0.0000}, {2:0.0000}]", rows.x, rows.y, rows.z),
            sunAt.z > 0f ? string.Format(Inv, "\"sunAt\": [{0:0.0000}, {1:0.0000}]", sunAt.x, 1f - sunAt.y) : "\"sunAt\": null",
            string.Format(Inv, "\"under\": {0:0.00}", Underwater.UnderFor(cam.transform.position, Sailor.Mine)),
            string.Format(Inv, "\"seaHs\": {0:0.00}", theSea.InScene != null ? theSea.InScene.Waves.SignificantHeight : 0f),
            "\"layer\": " + Q(v.layer), "\"with\": " + Q(v.with), "\"high\": " + (v.high ? "true" : "false"), "\"flown\": " + (v.flown ? "true" : "false"), "\"loose\": " + v.loose.ToString(Inv),
            "\"without\": " + (apart ? Q(name + "-without.png") : "null"), "\"outline\": " + (apart ? Q(name + "-outline.png") : "null"),
            "\"nosea\": " + (v.noSea && sea != null ? Q(name + "-nosea.png") : "null")) + "}");
        try { File.WriteAllText(Path.Combine(folder, "pictures.json"), "[\n" + string.Join(",\n", pictures) + "\n]\n"); } catch (IOException) { }
    }

    public static Vector3 HorizonRows(Camera cam, float dip)
    {
        var eye = cam.transform.position;
        float Row(float x)
        {
            var ray = cam.ViewportPointToRay(new Vector3(x, 0.5f, 0f)).direction;
            ray.y = 0f;
            if (ray.sqrMagnitude < 1e-6f) ray = cam.transform.up;
            ray.y = 0f;
            if (ray.sqrMagnitude < 1e-6f) return -9f;
            var p = cam.WorldToViewportPoint(eye + ray.normalized * 1000f + Vector3.down * (1000f * dip));
            return p.z <= 0f ? -9f : 1f - p.y;
        }
        return new Vector3(Row(0f), Row(0.5f), Row(1f));
    }

    static double viewClock;

    static IEnumerator FoamRunUp(double held)
    {
        SeaFoam.Instance.Build(FoamRunFrames, FoamRunSeconds / FoamRunFrames);
        for (int n = 1; n <= FoamRunFrames; n++)
        {
            viewClock = held - FoamRunSeconds + (double)FoamRunSeconds * n / FoamRunFrames;
            yield return null;
        }
        viewClock = held;
    }

    static IEnumerator Settle(int frames, float seconds)
    {
        float until = GameClock.Time + seconds;
        for (int n = 0; n < frames || GameClock.Time < until; n++) yield return null;
    }

    static Vector3 Way(IslandPlan home) => new Vector3(home.villageWay.x, 0f, home.villageWay.y).normalized;

    static float Ground(IslandPlan home, Vector3 p, float sea)
    {
        float best = home.Height(new Vector2(p.x, p.z));
        foreach (var hit in Physics.RaycastAll(p + Vector3.up * 60f, Vector3.down, 120f))
            if (hit.rigidbody == null && hit.point.y > best) best = hit.point.y;
        return Mathf.Max(best, sea);
    }

    public const string FloraPlace = "flora-";

    static float[] Numbers(string place)
    {
        int colon = place.IndexOf(':');
        if (colon < 0) return new float[0];
        var parts = place.Substring(colon + 1).Split(',');
        var n = new float[parts.Length];
        for (int i = 0; i < parts.Length; i++) n[i] = float.Parse(parts[i], NumberStyles.Float, Inv);
        return n;
    }

    static float N(float[] n, int i) => i < n.Length ? n[i] : 0f;

    static ForestCliffs cliffsMade;

    static ForestCliffs CliffsOf(IslandPlan plan)
    {
        if (cliffsMade == null || cliffsMade.seed != plan.seed || cliffsMade.centre != plan.centre) cliffsMade = ForestCliffs.Of(plan);
        return cliffsMade;
    }


    static bool Place(ViewSpec v, out Where w, out string why)
    {
        w = new Where();
        why = null;
        if (CityViews.In) return AtTheCity(v, w, out why);
        var village = Village.Instance;
        int seed = village.seed;
        var home = IslandPlan.Home(seed);
        var way = Way(home);
        var side = new Vector3(way.z, 0f, -way.x);
        float sea = SeaInScene.Handed.Level;
        var n = Numbers(v.place);
        string kind = v.place.Split(':')[0];
        w.bow = w.door = w.way = way;
        switch (kind)
        {
            case "sea":
                w.eye = village.DockHead + way * N(n, 0) + side * N(n, 2);
                w.eye.y = sea + N(n, 1);
                break;
            case "dock":
                w.eye = village.DockHead + way * N(n, 0);
                w.eye.y = Ground(home, w.eye, sea) + N(n, 1);
                break;
            case "hill":
                {
                    w.island = new Vector3(home.village.x, 0f, home.village.y);
                    var dv = w.island - home.path.top;
                    dv.y = 0f;
                    w.eye = home.path.top + dv.normalized * N(n, 0);
                    w.eye.y = Ground(home, w.eye, sea) + 1.7f;
                    break;
                }
            case "hut":
                {
                    var h = village.Huts[(int)N(n, 0)];
                    w.eye = h.middle + Vector3.up * (HutPlan.FloorUp + 1.6f);
                    w.door = h.Door - h.middle;
                    break;
                }
            case "deck":
                {
                    var rafts = OwnRafts.Instance;
                    if (rafts == null || rafts.rafts.Length == 0) { why = "no spare raft"; return false; }
                    w.raft = rafts.rafts[0];
                    bool stowed = w.raft.Stowed;
                    var laid = village.DockHead + way * 60f;
                    var laidTurned = Quaternion.LookRotation(way, Vector3.up);
                    rafts.Lay(w.raft, laid, laidTurned);
                    if (w.raft.Sail != null) w.raft.Sail.set = v.with == "mast" ? 0f : 1f;
                    if (!v.Rocks) w.held = ViewHeld.Hold(w.raft, laid, laidTurned.eulerAngles.y, stowed);
                    w.eye = w.raft.transform.position - way * 1.6f;
                    w.eye.y = sea + 1.9f;
                    w.onRaft = (w.raft.transform.Find("Look") ?? w.raft.transform).InverseTransformPoint(w.eye);
                    break;
                }
            case "raft":
                {
                    var rafts = OwnRafts.Instance;
                    if (rafts == null || rafts.rafts.Length == 0) { why = "no spare raft"; return false; }
                    w.raft = rafts.rafts[0];
                    rafts.Lay(w.raft, village.DockHead + way * 60f, Quaternion.LookRotation(way, Vector3.up));
                    if (w.raft.Sail != null) w.raft.Sail.set = v.with == "mast" ? 0f : 1f;
                    var frame = w.raft.transform.Find("Look") ?? w.raft.transform;
                    w.onRaft = new Vector3(N(n, 0), N(n, 1), N(n, 2));
                    w.aroundRaft = true;
                    w.eye = frame.TransformPoint(w.onRaft);
                    w.island = frame.position;
                    w.bow = frame.forward;
                    break;
                }
            case "castaway":
                {
                    var cast = Castaway.Instance;
                    if (cast == null || cast.Waiting || !cast.Begun) { why = "the wreck is not laid"; return false; }
                    var turn = cast.SiteTurn;
                    w.eye = cast.Site + turn * new Vector3(N(n, 0), N(n, 1), N(n, 2));
                    w.island = cast.Site + turn * new Vector3(N(n, 3), 0f, N(n, 4));
                    w.bow = turn * Vector3.forward;
                    break;
                }
            case "canoe":
                {
                    var yard = CanoeYard.Instance;
                    if (yard == null || yard.LaunchNow() is not Boat canoe) { why = "no village canoe"; return false; }
                    w.raft = canoe;
                    var frame = canoe.transform.Find("Look") ?? canoe.transform;
                    w.onRaft = new Vector3(N(n, 0), N(n, 1), N(n, 2));
                    w.aroundRaft = true;
                    w.eye = frame.TransformPoint(w.onRaft);
                    w.island = frame.position;
                    w.bow = frame.forward;
                    break;
                }
            case "palm":
                {
                    Transform best = PalmStand.Lift(village.DockHead, 30f);
                    float bd = float.MaxValue;
                    foreach (var lg in Resources.FindObjectsOfTypeAll<LODGroup>())
                    {
                        var t = lg.transform;
                        if (best != null || t.name != "Palm" || !t.gameObject.scene.IsValid()) continue;
                        float d = (t.position - village.DockHead).magnitude;
                        if (d < bd && d > 30f) { bd = d; best = t; }
                    }
                    if (best == null) { why = "no palm"; return false; }
                    w.eye = best.position - way * 7f;
                    w.eye.y = Ground(home, w.eye, sea) + 1.7f;
                    w.island = best.position;
                    w.thing = best.gameObject;
                    break;
                }
            case var off when ViewIsland.Of(off, seed, home, out var island):
                {
                    var from = island.Off(N(n, 0));
                    w.eye = new Vector3(from.x, sea + N(n, 1), from.y);
                    w.island = new Vector3(island.middle.x, 0f, island.middle.y);
                    break;
                }
            case var fk when fk.StartsWith(FloraPlace, System.StringComparison.Ordinal):
                {
                    var wanted = (FloraKind)System.Enum.Parse(typeof(FloraKind), fk.Substring(FloraPlace.Length), true);
                    var from = new Vector3(village.DockHead.x, 0f, village.DockHead.z);
                    var near = new List<(float away, Vector3 at, Vector3 size)>();
                    foreach (var stand in FloraStand.Standing)
                        foreach (var p in stand.Placed)
                            if (p.kind == wanted) near.Add(((p.at - from).magnitude, p.at, p.size));
                    if (near.Count == 0) { why = "no " + wanted; return false; }
                    near.Sort((a, b) => a.away.CompareTo(b.away));
                    var (_, foot, size) = near[Mathf.Clamp(n.Length > 3 ? (int)N(n, 3) : 0, 0, near.Count - 1)];
                    var toward = from - foot;
                    toward.y = 0f;
                    toward = Quaternion.Euler(0f, n.Length > 2 ? N(n, 2) : 0f, 0f) * (toward.sqrMagnitude > 1e-4f ? toward.normalized : Vector3.forward);
                    w.eye = foot + toward * (N(n, 0) + 0.5f * Mathf.Max(size.x, size.z));
                    w.eye.y = Ground(home, w.eye, sea) + N(n, 1);
                    w.island = foot + Vector3.up * size.y * 0.5f;
                    break;
                }
            case "falls":
                {
                    var plan = IslandPlan.Forest(seed);
                    var t = plan.tall;
                    var down = -t.FallsWay;
                    var at = t.Pool + down * N(n, 0) + new Vector2(-down.y, down.x) * (n.Length > 2 ? N(n, 2) : 0f);
                    w.eye = new Vector3(at.x, 0f, at.y);
                    w.eye.y = Ground(plan, w.eye, sea) + N(n, 1);
                    var lip = t.Pool - down * (TallLand.PoolBack + 1f);
                    w.island = new Vector3(lip.x, t.fallsHigh, lip.y);
                    break;
                }
            case "stream":
                {
                    var plan = IslandPlan.Forest(seed);
                    var line = plan.tall.stream;
                    float want = N(n, 0), along = 0f;
                    Vector2 at = line[0], down = Vector2.up;
                    for (int k = 1; k < line.Count; k++)
                    {
                        float length = (line[k] - line[k - 1]).magnitude;
                        down = (line[k] - line[k - 1]) / Mathf.Max(length, 1e-4f);
                        at = line[k];
                        if (along + length >= want)
                        {
                            at = line[k - 1] + down * (want - along);
                            break;
                        }
                        along += length;
                    }
                    var eye = at + new Vector2(-down.y, down.x) * (n.Length > 2 ? N(n, 2) : 4f) - down * (n.Length > 3 ? N(n, 3) : 0f);
                    w.eye = new Vector3(eye.x, 0f, eye.y);
                    w.eye.y = Ground(plan, w.eye, sea) + N(n, 1);
                    w.island = new Vector3(at.x, Ground(plan, new Vector3(at.x, 0f, at.y), sea), at.y);
                    break;
                }
            case "seacliff":
            case "seacliffunder":
            case "fallsbehind":
                {
                    var plan = IslandPlan.Forest(seed);
                    var cliffs = CliffsOf(plan);
                    var c2 = plan.centre;
                    var frame = cliffs.sea.frame;
                    if (kind == "seacliff")
                    {
                        float along = Mathf.Clamp(N(n, 0), 0f, frame.length);
                        var at = frame.World(along, N(n, 1)) + c2;
                        w.eye = new Vector3(at.x, sea + N(n, 2), at.y);
                        var face = frame.World(Mathf.Clamp(along + (n.Length > 3 ? N(n, 3) : 0f), 0f, frame.length), 0f) + c2;
                        w.island = new Vector3(face.x, Mathf.Max(N(n, 2) * 0.5f, n.Length > 4 ? N(n, 4) : 12f), face.y);
                    }
                    else if (kind == "seacliffunder")
                    {
                        var (spot, ground) = ForestCliffs.UnderOverhang(cliffs, N(n, 0));
                        var at = spot + c2;
                        w.eye = new Vector3(at.x, ground + N(n, 1), at.y);
                        frame.Frame(spot, out float spotAlong, out _);
                        var outward = frame.Out(Mathf.Clamp(spotAlong, 0f, frame.length));
                        var look = at + outward * 30f + new Vector2(-outward.y, outward.x) * (n.Length > 2 ? N(n, 2) : 0f);
                        w.island = new Vector3(look.x, sea + 2f, look.y);
                    }
                    else
                    {
                        var falls = cliffs.falls.frame;
                        var at = falls.World(ForestCliffs.FallsReach + N(n, 0), -2.5f) + c2;
                        w.eye = new Vector3(at.x, cliffs.beds.bench + N(n, 1), at.y);
                        var look = falls.World(ForestCliffs.FallsReach + (n.Length > 2 ? N(n, 2) : 0f), 12f) + c2;
                        w.island = new Vector3(look.x, cliffs.beds.bench + 1.5f, look.y);
                    }
                    break;
                }
            case "shrine":
            case "shrineout":
                {
                    var plan = IslandPlan.Forest(seed);
                    var shrine = OldShrine.Of(plan, xz => plan.Height(xz));
                    float aside = n.Length > 2 ? N(n, 2) : 0f;
                    var panels = shrine.at - shrine.outward * OldShrine.Back + shrine.readerRight * aside;
                    var at = kind == "shrine" ? panels + shrine.outward * N(n, 0) : shrine.at + shrine.outward * N(n, 0) + shrine.readerRight * aside;
                    w.eye = new Vector3(at.x, 0f, at.y);
                    w.eye.y = Ground(plan, w.eye, sea) + N(n, 1);
                    var look = kind == "shrine" ? panels : shrine.at + shrine.outward * 600f;
                    w.island = new Vector3(look.x, kind == "shrine" ? shrine.level + OldShrine.PlinthHigh + OldShrine.PanelHigh * 0.55f : sea, look.y);
                    break;
                }
            case "fallsbow":
                {
                    var plan = IslandPlan.Forest(seed);
                    var t = plan.tall;
                    var toSun = -RenderSettings.sun.transform.forward;
                    var flat = new Vector2(toSun.x, toSun.z);
                    float up = Mathf.Asin(Mathf.Clamp(toSun.y, -1f, 1f));
                    float turn = Mathf.Acos(Mathf.Clamp(Mathf.Cos(41.2f * Mathf.Deg2Rad) / Mathf.Max(Mathf.Cos(up), 0.05f), -1f, 1f)) * (n.Length > 2 && N(n, 2) < 0f ? -1f : 1f);
                    var bowWay = flat.sqrMagnitude > 1e-6f ? flat.normalized : Vector2.up;
                    float c = Mathf.Cos(turn), sn = Mathf.Sin(turn);
                    bowWay = new Vector2(bowWay.x * c - bowWay.y * sn, bowWay.x * sn + bowWay.y * c);
                    var mist = t.Pool - t.FallsWay * 3f;
                    var at = mist + bowWay * N(n, 0);
                    w.eye = new Vector3(at.x, 0f, at.y);
                    w.eye.y = Ground(plan, w.eye, sea) + N(n, 1);
                    w.island = new Vector3(mist.x, t.poolLevel + 4f, mist.y);
                    break;
                }
            case "valley":
                {
                    var isle = IslandPlan.Valley(seed);
                    if (isle == null) { why = "no valley isle handed in"; return false; }
                    var at = isle.centre + new Vector2(N(n, 0), N(n, 1));
                    w.eye = new Vector3(at.x, 0f, at.y);
                    w.eye.y = Ground(isle, w.eye, sea) + N(n, 2);
                    w.island = new Vector3(isle.centre.x, 0f, isle.centre.y);
                    break;
                }
            case "way":
                if (v.way == null || !File.Exists(v.way)) { why = "no such way: " + v.way; return false; }
                w.flight = ViewList.Way(File.ReadAllText(v.way));
                w.eye = w.flight.At(0).at;
                w.island = w.eye + w.flight.At(0).turn * Vector3.forward;
                break;
            case "xyz":
                w.eye = new Vector3(N(n, 0), N(n, 1), N(n, 2));
                break;
            case "ground":
                w.eye = new Vector3(N(n, 0), 0f, N(n, 1));
                w.eye.y = Ground(home, w.eye, sea) + N(n, 2);
                break;
            case "survey":
                {
                    var stops = Surveyed(seed);
                    int at = (int)N(n, 0);
                    if (at < 0 || at >= stops.Count) { why = $"no survey stop {at} of {stops.Count}"; return false; }
                    w.survey = stops[at];
                    w.eye = IslandSurvey.Eye(w.survey, 0f, sea, v.fov);
                    w.island = new Vector3(w.survey.centre.x, 0f, w.survey.centre.y);
                    break;
                }
            case "ship":
                {
                    var berth = OwnRafts.Instance;
                    var ship = berth == null ? null : berth.ship != null && !berth.ship.Stowed ? berth.ship : berth.LayShip();
                    if (ship == null) { why = "no ship"; return false; }
                    if (v.aboard.HasValue && ship.Bilge != null) ship.Bilge.Show(v.aboard.Value);
                    if (n.Length > 3 || v.aboard.HasValue)
                    {
                        if (n.Length > 3) ship.Afloat.RestHeel = N(n, 3);
                        ship.Afloat.Settle();
                    }
                    w.ship = ship;
                    w.onShip = new Vector3(N(n, 0), N(n, 1), N(n, 2));
                    w.shipHeading = ship.transform.eulerAngles.y;
                    w.eye = ship.transform.TransformPoint(w.onShip);
                    w.bow = ship.transform.forward;
                    w.island = ship.transform.position;
                    break;
                }
            default:
                why = "no such place: " + v.place;
                return false;
        }
        return true;
    }

    static int surveyedSeed = int.MinValue;
    static List<SurveyStop> surveyed;

    static List<SurveyStop> Surveyed(int seed)
    {
        if (surveyed == null || surveyedSeed != seed)
        {
            surveyed = IslandSurvey.Stops(seed);
            surveyedSeed = seed;
        }
        return surveyed;
    }

    static bool AtTheCity(ViewSpec v, Where w, out string why)
    {
        why = null;
        string kind = v.place.Split(':')[0];
        if (kind != "quay")
        {
            why = "in the city's scene the only place is quay:<out>,<up>[,<side>], not " + v.place;
            return false;
        }
        var n = Numbers(v.place);
        float sea = SeaInScene.Handed.Level;
        CityViews.Quay(N(n, 0), N(n, 1), N(n, 2), sea, out w.eye, out var way, out w.island);
        w.way = w.bow = w.door = way;
        return true;
    }

    static bool Yaw(string yaw, Where w, out float degrees, out string why)
    {
        degrees = 0f;
        why = null;
        int sign = yaw.IndexOfAny(new[] { '+', '-' }, 1);
        string head = sign > 0 ? yaw.Substring(0, sign) : yaw;
        float off = 0f;
        if (sign > 0 && !float.TryParse(yaw.Substring(sign), NumberStyles.Float, Inv, out off))
        {
            why = "no such direction: " + yaw;
            return false;
        }
        Vector3? dir = head switch
        {
            "out" => w.way,
            "in" => -w.way,
            "sun" => -RenderSettings.sun.transform.forward,
            "village" when !CityViews.In => VillageFrom(w.eye),
            "island" => w.island - w.eye,
            "survey" => w.survey != null ? new Vector3(Mathf.Sin(IslandSurvey.Yaw(w.survey) * Mathf.Deg2Rad), 0f, Mathf.Cos(IslandSurvey.Yaw(w.survey) * Mathf.Deg2Rad)) : null,
            "bow" => w.bow,
            "door" => w.door,
            "ship" => OwnRafts.Instance != null && OwnRafts.Instance.ship != null && !OwnRafts.Instance.ship.Stowed ? OwnRafts.Instance.ship.transform.position - w.eye : null,
            _ => null,
        };
        if (dir is { } d)
        {
            d.y = 0f;
            degrees = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg + off;
            return true;
        }
        if (head == "ship")
        {
            why = "looks at the ship, and no ship is laid in this list (a view placed at the ship lays it)";
            return false;
        }
        if (!float.TryParse(head, NumberStyles.Float, Inv, out float given))
        {
            why = "no such direction: " + yaw;
            return false;
        }
        degrees = given + off;
        return true;
    }

    static Vector3 VillageFrom(Vector3 eye)
    {
        var home = IslandPlan.Home(Village.Instance.seed);
        return new Vector3(home.village.x, eye.y, home.village.y) - eye;
    }

    public const float RaftTiltShare = 0.6f;

    static void Put(ViewSpec v, Where w, float yaw, int moment)
    {
        var cam = Camera.main;
        var helm = FindFirstObjectByType<Helm>();
        var eye = w.eye;
        if (w.ship != null)
        {
            eye = w.ship.transform.TransformPoint(w.onShip);
            yaw += Mathf.DeltaAngle(w.shipHeading, w.ship.transform.eulerAngles.y);
        }
        var turn = Quaternion.Euler(-v.pitch, yaw, 0f);
        if (w.raft != null)
        {
            var t = w.raft.transform.Find("Look") ?? w.raft.transform;
            if (w.aroundRaft) eye = t.TransformPoint(w.onRaft);
            else if (v.Rocks)
            {
                eye = t.TransformPoint(w.onRaft);
                turn = Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(Vector3.up, t.up), RaftTiltShare) * turn;
            }
            else
            {
                eye = t.position - Way(IslandPlan.Home(Village.Instance.seed)) * 1.6f;
                eye.y = (SeaInScene.Handed.Level) + 1.9f;
            }
        }
        else if (v.Rocks)
        {
            float phase = 2f * Mathf.PI * v.RockClock(moment) / ViewSpec.RockPeriod;
            eye += Vector3.up * (v.rock.Value * 0.5f * Mathf.Sin(phase));
            turn = Quaternion.Euler(-v.pitch + 2f * v.rock.Value * Mathf.Sin(phase + 1.3f), yaw, 4f * v.rock.Value * Mathf.Sin(phase + 0.4f));
        }
        if (v.swimmer)
        {
            var s = Sailor.Mine;
            if (s != null)
            {
                if (helm != null && helm.overview != null) helm.overview.enabled = false;
                s.enabled = true;
                s.Fly(false);
                float level = SeaInScene.Handed.Level, water = SeaInScene.Handed.Here ? SeaInScene.Handed.HeightAt(eye) : level;
                var look = turn * Vector3.forward;
                s.Strand(new Vector3(eye.x, water + s.headAbove - s.standHeight, eye.z), yaw);
                s.TestDepth(Mathf.Max(0f, level - eye.y) + s.headAbove);
                s.TestLook(() => Camera.main.transform.position + look * 1000f);
                return;
            }
        }
        if (v.flown)
        {
            var s = Sailor.Mine;
            if (s != null)
            {
                if (helm != null && helm.overview != null) helm.overview.enabled = false;
                s.enabled = true;
                s.Fly(true);
                var look = turn * Vector3.forward;
                s.Strand(eye - Vector3.up * s.standHeight, yaw);
                s.TestLook(() => Camera.main.transform.position + look * 1000f);
                return;
            }
        }
        if (helm != null)
        {
            helm.Aboard(false);
            if (helm.overview != null) helm.overview.enabled = false;
        }
        cam.transform.SetPositionAndRotation(eye, turn);
        cam.fieldOfView = v.fov;
    }

    static void Weather(ViewSpec v, Vector3 eye)
    {
        var sky = SkyInScene.Handed.InScene;
        var sea = SeaInScene.Handed.InScene;
        var e2 = new Vector2(eye.x, eye.z);
        sky.force = !v.storm && !v.line && v.sky.Count > 0 ? ViewList.Sky(v, 0f) : null;
        if (v.line)
        {
            var under = ViewList.Sky(v, 0.4f);
            int seed = sky.seed;
            sky.held = (at, into) =>
            {
                WeatherCells.Hold(seed, e2, under, into);
                StormLine.Hold(seed, e2, v.lineKm, v.lineBearing, v.lineStrength, v.lineGap, v.lineBare, into);
            };
        }
        else if (v.storm)
        {
            var hold = ViewWeather.Under(2f, ViewList.Sky(v, 0.4f)).WithStorm(v.stormKm, v.stormBearing, v.stormSize);
            int seed = sky.seed;
            sky.held = (at, into) =>
            {
                WeatherCells.Hold(seed, e2, hold.sky, into);
                Storms.Hold(seed, hold.StormFrom(e2), v.stormSize, into, true);
            };
        }
        else sky.held = null;
        if (!v.flash) Lightning.Held = null;
        else if (v.flashOff) Lightning.Held = (Vector3.zero, false, 0f);
        else
        {
            float b = v.flashBearing * Mathf.Deg2Rad, d = v.flashKm * 1000f;
            Lightning.Held = (new Vector3(eye.x + Mathf.Sin(b) * d, sky.cloudBase + 600f, eye.z + Mathf.Cos(b) * d), v.bolt, 1f);
        }
        sky.heldFog = v.fog is { } f ? new Fog.Amounts { fog = f } : null;
        if (v.wind is { } wind)
        {
            sky.driveSea = false;
            SeaOfWind(sea, wind, v.windTo);
        }
        else sky.driveSea = true;
    }

    public static void SeaOfWind(Sea sea, float wind, float? toward = null)
    {
        var weather = SeaWeather.OfWind(wind);
        if (toward is { } degrees) weather.windToward = new Vector2(Mathf.Sin(degrees * Mathf.Deg2Rad), Mathf.Cos(degrees * Mathf.Deg2Rad));
        sea.weather = weather;
    }

    public static bool SettlesTheSea(ViewSpec v) => v.waves || v.wind != null;

    static void RogueAt(Sea sea, float peaksIn, float ahead)
    {
        var look = Camera.main.transform.forward;
        var eye = Camera.main.transform.position + new Vector3(look.x, 0f, look.z).normalized * ahead;
        var wind = sea.WindAt(eye);
        var way = new Vector2(wind.x, wind.z);
        float hs = sea.Waves.SignificantHeight;
        var meteors = Meteors.Here;
        long risesAt = meteors.TickNow - (long)System.Math.Round((StormRogues.SecondsToPeak(hs) - peaksIn) * meteors.TicksPerSecond);
        meteors.StormRogue(new Vector3(eye.x, 0f, eye.z), way.sqrMagnitude > 1e-6f ? way.normalized : Vector2.up, hs, risesAt);
    }

    static GameObject Near(ViewSpec v, Where w)
    {
        switch (v.with)
        {
            case "figure":
            case "beside":
                {
                    var body = GameObject.Find("View figure");
                    var rb = body != null ? body.GetComponent<RobotBody>() : RobotBody.Make("View figure", false, 2);
                    if (rb == null) return null;
                    var cam = Camera.main.transform;
                    var f = cam.forward;
                    f.y = 0f;
                    f.Normalize();
                    var r = new Vector3(f.z, 0f, -f.x);
                    bool beside = v.with == "beside";
                    var eyes = beside ? cam.position + r * 1.5f + f * 2.5f : cam.position + f * 4f;
                    eyes.y = cam.position.y - 0.1f;
                    var face = beside ? -f + r * 0.3f : r;
                    rb.Pose(eyes, Mathf.Atan2(face.x, face.z) * Mathf.Rad2Deg, 0f, 0f, false, 0f, null, null);
                    Seen(rb.gameObject, true);
                    return rb.gameObject;
                }
            case "torch":
                return StandATorch();
            case "poles":
                return ViewPoles.Stand(Camera.main.transform);
            case "poles-far":
                return ViewPoles.Stand(Camera.main.transform, true);
            case "palm":
                return w.thing;
            case "sail":
            case "mast":
                return w.raft != null ? w.raft.gameObject : null;
            default:
                {
                    var body = GameObject.Find("View figure");
                    if (body != null) Seen(body, false);
                    return null;
                }
        }
    }

    static GameObject StandATorch()
    {
        var things = LooseThings.Instance;
        var x = things != null ? things.Find(Torches.FirstId + Torches.OnPosts) : null;
        if (x == null || !x.TryGetComponent(out Torch torch)) return null;
        var cam = Camera.main.transform;
        var f = cam.forward;
        f.y = 0f;
        f.Normalize();
        var r = new Vector3(f.z, 0f, -f.x);
        var at = cam.position + f * 0.9f - r * 0.7f;
        if (Physics.Raycast(at + Vector3.up * 30f, Vector3.down, out var hit, 60f, ~0, QueryTriggerInteraction.Ignore)) at.y = hit.point.y;
        at.y += Torches.Length * 0.5f - Torches.SunkIn;
        float yaw = Mathf.Atan2(f.x, f.z) * Mathf.Rad2Deg;
        things.Stand(x, -1, at, Torches.Upright(yaw));
        torch.Flame = 1f;
        return x.gameObject;
    }

    static void Seen(GameObject thing, bool on)
    {
        foreach (var r in thing.GetComponentsInChildren<Renderer>(true)) r.enabled = on;
    }

    static bool Keeps(Renderer r, string layer, Vector3 eye)
    {
        var t = r.transform;
        bool sea = SeaInScene.Handed.Here && t.IsChildOf(SeaInScene.Handed.InScene.transform);
        if (layer == "sea") return sea;
        if (layer == "nosea") return !sea;
        if (layer == "far")
        {
            foreach (var owner in new MonoBehaviour[] { SeaInScene.Handed.InScene, SkyInScene.Handed.InScene, Underwater.Instance })
                if (owner != null && t.IsChildOf(owner.transform)) return true;
            return false;
        }
        if ((t.position - eye).sqrMagnitude > 40f * 40f) return false;
        var s = Sailor.Mine;
        if (s != null && t.IsChildOf(s.transform)) return true;
        if (r.GetComponentInParent<Arms>() != null) return true;
        var body = r.GetComponentInParent<RobotBody>();
        if (body != null && body.name != "View figure" && s != null && (body.transform.position - s.transform.position).sqrMagnitude < 9f) return true;
        return r.GetComponentInParent<Boat>() != null;
    }

    IEnumerator Shot(ViewSpec v, string name)
    {
        var cam = Camera.main;
        var moved = new List<(GameObject go, int layer)>();
        var clearWas = cam.clearFlags;
        var backWas = cam.backgroundColor;
        int maskWas = cam.cullingMask;
        if (v.layer != "all")
        {
            var eye = cam.transform.position;
            foreach (var r in Resources.FindObjectsOfTypeAll<Renderer>())
                if (r.gameObject.scene.IsValid() && r.gameObject.layer != AloneLayer && Keeps(r, v.layer, eye)) { moved.Add((r.gameObject, r.gameObject.layer)); r.gameObject.layer = AloneLayer; }
            cam.cullingMask = 1 << AloneLayer;
            if (v.layer == "near" || v.layer == "sea")
            {
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = v.layer == "sea" ? SeaAloneOn : new Color(0.5f, 0.5f, 0.5f);
            }
            yield return null;
            yield return null;
        }
        DrawOffScreen();
        yield return new WaitForEndOfFrame();
        Save(Path.Combine(folder, name + ".png"));
        if (v.layer != "all")
        {
            foreach (var (go, layer) in moved) if (go != null) go.layer = layer;
            cam.cullingMask = maskWas;
            cam.clearFlags = clearWas;
            cam.backgroundColor = backWas;
        }
    }

    static RenderTexture drawnInto;

    public static void DrawOffScreen()
    {
        var cam = Camera.main;
        if (cam == null) return;
        int sw = Screen.width, sh = Screen.height;
        if (drawnInto == null || drawnInto.width != sw || drawnInto.height != sh)
        {
            if (drawnInto != null)
            {
                drawnInto.Release();
                Destroy(drawnInto);
            }
            drawnInto = new RenderTexture(sw, sh, 24, RenderTextureFormat.ARGB32) { name = "The views' frame", antiAliasing = Mathf.Max(1, QualitySettings.antiAliasing) };
        }
        cam.targetTexture = drawnInto;
    }

    public static void Save(string path, bool jpg = false)
    {
        var cam = Camera.main;
        if (drawnInto == null || cam.targetTexture != drawnInto)
        {
            DrawOffScreen();
            cam.Render();
        }
        var full = drawnInto;
        int sw = full.width, sh = full.height;
        float aspect = (float)Width / Height;
        var scale = Vector2.one;
        if ((float)sw / sh > aspect) scale.x = sh * aspect / sw;
        else scale.y = sw / aspect / sh;
        var offset = new Vector2((1f - scale.x) * 0.5f, (1f - scale.y) * 0.5f);
        var small = new RenderTexture(Width, Height, 0, RenderTextureFormat.ARGB32);
        Graphics.Blit(full, small, scale, offset);
        var read = new Texture2D(Width, Height, TextureFormat.RGB24, false);
        var was = RenderTexture.active;
        RenderTexture.active = small;
        read.ReadPixels(new Rect(0, 0, Width, Height), 0, 0);
        RenderTexture.active = was;
        File.WriteAllBytes(path, jpg ? read.EncodeToJPG(92) : read.EncodeToPNG());
        cam.targetTexture = null;
        small.Release();
        Destroy(small);
        Destroy(read);
    }

    static void Outline(GameObject thing, string path)
    {
        var cam = Camera.main;
        var kept = new List<(GameObject go, int layer)>();
        foreach (var t in thing.GetComponentsInChildren<Transform>(true))
        {
            kept.Add((t.gameObject, t.gameObject.layer));
            t.gameObject.layer = OutlineLayer;
        }
        var c = new GameObject("View outline camera").AddComponent<Camera>();
        c.CopyFrom(cam);
        c.enabled = false;
        c.cullingMask = 1 << OutlineLayer;
        c.clearFlags = CameraClearFlags.SolidColor;
        c.backgroundColor = Color.magenta;
        var rt = new RenderTexture(Width, Height, 24) { antiAliasing = Mathf.Max(1, QualitySettings.antiAliasing) };
        c.aspect = (float)Width / Height;
        c.targetTexture = rt;
        c.Render();
        var was = RenderTexture.active;
        RenderTexture.active = rt;
        var tex = new Texture2D(Width, Height, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, Width, Height), 0, 0);
        RenderTexture.active = was;
        File.WriteAllBytes(path, tex.EncodeToPNG());
        foreach (var (go, layer) in kept) go.layer = layer;
        c.targetTexture = null;
        Destroy(c.gameObject);
        Destroy(tex);
        rt.Release();
        Destroy(rt);
    }
}
