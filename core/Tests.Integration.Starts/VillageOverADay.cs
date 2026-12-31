// The home village of one world looked at over a whole day by plain sums, more closely than VillageFaults: at every half hour everybody's place, seat and what they hold, every bed, and every metre of every way walked by people and animals; a place kept for somebody shuts out no animal while nobody is there; each fault under the kind it is of, so many worlds make one table.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public readonly struct DayFault
{
    public readonly string kind, who, said;

    public DayFault(string kind, string who, string said) => (this.kind, this.who, this.said) = (kind, who, said);

    public override string ToString() => $"{kind}: {who} {said}";
}

public sealed class VillageOverADay
{
    const float Dry = 0.15f, Shoulder = 0.15f, InTheWall = -0.1f, OffTheGround = 0.45f, FeetHang = 0.35f, Reach = 0.55f, ADrop = 0.7f, Hops = 0.6f, AGoatHops = 1f, Every = 0.25f, ByAWall = 0.05f, InTheDoorway = 0.75f, BesideTheSteps = 0.3f, AStep = 0.8f, ThroughAFloor = 0.02f, HeadUp = 0.75f, FeetDown = 0.85f, SleepersApart = 0.3f, KeptForSomebody = 0.6f;

    readonly HomeVillageAlive alive;
    readonly HomeVillagePlan plan;
    readonly List<DayFault> found = new();
    readonly HashSet<(string, string)> said = new();
    readonly HashSet<(Vector3, Vector3, bool)> trodden = new();

    readonly List<(int wall, float from, float to)> steps;

    VillageOverADay(HomeVillageAlive alive)
    {
        (this.alive, plan) = (alive, alive.plan);
        steps = HomeVillageSolids.Flights(plan);
    }

    public static (List<DayFault> faults, string print) Of(StartedWorld world, int day, bool printed = false)
    {
        var alive = world.Alive(day, DaySky.Fair());
        var beasts = new VillageBeasts(alive);
        string print = printed ? VillagePrint.Of(world, alive, beasts) : null;
        var look = new VillageOverADay(alive);
        foreach (var (what, why) in alive.apart.left.Concat(beasts.apart.left)) look.Bad("not made", what, why.Message);
        foreach (var b in beasts.all.Select((beast, k) => (beast, k))) look.Animal(beasts, b.beast, $"{b.beast.name} {b.k}");
        alive.NightLaid();
        foreach (var p in alive.life.people) look.Person(p);
        look.Beds();
        look.Floors();
        return (look.found, print);
    }

    void Bad(string kind, string who, string what)
    {
        if (said.Add((kind, who))) found.Add(new DayFault(kind, who, what));
    }

    static Vector2 Flat(Vector3 p) => new(p.x, p.z);

    float Ground(Vector2 p) => HomeVillageAlive.Ground(plan, p);

    HomeHut WallAt(Vector2 p, float room) => plan.huts.Find(h => h.form != HomeForm.Shed && h.Outside(p) < room);

    string At(float t, Vector2 p) => FormattableString.Invariant($"at {alive.HourAt(t):0.0} h, {plan.site.Local(p)}");

    void Person(LivePerson p)
    {
        for (int half = 0; half < 48; half++)
        {
            float t = half * 0.5f * alive.secondsAnHour;
            var n = alive.life.Now(p, t);
            if (n.seen && !n.walks && !n.stay.Walks && !n.stay.post.abed) Stands(p, n, t);
        }
        Leaps(p);
        foreach (var s in p.stays)
            if (s.Walks)
            {
                Walks(p, s);
                Climbs(p, s);
            }
    }

    const float AtOnce = 1f, ALeap = 1.6f;

    void Leaps(LivePerson p)
    {
        for (int i = 1; i < p.stays.Count; i++)
        {
            LiveStay was = p.stays[i - 1], now = p.stays[i];
            if (now.from - was.to > AtOnce || !was.Walks && was.post.abed || !now.Walks && now.post.abed) continue;
            Vector2 a = was.Walks ? Flat(was.path[^1]) : HomeVillageAlive.Foot(was.post), b = now.Walks ? Flat(now.path[0]) : HomeVillageAlive.Foot(now.post);
            if ((b - a).magnitude > ALeap) Bad("a leap", p.name, $"{(b - a).magnitude:0.0} m, from {(was.Walks ? was.going : was.post.place)} to {(now.Walks ? now.going : now.post.place)} {At(now.from, b)}");
        }
    }

