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
// Started with "-bench <file>" on the command line (a build), it runs the views in Views one after
// another, each for a few seconds with the clock running from a fixed moment, writes a table of the
// times to the file and quits: the same views every run (D2), so a change can be measured.
public class FrameMeter : MonoBehaviour
{
    public bool show = false; // (F3 opens it)

    public struct View
    {
        public string name;
        public double clock;        // the shared clock at the start of the view, seconds
        public float hour;          // time of day
        public Vector3 at;          // the camera; y is above the sea's level
        public float yaw, pitch;    // degrees: 0 north, 90 east; up
        public float wind;          // wind strength by hand (0 to 6), or under 0 for the weather's own
        public bool aboard;         // stand on the raft instead (at, yaw and pitch are not used)
    }

    // The home island is at (0, 300); the start is at the origin. Clocks as in tools/sky-views.txt.
    public static readonly View[] Views =
    {
        new() { name = "aboard-fair",   clock = 2400, hour = 15.5f, wind = -1f, aboard = true },
        new() { name = "fair-sea",      clock = 2400, hour = 15.5f, at = new Vector3(0f, 4f, 0f), yaw = 150f, pitch = 8f, wind = -1f },
        new() { name = "deck",          clock = 1100, hour = 15.5f, at = new Vector3(0f, 4f, 0f), yaw = 150f, pitch = 12f, wind = -1f },
        new() { name = "storm-far",     clock = 660,  hour = 15.5f, at = new Vector3(0f, 4f, 0f), yaw = 321f, pitch = 13f, wind = -1f },
        new() { name = "storm-near",    clock = 660,  hour = 15.5f, at = new Vector3(-8000f, 4f, 12000f), yaw = 315f, pitch = 14f, wind = -1f },
        new() { name = "sunset",        clock = 2400, hour = 18.1f, at = new Vector3(0f, 4f, 0f), yaw = 265f, pitch = 6f, wind = -1f },
        new() { name = "island",        clock = 2400, hour = 15.5f, at = new Vector3(0f, 3f, 0f), yaw = 0f, pitch = 2f, wind = -1f },
        new() { name = "island-ashore", clock = 2400, hour = 15.5f, at = new Vector3(0f, 6f, 300f), yaw = 200f, pitch = -6f, wind = -1f },
        new() { name = "hurricane",     clock = 660,  hour = 15.5f, at = new Vector3(0f, 6f, 0f), yaw = 321f, pitch = 4f, wind = 6f },
        new() { name = "looking-down",  clock = 2400, hour = 15.5f, at = new Vector3(0f, 4f, 0f), yaw = 150f, pitch = -35f, wind = 3f },
    };

    public struct Times { public double frame, main, render, gpu, worst, p99; public int frames; }

    readonly FrameTiming[] timing = new FrameTiming[1];
    float frameMs, mainMs, renderMs, gpuMs, worstMs, worstSoFar, worstSince;
    GUIStyle style;
    string benchFile;

    void Start()
    {
        var args = System.Environment.GetCommandLineArgs();
        for (int i = 0; i + 1 < args.Length; i++) if (args[i] == "-bench") benchFile = args[i + 1];
        Sky.noProbe = System.Array.IndexOf(args, "-no-probe") >= 0;
        Sky.noAmbient = System.Array.IndexOf(args, "-no-ambient") >= 0;
        if (benchFile != null) StartCoroutine(Bench());
    }

