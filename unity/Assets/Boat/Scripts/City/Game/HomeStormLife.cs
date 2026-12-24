using System.Collections.Generic;
using UnityEngine;

// The home village's people through the great storm and the days after it (S10), as stays of the same living village (HomeVillageAlive, VillageLife), so every machine shows the same with nothing sent: their usual day, but that the day before four of them haul the canoes up further than ever (Hauls), until it is time; home for what they can carry; up into the lee of the hill by the ruin's own hours (HomeSheltered), where they sit with their arms round their knees, each on a place of their own so they can be counted, the smallest held; over the ridge in the still eye; and in the light down to where their house was, a moment before it, and then to work (HomeMorning): the cook goes to the fire before she looks at anything. That evening and after they sit at the fire as ever, and sleep in the houses that still have a roof. HomeStormDay joins one day's clock to the storm's own seconds.
public sealed class HomeStormDay
{
    readonly float[] since, clock;

    public HomeStormDay(float[] since, float[] clock)
    {
        this.since = since;
        this.clock = clock;
    }

    public static HomeStormDay Even(float sinceAtMidnight, float seconds) => new(new[] { sinceAtMidnight, sinceAtMidnight + seconds }, new[] { 0f, seconds });

    static float Read(float[] from, float[] to, float v)
    {
        int k = 1;
        while (k < from.Length - 1 && from[k] < v) k++;
        return to[k - 1] + (to[k] - to[k - 1]) * (v - from[k - 1]) / Mathf.Max(1e-4f, from[k] - from[k - 1]);
    }

    public float ClockAt(float since) => Read(this.since, clock, since);

    public float SinceAt(float clock) => Read(this.clock, since, clock);

    public float From => since[0];

    public float To => since[^1];
}

public static class HomeStormLife
{
    public const float LooksAtTheHouse = 11f, Walks = 1.05f, WorkFrom = 6.3f, WorkTo = 17.4f, FireTo = 20.5f, Climbs = 1.1f, Held = 0.36f, HaulsFor = 90f;
    public static readonly int[] Haulers = { HomeCast.Moralik, HomeCast.Sukir, HomeCast.Neth, HomeCast.Famer };
    const string Basket = "carrying a basket", Log = "carrying a log", Jar = "a jar on the head, going", Empty = "walking";

    static string Carries(int who) => who switch
    {
        HomeCast.Nel or HomeCast.Kas or HomeCast.Nek or HomeCast.Moralik or HomeCast.Sano or HomeCast.Rar or HomeCast.Loth or HomeCast.Zenogok or HomeCast.Viri => Basket,
        HomeCast.Sukir => Log,
        HomeCast.Ratasen => Jar,
        _ => Empty,
    };

    public static HomeSheltered Of(HomeVillageRuin ruin, int who)
    {
        int nth = 0;
        for (int i = 0; i < who; i++)
            if (HomeCast.All[i].hut == HomeCast.All[who].hut) nth++;
        foreach (var p in ruin.people)
            if (p.hut == HomeCast.All[who].hut && nth-- == 0) return p;
        return null;
    }

    public static bool Touches(HomeVillageRuin ruin, HomeStormDay day)
    {
        float first = float.PositiveInfinity;
        foreach (var p in ruin.people) first = Mathf.Min(first, p.leaves);
        return day.To > first - 120f;
    }

    public static void Lay(HomeVillageAlive alive, HomeVillageAfter after, HomeStormDay day)
    {
        Hauls(alive, day);
        if (!Touches(after.ruin, day)) return;
        float first = float.PositiveInfinity;
        foreach (var p in after.ruin.people) first = Mathf.Min(first, p.leaves);
        alive.life.graveFrom = day.ClockAt(first);
        for (int i = 0; i < alive.life.people.Count; i++)
        {
            var p = alive.life.people[i];
            alive.life.Instead(p, StaysOf(alive, after, day, i, new List<LiveStay>(p.stays)));
        }
    }

