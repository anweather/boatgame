using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

// How long a frame takes, for holding 60 frames a second (16.7 ms): the main thread's time, the
// render thread's and the graphics card's, from Unity's FrameTimingManager, and the worst frame of
// the last second (a stutter shows there and nowhere else). F3 shows or hides the line.
//
// Started with "-bench <file>" on the command line (a build), it runs the views in BenchViews one after
// another, each for a few seconds with the clock running from a fixed moment and in the weather the view
// gives, writes a table of the times to the file and what weather each drew beside it, and quits: the same
// views every run (D2), so a change can be measured. Beside each view's times, the means of Unity's render counters
// (draws, batches, SetPass calls, triangles, vertices) and the most mesh memory (F46, D53: <file>.counts.txt);
// -bench-city <km,...> [-bench-city-hours <h,...>] adds views of the great city nearest home from the sea at those
// distances (toward home, BenchViews.CityEye), and -bench-shots <folder> keeps a picture of each view. What a frame draws,
// by kind, goes to <file>.kinds.txt, and to the log every ten seconds while the F3 line shows (DrawsInPlay).
public class FrameMeter : MonoBehaviour
{
    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    const string TheBench = "the bench";

    public bool show = false;

    public struct Times { public double frame, main, mainP95, mainWorst, render, gpu, worst, p99, overLongShare, garbageThread, garbageProfiler, garbageHeap, seconds; public int frames, collections; }

    public const float LongFrameMs = 1000f / 60f;

    readonly FrameTiming[] timing = new FrameTiming[1];
    readonly FrameTiming[] recent = new FrameTiming[24];
    readonly List<(double ms, float when, int age)> unmatched = new();
    readonly List<Piece> pieces = new(256);

    struct Piece
    {
        public int kind, back;
        public float when, ms;
        public bool gc, working, got;
        public string dearest, said, marked;
        public FrameTiming timing;
        public double ticks;
    }
    float frameMs, mainMs, renderMs, gpuMs, worstMs, worstSoFar, worstSince;
    GUIStyle style;
    string benchFile, netFilm;

    void Start()
    {
        useGUILayout = false;
        var args = CommandLine.Given;
        for (int i = 0; i + 1 < args.Length; i++) if (args[i] == "-bench") benchFile = args[i + 1];
        for (int i = 0; i + 1 < args.Length; i++) if (args[i] == "-net-film") netFilm = args[i + 1];
        Sky.noProbe = System.Array.IndexOf(args, "-no-probe") >= 0;
        Sky.noAmbient = System.Array.IndexOf(args, "-no-ambient") >= 0;
        if (benchFile != null) StartCoroutine(Bench());
        if (System.Array.IndexOf(args, "-tour") >= 0) gameObject.AddComponent<TourRunner>();
        int views = System.Array.IndexOf(args, "-views");
        if (views >= 0 && views + 2 < args.Length) ViewTaker.Run(args[views + 1], args[views + 2], true);
        int shipCheck = System.Array.IndexOf(args, "-ship-check");
        if (shipCheck >= 0 && shipCheck + 1 < args.Length) ShipCheck.Run(args[shipCheck + 1]);
        StormArrival.FromArgs(args);
    }

    void FilmForTwo()
    {
        var hud = FindFirstObjectByType<HelmHud>();
        if (hud != null) hud.show = false;
        show = false;
        Record(netFilm, 1.5f, 2f);
        netFilm = null;
    }

    void OnEnable()
    {
        MenuRows.Advanced.Remove(Row);
        MenuRows.Advanced.Add(Row);
    }

    void OnDisable() => MenuRows.Advanced.Remove(Row);

    (string, System.Action) Row() => ("Frame times: " + (show ? "shown" : "hidden"), () => show = !show);

    void Update()
    {
        using var cost = Cost.Of("FrameMeter.Update");
        if (UnityEngine.InputSystem.Keyboard.current?.f3Key.wasPressedThisFrame == true) show = !show;
        DrawsInPlay.On(gameObject).Now(show);
        if (netFilm != null && GameClock.Time > 20f) FilmForTwo();
        float ms = GameClock.FrameTookSeconds * 1000f;
        FrameTimingManager.CaptureFrameTimings();
        bool got = FrameTimingManager.GetLatestTimings(1, timing) > 0;
        float k = 0.06f;
        frameMs = Mathf.Lerp(frameMs, ms, k);
        if (got)
        {
            mainMs = Mathf.Lerp(mainMs, (float)timing[0].cpuMainThreadFrameTime, k);
            renderMs = Mathf.Lerp(renderMs, (float)timing[0].cpuRenderThreadFrameTime, k);
            gpuMs = Mathf.Lerp(gpuMs, (float)timing[0].gpuFrameTime, k);
        }
        worstSoFar = Mathf.Max(worstSoFar, ms);
        int gcNow = System.GC.CollectionCount(0);
        if (GameClock.RealFrameTime - worstSince > 1f) { worstMs = worstSoFar; worstSoFar = 0f; worstSince = GameClock.RealFrameTime; }
        if (measuring != null)
        {
            measuring.Add(ms);
            CountFrame();
            if (allocated.Valid && !begunThisFrame) allocatedSum += allocated.LastValue;
            begunThisFrame = false;
            long heap = System.GC.GetTotalMemory(false);
            if (gcNow == lastGc)
            {
                heapGrew += System.Math.Max(0L, heap - heapWas);
                heapFrames++;
            }
            heapWas = heap;
            string dearest = Cost.DearestSinceLastLook(4, 1.0, ms > LongFrameMs);
            if (ms > LongFrameMs)
            {
                overLong++;
                float when = GameClock.RealSeconds - began;
                pieces.Add(new Piece { kind = 0, when = when, ms = ms, gc = gcNow > lastGc, working = IslandPlan.Making > 0, dearest = dearest, said = FramePhases.Said, marked = FramePhases.Marked, got = got, timing = got ? timing[0] : default });
                if (FramePhases.Began > 0) unmatched.Add((FramePhases.Ms, when, 0));
            }
            MatchTimings();
            lastGc = gcNow;
            if (got) { mains.Add((float)timing[0].cpuMainThreadFrameTime); sumMain += timing[0].cpuMainThreadFrameTime; sumRender += timing[0].cpuRenderThreadFrameTime; sumGpu += timing[0].gpuFrameTime; timed++; }
        }
    }

