// A strip a passage: each thing that comes into sight, sounds or changes on it with its minute, for a crew that sits and for one on its feet, and whether there is anything to choose about. What is counted is what the game draws and when: a shore's sign at its own kilometres and hours, an island's back as it rises, a whale of the roads as far as she is drawn, a trade ship, the weather's first signs, a turn of the wind, dawn and dusk, what lies half way, and with the new order what lies on the way. Near is true from when a thing is seen until it is abeam; the longest stretch with nothing near is what the brief's three minutes are held to.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

public readonly record struct Met(int sample, string sign, string what, string choice);

public sealed class Strip
{
    public PassageSailed p;
    public readonly List<Met> met = new();
    public bool[] near;

    double Clock(int k, bool sits) => (sits ? p.way[k].hurried : p.way[k].plain) / 60.0;

    public double Minutes(bool sits) => Clock(p.way.Count - 1, sits);

    public double At(Met m, bool sits) => Clock(m.sample, sits);

    public double LongestNothingNew(bool sits)
    {
        double longest = 0.0, last = 0.0;
        foreach (var m in met.OrderBy(m => m.sample))
        {
            longest = Math.Max(longest, At(m, sits) - last);
            last = At(m, sits);
        }
        return Math.Max(longest, Minutes(sits) - last);
    }

    public double LongestNothingNear(bool sits)
    {
        double longest = 0.0, last = 0.0;
        for (int k = 0; k < near.Length; k++)
        {
            if (near[k]) last = Clock(k, sits);
            else longest = Math.Max(longest, Clock(k, sits) - last);
        }
        return longest;
    }

    public (int from, int to) Emptiest(bool sits)
    {
        (int from, int to) most = (0, 0);
        int last = 0;
        for (int k = 0; k < near.Length; k++)
            if (near[k]) last = k;
            else if (Clock(k, sits) - Clock(last, sits) > Clock(most.to, sits) - Clock(most.from, sits)) most = (last, k);
        return most;
    }

    public double LongestNothingNearByDay(bool sits)
    {
        double longest = 0.0, last = 0.0;
        for (int k = 0; k < near.Length; k++)
        {
            if (near[k] || !SeaSeen.Day(p.way[k].hour)) last = Clock(k, sits);
            else longest = Math.Max(longest, Clock(k, sits) - last);
        }
        return longest;
    }

    public string Bar(double each)
    {
        int long_ = (int)Math.Ceiling(Minutes(true) / each);
        var bar = Enumerable.Repeat('.', long_).ToArray();
        for (int k = 0; k < near.Length; k++)
            if (near[k]) bar[Math.Min(long_ - 1, (int)(Clock(k, true) / each))] = '-';
        foreach (var m in met) bar[Math.Min(long_ - 1, (int)(At(m, true) / each))] = m.sign[0];
        return new string(bar);
    }
}

public sealed class SeaSeen
{
    public const float BirdsSeen = 750f, GullsSeen = 1100f, Heard = 220f, SurfHeard = 560f, LampSeen = 1900f, KeptFire = 5400f, TallSeen = 1300f, Abeam = 420f, ShipSeen = LaneMeetings.Meets, LandNear = 1500f, Eye = 2.5f;

    readonly int world;
    readonly PaceSettings pace;
    readonly KnownIsles isles;
    readonly WorldSites sites;
    readonly WhalesMet whales;
    readonly List<(KnownIsles.Isle isle, FarIsle far)> far = new();
    readonly SeaLaid laid;

    public SeaSeen(int world, string roads)
    {
        this.world = world;
        pace = PaceSettings.Default;
        isles = new KnownIsles(world, pace);
        (_, sites) = Passage.WorldOf(world);
        whales = WhalesMet.Read(roads, world);
        var home = World.HomeCentre;
        foreach (var i in isles.isles)
            if (i.placed != null && World.Distance(i.centre, home) < 45000f) far.Add((i, FarIsle.Of(i.placed, sites)));
        laid = SeaLaid.Of(isles, sites.lanes, WindBelts.For(world, pace), whales.OffARoad);
    }