    static void Hauls(HomeVillageAlive alive, HomeStormDay day)
    {
        float since = -StormOverHome.HauledBefore * alive.secondsAnHour * 24f;
        if (since < day.From || since + HaulsFor > day.To) return;
        float from = day.ClockAt(since), to = from + HaulsFor;
        var plan = alive.plan;
        var up = StormOverHome.HauledUp(plan);
        var moved = new List<int>();
        for (int i = 0; i < up.Count; i++)
            if ((up[i].at - plan.shore[i].at).magnitude > 1f) moved.Add(i);
        for (int k = 0; k < Haulers.Length && k < moved.Count * 2; k++)
        {
            var canoe = plan.shore[moved[k % moved.Count]];
            var beside = canoe.Across * ((k < moved.Count ? 1f : -1f) * (canoe.wide * 0.5f + 0.3f));
            var way = HomeVillageAlive.Way(plan, new[] { canoe.at + beside, up[moved[k % moved.Count]].at + beside }, from, Walks);
            way.to = to;
            way.going = "hauling";
            var p = alive.life.people[Haulers[k]];
            if (Between(alive, p.stays, way) is { } stays) alive.life.Instead(p, stays);
        }
    }

    static List<LiveStay> Between(HomeVillageAlive alive, List<LiveStay> usual, LiveStay work)
    {
        var plan = alive.plan;
        LiveStay last = null, there = null, next = null, back = null;
        foreach (var u in usual)
        {
            if (u.Walks || u.post.Rings) continue;
            if (u.from < work.from)
            {
                var way = HomeVillageAlive.Way(plan, alive.crowd.folk.routes.Walk(Flat(u.post.Approach), Flat(work.path[0]), true), 0f, Walks);
                if (work.from - way.to > u.from + 3f) (last, there) = (u, way);
            }
            if (next != null || u.to <= work.to) continue;
            var home = HomeVillageAlive.Way(plan, alive.crowd.folk.routes.Walk(Flat(work.path[^1]), Flat(u.post.Approach), true), work.to, Walks);
            if (home.to < u.to - 5f) (next, back) = (u, home);
        }
        if (last == null || next == null) return null;
        var all = usual.FindAll(u => u != last && u.to <= last.from + 0.01f);
        float goes = work.from - there.to;
        all.Add(new LiveStay { from = last.from, to = goes, post = last.post });
        there.from = goes;
        there.to = work.from;
        all.Add(there);
        all.Add(work);
        all.Add(back);
        all.Add(new LiveStay { from = back.to, to = next.to, post = next.post });
        all.AddRange(usual.FindAll(u => u != next && u.from >= next.to - 0.01f));
        return all;
    }

    static Posture Rests(int who, HomeAge age) => who is HomeCast.Viri ? Posture.Floor : who is HomeCast.Potath ? Posture.Floor : age == HomeAge.Old ? Posture.Floor : who % 3 == 0 && age == HomeAge.Grown ? Posture.Floor : Posture.KneesUp;

    static string[] Sits(int who, Posture posture) => who == HomeCast.Viri ? new[] { "holding a child" } : posture == Posture.Floor ? new[] { "hands in the lap", "hands on the knees" } : new[] { "arms round the knees" };

    static LivePost InTheLee(HomeVillageAlive alive, HomeVillageAfter after, int who, HomeSheltered s, bool second)
    {
        Vector2 at = second ? s.across : s.refuge, home = alive.plan.site.middle;
        var facing = (home - at).normalized;
        if (who == HomeCast.Potath && Of(after.ruin, HomeCast.Viri) is { } held)
        {
            var by = second ? held.across : held.refuge;
            facing = (home - by).normalized;
            at = by + facing * Held;
        }
        facing = HomeVillageSite.Compass(Mathf.Atan2(facing.x, facing.y) * Mathf.Rad2Deg + (who == HomeCast.Potath || who == HomeCast.Viri ? 0f : 50f * (Seeded.Unit(alive.plan.site.seed, who, 16301) - 0.5f)));
        var posture = Rests(who, s.age);
        return new LivePost { at = On(alive.plan, at), heading = facing, posture = posture, acts = Sits(who, posture), steady = 1f, place = "in the lee " + who, speaks = false };
    }

    static LivePost Caught(HomeVillagePlan plan, int who, Vector2 at, Vector2 toward) => new() { at = On(plan, at), heading = (toward - at).normalized, posture = Posture.KneesUp, acts = new[] { "arms round the knees" }, steady = 1f, place = "caught by the wind " + who, speaks = false };

    static Vector2 Flat(Vector3 p) => new(p.x, p.z);