    void MatchTimings()
    {
        if (unmatched.Count == 0) return;
        int n = (int)FrameTimingManager.GetLatestTimings((uint)recent.Length, recent);
        for (int u = unmatched.Count - 1; u >= 0; u--)
        {
            var (ms, when, age) = unmatched[u];
            if (age < 3) { unmatched[u] = (ms, when, age + 1); continue; }
            int best = -1;
            double nearest = 3.0;
            for (int i = 0; i < n; i++)
            {
                double d = System.Math.Abs(recent[i].cpuFrameTime - ms);
                if (d < nearest) { nearest = d; best = i; }
            }
            if (best >= 0)
            {
                var f = recent[best];
                double ticks = 1000.0 / FrameTimingManager.GetCpuTimerFrequency();
                pieces.Add(new Piece { kind = 1, when = when, timing = f, ticks = ticks, back = best });
                unmatched.RemoveAt(u);
            }
            else if (age > 30) { pieces.Add(new Piece { kind = 2, when = when }); unmatched.RemoveAt(u); }
            else unmatched[u] = (ms, when, age + 1);
        }
    }

    public string Line =>
        $"{(frameMs > 0.01f ? 1000f / frameMs : 0f):0} fps   frame {Ms(frameMs, 16.7f)}   main {Ms(mainMs, 8f)}   render {renderMs:0.0}   GPU {Ms(gpuMs, 13f)}   worst {Ms(worstMs, 20f)} ms";

    static string Ms(float ms, float limit) => ms > limit ? $"<color=#ff6655><b>{ms:0.0}</b></color>" : $"{ms:0.0}";

    void OnGUI()
    {
        using var cost = Cost.Of("FrameMeter.OnGUI");
        if (!show) return;
        style ??= new GUIStyle(GUI.skin.label) { fontSize = 15, richText = true };
        var r = new Rect(Screen.width - 532, Screen.height - 42, 520, 30);
        GUI.color = new Color(0f, 0f, 0f, 0.45f);
        GUI.DrawTexture(r, Texture2D.whiteTexture);
        GUI.color = Color.white;
        GUI.Label(new Rect(r.x + 8, r.y + 5, r.width - 16, r.height - 8), benching != null ? $"{benching}   {Line}" : Line, style);
    }

    List<float> measuring;
    double sumMain, sumRender, sumGpu;
    readonly List<float> mains = new(4096);
    int timed;
    string benching;
    float began;
    string Hitches()
    {
        var hitches = new StringBuilder();
        foreach (var p in pieces)
        {
            if (p.kind == 0)
            {
                hitches.Append($" {p.when:0.0}s:{p.ms:0.0}{(p.gc ? "gc" : "")}{(p.working ? "w" : "")}{p.dearest}{p.said}{p.marked}");
                if (p.got) hitches.Append($"<main:{p.timing.cpuMainThreadFrameTime:0.0},render:{p.timing.cpuRenderThreadFrameTime:0.0},gpu:{p.timing.gpuFrameTime:0.0}>");
                continue;
            }
            if (p.kind == 2)
            {
                hitches.Append($" @{p.when:0.0}s<unmatched>");
                continue;
            }
            var f = p.timing;
            double ticks = p.ticks;
            hitches.Append($" @{p.when:0.0}s<frame:{f.cpuFrameTime:0.0},main:{f.cpuMainThreadFrameTime:0.0},wait:{f.cpuMainThreadPresentWaitTime:0.0},render:{f.cpuRenderThreadFrameTime:0.0},gpu:{f.gpuFrameTime:0.0},submit:{(long)(f.firstSubmitTimestamp - f.frameStartTimestamp) * ticks:0.0},present:{(long)(f.cpuTimePresentCalled - f.frameStartTimestamp) * ticks:0.0},done:{(long)(f.cpuTimeFrameComplete - f.frameStartTimestamp) * ticks:0.0},back:{p.back}>");
        }
        return hitches.ToString();
    }
    int lastGc, overLong;
    Unity.Profiling.ProfilerRecorder allocated;
    long allocatedSum, threadFrom, heapGrew, heapWas;
    int heapFrames;
    bool begunThisFrame;
    int collectionsFrom;
    readonly StringBuilder garbage = new StringBuilder().AppendLine("view,bytes_a_frame_thread,bytes_a_frame_profiler,heap_growth_a_frame,collections,collections_a_minute,frames");

    public void Begin()
    {
        measuring = new List<float>(4096);
        sumMain = sumRender = sumGpu = 0.0; timed = 0; mains.Clear();
        if (!allocated.Valid) allocated = Unity.Profiling.ProfilerRecorder.StartNew(Unity.Profiling.ProfilerCategory.Memory, "GC Allocated In Frame");
        allocatedSum = 0; heapGrew = 0; heapFrames = 0; heapWas = System.GC.GetTotalMemory(false); threadFrom = System.GC.GetAllocatedBytesForCurrentThread(); collectionsFrom = System.GC.CollectionCount(0);
        begunThisFrame = true;
        CountFrom();
        FramePhases.Install(); unmatched.Clear(); began = GameClock.RealSeconds; pieces.Clear(); lastGc = System.GC.CollectionCount(0); overLong = 0; Cost.DearestSinceLastLook(0, double.MaxValue, false);
    }