    static string SignOf(SeaOnTheWay.Laid l) => l.order switch { LaidOrder.Gate or LaidOrder.Row => "R", LaidOrder.Seals => "L", LaidOrder.Shoal => "G", _ => "M" };

    static bool Tall(int world, SeaOnTheWay.Laid l) => l.what is LaidThing.Rock or LaidThing.Arch && SeaRockOf.Of(world, l).Tall;

    static string Says(SeaOnTheWay.Laid l) => l.order switch { LaidOrder.Gate => "two rocks" + (l.what == LaidThing.Seals ? ", seals on one" : ""), LaidOrder.Row => "a row of rocks" + (l.what == LaidThing.Seals ? ", seals on the last" : ""), LaidOrder.Seals => "seals on a rock", LaidOrder.Shoal => "gulls over a shoal", _ => "a mast standing out of the water" };

    static string Choice(SeaOnTheWay.Laid l) => l.order switch { LaidOrder.Gate => "between them or round?", LaidOrder.Row => "which side of the row?", LaidOrder.Seals => "close by, or leave them?", LaidOrder.Shoal => "up to them and fish?", _ => "stop and dive, or not?" };

    public static bool Day(float hour) => hour is >= 5.6f and < 18.7f;

    public Strip Of(PassageSailed p, bool ordered, bool lamps = true, bool fires = false)
    {
        var s = new Strip { p = p, near = new bool[p.way.Count] };
        long from = isles.isles.OrderBy(i => KnownIsles.FromShore(i, p.from)).First().key;
        Weather(s);
        LandAhead(s);
        Shores(s, from);
        Whales(s);
        Ships(s);
        if (p.thing != null && p.thing != HalfWay.Whale) Thing(s, p.thingAt, p.thing == HalfWay.Gulls ? GullsSeen : BirdsSeen, "H", p.thing, "go to it?", p.thing != HalfWay.Gulls);
        if (ordered)
            foreach (var l in laid.all)
                if (l.what == LaidThing.Fisher)
                {
                    if (lamps && p.way.Any(m => World.Distance(m.at, l.at) < LampSeen) && laid.Stands(l)) Lamp(s, l.at);
                }
                else if (l.birds && p.way.Any(m => World.Distance(m.at, l.at) < TallSeen) && laid.Stands(l)) Thing(s, l.at, l.what == LaidThing.Gulls ? GullsSeen : Tall(world, l) ? TallSeen : BirdsSeen, SignOf(l), Says(l), Choice(l), l.what != LaidThing.Gulls, l.what == LaidThing.Mast ? Heard : SurfHeard);
        if (fires) Fires(s, from);
        s.met.Sort((a, b) => a.sample.CompareTo(b.sample));
        return s;
    }

    static void Lamp(Strip s, Vector2 at)
    {
        var way = s.p.way;
        int closest = Enumerable.Range(0, way.Count).OrderBy(k => World.Distance(way[k].at, at)).First(), first = -1;
        for (int k = 0; k <= closest && first < 0; k++)
            if (FisherAtNight.Out(way[k].hour) && !Day(way[k].hour) && World.Distance(way[k].at, at) < LampSeen) first = k;
        if (first < 0) return;
        s.met.Add(new Met(first, "F", "a lamp on the water: a fisher at anchor", "up to it, and hail?"));
        for (int k = first; k <= closest; k++) s.near[k] = true;
    }

    void Fires(Strip s, long from)
    {
        if (!s.p.Homeward) return;
        var way = s.p.way;
        int first = Enumerable.Range(0, way.Count).FirstOrDefault(k => !Day(way[k].hour) && World.Distance(way[k].at, s.p.to) < KeptFire, -1);
        if (first < 0) return;
        s.met.Add(new Met(first, "f", "home's great lamp over the trees", "steer by it"));
        for (int k = first; k < way.Count; k++) s.near[k] |= !Day(way[k].hour);
    }