    static Vector3 On(HomeVillagePlan plan, Vector2 p) => new(p.x, HomeVillageAlive.Ground(plan, p), p.y);

    static Posture PostureOf(string pose) => pose switch { HomeMorning.Seat => Posture.Seat, HomeMorning.Floor => Posture.Floor, HomeMorning.Knees => Posture.KneesUp, HomeMorning.Squat => Posture.Squat, _ => Posture.Stand };

    public static LivePost Works(HomeVillagePlan plan, HomeMorningPlace p) => new()
    {
        at = On(plan, plan.site.At(p.u, p.v)), heading = HomeVillageSite.Compass(p.turn + plan.site.Facing), posture = PostureOf(p.pose), acts = p.acts, steady = 0.8f, place = $"after the storm {p.who} {p.u:0}", speaks = false, stool = p.who == HomeCast.Famer,
        seat = p.pose == HomeMorning.Seat ? p.who == HomeCast.Famer ? HomePosts.Stool : HomePosts.Log : PersonActing.SeatHigh,
    };

    public static HomeSheltered GuestIn(HomeVillageRuin ruin, int hut, int nth)
    {
        int own = 0;
        foreach (var h in HomeCast.All)
            if (h.hut == hut) own++;
        foreach (var p in ruin.people)
            if (p.hut == hut && own-- <= 0 && nth-- == 0) return p;
        return null;
    }

    public static List<LiveStay> Guest(HomeVillageAlive alive, HomeVillageAfter after, HomeStormDay day, int who, HomeSheltered s, LivePost fire, List<LiveStay> usual) => StaysOf(alive, after, day, who, usual, s, fire);

    const float InFile = 1.1f;

    static float Behind(HomeVillageRuin ruin, HomeSheltered one, int who)
    {
        int n = 0;
        foreach (var p in ruin.people)
        {
            if (p == one) break;
            if (p.hut == one.hut && !p.late) n++;
        }
        return who == HomeCast.Potath ? Behind(ruin, Of(ruin, HomeCast.Viri), HomeCast.Viri) + 0.6f : n * InFile;
    }

    static Vector3 WalkedTo(LiveStay walk, float metres, out int leg)
    {
        for (leg = 1; leg < walk.path.Length - 1 && walk.along[leg] < metres; leg++) { }
        return Vector3.Lerp(walk.path[leg - 1], walk.path[leg], Mathf.InverseLerp(walk.along[leg - 1], walk.along[leg], metres));
    }

    static Vector2 StoodAt(LiveStay u, float t) => Flat(u.Walks ? WalkedTo(u, (t - u.from) * u.Pace, out _) : u.post.Approach);

    static List<LiveStay> Dashes(HomeVillageAlive alive, List<LiveStay> usual, LivePerson one, Vector2 door, float leaves)
    {
        for (float goes = leaves - 1f; goes > 0f; goes -= 2f)
        {
            var on = usual.Find(u => goes >= u.from && goes < u.to);
            if (on == null) return null;
            var way = HomeVillageAlive.Way(alive.plan, alive.crowd.folk.routes.Walk(one != null && on.post?.place != NoGame && alive.life.Now(one, goes) is { seen: true } n ? Flat(n.at) : StoodAt(on, goes), door, true), goes, HomeVillageAlive.Hurries);
            if (way.to > leaves) continue;
            var all = usual.FindAll(u => u != on && u.to <= on.from + 0.01f);
            if (!on.Walks) all.Add(new LiveStay { from = on.from, to = goes, post = on.post });
            else if (goes > on.from + 0.5f) all.Add(PartOf(on, goes));
            way.to = leaves;
            all.Add(way);
            return all;
        }
        return null;
    }

    const string NoGame = "no game today";

    static List<LiveStay> NobodyPlays(HomeVillageAlive alive, List<LiveStay> usual, HomeStormDay day, HomeVillageRuin ruin)
    {
        float first = float.PositiveInfinity;
        foreach (var p in ruin.people) first = Mathf.Min(first, p.leaves);
        first = day.ClockAt(first);
        var all = new List<LiveStay>();
        Vector2? stood = null;
        foreach (var u in usual)
        {
            if (u.Walks) stood = Flat(u.path[^1]);
            if (u.post is not { Rings: true } || u.to < first)
            {
                all.Add(u);
                continue;
            }
            var at = stood ?? Flat(u.post.Approach);
            all.Add(new LiveStay { from = u.from, to = u.to, post = new LivePost { at = On(alive.plan, at), heading = alive.plan.site.toSea, acts = new[] { "listening", "shading the eyes" }, steady = 1f, place = NoGame, speaks = false } });
        }
        return all;
    }

