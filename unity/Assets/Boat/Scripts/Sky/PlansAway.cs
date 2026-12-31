using System.Collections.Concurrent;
using System.Threading;

// Plans of the weather made away from the picture (brief 627): a fog bank's or a calm's plan reads half a day of weather, tens of thousandths of a second each. A thread that draws the picture, or that such a thread waits for, says so (Here); on it a plan never made is handed to a worker, counted (Missed) and taken as not there, and every asking hands over what will be asked within AheadSeconds and AheadMetres too (further ahead the faster the world runs, as while all sleep: WorldWent), so while one walks or sails a plan is whole well before it says anything, and two players read the same weather at the same moment. Missed rises only after a leap, and whoever asked then keeps what it had. Any other thread works its plans out at once.
public static class PlansAway
{
    public const float AheadAtRest = 180f, AheadMetres = 600f, WorkersTake = 12f, RunsMost = 60f, LeapFrom = 90f, SettlesIn = 1f;

    static float runs = 1f;

    public static float Runs => Volatile.Read(ref runs);

    public static float AheadSeconds => AheadAtRest + WorkersTake * (Runs - 1f);

    public static void WorldWent(double seconds, float realSeconds)
    {
        if (realSeconds <= 0f || seconds < 0.0 || seconds > LeapFrom) return;
        Volatile.Write(ref runs, System.Math.Clamp(System.Math.Max((float)(seconds / realSeconds), runs - RunsMost * realSeconds / SettlesIn), 1f, RunsMost));
    }

    [System.ThreadStatic] static bool here;
    [System.ThreadStatic] static int missed;
    [System.ThreadStatic] static System.Action<System.Action> hands;
    static int missedWaitedFor, working;

    public static bool Working => Volatile.Read(ref working) > 0;

    public static bool Here { get => here; set => here = value; }

    public static int Missed => missed;

    public static int MissedWaitedFor => Volatile.Read(ref missedWaitedFor);

    public static System.Action<System.Action> Hands { set => hands = value; }

    public readonly struct Scope : System.IDisposable
    {
        readonly bool was, waitedFor;
        readonly int before;

        public Scope(bool now, bool waitedFor)
        {
            was = here;
            this.waitedFor = waitedFor;
            before = missed;
            here = now;
        }

        public void Dispose()
        {
            here = was;
            if (waitedFor && missed != before) Interlocked.Increment(ref missedWaitedFor);
        }
    }

    public static Scope AtOnce() => new(false, false);

    public static Scope WaitedFor(bool drawn) => new(drawn, true);

    public static void Misses() => missed++;

    public static void Give<TKey>(ConcurrentDictionary<TKey, bool> asked, TKey key, System.Action make)
    {
        if (!asked.TryAdd(key, true)) return;
        Interlocked.Increment(ref working);
        System.Action made = () => Made(asked, key, make);
        if (hands != null) hands(made);
        else LowWork.Run(made);
    }

    static void Made<TKey>(ConcurrentDictionary<TKey, bool> asked, TKey key, System.Action make)
    {
        bool was = here;
        here = false;
        try { make(); }
        finally
        {
            here = was;
            asked.TryRemove(key, out _);
            Interlocked.Decrement(ref working);
        }
    }
}
