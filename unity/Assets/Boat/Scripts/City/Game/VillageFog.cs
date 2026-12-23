using System.Collections.Generic;
using UnityEngine;

// A village in fog (-village-weather): by day, while the fog lies thick, somebody stands at the landing's end with a lamp for whoever is out there, takes turns at it with another, and strikes the bell now and then; whoever draws the village lights its lamps and burns something oily on the fire. Laid into the day before it is lived.
public sealed class VillageWatch
{
    public int[] who;
    public Vector2 at, heading = Vector2.up;
    public Vector3? bell;
}

public sealed class VillageFog : VillageLaying
{
    public const float Turn = 170f, EveryStroke = 34f, Strikes = 3.2f, ByDayFrom = 6.2f, ByDayTo = 19.5f, Least = 45f, Slow = 1f;

    public readonly List<(float from, float to, int who)> watches = new();
    public readonly List<float> strokes = new();

    VillageFog(LiveVillage village) : base(village) { }

    public static VillageFog Lay(LiveVillage village, VillageSky sky, System.Func<float, float, bool> busy)
    {
        var fog = new VillageFog(village);
        if (village.FogWatch is not { } watch) return fog;
        int turn = 0;
        foreach (var s in sky.fog)
        {
            float from = Mathf.Max(s.from, village.SecondsAt(ByDayFrom)), to = Mathf.Min(s.to, village.SecondsAt(ByDayTo));
            while (to - from > Least)
            {
                float until = to - from < Turn * 1.5f ? to : from + Turn;
                if (!busy(from, until)) fog.Watches(watch, watch.who[turn++ % watch.who.Length], from, until);
                from = until;
            }
        }
        village.life.Again();
        return fog;
    }

    void Watches(VillageWatch watch, int who, float from, float to)
    {
        var p = village.life.people[who];
        var now = p.StayAt(from);
        if (now is { rides: true }) return;
        var day = new List<LiveStay>(p.stays);
        p.stays.Clear();
        foreach (var x in day)
        {
            if (x.from >= from) break;
            p.stays.Add(x.to <= from ? x : Cut(x, from));
        }
        var r = new Running { who = p, door = village.DoorOf(who), t = from, indoors = now == null };
        r.at = now == null ? r.door : now.Walks ? Flat(p.stays[^1].path[^1]) : Flat(now.post.Approach);
        Go(r, watch.at, Slow, "walking");
        float comes = r.t;
        if (comes > to - 10f)
        {
            Resume(r, day);
            return;
        }
        var holds = Stands(watch.at, watch.heading, "fog watch", null, 0.6f, "holding a lamp", "shading the eyes", "a hand to the ear");
        var bells = watch.bell is { } bell ? Stands(watch.at, (Flat(bell) - watch.at).normalized, "fog bell", null, 1f, "striking the gong") : null;
        while (r.t < to)
        {
            Wait(r, holds, bells == null ? to : Mathf.Min(to, r.t + EveryStroke));
            if (bells == null || r.t > to - Strikes - 1f) continue;
            strokes.Add(r.t + 1.2f);
            strokes.Add(r.t + 2.8f);
            Wait(r, bells, r.t + Strikes);
        }
        watches.Add((comes, r.t, who));
        Resume(r, day);
    }
}
