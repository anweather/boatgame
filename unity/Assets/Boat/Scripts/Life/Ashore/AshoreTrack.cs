using UnityEngine;

// Where the crew has been these last seconds (#246), a place for each of them every quarter of a second of the world's clock: all that a flight, a scolding or a led goat is worked out from. Each machine keeps its own, from the places the network already sends.
public sealed class AshoreTrack
{
    public const int PerSecond = 4, Kept = 256, MostCrew = 8;
    public const float Tick = 1f / PerSecond, Still = 0.45f, Hasty = 1.7f, WalkPace = 1.5f, RunPace = 4.5f;

    readonly Vector2[] at = new Vector2[Kept * MostCrew];
    readonly bool[] here = new bool[Kept * MostCrew];
    readonly float[] shows = new float[Kept * MostCrew];
    long newest = long.MinValue;

    public long Newest => newest;

    public static long TickOf(double clock) => (long)System.Math.Floor(clock * PerSecond);

    public const double GoneFor = 3.0;

    public static int Seat(int who)
    {
        int seat = who % MostCrew;
        return seat < 0 ? seat + MostCrew : seat;
    }

    public static bool HasLeft(double clock, double lastSeen, double since)
    {
        double here = lastSeen > since ? lastSeen : since;
        return clock - here > GoneFor;
    }

    static int Slot(long tick, int who) => (int)(((tick % Kept) + Kept) % Kept) * MostCrew + who;

    public void Begin(long tick)
    {
        if (newest != long.MinValue && tick > newest && tick - newest < Kept)
            for (long t = newest + 1; t <= tick; t++) Wipe(t);
        else if (tick != newest)
            for (int k = 0; k < Kept; k++) Wipe(tick - k);
        newest = tick;
    }

    void Wipe(long tick)
    {
        for (int who = 0; who < MostCrew; who++) here[Slot(tick, who)] = false;
    }

    public void Put(long tick, int who, Vector2 p, float seenAs = 1f)
    {
        if (who < 0 || who >= MostCrew) return;
        at[Slot(tick, who)] = p;
        here[Slot(tick, who)] = true;
        shows[Slot(tick, who)] = seenAs;
    }

    public void Becomes(int was, int now)
    {
        for (int k = 0; k < Kept; k++)
        {
            int from = k * MostCrew + was, to = k * MostCrew + now;
            (at[to], here[to], shows[to]) = (at[from], here[from], shows[from]);
            here[from] = false;
        }
    }

    public bool At(long tick, int who, out Vector2 p)
    {
        p = default;
        if (newest == long.MinValue || tick > newest || tick <= newest - Kept || who < 0 || who >= MostCrew || !here[Slot(tick, who)]) return false;
        p = at[Slot(tick, who)];
        return true;
    }

    public float Loudness(long tick, int who)
    {
        if (!At(tick, who, out var now)) return 0f;
        if (!At(tick - 3, who, out var then)) return shows[Slot(tick, who)];
        float pace = (now - then).magnitude / (3f * Tick);
        return shows[Slot(tick, who)] * (pace < WalkPace ? Mathf.Lerp(Still, 1f, pace / WalkPace) : Mathf.Lerp(1f, Hasty, (pace - WalkPace) / (RunPace - WalkPace)));
    }

    public bool Behind(int who, double clock, float metres, out Vector2 p, out Vector2 way)
    {
        way = Vector2.up;
        long tick = TickOf(clock);
        if (!At(tick, who, out p) && !At(--tick, who, out p)) return false;
        float left = metres;
        var from = p;
        for (long t = tick - 1; t > tick - Kept + 1; t--)
        {
            if (!At(t, who, out var q)) break;
            float step = (from - q).magnitude;
            if (step > 1e-3f) way = (from - q) / step;
            if (step >= left)
            {
                p = from - way * left;
                return true;
            }
            left -= step;
            from = q;
        }
        p = from - way * left;
        return true;
    }
}
