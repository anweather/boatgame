// The people's tool line (K31): `people <seed> [folder] [theme]` lays the seed's great city of the theme (the chalk city by default), makes its people and their days on a day of the world under that day's own sky, with the city's stock in the closed economy after a few days alone, and writes its stock, its chest and prices, the asks its people's needs make each day of a week, one household's day hour by hour with their reasons, the people in each zone at dawn, noon, dusk and midnight, the market's crowd through the day, three asks with who asked, why and where their day puts them, the first stormy day's fishers, and what it costs; into <folder>/day-seed<seed>.md.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

public static class PeopleTool
{
    public const int FirstDay = 3, StockDays = 4, SearchDays = 60, MarketMetres = 30, Repeats = 500;

    public static DaySky Sky(int seed, Vector2 centre, int day, TalkSettings s)
    {
        var sky = new DaySky();
        for (int h = 0; h < 24; h++) sky.signs[h] = TalkTowns.SignAt(seed, centre, s.TimeOf(day, h + 0.5f), s);
        return sky;
    }

    static double Ms(Action work)
    {
        var self = Process.GetCurrentProcess();
        var before = self.TotalProcessorTime;
        work();
        self.Refresh();
        return (self.TotalProcessorTime - before).TotalMilliseconds;
    }

    public static string ZoneOf(DayPart part)
    {
        if (part.Walking) return "walking the streets";
        if (part.spot != null) return part.spot.zone == TalkZone.None ? "elsewhere" : part.spot.zone.ToString();
        return part.doing == Doing.Play || part.doing == Doing.Errand || part.doing == Doing.Gather || part.doing == Doing.Work ? "out in the street" : "Dwelling";
    }

    public static string Place(Folk f, Person p, DayPart part)
    {
        if (part.Walking) return $"walking to {Where(f, p, part.toward, part.spot)}";
        return Where(f, p, part.doing, part.spot);
    }

    static string Where(Folk f, Person p, Doing doing, TalkSpot spot)
    {
        if (spot != null) return spot.TalkSaid(f.town.CityVoice);
        return doing switch
        {
            Doing.Play or Doing.Errand or Doing.Gather or Doing.Work => "the street by the house",
            Doing.Visit => "a neighbour's door",
            _ => "home",
        };
    }

