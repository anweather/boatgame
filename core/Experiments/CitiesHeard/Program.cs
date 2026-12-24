// How a crew first hears of the three cities nobody has seen, played by the crews of the second evening for ten evenings (30 hours): `worlds <from> <to> <every>` lays each seed's whole sea into the cache; `places <from> <to>` prints where the cities and their signs are; `play <folder> <from> <to> <every> [without|signs|near|shy; near has the cities 45 to 65 km from home, shy a crew half as curious, deaf one that meets the signs and never acts on them, patient and near-patient one that acts on them only with the ship, mended and near-mended the game's own rule: where the water comes from is said only once the ship floats, met and near-met the same with the fire lit only once the ship floats and one thing on each empty stretch of the way, met-eyes with a second moment in the forty minutes ashore in a city, met-told with somebody in the city who knows a shore not walked, as everywhere else, met-third with the thing a third of the way out]` plays six crews a world and keeps a file a world; `told <folder> [sets]` sets the kept crews side by side; `dull <folder> <set>` prints every evening with its longest stretch without a moment; `story <folder> <set> <seed> <crew> <players>` prints one crew's.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using UnityEngine;

public static class Program
{
    static readonly JsonSerializerOptions Written = new() { IncludeFields = true, NumberHandling = JsonNumberHandling.AllowNamedFloatingPointLiterals };
    static readonly string[] Sets = { "without", "signs", "near" }, Names = { "above the clouds", "in the cave", "under the sea" };

