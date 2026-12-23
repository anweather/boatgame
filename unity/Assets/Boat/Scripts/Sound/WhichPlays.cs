using System;

// How many sounds play at once and which gives way (#1436, -ears), as plain sums: a sound that cannot be heard where the ears are never starts; when every voice is busy what matters least gives its place up (what one is doing gives last, then what warns, then the crowd, its work, the beasts and birds, an echo first), and among what matters alike the quietest at the ears now, never to a sound quieter than itself; one near its end counts for less than one just begun. A loop nobody can hear is put to sleep, and comes back where it would have been.
public struct Playing
{
    public float loud, gone, lasts;
    public int matters;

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

    public const int Usual = 5, Echoes = 1, Does = 10, Warns = 8, Crowds = 4, Works = 3, Fills = 2;

    static readonly (int matters, string[] groups)[] kinds =
    {
        (Does, new[] { "Steps", "Hands", "Oars", "Body", "Water", "Under", "Anchor", "Landing", "Logs", "Door", "Peg", "Pole", "Chart", "Game" }),
        (Warns, new[] { "Thunder", "Hurry", "Charm", "Legend", "Bell", "Switch", "Ice", "Hulls" }),
        (Crowds, new[] { "Living: talk", "Creak", "Hull" }),
        (Works, new[] { "Living: work", "Sea" }),
        (Fills, new[] { "Living: beasts", "Birds" }),
    };

    public static int Matters(string group, int asked = Usual)
    {
        if (asked != Usual) return asked;
        foreach (var (matters, groups) in kinds) if (Array.IndexOf(groups, group) >= 0) return matters;
        return Usual;
    }

    public static int GivesWay(Playing[] playing, int count, float asks, int matters = Usual)
    {
        int gives = -1;
        for (int i = 0; i < count; i++)
        {
            var p = playing[i];
            if (p.matters > matters || p.matters == matters && p.Now >= asks / Beats) continue;
            if (gives < 0 || p.matters < playing[gives].matters || p.matters == playing[gives].matters && p.Now < playing[gives].Now) gives = i;
        }
        return gives;
    }
}

public sealed class LoopAsleep
{
    double at;
    float quiet;

    public bool Asleep { get; private set; }

    public int At => (int)at;

    public float For { get; private set; }

    public bool Step(float loud, float pitch, float dt, int rate, int length, int heardAt)
    {
        if (!Asleep)
        {
            at = heardAt;
            quiet = loud < WhichPlays.Silent ? quiet + dt : 0f;
            Asleep = quiet > WhichPlays.Sleeps;
            For = 0f;
            return Asleep;
        }
        For += dt;
        if (length > 0) at = (at + pitch * (double)dt * rate) % length;
        if (loud <= WhichPlays.Wakes) return false;
        Asleep = false;
        quiet = 0f;
        return true;
    }
}
