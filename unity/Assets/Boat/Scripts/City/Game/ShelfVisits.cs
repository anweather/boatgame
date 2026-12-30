using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

// Who of home's people stops at the crew's wall on their way through a day (-our-shelf, ShelfAtHome), laid into the day before it is lived: whoever passes near goes over to it, stands, looks, and for some seconds has a thing in the hand or a child a hat on the head (Handles), and goes on to where they were going, a little later. And the one errand there ever is (Goes): somebody of home, old Neth first, gets up, takes the crew's first thing from where it lies and hangs it up for them. From the seed, the day and the wall's book alone (ShelfBook.LookedAtFrom, errand), so every machine has the same people there; which thing a hand takes is said by the machine that keeps the world (ShelfRules).
public static class ShelfVisits
{
    public const string Picks = "the crew's thing, taken up", Hangs = "the crew's thing, hung up", At = "at the crew's wall", InHand = "at the crew's wall, one in the hand";
    public const float From = 6.3f, To = 18.7f, Passes = 13f, Share = 0.62f, Looks = 3.6f, Stays = 4.5f, StaysMore = 4f, Handles = 7f, HandlesMore = 4f, PickFor = 2.4f, HangFor = 4f, Apart = 6f, OffTheThing = 0.55f, StaysYet = 50f;
    public const int MostADay = 9;
    const int Salt = 6021;

    sealed class Kept
    {
        public ShelfAtHome.Place? place;
    }

    static readonly ConditionalWeakTable<HomeVillagePlan, Kept> places = new();

    public static ShelfAtHome.Place? PlaceOf(HomeVillagePlan plan) => places.GetValue(plan, p => new Kept { place = ShelfAtHome.Stands(p) }).place;

    static Vector2 Flat(Vector3 v) => new(v.x, v.z);

    static bool Child(int who) => HomeCast.All[who].mother >= 0;

    static LivePost Post(HomeVillagePlan plan, ShelfAtHome.Place at, Vector2 stands, int who, string place, params string[] acts) => new()
    {
        at = new Vector3(stands.x, HomeVillageAlive.Ground(plan, stands), stands.y), heading = -at.Front, posture = Posture.Stand, steady = acts.Length == 1 ? 1f : 0f, acts = acts, place = $"{place} {who}", speaks = false,
        gaze = at.World(new Vector3(Vector2.Dot(stands - Flat(at.foot), new Vector2(at.Front.y, -at.Front.x)), 1.15f, 0.1f)),
    };

    public static void Lay(HomeVillagePlan plan, Folk folk, List<LivePerson> people, int day, float hour, ShelfBook book)
    {
        if (book == null || PlaceOf(plan) is not { } at) return;
        if (book.errand.Any && book.errand.day == day) Goes(plan, folk.routes, people[book.errand.who], book.errand, at);
        if (book.LookedAtFrom(day) is { } from) Stop(plan, folk.routes, people, day, hour, at, from);
    }

    public static bool MayGo(LivePerson one, float t) => one.StayAt(t) is { Walks: false } s && !s.post.abed && !s.post.Rings && !Child(one.index) && s.to > t + StaysYet;

    static void Goes(HomeVillagePlan plan, TownRoutes routes, LivePerson one, ShelfErrand errand, ShelfAtHome.Place at)
    {
        float t = errand.leaves;
        int k = one.stays.FindIndex(s => s.from <= t && s.to > t);
        if (k < 0 || one.stays[k].Walks) return;
        var was = one.stays[k];
        var sat = HomeVillageAlive.Foot(was.post);
        var thing = errand.lies + (sat - errand.lies).normalized * OffTheThing;
        var there = HomeVillageAlive.Way(plan, routes.Walk(sat, thing, true), t, HomeVillageAlive.Ambles);
        var picks = new LiveStay { from = there.to, to = there.to + PickFor, post = new LivePost { at = new Vector3(thing.x, HomeVillageAlive.Ground(plan, thing), thing.y), heading = (errand.lies - thing).normalized, posture = Posture.Stand, steady = 1f, acts = new[] { "holding it out" }, place = Picks, speaks = false } };
        var before = ShelfAtHome.Before(at, 1);
        var on = HomeVillageAlive.Way(plan, routes.Walk(thing, before, true), picks.to, HomeVillageAlive.Ambles);
        var hangs = new LiveStay { from = on.to, to = on.to + HangFor, post = Post(plan, at, before, one.index, Hangs, "holding it out") };
        var looks = new LiveStay { from = hangs.to, to = hangs.to + Looks, post = Post(plan, at, before, one.index, At, "hands on the hips") };
        var stays = one.stays.GetRange(0, k);
        stays.Add(new LiveStay { from = was.from, to = t, post = was.post });
        stays.AddRange(new[] { there, picks, on, hangs, looks });
        TakenUp(plan, routes, stays, one.stays, k, before, looks.to);
        one.stays.Clear();
        one.stays.AddRange(stays);
    }

