using UnityEngine;

// The game clock (D17, B42): the one clock the game tells the time by, and the only code that reads Unity's own
// time or sets its time scale. Now is the shared time the sea, the weather and the day run on (D3: every machine
// puts the same wave under the same boat); its source is real (this machine's game time), the host's
// (Net/NetWorld, for a second player), or scripted (UseScript: a fixed step a frame from a fixed start, so a test
// run repeats). Time, Step and PhysicsStep are this machine's game seconds, for how long since and how far to move.
// Multiplier runs the whole game faster, physics too, for a test (Shift F5); Speed hurries only the world's time
// (the day, the weather and the living things) ahead of the shared clock (F5), and Ahead is how far it has gone.
public static class GameClock
{
    public enum Kind { Real, Host, Scripted }

    public static Kind SourceKind { get; private set; } = Kind.Real;

    static System.Func<double> source;

    public static System.Func<double> Source
    {
        get => source;
        set
        {
            source = value;
            if (value == null && SourceKind != Kind.Scripted) SourceKind = Kind.Real;
        }
    }

    public static double Now => source != null ? source() : Application.isPlaying ? UnityEngine.Time.timeAsDouble : EditorNow();

    public static float Time => Application.isPlaying ? UnityEngine.Time.time : (float)EditorNow();

    public static double TimeAsDouble => Application.isPlaying ? UnityEngine.Time.timeAsDouble : EditorNow();

    public static float Step => UnityEngine.Time.deltaTime;

    public static float PhysicsStep => UnityEngine.Time.fixedDeltaTime;

    public static int Frame => UnityEngine.Time.frameCount;

    public static float StepAtMost(float seconds) => Mathf.Min(UnityEngine.Time.deltaTime, seconds * Multiplier);

    public static float Next(float every) => (Mathf.Floor((Time + 1e-3f) / every) + 1f) * every;

    public static bool Reached(float at) => Time >= at - 1e-3f;

    public static float FrameTookSeconds => UnityEngine.Time.unscaledDeltaTime;

    public static bool Scripted => SourceKind == Kind.Scripted;

    public static float Multiplier { get; private set; } = 1f;

    public static bool Held { get; private set; }

    public static readonly float[] Multipliers = { 1f, 2f, 4f, 8f };

    public static void SetMultiplier(float times)
    {
        Multiplier = Mathf.Clamp(times, 0.1f, 16f);
        Apply();
    }

    public static void Quicker()
    {
        int i = System.Array.IndexOf(Multipliers, Multiplier);
        SetMultiplier(Multipliers[(i + 1) % Multipliers.Length]);
    }

    public static void Hold(bool held)
    {
        Held = held;
        Apply();
    }

    public static void UseReal()
    {
        SourceKind = Kind.Real;
        source = null;
        Apply();
    }

    public static void UseHost(System.Func<double> host)
    {
        SourceKind = Kind.Host;
        source = host;
        Apply();
    }

    public static void UseScript(double startingAt)
    {
        SourceKind = Kind.Scripted;
        double at = UnityEngine.Time.timeAsDouble;
        source = () => startingAt + (UnityEngine.Time.timeAsDouble - at);
        Apply();
    }

    public static void ScriptSteps()
    {
        SourceKind = Kind.Scripted;
        Apply();
    }

    static void Apply()
    {
        UnityEngine.Time.timeScale = Held ? 0f : Scripted ? 1f : Multiplier;
        UnityEngine.Time.captureDeltaTime = Scripted ? UnityEngine.Time.fixedDeltaTime * Multiplier : 0f;
    }

    public static float Speed = 1f;

    public static double Ahead;

    public static double World => Now + Ahead;

    static int ranOn = -1;

    public static void Run()
    {
        if (!Application.isPlaying || UnityEngine.Time.frameCount == ranOn) return;
        ranOn = UnityEngine.Time.frameCount;
        Ahead += (Speed - 1f) * (double)UnityEngine.Time.deltaTime;
    }

    public static readonly float[] Speeds = { 1f, 2f, 3f, 6f, 12f, 30f };

    public static void Faster()
    {
        int i = System.Array.IndexOf(Speeds, Speed);
        Speed = Speeds[(i + 1) % Speeds.Length];
    }

    static double EditorNow()
    {
#if UNITY_EDITOR
        return UnityEditor.EditorApplication.timeSinceStartup;
#else
        return UnityEngine.Time.realtimeSinceStartupAsDouble;
#endif
    }
}
