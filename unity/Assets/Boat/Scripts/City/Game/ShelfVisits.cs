using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

// Who of a village's people stops at the crew's wall on their way through a day (-our-shelf, ShelfAtHome), laid into the day before it is lived: whoever passes near goes over to it, stands, looks, steps in under the roof and for some seconds has a thing in the hand or a child a hat on the head (Handles), steps back and goes on to where they were going, a little later; two may stand there together, and a child stands before another part of it each day, so that the hat is reached wherever it hangs. And the errands of the day (Goes, ShelfErrand): somebody gets up, takes a thing of the crew's from where it lies, and hangs it up or lays it where home keeps it. From the seed, the day and the wall's book alone (ShelfBook.LookedAtFrom, errands), so every machine has the same people there; which thing a hand takes is said by the machine that keeps the world (ShelfRules).
public static class ShelfVisits
{
    public const string Picks = "the crew's thing, taken up", Hangs = "the crew's thing, hung up", Puts = "the crew's thing, laid down", At = "at the crew's wall", InHand = "at the crew's wall, one in the hand";
    public const float From = 6.3f, To = 18.7f, Passes = 13f, Share = 0.62f, Looks = 3.6f, Stays = 4.5f, StaysMore = 4f, Handles = 8.5f, HandlesMore = 4f, PickFor = 2.6f, HangFor = 4f, PutFor = 3f, Apart = 6f, OffTheThing = 0.55f, StaysYet = 50f, StepsIn = 0.7f, RoundTheWall = 3.4f;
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

    static LivePost Post(ShelfWays ways, ShelfAtHome.Place at, Vector2 stands, int who, string place, params string[] acts) => new()
    {
        at = ways.Stands(stands), heading = -at.Front, posture = Posture.Stand, steady = acts.Length == 1 ? 1f : 0f, acts = acts, place = $"{place} {who}", speaks = false,
        gaze = at.World(new Vector3(at.Own(new Vector3(stands.x, at.foot.y, stands.y)).x, 1.15f, 0.1f)),
    };

    static LivePost Bends(ShelfWays ways, Vector2 stands, Vector2 to, string place) => new()
    {
        at = ways.Stands(stands), heading = (to - stands).normalized, posture = Posture.Squat, steady = 1f, acts = new[] { "hands on the knees" }, place = place, speaks = false, gaze = ways.Stands(to),
    };

    public static void Lay(HomeVillagePlan plan, Folk folk, List<LivePerson> people, int day, float hour, ShelfBook book)
    {
        if (book == null || book.down || PlaceOf(plan) is not { } at) return;
        Lay(ShelfWays.OfHome(plan, folk.routes), at, plan.site.seed, people, day, hour, book);
    }

    public static void Lay(ShelfWays ways, ShelfAtHome.Place? wall, int seed, List<LivePerson> people, int day, float hour, ShelfBook book, float notBefore = 0f)
    {
        foreach (var errand in book.errands)
            if (errand.day == day && (wall != null || errand.job == ShelfJob.SavesIt)) Goes(ways, people[errand.who], errand, wall);
        if (wall is { } at && book.LookedAtFrom(day) is { } from) Stop(ways, seed, people, day, hour, at, Mathf.Max(from, notBefore));
    }

    public static bool MayGo(LivePerson one, float t) => one.StayAt(t) is { Walks: false } s && !s.post.abed && !s.post.Rings && !s.post.roofed && s.post.posture != Posture.Lying && !Child(one.index) && s.to > t + StaysYet;

