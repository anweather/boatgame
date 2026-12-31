using UnityEngine;

// The game clock (D17, B42): the one clock the game tells the time by, and the only code that reads Unity's own time or sets its time scale. Now is the shared time the sea, the weather and the day run on (D3: every machine puts the same wave under the same boat); its source is real (this machine's game time), the host's (Net/NetWorld, for a second player), or scripted (UseScript: a fixed step a frame from a fixed start, so a test run repeats). Time, Step and PhysicsStep are this machine's game seconds, for how long since and how far to move. Multiplier runs the whole game faster, physics too, for a test (Shift F5); Speed hurries only the world's time (the day, the weather and the living things) ahead of the shared clock (F5), and Ahead is how far it has gone. Whatever moves the world's time back, an earlier save opened or a host's earlier hour followed, tells everybody who remembers a moment of it, there and then (WentBack, GameDay.cs).
public static class GameClock
{
    public enum Kind { Real, Host, Scripted }

    public static Kind SourceKind { get; private set; } = Kind.Real;

    public enum Rank { Measurer, Menu, Network }

    public sealed class Asks<T>
    {
        readonly System.Collections.Generic.List<(string who, Rank rank, T value)> asks = new();

        public void Take(string who, Rank rank, T value)
        {
            GiveUp(who);
            asks.Add((who, rank, value));
        }

        public void GiveUp(string who)
        {
            for (int i = asks.Count - 1; i >= 0; i--) if (asks[i].who == who) asks.RemoveAt(i);
        }

        int Standing()
        {
            int at = -1;
            for (int i = 0; i < asks.Count; i++) if (at < 0 || asks[i].rank >= asks[at].rank) at = i;
            return at;
        }

        public bool Stands(out T value)
        {
            int at = Standing();
            value = at >= 0 ? asks[at].value : default;
            return at >= 0;
        }

        public string Holder => Standing() is var at && at >= 0 ? asks[at].who : null;
    }

    static System.Func<double> source;

    static readonly Asks<System.Func<double>> sourceAsks = new();

    public static System.Func<double> Source => sourceAsks.Stands(out var asked) ? asked : source;

    public static void AskSource(string who, Rank rank, System.Func<double> asked) => sourceAsks.Take(who, rank, asked);

    public static void GiveUpSource(string who) => sourceAsks.GiveUp(who);

    public static string SourceHolder => sourceAsks.Holder;

    public static double Now => Source is { } from ? from() : TimeAsDouble;

    public static float Time => Application.isPlaying ? UnityEngine.Time.time : (float)EditorNow();

    public static double TimeAsDouble => Application.isPlaying ? UnityEngine.Time.timeAsDouble : EditorNow();

    public static float Step => UnityEngine.Time.deltaTime;

    public static float PhysicsStep
    {
        get => UnityEngine.Time.fixedDeltaTime;
        set => UnityEngine.Time.fixedDeltaTime = value;
    }

    public static int Frame => UnityEngine.Time.frameCount;

    public static float StepAtMost(float seconds) => Mathf.Min(UnityEngine.Time.deltaTime, seconds);

    public static float Next(float every) => (Mathf.Floor((Time + 1e-3f) / every) + 1f) * every;

    public static bool Reached(float at) => Time >= at - 1e-3f;

    public static float FrameTookSeconds => UnityEngine.Time.unscaledDeltaTime;

    public static float RealSeconds => UnityEngine.Time.realtimeSinceStartup;

    public static float RealFrameTime => UnityEngine.Time.unscaledTime;

    public static long Ticks => System.Diagnostics.Stopwatch.GetTimestamp();

    public static long TicksASecond => System.Diagnostics.Stopwatch.Frequency;

    public static System.DateTime WallNow => System.DateTime.Now;

    public static WaitForSecondsRealtime WaitReal(float seconds) => new WaitForSecondsRealtime(seconds);

    public static double WorkerSeconds => System.Diagnostics.Stopwatch.GetTimestamp() / (double)System.Diagnostics.Stopwatch.Frequency;

    public static float CatchUpAtMost => UnityEngine.Time.maximumDeltaTime;

    public static bool Scripted => SourceKind == Kind.Scripted;

