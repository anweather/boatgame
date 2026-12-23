using System;
using System.Collections.Generic;
using UnityEngine;

// The last voyage as a plan by the clock (docs/design/studies/ship-to-the-door.md), a rule nobody asks yet: everybody and what was saved carried aboard so that she sails at dusk; the first night lived at its true length; the open sea hurried; sail eased over the middle, never hove to, so that she lies in the lane west of the arch before a dawn; that dawn lived under the slow sun, the sun coming up inside the stone; the forenoon hurried; and in under the arch with an evening, lived again, to the lamp. The way she makes is the wind's of that world and day, rowed when it is foul. What the plan says it says plainly: how long each part is for the players, how many nights, whether she is in with the evening of that same dawn or the next, and what weather she meets. The numbers that are taste are settings.
public enum VoyagePart { Loading, FirstNight, OpenSea, LastDawn, Forenoon, EveningIn, Landing }

public struct VoyageLeg
{
    public VoyagePart part;
    public double from, to;
    public float times, metres;

    public readonly double Minutes => (to - from) / times / 60.0;
}

public struct VoyageWeather
{
    public Vector2 toward;
    public float level, storm;
}

public sealed class LastVoyageSettings
{
    public float duskHour = 17.8f, nightEnds = 5.4f, firstNightLived = 1f, openSeaTimes = 8f, dawnFrom = 5.2f, dawnTo = 6.8f, eveningFrom = 17f, lampBy = 19.4f, slowSun = SlowSun.Asked, laneOff = EveningDoorPlace.FairwayFrom, leavesOff = 600f, stormAt = 1f / 3f;
    public float householdMinutes = 3f, thingMinutes = 2f, boatloadMinutes = 6f;
    public int households = 8, things = 8, boatloads = 4, waitsMost = 2;

    public static readonly LastVoyageSettings Default = new();

    public double Loading(int players) => households * householdMinutes / Math.Sqrt(players) + things * thingMinutes / (double)players;

    public double Landing(int players) => boatloads * boatloadMinutes / Math.Sqrt(players);
}

public sealed class LastVoyage
{
    const double Tick = 60.0, EarlyBy = 60.0;

    public readonly List<VoyageLeg> legs = new();
    public readonly List<(double at, float size)> storms = new();
    public double begins, sails, dawn, lamp, slowFrom, slowTo;
    public int nights, waited;
    public float eased = 1f;
    public bool sameEvening;

    readonly PaceSettings pace;

    LastVoyage(PaceSettings pace) => this.pace = pace;

    public double Minutes
    {
        get
        {
            double sum = 0.0;
            foreach (var l in legs) sum += l.Minutes;
            return sum;
        }
    }

    public double MinutesOf(VoyagePart part)
    {
        double sum = 0.0;
        foreach (var l in legs)
            if (l.part == part) sum += l.Minutes;
        return sum;
    }

    double Next(double after, float hour, float hoursEast)
    {
        double day = pace.DaySeconds, local = pace.Days(after, 0f) * 24.0 + hoursEast;
        double wait = (hour - local) % 24.0;
        if (wait < 0.0) wait += 24.0;
        return after + wait / 24.0 * day;
    }

    public static readonly Vector2 Leaves = World.HomeCentre;

    static Vector2 At(float metres) => new(Leaves.x + metres, Leaves.y);

