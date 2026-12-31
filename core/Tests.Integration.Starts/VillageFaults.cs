// What is wrong with the people and the animals of one world's home village on one day, in words: how many there are, whatever was left out, and anybody through the day who stands in the sea, in the air, in a wall or where nobody can.
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class VillageFaults
{
    const float PeopleEvery = 6f, BeastsEvery = 2f, Dry = 0.15f, OffTheGround = 0.45f, InAWall = -0.35f, WalkedStep = 0.8f, Hops = 0.6f, AGoatHops = 1f;

    static readonly (AshoreKind kind, int many)[] herd = { (AshoreKind.Dog, 1), (AshoreKind.Cat, 1), (AshoreKind.Pig, 1), (AshoreKind.Cock, 1), (AshoreKind.Hen, 7), (AshoreKind.Goat, 2) };

    static Vector2 Flat(Vector3 p) => new(p.x, p.z);

    public static List<string> InNumbers(HomeVillageAlive alive)
    {
        var bad = new List<string>();
        var beasts = new VillageBeasts(alive);
        foreach (var (what, why) in alive.apart.left.Concat(beasts.apart.left)) bad.Add($"{what} could not be made: {why.GetType().Name}, {why.Message}");
        var people = alive.life.people;
        if (people.Count != HomeCast.Count) bad.Add($"{people.Count} people, not {HomeCast.Count}");
        foreach (var p in people)
            if (p.stays.Count == 0) bad.Add($"{p.name} is never seen");
        foreach (var (kind, many) in herd)
            if (beasts.all.Count(b => b.kind == kind) is var n && n != many) bad.Add($"{n} of {kind}, not {many}");
        if (beasts.dog != null && !beasts.DogGoesOut) bad.Add("the dog has no way to the dock's end");
        return bad;
    }

    public static List<string> WhereTheyStand(HomeVillageAlive alive)
    {
        var bad = new List<string>();
        var beasts = new VillageBeasts(alive);
        People(alive, bad);
        Beasts(beasts, bad);
        return bad;
    }

    public static bool StepsOffTheDock(HomeVillageSite site, Vector2 p)
    {
        var l = site.Local(p) - site.Local(site.dockFrom);
        return l.y > -WalkedStep && l.y < site.dockLength + HomeVillageSite.HeadLong + WalkedStep && Mathf.Abs(l.x) < HomeVillageSite.HeadHalfWide + WalkedStep;
    }

    public static bool AtATerraceWall(HomeVillagePlan plan, Vector2 p)
    {
        foreach (var pad in plan.pads)
        {
            var off = p - pad.pad.centre;
            float half = Mathf.Max(pad.pad.wide, pad.pad.deep) * 0.5f;
            if (off.magnitude > half - WalkedStep && off.magnitude < half * 1.42f + WalkedStep) return true;
        }
        return false;
    }

    static void People(HomeVillageAlive alive, List<string> bad)
    {
        var people = alive.life.people;
        foreach (var p in people)
        {
            string where = null;
            for (float t = 0f; t < 24f * alive.secondsAnHour; t += PeopleEvery)
            {
                var n = alive.life.Now(p, t);
                if (!n.seen) continue;
                string at = $"at {alive.HourAt(t):0.0} h, {(n.walks ? "walking" : n.stay.post.place)}, {alive.plan.site.Local(Flat(n.at))}";
                float ground = HomeVillageAlive.Ground(alive.plan, Flat(n.at));
                if (n.at.y < Dry) where ??= $"{p.name} is in the sea {at}, {n.at.y:0.0} m";
                else if (n.walks && (AtATerraceWall(alive.plan, Flat(n.at)) || StepsOffTheDock(alive.plan.site, Flat(n.at)))) continue;
                else if (ground - n.at.y > OffTheGround) where ??= $"{p.name} is {ground - n.at.y:0.0} m under the ground {at}";
                else if (n.walks && n.at.y - ground > OffTheGround) where ??= $"{p.name} walks {n.at.y - ground:0.0} m over the ground {at}";
                else if (!n.walks && !n.stay.Walks && !n.stay.post.roofed && n.stay.post.posture == Posture.Stand && alive.plan.huts.Find(h => h.Outside(Flat(n.at)) < InAWall) is { } hut) where ??= $"{p.name} stands in the wall of {hut.name} {at}";
            }
            if (where != null) bad.Add(where);
        }
    }

    static void Beasts(VillageBeasts v, List<string> bad)
    {
        for (int k = 0; k < v.all.Count; k++)
        {
            var b = v.all[k];
            var ground = b.low ? v.small : v.big;
            for (float t = 0f; t < 24f * v.alive.secondsAnHour; t += BeastsEvery)
            {
                var at = b.day.At(t);
                if (at.stay is { perched: true } or { leaps: true }) continue;
                var here = Flat(at.at);
                string how = null;
                if (at.at.y < Dry) how = "in the sea";
                else if (b == v.cat && at.at.y > ground.height(here) + 0.3f) continue;
                else if (Mathf.Abs(at.at.y - ground.height(here)) > (b.kind == AshoreKind.Goat ? AGoatHops : Hops)) how = $"{at.at.y - ground.height(here):0.0} m off the ground";
                else if (!ground.Free(here) && (ground.Nearest(here) - here).magnitude > 0.3f) how = "where nobody can stand";
                if (how == null) continue;
                bad.Add($"{b.name} {k} {how} at {v.alive.HourAt(t):0.0} h, {v.alive.plan.site.Local(here)}, {at.stay.why}");
                break;
            }
        }
    }
}
