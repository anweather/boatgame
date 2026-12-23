using System;

// How many sounds play at once and which gives way (#1436, -ears), as plain sums: a sound that cannot be heard where the ears are never starts; when every voice is busy the quietest at the ears now gives its place up, and never to a sound quieter than itself; one near its end counts for less than one just begun. A loop nobody can hear is put to sleep, and comes back where it would have been.
public struct Playing
{
    public float loud, gone, lasts;

    public readonly float Now => loud * WhichPlays.Left(gone, lasts);
}

public static class WhichPlays
{
    public const float SilentDb = -66f, WakesDb = -60f, Sleeps = 2f, Fades = 0.12f, Beats = 1.26f;

    public static readonly float Silent = (float)Math.Pow(10.0, SilentDb / 20.0), Wakes = (float)Math.Pow(10.0, WakesDb / 20.0);

    public static float Left(float gone, float lasts)
    {
        if (lasts <= 0f || gone >= lasts) return 0f;
        float left = (lasts - gone) / (lasts * Fades);
        return left >= 1f ? 1f : left * left;
    }

    public static bool Starts(float loudAtTheEars) => loudAtTheEars > Silent;

    public static int GivesWay(Playing[] playing, int count, float asks)
    {
        int quietest = -1;
        float least = asks / Beats;
        for (int i = 0; i < count; i++)
        {
            float now = playing[i].Now;
            if (now >= least) continue;
            least = now;
            quietest = i;
        }
        return quietest;
    }
}

public sealed class LoopAsleep
{
    double at;
    float quiet;

    public bool Asleep { get; private set; }

    public int At => (int)at;

    public bool Step(float loud, float pitch, float dt, int rate, int length, int heardAt)
    {
        if (!Asleep)
        {
            at = heardAt;
            quiet = loud < WhichPlays.Silent ? quiet + dt : 0f;
            Asleep = quiet > WhichPlays.Sleeps;
            return Asleep;
        }
        if (length > 0) at = (at + pitch * (double)dt * rate) % length;
        if (loud <= WhichPlays.Wakes) return false;
        Asleep = false;
        quiet = 0f;
        return true;
    }
}