    public static void Goes(ShelfWays ways, LivePerson one, ShelfErrand errand, ShelfAtHome.Place? wall)
    {
        float t = errand.leaves;
        int k = one.stays.FindIndex(s => s.from <= t && s.to > t);
        if (k < 0 || one.stays[k].Walks) return;
        var was = one.stays[k];
        var sat = HomeVillageAlive.Foot(was.post);
        Vector2 Beside(Vector2 what, Vector2 from) => what + (from - what).normalized * OffTheThing;
        var thing = Beside(errand.lies, sat);
        var there = ways.Goes(sat, thing, t, HomeVillageAlive.Ambles);
        var picks = new LiveStay { from = there.to, to = there.to + PickFor, post = Bends(ways, thing, errand.lies, Picks + " " + errand.thing) };
        bool hangs = errand.job != ShelfJob.SavesIt;
        var ends = hangs ? errand.to : Beside(errand.to, thing);
        var on = ways.Goes(thing, ends, picks.to, HomeVillageAlive.Ambles);
        var last = hangs ? new LiveStay { from = on.to, to = on.to + HangFor, post = Post(ways, wall.Value, ends, one.index, Hangs, "listening") } : new LiveStay { from = on.to, to = on.to + PutFor, post = Bends(ways, ends, errand.to, Puts + " " + errand.thing) };
        var looks = new LiveStay { from = last.to, to = last.to + Looks, post = hangs ? Post(ways, wall.Value, ends, one.index, At, "hands on the hips") : new LivePost { at = last.post.at, heading = last.post.heading, posture = Posture.Stand, steady = 1f, acts = new[] { "hands on the hips" }, place = At + " no more " + one.index, speaks = false, gaze = last.post.gaze } };
        var stays = one.stays.GetRange(0, k);
        stays.Add(new LiveStay { from = was.from, to = t, post = was.post });
        stays.AddRange(new[] { there, picks, on, last, looks });
        TakenUp(ways, stays, one.stays, k, ends, looks.to);
        one.stays.Clear();
        one.stays.AddRange(stays);
    }

    static void TakenUp(ShelfWays ways, List<LiveStay> stays, List<LiveStay> day, int from, Vector2 stands, float t)
    {
        for (int k = from; k < day.Count; k++)
        {
            var s = day[k];
            if (s.Walks) continue;
            var back = ways.Goes(stands, HomeVillageAlive.Foot(s.post), t, HomeVillageAlive.Ambles);
            if (back.to > s.to - HomeVillageAlive.Worth) continue;
            stays.Add(back);
            stays.Add(new LiveStay { from = back.to, to = s.to, post = s.post });
            stays.AddRange(day.GetRange(k + 1, day.Count - k - 1));
            return;
        }
        var last = day[^1];
        stays.Add(ways.Goes(stands, last.Walks ? Flat(last.path[^1]) : Flat(last.post.Approach), t, HomeVillageAlive.Ambles));
    }

