using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;

// The bench (-bench <file>, tools/measure/bench.mjs): each view asked for set out (BenchScene), left to settle, measured for some seconds (FrameTally) or for as long as its arrival or its cast takes, and written: the table, and beside it (BenchFiles) the render counters, what a frame draws by kind (DrawsInPlay), the garbage, our own costs and the weather drawn.
public sealed class BenchRun
{
    const string Counts = ".counts", GarbageMade = ".garbage", Costs = ".costs", Weather = ".weather";
    const string ViewsFlag = "-bench-views", ShotsFlag = "-bench-shots", SettleFlag = "-bench-settle", SecondsFlag = "-bench-seconds", OwnWeatherFlag = "-bench-own-weather";
    const float IslandsWithin = 30f;

    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    readonly FrameMeter meter;
    readonly BenchFiles files;
    readonly BenchSail sail;
    readonly BenchCast casts;
    readonly FormsRecorded forms = Object.FindFirstObjectByType<FormsRecorded>();
    readonly BenchProfile profile = new();
    readonly RenderCounts counts = new();
    readonly FrameTally tally;
    readonly System.Text.StringBuilder table = new();
    readonly string only = SwitchValue.After(ViewsFlag), shots = SwitchValue.After(ShotsFlag);
    readonly float settle = SwitchValue.Number(SettleFlag, 40f), seconds = SwitchValue.Number(SecondsFlag, 10f);
    readonly bool ownWeather = CommandLine.Has(OwnWeatherFlag), skylined = !CommandLine.Has(CitiesInWorld.SkylineOffFlag);

    public BenchRun(FrameMeter meter, string file)
    {
        this.meter = meter;
        files = new BenchFiles(file);
        sail = new BenchSail(meter, files);
        casts = new BenchCast(file);
        tally = new FrameTally(counts);
        files[Counts].AppendLine(RenderCounts.Heading).AppendLine(RenderCounts.Columns);
        files[GarbageMade].AppendLine("view,bytes_a_frame_thread,bytes_a_frame_profiler,heap_growth_a_frame,collections,collections_a_minute,frames");
    }

    public string Benching { get; private set; }

    public FrameTally Tally => tally;