    void Stands(LivePerson p, LiveNow n, float t)
    {
        var post = n.stay.post;
        var here = Flat(n.at);
        string where = $"{post.place} {At(t, here)}";
        if (n.at.y < Dry) Bad("somebody in the sea", p.name, where);
        if (Mathf.Abs(n.at.y - Ground(here)) > OffTheGround) Bad("somebody off the ground", p.name, $"{n.at.y - Ground(here):0.0} m, {where}");
        if (post.roofed) return;
        if (WallAt(here, Shoulder) is { } hut) Bad("somebody in a wall", p.name, $"{hut.name}, {where}");
        var ahead = post.heading.normalized;
        float under = Ground(Flat(post.Approach)) - post.at.y;
        if (post.posture is Posture.Seat && Mathf.Abs(under) > FeetHang) Bad("a seat on uneven ground", p.name, $"the ground before it {under:0.0} m, {where}");
        if (n.act != null && n.act.thing != PersonThing.None && WallAt(here + ahead * Reach, 0f) is { } wall) Bad("a thing held into a wall", p.name, $"{wall.name}, {where}");
    }

    static bool ByTheDoor(HomeHut h, Vector2 p) => HomeWay.Segment(p, h.at, h.DoorOut) < InTheDoorway;

    void Walks(LivePerson p, LiveStay s)
    {
        for (int i = 1; i < s.path.Length; i++)
        {
            Vector3 a = s.path[i - 1], b = s.path[i];
            int parts = Mathf.Max(1, Mathf.CeilToInt((b - a).magnitude / Every));
            for (int k = 0; k <= parts; k++) Step(p, s, Vector3.Lerp(a, b, k / (float)parts), s.from + (s.to - s.from) * (s.Metres > 0f ? Mathf.Lerp(s.along[i - 1], s.along[i], k / (float)parts) / s.Metres : 0f));
        }
    }

    void Step(LivePerson p, LiveStay s, Vector3 at, float t)
    {
        var here = Flat(at);
        string where = $"{s.going} {At(t, here)}";
        if (at.y < Dry) Bad("a way through the sea", p.name, where);
        if (plan.huts.Exists(h => h.index == HomeNights.SleepsAt(p.index) && h.Outside(here) < 0f && Mathf.Abs(at.y - h.floor) < 0.1f || ByTheDoor(h, here))) return;
        if (WallAt(here, InTheWall) is { } hut) Bad("a way through a house", p.name, $"{hut.name}, {where}");
        if (!plan.pads.Exists(d => d.pad.Outside(here) < GroundWorks.WallThick + AStep) && !VillageFaults.StepsOffTheDock(plan.site, here) && Mathf.Abs(at.y - Ground(here)) > OffTheGround) Bad("a way off the ground", p.name, $"{at.y - Ground(here):0.0} m, {where}");
    }

    void Climbs(LivePerson p, LiveStay s)
    {
        for (int i = 1; i < s.path.Length; i++)
        {
            float rise = s.path[i].y - s.path[i - 1].y;
            if (Mathf.Abs(rise) < ADrop) continue;
            Vector2 a = Flat(s.path[i - 1]), b = Flat(s.path[i]), past = (b - a).normalized * GroundWorks.WallThick;
            if (!plan.pads.Exists(d => d.pad.Outside(a) < GroundWorks.WallThick || d.pad.Outside(b) < GroundWorks.WallThick)) continue;
            if (steps.Exists(f => Near(plan.works.walls[f.wall], f.from, f.to, a - past, b + past))) continue;
            Bad("a way over a terrace wall with no steps", p.name, $"{rise:0.0} m, {s.going} {At(s.from, b)}");
        }
    }