    static void Stop(ShelfWays ways, int seed, List<LivePerson> people, int day, float hour, ShelfAtHome.Place at, float from)
    {
        from = Mathf.Max(from, WalkedTime.Clock(From) * hour);
        float to = WalkedTime.Clock(To) * hour;
        var had = new List<(int spot, float from, float to)>();
        var may = new List<(float at, int who, int walk, int near)>();
        foreach (var one in people)
            for (int k = 0; k + 1 < one.stays.Count; k++)
            {
                var w = one.stays[k];
                if (!w.Walks || w.climbs || one.stays[k + 1].Walks || one.stays[k + 1].post.Rings || Seeded.Unit(seed, day * 64 + one.index, k, Salt) > Share) continue;
                int near = Nearest(w, Flat(at.foot), out float off);
                float when = w.from + w.along[near] / Mathf.Max(w.Pace, 0.1f);
                if (off < Passes && when > from + 2f && when < to) may.Add((when, one.index, k, near));
            }
        may.Sort((a, b) => a.at != b.at ? a.at.CompareTo(b.at) : a.who.CompareTo(b.who));
        var stopped = new HashSet<int>();
        foreach (var (when, who, walk, near) in may)
        {
            if (had.Count >= MostADay) return;
            if (!stopped.Contains(who) && StopsAt(ways, seed, people[who], walk, near, when, day, at, had)) stopped.Add(who);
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

    static Vector2[] Over(ShelfAtHome.Place at, Vector2 from, Vector2 before)
    {
        var own = at.Own(new Vector3(from.x, at.foot.y, from.y));
        if (own.z > WallRests.PostsOut + 0.3f) return new[] { from, before };
        var corner = at.Flat(own.x < 0f ? -RoundTheWall : RoundTheWall, WallRests.PostsOut + 1.1f);
        return new[] { from, corner, before };
    }

    static bool StopsAt(ShelfWays ways, int seed, LivePerson one, int walk, int near, float when, int day, ShelfAtHome.Place at, List<(int spot, float from, float to)> had)
    {
        var (w, then) = (one.stays[walk], one.stays[walk + 1]);
        float U(int k) => Seeded.Unit(seed, day * 64 + one.index, k, Salt + 1);
        int spot = Child(one.index) ? (day + one.index) % ShelfAtHome.Spots.Length : (int)(U(1) * ShelfAtHome.Spots.Length * 0.999f);
        bool handles = w.going == "walking" && (Child(one.index) || U(2) < 0.85f);
        float looks = Looks + Stays * 0.3f * U(3), holds = handles ? Handles + HandlesMore * U(4) : 0f, after = Stays * 0.5f + StaysMore * U(5);
        Vector2 before = ShelfAtHome.Before(at, spot), close = ShelfAtHome.Close(at, spot);
        var over = ways.Along(Over(at, Flat(w.path[near]), before), when, HomeVillageAlive.Ambles, w.going);
        var steps = ways.Along(new[] { before, close }, over.to + looks, StepsIn);
        float holdsFrom = handles ? steps.to : over.to + looks, holdsTo = holdsFrom + holds;
        var back = ways.Along(new[] { close, before }, holdsTo, StepsIn);
        back.backward = true;
        float stands = handles ? back.to : holdsTo, leaves = stands + after;
        if (had.Exists(h => h.spot == spot && h.from - Apart < leaves && h.to + Apart > over.to)) return false;
        var on = ways.Goes(before, Flat(w.path[^1]), leaves, Mathf.Max(w.Pace, HomeVillageAlive.Ambles), w.going);
        if (on.to > then.to - HomeVillageAlive.Worth) return false;
        var stays = one.stays.GetRange(0, walk);
        if (near > 0) stays.Add(ShelfWays.Until(w, near, when));
        stays.Add(over);
        stays.Add(new LiveStay { from = over.to, to = over.to + looks, post = Post(ways, at, before, one.index, At, "hands on the hips", "listening") });
        if (handles) stays.AddRange(new[] { steps, new LiveStay { from = holdsFrom, to = holdsTo, post = Post(ways, at, close, one.index, InHand, Child(one.index) ? "hands on the hips" : "holding it out") }, back });
        stays.Add(new LiveStay { from = stands, to = leaves, post = Post(ways, at, before, one.index, At, "listening", "hands on the hips") });
        stays.Add(on);
        then.from = on.to;
        stays.AddRange(one.stays.GetRange(walk + 1, one.stays.Count - walk - 1));
        had.Add((spot, over.to, leaves));
        one.stays.Clear();
        one.stays.AddRange(stays);
        return true;
    }

    public static bool Is(LiveStay s, string place) => s is { Walks: false } && s.post.place != null && s.post.place.StartsWith(place, System.StringComparison.Ordinal);

    public static LiveNow Reaches(int who, LiveNow n)
    {
        bool stands = !n.walks && Is(n.stay, InHand);
        if (ShelfKept.Now.asks?.Invoke(who, n.at, stands) is not { } asked) return n;
        (n.reaches, n.reached) = (asked.reaches, asked.much);
        if (n.walks) return n;
        n.at += Vector3.up * asked.hops;
        n.looks = asked.looks ?? n.looks;
        if (!asked.empty || n.act == null || n.act.hands != HandJob.Offer) return n;
        n.act = VillageLife.ActFor(asked.much > 0f ? "listening" : "hands on the hips", Posture.Stand) ?? n.act;
        n.was = null;
        n.share = 1f;
        return n;
    }
}