    public static int Main(string[] args)
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        Goods.Of(ShipPrice.Timber);
        EveningWorld.roundTheCityKm = 9f;
        EveningWorld.seaKm = 140f;
        EveningWeather.Cell = 1000f;
        EveningWeather.Every = 240.0;
        int Arg(int k, int otherwise) => args.Length > k ? int.Parse(args[k], CultureInfo.InvariantCulture) : otherwise;
        switch (args[0])
        {
            case "worlds":
                for (int seed = Arg(1, 1); seed <= Arg(2, 20); seed += Arg(3, 1))
                    Console.WriteLine($"{seed}: {EveningWorld.Of(seed).isles.Count} islands");
                break;
            case "places":
                for (int seed = Arg(1, 1); seed <= Arg(2, 20); seed++) Places(seed);
                break;
            case "play":
                for (int seed = Arg(2, 1); seed <= Arg(3, 20); seed += Arg(4, 1))
                    foreach (var set in args.Length > 5 ? args[5].Split(',') : Sets) Play(args[1], seed, set);
                break;
            case "told":
                Told(args[1], args.Length > 2 ? args[2].Split(',') : Sets);
                break;
            case "dull":
                foreach (var h in Kept(args[1], args[2])) foreach (var line in h.dull) Console.WriteLine($"{h.seed}|{h.crew}|{h.players}|{line}");
                break;
            case "story":
                foreach (var (played, text) in Kept(args[1], args[2]).First(h => h.seed == Arg(3, 1) && h.crew == args[4] && h.players == Arg(5, 2)).log) Console.WriteLine($"{(int)(played / 3600)}:{(int)(played / 60) % 60:00} {text}");
                break;
        }
        return 0;
    }

    public static HeardSea SeaOf(EveningWorld world)
    {
        var belts = new WindBelts(world.seed);
        var middle = Storms.SeasMiddle(world.seed, PaceSettings.Default);
        var sea = new HeardSea { seed = world.seed, home = World.HomeCentre, homeHill = world.At(EveningWorld.HomeKey).peak, horizon = WorldShapes.Of(WorldShapes.NewGameKm).Horizon, wind = p => belts.Wind(World.Wrap(p)) };
        foreach (var i in world.isles)
            sea.isles.Add(new HeardIsle { key = i.key, at = World.Wrap(i.centre), reach = i.land, lived = i.people != null && !i.HandMade, great = i.people == SettlementKind.City, stormy = Storms.Seas(World.Wrap(i.centre), middle, PaceSettings.Default) > 0f });
        var currents = new SeaCurrents(belts, sea.isles.Where(i => World.Distance(i.at, sea.home) < 24000f).Select(i => (World.Near(i.at, sea.home), i.reach)));
        sea.current = p => currents.At(World.Near(p, sea.home));
        return sea;
    }

    public static CityHeard[] SignsOf(HeardSea sea, bool near = false)
    {
        var middle = Storms.SeasMiddle(sea.seed, PaceSettings.Default);
        var at = FarPlaces.Of(sea, p => Storms.Seas(p, middle, PaceSettings.Default) > 0f, near ? 45000f : FarPlaces.Hidden, near ? 65000f : float.PositiveInfinity);
        return Enumerable.Range(0, 3).Select(c => CitiesHeard.Of((HeardCity)c, at[c], sea)).ToArray();
    }

    static void Places(int seed)
    {
        var sea = SeaOf(EveningWorld.Of(seed));
        foreach (var h in SignsOf(sea))
        {
            float km = World.Distance(sea.home, h.at) / 1000f;
            string half = string.Join(", ", h.onTheWay.Select(m => $"{World.Distance(sea.home, m.at) / 1000f:0} km"));
            Console.WriteLine($"{seed} | {Names[(int)h.city]} | {km:0} km, {CitiesHeard.Bearing(World.Offset(sea.home, h.at)):000} | {h.atHome.thing} {(h.atHome.thing == HeardAs.LowStar ? $"from the hill {CitiesHeard.StarUp(sea, sea.homeHill + 2f, km * 1000f):0.0} degrees up, {(CitiesHeard.StarOver(sea, sea.home, 2.5f, h.at) ? "from the beach too" : "not from the beach")}" : $"{h.atHome.km:0} km off, the water from {h.atHome.runsFrom:000}")} | half way {half} | in with the course {h.inSight.toward:000}, {h.inSight.from:0.0} to {h.inSight.to:0.0}");
        }
    }

    static string FileOf(string folder, string set, int seed) => Path.Combine(folder, $"{set}-{seed}.json");

    static EveningWeather read;

    static EveningWeather WeatherOf(int seed)
    {
        if (read != null && read.seed == seed) return read;
        var pace = PaceSettings.Default;
        pace[Fog.FogDays] = 0f;
        return read = new EveningWeather(seed, pace);
    }

    static void Play(string folder, int seed, string set)
    {
        Directory.CreateDirectory(folder);
        var file = FileOf(folder, set, seed);
        if (File.Exists(file)) return;
        var world = EveningWorld.Of(seed);
        if (world.city < 0) return;
        var weather = WeatherOf(seed);
        var sea = SeaOf(world);
        var signs = SignsOf(sea, set.StartsWith("near"));
        var rules = new WayRules { name = set, game = true, inPieces = true, soldForTheRaft = true, notTheirOwn = true, rules = WayRules.Tried[23].rules, playsOn = true, tales = true, halfWay = true, gift = true, trust = true };
        var all = new List<HeardTold>();
        foreach (var t in Temper.All)
            foreach (int n in new[] { 2, 1 })
            {
                var crew = new EveningCrew(world, weather, t, n, rules.rules) { signs = set == "without" ? null : signs, heardSea = sea, shy = set == "shy", deaf = set == "deaf", waitsForTheShip = set.EndsWith("patient"), toldWithTheShip = set.EndsWith("mended") || set.Contains("met"), litWithTheShip = set.Contains("met"), metBetween = set.Contains("met"), along = set.Contains("third") ? 1f / 3f : CitiesHeard.Along, seesItsEyes = set.EndsWith("eyes"), itsPeopleKnow = set.Contains("told"), ear = new HeardTold { seed = seed, crew = t.name, players = n } };
                for (int c = 0; c < 3; c++)
                {
                    crew.ear.thing[c] = $"{signs[c].atHome.thing}";
                    crew.ear.km[c] = World.Distance(sea.home, signs[c].at) / 1000f;
                }
                var told = crew.PlayToTheShip(rules);
                crew.Told();
                crew.Dull(told);
                crew.ear.worth = Judged.Later(new[] { told }).Count(x => Judged.Worth(x.w, x.n));
                crew.ear.evenings = Judged.Later(new[] { told }).Count();
                all.Add(crew.ear);
            }
        File.WriteAllText(file, JsonSerializer.Serialize(all, Written));
    }

    static List<HeardTold> Kept(string folder, string set) => Enumerable.Range(1, 40).Select(s => FileOf(folder, set, s)).Where(File.Exists).SelectMany(f => JsonSerializer.Deserialize<HeardTold[]>(File.ReadAllText(f), Written)).ToList();

    static string Middle(IEnumerable<double> all, double by = 3600.0)
    {
        var v = all.Where(x => !double.IsNaN(x)).OrderBy(x => x).ToArray();
        return v.Length == 0 ? "-" : $"{v[v.Length / 2] / by:0.0}";
    }

    const double TooLong = 10 * 3600.0, TwoHours = 7200.0;

    static bool Late(HeardTold was, HeardTold now) => !double.IsNaN(was.afloat) && !(now.afloat <= was.afloat + TwoHours);

    static int Has(IEnumerable<double> v) => v.Count(x => !double.IsNaN(x));

    static void Told(string folder, string[] sets)
    {
        var kept = sets.ToDictionary(s => s, s => Kept(folder, s));
        foreach (var set in sets)
        {
            var all = kept[set];
            Console.WriteLine($"\n### {set}: {all.Count} crews\n");
            if (set != "without")
            {
                Console.WriteLine("| | first sign met | within ten hours | at hour, the middle | begin to wonder | a shore that way on purpose | half way | sail by the mark | meet what lies between | in sight | arrive | at hour | never met a sign | met one, never went |\n|---|---|---|---|---|---|---|---|---|---|---|---|---|---|");
                for (int c = 0; c < 3; c++)
                    Console.WriteLine($"| {Names[c]} | {Has(all.Select(h => h.first[c]))} | {all.Count(h => h.first[c] <= 36000.0)} | {Middle(all.Select(h => h.first[c]))} | {Has(all.Select(h => h.noticed[c]))} | {Has(all.Select(h => h.went[c]))} | {Has(all.Select(h => h.half[c]))} | {Has(all.Select(h => h.sailed[c]))} | {Has(all.Select(h => h.met[c]))} | {Has(all.Select(h => h.inSight[c]))} | {Has(all.Select(h => h.arrived[c]))} | {Middle(all.Select(h => h.arrived[c]))} | {all.Count(h => double.IsNaN(h.first[c]) && double.IsNaN(h.half[c]))} | {all.Count(h => !(double.IsNaN(h.first[c]) && double.IsNaN(h.half[c])) && double.IsNaN(h.went[c]) && double.IsNaN(h.sailed[c]))} |");
                Console.WriteLine($"\ncities reached by a crew: none {all.Count(h => Has(h.arrived) == 0)}, one {all.Count(h => Has(h.arrived) == 1)}, two {all.Count(h => Has(h.arrived) == 2)}, three {all.Count(h => Has(h.arrived) == 3)}");
                foreach (var t in Temper.All) Console.WriteLine($"{t.name}: {string.Join(", ", Enumerable.Range(0, 3).Select(c => $"{Has(all.Where(h => h.crew == t.name).Select(h => h.arrived[c]))} of {all.Count(h => h.crew == t.name)} {Names[c]}"))}");
                Console.WriteLine($"hours away looking, of the crews that went, the middle {Middle(all.Where(h => h.away > 0.0).Select(h => h.away))}, the most {Middle(all.Select(h => h.away).OrderByDescending(x => x).Take(1))}");
            }
            Console.WriteLine($"ship ordered: {Has(all.Select(h => h.ordered))}, the middle hour {Middle(all.Select(h => h.ordered))}; afloat {Has(all.Select(h => h.afloat))}, {Middle(all.Select(h => h.afloat))}; evenings worth playing {100.0 * all.Sum(h => h.worth) / Math.Max(1, all.Sum(h => h.evenings)):0}%; new shores {all.Average(h => (double)h.shores):0.0}");
            if (set == "without" || !kept.TryGetValue("without", out var plain)) continue;
            var pairs = all.Select(h => (h, was: plain.FirstOrDefault(p => p.seed == h.seed && p.crew == h.crew && p.players == h.players))).Where(p => p.was != null).ToList();
            int lost = pairs.Count(p => !double.IsNaN(p.was.afloat) && double.IsNaN(p.h.afloat)), later = pairs.Count(p => p.h.afloat > p.was.afloat + 3600.0), sooner = pairs.Count(p => p.h.afloat < p.was.afloat - 3600.0);
            int late = pairs.Count(p => Late(p.was, p.h)), long_ = pairs.Count(p => p.h.away > TooLong), either = pairs.Count(p => Late(p.was, p.h) || p.h.away > TooLong);
            Console.WriteLine($"the story's road: {lost} crews have no ship who had one without the signs, {later} have her over an hour later, {sooner} over an hour sooner; off the road: {late} with no ship or over two hours late, {long_} over ten hours away looking, {either} of {pairs.Count} in all; at the end {all.Count(h => h.endsKm > 70f)} are over 70 km from home, without the signs {plain.Count(h => h.endsKm > 70f)} of {plain.Count}");
        }
    }
}
