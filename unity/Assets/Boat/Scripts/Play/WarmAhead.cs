using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Unity.Jobs;
using Unity.Jobs.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.Experimental.Rendering;

// The shaders' forms made ready before they are first drawn (-warm-ahead): the recordings kept with the build for this machine's kind of drawing (StreamingAssets/FirstMet, made by FormsRecorded), a file a chapter, in the order of their names: home's first two behind the dark screen, whole and side by side, the rest a few a frame, as WarmPace allows, for the step of the bodies waits for whatever Unity's workers are in the middle of (1.4 s, once, with a whole chapter in hand as the dark ended). So the dark is told while those two are not ready, and ends after them (StartHold.FormsInHand): the first picture is drawn with states of both. On the Mac the shaders' texts are given to the driver first, on threads of their own (DriverTextsFed), and a chapter waits for its own; then the states are made on Unity's workers. On Direct3D 11, where Unity makes the shaders alone and on the frame, WarmByName does all of it. With -take-texts every chapter is made ready at once and what the driver was given is written down. unity/docs/first-met.md.
public sealed class WarmAhead : MonoBehaviour
{
    public const string Flag = "-warm-ahead", Folder = "FirstMet";
    const int MostAtOnce = 4, WholeInTheDark = 2;
    const float TakesFor = 15f;

    sealed class Chapter
    {
        public string name;
        public GraphicsStateCollection forms;
        public int all, asked, batches;
        public float from;
        public double held;
    }

    readonly Queue<string> unread = new();
    readonly Queue<Chapter> chapters = new();
    readonly WarmPace pace = new();
    JobHandle making;
    int batch, finished;
    double held, beyond, readMs, longestInTheDark;
    bool darkBatch;
    float playedFrom = float.NaN;

    static bool Dark => Castaway.Instance is { Begun: true, Waiting: true };

    public static string Kind => $"{Application.platform}-{SystemInfo.graphicsDeviceType}";

    public static bool InStates => SystemInfo.supportsParallelPSOCreation;

    public static string Kept => Path.Combine(Application.streamingAssetsPath, Folder, Kind);

    static bool Asked => !Application.isEditor && (CommandLine.Has(Flag) || DriverTextsTaken.Takes);

    static string Say(string words, params object[] with) => "WARM AHEAD " + string.Format(CultureInfo.InvariantCulture, words, with);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void BeforeAll()
    {
        if (Application.isEditor) return;
        DriverTextsTaken.Now.Begin(Kept);
        if (Asked && !DriverTextsTaken.Takes) DriverTextsFed.Now.Begin(Kept);
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (!Asked) return;
        if (!InStates)
        {
            WarmByName.Begin(Kept);
            return;
        }
        var files = Directory.Exists(Kept) ? Directory.GetFiles(Kept, "*.graphicsstate") : new string[0];
        if (files.Length == 0)
        {
            Debug.Log(Say("nothing: no recording for {0} is kept with this build", Kind));
            return;
        }
        if (MetalCalls.Here && !DriverTextsTaken.Takes && !DriverTextsFed.Now.Feeding)
        {
            Debug.Log(Say("nothing: this build has not the shaders' texts for the driver (node tools/make/driver-texts.mjs), and without them each form holds the game as long as its first drawing would"));
            return;
        }
        System.Array.Sort(files, System.StringComparer.Ordinal);
        var go = new GameObject("Warm ahead");
        DontDestroyOnLoad(go);
        var warm = go.AddComponent<WarmAhead>();
        foreach (string f in files) warm.unread.Enqueue(f);
        FramePhases.Install(true);
        if (DriverTextsTaken.Takes) warm.AllAtOnce();
    }

    void OnDestroy() => making.Complete();

    void Update()
    {
        using var cost = Cost.Of("WarmAhead.Update");
        if (DriverTextsTaken.Takes)
        {
            Takes();
            return;
        }
        if (!Dark) DriverTextsFed.Now.Gently();
        if (unread.Count > 0) ReadOn();
        if (batch > 0) Follow();
        else pace.Quiet(FramePhases.Ms);
        if (batch == 0) Next();
        TellTheDark();
    }

    void TellTheDark()
    {
        if (Castaway.Instance is { } start) start.Hold.FormsInHand = !GameClock.Scripted && enabled && finished < WholeInTheDark;
    }

    static double Since(long from) => (GameClock.Ticks - from) * 1000.0 / GameClock.TicksASecond;