    public static float Multiplier { get; private set; } = 1f;

    public static bool Held { get; private set; }

    public static bool FramesFixed => Scripted || Held || frameStep > 0f;

    public static readonly float[] Multipliers = { 1f, 2f, 4f, 8f };

    public static void SetMultiplier(float times)
    {
        Multiplier = Mathf.Clamp(times, 0.1f, 16f);
        Apply();
    }

    public static void Quicker() => SetMultiplier(Multipliers[(System.Array.IndexOf(Multipliers, Multiplier) + 1) % Multipliers.Length]);

    public static void Hold(bool held)
    {
        Held = held;
        Apply();
    }

    static void Use(Kind kind, System.Func<double> from)
    {
        (SourceKind, source) = (kind, from);
        Apply();
    }

    public static void UseReal() => Use(Kind.Real, null);
    public static void UseHost(System.Func<double> host) => Use(Kind.Host, host);

    public static void UseScript(double startingAt)
    {
        double at = UnityEngine.Time.timeAsDouble;
        Use(Kind.Scripted, () => startingAt + (UnityEngine.Time.timeAsDouble - at));
    }

    public static void ScriptSteps()
    {
        SourceKind = Kind.Scripted;
        Apply();
    }

    static float frameStep;

    public static void StepEachFrame(float seconds)
    {
        frameStep = seconds;
        Apply();
    }

    static void Apply()
    {
        UnityEngine.Time.timeScale = Held ? 0f : Scripted ? 1f : Multiplier;
        UnityEngine.Time.captureDeltaTime = frameStep > 0f ? frameStep : Scripted ? UnityEngine.Time.fixedDeltaTime * Multiplier : 0f;
    }

    public const string TheMenu = "the menu";

    static readonly Asks<float> speedAsks = new();

    public static float Speed => speedAsks.Stands(out float asked) ? asked : 1f;

    public static void AskSpeed(string who, Rank rank, float speed) => speedAsks.Take(who, rank, speed);

    public static void GiveUpSpeed(string who) => speedAsks.GiveUp(who);

    public static string SpeedHolder => speedAsks.Holder;

    static double ahead;

    static readonly Asks<double> aheadAsks = new();

    public static double Ahead => aheadAsks.Stands(out double asked) ? asked : ahead;

    public static void AskAhead(string who, Rank rank, double asked)
    {
        aheadAsks.Take(who, rank, asked);
        Tells();
    }

    public static void GiveUpAhead(string who)
    {
        double was = Ahead;
        aheadAsks.GiveUp(who);
        if (!aheadAsks.Stands(out _)) ahead = was;
    }

    public static string AheadHolder => aheadAsks.Holder;

    public static void MoveAhead(double by) => ahead += by;

    public static void MoveAheadTo(double to) => ahead = to;

    public static void MoveWorldTo(double world)
    {
        ahead += world - World;
        Tells();
    }

    static void Tells() => WentBack.Tell(seen.world, (seen = (seen.frame, World)).world, TellsOne);

    static void TellsOne(IRemembersTime one, double was, double now)
    {
        try { one.ClockWentBack(was, now); }
        catch (System.Exception e) { Debug.LogException(e); }
    }

    public static double World => Now + Ahead;

    static (int frame, double world) seen = (-1, double.NegativeInfinity);

    public static void Run()
    {
        if (!Application.isPlaying || UnityEngine.Time.frameCount == seen.frame) return;
        seen.frame = UnityEngine.Time.frameCount;
        ahead += (Speed - 1f) * (double)UnityEngine.Time.deltaTime;
        Tells();
    }

    public static readonly float[] Speeds = { 1f, 2f, 3f, 6f, 12f, 30f };

    public static void Faster() => AskSpeed(TheMenu, Rank.Menu, Speeds[(System.Array.IndexOf(Speeds, Speed) + 1) % Speeds.Length]);

    public static void SpeedNormal() => GiveUpSpeed(TheMenu);

    static double EditorNow()
    {
#if UNITY_EDITOR
        return UnityEditor.EditorApplication.timeSinceStartup;
#else
        return UnityEngine.Time.realtimeSinceStartupAsDouble;
#endif
    }
}