    static void Thing(Strip s, Vector2 at, float seen, string sign, string what, string choice, bool sounds, float heard = Heard)
    {
        var way = s.p.way;
        int closest = 0, first = -1;
        for (int k = 0; k < way.Count; k++)
            if (World.Distance(way[k].at, at) < World.Distance(way[closest].at, at)) closest = k;
        float least = World.Distance(way[closest].at, at);
        for (int k = 0; k <= closest && first < 0; k++)
        {
            float off = World.Distance(way[k].at, at);
            if (Day(way[k].hour) ? off < seen : sounds && off < heard) first = k;
        }
        if (first < 0) return;
        bool byEar = !Day(way[first].hour);
        s.met.Add(new Met(first, sign, (byEar ? "heard in the dark: " : "comes into sight: ") + what, choice));
        for (int k = first; k <= closest; k++) s.near[k] = true;
        if (closest - first > 6 && least < Abeam) s.met.Add(new Met(closest, sign, $"abeam, {least:0} m off: {what}", ""));
    }

    static void LandAhead(Strip s)
    {
        var way = s.p.way;
        bool was = false;
        for (int k = 0; k + 1 < way.Count; k++)
        {
            bool land = way[k].signs != Hurry.Why.Storm && way[k + 1].hurried - way[k].hurried > 0.9 * (way[k + 1].plain - way[k].plain);
            if (land) s.near[k] = true;
            if (land && !was && World.Distance(way[k].at, s.p.to) > LandNear) s.met.Add(new Met(k, "I", "land or a shoal close ahead", "which way round?"));
            was = land;
        }
    }

    static void Weather(Strip s)
    {
        var way = s.p.way;
        float level = way[0].level, wind = Passage.BearingOf(-way[0].wind);
        bool was = way[0].signs != Hurry.Why.None;
        for (int k = 1; k < way.Count; k++)
        {
            bool signs = way[k].signs != Hurry.Why.None;
            if (signs && !was) s.met.Add(new Met(k, "W", way[k].signs == Hurry.Why.Storm ? "a storm's first signs" : "weather coming", "through it, round it, or back?"));
            was = signs;
            if (signs) s.near[k] = true;
            float now = Passage.BearingOf(-way[k].wind);
            if (Hurry.WindTurned(level, wind, way[k].level, now))
            {
                s.met.Add(new Met(k, "w", $"the wind turns or changes: level {way[k].level:0.0} from {now:0}", ""));
                (level, wind) = (way[k].level, now);
            }
            if (Hurry.LightTurns(way[k - 1].hour, way[k].hour)) s.met.Add(new Met(k, "l", way[k].hour < 12f ? "dawn" : "dusk", ""));
        }
    }

    void Shores(Strip s, long from)
    {
        var way = s.p.way;
        foreach (var i in isles.isles)
        {
            float least = way.Min(m => KnownIsles.FromShore(i, m.at));
            if (least > 12000f || i.key == from) continue;
            foreach (var sign in isles.SignsOf(i.key))
            {
                bool Shown(int k) => KnownIsles.FromShore(i, way[k].at) < sign.km * 1000f && sign.Shows(way[k].hour);
                if (Shown(0)) continue;
                int first = Enumerable.Range(0, way.Count).FirstOrDefault(Shown, -1);
                if (first > 0) s.met.Add(new Met(first, "S", $"{sign.seen}{(i.key == s.p.isle ? " (where they go)" : "")}", ""));
            }
            if (i.key == s.p.isle)
                for (int k = 0; k < way.Count; k++) s.near[k] |= KnownIsles.FromShore(i, way[k].at) < LandNear;
            if (i.key == s.p.isle || i.key == from || least > LandNear) continue;
            int near = Enumerable.Range(0, way.Count).First(k => KnownIsles.FromShore(i, way[k].at) < LandNear), past = Enumerable.Range(0, way.Count).OrderBy(k => KnownIsles.FromShore(i, way[k].at)).First();
            if (near == 0) continue;
            s.met.Add(new Met(near, "I", $"an island close by ({i.biome})", "stop there? which side?"));
            for (int k = near; k <= past; k++) s.near[k] = true;
        }
        foreach (var (i, isle) in far)
        {
            if (i.key == from) continue;
            bool Up(int k) => Giveaways.Skyline.Shows(way[k].hour) && Outlook.Seen(isle, way[k].at, Eye, Giveaways.Skyline, Outlook.FairSee) != null;
            if (Up(0)) continue;
            int first = Enumerable.Range(0, way.Count).FirstOrDefault(Up, -1);
            if (first > 0 && Outlook.Seen(isle, way[0].at, Eye, Giveaways.Skyline, Outlook.FairSee) == null) s.met.Add(new Met(first, "S", $"an island's back comes up ({i.biome})", ""));
        }
    }