    public static void Run(int seed, string folder, string theme)
    {
        var s = TalkSettings.Default;
        TalkTool.Walk w = null;
        double planMs = Ms(() => w = TalkTool.City(seed, theme, s));
        if (w == null)
        {
            Console.WriteLine($"seed {seed} has no {theme} city");
            return;
        }
        var town = w.town;
        var biome = w.island.recipe.biome;
        var economy = new Economy(seed);
        var stock = economy.Add(new Settlement(town.place, SettlementKind.City, town.people, biome.goods, biome.fish));
        for (int d = 0; d < StockDays; d++) economy.Day();
        var c0 = CityDays.Of(town.voice);
        int Day = FirstDay, rainDay = -1, best = int.MaxValue, wettest = 0;
        DaySky sky = null, rainy = null;
        for (int d = FirstDay; d < FirstDay + SearchDays; d++)
        {
            var k = Sky(seed, w.centre, d, s);
            int foul = Enumerable.Range((int)c0.wake, (int)(c0.duskTo - c0.wake)).Count(h => k.signs[h] != TalkSign.Fair && k.signs[h] != TalkSign.Calm);
            int wetMarket = c0.market.Sum(m => Enumerable.Range((int)m.from, System.Math.Max(1, (int)(m.to - m.from))).Count(h => k.signs[h] == TalkSign.Rain));
            if (foul < best)
            {
                best = foul;
                sky = k;
                Day = d;
            }
            if (wetMarket > wettest)
            {
                wettest = wetMarket;
                rainy = k;
                rainDay = d;
            }
        }
        sky ??= Sky(seed, w.centre, FirstDay, s);
        bool madeRain = rainy == null;
        if (madeRain)
        {
            rainy = new DaySky();
            for (int h = 0; h < 24; h++) rainy.signs[h] = sky.signs[h];
            foreach (var m in c0.market)
                for (int h = (int)m.from; h < (int)System.Math.Ceiling(m.to); h++) rainy.signs[h] = TalkSign.Rain;
            rainDay = Day;
        }

        Folk folk = null;
        double folkMs = Ms(() => folk = new Folk(town, null, s, new TownRoutes(new StreetGraph(town, s))));
        var c = folk.customs;
        var first = folk.people.First(p => p.work != null && !p.keeper && p.age == AgeBand.Grown);
        var cold = new Folk(town, null, s, new TownRoutes(folk.routes.graph));
        PersonDay firstDay = null;
        double oneColdMs = Ms(() => firstDay = cold.Day(cold.people[first.index], Day, DaySky.Fair(), stock));
        int treesAfterOne = cold.routes.Trees;
        double allMs = Ms(() =>
        {
            foreach (var p in folk.people) folk.Day(p, Day, sky, stock);
        });
        int trees = folk.routes.Trees;
        double momentMs = Ms(() =>
        {
            for (int r = 0; r < Repeats; r++) folk.Whereabouts(Day, 10f + r * 0.01f, sky, stock);
        }) / Repeats;
        double nearMs = Ms(() =>
        {
            for (int r = 0; r < Repeats; r++) folk.Near(town.Spot(TalkSpotKind.Market).at, 40f, Day, 10f + r * 0.01f, sky, stock);
        }) / Repeats;
        int dayRepeats = 2000;
        double oneWarmMs = Ms(() =>
        {
            for (int r = 0; r < dayRepeats; r++) DayPlanner.Make(folk, folk.people[(r * 37) % folk.people.Count], Day, sky, stock);
        }) / dayRepeats;

        var o = new StringBuilder();
        o.AppendLine($"# The people of {town.name}, {CityVoice.Of(town.voice)?.name ?? theme}: their days (K31)");
        o.AppendLine();
        o.AppendLine($"Written by `dotnet run --project core/Islands -c Release -- people {seed} {folder} {theme}`. Seed {seed}, game day {Day} (a game day is 20 minutes of play, an hour of it 50 s), the city's own sky that day by the hour, its stock in the closed economy after {StockDays} days alone (no trade ship). {folk.people.Count} people in {folk.Households} homes.");
        o.AppendLine();
        o.AppendLine("The sky by the hour: " + string.Join(" ", Enumerable.Range(0, 24).Select(h => $"{h}:{sky.signs[h]}")));
        o.AppendLine();
        var short_ = Market.Wants.Select(x => x.good).Concat(stock.crops).Concat(stock.fish).Distinct().Select(g => $"{g} {stock.Stock(g)} of a week's {Market.NeedAWeek(stock, g)}");
        o.AppendLine("The stock: " + string.Join("; ", short_) + ".");
        o.AppendLine();
        o.AppendLine($"The chest: {stock.chest.coins} coins. The prices (what the next unit costs): " + string.Join("; ", Market.Wants.Select(x => x.good).Concat(stock.crops).Concat(stock.fish).Distinct().Select(g => $"{g} {Market.AsksFor(stock, g)}")) + ".");
        o.AppendLine();
        o.AppendLine($"The asks from people's own needs a day, days {Day} to {Day + 6} under a fair sky: " + string.Join(", ", Enumerable.Range(Day, 7).Select(d => folk.Asks(d, DaySky.Fair(), stock).Count)) + ".");
        o.AppendLine();

        int hh = PickHousehold(folk);
        var members = folk.Household(hh);
        o.AppendLine($"## One household's day: {town.homes[hh].quarter}, {town.homes[hh].street}");
        o.AppendLine();
        foreach (var p in members)
        {
            var d = folk.Day(p, Day, sky, stock);
            o.AppendLine($"- **{p.name}**, {p.age.ToString().ToLowerInvariant()}, {p.trade}{(p.work != null ? $" at {p.work.TalkSaid(town.CityVoice)} ({p.work.zone})" : "")}; kin {string.Join(", ", p.kin.Select(k => k.name))}; friends {string.Join(", ", p.friends.Select(k => $"{k.name} ({k.trade})"))}; cares about {string.Join(", ", p.cares)}{(p.owedBy != null ? $"; owed {Coins.Say(p.owed)} by {p.owedBy.name}" : "")}{(d.needs.Count > 0 ? "; needs: " + string.Join(", ", d.needs) : "")}; walks {d.WalkMetres:0} m, asleep {d.Hours(Doing.Asleep):0.#} h");
        }
        o.AppendLine();
        o.AppendLine("| Hour | " + string.Join(" | ", members.Select(p => p.name)) + " |");
        o.AppendLine("|---|" + string.Join("", members.Select(_ => "---|")));
        for (int h = 0; h < 24; h++)
        {
            float at = h + 0.5f;
            var cells = members.Select(p =>
            {
                var d = folk.Day(p, Day, sky, stock);
                var part = d.PartAt(at);
                return $"{Place(folk, p, part)}: \"{folk.ReasonOf(p, part, Day)}\"".Replace("|", "/");
            });
            o.AppendLine($"| {h}:30 | " + string.Join(" | ", cells) + " |");
        }
        o.AppendLine();
        o.AppendLine("Each part of the first member's day, from and to, in game hours:");
        o.AppendLine();
        foreach (var part in folk.Day(members[0], Day, sky, stock).parts)
            o.AppendLine($"- {part.from:0.00} to {part.to:0.00}: {part.doing}{(part.Walking ? $" to {part.toward}, {part.Metres:0} m by the streets" : "")} at {Place(folk, members[0], part)}: \"{folk.ReasonOf(members[0], part, Day)}\"");
        o.AppendLine();

        o.AppendLine("## The people in each zone");
        o.AppendLine();
        var moments = new[] { ("dawn", c.wake + 0.5f), ("noon", 12f), ("dusk", c.duskFrom + 0.5f), ("midnight", 0f) };
        var zones = new[] { "Dwelling", "Waterfront", "Market", "Craft", "Civic", "Store", "Garden", "out in the street", "walking the streets" };
        o.AppendLine("| Zone | " + string.Join(" | ", moments.Select(m => $"{m.Item1} ({m.Item2:0.#}h)")) + " |");
        o.AppendLine("|---|" + string.Join("", moments.Select(_ => "---:|")));
        var counts = moments.Select(m => folk.people.Select(p => ZoneOf(folk.Day(p, Day, sky, stock).PartAt(m.Item2))).GroupBy(z => z).ToDictionary(g => g.Key, g => g.Count())).ToList();
        foreach (var z in zones.Concat(counts.SelectMany(x => x.Keys)).Distinct())
            o.AppendLine($"| {z} | " + string.Join(" | ", counts.Select(x => x.TryGetValue(z, out var n) ? n.ToString() : "0")) + " |");
        o.AppendLine();
        var asleep = moments.Select(m => folk.people.Count(p => folk.Day(p, Day, sky, stock).DoingAt(m.Item2) == Doing.Asleep)).ToList();
        o.AppendLine("Asleep: " + string.Join(", ", moments.Select((m, k) => $"{asleep[k]} at {m.Item1}")) + ".");
        o.AppendLine();

        o.AppendLine($"## The market's crowd ({town.Spot(TalkSpotKind.Market).TalkSaid(town.CityVoice)}, within {MarketMetres} m)");
        o.AppendLine();
        var mk = town.Spot(TalkSpotKind.Market).at;
        o.AppendLine($"Game day {Day} (the calmest of {SearchDays}: {best} hours of foul weather between waking and dusk) and, beside it, " + (madeRain ? $"the same day with rain set over the market's hours (no day of the {SearchDays} rains in them: the weather's sign is rain only when nothing worse shows)" : $"game day {rainDay}, the one with the most rain in the market's hours ({wettest})") + ": rain empties the market.");
        o.AppendLine();
        o.AppendLine("| Hour | Within | Shopping | Selling or at work there | Walking through | Rainy day: sign | within | shopping |");
        o.AppendLine("|---|---:|---:|---:|---:|---|---:|---:|");
        for (float h = 4f; h <= 23f; h += 1f)
        {
            var near = folk.Near(mk, MarketMetres, Day, h, sky, stock);
            var wet = rainy != null ? folk.Near(mk, MarketMetres, rainDay, h, rainy, stock) : null;
            o.AppendLine($"| {h:0}:00 | {near.Count} | {near.Count(x => x.doing == Doing.Market)} | {near.Count(x => x.doing == Doing.Work)} | {near.Count(x => x.doing == Doing.Walk)} | {(rainy != null ? rainy.At(h).ToString() : "-")} | {wet?.Count ?? 0} | {wet?.Count(x => x.doing == Doing.Market) ?? 0} |");
        }
        o.AppendLine();

        o.AppendLine("## The asks from people's own needs");
        o.AppendLine();
        var asks = folk.Asks(Day, sky, stock);
        foreach (var a in asks)
        {
            float hour = 10f;
            var d = folk.Day(a.who, Day, sky, stock);
            var part = d.PartAt(hour);
            var why = new DayPart { why = a.need.kind.ToString().ToLowerInvariant(), good = a.need.good, name = a.need.debtor?.name };
            economy.Offer(a.ask);
            o.AppendLine($"- **{a.who.name}**, {a.who.trade}: {a.need}. Says why: \"{Reasons.Line(a.who, why, Day)}\" The ask: \"{a.ask.words}\" ({string.Join("; ", a.ask.steps.Select(x => $"{x.kind} {x.need} {x.what} at {(x.where == town.place ? town.name : x.where.ToString())}"))}), pays {a.ask.reward}. At 10:00 their day has them {Place(folk, a.who, part)} ({part.doing}): \"{folk.ReasonOf(a.who, part, Day)}\"");
        }
        if (asks.Count == 0) o.AppendLine("- None: nobody's need is unmet today.");
        o.AppendLine();

        int stormDay = -1;
        DaySky stormy = null;
        for (int d = FirstDay; d < FirstDay + SearchDays; d++)
        {
            var k = Sky(seed, w.centre, d, s);
            if (!float.IsPositiveInfinity(k.FirstDanger()) && k.FirstDanger() >= c.wake + 1f && k.FirstDanger() <= 16f)
            {
                stormDay = d;
                stormy = k;
                break;
            }
        }
        o.AppendLine("## A storm's first sign, read from the people");
        o.AppendLine();
        if (stormy != null)
        {
            float sign = stormy.FirstDanger();
            var fishers = folk.people.Where(p => p.job == Job.Fisher && p.work != null && p.work.zone == TalkZone.Waterfront).ToList();
            o.AppendLine($"Game day {stormDay}: the first sign ({stormy.At(sign)}) at {sign:0}:00. The {fishers.Count} fishers who work the waterfront, by the hour:");
            o.AppendLine();
            o.AppendLine("| Hour | Sign | At work | Walking | Home or sheltering |");
            o.AppendLine("|---|---|---:|---:|---:|");
            for (float h = sign - 2f; h <= sign + 3f; h += 0.5f)
            {
                var doing = fishers.Select(p => folk.Day(p, stormDay, stormy, stock).DoingAt(h)).ToList();
                o.AppendLine($"| {h:0.0} | {stormy.At(h)} | {doing.Count(x => x == Doing.Work)} | {doing.Count(x => x == Doing.Walk)} | {doing.Count(x => x == Doing.Shelter || x == Doing.Home || x == Doing.Asleep)} |");
            }
            var one = fishers.FirstOrDefault();
            if (one != null)
            {
                var part = folk.Day(one, stormDay, stormy, stock).PartAt(sign + 0.25f);
                o.AppendLine();
                o.AppendLine($"{one.name}, {one.trade}, at {sign + 0.25f:0.00}: {Place(folk, one, part)}: \"{folk.ReasonOf(one, part, stormDay)}\"");
            }
        }
        else o.AppendLine($"No day from {FirstDay} to {FirstDay + SearchDays} has a storm's first sign in working hours.");
        o.AppendLine();

        var days = folk.people.Select(p => folk.Day(p, Day, sky, stock)).ToList();
        o.AppendLine("## What it costs");
        o.AppendLine();
        o.AppendLine($"- The city's plan and the talk's town: {planMs:0} ms of processor time (the island maker's, once a city; every time here is processor time, one thread but the plan's).");
        o.AppendLine($"- The {folk.people.Count} people (names, jobs, trades, homes, workplaces) and the street graph ({folk.routes.graph.nodes.Count} points): {folkMs:0} ms, once a town.");
        o.AppendLine($"- One person's whole day, the first asked in a fresh town ({first.name}, {first.trade}, {firstDay.parts.Count(x => x.Walking)} walks): {oneColdMs:0.0} ms ({treesAfterOne} ways to a place worked out); after the town's ways are known: {oneWarmMs:0.000} ms a day, made again.");
        o.AppendLine($"- Everyone's day: {allMs:0} ms the first time ({trees} ways to a place worked out, each kept), then kept: the day is made once a person a day.");
        o.AppendLine($"- The whole city's whereabouts at one moment, every day already made: {momentMs:0.000} ms ({folk.people.Count} people, a look-up each); who is within 40 m of the market at a moment: {nearMs:0.000} ms.");
        var ps = folk.settings;
        int door = days.Count(d => d.thrift >= DayPlanner.DoorWork && d.who.work != null && d.who.age != AgeBand.Child), working = days.Count(d => d.who.work != null && d.who.age != AgeBand.Child);
        o.AppendLine($"- Walking, at a stroll of {ps.WalkMetresASecond:0.00} m/s (two thirds of the player's {ps.playerMetresASecond:0.0}; {ps.MetresAnHour:0} m a game hour): {days.Average(d => d.WalkMetres):0} m a person a day on average ({days.Average(d => d.Hours(Doing.Walk)):0.0} game hours), the longest {days.Max(d => d.WalkMetres):0} m ({days.Max(d => d.WalkHours):0.00} game hours; a day is kept under about {ps.mostWalkHours:0}: no walk home at noon for {days.Count(d => d.thrift == DayPlanner.NoNoonHome)}, no outing past the street's fire for {days.Count(d => d.thrift == DayPlanner.NoOutings)}, no errands for {days.Count(d => d.thrift == DayPlanner.NoErrands)}, and {door} of the {working} who work do it at their own door); asleep {days.Min(d => d.Hours(Doing.Asleep)):0.0} to {days.Max(d => d.Hours(Doing.Asleep)):0.0} hours.");
        var walks = days.SelectMany(d => d.parts).Where(x => x.Walking && (x.at - x.end).magnitude > 1f).ToList();
        o.AppendLine($"- A walk by the streets is {walks.Sum(x => x.Metres) / walks.Sum(x => (x.at - x.end).magnitude):0.0} times as long as the straight line between its ends ({walks.Count} walks, {walks.Average(x => (x.at - x.end).magnitude):0} m apart on average): the streets are one network with cross lanes (C35), and people keep to the major roads where they can (the talk's graph counts a minor street {TalkSettings.Default.minorCost} and a lane {TalkSettings.Default.laneCost} times its length).");
        o.AppendLine($"- Walking on the major roads: {MajorShare(folk, days):0}% of the metres walked (the rest on minor streets and lanes, the way from a door to its street, and the joins).");

        Directory.CreateDirectory(folder);
        string path = Path.Combine(folder, $"day-seed{seed}.md");
        File.WriteAllText(path, o.ToString().Replace("\r\n", "\n"));
        Console.WriteLine(o.ToString());
        Console.WriteLine($"wrote {path}");
    }

    static float MajorShare(Folk f, List<PersonDay> days)
    {
        double major = 0, all = 0;
        foreach (var d in days)
            foreach (var part in d.parts)
            {
                if (!part.Walking) continue;
                for (int k = 1; k < part.path.Count; k++)
                {
                    float m = (part.path[k] - part.path[k - 1]).magnitude;
                    all += m;
                    var mid = (part.path[k] + part.path[k - 1]) * 0.5f;
                    if (f.town.streets.Any(st => st.rank == 0 && st.Distance(mid) < 0.05f)) major += m;
                }
            }
        return all > 0 ? (float)(100.0 * major / all) : 0f;
    }

    static int PickHousehold(Folk f)
    {
        for (int h = 0; h < f.Households; h++)
        {
            var m = f.Members(h);
            if (m.Count >= 4 && m.Any(p => p.age == AgeBand.Child) && m.Any(p => p.job == Job.Fisher) && m.Count(p => p.age == AgeBand.Grown) >= 2) return h;
        }
        for (int h = 0; h < f.Households; h++)
            if (f.Members(h).Count >= 3) return h;
        return 0;
    }
}
