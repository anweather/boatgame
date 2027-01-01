// The walls of a great fall's gorge as they turn into the hillsides, and the way out between them (688), the rest of GreatFall: where each wall turns and how far, the slope laid before it, the trodden ledge under it, and the broken ledges by which one comes up onto the heath on the far side. Plain sums, the same on every machine.
using System.Collections.Generic;
using UnityEngine;

public sealed partial class GreatFall
{
    List<Vector2> Along(float to)
    {
        var line = new List<Vector2>();
        for (float gone = 38f; gone < Mathf.Min(to, course.Length - fall.lip * RiverCourse.Every - OpenLeast); gone += 6f)
        {
            var s = course.At(fall.lip * RiverCourse.Every + gone);
            if (Vector2.Dot(s.way, fall.way) < StillAhead) break;
            var at = In(s.at + new Vector2(-s.way.y, s.way.x) * (WallsOff + 0.4f * RiverNoise.Along(seed + 13, gone / 9f)));
            if (Lowest(at) < fall.foot + WallLeast) break;
            sheerLeft = gone - GreatFallRim.Ends;
            line.Add(at);
        }
        if (line.Count < 2) return Short(1f);
        cornerLeft = line[line.Count - 1];
        Vector2 on = (cornerLeft - line[line.Count - 2]).normalized, away = new(on.y, -on.x);
        foreach (var turn in Turns) line.Add(cornerLeft + on * turn.x + away * turn.y);
        sheerLeft -= OpensLeft;
        return line;
    }

    List<Vector2> Short(float side)
    {
        var line = new List<Vector2>();
        Vector2 last = GreatFallRim.EndOf(side, out var on), away = new Vector2(on.y, -on.x) * side, before = last;
        if (side < 0f) sheerRight = last.y - OpensBefore;
        else (sheerLeft, cornerLeft, shortLeft) = (last.y - OpensShort, last, true);
        float gone = last.y, least = float.MaxValue;
        int stops = 0;
        foreach (var turn in ShortTurns)
        {
            var at = last + on * turn.x + away * turn.y;
            line.Add(at);
            float high = natural(Out(at)), climbs = (high - fall.foot - 1.15f) / (gone += (at - before).magnitude);
            before = at;
            if (line.Count < TurnsLeast) continue;
            if (climbs < least) (least, stops) = (climbs, line.Count);
            if (Flank(Out(at + (on - away * 0.2f).normalized * 3f), out float laid) && laid > high - 1.2f) return line;
        }
        return line.GetRange(0, stops);
    }

    float Lowest(Vector2 local)
    {
        float least = float.MaxValue;
        for (float off = 0f; off <= 24f; off += 6f) least = Mathf.Min(least, natural(Out(local + new Vector2(off, 8f))));
        return least;
    }

    float Flanked(Vector2 local) => local.x < 0f || shortLeft ? RiverNoise.Ease(FlankFrom, FlankWhole, local.y) : 0f;

    bool Flank(Vector2 p, out float laid)
    {
        laid = 0f;
        if (!Beside(p, out var by)) return false;
        laid = Walls(by, by.along - fall.lip * RiverCourse.Every, p);
        return true;
    }

    void Climb()
    {
        joins = Middle;
        while (joins < rim.Long && rim.Point(joins).y < 25f) joins += 1f;
        climbsFrom = Middle;
        while (climbsFrom > GreatFallRim.Ends + 1f && rim.Point(climbsFrom).y < ClimbsFrom) climbsFrom -= GreatFallRim.Every;
        float starts = Base(climbsFrom) + Ledge;
        climbs = float.MaxValue;
        for (float along = climbsFrom - ClimbsLeast; along >= GreatFallRim.Ends + 1f; along -= GreatFallRim.Every)
            if ((Top(along) - OutUnder - starts) / (climbsFrom - along) is var by && (by < climbs || by < ClimbsEasily)) (climbs, outAt) = (by, along);
        climbs = Mathf.Max(Scrambles, climbs);
    }

    public IReadOnlyList<PathFlight> Flights { get; private set; } = System.Array.Empty<PathFlight>();
    readonly List<StepsLaid> laid = new();
    public IReadOnlyList<StepsLaid> Laid => laid;

    void LaysSteps()
    {
        if (!stepped) return;
        var path = WornPath.Along(way, StepsHalf, 1f, PathGround.Rock, seed + 7043);
        Flights = PathFlights.Of(path, Trodden, p => rim.Near(In(p), out float along, out _) && along < climbsFrom + 4f);
        foreach (var flight in Flights) laid.Add(new StepsLaid(flight.path, Trodden, StepStuff.Slabs, 0.7f, 0.6f, PathFlights.Steep * 0.8f, PathFlights.LedIn));
    }