    static bool Near(RetainingWall w, float from, float to, Vector2 a, Vector2 b)
    {
        var along = (w.to - w.from).normalized;
        for (int k = 0; k <= 12; k++)
            if (Vector2.Lerp(a, b, k / 12f) - w.from is var d && Vector2.Dot(d, along) is var at && at > from - BesideTheSteps && at < to + BesideTheSteps && Mathf.Abs(Vector2.Dot(d, w.outward)) < GroundWorks.WallThick) return true;
        return false;
    }

    void Beds()
    {
        var beds = HomeNights.Beds(plan);
        for (int who = 0; who < HomeCast.Count; who++)
            if (!beds.Exists(b => b.who == who)) Bad("a bed wrong", alive.life.people[who].name, "has none");
        foreach (var b in beds)
        {
            string name = alive.life.people[b.who].name;
            var at = Flat(b.at);
            if (b.hut < 0)
            {
                Bad("a bed wrong", name, $"sleeps in the sail house, no bed left in {plan.huts[HomeNights.SleepsAt(b.who)].name}");
                continue;
            }
            var hut = plan.huts[b.hut];
            if (hut.Outside(at + b.heading * -HeadUp) > 0f || hut.Outside(at + b.heading * FeetDown) > 0f) Bad("a bed wrong", name, $"lies through the wall of {hut.name}");
            if (b.at.y < hut.floor - 0.05f || b.at.y > hut.floor + ADrop) Bad("a bed wrong", name, $"lies {b.at.y - hut.floor:0.0} m over the floor of {hut.name}");
            if (Ground(at) > b.at.y) Bad("a bed wrong", name, $"lies {Ground(at) - b.at.y:0.00} m under the ground in {hut.name}");
            if (beds.Exists(o => o != b && (Flat(o.at) - at).magnitude < SleepersApart)) Bad("a bed wrong", name, "lies in somebody");
        }
    }

    void Floors()
    {
        foreach (var h in plan.huts)
        {
            if (h.form == HomeForm.Shed) continue;
            float over = h.Footprint(Every).Max(p => plan.Ground(p)) - h.floor;
            if (over > ThroughAFloor) Bad("the ground through a floor", h.name, $"{over:0.00} m over it");
        }
    }

    void Animal(VillageBeasts v, Beast b, string name)
    {
        var ground = b.low ? v.small : v.big;
        foreach (var s in b.day.stays)
        {
            if (s.perched || s.leaps) continue;
            for (int i = 0; i < s.path.Length; i++)
            {
                Vector3 a = s.path[Mathf.Max(0, i - 1)], to = s.path[i];
                if (!trodden.Add((a, to, b.low))) continue;
                int parts = Mathf.Max(1, Mathf.CeilToInt((to - a).magnitude / (VillageFaults.AtATerraceWall(plan, Flat(to)) ? ByAWall : Every)));
                for (int k = 0; k <= parts; k++) Treads(v, b, name, ground, s, Vector3.Lerp(a, to, k / (float)parts));
            }
        }
    }

    bool AnEmptySeat(Vector2 here, BeastStay s)
    {
        bool kept = false;
        foreach (var p in alive.life.people)
            foreach (var o in p.stays)
            {
                if (o.Walks || (Flat(o.post.at) - here).magnitude > KeptForSomebody) continue;
                if (o.from < s.to && o.to > s.from) return false;
                kept = true;
            }
        return kept;
    }

    void Treads(VillageBeasts v, Beast b, string name, YardGround ground, BeastStay s, Vector3 at)
    {
        var here = Flat(at);
        string where = $"{s.why} {At(s.from, here)}";
        float over = at.y - ground.height(here);
        if (at.y < Dry) Bad("an animal in the sea", name, where);
        else if (b == v.cat && over > 0.3f) return;
        else if (Mathf.Abs(over) > (b.kind == AshoreKind.Goat ? AGoatHops : Hops)) Bad("an animal off the ground", name, $"{over:0.0} m, {where}");
        else if (!ground.Free(here) && (ground.Nearest(here) - here).magnitude > 0.3f && !AnEmptySeat(here, s)) Bad("an animal where nobody can stand", name, where);
    }
}