    static void TakenUp(HomeVillagePlan plan, TownRoutes routes, List<LiveStay> stays, List<LiveStay> day, int from, Vector2 stands, float t)
    {
        for (int k = from; k < day.Count; k++)
        {
            var s = day[k];
            if (s.Walks) continue;
            var back = HomeVillageAlive.Way(plan, routes.Walk(stands, HomeVillageAlive.Foot(s.post), true), t, HomeVillageAlive.Ambles);
            if (back.to > s.to - HomeVillageAlive.Worth) continue;
            stays.Add(back);
            stays.Add(new LiveStay { from = back.to, to = s.to, post = s.post });
            stays.AddRange(day.GetRange(k + 1, day.Count - k - 1));
            return;
        }
        var last = day[^1];
        stays.Add(HomeVillageAlive.Way(plan, routes.Walk(stands, last.Walks ? Flat(last.path[^1]) : Flat(last.post.Approach), true), t, HomeVillageAlive.Ambles));
    }

    static void Stop(HomeVillagePlan plan, TownRoutes routes, List<LivePerson> people, int day, float hour, ShelfAtHome.Place at, float from)
    {
        from = Mathf.Max(from, WalkedTime.Clock(From) * hour);
        float to = WalkedTime.Clock(To) * hour;
        var had = new List<(int spot, float from, float to)>();
        var may = new List<(float at, int who, int walk, int near)>();
        foreach (var one in people)
            for (int k = 0; k + 1 < one.stays.Count; k++)
            {
                var w = one.stays[k];
                if (!w.Walks || one.stays[k + 1].Walks || one.stays[k + 1].post.Rings || Seeded.Unit(plan.site.seed, day * 64 + one.index, k, Salt) > Share) continue;
                int near = Nearest(w, Flat(at.foot), out float off);
                float when = w.from + w.along[near] / Mathf.Max(w.Pace, 0.1f);
                if (off < Passes && when > from + 2f && when < to) may.Add((when, one.index, k, near));
            }
        may.Sort((a, b) => a.at != b.at ? a.at.CompareTo(b.at) : a.who.CompareTo(b.who));
        var stopped = new HashSet<int>();
        foreach (var (when, who, walk, near) in may)
        {
            if (had.Count >= MostADay) return;
            if (!stopped.Contains(who) && StopsAt(plan, routes, people[who], walk, near, when, day, at, had)) stopped.Add(who);
        }
    }

    static int Nearest(LiveStay w, Vector2 to, out float off)
    {
        int best = 0;
        off = float.MaxValue;
        for (int i = 0; i < w.path.Length; i++)
        {
            float d = (Flat(w.path[i]) - to).magnitude;
            if (d < off) (best, off) = (i, d);
        }
        return best;
    }

    static bool StopsAt(HomeVillagePlan plan, TownRoutes routes, LivePerson one, int walk, int near, float when, int day, ShelfAtHome.Place at, List<(int spot, float from, float to)> had)
    {
        var (w, then) = (one.stays[walk], one.stays[walk + 1]);
        float U(int k) => Seeded.Unit(plan.site.seed, day * 64 + one.index, k, Salt + 1);
        int spot = (int)(U(1) * ShelfAtHome.Spots.Length * 0.999f);
        bool handles = w.going == "walking" && (Child(one.index) || U(2) < 0.85f);
        float looks = Looks + Stays * 0.3f * U(3), holds = handles ? Handles + HandlesMore * U(4) : 0f, after = Stays * 0.5f + StaysMore * U(5);
        var before = ShelfAtHome.Before(at, spot);
        var from = Flat(w.path[near]);
        var over = HomeVillageAlive.Way(plan, new[] { from, before }, when, HomeVillageAlive.Ambles);
        float leaves = over.to + looks + holds + after;
        if (had.Exists(h => Mathf.Abs(h.spot - spot) <= 1 && h.from - Apart < leaves && h.to + Apart > over.to)) return false;
        var on = HomeVillageAlive.Way(plan, routes.Walk(before, Flat(w.path[^1]), true), leaves, Mathf.Max(w.Pace, HomeVillageAlive.Ambles));
        if (on.to > then.to - HomeVillageAlive.Worth) return false;
        on.going = w.going;
        over.going = w.going;
        var stays = one.stays.GetRange(0, walk);
        if (near > 0) stays.Add(HomeVillageAlive.CutAt(plan, w, when));
        stays.Add(over);
        stays.Add(new LiveStay { from = over.to, to = over.to + looks, post = Post(plan, at, before, one.index, At, "hands on the hips", "listening") });
        if (handles) stays.Add(new LiveStay { from = over.to + looks, to = over.to + looks + holds, post = Post(plan, at, before, one.index, InHand, Child(one.index) ? "hands on the hips" : "holding it out") });
        stays.Add(new LiveStay { from = over.to + looks + holds, to = leaves, post = Post(plan, at, before, one.index, At, "listening", "hands on the hips") });
        stays.Add(on);
        then.from = on.to;
        stays.AddRange(one.stays.GetRange(walk + 1, one.stays.Count - walk - 1));
        had.Add((spot, over.to, leaves));
        one.stays.Clear();
        one.stays.AddRange(stays);
        return true;
    }

    public static bool Is(LiveStay s, string place) => s is { Walks: false } && s.post.place != null && s.post.place.StartsWith(place, System.StringComparison.Ordinal);
}
