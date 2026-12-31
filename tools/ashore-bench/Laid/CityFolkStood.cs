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

    public static Stand Stood(CityCrowd crowd, int day, float hour, List<Vector3> eyes, Func<Vector2, float> ground, KitPeople looks, List<Vector3> lamps, Func<IReadOnlyList<(Vector2 at, Vector2 facing)>, RainFound> covers = null)
    {
        var sky = CityFolkDressed.Rains ? Rainy(hour) : null;
        List<FolkAsked> Asked(float at, bool still, Func<Vector2, float> foot) => crowd.Everyone(day, at, sky).Where(f => f.Shown && (!still || f.pose is not (CrowdPose.Walking or CrowdPose.Carrying))).Select(f => One(crowd, f, foot)).ToList();
        var cuts = CommandLine.Has(CityFolkDressed.Flag) ? CityFolkDressed.Cut(crowd.town.voice, Enumerable.Range(0, 31).Select(k => Asked(6f + k * 0.5f, true, _ => 0f))) : null;
        Console.WriteLine($"{(sky != null ? "in the rain" : "in fair weather")}: {crowd.Everyone(day, hour, sky).Count(f => f.Shown)} out, {crowd.Everyone(day, hour).Count(f => f.Shown)} on a fair day; walking at {crowd.Everyone(day, hour, sky).Where(f => f.Shown && f.pace > 0.05f).Select(f => f.pace).DefaultIfEmpty(0f).Average():0.00} m/s, {crowd.Everyone(day, hour).Where(f => f.Shown && f.pace > 0.05f).Select(f => f.pace).DefaultIfEmpty(0f).Average():0.00} on a fair day");
        double world = 400.0 + hour * 50.0;
        float HourAt(double w) => hour + (float)(w - world) / crowd.SecondsAnHour;
        UnderCover under = null;
        RainFound shower = null;
        double from = world - (CityFolkDressed.Shower ?? 0f), until = CityFolkDressed.ShowerEnds is { } ends ? from + ends : double.PositiveInfinity;
        if (CityFolkDressed.Shower is >= 0f && covers != null)
        {
            var clock = System.Diagnostics.Stopwatch.StartNew();
            var found = covers(UnderCover.Stalls(crowd));
            var dry = found.spots;
            shower = found.Where(UnderCover.Kept(crowd, crowd.Everyone(day, HourAt(from), sky)));
            Console.WriteLine($"cloths: {found.cloths.Count} of {UnderCover.Stalls(crowd).Count} stalls have goods to cover, {shower.cloths.Count} are kept");
            double looked = clock.Elapsed.TotalSeconds;
            under = UnderCover.Settle(crowd, dry, from, (p, w) => crowd.Of(p, day, HourAt(w), sky));
            Console.WriteLine($"a shower: {dry.Count} dry places in {dry.Select(d => d.bay).Distinct().Count()} bays, found in {looked:0.0} s; {under.Count} of {under.idle} idle people go under ({under.soonGone} soon on their way, {under.noneNear} with nothing free near, {under.noWay} with no way, {under.risen} get up from their seats), {under.joined} of {under.passers} passers-by stop with them, settled in {clock.Elapsed.TotalSeconds - looked:0.0} s");
            var waits = under.Ways.Values.Where(v => !v.open).Select(v => v.path[^1]).ToList();
            Console.WriteLine($"with somebody within {UnderCover.Beside} m: {waits.Count(w => waits.Count(o => (o - w).magnitude < UnderCover.Beside) > 1)} of {waits.Count} who wait");
            Console.WriteLine("waiting by: " + string.Join(", ", under.Ways.Values.Where(v => !v.open).GroupBy(v => dry.First(d => d.at == v.path[^1]).bay).GroupBy(b => b.Count()).OrderBy(g => g.Key).Select(g => $"{g.Count()} times {g.Key}")));
            Console.WriteLine("eyes on them: " + string.Join(", ", under.Ways.Values.Where(v => !v.open).GroupBy(v => dry.First(d => d.at == v.path[^1]).bay).OrderByDescending(b => b.Count()).Take(8).Select(b => (n: b.Count(), at: b.Aggregate(Vector2.zero, (t, v) => t + v.path[^1]) / b.Count(), b.First().facing)).Select(b => FormattableString.Invariant($"{b.at.x + b.facing.x * 4.6f + b.facing.y:0.0}:{b.at.y + b.facing.y * 4.6f - b.facing.x:0.0}:1.6>{b.at.x:0.0}:{b.at.y:0.0}:1.15 ({b.n})"))));
            if (eyes.Count > 0) Console.WriteLine("where they wait: " + string.Join(", ", under.Ways.Values.Select(w => w.path[w.path.Count - 1]).OrderBy(p => eyes.Min(e => (new Vector2(e.x, e.z) - p).magnitude)).Take(12).Select(p => FormattableString.Invariant($"{p.x:0.0}:{p.y:0.0}"))));
        }
        List<FolkAsked> Moment(double w)
        {
            var all = new List<FolkAsked>();
            foreach (var g in crowd.Everyone(day, HourAt(w), sky))
            {
                var f = g;
                if (!f.Shown || eyes.All(e => (new Vector2(e.x, e.z) - f.at).magnitude > Reach)) continue;
                var stage = under?.Now(ref f, w, until) ?? RainStage.None;
                var one = One(crowd, f, ground);
                (one.under, one.dashes) = (stage == RainStage.Waits, stage == RainStage.Runs);
                if (stage != RainStage.None) one.bench = false;
                if (one.stance == CityStance.Keeping && shower?.Before(f.at) is { } cloth && StallCloth.Moves(cloth.Share(w, from, until))) (one.keeps, one.act) = (true, ActsInRain.On(RainDeed.Spreads));
                if (cuts != null && cuts.TryGetValue(one.who, out var cut)) one.cut = cut;
                all.Add(one);
            }
            return all;
        }
        return CityFolkDressed.Stood("People", Moment(world), crowd.town.voice, looks, world, eyes, lamps, Moment, shower?.cloths.Select(c => (c, c.Share(world, from, until))));
    }

    static DaySky Rainy(float hour)
    {
        var sky = DaySky.Fair();
        for (int h = Mathf.Max(0, (int)hour - 1); h <= (int)hour + 1; h++) sky.signs[h] = TalkSign.Rain;
        return sky;
    }

    static FolkAsked One(CityCrowd crowd, CrowdFigure f, Func<Vector2, float> ground)
    {
        var p = f.who;
        float u = p.U(900);
        var heading = f.heading.sqrMagnitude > 1e-6f ? f.heading : Vector2.up;
        return new FolkAsked
        {
            who = p.index, at = new Vector3(f.at.x, ground(f.at) + 0.015f, f.at.y), heading = heading, pace = f.pace, stance = (CityStance)(int)f.pose, thing = f.thing, trade = p.trade, poor = p.home != null && p.home.poor,
            age = p.age == AgeBand.Child ? PersonAge.Child : p.age == AgeBand.Old ? PersonAge.Old : PersonAge.Grown, tall = p.age == AgeBand.Child ? Drawn(0.95f, 1.35f, u) : p.age == AgeBand.Old ? Drawn(1.5f, 1.72f, u) : Drawn(1.55f, 1.84f, u),
            bench = crowd.town.ground.benches.Concat(crowd.town.ground.tableBenches).Any(b => (b.at - f.at).magnitude < 1.2f), cramped = f.pose == CrowdPose.AtWork && !crowd.Free(f.at + heading.normalized * 0.8f),
        };
    }
}