    void Update()
    {
        using var cost = Cost.Of("FrameMeter.Update");
        if (UnityEngine.InputSystem.Keyboard.current?.f3Key.wasPressedThisFrame == true) show = !show;
        float ms = Time.unscaledDeltaTime * 1000f;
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
        if (Time.unscaledTime - worstSince > 1f) { worstMs = worstSoFar; worstSoFar = 0f; worstSince = Time.unscaledTime; }
        if (measuring != null)
        {
            measuring.Add(ms);
            if (ms > 25f) hitches.Append($" {Time.realtimeSinceStartup - began:0.0}s:{ms:0}");
            if (got) { sumMain += timing[0].cpuMainThreadFrameTime; sumRender += timing[0].cpuRenderThreadFrameTime; sumGpu += timing[0].gpuFrameTime; timed++; }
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

    // --- Measuring a view ---

    List<float> measuring;
    double sumMain, sumRender, sumGpu;
    int timed;
    string benching;
    float began;
    readonly StringBuilder hitches = new();

    /// <summary>Starts counting frames (Stop gives the times since).</summary>
    public void Begin()
    {
        measuring = new List<float>(4096);
        sumMain = sumRender = sumGpu = 0.0; timed = 0;
        began = Time.realtimeSinceStartup; hitches.Clear();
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
        t.p99 = m[Mathf.Min(m.Count - 1, (int)(m.Count * 0.99f))];
        if (timed > 0) { t.main = sumMain / timed; t.render = sumRender / timed; t.gpu = sumGpu / timed; }
        return t;
    }

    /// <summary>Puts the game in a view: the clock running on from the view's moment, the hour, the wind and
    /// the camera.</summary>
    public static void Set(View v)
    {
        double t0 = Time.timeAsDouble;
        SeaClock.Source = () => v.clock + (Time.timeAsDouble - t0);
        SeaClock.Speed = 1f;
        SeaClock.Ahead = 0.0;
        var sky = Sky.Instance; var sea = Sea.Instance;
        if (sky != null) { sky.SetHour(v.hour); sky.driveSea = v.wind < 0f; }
        if (sea != null && v.wind >= 0f) { var w = sea.weather; w.windStrength = v.wind; sea.weather = w; }
        var helm = FindFirstObjectByType<Helm>();
        if (helm != null)
        {
            helm.Aboard(v.aboard);
            if (helm.overview != null) helm.overview.enabled = false;
        }
        if (v.aboard) return;
        var cam = Camera.main;
        // Above the sea, or above the home island's ground where the view stands on it.
        float level = Mathf.Max(sea != null ? sea.level : 0f, IslandPlan.Home(sky != null ? sky.seed : 1).Height(new Vector2(v.at.x, v.at.z)));
        cam.transform.SetPositionAndRotation(new Vector3(v.at.x, level + v.at.y, v.at.z), Quaternion.Euler(-v.pitch, v.yaw, 0f));
        cam.fieldOfView = 60f;
    }

    /// <summary>Records the game's picture for some seconds into a folder: small pictures a number of times a
    /// second (a film to look through), and frames.csv with every frame's length and how bright three
    /// patches of it were (the near sea, the far sea, the sky), to find a flicker or a hitch by its numbers.</summary>
    public void Record(string folder, float seconds = 10f, float perSecond = 30f) => StartCoroutine(Recording(folder, seconds, perSecond));

    public bool IsRecording { get; private set; }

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
        float from = Time.realtimeSinceStartup, nextShot = 0f;
        int frame = 0, shot = 0;
        var wait = new WaitForEndOfFrame();
        while (Time.realtimeSinceStartup - from < seconds)
        {
            yield return wait;
            ScreenCapture.CaptureScreenshotIntoRenderTexture(full);
            Graphics.Blit(full, small);
            var was = RenderTexture.active;
            RenderTexture.active = small;
            read.ReadPixels(new Rect(0, 0, w, h), 0, 0);
            RenderTexture.active = was;
            var px = read.GetPixelData<byte>(0);
            float Patch(int x0, int y0, int x1, int y1)
            {
                long sum = 0;
                for (int y = y0; y < y1; y++)
                    for (int x = x0; x < x1; x++) { int i = (y * w + x) * 3; sum += px[i] + px[i + 1] + px[i + 2]; }
                return sum / (3f * (x1 - x0) * (y1 - y0));
            }
            // (The capture is upside down on some graphics APIs: the patches are named by where they are in the file.)
            float t = Time.realtimeSinceStartup - from;
            var sea = Sea.Instance;
            rows.AppendLine(string.Format(inv, "{0},{1:0.0000},{2:0.00},{3:0.00},{4:0.00},{5:0.00},{6:0.000},{7:0.00},{8:0.00},{9},{10:0.000}",
                frame, t, Time.unscaledDeltaTime * 1000f, Patch(300, 20, 460, 70), Patch(300, 100, 460, 125), Patch(300, 210, 460, 260),
                SeaClock.Now, sea != null ? sea.Origin.x : 0.0, sea != null ? sea.Origin.z : 0.0, sea != null ? sea.Waves.drawn : 0, sea != null ? sea.Waves.SignificantHeight : 0f));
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
        sb.AppendLine("view,fps,frame_ms,main_ms,render_ms,gpu_ms,p99_ms,worst_ms,frames,hitches (when:ms over 25)");
        yield return new WaitForSecondsRealtime(3f);
        string only = null;
        var args = System.Environment.GetCommandLineArgs();
        for (int i = 0; i + 1 < args.Length; i++) if (args[i] == "-bench-views") only = "," + args[i + 1] + ",";
        var costs = new System.Text.StringBuilder();
        foreach (var v in Views)
        {
            if (only != null && !only.Contains("," + v.name + ",")) continue;
            benching = v.name;
            Set(v);
            // The islands near the view are built on other threads; the kept clouds settle.
            float until = Time.realtimeSinceStartup + settle;
            while (Time.realtimeSinceStartup < until || (Islands.Instance != null && !Islands.Instance.Ready && Time.realtimeSinceStartup < until + 30f)) yield return null;
            Begin();
            Cost.Report();
            yield return new WaitForSecondsRealtime(seconds);
            var t = Stop();
            // (What each part of the game cost the main thread in this view, beside the table.)
            costs.AppendLine("== " + v.name).AppendLine(Cost.Report());
            File.WriteAllText(Path.ChangeExtension(benchFile, ".costs.txt"), costs.ToString());
            sb.AppendLine(string.Format(inv, "{0},{1:0.0},{2:0.00},{3:0.00},{4:0.00},{5:0.00},{6:0.00},{7:0.00},{8},{9}",
                v.name, t.frame > 0 ? 1000.0 / t.frame : 0, t.frame, t.main, t.render, t.gpu, t.p99, t.worst, t.frames, hitches));
            File.WriteAllText(benchFile, sb.ToString());
        }
        Application.Quit();
    }

    static float Arg(string name, float otherwise)
    {
        var args = System.Environment.GetCommandLineArgs();
        for (int i = 0; i + 1 < args.Length; i++)
            if (args[i] == name && float.TryParse(args[i + 1], NumberStyles.Float, CultureInfo.InvariantCulture, out float f)) return f;
        return otherwise;
    }
}
