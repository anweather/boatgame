// The last boat's evening (-last-boat) played by every kind of crew (BoatCrew): `first-hour <world> boat` says how each went and tells three of them from moment to moment; `first-hour <world> boats` a line a world for the first twenty; `first-hour <world> boat-at <kind> <words of the moment> <seconds after> <file>` writes one moment for the kit bench; `first-hour <world> boat-shore` the shore, the reef and the houses as numbers for the page to try the rule on (tools/last-boat-page); `first-hour <world> slow` plays the hens and the boat by people two, three and four times as slow, with the night that waits and without, under the slow sun as the game has it.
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
        return FormattableString.Invariant($"{(double.IsNaN(c.Ended) ? "not in" : $"in after {(c.Ended - c.Began) / 60.0:0.0} min")}{(c.Helped ? "" : ", by daylight")}, {c.Noes} times to the reef, {c.Turned} turned back, longest quiet {gaps:0} s, {c.Letters} letters, the night waited {c.night.Waited / 60f:0.0} min");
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

    public static IEnumerable<string> Worlds() => Enumerable.Range(1, 20).AsParallel().AsOrdered().Select(w =>
    {
        if (Played(w, BoatKind.Two) is not { } two) return $"{w,2} no good way in";
        var one = Played(w, BoatKind.Alone);
        var h = two.Home;
        return FormattableString.Invariant($"{w,2} reef {h.water.reef:0} m, lamp from the fire {(h.lampAt - h.alive.middle).magnitude:0} m, she shows {(h.showsAt is { } s ? $"{(s - h.lampAt).magnitude:0} m behind" : "nothing")}; two: {Line(two)}; alone: {Line(one)}");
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
        var canoe = crew.Home.Afloat(world, 0f, 0f, out float facing);
        var her = crew.Home.alive.life.Now(crew.Home.alive.life.people[HomeCast.Zer], t);
        yield return FormattableString.Invariant($"his lamp {crew.Home.HisLamp(world, canoe, facing)}, she {(her.walks ? "walks" : her.stay?.post?.place)} at {her.at}");
        yield return FormattableString.Invariant($"low lamp {crew.Home.LampAt} stands {crew.Home.LampStands(world, t)}, theirs {crew.Lamp}, player {crew.At}, seaward {crew.Home.water.home.Seaward}, reef {crew.Home.water.reef:0}, landing {crew.Home.water.landing}");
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
        return $"{{\"world\":{seed},\"step\":{N(ShoreStep)},\"wide\":{wide},\"deep\":{deep},\"left\":{N(-ShoreWide)},\"back\":{N(-ShoreBack)},\"far\":{P(In(water.home.far))},\"gap\":[0,{N(water.reef)}],\"lamp\":{P(In(home.lampAt))},\"stands\":{P(In(home.stands))},\"shows\":{(home.showsAt is { } s ? P(In(s)) : "null")},\"fire\":{P(In(plan.site.middle))},\"huts\":[{string.Join(",", huts)}],\"heights\":[{string.Join(",", heights)}]}}";
    }
}
