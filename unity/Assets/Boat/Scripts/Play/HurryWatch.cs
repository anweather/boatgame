using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// What hurrying a passage watches, as plain sums (out of Hurrying, R47): how often it looks for weather's signs, land and a wind's change, whether a weather's first sign or a storm comes within its lead, the highest land under a place among the islands near, a mast broken, a sheet parted or a lashing snapped since the last look, the wind's direction it comes from, the told line's sound, and the HURRY and PASSING lines for the log; Hurrying reads the boat, the sky and the crew and asks these.
public static class HurryWatch
{
    public const float LooksEvery = 10f, LooksStep = 60f, LooksFurthest = 1800f;
    public const float LandEvery = 1f, WindEvery = 60f, UnderWay = 0.3f;
    public static readonly string[] ToldSounds = { "Hurry: sign", "Hurry: light", "Hurry: wind" };

    public static readonly List<IslandPlan> Near = new();

    public static float Highest(Vector2 at)
    {
        float most = -1000f;
        foreach (var plan in Near)
            if (plan.Covers(at)) most = Mathf.Max(most, plan.HeightOrShips(at));
        return most;
    }

    public static Hurry.Why Signs(int seed, Vector2 at, double world, PaceSettings pace, float hourShift)
    {
        var signs = Hurry.Why.None;
        foreach (var kind in WeatherKinds.All)
        {
            float lead = Mathf.Min(kind.Lead(pace), LooksFurthest);
            if (lead <= 0f) continue;
            if (double.IsNaN(WeatherKinds.Next(kind, seed, at, world, 0f, pace, lead, LooksStep, hourShift))) continue;
            if (kind == Storms.Weather) return Hurry.Why.Storm;
            signs = Hurry.Why.Sign;
        }
        return signs;
    }

    public sealed class Breaks
    {
        object on;
        int brokenWas = -1, beamsWas = -1;

        public bool Broke(object root, int broken, int beams)
        {
            bool broke = on == root && (broken > brokenWas || beams < beamsWas);
            on = root;
            brokenWas = broken;
            beamsWas = beams;
            return broke;
        }
    }

    public static bool AllSeated(int players, int aboard, int seated) => players > 0 && aboard >= players && seated >= players;

    public static float Times(float times) => Mathf.Round(times * 20f) / 20f;

    public static bool AtTop(bool atTop, bool hurrying, float times, float most) => !atTop && hurrying && times >= most - 0.01f;

    public static bool OffTop(float times, float most) => times < most - 0.5f;

    public static float FlatSpeed(Vector3 velocity) => new Vector2(velocity.x, velocity.z).magnitude;

    public static Vector2 Heading(Vector3 velocity, Vector3 forward, out float speed)
    {
        var heading = new Vector2(velocity.x, velocity.z);
        speed = heading.magnitude;
        if (speed < 0.3f) heading = new Vector2(forward.x, forward.z);
        return heading;
    }

    public static float WindFrom(Vector2 toward) => Mathf.Repeat(Mathf.Atan2(-toward.x, -toward.y) * Mathf.Rad2Deg, 360f);

    public static string ToldSound(Hurry.Why told) => told == Hurry.Why.Sign ? ToldSounds[0] : told == Hurry.Why.Light ? ToldSounds[1] : ToldSounds[2];

    public static string Said(string what, Vector3 at, double world, float hour) =>
        string.Format(CultureInfo.InvariantCulture, "{0} at ({1:0}, {2:0}), the world's clock {3:0.0} s, {4:00.00} h", what, at.x, at.z, world, hour);

    public static string Eased(float most, float carries) => "HURRY eased to " + most.ToString("0.0", CultureInfo.InvariantCulture) + " times: each frame carried over " + carries.ToString("0.00", CultureInfo.InvariantCulture) + " s of the world";

    public static string AtTheTop(float most) => "HURRY at the top, the whole game " + most.ToString("0.#", CultureInfo.InvariantCulture) + " times as fast";

    public static string ToldLine(Hurry.Why told, float windLevel, float windFrom, float multiplier) =>
        "HURRY told: " + told + (told == Hurry.Why.Wind ? string.Format(CultureInfo.InvariantCulture, " (level {0:0.0} from {1:0} degrees)", windLevel, windFrom) : "") + ", the whole game " + multiplier.ToString("0.#", CultureInfo.InvariantCulture) + " times as fast";

    public static string PassingBegins(int resting, int players, int inBed, float hour) =>
        string.Format(CultureInfo.InvariantCulture, "PASSING the world's time runs on, {0} of {1} resting, {2} in bed, at {3:0.00} h", resting, players, inBed, hour);

    public static string PassingStops(PassingTime.Why why, float hour, double world) =>
        string.Format(CultureInfo.InvariantCulture, "PASSING stopped: {0} at {1:0.00} h, the world's clock {2:0.0} s", why, hour, world);
}