    void ReadOn()
    {
        do Read(unread.Dequeue());
        while (Dark && unread.Count > 0 && finished + chapters.Count < WholeInTheDark);
    }

    void Read(string file)
    {
        long from = GameClock.Ticks;
        var forms = new GraphicsStateCollection();
        bool read = forms.LoadFromFile(file);
        int all = !read ? 0 : InStates ? forms.totalGraphicsStateCount : forms.variantCount;
        double took = Since(from);
        readMs += took;
        string name = Path.GetFileNameWithoutExtension(file);
        if (all > 0) chapters.Enqueue(new Chapter { name = name, forms = forms, all = all });
        Debug.Log(Say("{0}: {1} in {2:0.0} ms", name, read ? $"{forms.variantCount} forms, {forms.totalGraphicsStateCount} states read" : "NOT read", took));
    }

    void Follow()
    {
        if (!darkBatch) beyond = System.Math.Max(beyond, pace.Beyond(FramePhases.Ms));
        if (!making.IsCompleted) return;
        making.Complete();
        if (!darkBatch) pace.Took(System.Math.Max(held, beyond), batch, WarmPace.FrameMs);
        batch = 0;
    }

    void Next()
    {
        while (chapters.Count > 0 && (chapters.Peek().forms.isWarmedUp || chapters.Peek().asked >= chapters.Peek().all))
        {
            Finished(chapters.Dequeue());
            finished++;
        }
        if (chapters.Count == 0)
        {
            if (unread.Count > 0) return;
            Debug.Log(Say("done {0:0} s after the start: the longest a batch held a frame {1:0.0} ms, {2} over their time; {3:0} ms behind the dark", GameClock.RealSeconds, pace.Longest, pace.Over, longestInTheDark));
            enabled = false;
            return;
        }
        var chapter = chapters.Peek();
        if (!DriverTextsFed.Now.Ready(chapter.name)) return;
        darkBatch = Dark;
        bool whole = darkBatch && finished < WholeInTheDark;
        batch = whole ? chapter.all - chapter.asked : pace.Next(WarmPace.FrameMs, InStates ? Mathf.Clamp(JobsUtility.JobWorkerCount / 4, 1, MostAtOnce) : MostAtOnce);
        if (batch > 0) Make(chapter);
        if (whole) BesideIt();
    }

    void BesideIt()
    {
        var next = chapters.Count > 1 && finished + 1 < WholeInTheDark ? chapters.ToArray()[1] : null;
        if (next == null || !DriverTextsFed.Now.Ready(next.name)) return;
        var (first, asked, took) = (making, batch, held);
        batch = next.all - next.asked;
        Make(next);
        making = JobHandle.CombineDependencies(first, making);
        (batch, held) = (batch + asked, held + took);
    }

    void Make(Chapter chapter)
    {
        if (chapter.asked == 0) chapter.from = GameClock.RealSeconds;
        long from = GameClock.Ticks;
        making = chapter.forms.WarmUpProgressively(batch);
        JobHandle.ScheduleBatchedJobs();
        held = Since(from);
        beyond = 0.0;
        chapter.asked += batch;
        chapter.batches++;
        chapter.held += held;
        if (darkBatch) longestInTheDark = System.Math.Max(longestInTheDark, held);
    }

    static void Finished(Chapter c) => Debug.Log(Say("{0}: {1} made ready in {2} batches over {3:0.0} s, {4:0} ms of them holding a frame, {5:0} s after the start{6}", c.name, c.all, c.batches, GameClock.RealSeconds - c.from, c.held, GameClock.RealSeconds, Dark ? ", behind the dark" : ""));

    void AllAtOnce()
    {
        string first = Path.GetFileNameWithoutExtension(unread.Peek());
        while (unread.Count > 0) Read(unread.Dequeue());
        foreach (var c in chapters)
        {
            DriverTextsTaken.Now.Turn(c.name);
            c.forms.WarmUp().Complete();
        }
        DriverTextsTaken.Now.Turn(first);
    }

    void Takes()
    {
        if (Castaway.Instance is not { Begun: true, Waiting: false }) return;
        if (float.IsNaN(playedFrom)) playedFrom = GameClock.RealSeconds;
        if (GameClock.RealSeconds - playedFrom < TakesFor) return;
        DriverTextsTaken.Now.Write();
        Application.Quit();
        enabled = false;
    }
}
