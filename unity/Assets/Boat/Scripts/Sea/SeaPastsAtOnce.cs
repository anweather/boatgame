using Unity.Jobs;

// The sky's weather here at each of the sea's memory's lags (SeaWaves.Lags), asked at once on the engine's worker threads (T110): a job a lag, the main thread waiting and helping, so the once-a-second memory (Sea.Remember) costs a frame about one lag's time, not ten. The asked function must be safe to call from several threads at once (Sky.PastAt: its scratch is each thread's own); what it reads must not change while the job runs, which it cannot, the main thread waiting on it.
public static class SeaPastsAtOnce
{
    static System.Func<double, SeaWeather> asked;
    static double at;
    static SeaWeather[] into;

    struct Job : IJobParallelFor
    {
        public void Execute(int j) => into[j] = asked(System.Math.Max(0.0, at - SeaWaves.Lags[j]));
    }

    public static void Fill(System.Func<double, SeaWeather> past, double time, SeaWeather[] pasts)
    {
        asked = past;
        at = time;
        into = pasts;
        try
        {
            new Job().Schedule(pasts.Length, 1).Complete();
        }
        finally
        {
            asked = null;
            into = null;
        }
    }
}