    static LiveStay PartOf(LiveStay walk, float until)
    {
        float metres = (until - walk.from) * walk.Pace;
        var stops = WalkedTo(walk, metres, out int leg);
        var path = new Vector3[leg + 1];
        var along = new float[leg + 1];
        for (int k = 0; k < leg; k++) (path[k], along[k]) = (walk.path[k], walk.along[k]);
        (path[leg], along[leg]) = (stops, metres);
        return new LiveStay { from = walk.from, to = until, path = path, along = along, going = walk.going, backward = walk.backward, rides = walk.rides, climbs = walk.climbs };
    }

    static List<LiveStay> StaysOf(HomeVillageAlive alive, HomeVillageAfter after, HomeStormDay day, int who, List<LiveStay> usual, HomeSheltered guest = null, LivePost byTheFire = null)
    {
        var plan = alive.plan;
        var s = guest ?? Of(after.ruin, who);
        var all = new List<LiveStay>();
        float goesHome = s.leaves;
        if (s.late)
            foreach (var o in after.ruin.people)
                if (o.hut == s.hut) goesHome = Mathf.Min(goesHome, o.leaves);
        usual = NobodyPlays(alive, usual, day, after.ruin);
        float leaves = day.ClockAt(goesHome), behind = s.late ? 0f : Behind(after.ruin, s, who);
        Vector2 at = s.door;
        void Walk(IReadOnlyList<Vector2> way, float from, float to, string going)
        {
            var w = HomeVillageAlive.Way(plan, way, from, Walks);
            w.to = to;
            w.going = going;
            all.Add(w);
            at = way[^1];
        }
        if (leaves > 0f)
        {
            LiveStay last = null, home = null;
            foreach (var u in usual)
            {
                if (u.Walks || u.post.Rings || u.from >= leaves) continue;
                var stood = new Vector2(u.post.Approach.x, u.post.Approach.z);
                var way = HomeVillageAlive.Way(plan, alive.crowd.folk.routes.Walk(stood, s.door, true), 0f, HomeVillageAlive.Hurries);
                if (leaves - way.to <= u.from + 3f) continue;
                last = u;
                home = way;
            }
            if (last != null && last.to + home.to < leaves - 90f && !usual.Exists(u => u.from < leaves && u.to >= leaves - 1f)) last = null;
            if (last == null && Dashes(alive, usual, guest == null ? alive.life.people[who] : null, s.door, leaves) is { } dash)
            {
                all.AddRange(dash);
                usual = new List<LiveStay>();
            }
            float goes = last == null ? leaves : Mathf.Min(last.to, leaves - home.to);
            foreach (var u in usual)
                if (u.to <= goes + 0.01f && u != last) all.Add(u);
            if (last != null)
            {
                all.Add(new LiveStay { from = last.from, to = goes, post = last.post });
                home.from = goes;
                home.to += goes;
                all.Add(home);
                if (home.to < leaves && !s.late) all.Add(new LiveStay { from = home.to, to = leaves, post = new LivePost { at = On(plan, s.door), heading = (alive.plan.huts[s.hut].at - s.door).normalized, acts = new[] { "listening", "hands on the hips" }, steady = 1f, place = "ready to go " + who, speaks = false } });
            }
        }
        float till = float.NegativeInfinity;
        for (int k = 0; k < s.legs.Count - 1; k++)
        {
            var leg = s.legs[k];
            float from = day.ClockAt(leg.from) + behind, to = day.ClockAt(leg.to) + behind;
            if (k > 0) all.Add(new LiveStay { from = till, to = from, post = s.late && k == 1 ? Caught(plan, who, at, s.across) : InTheLee(alive, after, who, s, s.late || k > 1) });
            var line = (Vector2[])leg.way.Clone();
            if (who == HomeCast.Potath)
            {
                if (k > 0) line[0] = at;
                if (k < s.legs.Count - 2) line[^1] = Flat(InTheLee(alive, after, who, s, k > 0).at);
            }
            Walk(line, from, to, leg.from < 0f ? Carries(who) : Empty);
            till = to;
        }
        float hour = alive.secondsAnHour, now = Mathf.Max(till, WorkFrom * hour);
        if (till < alive.secondsAnHour * 24f) Morning(alive, after, who, s, all, till, now, hour, byTheFire);
        all.RemoveAll(x => x.to <= x.from || x.to < -1f || x.from > hour * 24f + 1f);
        return all;
    }

