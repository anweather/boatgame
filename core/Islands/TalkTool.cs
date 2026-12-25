// The talk's tool line (D50): `talk <seed> [folder]` walks a great city of the chalk theme and the giant's city of a seed, meets ten of each city's people (the askers of its board's first ten asks), and writes what each says at greeting, where they live, asked the way to the market from where they stand, offering their ask, taking it and paying it, of the weather they see, the way to the nearest other settlement and what they heard, side by side, with a scene of two players met by one person; into <folder>/walk-seed<seed>.md.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public static class TalkTool
{
    public const int Met = 10, NearIslands = 14, FirstDay = 3, MostDays = 12;
    public const float MeetHour = 10f;

    sealed class TalkSea : IAskWorld
    {
        public readonly Dictionary<int, PlacedIsland> places = new();
        public readonly HashSet<int> peopled = new();

        public IReadOnlyList<int> Near(int place, int most) => places.Keys.Where(k => k != place).OrderBy(k => World.Distance(places[place].centre, places[k].centre)).ThenBy(k => k).Take(most).ToList();
        public bool Charted(int place) => place % 3 == 0;
        public bool Sighted(int place) => true;
        public string[] GoodsOf(int place) => places[place].recipe.biome.goods;
        public string[] FishOf(int place) => places[place].recipe.biome.fish;
        public string[] BeastsOf(int place) => IslandNature.For(places[place].recipe, SiteRules.SizeOf(places[place].recipe.EstimatedLand)).Beasts;
        public string[] WrecksOf(int place) => places[place].recipe.biome.wrecks;
        public bool Peopled(int place) => peopled.Contains(place);
        public float KmBetween(int a, int b) => World.Distance(places[a].centre, places[b].centre) / 1000f;
    }

    public sealed class Walk
    {
        public TalkTown town;
        public List<Person> people;
        public Folk folk;
        public StreetGraph graph;
        public readonly List<(Person who, Ask ask, double now)> met = new();
        public TalkSign sign;
        public TalkNeighbour nearest;
        public TalkNews news;
        public string theme;
        public Vector2 centre;
        public PlacedIsland island;
    }

    public static Walk City(int seed, string theme, TalkSettings s)
    {
        var placed = IslandLayout.All(seed, Horizon.Avoid(seed));
        var ws = WorldSites.Make(seed, placed);
        int key = ws.cityKeys.FirstOrDefault(k => ws.ThemeOf(k).id == theme);
        if (!ws.cityKeys.Contains(key)) return null;
        var p = placed.First(x => x.key == key);
        var (shape, sites) = IslandsKeptInTheCore.Settled(seed, p, SiteGrant.City, ws.OrderOf(p));
        var town = TalkTowns.From(seed, key, sites.city, p.centre);
        var near = placed.Where(x => x.key != key).OrderBy(x => World.Distance(x.centre, p.centre)).ThenBy(x => x.key).Take(NearIslands).ToList();
        var settled = new bool[near.Count];
        Parallel.For(0, near.Count, k =>
        {
            var sh = IslandMaker.Fitted(near[k].recipe, out _);
            settled[k] = SitePlanner.Plan(sh, ws.GrantOf(near[k])).sites.Any(x => x.type.kind == SiteKind.Settlement);
        });
        TalkTowns.Neighbours(town, p.centre, near.Select((x, k) => (x.key, ws.NameOf(x.key), x.centre, settled[k])), NearIslands);
        var sea = new TalkSea();
        sea.places[key] = p;
        sea.peopled.Add(key);
        for (int k = 0; k < near.Count; k++)
        {
            sea.places[near[k].key] = near[k];
            if (settled[k]) sea.peopled.Add(near[k].key);
        }
        var graph = new StreetGraph(town, s);
        var folk = new Folk(town, null, s, new TownRoutes(graph));
        var w = new Walk { town = town, people = folk.people, folk = folk, graph = graph, theme = theme, centre = p.centre, island = p };
        var used = new HashSet<Person>();
        for (int day = FirstDay; day < FirstDay + MostDays && w.met.Count < Met; day++)
            foreach (var ask in AskBoard.For(seed, key, day, sea, AskBoard.Slots, s.pace))
            {
                var who = AskGivers.GiverOf(w.people, ask, folk.settings, used);
                if (who == null || used.Contains(who) || w.met.Count >= Met) continue;
                used.Add(who);
                ask.by = who.name;
                w.met.Add((who, ask, s.TimeOf(day, MeetHour)));
            }
        double first = w.met.Count > 0 ? w.met[0].now : s.TimeOf(FirstDay, MeetHour);
        w.sign = TalkTowns.SignAt(seed, p.centre, first, s);
        w.nearest = town.neighbours.FirstOrDefault(n => n.peopled) ?? town.neighbours.FirstOrDefault();
        if (w.nearest != null)
        {
            var goods = sea.GoodsOf(w.nearest.place);
            if (goods.Length > 0) w.news = new TalkNews { kind = NewsKind.Plenty, good = goods[0], place = w.nearest.place };
        }
        return w;
    }

    public sealed class Meeting
    {
        public Person who;
        public string trade, home, greeting, where, market, ask, because, taken, done, weather, far, heard, murmur;
    }

    public static Meeting Meet(Walk w, Person who, Ask ask, double now, TalkSettings s)
    {
        var m = new Meeting { who = who, trade = who.trade };
        float hour = s.HourAt(now);
        var at = who.home != null ? who.home.at : w.folk.At(who, (int)s.Day(now), hour);
        m.home = who.home != null ? $"{who.home.quarter}, {who.home.street}" : "-";
        var greeting = Speech.Greeting(who, now, s);
        m.greeting = greeting.ToString();
        var beats = Murmur.Of(greeting);
        m.murmur = beats.Count == 0 ? "silent" : $"{beats.Count} beats in {Murmur.Seconds(beats):0.0} s, pitch {beats.Average(x => x.pitch):+0.0;-0.0;0.0}, loud {beats.Average(x => x.loud):0.00}";
        m.because = AskGivers.Because(ask);
        m.where = Speech.WhereILive(who, now, s).ToString();
        var market = w.town.Spot(TalkSpotKind.Market);
        m.market = market != null ? Speech.Way(who, w.graph, at, market, now, s).ToString() : "-";
        m.ask = Speech.Ask(who, ask, now, s).ToString();
        m.taken = Speech.Taken(who, now, s).ToString();
        var done = Copy(ask);
        done.state = AskState.Done;
        m.done = Speech.Done(who, done, now + s.daySeconds, s).ToString();
        m.weather = Speech.Weather(who, w.sign, now, s).ToString();
        m.far = w.nearest != null ? Speech.WayFar(who, w.nearest, now, s).ToString() : "-";
        m.heard = w.news != null ? Speech.Heard(who, w.news, now, s).ToString() : "-";
        return m;
    }

    static Ask Copy(Ask a) => new Ask { id = a.id, archetype = a.archetype, words = a.words, giver = a.giver, offered = a.offered, until = a.until, lasts = a.lasts, steps = a.steps, reward = a.reward, onDelivery = a.onDelivery, state = a.state };

    public static List<string> Scene(Walk w, TalkSettings s)
    {
        var lines = new List<string>();
        if (w.met.Count == 0) return lines;
        var (who, ask, start) = w.met[0];
        var at = w.folk.At(who, (int)s.Day(start), s.HourAt(start));
        int day = (int)s.Day(start);
        var part = w.folk.Day(who, day).PartAt(s.HourAt(start));
        var talker = new Talker(who, at) { ask = ask, sign = w.sign, news = w.news, graph = w.graph, journal = new Journal(), reason = w.folk.ReasonOf(who, part, day) };
        var a = new Hearer { id = 0, at = at + new Vector2(0f, -20f), facing = Vector2.up };
        var b = new Hearer { id = 1, at = at + new Vector2(5f, -20f), facing = Vector2.up };
        var hearers = new List<Hearer> { a, b };
        var market = w.town.Spot(TalkSpotKind.Market);
        for (int k = 0; k <= 160; k++)
        {
            double now = start + k * 0.5;
            float t = k * 0.5f;
            a.handOut = false;
            a.tookToken = false;
            a.waving = t >= 12f && t < 12.5f || t >= 50f && t < 50.5f;
            if (t <= 10f) a.at = at + new Vector2(0f, -20f + 1.8f * t);
            if (t >= 10f) a.at = at + new Vector2(0f, -2f);
            b.at = at + new Vector2(5f, -20f + 1.6f * Mathf.Min(t, 10f));
            var toPerson = at - a.at;
            a.facing = toPerson.sqrMagnitude > 1e-4f ? toPerson.normalized : Vector2.up;
            if (t >= 30f && t < 31f && market != null)
            {
                var toMarket = market.at - a.at;
                a.facing = toMarket.normalized;
                a.handOut = true;
            }
            if (t >= 40f && t < 40.6f) a.tookToken = true;
            if (t >= 60f) a.at = at + new Vector2(0f, -12f + 0.5f * (t - 60f));
            foreach (var said in talker.Step(now, hearers, s))
            {
                string read = said.words.Count > 0 ? "read by " + string.Join(" and ", said.words.Select(x => "player " + x)) : "read by nobody";
                string murmur = said.murmur.Count > 0 ? ", the murmur alone by " + string.Join(" and ", said.murmur.Select(x => "player " + x)) : "";
                var beats = said.Beats;
                lines.Add($"{t,5:0.0} s, {who.name} to player {said.to} ({read}{murmur}; {(beats.Count > 0 ? $"{beats.Count} beats, {Murmur.Seconds(beats):0.0} s" : "silent")}): {said.line}");
            }
        }
        return lines;
    }

    public static void Run(int seed, string folder)
    {
        var s = TalkSettings.Default;
        var chalk = City(seed, "chalk", s);
        var giant = City(seed, "giant", s);
        var sb = new StringBuilder();
        sb.AppendLine($"# Talk in seed {seed}'s chalk city and its giant's city (D50)");
        sb.AppendLine();
        sb.AppendLine($"Written by `dotnet run --project core/Islands -c Release -- talk {seed} docs/design/studies/talk-D50`. Ten people met in each city (the givers of its board's first ten asks, from day {FirstDay}: each ask is a person's need, `AskGivers`), each at {MeetHour:0} in the morning of their ask's day; the way to the market is asked at their own door. Every line is the talk module's own (`unity/Assets/Boat/Scripts/Talk/`), in the voice its city's `voice.json` gives; a gesture is in brackets.");
        sb.AppendLine();
        foreach (var w in new[] { chalk, giant })
        {
            if (w == null) continue;
            sb.AppendLine($"- **{w.town.name}**, {w.town.CityVoice.name}: {w.town.people} people, {w.town.streets.Count} streets, {w.town.spots.Count(x => x.kind != TalkSpotKind.Quarter)} places to give directions by; the weather's sign that morning: {w.sign}; the nearest settlement {w.nearest?.name ?? "none"} ({w.nearest?.Km:0.0} km).");
        }
        sb.AppendLine();
        var rows = new (string label, Func<Meeting, string> of)[]
        {
            ("who", m => $"{m.who.name}, {m.trade}"),
            ("lives", m => m.home),
            ("greeting", m => m.greeting),
            ("where I live", m => m.where),
            ("the way to the market", m => m.market),
            ("offering an ask", m => m.ask),
            ("why they ask", m => m.because),
            ("the token taken", m => m.taken),
            ("the ask done", m => m.done),
            ("the weather's sign", m => m.weather),
            ("the way to the nearest settlement", m => m.far),
            ("what I heard", m => m.heard),
            ("the greeting's murmur", m => m.murmur),
        };
        int n = Math.Max(chalk?.met.Count ?? 0, giant?.met.Count ?? 0);
        for (int k = 0; k < n; k++)
        {
            var a = chalk != null && k < chalk.met.Count ? Meet(chalk, chalk.met[k].who, chalk.met[k].ask, chalk.met[k].now, s) : null;
            var b = giant != null && k < giant.met.Count ? Meet(giant, giant.met[k].who, giant.met[k].ask, giant.met[k].now, s) : null;
            sb.AppendLine($"## {k + 1}. {(a != null ? a.who.name : "-")} of {chalk?.town.name} and {(b != null ? b.who.name : "-")} of {giant?.town.name}");
            sb.AppendLine();
            sb.AppendLine($"| | {chalk?.town.name} ({chalk?.town.CityVoice.name}) | {giant?.town.name} ({giant?.town.CityVoice.name}) |");
            sb.AppendLine("|---|---|---|");
            foreach (var (label, of) in rows) sb.AppendLine($"| {label} | {Cell(a, of)} | {Cell(b, of)} |");
            sb.AppendLine();
        }
        foreach (var w in new[] { chalk, giant })
        {
            if (w == null) continue;
            sb.AppendLine($"## A scene in {w.town.name}: two players walk up to {w.met[0].who.name}");
            sb.AppendLine();
            sb.AppendLine("Player 0 walks up from 20 m off and stands 2 m away looking at them (a look: a nod at most); at 12 s player 0 waves (an open hand raised at them) and talk opens; player 1 walks up 5 m to the side and stays there, hearing the murmur. At 30 s player 0 holds out an open hand toward the market; at 40 s player 0's hand closes on the token held out; at 50 s player 0 waves again and talk ends; from 60 s player 0 strolls past 12 m off and back by.");
            sb.AppendLine();
            foreach (var l in Scene(w, s)) sb.AppendLine("- " + l);
            sb.AppendLine();
        }
        Directory.CreateDirectory(folder);
        string file = Path.Combine(folder, $"walk-seed{seed}.md");
        File.WriteAllText(file, sb.ToString().Replace("\r\n", "\n"));
        Console.WriteLine($"wrote {file}");
    }

    static string Cell(Meeting m, Func<Meeting, string> of) => m == null ? "-" : of(m).Replace("|", "/");
}