    void Whales(Strip s)
    {
        var known = new HashSet<long>();
        foreach (var (k, group, off) in whales.On(s.p))
        {
            if (!Day(s.p.way[k].hour) && off > Heard * 2f) continue;
            s.near[k] = true;
            if (known.Add(group)) s.met.Add(new Met(k, "B", "a whale blows", "follow her?"));
        }
    }

    void Ships(Strip s)
    {
        var way = s.p.way;
        var ships = new List<TraderPlace>();
        var known = new HashSet<(SeaLane, int)>();
        for (int k = 0; k < way.Count; k++)
        {
            sites.TradersNear(way[k].at, ShipSeen, way[k].world, ships);
            foreach (var t in ships)
            {
                if (t.docked) continue;
                s.near[k] = true;
                if (known.Add((t.lane, t.trader))) s.met.Add(new Met(k, "T", "a trade ship under way", "hail her? keep clear?"));
            }
        }
    }
}

public static class Strips
{
    const double Each = 0.25;

    static string N(double x) => x.ToString("0.0", CultureInfo.InvariantCulture);

    static double Middle(IEnumerable<double> all)
    {
        var s = all.OrderBy(x => x).ToList();
        return s.Count == 0 ? 0.0 : s[s.Count / 2];
    }

    public static void Print(string sailed, string roads, string into)
    {
        Directory.CreateDirectory(into);
        var worlds = Sailings.Read(sailed).GroupBy(p => p.world).AsParallel().AsOrdered().Select(g =>
        {
            var sea = new SeaSeen(g.Key, roads);
            return (world: g.Key, strips: g.Select(p => (before: sea.Of(p, false), after: sea.Of(p, true))).ToList());
        }).ToList();
        foreach (var (world, strips) in worlds) File.WriteAllLines(Path.Combine(into, $"world-{world}.txt"), Lines(world, strips));
        var all = worlds.SelectMany(w => w.strips).ToList();
        foreach (var (name, lamps, fires) in new[] { ("what is heard alone", false, false), ("and the fishers' lamps", true, false), ("and home's great lamp", true, true) })
        {
            var again = Sailings.Read(sailed).GroupBy(p => p.world).AsParallel().AsOrdered().SelectMany(g =>
            {
                var sea = new SeaSeen(g.Key, roads);
                return g.Select(p => sea.Of(p, true, lamps, fires)).ToList();
            }).ToList();
            foreach (bool sits in new[] { true, false }) Console.WriteLine($"{(sits ? "seated" : "afoot")}, {name}: middle {N(Middle(again.Select(a => a.LongestNothingNear(sits))))} worst {N(again.Max(a => a.LongestNothingNear(sits)))}, over three minutes {again.Count(a => a.LongestNothingNear(sits) > 3.0)}, over five {again.Count(a => a.LongestNothingNear(sits) > 5.0)} of {again.Count}; by day alone worst {N(again.Max(a => a.LongestNothingNearByDay(sits)))}");
        }
        foreach (var (name, some) in new[] { ("out", all.Where(x => !x.before.p.Homeward).ToList()), ("home", all.Where(x => x.before.p.Homeward).ToList()), ("all", all) })
            foreach (bool sits in new[] { true, false })
            {
                if (name == "all")
                    foreach (var x in some.OrderByDescending(x => x.after.LongestNothingNear(sits)).Take(16))
                    {
                        var (f, t) = x.after.Emptiest(sits);
                        var w = x.after.p.way;
                        Console.WriteLine($"  {x.after.p.world}-{x.after.p.crew} {x.after.p.number} {(x.after.p.Homeward ? "home" : "out")}: {N(x.after.LongestNothingNear(sits))} from {World.Distance(w[0].at, w[f].at):0} to {World.Distance(w[0].at, w[t].at):0} m of {World.Distance(x.after.p.from, x.after.p.to):0}, {w[f].hour:0.0} to {w[t].hour:0.0} o'clock, {w[f].speed:0.0} m/s");
                    }
                Console.WriteLine($"{name,-4} {(sits ? "seated" : "afoot ")} {some.Count} passages; nothing near, longest: before middle {N(Middle(some.Select(x => x.before.LongestNothingNear(sits))))} worst {N(some.Max(x => x.before.LongestNothingNear(sits)))}, after {N(Middle(some.Select(x => x.after.LongestNothingNear(sits))))} worst {N(some.Max(x => x.after.LongestNothingNear(sits)))}; nothing new: before {N(Middle(some.Select(x => x.before.LongestNothingNew(sits))))} worst {N(some.Max(x => x.before.LongestNothingNew(sits)))}, after {N(Middle(some.Select(x => x.after.LongestNothingNew(sits))))} worst {N(some.Max(x => x.after.LongestNothingNew(sits)))}; over 3 near: before {some.Count(x => x.before.LongestNothingNear(sits) > 3.0)} after {some.Count(x => x.after.LongestNothingNear(sits) > 3.0)}, by day alone before {some.Count(x => x.before.LongestNothingNearByDay(sits) > 3.0)} after {some.Count(x => x.after.LongestNothingNearByDay(sits) > 3.0)} worst {N(some.Max(x => x.after.LongestNothingNearByDay(sits)))}; choices a passage: before {N(some.Average(x => x.before.met.Count(m => m.choice.Length > 0)))} after {N(some.Average(x => x.after.met.Count(m => m.choice.Length > 0)))}");
            }
    }

