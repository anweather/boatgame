// The people of a great city at one hour for the ashore bench (#1790): the city's own town and crowd (TalkTowns, CityCrowd), told of its squares as play tells them, each person within Reach of an eye asked for as play asks (CityPeople) and drawn by CityFolkDressed.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class CityFolkStood
{
    public const float Reach = 120f;
    public static CityCrowd Crowd(int seed, int key, CityPlan plan, IslandShape shape, SquaresLaid squares, CityBlocks blocks)
    {
        var town = TalkTowns.From(seed, key, plan, Vector2.zero);
        TalkTowns.Land(town, shape);
        SquaresTold.To(town, squares?.known);
        var folk = new Folk(town);
        LandingWorkTold.To(folk, plan, shape);
        return new CityCrowd(folk);
    }

    public static float Feet(CityPlan plan, Vector2 at, float foot)
    {
        var (from, to) = CityPaving.QuayLine(plan);
        var along = to - from;
        float t = Mathf.Clamp01(Vector2.Dot(at - from, along) / Mathf.Max(1e-4f, along.sqrMagnitude));
        return (from + along * t - at).magnitude > CityPaving.QuayWide * 0.5f ? foot : Mathf.Max(foot, CityPaving.QuayDeck(0f));
    }

    public static string Counted(CityCrowd crowd, SquaresLaid squares, int day, float hour)
    {
        var said = new List<string>();
        var all = crowd.Everyone(day, hour).Where(f => f.Shown).ToList();
        foreach (var q in squares.squares)
        {
            var here = all.Where(f => (f.at - q.laid.site.at).magnitude < q.laid.site.radius + 3f).ToList();
            if (here.Count > 0) said.Add($"{q.laid.site.name}: {string.Join(", ", here.GroupBy(f => f.pose).Select(g => g.Count() + " " + g.Key))}");
        }
        return $"people out at {hour:0.0}: {all.Count}; {string.Join("; ", said)}";
    }

    static float Drawn(float a, float b, float u) => Mathf.Lerp(a, b, u);

    public static Stand StoodAbove(CityPlan plan, float hour, List<Vector3> eyes, KitPeople looks)
    {
        if (plan.above == null) return null;
        var all = new List<FolkAsked>();
        foreach (var f in new AboveFolk(plan.above).At(hour, 400.0))
        {
            if (eyes.All(e => (e - f.at).magnitude > Reach)) continue;
            all.Add(new FolkAsked { who = 1000000 + f.who, at = f.at + Vector3.up * 0.015f, heading = f.heading, pace = f.pace, tall = Drawn(1.55f, 1.84f, Seeded.Unit(1861, f.who, 20)), age = PersonAge.Grown, stance = f.pace <= 0f ? CityStance.Standing : f.carries ? CityStance.Carrying : CityStance.Walking, thing = f.carries ? hour is < 6f or > 18.5f ? CityActs.Lamp : "basket" : null });
        }
        return CityFolkDressed.Stood("People above", all, plan.theme.kit, looks, 400.0, eyes, new List<Vector3>());
    }

    public static Stand Stood(CityCrowd crowd, int day, float hour, List<Vector3> eyes, Func<Vector2, float> ground, KitPeople looks, List<Vector3> lamps)
    {
        var all = new List<FolkAsked>();
        foreach (var f in crowd.Everyone(day, hour))
        {
            if (!f.Shown || eyes.All(e => (new Vector2(e.x, e.z) - f.at).magnitude > Reach)) continue;
            var p = f.who;
            float u = p.U(900);
            all.Add(new FolkAsked
            {
                who = p.index, at = new Vector3(f.at.x, ground(f.at) + 0.015f, f.at.y), heading = f.heading.sqrMagnitude > 1e-6f ? f.heading : Vector2.up, pace = f.pace, stance = (CityStance)(int)f.pose, thing = f.thing, trade = p.trade, poor = p.home != null && p.home.poor,
                age = p.age == AgeBand.Child ? PersonAge.Child : p.age == AgeBand.Old ? PersonAge.Old : PersonAge.Grown, tall = p.age == AgeBand.Child ? Drawn(0.95f, 1.35f, u) : p.age == AgeBand.Old ? Drawn(1.5f, 1.72f, u) : Drawn(1.55f, 1.84f, u),
                bench = crowd.town.ground.benches.Concat(crowd.town.ground.tableBenches).Any(b => (b.at - f.at).magnitude < 1.2f),
            });
        }
        return CityFolkDressed.Stood("People", all, crowd.town.voice, looks, 400.0 + hour * 50.0, eyes, lamps);
    }
}