    float Trodden(Vector2 p) => rim.Near(In(p), out float along, out float beyond) && rim.Inside(along) && beyond > Foot(along) - 0.3f ? Floor(along, beyond, p) : Carved(p);

    public float SunkAt(float along, float beyond)
    {
        if (laid.Count == 0 || along > climbsFrom + 6f) return 0f;
        var at = Out(rim.Point(along) + rim.Out(along) * beyond);
        float most = 0f;
        foreach (var steps in laid) most = Mathf.Max(most, steps.Under(at));
        return most;
    }

    public float LedgeAt(float along) => Stepped(along, LedgeRuns(along), 0f);

    public float LedgeRuns(float along)
    {
        var at = rim.Point(along);
        float hidden = RiverNoise.Ease(9f, 2f, at.y);
        return Base(along) + Mathf.Lerp(1.15f, Ledge + 0.25f * RiverNoise.Along(seed + 4, along / 4.3f), hidden) + Climbed(along);
    }

    public float Climbed(float along)
    {
        if (along >= climbsFrom) return 0f;
        float over = Top(outAt) - OutUnder - climbs * (along - outAt);
        return Mathf.Clamp(over - Base(along) - 1.15f, 0f, Top(along) - OutUnder - Base(along) - 1.15f) * RiverNoise.Ease(climbsFrom, climbsFrom - 3f, along);
    }

    public float LedgeEnds(float along) => Foot(along) + Nook(along) + LedgeWide + Brink(along);

    public float WayAt(float along) => Foot(along) + Nook(along) + LedgeWide * 0.52f;

    public float Floor(float along, float beyond) => Floor(along, beyond, Out(rim.Point(along) + rim.Out(along) * beyond));

    public float Floor(float along, float beyond, Vector2 at)
    {
        float ledge = Stepped(along, LedgeRuns(along), beyond), foot = Foot(along), past = beyond - LedgeEnds(along), wet = rim.Wet(along);
        float tread = ledge - 0.03f * Mathf.Clamp(beyond - foot - Nook(along), 0f, LedgeWide);
        if (past <= 0f) return tread;
        float bank = Mathf.Lerp(tread, LedgeRuns(along), RiverNoise.Ease(0f, 1.2f, past)) - Falls(along) * past;
        float falls = Mathf.Max(bank, Base(along) + Mathf.Lerp(0.35f, -1.6f, wet)), flanked = Flanked(rim.Point(along)) * RiverNoise.Ease(0f, 3f, past);
        return flanked > 0f && Flank(at, out float laid) ? Mathf.Lerp(falls, Mathf.Max(laid, Mathf.Lerp(laid, bank, RiverNoise.Ease(0.2f, 1f, Climbed(along)) * RiverNoise.Ease(BankTo, BankWhole, past))), flanked) : falls;
    }

    public float? Steadily(float along) => along < steadyFrom ? steadyFrom : null;

    public float Risen(float along) => along < Middle ? Mathf.Max(LedgeRuns(along) - Base(Middle) - Ledge, 0f) : 0f;

    float Stepped(float along, float high, float beyond)
    {
        float share = RiverNoise.Ease(0.9f, 1.8f, Risen(along));
        if (share <= 0f || stepped) return high;
        float skewed = high + climbs * beyond * 0.75f * RiverNoise.Along(seed + 71, high / 2.1f) + 0.3f * (RiverNoise.Hash(seed + 73, Mathf.FloorToInt(beyond / 1.3f + 0.25f * RiverNoise.Along(seed + 77, high / 1.1f)), Mathf.FloorToInt(high / 1.7f)) - 0.5f);
        float from = Base(Middle) - 3f;
        int step = 0;
        while (from + Rise(step) < skewed) from += Rise(step++);
        float tall = Rise(step), on = (skewed - from) / tall, level = RiverNoise.Hash(seed + 76, step, 3);
        if (RiverNoise.Hash(seed + 75, step, 2) < Turfed) return high;
        return high + share * (tall * (RiverNoise.Ease(Mathf.Lerp(0.82f, 0.92f, level), 1f, on) * 0.9f + 0.1f * on - on));
    }

    float Rise(int step) => Mathf.Lerp(0.32f, 0.92f, RiverNoise.Hash(seed + 74, step, 1));
}
