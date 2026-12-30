using System;
using UnityEngine;

// Where one of a kept town's people who stands or sits is at one moment (#595), worked out from what the town's file has of them, the clock and when the rain began and ended, and from nothing seen before: not yet come, on the way from their door (TownVisit), in their place, running for their roof (RainRun) each at their own moment (RainRuns.Leaves), waiting under it, on the way back, on the way home, gone in. Whoever would come while it rains waits at home till it is over, and whoever has run indoors comes out again then; whoever should be going home while they wait slips in under those eaves. So a friend who joins in the middle of a shower sees everybody where the others see them.
public enum TownStage { Away, There, Comes, Goes, Runs, Waits, Returns, Rises }

public readonly struct RainOver
{
    public readonly double from, until;

    public RainOver(double from, double until) => (this.from, this.until) = (from, until);

    public static readonly RainOver None = new(double.NaN, double.NaN);

    public bool Any => !double.IsNaN(from);

    public bool At(double world) => Any && world >= from && world < until;
}

public struct TownMoment
{
    public const float Strolls = 1.15f, Slower = 0.85f, Smaller = 1.35f, Hastes = 2.7f, HastesOld = 1.5f, Fades = 1.2f, Lingers = 7f, SlipsInAfter = 40f;
    const int Salt = 5953;

    public TownStage stage;
    public float shown, pace, gone, turn;
    public Vector3 at;

    static float Ambles(PlacePerson p) => p.Young ? Smaller : p.old ? Slower : Strolls;

    static float U(PlacePerson p, int k) => Seeded.Unit(p.number, k, Salt);

    static TownMoment On(PlacePerson p, Vector3[] way, float metres, bool back, float pace, TownStage stage)
    {
        float all = FootWays.Metres(way), m = Mathf.Clamp(back ? all - metres : metres, 0f, all), left = m;
        int i = 1;
        for (; i < way.Length - 1 && (way[i] - way[i - 1]).magnitude is var part && left > part; i++) left -= part;
        Vector3 a = way[i - 1], b = way[i], ahead = back ? a - b : b - a;
        return new TownMoment { stage = stage, shown = 1f, pace = pace, gone = metres, at = Vector3.Lerp(a, b, left / Mathf.Max(1e-4f, (b - a).magnitude)), turn = ahead.x * ahead.x + ahead.z * ahead.z > 1e-6f ? Mathf.Atan2(ahead.x, ahead.z) * Mathf.Rad2Deg : p.turn };
    }

    static TownMoment Still(PlacePerson p, TownStage stage, float shown = 1f) => new() { stage = stage, shown = shown, at = p.at, turn = p.turn };

    public static TownMoment Of(TownPerson one, double world, float now, Func<float, float> seconds, RainOver rain)
    {
        var p = one.who;
        double comes = double.NegativeInfinity, goes = double.PositiveInfinity;
        float way = 0f, pace = Ambles(p);
        if (one.visit is { } v)
        {
            way = v.way == null ? 0f : FootWays.Metres(v.way) / pace;
            if (!float.IsNaN(v.comes)) comes = world + seconds(v.comes) - now;
            goes = world + seconds(v.goes) - now;
            if (rain.Any && comes - way < rain.until && comes > rain.from) comes = double.IsPositiveInfinity(rain.until) ? double.PositiveInfinity : rain.until + way + Lingers * (1f + 6f * U(p, 1));
            if (world < comes - way) return default;
            if (world < comes) return v.way == null ? Still(p, TownStage.There) : Faded(On(p, v.way, (float)(world - comes + way) * pace, false, pace, TownStage.Comes), (float)(world - comes + way));
        }
        double leaves = rain.Any ? rain.from + RainRuns.Leaves(p.number) : double.PositiveInfinity;
        if (one.rain is { } run && leaves >= comes && leaves < goes && world >= leaves)
        {
            float hastes = run.open ? 0.8f : p.old ? HastesOld : Hastes * Mathf.Lerp(0.88f, 1.12f, U(p, 2)), metres = FootWays.Metres(run.path);
            double there = leaves + metres / hastes, back = Math.Max(there, rain.until + Lingers * (0.2 + U(p, 3))), slips = goes + SlipsInAfter * U(p, 4);
            if (world < there) return On(p, run.path, (float)(world - leaves) * hastes, false, hastes, run.open ? TownStage.Rises : TownStage.Runs);
            if (run.indoors && (world < back || goes < back)) return Slips(run, (float)(world - there));
            if (goes < back && !run.open)
            {
                double slip = Math.Min(back, Math.Max(slips, there));
                return world < slip ? Waits(run) : Slips(run, (float)(world - slip));
            }
            if (world < back) return Waits(run);
            double home = back + metres / pace;
            if (world < home) return On(p, run.path, (float)(world - back) * pace, true, pace, run.open ? TownStage.Rises : TownStage.Returns) is var m && run.indoors ? Faded(m, (float)(world - back)) : m;
            goes = Math.Max(goes, home);
        }
        if (world < goes) return Still(p, TownStage.There);
        float since = (float)(world - goes);
        if (one.visit?.way == null) return since < Fades ? Still(p, TownStage.There, 1f - since / Fades) : default;
        return since < way ? Faded(On(p, one.visit.way, since * pace, true, pace, TownStage.Goes), way - since) : default;
    }

    static TownMoment Faded(TownMoment m, float seconds)
    {
        m.shown = Mathf.Clamp01(seconds / Fades);
        return m;
    }

    static TownMoment Waits(RainRun run) => new() { stage = run.open ? TownStage.Rises : TownStage.Waits, shown = 1f, at = run.path[^1], turn = run.faces };

    static TownMoment Slips(RainRun run, float since)
    {
        if (since >= Fades) return default;
        var m = Waits(run);
        m.shown = 1f - since / Fades;
        return m;
    }
}
