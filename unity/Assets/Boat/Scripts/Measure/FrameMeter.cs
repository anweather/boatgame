using System.Collections;
using UnityEngine;

// How long a frame takes, for holding 60 frames a second (16.7 ms): the main thread's time, the
// render thread's and the graphics card's, from Unity's FrameTimingManager, and the worst frame of
// the last second (a stutter shows there and nowhere else). F3 shows or hides the line.
//
// It is on the helm in every build, so it also starts what a tool asks of a build on the command line: the bench
// (BenchRun), the scripted run, the views, the ship's check, a film for two; and it hosts a film's frames (FrameFilm).
public class FrameMeter : MonoBehaviour
{
    public const float LongFrameMs = 1000f / 60f;

    const float Smoothed = 0.06f, WorstOver = 1f, FilmForTwoAt = 20f;

    public bool show = false;

    readonly FrameTiming[] timing = new FrameTiming[1];
    float frameMs, mainMs, renderMs, gpuMs, worstMs, worstSoFar, worstSince;
    GUIStyle style;
    string netFilm;
    BenchRun bench;

    void Start()
    {
        useGUILayout = false;
        netFilm = SwitchValue.After("-net-film");
        Sky.noProbe = CommandLine.Has("-no-probe");
        Sky.noAmbient = CommandLine.Has("-no-ambient");
        if (SwitchValue.After("-bench") is { } file)
        {
            bench = new BenchRun(this, file);
            StartCoroutine(bench.Run());
        }
        if (CommandLine.Has("-tour")) gameObject.AddComponent<TourRunner>();
        var args = CommandLine.Given;
        int views = System.Array.IndexOf(args, "-views");
        if (views >= 0 && views + 2 < args.Length) ViewTaker.Run(args[views + 1], args[views + 2], true);
        if (SwitchValue.After("-ship-check") is { } folder) ShipCheck.Run(folder);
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
        if (netFilm != null && GameClock.Time > FilmForTwoAt) FilmForTwo();
        float ms = GameClock.FrameTookSeconds * 1000f;
        FrameTimingManager.CaptureFrameTimings();
        bool got = FrameTimingManager.GetLatestTimings(1, timing) > 0;
        frameMs = Mathf.Lerp(frameMs, ms, Smoothed);
        if (got)
        {
            mainMs = Mathf.Lerp(mainMs, (float)timing[0].cpuMainThreadFrameTime, Smoothed);
            renderMs = Mathf.Lerp(renderMs, (float)timing[0].cpuRenderThreadFrameTime, Smoothed);
            gpuMs = Mathf.Lerp(gpuMs, (float)timing[0].gpuFrameTime, Smoothed);
        }
        worstSoFar = Mathf.Max(worstSoFar, ms);
        int collections = System.GC.CollectionCount(0);
        if (GameClock.RealFrameTime - worstSince > WorstOver) { worstMs = worstSoFar; worstSoFar = 0f; worstSince = GameClock.RealFrameTime; }
        if (bench != null && bench.Tally.Running) bench.Tally.Frame(ms, collections, got, timing[0]);
    }

    string Line =>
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
        string benching = bench?.Benching;
        GUI.Label(new Rect(r.x + 8, r.y + 5, r.width - 16, r.height - 8), benching != null ? $"{benching}   {Line}" : Line, style);
    }

    public static void Set(BenchView v) => BenchScene.Set(v);

    public bool IsRecording { get; private set; }

    public void Record(string folder, float seconds = 10f, float perSecond = 30f) => StartCoroutine(Recording(new FrameFilm(folder, seconds, perSecond)));

    IEnumerator Recording(FrameFilm film)
    {
        IsRecording = true;
        for (var filmed = film.Run(); filmed.MoveNext();) yield return filmed.Current;
        IsRecording = false;
    }
}
