using UnityEngine;

// Passing time while resting (L16; GLOSSARY: passing time; the user: "sleep on a bed in a hut and pass time"): while every player in the game is resting (sitting or lying, ashore or aboard a boat made fast), the world's time (the day, the weather, the village's work, the living things: GameClock.World) runs faster, easing up over a few seconds to Sitting (4) times, or to the fastest pace (a setting, 30 by default) when every player lies on a bed; the boats' physics and the waves keep the common pace. The moment one player is not resting it is at the common pace again, and at once for a reason: a storm's first signs coming (looked for every LooksEvery of the world's time; an ordinary one over home, StormsAtHome, once: whoever sits down again after it sits through it), a hail from another player, dawn or dusk (the world stops on the very moment), a boat coming adrift, a game's round in play (G2). A reason holds it until someone gets up and every player rests again. Every part of the world is worked out from the world's time, so nothing is skipped: a night slept through ends on the same moment of dawn as a night watched, with the same world; while the first day waits (FirstDayWaits) the next light is the one that is seen, after the wait and not before it. The host decides for everyone (its players' rests, its own world's reasons, its own fastest pace) and every machine follows the host's world time. Pure arithmetic, built and tested in the core (PassingTimeTests).
public sealed class PassingTime
{
    public enum Why { None, Standing, Underway, Sign, Hail, Light, Adrift, Playing, Danger, Comes }

    public const float Sitting = Hurry.Top, FastestByDefault = 30f, FastestMost = 60f, Rises = 3f, LooksEvery = 10f, LooksStep = 60f, LooksFurthest = 1800f;
    public const float Dawn = Hurry.Dawn, Dusk = Hurry.Dusk;

    public float Pace { get; private set; } = 1f;
    public Why Stopped { get; private set; }
    public bool Held { get; private set; }
    public bool Passing => Pace > 1f;
    public double Moved { get; private set; }

    public static float Fastest(float asked) => float.IsNaN(asked) ? FastestByDefault : Mathf.Clamp(asked, Sitting, FastestMost);

    public static float Aim(int players, int resting, int inBed, int underway, float fastest, float sitting = Sitting)
    {
        if (players <= 0 || resting < players || underway > 0) return 1f;
        return inBed >= players ? Fastest(fastest) : sitting;
    }

    public double Step(int players, int resting, int inBed, int underway, Why reason, float realSeconds, float fastest, double world, double mark, float sitting = Sitting)
    {
        float aim = Aim(players, resting, inBed, underway, fastest, sitting);
        realSeconds = Mathf.Max(0f, realSeconds);
        if (aim <= 1f)
        {
            if (Pace > 1f) Stopped = underway > 0 && resting >= players ? Why.Underway : Why.Standing;
            Held = false;
            Pace = 1f;
        }
        else if (Held || reason != Why.None)
        {
            if (!Held) Stopped = reason;
            Held = true;
            Pace = 1f;
        }
        else Pace = Mathf.Min(aim, Pace + (aim - 1f) * realSeconds / Rises);
        double to = world + Pace * (double)realSeconds;
        if (Pace > 1f && to >= mark)
        {
            to = mark;
            if (inBed >= players) KeepSoon.Ask("a night slept");
            Stopped = Why.Light;
            Held = true;
            Pace = 1f;
        }
        Moved = to - world;
        return to;
    }

    public static double NextLight(double world, PaceSettings pace, float hourShift)
    {
        double start = (pace.startHour + hourShift) / 24.0, half = System.Math.Floor((pace.Days(world, hourShift) - Dawn / 24.0) * 2.0) + 1.0;
        double Light(double halves) => (pace.Sun.ClockDays(Dawn / 24.0 + halves * 0.5) - start) * pace.DaySeconds;
        double next = Light(half);
        return next > world ? next : Light(half + 1.0);
    }

    public static double NextLight(double world, PaceSettings pace, float hourShift, bool dayWaits)
    {
        double light = NextLight(world, pace, hourShift);
        if (!dayWaits || !FirstDayWaits.Holds(world, hourShift, false) || pace.startHour + light / pace.DaySeconds * 24.0 <= FirstDayWaits.EasesFrom) return light;
        float laid = FirstDayWaits.Laid(FirstDayWaits.Waits(FirstDayWaits.MostSeconds, pace.startHour, pace.DaySeconds));
        return NextLight(System.Math.Max(world, FirstDayWaits.MostSeconds), pace, laid);
    }

    public static bool LooksNow(double before, double after) => System.Math.Floor(after / LooksEvery) > System.Math.Floor(before / LooksEvery);

    public static bool StormSigns(int seed, Vector2 at, double world, PaceSettings pace, float hourShift)
    {
        foreach (var kind in WeatherKinds.All)
        {
            if (!(kind is Storms.Overhead)) continue;
            float lead = Mathf.Min(kind.Lead(pace), LooksFurthest);
            if (lead <= 0f) continue;
            if (!double.IsNaN(WeatherKinds.Next(kind, seed, at, world, 0f, pace, lead, LooksStep, hourShift))) return !AtHome(seed, world, pace, out var front) || Told(front.key);
        }
        return false;
    }

    static int toldOf;

    public static void ForgetTold() => toldOf = 0;

    static bool Told(int key)
    {
        if (toldOf == key) return false;
        toldOf = key;
        return true;
    }

    static bool AtHome(int seed, double world, PaceSettings pace, out StormsAtHome.Front front) =>
        StormsAtHome.Nearest(seed, pace, Storms.Clock(pace.Weather(world), pace), LooksFurthest, 0.0, out front);
}