    public Times Stop()
    {
        var t = new Times();
        var m = measuring; measuring = null;
        if (m == null || m.Count == 0) return t;
        double sum = 0.0;
        foreach (float ms in m) sum += ms;
        m.Sort();
        t.frames = m.Count;
        t.frame = sum / m.Count;
        t.worst = m[^1];
        t.overLongShare = 100.0 * overLong / m.Count;
        t.p99 = m[Mathf.Min(m.Count - 1, (int)(m.Count * 0.99f))];
        if (mains.Count > 0) { mains.Sort(); t.mainP95 = mains[Mathf.Min(mains.Count - 1, (int)(mains.Count * 0.95f))]; t.mainWorst = mains[^1]; }
        if (timed > 0) { t.main = sumMain / timed; t.render = sumRender / timed; t.gpu = sumGpu / timed; }
        t.garbageThread = (System.GC.GetAllocatedBytesForCurrentThread() - threadFrom) / (double)m.Count;
        t.garbageProfiler = allocated.Valid ? allocatedSum / (double)m.Count : -1.0;
        t.collections = System.GC.CollectionCount(0) - collectionsFrom;
        t.garbageHeap = heapFrames > 0 ? heapGrew / (double)heapFrames : 0.0;
        t.seconds = GameClock.RealSeconds - began;
        return t;
    }

    public static bool ownWeather;

    public static void Set(BenchView v)
    {
        double t0 = GameClock.TimeAsDouble;
        GameClock.AskSource(TheBench, GameClock.Rank.Measurer, () => v.clock + (GameClock.TimeAsDouble - t0));
        GameClock.AskSpeed(TheBench, GameClock.Rank.Measurer, 1f);
        GameClock.MoveAheadTo(0.0);
        var sky = SkyInScene.Handed.InScene; var sea = SeaInScene.Handed.InScene;
        var weather = v.weather;
        if (sky != null)
        {
            sky.SetHour(v.hour);
            sky.driveSea = false;
            sky.force = weather.Overhead && !v.ownSky ? weather.sky : null;
            sky.held = ownWeather || v.ownSky ? null : (at, into) => weather.Hold(sky.seed, at, into);
            sky.heldFog = weather.fog > 0f && !v.ownSky ? new Fog.Amounts { fog = weather.fog } : null;
        }
        if (sea != null) sea.weather = weather.Sea;
        CalmWater.held = weather.glass > 0f ? weather.glass : -1f;
        CalmWater.Again();
        var helm = FindFirstObjectByType<Helm>();
        if (helm != null)
        {
            helm.Aboard(v.aboard);
            if (helm.overview != null) helm.overview.enabled = false;
        }
        if (v.underWay) UnderSail();
        if (ValleyChemShown.Instance != null) ValleyChemShown.Instance.Watched = null;
        if (v.aboard) return;
        var cam = Camera.main;
        if (v.arrive != null)
        {
            var p = BenchViews.Arriving(v.arrive, sky != null ? sky.seed : 1);
            var at = BenchViews.ArriveAt(p, BenchViews.From(v) + BenchViews.OffShore(v, p), sea != null ? sea.level : 0f);
            cam.transform.SetPositionAndRotation(at, Quaternion.LookRotation(new Vector3(p.centre.x - at.x, 0f, p.centre.y - at.z)) * Quaternion.Euler(-2f, 0f, 0f));
            cam.fieldOfView = 60f;
            return;
        }
        if (v.city > 0f)
        {
            var city = BenchViews.NearestCityTo(sky != null ? sky.seed : 1);
            var at = BenchViews.CityEye(city, v.city, sea != null ? sea.level : 0f);
            cam.transform.SetPositionAndRotation(at, Quaternion.LookRotation(new Vector3(city.x - at.x, 0f, city.y - at.z)) * Quaternion.Euler(-BenchViews.CityLooksUp, 0f, 0f));
            cam.fieldOfView = 60f;
            return;
        }
        if (v.ship && OwnRafts.Instance != null && OwnRafts.Instance.LayShip() is { } ship)
        {
            ship.Afloat.Settle();
            if (v.fire > 0 && ship.GetComponent<PatchesShown>() is { } patches) patches.LightAcrossDeck(v.fire, true);
            if (v.beside && ship.GetComponent<PatchesShown>() is { } side)
            {
                var hole = side.WaterlineAt(BenchViews.HoleAlong);
                if (v.holes > 0) side.BreakAround(hole, v.holes);
                var at = ship.transform.TransformPoint(hole + Vector3.right * BenchViews.BesideBy + Vector3.up * 0.8f);
                cam.transform.SetPositionAndRotation(at, Quaternion.LookRotation(ship.transform.TransformPoint(hole) - at));
                cam.fieldOfView = 60f;
                return;
            }
            var eye = ship.transform.TransformPoint(ShipPlan.HelmEye);
            cam.transform.SetPositionAndRotation(eye, Quaternion.LookRotation(ship.transform.forward) * Quaternion.Euler(8f, 0f, 0f));
            cam.fieldOfView = 60f;
            return;
        }
        if (v.valley)
        {
            ValleyBench(v, cam, sky != null ? sky.seed : 1);
            return;
        }
        if (v.place != null)
        {
            BenchViews.Place(v.place, sky != null ? sky.seed : 1, out var at, out float yaw, out float pitch);
            cam.transform.SetPositionAndRotation(at + Vector3.up * (sea != null ? sea.level : 0f), Quaternion.Euler(-pitch, yaw, 0f));
            cam.fieldOfView = 60f;
            if (v.torch) StandATorch(cam.transform, yaw, sky != null ? sky.seed : 1);
            if (v.castles) BuildCastles(cam.transform, yaw, sky != null ? sky.seed : 1, sea != null ? sea.level : 0f);
            return;
        }
        var over = BenchViews.Over(v, sky != null ? sky.seed : 1);
        float level = Mathf.Max(sea != null ? sea.level : 0f, IslandPlan.Home(sky != null ? sky.seed : 1).Height(over));
        cam.transform.SetPositionAndRotation(new Vector3(over.x, level + v.at.y, over.y), Quaternion.Euler(-v.pitch, v.yaw, 0f));
        cam.fieldOfView = 60f;
    }

