using System.Collections.Generic;
using System.IO;
using Unity.Jobs;
using Unity.Jobs.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.Experimental.Rendering;

// The shaders' forms made ready before they are first drawn (-warm-ahead; off, nothing of it is there): the recordings kept with the build for this machine's kind of drawing (StreamingAssets/FirstMet, made by FormsRecorded) read as the game starts, one a frame, then made ready chapter after chapter, home's behind the dark screen and the rest a few a frame while one plays, as WarmPace allows. On Metal and Direct3D 12 the driver works on Unity's workers and a batch is waited for without holding a frame; on Direct3D 11 Unity makes the shaders alone, on the frame. unity/docs/first-met.md.
public sealed class WarmAhead : MonoBehaviour
{
    public const string Flag = "-warm-ahead", Folder = "FirstMet";
    const int MostAtOnce = 4, MostInTheDark = 16, FewestFrames = 3;

    sealed class Chapter
    {
        public string name;
        public GraphicsStateCollection forms;
        public int all, asked, frames;
        public float from;
    }

    readonly Queue<string> unread = new();
    readonly Queue<Chapter> chapters = new();
    readonly WarmPace pace = new();
    JobHandle making;
    int batch, started;
    double held, beyond, budget, readMs;
    bool first = true;

    static bool Dark => Castaway.Instance != null && Castaway.Instance.Begun && Castaway.Instance.Waiting;

    public static string Kind => $"{Application.platform}-{SystemInfo.graphicsDeviceType}";

    public static bool InStates => SystemInfo.supportsParallelPSOCreation;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (Application.isEditor || !CommandLine.Has(Flag)) return;
        string folder = Path.Combine(Application.streamingAssetsPath, Folder, Kind);
        var files = Directory.Exists(folder) ? Directory.GetFiles(folder, "*.graphicsstate") : new string[0];
        if (files.Length == 0)
        {
            Debug.Log($"WARM AHEAD nothing: no recording for {Kind} is kept with this build");
            return;
        }
        System.Array.Sort(files, System.StringComparer.Ordinal);
        var go = new GameObject("Warm ahead");
        DontDestroyOnLoad(go);
        var warm = go.AddComponent<WarmAhead>();
        foreach (string f in files) warm.unread.Enqueue(f);
        FramePhases.Install(true);
    }

    void OnDestroy() => making.Complete();

    void Update()
    {
        using var cost = Cost.Of("WarmAhead.Update");
        if (unread.Count > 0) Read(unread.Dequeue());
        else if (batch > 0) Follow();
        else pace.Quiet(FramePhases.Ms);
        if (unread.Count == 0 && batch == 0) Next();
    }

    static double Since(long from) => (GameClock.Ticks - from) * 1000.0 / GameClock.TicksASecond;

    void Read(string file)
    {
        long from = GameClock.Ticks;
        var forms = new GraphicsStateCollection();
        bool read = forms.LoadFromFile(file);
        int all = !read ? 0 : InStates ? forms.totalGraphicsStateCount : forms.variantCount;
        double took = Since(from);
        readMs += took;
        if (all > 0) chapters.Enqueue(new Chapter { name = Path.GetFileNameWithoutExtension(file), forms = forms, all = all });
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "WARM AHEAD {0}: {1} in {2:0.0} ms{3}", Path.GetFileNameWithoutExtension(file), read ? $"{forms.variantCount} forms, {forms.totalGraphicsStateCount} states read" : "NOT read", took, unread.Count == 0 ? string.Format(System.Globalization.CultureInfo.InvariantCulture, "; all read in {0:0} ms", readMs) : ""));
    }

    void Follow()
    {
        bool dark = Dark;
        if (!dark) beyond = System.Math.Max(beyond, pace.Beyond(FramePhases.Ms));
        if (!making.IsCompleted) return;
        making.Complete();
        pace.Took(System.Math.Max(held, beyond), batch, budget);
        batch = 0;
    }

    void Next()
    {
        while (chapters.Count > 0 && (chapters.Peek().forms.isWarmedUp || chapters.Peek().asked >= chapters.Peek().all)) Finished(chapters.Dequeue());
        if (chapters.Count == 0)
        {
            Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "WARM AHEAD done {0:0} s after the start: the longest a batch held a frame {1:0.0} ms, {2} over their time", GameClock.RealSeconds, pace.Longest, pace.Over));
            enabled = false;
            return;
        }
        if (++started <= FewestFrames) return;
        var chapter = chapters.Peek();
        bool dark = first && Dark;
        budget = dark ? WarmPace.DarkMs : WarmPace.FrameMs;
        int most = dark ? MostInTheDark : MostAtOnce;
        if (InStates) most = Mathf.Clamp(JobsUtility.JobWorkerCount / (dark ? 2 : 4), 1, most);
        batch = pace.Next(budget, most);
        if (batch == 0) return;
        if (chapter.asked == 0) chapter.from = GameClock.RealSeconds;
        long from = GameClock.Ticks;
        making = chapter.forms.WarmUpProgressively(batch);
        JobHandle.ScheduleBatchedJobs();
        held = Since(from);
        beyond = 0.0;
        chapter.asked += batch;
        chapter.frames++;
    }

    void Finished(Chapter c)
    {
        first = false;
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "WARM AHEAD {0}: {1} made ready in {2} batches over {3:0.0} s, {4:0} s after the start{5}", c.name, c.all, c.frames, GameClock.RealSeconds - c.from, GameClock.RealSeconds, Dark ? ", behind the dark" : ""));
    }
}