    public IEnumerator Run()
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = -1;
        var hud = Object.FindFirstObjectByType<HelmHud>();
        if (hud != null) hud.enabled = false;
        table.AppendLine($"# {SystemInfo.graphicsDeviceName}, {SystemInfo.processorType}, {Screen.width}x{Screen.height}, {SystemInfo.graphicsDeviceType}, {Application.unityVersion}, {AllNew.GameOf(CommandLine.Given)}");
        table.AppendLine("view,fps,frame_ms,main_ms,render_ms,gpu_ms,p99_ms,worst_ms,frames,over_16.6_pct,hitches (when:ms over 16.6)");
        yield return GameClock.WaitReal(3f);
        if (shots != null) Directory.CreateDirectory(shots);
        var views = Asked();
        if (views.Count > 0 && forms == null) yield return Loaded(views[0]);
        for (int n = 0; n < views.Count; n++)
            for (var view = View(views[n], n == views.Count - 1); view.MoveNext();) yield return view.Current;
        if (forms != null) forms.End();
        Application.Quit();
    }

    IEnumerator Loaded(BenchView first)
    {
        BenchScene.Set(first, ownWeather);
        var workers = new WorkersQuiet(System.Environment.ProcessorCount);
        while (!workers.Over)
        {
            using (var game = System.Diagnostics.Process.GetCurrentProcess()) workers.Told(GameClock.RealSeconds, game.TotalProcessorTime.TotalSeconds);
            yield return GameClock.WaitReal(1f);
        }
        table.AppendLine(workers.Said);
        Debug.Log("BENCH " + workers.Said.Substring(2));
    }

    List<BenchView> Asked()
    {
        if (forms != null) return FormsRecorded.Views();
        var views = new List<BenchView>();
        foreach (var v in BenchViews.All)
            if (only != null ? ("," + only + ",").Contains("," + v.name + ",") : v.arrive == null && !v.ship && !v.valley && v.cast == null && !v.named) views.Add(v);
        views.AddRange(BenchViews.AskedArrivals());
        views.AddRange(BenchViews.AskedSails());
        views.AddRange(BenchViews.AskedCities());
        views.AddRange(BenchViews.AskedIsles());
        return views;
    }

    IEnumerator View(BenchView v, bool last)
    {
        Benching = v.name;
        if (forms != null) forms.Turn(v.name);
        BenchScene.Set(v, ownWeather);
        for (var settled = Settled(v); settled.MoveNext();) yield return settled.Current;
        if (profile.WhileMeasured) meter.StartCoroutine(profile.SomeSecondsIn(v.name));
        tally.Begin();
        Cost.Report();
        var valley = v.valley ? ValleyChemShown.Instance : null;
        if (v.valleyWake && valley != null) valley.Held = false;
        int valleySteps = valley != null ? valley.Steps : 0;
        yield return v.arrive != null ? sail.Arrive(v) : v.cast != null ? casts.Run(v) : (object)GameClock.WaitReal(seconds);
        var t = tally.Stop();
        if (valley != null && t.seconds > 0) Debug.Log(string.Format(Inv, "BENCH {0}: the valley stepped {1} times in {2:0.0} s ({3:0.00} a second); the main thread p95 {4:0.00} ms, worst {5:0.00} ms", v.name, valley.Steps - valleySteps, t.seconds, (valley.Steps - valleySteps) / t.seconds, t.mainP95, t.mainWorst));
        files.Add(Counts, counts.Said(v.name));
        yield return DrawsInPlay.On(meter.gameObject).Written(System.IO.Path.ChangeExtension(files.Table, ".kinds.txt"), v.name);
        if (CommandLine.Has(BenchMemory.Flag)) yield return BenchMemory.Weigh(v.name, files.Table);
        if (CommandLine.Has(BenchHeap.Flag)) BenchHeap.Weigh(v.name, files.Table);
        if (shots != null)
        {
            ScreenCapture.CaptureScreenshot(Path.Combine(shots, v.name + ".png"));
            for (int i = 0; i < 3; i++) yield return null;
        }
        if (!profile.WhileMeasured) yield return profile.Taken(v.name);
        if (v.sail)
            for (var after = sail.After(v, last); after.MoveNext();) yield return after.Current;
        Write(v, t);
    }

    IEnumerator Settled(BenchView v)
    {
        float until = GameClock.RealSeconds + settle;
        while (GameClock.RealSeconds < until || (Islands.Instance != null && !Islands.Instance.Ready && GameClock.RealSeconds < until + IslandsWithin)) yield return null;
        if (v.city > 0f) yield return CityDrawn(v, until + BenchViews.CitySettleMost);
        if (v.sail)
            for (var before = sail.Before(v); before.MoveNext();) yield return before.Current;
    }

    IEnumerator CityDrawn(BenchView v, float most)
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

    void Write(BenchView v, FrameTally.Times t)
    {
        files.Add(Weather, $"{v.name}: {WeatherDrawn.Said(SkyInScene.Handed.InScene, SeaInScene.Handed.InScene, Camera.main.transform.position)}");
        files.Add(GarbageMade, string.Format(Inv, "{0},{1:0},{2:0},{3:0},{4},{5:0.0},{6}", v.name, t.garbageThread, t.garbageProfiler, t.garbageHeap, t.collections, t.seconds > 0 ? t.collections * 60.0 / t.seconds : 0, t.frames));
        files[Costs].AppendLine("== " + v.name);
        files.Add(Costs, Cost.Report());
        table.AppendLine(string.Format(Inv, "{0},{1:0.0},{2:0.00},{3:0.00},{4:0.00},{5:0.00},{6:0.00},{7:0.00},{8},{9:0.00},{10}",
            v.name, t.frame > 0 ? 1000.0 / t.frame : 0, t.frame, t.main, t.render, t.gpu, t.p99, t.worst, t.frames, t.overLongShare, tally.Hitches));
        File.WriteAllText(files.Table, table.ToString());
    }
}