    public static int SleepsIn(HomeVillageAfter after, int hut)
    {
        var roofed = after.ruin.buildings.FindAll(b => b.Roofed && b.hut.household.People > 0);
        if (roofed.Count == 0 || roofed.Exists(b => b.hut.index == hut)) return hut;
        return roofed[hut % roofed.Count].hut.index;
    }

    static void Morning(HomeVillageAlive alive, HomeVillageAfter after, int who, HomeSheltered s, List<LiveStay> all, float down, float from, float hour, LivePost byTheFire)
    {
        var plan = alive.plan;
        var home = plan.huts[SleepsIn(after, s.hut)];
        bool first = down > 0f;
        float now = first ? down : from + 40f * Seeded.Unit(plan.site.seed, who, 16303);
        var at = first ? s.door : home.DoorOut;
        void To(Vector2 to, string going)
        {
            if ((to - at).magnitude < 0.3f) return;
            var w = HomeVillageAlive.Way(plan, after.Way(at, to), now, Walks);
            w.going = going;
            all.Add(w);
            now = w.to;
            at = to;
        }
        void Stay(LivePost post, float until)
        {
            all.Add(new LiveStay { from = now, to = until, post = post });
            now = until;
            at = new Vector2(post.Approach.x, post.Approach.z);
        }
        if (first && who != HomeCast.Ratasen)
        {
            var house = plan.huts[s.hut];
            Stay(new LivePost { at = On(plan, s.door), heading = (house.at - s.door).normalized, acts = new[] { "listening", "hands on the hips" }, steady = 1f, place = "before their house " + who, speaks = false }, now + LooksAtTheHouse);
        }
        var places = HomeMorning.Of(who);
        if (byTheFire != null)
        {
            To(new Vector2(byTheFire.Approach.x, byTheFire.Approach.z), "walking");
            Stay(byTheFire, Mathf.Max(now + 5f, (FireTo + 0.4f * Seeded.Unit(plan.site.seed, who, 16307)) * hour));
            To(home.DoorOut, "walking");
            return;
        }
        float until = WorkTo * hour;
        for (int k = 0; now < until - 5f; k++)
        {
            var post = Works(plan, places[k % places.Count]);
            if (who == HomeCast.Sugon && after.Pot != Vector2.zero)
            {
                var beside = after.Pot + (places[0].At - after.Pot).normalized * 0.75f;
                post.at = On(plan, plan.site.At(beside.x, beside.y));
                post.heading = (plan.site.At(after.Pot.x, after.Pot.y) - plan.site.At(beside.x, beside.y)).normalized;
            }
            To(new Vector2(post.Approach.x, post.Approach.z), k == 0 ? "walking" : places[(k - 1) % places.Count].going);
            Stay(post, places.Count == 1 ? Mathf.Max(until, now + 5f) : now + places[k % places.Count].stays * (1f + 0.5f * Seeded.Unit(plan.site.seed, who, k, 16305)));
        }
        if (now < FireTo * hour && HomePosts.Of(who, HomeWhen.Fire) is { ring: false } fire)
        {
            var post = HomeVillageAlive.PostAt(plan, fire);
            To(new Vector2(post.Approach.x, post.Approach.z), "walking");
            var quiet = new LivePost { at = post.at, heading = post.heading, seat = post.seat, posture = post.posture, acts = post.posture switch { Posture.Seat or Posture.Floor => new[] { "hands in the lap", "hands on the knees" }, Posture.KneesUp => new[] { "arms round the knees" }, Posture.Squat => new[] { "rubbing the hands", "hands on the knees" }, _ => new[] { "listening" } }, steady = 0.7f, place = post.place, speaks = false };
            quiet.place = "fire";
            Stay(quiet, (FireTo + 0.4f * Seeded.Unit(plan.site.seed, who, 16307)) * hour);
        }
        To(home.DoorOut, "walking");
    }
}