    static IEnumerable<string> Lines(int world, List<(Strip before, Strip after)> strips)
    {
        yield return $"World {world}. One sign is a quarter of a minute for a crew that sits. . nothing near, - something near ahead, H half way to a shore told of, S a shore's sign, I an island close by, B a whale, T a trade ship, W weather coming, w the wind, l dawn or dusk; with the new order: R rocks, L seals, G gulls over a shoal, F a fisher's lamp, M a mast.";
        string crew = "";
        foreach (var (b, a) in strips)
        {
            var p = b.p;
            if (p.crew != crew) yield return $"\n## {(p.crew[0] == '1' ? "alone" : "two")}";
            crew = p.crew;
            yield return $"\n{p.number}. minute {p.played / 60.0:0}, {(p.Homeward ? "home" : "out")}, {World.Distance(p.from, p.to) / 1000f:0.0} km, {p.way[0].hour:00.0} to {p.way[^1].hour:00.0} o'clock: {N(b.Minutes(true))} min seated, {b.Minutes(false):0} on one's feet";
            yield return $"   before {b.Bar(Each)}  nothing near for {N(b.LongestNothingNear(true))} seated, {b.LongestNothingNear(false):0} afoot";
            yield return $"   after  {a.Bar(Each)}  nothing near for {N(a.LongestNothingNear(true))} seated, {a.LongestNothingNear(false):0} afoot";
            foreach (var m in a.met) yield return $"   {N(a.At(m, true)),5} {N(a.At(m, false)),5} {(b.met.Contains(m) ? " " : "+")} {m.what}{(m.choice.Length > 0 ? " -> " + m.choice : "")}";
        }
    }
}
