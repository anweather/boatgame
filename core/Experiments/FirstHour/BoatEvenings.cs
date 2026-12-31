// The last boat's evening (-last-boat) played by every kind of crew (BoatCrew): `first-hour <world> boat` says how each went and tells three of them from moment to moment; `first-hour <first> boats <last>` a line a world; `first-hour <first> boat-seen <last>` how much of the good way in a lamp is seen from, with the palms and without; `first-hour <world> boat-at <kind> <words of the moment> <seconds after> <file>` writes one moment for the kit bench; `first-hour <world> boat-lamps <file>` the two lamps of such a moment as the bench's words; `first-hour <world> boat-shore` the shore, the reef and the houses as numbers for the page to try the rule on (tools/last-boat-page); `first-hour <world> slow` plays the hens and the boat by people two, three and four times as slow, with the night that waits and without, under the slow sun as the game has it.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class BoatEvenings
{
    public const float From = 19.5f;
    public const int Day = 1;
    const double Clock0 = 50000.0;

    public static BoatCrew Played(int seed, BoatKind kind, float slow = 1f, bool waits = true, Func<BoatCrew, double, float, bool> stops = null)
    {
        var alive = Evenings.Village(seed, Day);
        var home = LastBoatHome.Of(alive, new LastBoatSaid());
        if (home == null) return null;
        var crew = new BoatCrew(home, kind, seed, slow);
        double world = Clock0, daySeconds = 24.0 * alive.secondsAnHour;
        float t = alive.SecondsAt(From);
        int day = Day;
        while (day == Day || t < alive.SecondsAt(9f))
        {
            float held = waits ? crew.night.Step(LastBoat.Tick, alive.HourAt(t), crew.Home.rule.said.Out && crew.Home.Near(crew.At), daySeconds) : 0f;
            crew.Home.rule.Waits(held);
            world += LastBoat.Tick;
            t += LastBoat.Tick - held;
            if (t >= 24f * alive.secondsAnHour)
            {
                t -= 24f * alive.secondsAnHour;
                alive = Evenings.Village(seed, ++day);
                crew.Midnight(LastBoatHome.Of(alive, LastBoatSaid.Read(crew.Home.rule.said.Text), crew.Home.water));
            }
            crew.Steps(world, t, day);
            if (stops != null && stops(crew, world, t) || !double.IsNaN(crew.Ended) && world - crew.Ended > 40.0) break;
        }
        return crew;
    }

    static string Line(BoatCrew c)
    {
        var gaps = c.moments.Zip(c.moments.Skip(1), (a, b) => b - a).DefaultIfEmpty(0.0).Max();
        return FormattableString.Invariant($"{(double.IsNaN(c.Ended) ? "not in" : $"in after {(c.Ended - c.Began) / 60.0:0.0} min")}{(c.Helped ? "" : ", by daylight")}, {c.Noes} times to the reef, {c.Turned} turned back, longest quiet {gaps:0} s, {c.Letters} letters, the night waited {-c.night.Behind * c.Home.alive.secondsAnHour / 60f:0.0} min");
    }

    public static IEnumerable<string> Of(int seed)
    {
        var played = ((BoatKind[])Enum.GetValues(typeof(BoatKind))).AsParallel().AsOrdered().Select(k => (k, crew: Played(seed, k))).ToList();
        foreach (var (k, c) in played)
        {
            if (c == null) { yield return "no good way in here"; yield break; }
            yield return $"{k,-8} {Line(c)}";
        }
        foreach (var (k, c) in played.Where(p => p.k is BoatKind.Two or BoatKind.Clumsy or BoatKind.Alone))
        {
            yield return $"## {k}";
            foreach (string line in c.book) yield return line;
        }
    }

    public static IEnumerable<string> Worlds(int from = 1, int to = 20) => Enumerable.Range(from, to - from + 1).AsParallel().AsOrdered().Select(w =>
    {
        if (Played(w, BoatKind.Two) is not { } two) return $"{w,2} no good way in";
        var one = Played(w, BoatKind.Alone);
        var h = two.Home;
        return FormattableString.Invariant($"{w,2} reef {h.water.reef:0} m, lamp from the fire {(h.lampAt - h.alive.middle).magnitude:0} m, she shows {(h.showsAt is { } s ? $"{(s - h.lampAt).magnitude:0} m behind" : "nothing")}; two: {Line(two)}; alone: {Line(one)}");
    });

    public static IEnumerable<string> Seen(int from, int to) => Enumerable.Range(from, to - from + 1).AsParallel().AsOrdered().Select(w =>
    {
        var plan = HomeVillageLaid.PlanOf(IslandPlan.Home(w));
        if (LastBoatHome.WaterOf(plan) is not { } water) return $"{w,3} no good way in";
        var bare = new LastBoatWater(water.home, water.Place(water.reef, 0f), water.height, p => plan.huts.Exists(h => h.Outside(p) < 0f));
        var low = water.home.near + new Vector2(water.home.Seaward.y, -water.home.Seaward.x) * LastBoatHome.LampBeside;
        var row = Enumerable.Range(0, (int)((LastBoatWater.OutBeyond + LastBoatWater.InsideBy) / 2f) + 1).Select(k => of(k)).ToList();
        Vector2 of(int k) => water.Place(water.outside - 2f * k, 0f);
        int Seen(LastBoatWater by, Vector2 lamp, float up) => row.Count(eye => by.Sees(eye, lamp, by.height(lamp) + up));
        var places = Enumerable.Range(0, 75).Select(k => water.home.At(-18f - 2f * (k / 5)) + new Vector2(water.home.Seaward.y, -water.home.Seaward.x) * (k % 5 - 2) * 0.5f).Where(p => water.height(p) > 0.8f && !plan.huts.Exists(h => h.Outside(p) < 0.6f)).ToList();
        string Whole(LastBoatWater by) => $"{places.Count(p => by.Sees(row[0], p, by.height(p) + BoatCrew.StandsHigh))} from where he waits, {places.Count(p => Seen(by, p, BoatCrew.StandsHigh) == row.Count)} all the way";
        return FormattableString.Invariant($"{w,3} {water.palms.Count,3} palms near; her lamp {Seen(bare, low, LastBoatHome.StakeHigh)} and with palms {Seen(water, low, LastBoatHome.StakeHigh)} of {row.Count}; of {places.Count} places for a second lamp {Whole(bare)}; with palms {Whole(water)}");
    });

    public static IEnumerable<string> At(int seed, BoatKind kind, string moment, float after, string file)
    {
        double until = double.PositiveInfinity, world = 0.0;
        float t = 0f;
        var crew = Played(seed, kind, 1f, true, (c, w, now) =>
        {
            (world, t) = (w, now);
            if (double.IsPositiveInfinity(until) && c.book.Any(l => l.Contains(moment))) until = w + after;
            return w >= until;
        });
        var said = crew.Home.rule.said;
        var at = said.At(world);
        File.WriteAllLines(file, new[] { FormattableString.Invariant($"{world:0.00}"), said.Text, FormattableString.Invariant($"{crew.Lamp.x:0.00} {crew.Lamp.y:0.00} {(crew.Carried ? 1 : 0)} {crew.At.x:0.00} {crew.At.y:0.00}") });
        yield return FormattableString.Invariant($"hour {crew.Home.alive.HourAt(t):0.000}, he {said.does} at {at} facing {said.Facing(world) * Mathf.Rad2Deg:0}, light up {LastBoatSigns.Lifted(said, world):0.00} aside {LastBoatSigns.Swing(said, world):0.00}");
        var canoe = crew.Home.Rides(world, 0f, 0f);
        var her = crew.Home.alive.life.Now(crew.Home.alive.life.people[HomeCast.Zer], t);
        yield return FormattableString.Invariant($"his lamp {crew.Home.HisLamp(world, canoe)}, she {(her.walks ? "walks" : her.stay?.post?.place)} at {her.at}");
        yield return FormattableString.Invariant($"low lamp {crew.Home.LampAt} stands {crew.Home.LampStands(world, t)}, theirs {crew.Lamp}, player {crew.At}, seaward {crew.Home.water.home.Seaward}, reef {crew.Home.water.reef:0}, landing {crew.Home.water.landing}");
    }

    public static string Lamps(int seed, string file)
    {
        var told = File.ReadAllLines(file);
        double world = double.Parse(told[0], System.Globalization.CultureInfo.InvariantCulture);
        var said = LastBoatSaid.Read(told[1]);
        said.day = Day;
        var home = LastBoatHome.Of(Evenings.Village(seed, Day), said);
        var canoe = home.Rides(world, 0f, 0f);
        Vector3 his = home.HisLamp(world, canoe), hers = home.LampAt;
        return FormattableString.Invariant($"lamp:{his.x:0.00}:{his.y:0.00}:{his.z:0.00}+lamp:{hers.x:0.00}:{hers.y:0.00}:{hers.z:0.00} canoe {canoe.at.x:0.00} {canoe.at.z:0.00}");
    }

    public static IEnumerable<string> Slow(int seed)
    {
        SlowSun.Use(new SlowSun(SlowSun.Asked));
        var asked = new[] { 1f, 2f, 3f, 4f }.SelectMany(s => new[] { false, true }.SelectMany(w => new[] { 0, 1, 2, 3 }.Select(k => (s, w, k)))).ToList();
        return asked.AsParallel().AsOrdered().Select(a =>
        {
            if (a.k < 2)
            {
                var h = Evenings.Played(seed, a.k == 0 ? EveningKind.Clumsy : EveningKind.Alone, Evenings.From, a.s, a.w);
                return FormattableString.Invariant($"hens, {(a.k == 0 ? "clumsy pair" : "alone"),-11} {a.s:0} times as slow, the night {(a.w ? "waits" : "goes on")}: {h.Brought} by hand, {h.Took / 60.0:0.0} min");
            }
            var c = Played(seed, a.k == 2 ? BoatKind.Clumsy : BoatKind.Alone, a.s, a.w);
            return c == null ? "no boat" : FormattableString.Invariant($"boat, {(a.k == 2 ? "clumsy pair" : "alone"),-11} {a.s:0} times as slow, the night {(a.w ? "waits" : "goes on")}: {Line(c)}");
        });
    }

    public const float ShoreStep = 2.5f, ShoreWide = 95f, ShoreBack = 60f, ShoreOut = 75f;

    public static string Shore(int seed)
    {
        var plan = Evenings.Village(seed, Day).plan;
        var water = LastBoatHome.WaterOf(plan);
        var home = LastBoatHome.Of(Evenings.Village(seed, Day), new LastBoatSaid(), water);
        Vector2 In(Vector2 p) => new(water.Aside(p), water.Seaward(p));
        string N(float v) => v.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture);
        string P(Vector2 p) => $"[{N(p.x)},{N(p.y)}]";
        int wide = Mathf.RoundToInt(ShoreWide * 2f / ShoreStep) + 1, deep = Mathf.RoundToInt((ShoreBack + water.reef + ShoreOut) / ShoreStep) + 1;
        var heights = new List<string>();
        for (int v = 0; v < deep; v++)
            for (int u = 0; u < wide; u++) heights.Add(Mathf.RoundToInt(Mathf.Max(-9f, water.height(water.Place(v * ShoreStep - ShoreBack, u * ShoreStep - ShoreWide))) * 10f).ToString(System.Globalization.CultureInfo.InvariantCulture));
        var huts = plan.huts.Where(h => In(h.at) is var p && Mathf.Abs(p.x) < ShoreWide && p.y > -ShoreBack).Select(h =>
        {
            var front = In(h.at + h.Front) - In(h.at);
            return $"{{\"at\":{P(In(h.at))},\"front\":{P(front)},\"wide\":{N(h.wide)},\"deep\":{N(h.deep)}}}";
        });
        var palms = water.palms.Where(p => In(p.foot) is var at && Mathf.Abs(at.x) < ShoreWide && at.y > -ShoreBack).Select(p => $"{{\"foot\":{P(In(p.foot))},\"leans\":{P(In(p.foot + p.leans) - In(p.foot))},\"ground\":{N(p.ground)},\"high\":{N(p.high)},\"crown\":{N(p.crown)}}}");
        return $"{{\"world\":{seed},\"step\":{N(ShoreStep)},\"wide\":{wide},\"deep\":{deep},\"left\":{N(-ShoreWide)},\"back\":{N(-ShoreBack)},\"far\":{P(In(water.home.far))},\"gap\":[0,{N(water.reef)}],\"lamp\":{P(In(home.lampAt))},\"stands\":{P(In(home.stands))},\"shows\":{(home.showsAt is { } s ? P(In(s)) : "null")},\"fire\":{P(In(plan.site.middle))},\"huts\":[{string.Join(",", huts)}],\"palms\":[{string.Join(",", palms)}],\"heights\":[{string.Join(",", heights)}]}}";
    }
}