    public static LastVoyage Of(double ready, int players, PaceSettings pace, Func<float, float, float> shipsMetresASecond, Func<Vector2, double, VoyageWeather> weather, LastVoyageSettings s = null)
    {
        s ??= LastVoyageSettings.Default;
        var v = new LastVoyage(pace);
        double loading = s.Loading(players) * 60.0;
        v.sails = v.Next(ready + loading, s.duskHour, 0f);
        while (v.waited < s.waitsMost && Overhead(v.sails, 0f, s, weather))
        {
            v.waited++;
            v.sails += pace.DaySeconds;
        }
        v.begins = v.sails - loading;
        v.legs.Add(new VoyageLeg { part = VoyagePart.Loading, from = v.begins, to = v.sails, times = 1f });

        float lane = EveningDoorPlace.Away - s.laneOff, east = Warmth.HoursEast(At(lane).x);
        double inTheLane = v.Sail(v.sails, s.leavesOff, lane, 1f, shipsMetresASecond, weather, null);
        double nightEnds = v.Next(v.sails, s.nightEnds, 0f), livedTo = v.sails + (nightEnds - v.sails) * Mathf.Clamp01(s.firstNightLived);
        v.dawn = v.Next(inTheLane, s.dawnFrom, east);
        for (float least = 0.3f, at = 1f; at - least > 0.004f;)
        {
            float mid = (least + at) * 0.5f;
            if (v.Sail(v.sails, s.leavesOff, lane, mid, shipsMetresASecond, weather, null) <= v.dawn - EarlyBy) v.eased = at = mid;
            else least = mid;
        }
        v.Sail(v.sails, s.leavesOff, lane, v.eased, shipsMetresASecond, weather, v.storms);
        v.nights = (int)Math.Round((v.dawn - v.sails) / pace.DaySeconds);
        float first = Mathf.Min(lane - s.leavesOff, (float)((livedTo - v.sails) / (v.dawn - v.sails)) * (lane - s.leavesOff));
        v.legs.Add(new VoyageLeg { part = VoyagePart.FirstNight, from = v.sails, to = livedTo, times = 1f, metres = first });
        v.legs.Add(new VoyageLeg { part = VoyagePart.OpenSea, from = livedTo, to = v.dawn, times = s.openSeaTimes, metres = lane - s.leavesOff - first });

        var slow = new SlowSun(s.slowSun);
        double hour = pace.DaySeconds / 24.0;
        double Clock(float from, float to) => slow.ClockHoursBetween(from, to) * hour;
        double midnight = v.dawn - s.dawnFrom * hour;
        v.dawn = midnight + slow.ClockHour(s.dawnFrom) * hour;
        v.slowFrom = midnight;
        double inside = v.Sail(v.dawn, lane, EveningDoorPlace.Away - EveningDoorPlace.LandReach, 1f, shipsMetresASecond, weather, v.storms), evening = v.dawn + Clock(s.dawnFrom, s.eveningFrom), last = v.dawn + Clock(s.dawnFrom, s.lampBy);
        v.sameEvening = inside <= last;
        while (inside > last)
        {
            evening += pace.DaySeconds;
            last += pace.DaySeconds;
        }
        v.lamp = Math.Max(inside, evening + Clock(s.eveningFrom, 18f));
        v.slowTo = Math.Ceiling((v.lamp - midnight) / pace.DaySeconds) * pace.DaySeconds + midnight;
        double dawnOver = v.dawn + Clock(s.dawnFrom, s.dawnTo);
        v.legs.Add(new VoyageLeg { part = VoyagePart.LastDawn, from = v.dawn, to = dawnOver, times = 1f });
        v.legs.Add(new VoyageLeg { part = VoyagePart.Forenoon, from = dawnOver, to = evening, times = s.openSeaTimes });
        v.legs.Add(new VoyageLeg { part = VoyagePart.EveningIn, from = evening, to = v.lamp, times = 1f });
        v.legs.Add(new VoyageLeg { part = VoyagePart.Landing, from = v.lamp, to = v.lamp + s.Landing(players) * 60.0, times = 1f });
        return v;
    }

    static bool Overhead(double at, float metres, LastVoyageSettings s, Func<Vector2, double, VoyageWeather> weather)
    {
        for (double t = 0.0; t <= 480.0; t += 120.0)
            if (weather(At(metres + s.leavesOff), at + t).storm >= s.stormAt) return true;
        return false;
    }

    double Sail(double from, float at, float to, float share, Func<float, float, float> shipsMetresASecond, Func<Vector2, double, VoyageWeather> weather, List<(double, float)> met)
    {
        double t = from;
        float was = 0f;
        for (int guard = 0; at < to && guard < 100000; guard++)
        {
            var w = weather(At(at), t);
            if (met != null && w.storm > 0f && was <= 0f) met.Add((t, w.storm));
            else if (met != null && w.storm > was) met[met.Count - 1] = (met[met.Count - 1].Item1, w.storm);
            was = w.storm;
            float speed = Mathf.Max(0.3f, shipsMetresASecond(Mathf.Min(w.level, 3f), Vector2.Angle(Vector2.right, -w.toward)) * share);
            float step = Mathf.Min(speed * (float)Tick, to - at);
            at += step;
            t += step / speed;
        }
        return t;
    }

    public string Said() => $"{waited} dusks waited, {nights} nights, sail eased to {eased:0.00}, {(sameEvening ? "in with that evening" : "in the evening after")}; {MinutesOf(VoyagePart.Loading):0} min loading, {MinutesOf(VoyagePart.FirstNight):0} the first night, {MinutesOf(VoyagePart.OpenSea):0} the open sea, {MinutesOf(VoyagePart.LastDawn) + MinutesOf(VoyagePart.Forenoon) + MinutesOf(VoyagePart.EveningIn):0} the last dawn to the lamp, {MinutesOf(VoyagePart.Landing):0} landing: {Minutes:0} lamp to lamp";
}