    static void ValleyBench(BenchView v, Camera cam, int seed)
    {
        var shown = ValleyChemShown.Instance;
        if (shown == null || !BenchViews.IsleLanding("valley", seed, out _, out var shore, out var inward))
        {
            Debug.LogWarning("BENCH " + v.name + ": no valley isle or chemistry in this scene");
            return;
        }
        shown.Watched = shore;
        shown.Held = v.valleyWake;
        shown.Make();
        if (!v.valleyWake) shown.Step();
        var landing = shown.Valley.CellOf(shore);
        shown.Valley.MeadowNear(landing.x, landing.y, out var meadow);
        var fire = shown.Ground(meadow.x, meadow.y);
        if (v.valleyFire > 0f)
        {
            shown.Deed(() => shown.Valley.Light(meadow.x, meadow.y));
            shown.RunAhead(v.valleyFire);
        }
        var off = new Vector2(fire.x, fire.z) - inward * BenchViews.ValleyFireOff;
        var (ox, oy) = shown.Valley.CellOf(off);
        var eye = shown.Ground(ox, oy) + Vector3.up * BenchViews.ValleyEyeOver;
        cam.transform.SetPositionAndRotation(eye, Quaternion.LookRotation(fire - eye));
        cam.fieldOfView = 60f;
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "BENCH {0}: the valley's meadow at cell {1},{2}; {3} chunks awake ({4} kept by fire), {5} cells burning after {6:0} s", v.name, meadow.x, meadow.y, shown.Valley.Awake, shown.Valley.KeptByFire, shown.Look.BurningCount, v.valleyFire));
    }

    static void UnderSail()
    {
        foreach (var b in Every<Boat>.All)
        {
            if (b == null || !b.IsTheRaft) continue;
            b.Afloat.MakeFast(null, 0f);
            b.Afloat.Stir();
            b.Sail.set = 1f;
            b.steer = 0f;
        }
    }

    static void BuildCastles(Transform eye, float yaw, int seed, float level)
    {
        var castles = Sandcastles.Instance;
        if (castles == null) return;
        castles.Clear();
        var wreck = IslandPlan.Wreck(seed);
        var turn = Quaternion.Euler(0f, yaw, 0f);
        int made = 0;
        for (float ahead = 3f; ahead < 14f && made < 6; ahead += 0.5f)
            for (float side = -3f; side <= 3f && made < 6; side += 1.5f)
            {
                var at = eye.position + turn * new Vector3(side, 0f, ahead);
                at.y = wreck.Height(new Vector2(at.x, at.z));
                if (at.y < level + 0.3f || at.y > level + 2.5f) continue;
                bool near = false;
                foreach (var h in castles.Book.heaps) near |= SandcastleBook.Flat(h.at, at) < 1.4f;
                if (near) continue;
                castles.Make(at, made % 3 != 2, yaw + made * 20f);
                made++;
            }
    }

    static void StandATorch(Transform eye, float yaw, int seed)
    {
        var things = LooseThings.Instance;
        var x = things != null ? things.Find(Torches.FirstId + Torches.OnPosts) : null;
        if (x == null || !x.TryGetComponent(out Torch torch)) return;
        var at = eye.position + Quaternion.Euler(0f, yaw, 0f) * new Vector3(0.9f, 0f, 2.4f);
        at.y = IslandPlan.Home(seed).Height(new Vector2(at.x, at.z)) + Torches.Length * 0.5f - Torches.SunkIn;
        things.Stand(x, -1, at, Torches.Upright(yaw));
        torch.Flame = 1f;
    }

    public void Record(string folder, float seconds = 10f, float perSecond = 30f) => StartCoroutine(Recording(folder, seconds, perSecond));

    public bool IsRecording { get; private set; }

    static bool upsideDown => SystemInfo.graphicsUVStartsAtTop;

    public static void Upright(Unity.Collections.NativeArray<byte> px, int w, int h)
    {
        int row = w * 3;
        for (int y = 0; y < h / 2; y++)
        {
            int a = y * row, b = (h - 1 - y) * row;
            for (int i = 0; i < row; i++) (px[a + i], px[b + i]) = (px[b + i], px[a + i]);
        }
    }

    IEnumerator Recording(string folder, float seconds, float perSecond)
    {
        IsRecording = true;
        Directory.CreateDirectory(folder);
        const int w = 480, h = 270;
        var full = new RenderTexture(Screen.width, Screen.height, 0, RenderTextureFormat.ARGB32);
        var small = new RenderTexture(w, h, 0, RenderTextureFormat.ARGB32);
        var read = new Texture2D(w, h, TextureFormat.RGB24, false);
        var rows = new StringBuilder("frame,time,dt_ms,near,far,sky,clock,origin_x,origin_z,waves,hs\n");
        var inv = CultureInfo.InvariantCulture;
        float from = GameClock.RealSeconds, nextShot = 0f;
        int frame = 0, shot = 0;
        var wait = new WaitForEndOfFrame();
        while (GameClock.RealSeconds - from < seconds)
        {
            yield return wait;
            ScreenCapture.CaptureScreenshotIntoRenderTexture(full);
            Graphics.Blit(full, small);
            var was = RenderTexture.active;
            RenderTexture.active = small;
            read.ReadPixels(new Rect(0, 0, w, h), 0, 0);
            RenderTexture.active = was;
            var px = read.GetPixelData<byte>(0);
            if (upsideDown) Upright(px, w, h);
            float Patch(int x0, int y0, int x1, int y1)
            {
                long sum = 0;
                for (int y = y0; y < y1; y++)
                    for (int x = x0; x < x1; x++) { int i = (y * w + x) * 3; sum += px[i] + px[i + 1] + px[i + 2]; }
                return sum / (3f * (x1 - x0) * (y1 - y0));
            }
            float t = GameClock.RealSeconds - from;
            var sea = theSea.InScene;
            rows.AppendLine(string.Format(inv, "{0},{1:0.0000},{2:0.00},{3:0.00},{4:0.00},{5:0.00},{6:0.000},{7:0.00},{8:0.00},{9},{10:0.000}",
                frame, t, GameClock.FrameTookSeconds * 1000f, Patch(300, 20, 460, 70), Patch(300, 100, 460, 125), Patch(300, 210, 460, 260),
                GameClock.Now, sea != null ? sea.Origin.x : 0.0, sea != null ? sea.Origin.z : 0.0, sea != null ? sea.Waves.drawn : 0, sea != null ? sea.Waves.SignificantHeight : 0f));
            if (t >= nextShot)
            {
                nextShot += 1f / perSecond;
                File.WriteAllBytes(Path.Combine(folder, $"f{shot++:0000}.jpg"), read.EncodeToJPG(80));
            }
            frame++;
        }
        File.WriteAllText(Path.Combine(folder, "frames.csv"), rows.ToString());
        full.Release();
        small.Release();
        Destroy(full);
        Destroy(small);
        Destroy(read);
        IsRecording = false;
    }

    IEnumerator Bench()
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = -1;
        var hud = FindFirstObjectByType<HelmHud>();
        if (hud != null) hud.enabled = false;
        float settle = Arg("-bench-settle", 6f), seconds = Arg("-bench-seconds", 10f);
        var inv = CultureInfo.InvariantCulture;
        var sb = new StringBuilder();
        sb.AppendLine($"# {SystemInfo.graphicsDeviceName}, {SystemInfo.processorType}, {Screen.width}x{Screen.height}, {SystemInfo.graphicsDeviceType}, {Application.unityVersion}");
        sb.AppendLine("view,fps,frame_ms,main_ms,render_ms,gpu_ms,p99_ms,worst_ms,frames,over_16.6_pct,hitches (when:ms over 16.6)");
        yield return GameClock.WaitReal(3f);
        string only = null;
        var args = CommandLine.Given;
        for (int i = 0; i + 1 < args.Length; i++) if (args[i] == "-bench-views") only = "," + args[i + 1] + ",";
        ownWeather = System.Array.IndexOf(args, "-bench-own-weather") >= 0;
        var costs = new System.Text.StringBuilder();
        var drew = new StringBuilder();
        var asked = BenchViews.AskedArrivals(args);
        var views = new List<BenchView>(BenchViews.All);
        views.AddRange(asked);
        views.AddRange(BenchViews.AskedSails(args));
        views.AddRange(BenchViews.AskedCities(args));
        views.AddRange(BenchViews.AskedIsles(args));
        string shots = Text("-bench-shots");
        if (shots != null) Directory.CreateDirectory(shots);
        bool skylined = System.Array.IndexOf(args, CitiesInWorld.SkylineOffFlag) < 0;
        seen = new StringBuilder().AppendLine("view,off_km,step,far,near,drawn_px,want_px,ok,heap_mb");
        seenFile = Path.ChangeExtension(benchFile, ".seen.txt");
        for (int n = 0; n < views.Count; n++)
        {
            var v = views[n];
            bool wanted = n >= BenchViews.All.Length || (only != null ? only.Contains("," + v.name + ",") : v.arrive == null && !v.ship && !v.valley && v.cast == null && !v.named);
            if (!wanted) continue;
            benching = v.name;
            Set(v);
            float until = GameClock.RealSeconds + settle;
            while (GameClock.RealSeconds < until || (Islands.Instance != null && !Islands.Instance.Ready && GameClock.RealSeconds < until + 30f)) yield return null;
            if (v.city > 0f) yield return CitySettled(v, skylined, until + BenchViews.CitySettleMost);
            double settledFrom = 0.0;
            string heldFrom = null;
            if (v.sail)
            {
                StartOfSail(v);
                yield return Idle();
                settledFrom = Settled();
                heldFrom = Held();
            }
            string profileFrom = Text("-bench-profile-from");
            bool profileFirst = profileFrom == "begin" || float.TryParse(profileFrom, NumberStyles.Float, CultureInfo.InvariantCulture, out _);
            if (profileFirst) StartCoroutine(ProfiledAfter(v.name, profileFrom == "begin" ? 0f : Arg("-bench-profile-from", 0f)));
            Begin();
            Cost.Report();
            if (v.valleyWake && ValleyChemShown.Instance != null) ValleyChemShown.Instance.Held = false;
            int valleySteps = v.valley && ValleyChemShown.Instance != null ? ValleyChemShown.Instance.Steps : 0;
            if (v.arrive != null) yield return Arrive(v);
            else if (v.cast != null) yield return BenchCast.Run(v, benchFile);
            else yield return GameClock.WaitReal(seconds);
            var t = Stop();
            if (v.valley && ValleyChemShown.Instance != null && t.seconds > 0) Debug.Log(string.Format(CultureInfo.InvariantCulture, "BENCH {0}: the valley stepped {1} times in {2:0.0} s ({3:0.00} a second); the main thread p95 {4:0.00} ms, worst {5:0.00} ms", v.name, ValleyChemShown.Instance.Steps - valleySteps, t.seconds, (ValleyChemShown.Instance.Steps - valleySteps) / t.seconds, t.mainP95, t.mainWorst));
            counted.AppendLine(Counted(v.name));
            File.WriteAllText(Path.ChangeExtension(benchFile, ".counts.txt"), counted.ToString());
            yield return DrawsInPlay.On(gameObject).Written(Path.ChangeExtension(benchFile, ".kinds.txt"), v.name);
            if (BenchMemory.Asked(args)) yield return BenchMemory.Weigh(v.name, benchFile);
            if (shots != null)
            {
                ScreenCapture.CaptureScreenshot(Path.Combine(shots, v.name + ".png"));
                for (int i = 0; i < 3; i++) yield return null;
            }
            if (!profileFirst) yield return Profiled(v.name);
            if (v.sail)
            {
                yield return Idle();
                seen.AppendLine($"# {v.name}: the managed heap after a full collection {settledFrom:0.0} MB before the sail, {Settled():0.0} MB after it");
                seen.AppendLine($"# {v.name} held before: {heldFrom}");
                seen.AppendLine($"# {v.name} held after: {Held()}");
                if (n == views.Count - 1 && System.Array.IndexOf(args, "-bench-weigh") >= 0) Weigh();
                File.WriteAllText(seenFile, seen.ToString());
            }
            drew.AppendLine($"{v.name}: {BenchViews.Drawn(theSky.InScene, theSea.InScene, Camera.main.transform.position)}");
            File.WriteAllText(Path.ChangeExtension(benchFile, ".weather.txt"), drew.ToString());
            garbage.AppendLine(string.Format(inv, "{0},{1:0},{2:0},{3:0},{4},{5:0.0},{6}", v.name, t.garbageThread, t.garbageProfiler, t.garbageHeap, t.collections, t.seconds > 0 ? t.collections * 60.0 / t.seconds : 0, t.frames));
            File.WriteAllText(Path.ChangeExtension(benchFile, ".garbage.txt"), garbage.ToString());
            costs.AppendLine("== " + v.name).AppendLine(Cost.Report());
            File.WriteAllText(Path.ChangeExtension(benchFile, ".costs.txt"), costs.ToString());
            sb.AppendLine(string.Format(inv, "{0},{1:0.0},{2:0.00},{3:0.00},{4:0.00},{5:0.00},{6:0.00},{7:0.00},{8},{9:0.00},{10}",
                v.name, t.frame > 0 ? 1000.0 / t.frame : 0, t.frame, t.main, t.render, t.gpu, t.p99, t.worst, t.frames, t.overLongShare, Hitches()));
            File.WriteAllText(benchFile, sb.ToString());
        }
        Application.Quit();
    }

    static StringBuilder seen;
    static string seenFile;

    static IEnumerator CitySettled(BenchView v, bool skylined, float most)
    {
        var city = BenchViews.NearestCityTo(SkyInScene.Handed.Here ? SkyInScene.Handed.Seed : 1);
        bool near = v.city < BenchViews.CityShownWithin;
        while (GameClock.RealSeconds < most)
        {
            bool ready = Islands.Instance == null || Islands.Instance.Ready;
            bool drawn = near ? CitiesInWorld.Instance != null && CitiesInWorld.Instance.LaidHere : !skylined || v.city >= CitySkyline.From || FarShapes.HasBeside(city);
            if (ready && drawn) break;
            yield return null;
        }
        float lit = GameClock.RealSeconds + FarShapes.BesideComesIn + 1f;
        while (GameClock.RealSeconds < lit) yield return null;
    }

    Unity.Profiling.ProfilerRecorder draws, batches, setPass, triangles, vertices, meshMemory, meshes;
    double drawsSum, batchesSum, setPassSum, trianglesSum, verticesSum;
    long meshMemoryMost, meshesMost;
    int countedFrames;
    readonly StringBuilder counted = new StringBuilder().AppendLine("# the means a frame of Unity's render counters and the most of its mesh memory over the view (a counter a release build does not keep reads -1; a release build keeps no mesh memory, so the meshes held are counted from their buffers, said in mesh_from)").AppendLine("view,draws,batches,setpass,triangles,vertices,mesh_mb,meshes,mesh_from,far_drawn,beside_drawn");

    void CountFrom()
    {
        static Unity.Profiling.ProfilerRecorder Start(Unity.Profiling.ProfilerRecorder r, Unity.Profiling.ProfilerCategory c, string name) => r.Valid ? r : Unity.Profiling.ProfilerRecorder.StartNew(c, name);
        draws = Start(draws, Unity.Profiling.ProfilerCategory.Render, "Draw Calls Count");
        batches = Start(batches, Unity.Profiling.ProfilerCategory.Render, "Batches Count");
        setPass = Start(setPass, Unity.Profiling.ProfilerCategory.Render, "SetPass Calls Count");
        triangles = Start(triangles, Unity.Profiling.ProfilerCategory.Render, "Triangles Count");
        vertices = Start(vertices, Unity.Profiling.ProfilerCategory.Render, "Vertices Count");
        meshMemory = Start(meshMemory, Unity.Profiling.ProfilerCategory.Memory, "Mesh Memory");
        meshes = Start(meshes, Unity.Profiling.ProfilerCategory.Memory, "Mesh Count");
        drawsSum = batchesSum = setPassSum = trianglesSum = verticesSum = 0.0;
        meshMemoryMost = meshesMost = 0;
        countedFrames = 0;
    }

    void CountFrame()
    {
        countedFrames++;
        drawsSum += draws.Valid ? draws.LastValue : -1;
        batchesSum += batches.Valid ? batches.LastValue : -1;
        setPassSum += setPass.Valid ? setPass.LastValue : -1;
        trianglesSum += triangles.Valid ? triangles.LastValue : -1;
        verticesSum += vertices.Valid ? vertices.LastValue : -1;
        meshMemoryMost = System.Math.Max(meshMemoryMost, meshMemory.Valid ? meshMemory.LastValue : -1);
        meshesMost = System.Math.Max(meshesMost, meshes.Valid ? meshes.LastValue : -1);
    }

    string Counted(string view)
    {
        double n = System.Math.Max(1, countedFrames);
        var far = FarShapes.Instance;
        bool kept = meshMemoryMost > 0;
        double mb = kept ? meshMemoryMost / 1048576.0 : MeshBytes(out meshesMost) / 1048576.0;
        return string.Format(CultureInfo.InvariantCulture, "{0},{1:0},{2:0},{3:0},{4:0},{5:0},{6:0.0},{7},{8},{9},{10}", view, drawsSum / n, batchesSum / n, setPassSum / n, trianglesSum / n, verticesSum / n, mb, meshesMost, kept ? "profiler" : "counted", far != null ? far.Drawn : 0, far != null ? far.DrawnBeside : 0);
    }

    static long MeshBytes(out long count)
    {
        var all = Resources.FindObjectsOfTypeAll<Mesh>();
        count = all.Length;
        long bytes = 0;
        foreach (var m in all)
        {
            for (int s = 0; s < m.vertexBufferCount; s++) bytes += (long)m.GetVertexBufferStride(s) * m.vertexCount;
            long indices = 0;
            for (int k = 0; k < m.subMeshCount; k++) indices += (long)m.GetIndexCount(k);
            bytes += indices * (m.indexFormat == UnityEngine.Rendering.IndexFormat.UInt16 ? 2 : 4);
        }
        return bytes;
    }

    static IEnumerator Arrive(BenchView v)
    {
        var sky = SkyInScene.Handed; var sea = SeaInScene.Handed;
        int seed = sky.Here ? sky.Seed : 1;
        var p = BenchViews.Arriving(v.arrive, seed);
        var cam = Camera.main.transform;
        float level = sea.Here ? sea.Level : 0f;
        float speed = v.sail ? Arg("-bench-sail-speed", BenchViews.SailSpeed) : BenchViews.ArriveSpeed;
        float from0 = v.past ? BenchViews.From(v) + p.half : BenchViews.From(v), to = v.past ? -from0 : BenchViews.To(v);
        float seconds = (from0 - to) / speed, nextSample = from0;
        int samples = 0, wanted = 0;
        var failing = new List<string>();
        double heapFrom = Heap();
        string film = Text("-bench-film");
        if (film != null && v.sail) FindFirstObjectByType<FrameMeter>().Record(Path.Combine(film, v.name), seconds, Arg("-bench-film-rate", 6f));
        float start = GameClock.RealSeconds;
        while (GameClock.RealSeconds - start < seconds)
        {
            float along = from0 - (GameClock.RealSeconds - start) * speed;
            cam.position = v.past ? BenchViews.SailAt(p, along, level) : BenchViews.ArriveAt(p, along + BenchViews.OffShore(v, p), level);
            if (v.past) cam.rotation = Quaternion.LookRotation(new Vector3(p.centre.x - cam.position.x, 0f, p.centre.y - cam.position.z)) * Quaternion.Euler(-2f, 0f, 0f);
            yield return null;
            if (!v.sail || along > nextSample) continue;
            nextSample -= BenchViews.SailEvery;
            samples++;
            float off = v.past ? new Vector2(cam.position.x - p.centre.x, cam.position.z - p.centre.y).magnitude - p.half : along;
            var s = Sample(p, seed, off, cam, level);
            if (s.want >= BenchViews.SailClearly) wanted++;
            bool ok = s.drawn >= BenchViews.SailPixel || s.want < BenchViews.SailClearly || s.made && s.far;
            if (!ok) failing.Add((off / 1000f).ToString("0.00", CultureInfo.InvariantCulture));
            seen.AppendLine(string.Format(CultureInfo.InvariantCulture, "{0},{1:0.00},{2},{3},{4},{5:0.00},{6:0.00},{7},{8:0.0}", v.name, off / 1000f, s.detail, s.far ? 1 : 0, s.near ? 1 : 0, s.drawn, s.want, ok ? "ok" : "UNSEEN", Heap()));
        }
        if (!v.sail) yield break;
        string where = failing.Count > 0 ? ": " + string.Join(" ", failing) + " km" : "";
        string path = v.past ? $"past it 0.5 km off its reach, from {from0 / 1000f:0.#} km before its middle to as far beyond" : $"from {from0 / 1000f:0.#} to {to / 1000f:0.#} km off its reach";
        seen.AppendLine($"# {v.name}: {samples} samples each {BenchViews.SailEvery:0} m {path} at {speed:0} m/s, {wanted} where its own shape stands {BenchViews.SailClearly} px over the horizon, {failing.Count} with nothing of it drawn a pixel high{where}; the managed heap {heapFrom:0} MB at the start, {Heap():0} MB at the end");
        File.WriteAllText(seenFile, seen.ToString());
    }

    static void StartOfSail(BenchView v)
    {
        int seed = SkyInScene.Handed.Here ? SkyInScene.Handed.Seed : 1;
        var p = BenchViews.Arriving(v.arrive, seed);
        float level = SeaInScene.Handed.Level;
        float from0 = v.past ? BenchViews.From(v) + p.half : BenchViews.From(v);
        var cam = Camera.main.transform;
        cam.position = v.past ? BenchViews.SailAt(p, from0, level) : BenchViews.ArriveAt(p, from0 + BenchViews.OffShore(v, p), level);
    }

    static IEnumerator Idle()
    {
        float until = GameClock.RealSeconds + 60f;
        while (GameClock.RealSeconds < until)
        {
            var cam = Camera.main.transform.position;
            if (!(IslandPlan.Source is MadeIslands made) || made.Busy(new Vector2(cam.x, cam.z)) == 0 && IslandPlan.Making == 0 && (Islands.Instance == null || Islands.Instance.Ready)) break;
            yield return null;
        }
        for (int i = 0; i < 30; i++) yield return null;
    }

    static string Held()
    {
        var made = IslandPlan.Source as MadeIslands;
        return $"the island maker: {(made != null ? made.Holding() : "off")}; the far view: {(FarShapes.Instance != null ? FarShapes.Instance.Holding() : "none")}; raised: {(Islands.Instance != null ? Islands.Instance.Built : 0)}; birds: {Colony.Holding()}";
    }

    static void Weigh()
    {
        double was = Settled();
        seen.AppendLine($"# weighed at the end: {was:0.0} MB as it is");
        void Less(string what, System.Action letGo)
        {
            letGo();
            double now = Settled();
            seen.AppendLine($"# weighed at the end: {now:0.0} MB with {what} let go ({was - now:0.0} MB)");
            was = now;
        }
        Less("the birds' colonies", Colony.Forget);
        Less("the raised islands", () => Islands.Instance?.DropAll());
        Less("the far shapes", () => FarShapes.Instance?.LetGoAll());
        Less("the island maker's islands", MadeIslands.Stop);
    }

    static double Settled()
    {
        System.GC.Collect();
        System.GC.WaitForPendingFinalizers();
        System.GC.Collect();
        return System.GC.GetTotalMemory(true) / 1048576.0;
    }

    static double Heap() => System.GC.GetTotalMemory(false) / 1048576.0;

    struct Seen { public bool made, far, near; public string detail; public float drawn, want; }

    static Seen Sample(IslandPlan asked, int seed, float off, Transform cam, float level)
    {
        var near = new List<IslandPlan>();
        IslandPlan.Near(seed, asked.centre, 10f, near);
        var plan = near.Find(q => (q.centre - asked.centre).sqrMagnitude < 1f) ?? asked;
        var shape = WorldShapes.Now;
        float eye = cam.position.y - level, fov = Camera.main.fieldOfView, rows = Screen.height;
        var r = new Seen { made = !plan.outline, detail = plan.outline ? "outline" : plan.coarse ? "coarse" : "whole", near = Islands.Instance != null && Islands.Instance.ShowsNear(plan), far = FarShapes.DrewLast(new IslandSeen(plan), out float top) };
        r.want = Reach.PixelsOver(shape, Mathf.Max(plan.peak, 1f), off, eye, fov, rows);
        r.drawn = r.near ? Reach.PixelsOver(shape, Mathf.Max(plan.peak, 1f), off, eye, fov, rows) : r.far ? Reach.PixelsOver(shape, top, off, eye, fov, rows) : 0f;
        return r;
    }

    static IEnumerator ProfiledAfter(string view, float seconds)
    {
        if (seconds > 0f) yield return GameClock.WaitReal(seconds);
        yield return Profiled(view);
    }

    static IEnumerator Profiled(string view)
    {
        string folder = Text("-bench-profile");
        if (folder == null || !Debug.isDebugBuild) yield break;
        Directory.CreateDirectory(folder);
        UnityEngine.Profiling.Profiler.maxUsedMemory = 512 * 1024 * 1024;
        UnityEngine.Profiling.Profiler.logFile = Path.Combine(folder, view + ".raw");
        UnityEngine.Profiling.Profiler.enableBinaryLog = true;
        UnityEngine.Profiling.Profiler.enableAllocationCallstacks = Arg("-bench-profile-stacks", 1f) > 0f;
        UnityEngine.Profiling.Profiler.enabled = true;
        int frames = (int)Arg("-bench-profile-frames", 300f);
        for (int i = 0; i < frames; i++) yield return null;
        UnityEngine.Profiling.Profiler.enabled = false;
        UnityEngine.Profiling.Profiler.enableBinaryLog = false;
        UnityEngine.Profiling.Profiler.logFile = "";
    }

    static string Text(string name)
    {
        var args = CommandLine.Given;
        for (int i = 0; i + 1 < args.Length; i++)
            if (args[i] == name) return args[i + 1];
        return null;
    }

    static float Arg(string name, float otherwise)
    {
        var args = CommandLine.Given;
        for (int i = 0; i + 1 < args.Length; i++)
            if (args[i] == name && float.TryParse(args[i + 1], NumberStyles.Float, CultureInfo.InvariantCulture, out float f)) return f;
        return otherwise;
    }
}
