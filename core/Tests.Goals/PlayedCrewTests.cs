// A crew played by the core (K09) on the closed economy's five settlements and the forest island, laid on each seed's own sea (home where home is, the downs at the nearest great city along the home lane, the rest at their places in the economy's test turned to that lane and set on the nearest real island, every real island within 70 km a place the canoe may pass), its storms the weather's own: the home lane meets none, a leg takes its boat's minutes, the same seed plays the same and keeps every coin, and the pacing table over 40 and 150 hours of play, seeds 1 to 3, for the crew that does everything, one that only does asks and one that only trades.
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NUnit.Framework;
using UnityEngine;

public partial class PlayedCrewTests
{
    const int Home = 0, Rik = 1, Downs = 2, Cove = 3, Harbour = 4, Forest = 5, PoorDivides = 10;
    const float WaypointsWithinKm = 70f, NearIslandsKm = 8f;
    const double SampleSeconds = 30.0, LastsStep = 15.0, LastsMost = 1800.0, Hour = 3600.0;

    static readonly (SettlementKind kind, string[] goods, string[] fish, float x, float z)[] Places =
    {
        (SettlementKind.Village, new[] { "flax", "coconut", "salted fish" }, new[] { "parrotfish", "reef snapper" }, 0f, 0f),
        (SettlementKind.City, new[] { "coconut", "resin", "salt" }, new[] { "tuna" }, 22f, 0f),
        (SettlementKind.City, new[] { "grain", "flax", "wool", "cheese" }, new[] { "cod" }, 40f, 25f),
        (SettlementKind.SmallVillage, new[] { "timber", "resin", "honey" }, new[] { "reef snapper" }, 8f, 12f),
        (SettlementKind.City, new[] { "timber", "pearl", "seal oil" }, new[] { "herring", "cod" }, -30f, 20f),
    };

    static readonly string[] Names = { "home", "Rik", "the downs", "the cove", "the harbour", "the forest island" };

    sealed partial class Sea : ICrewSea
    {
        public readonly int seed;
        public readonly List<Vector2> nodes = new();
        public readonly bool storms, peopledOnly;
        readonly List<int> places = new() { Home, Rik, Downs, Cove, Harbour, Forest };
        readonly Dictionary<int, string[]> islandGoods = new();
        readonly Dictionary<(int, float), (double[] km, int[] prev)> trees = new();
        readonly WeatherCells.Systems systems = new();
        readonly PaceSettings pace = PaceSettings.Default;
        public int samples;

        public Sea(int seed, bool storms = true, bool peopledOnly = true, float askIslandsKm = NearIslandsKm)
        {
            this.seed = seed;
            this.storms = storms;
            this.peopledOnly = peopledOnly;
            var home = World.HomeCentre;
            var lane = HomeLane.Of(seed);
            var avoid = IslandWorld.Current.HandMade(seed);
            var islands = new List<Vector2>();
            var goodsAt = new Dictionary<Vector2, string[]>();
            foreach (var p in IslandLayout.All(seed, avoid))
                if (World.Distance(p.centre, home) < WaypointsWithinKm * 1000f)
                {
                    var at = World.Near(p.centre, home);
                    islands.Add(at);
                    goodsAt[at] = p.recipe.biome.goods;
                }
            float turn = Mathf.Atan2(lane.Way.y, lane.Way.x) - Mathf.Atan2(PlayedCrewTests.Places[Downs].z, PlayedCrewTests.Places[Downs].x);
            Vector2 Laid(int k)
            {
                var o = new Vector2(PlayedCrewTests.Places[k].x, PlayedCrewTests.Places[k].z) * 1000f;
                var at = home + new Vector2(o.x * Mathf.Cos(turn) - o.y * Mathf.Sin(turn), o.x * Mathf.Sin(turn) + o.y * Mathf.Cos(turn));
                int best = 0;
                for (int i = 1; i < islands.Count; i++)
                    if ((islands[i] - at).sqrMagnitude < (islands[best] - at).sqrMagnitude) best = i;
                var on = islands[best];
                islands.RemoveAt(best);
                return on;
            }
            nodes.Add(home);
            nodes.Add(Laid(Rik));
            nodes.Add(lane.city);
            nodes.Add(Laid(Cove));
            nodes.Add(Laid(Harbour));
            nodes.Add(IslandPlan.Forest(seed).centre);
            foreach (var p in islands)
                if ((p - lane.city).magnitude > 500f) nodes.Add(p);
            for (int n = Forest + 1; n < nodes.Count && askIslandsKm > 0f; n++)
            {
                bool near = false;
                for (int k = Home; k <= Harbour; k++) near |= (nodes[n] - nodes[k]).magnitude <= askIslandsKm * 1000f;
                if (!near || !goodsAt.TryGetValue(nodes[n], out var g) || g.Length == 0) continue;
                places.Add(n);
                islandGoods[n] = g;
            }
        }

        public IReadOnlyList<int> Places => places;

        public IReadOnlyList<int> Near(int place, int most)
        {
            var all = new List<int>();
            foreach (var p in places)
                if (p != place) all.Add(p);
            all.Sort((a, b) => KmBetween(place, a).CompareTo(KmBetween(place, b)));
            return all.GetRange(0, System.Math.Min(most, all.Count));
        }

        public bool Charted(int place) => true;
        public bool Sighted(int place) => true;
        public bool Peopled(int place) => !peopledOnly || place <= Harbour || place == far;
        public string[] GoodsOf(int place) => place == Forest ? new[] { "timber", "resin" } : place > Forest ? islandGoods[place] : PlayedCrewTests.Places[place].goods;
        public string[] FishOf(int place) => place == far ? FarFish : place >= Forest ? new string[0] : PlayedCrewTests.Places[place].fish;
        public string[] BeastsOf(int place) => new string[0];
        public string[] WrecksOf(int place) => new string[0];
        public float KmBetween(int a, int b) => (nodes[a] - nodes[b]).magnitude / 1000f;

        (double[] km, int[] prev) Tree(int from, float reachKm)
        {
            if (trees.TryGetValue((from, reachKm), out var t)) return t;
            int n = nodes.Count;
            var km = new double[n];
            var prev = new int[n];
            var done = new bool[n];
            for (int i = 0; i < n; i++)
            {
                km[i] = double.PositiveInfinity;
                prev[i] = -1;
            }
            km[from] = 0.0;
            for (int round = 0; round < n; round++)
            {
                int u = -1;
                for (int i = 0; i < n; i++)
                    if (!done[i] && !double.IsInfinity(km[i]) && (u < 0 || km[i] < km[u])) u = i;
                if (u < 0) break;
                done[u] = true;
                for (int v = 0; v < n; v++)
                {
                    if (done[v]) continue;
                    double leg = (nodes[u] - nodes[v]).magnitude / 1000.0;
                    if (leg > reachKm || km[u] + leg >= km[v]) continue;
                    km[v] = km[u] + leg;
                    prev[v] = u;
                }
            }
            t = (km, prev);
            trees[(from, reachKm)] = t;
            return t;
        }

        public List<Vector2> Path(int from, int to, float reachKm)
        {
            var t = Tree(from, reachKm);
            var path = new List<Vector2>();
            if (double.IsInfinity(t.km[to])) return path;
            for (int v = to, guard = 0; v >= 0 && guard < nodes.Count; v = t.prev[v], guard++) path.Insert(0, nodes[v]);
            return path;
        }

        public float WayKm(int from, int to, float reachKm) => (float)Tree(from, reachKm).km[to];

        public bool Over(Vector2 at, double t)
        {
            samples++;
            return Storms.Weather.Here(seed, at, t, pace, 0f, systems) >= Storms.Weather.Over;
        }

        public CrewStorm Ahead(int from, int to, float reachKm, double leaves, float metresASecond)
        {
            if (!storms) return default;
            var path = Path(from, to, reachKm);
            double gone = 0.0;
            for (int k = 1; k < path.Count; k++)
            {
                var a = path[k - 1];
                var b = path[k];
                double seconds = (b - a).magnitude / metresASecond;
                for (double s = 0.0; s < seconds; s += SampleSeconds)
                {
                    var at = Vector2.Lerp(a, b, (float)(s / seconds));
                    if (!Over(at, leaves + gone + s)) continue;
                    double lasts = 0.0;
                    while (lasts < LastsMost && Over(at, leaves + gone + s + lasts)) lasts += LastsStep;
                    return new CrewStorm(gone + s, lasts);
                }
                gone += seconds;
            }
            return default;
        }
    }

    static Economy EconomyOf(int seed)
    {
        var e = new Economy(seed);
        for (int p = 0; p < Places.Length; p++) e.Add(p == 0 ? Settlement.Home(seed, p, Places[p].goods, Places[p].fish) : Settlement.Make(seed, p, Places[p].kind, Places[p].goods, Places[p].fish));
        e.At(Home).works = new VillageWorks(Home, Downs);
        e.Lane(Rik, Downs);
        e.Lane(Rik, Harbour);
        e.Lane(Downs, Harbour);
        return e;
    }

    sealed class Run
    {
        public PlayedCrew c;
        public Economy e;
        public Sea sea;
        public long world;
        public readonly List<long> crewDaily = new();
        public readonly int[] longestPoor = new int[Places.Length], poorNow = new int[Places.Length], richest = new int[Places.Length];
        public Row at40;
    }

    sealed class Row
    {
        public string who;
        public int seed;
        public double hours, worldHours;
        public CrewTally t;
        public long held, goods, world;
        public int[] chests;
        public int shareEnd, climb, poorest, richestShare, hands, harmWaiting, failed;
        public bool idle;
    }

    static Row Snap(Run r, string who, int seed)
    {
        var c = r.c;
        int n = r.crewDaily.Count;
        var row = new Row
        {
            who = who,
            seed = seed,
            hours = c.played / Hour,
            worldHours = c.now / Hour,
            t = c.tally.Copy(),
            held = c.HeldCoins,
            goods = c.HeldGoodsWorth,
            world = r.world,
            chests = new int[Places.Length],
            hands = c.hands.hands.Count,
            harmWaiting = c.harm.Count,
            shareEnd = n == 0 ? 0 : (int)(r.crewDaily[n - 1] * 100 / r.world),
            climb = n == 0 ? 0 : (int)((r.crewDaily[n - 1] - r.crewDaily[System.Math.Max(0, n - 31)]) * 100 / r.world),
            idle = r.e.At(Home).works.Idle,
        };
        foreach (var a in c.journal.asks)
            if (a.state == AskState.Failed) row.failed++;
        for (int p = 0; p < Places.Length; p++)
        {
            row.chests[p] = r.e.At(p).chest.coins;
            row.poorest = System.Math.Max(row.poorest, r.longestPoor[p]);
            row.richestShare = System.Math.Max(row.richestShare, (int)(r.richest[p] * 100 / r.world));
        }
        return row;
    }

    static Run Play(int seed, CrewPlays plays, double hours, bool storms = true, AskPace pace = null, CrewPace crew = null, ShipPrice price = null, Sea sea = null, System.Action<Economy, Sea> lay = null)
    {
        var r = new Run { e = EconomyOf(seed), sea = sea ?? new Sea(seed, storms) };
        lay?.Invoke(r.e, r.sea);
        var c = new PlayedCrew(r.e, r.sea, Home, Downs, plays, pace, crew, price);
        r.c = c;
        foreach (var h in c.Hoards) r.e.ledger.Name(h, "the crew");
        r.world = r.e.Coins(c.Hoards);
        long start = r.world;
        c.check = () => Assert.AreEqual(start, r.e.Coins(c.Hoards), $"seed {seed}, {plays}, day {c.day}");
        c.eachDay = crew =>
        {
            r.crewDaily.Add(crew.HeldCoins);
            foreach (var s in r.e.settlements.Values)
            {
                if (s.place >= Places.Length) continue;
                bool poor = s.chest.coins * PoorDivides < s.StartCoins;
                r.poorNow[s.place] = poor ? r.poorNow[s.place] + 1 : 0;
                r.longestPoor[s.place] = System.Math.Max(r.longestPoor[s.place], r.poorNow[s.place]);
                r.richest[s.place] = System.Math.Max(r.richest[s.place], s.chest.coins);
            }
            if (r.at40 == null && crew.played >= 40 * Hour) r.at40 = Snap(r, plays.ToString(), seed);
        };
        c.Play(hours * Hour);
        Assert.AreEqual(start, r.e.Coins(c.Hoards), "every coin is still in the world");
        return r;
    }

    static string Fingerprint(Run r)
    {
        var sb = new StringBuilder();
        foreach (var s in r.e.settlements.Values)
        {
            sb.Append(s.place).Append(':').Append(s.chest.coins);
            foreach (var g in s.chest.goods) sb.Append(',').Append(g.Key).Append('=').Append(g.Value);
            sb.Append('|');
        }
        var t = r.c.tally;
        sb.Append(r.c.strongbox.coins).Append('/').Append(r.c.at).Append('/').Append(t.jobs).Append('/').Append(t.Earned).Append('/').Append(r.c.now.ToString("R"));
        foreach (var kv in t.reached) sb.Append('/').Append(kv.Key).Append('@').Append(kv.Value.ToString("R"));
        return sb.ToString();
    }

    static string H(CrewTally t, string what) => t.reached.TryGetValue(what, out var s) ? $"{s / Hour:0.0}" : "-";

    static string Rate(CrewTally t, AskBoat era) => t.eraSeconds[(int)era] < 60.0 ? "-" : $"{t.eraEarned[(int)era] / (t.eraSeconds[(int)era] / 60.0):0.0}";

    static string Gap(CrewTally t, AskBoat era) => t.eraJobs[(int)era] == 0 ? "-" : $"{t.eraSeconds[(int)era] / 60.0 / t.eraJobs[(int)era]:0}";

    static string Share(CrewTally t, CrewTime what) => $"{t.time[(int)what] * 100.0 / System.Math.Max(1.0, t.Seconds):0}";

    static readonly string[] Works = { "Smokehouse", "LoomHouse", "SignalFire", "Longhouse", "ShipwrightsShed", "DredgedQuay" };

    static string Milestones(IEnumerable<Row> rows)
    {
        var sb = new StringBuilder("| seed | crew | hours (on the world's clock) | the canoe | the ship ordered | launched | smokehouse | loom house | signal fire | longhouse | shipwright's shed | dredged quay | second ship launched |\n|---|---|---|---|---|---|---|---|---|---|---|---|---|\n");
        foreach (var r in rows)
        {
            sb.Append($"| {r.seed} | {r.who} | {r.hours:0} ({r.worldHours:0}) | {H(r.t, PlayedCrew.Canoe)} | {H(r.t, PlayedCrew.ShipOrdered)} | {H(r.t, PlayedCrew.ShipLaunched)}");
            foreach (var w in Works) sb.Append($" | {H(r.t, w)}");
            sb.Append($" | {H(r.t, PlayedCrew.SecondLaunched)} |\n");
        }
        return sb.ToString();
    }

    static string Earnings(IEnumerable<Row> rows)
    {
        var sb = new StringBuilder("| seed | crew | hours | bronze a minute: raft | canoe | ship | all | minutes between paid jobs: raft | canoe | ship | all | jobs | asks taken | two on one voyage | dropped | failed | feasts fished | by asks in coin | in goods | cargo's profit |\n|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|\n");
        foreach (var r in rows)
        {
            var t = r.t;
            double minutes = t.Seconds / 60.0;
            sb.Append($"| {r.seed} | {r.who} | {r.hours:0} | {Rate(t, AskBoat.Raft)} | {Rate(t, AskBoat.Canoe)} | {Rate(t, AskBoat.Ship)} | {t.Earned / System.Math.Max(1.0, minutes):0.0} | {Gap(t, AskBoat.Raft)} | {Gap(t, AskBoat.Canoe)} | {Gap(t, AskBoat.Ship)} | {(t.jobs == 0 ? "-" : $"{minutes / t.jobs:0}")} | {t.jobs} | {t.taken} | {t.strung} | {t.dropped} | {r.failed} | {t.feasts} | {t.askCoins} | {t.inKind} | {t.cargoSold - t.cargoBought} |\n");
        }
        return sb.ToString();
    }

    static string Times(IEnumerable<Row> rows)
    {
        var sb = new StringBuilder("| seed | crew | hours | sailing % | ashore % | fishing % | waiting % | storms waited out ashore (5 min each) | turned back | ridden out | cargoLost | coins held | goods held (at worth) | hands | harm waiting |\n|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|\n");
        foreach (var r in rows)
        {
            var t = r.t;
            sb.Append($"| {r.seed} | {r.who} | {r.hours:0} | {Share(t, CrewTime.Sailing)} | {Share(t, CrewTime.Ashore)} | {Share(t, CrewTime.Fishing)} | {Share(t, CrewTime.Waiting)} | {t.stormWaits} | {t.turnedBack} | {t.riddenOut} | {t.cargoLost} | {r.held} | {r.goods} | {r.hands} | {r.harmWaiting} |\n");
        }
        return sb.ToString();
    }

    static bool Holds(Row r) => Misses(r) == "";

    static string Misses(Row r)
    {
        var m = new List<string>();
        if (r.shareEnd < EconomyTests.CrewShareFloor) m.Add($"the crew under {EconomyTests.CrewShareFloor}%");
        if (r.shareEnd > 33) m.Add("the crew over a third");
        if (r.climb >= 2) m.Add("still climbing");
        if (r.poorest > 10) m.Add("a chest poor");
        if (r.richestShare > 50) m.Add("a chest over half");
        if (Short(r) >= 10.0) m.Add("asks paid short");
        return string.Join(", ", m);
    }

    const double OneSeedBeyond = 0.2;

    static List<string> MissedOverSeeds(List<Row> rows)
    {
        var missed = new List<string>();
        void Ask(string what, System.Func<Row, double> of, double target, bool atLeast, bool under = false)
        {
            double middle = rows.Select(of).OrderBy(x => x).ElementAt(rows.Count / 2), far = target * (atLeast ? 1.0 - OneSeedBeyond : 1.0 + OneSeedBeyond);
            bool Meets(double v, double t) => atLeast ? v >= t : under ? v < t : v <= t;
            if (!Meets(middle, target)) missed.Add($"the middle seed: {what} ({middle:0.0}, {target:0.0} asked)");
            foreach (var r in rows)
                if (!Meets(of(r), far)) missed.Add($"seed {r.seed}: {what}, over a fifth beyond ({of(r):0.0}, {far:0.0} the most)");
        }
        Ask("the crew's share too small", r => r.shareEnd, EconomyTests.CrewShareFloor, true);
        Ask("the crew over a third", r => r.shareEnd, EconomyTests.CrewShareMost, false);
        Ask("still climbing", r => r.climb, 2.0, false, true);
        Ask("a chest poor", r => r.poorest, 10.0, false);
        Ask("a chest over half", r => r.richestShare, 50.0, false);
        Ask("asks paid short", Short, 10.0, false, true);
        return missed;
    }

    static double Short(Row r) => r.t.owedClaimed > 0 ? r.t.shortPaid * 100.0 / r.t.owedClaimed : 0.0;

    static string Steady(IEnumerable<Row> rows)
    {
        var sb = new StringBuilder("| seed | crew | hours | the crew's share of the coins % | climb, last 30 days (points) | longest days a chest under a tenth of its start | richest chest % | asks paid short % | not offered (beyond the givers' means) % | home | Rik | the downs | the cove | the harbour | the economy's targets |\n|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|\n");
        foreach (var r in rows)
        {
            sb.Append($"| {r.seed} | {r.who} | {r.hours:0} | {r.shareEnd} | {r.climb} | {r.poorest} | {r.richestShare} | {Short(r):0.0} | {(r.t.worth > 0 ? r.t.unbacked * 100.0 / r.t.worth : 0):0.0}");
            foreach (var ch in r.chests) sb.Append($" | {ch}");
            sb.Append($" | {(Holds(r) ? "hold" : "miss: " + Misses(r))} |\n");
        }
        return sb.ToString();
    }

    static string Spent(IEnumerable<Row> rows)
    {
        var sb = new StringBuilder();
        foreach (var r in rows) sb.AppendLine($"  seed {r.seed}, {r.who}, {r.hours:0} h: spent " + string.Join(", ", System.Linq.Enumerable.Select(r.t.spent, kv => $"{kv.Key} {kv.Value}")) + $"; home's market runs {r.t.marketRuns}, fetching {r.t.marketFetched}, home kept {r.t.marketHomeKept}");
        return sb.ToString();
    }

    [Test]
    public void TheHomeLaneToTheCityMeetsNoStormAndOtherWaysDo()
    {
        var sea = new Sea(1);
        var pace = AskPace.Default;
        int met = 0, otherMet = 0;
        for (double leaves = 1800.0; leaves < 10 * Hour; leaves += 900.0)
        {
            if (sea.Ahead(Home, Downs, pace.canoeReachKm, leaves, pace.canoeMetresASecond).met) met++;
            if (sea.Ahead(Home, Cove, pace.canoeReachKm, leaves, pace.canoeMetresASecond).met || sea.Ahead(Downs, Rik, pace.canoeReachKm, leaves, pace.canoeMetresASecond).met) otherMet++;
        }
        TestContext.Out?.WriteLine($"seed 1, 37 departures each way by canoe: home to the downs {sea.WayKm(Home, Downs, pace.canoeReachKm):0.0} km met {met} storms; home to the cove or the downs to Rik met one {otherMet} times; {sea.samples} samples of the weather");
        Assert.AreEqual(0, met, "the home lane is calm");
        Assert.Greater(otherMet, 0, "off the lane storms are met");
    }

    [Test]
    public void ALegTakesItsBoatsMinutesAndALandingItsOwn()
    {
        var sea = new Sea(1, false);
        var e = EconomyOf(1);
        var c = new PlayedCrew(e, sea, Home, Downs);
        var pace = AskPace.Default;
        float km = sea.WayKm(Home, Forest, pace.raftReachKm);
        Assert.Less(km, pace.raftReachKm);
        Assert.AreEqual(km * 1000.0 / pace.raftMetresASecond + c.crew.landMinutes * 60.0, c.WaySeconds(Home, Forest), 1e-6);
        Assert.IsTrue(double.IsInfinity(c.WaySeconds(Home, Harbour)) || sea.WayKm(Home, Harbour, pace.raftReachKm) > sea.KmBetween(Home, Harbour), "the raft goes far only by short legs");
        c.boat = AskBoat.Canoe;
        Assert.AreEqual(sea.WayKm(Home, Downs, pace.canoeReachKm) * 1000.0 / pace.canoeMetresASecond + c.crew.landMinutes * 60.0, c.WaySeconds(Home, Downs), 1e-6);
        Assert.AreEqual(21.0 / (12.5), 1.0 / c.crew.FishEachMinutes(pace.dayMinutes), 1e-6, "a fisher who reads the signs takes 21 fish in a day's fishing, 12.5 minutes of play");
    }

    [Test]
    public void TheSameSeedPlaysTheSameAndKeepsEveryCoin()
    {
        var a = Play(1, CrewPlays.Everything, 10);
        var b = Play(1, CrewPlays.Everything, 10);
        Assert.AreEqual(Fingerprint(a), Fingerprint(b));
        var other = Play(2, CrewPlays.Everything, 10);
        Assert.AreNotEqual(Fingerprint(a), Fingerprint(other));
        Assert.Greater(a.c.tally.jobs, 0);
    }

    [Test]
    public void FortyHoursOfTheCrewThatDoesEverything()
    {
        var r = Play(1, CrewPlays.Everything, 40);
        var rows = new[] { Snap(r, "everything", 1) };
        TestContext.Out?.WriteLine($"seed 1, 40 hours of play ({r.sea.samples} samples of the weather):");
        TestContext.Out?.WriteLine(Milestones(rows));
        TestContext.Out?.WriteLine(Earnings(rows));
        TestContext.Out?.WriteLine(Times(rows));
        TestContext.Out?.WriteLine(Steady(rows));
        TestContext.Out?.WriteLine(Spent(rows));
        var t = r.c.tally;
        Assert.That(t.reached[PlayedCrew.Canoe], Is.InRange(1.0 * Hour, 4.0 * Hour), "the canoe in its first hours");
        Assert.IsTrue(t.reached.ContainsKey(PlayedCrew.ShipOrdered), "the ship ordered within 40 hours");
        Assert.Greater(t.jobs, 10);
        Assert.Greater(t.strung, 0, "two asks lying the same way taken on one voyage");
        Assert.Greater(t.feasts, 0, "a feast's fish fished");
        Assert.Greater(t.stormWaits + t.turnedBack + t.riddenOut, 0, "storms met on the way");
        Assert.Greater(t.time[(int)CrewTime.Sailing], t.time[(int)CrewTime.Waiting]);
        TestContext.Out?.WriteLine($"home's chest at {r.c.played / Hour:0} hours: {r.e.At(Home).chest.coins} of the world's {r.world} ({r.e.At(Home).chest.coins * 100.0 / r.world:0.0}%)");
    }

    [Test]
    [Category("Long")]
    public void TheShipComesAtAboutEightHoursOverEightSeeds()
    {
        var launched = new List<double>();
        var sb = new StringBuilder();
        int early = 0, tookGoods = 0;
        for (int seed = 1; seed <= 8; seed++)
        {
            var t = Play(seed, CrewPlays.Everything, 40).c.tally;
            bool has = t.reached.TryGetValue(PlayedCrew.ShipLaunched, out double at);
            sb.AppendLine($"  seed {seed}: the canoe at {t.reached[PlayedCrew.Canoe] / Hour:0.0} h, the ship {(has ? $"at {at / Hour:0.0} h" : "not in 40 h")}; storms waited out {t.stormWaits}, turned back {t.turnedBack}, ridden out {t.riddenOut}; {t.marketRuns} market runs");
            launched.Add(has ? at : double.PositiveInfinity);
            if (!has || at >= 30.0 * Hour) continue;
            early++;
            if (t.marketRuns == 0) continue;
            tookGoods++;
            Assert.Greater(t.marketHomeKept, 0, $"seed {seed}");
        }
        Assert.GreaterOrEqual(tookGoods * 2, early, "K23: half the ships or more take home's goods to market\n" + sb);
        launched.Sort();
        double middle = 0.5 * (launched[3] + launched[4]);
        TestContext.Out?.WriteLine($"the ship launched, the middle of eight seeds at {middle / Hour:0.0} h:\n{sb}");
        Assert.That(middle, Is.InRange(6.0 * Hour, 12.0 * Hour), "K23: the ship still at about 8 hours, the middle of eight seeds (one seed alone swings from 4 to 33 hours on which asks lie where when a storm turns the crew back)\n" + sb);
        Assert.Less(launched[6], 40.0 * Hour, "seven seeds of eight launch the ship in 40 hours\n" + sb);
    }

    [Test]
    public void HurryingDoesNotMultiplyUpkeep()
    {
        int Days(CrewCosts costs, double hurry)
        {
            var c = new PlayedCrew(EconomyOf(1), new Sea(1, false), Home, Downs, CrewPlays.Everything, null, new CrewPace { costs = costs });
            var w = new Wear(1);
            c.wear.Add(w);
            c.Pass(8 * c.pace.DaySeconds, CrewTime.Sailing, hurry);
            return w.days;
        }
        Assert.AreEqual(8, Days(CrewCosts.ByWorldDay, 4.0), "K28: a day of wear each game day, hurried or not");
        Assert.AreEqual(2, Days(CrewCosts.ByPlayedMinutes, 4.0), "by the player's minutes, hurried four times");
        Assert.AreEqual(8, Days(CrewCosts.ByPlayedMinutes, 1.0), "by the player's minutes, not hurried");
        Assert.AreEqual(2, Days(CrewCosts.Lighter, 4.0), "at a quarter of the rate");
        Assert.AreEqual(2, Days(CrewCosts.Lighter, 1.0), "at a quarter of the rate whether hurried or not");
    }

    [Test]
    public void TheFirstHoursOfTheCrewsLog()
    {
        var e = EconomyOf(1);
        var c = new PlayedCrew(e, new Sea(1), Home, Downs);
        var sb = new StringBuilder();
        c.says = line => sb.AppendLine(line);
        c.Play(8 * Hour);
        TestContext.Out?.WriteLine("Seed 1, the first 8 hours of play (places: 0 home, 1 Rik, 2 the downs, 3 the cove, 4 the harbour, 5 the forest island):");
        TestContext.Out?.WriteLine(sb.ToString());
        Assert.Greater(sb.Length, 0);
    }

    static readonly (string name, System.Func<AskPace> pace, System.Func<CrewPace> crew, System.Func<ShipPrice> price)[] Levers =
    {
        ("as built", () => null, () => null, () => null),
        ("no hurrying at sea", () => null, () => new CrewPace { hurryTimes = 1f }, () => null),
        ("paid where the job is done", () => null, () => new CrewPace { paidWhereDone = true }, () => null),
        ("two bronze a minute", () => new AskPace { bronzeAMinute = 2f }, () => null, () => null),
        ("no boat upkeep", () => null, () => new CrewPace { wearHoursADay = 0 }, () => null),
        ("the ship at standing 2", () => null, () => null, () => new ShipPrice { standing = 2 }),
        ("paid where done, two a minute", () => new AskPace { bronzeAMinute = 2f }, () => new CrewPace { paidWhereDone = true }, () => null),
        ("those and standing 2", () => new AskPace { bronzeAMinute = 2f }, () => new CrewPace { paidWhereDone = true }, () => new ShipPrice { standing = 2 }),
    };

    [Test, Category("Long")]
    public void WhatWouldBringThePaceToTheOwnersReference()
    {
        var sb = new StringBuilder("The crew that does everything, 150 hours of play, seeds 1 to 3, each lever alone against the owner's reference (the canoe about 2 hours, the ship about 7, a paid job about every 25 minutes):\n| lever | seed | the canoe | the ship ordered | launched | first work | minutes between paid jobs | bronze a minute | the crew's share % | asks paid short % | the economy's targets |\n|---|---|---|---|---|---|---|---|---|---|---|\n");
        foreach (var lever in Levers)
            foreach (int seed in new[] { 1, 2, 3 })
            {
                var r = Play(seed, CrewPlays.Everything, 150, true, lever.pace(), lever.crew(), lever.price());
                var row = Snap(r, lever.name, seed);
                var t = row.t;
                double minutes = t.Seconds / 60.0;
                sb.AppendLine($"| {lever.name} | {seed} | {H(t, PlayedCrew.Canoe)} | {H(t, PlayedCrew.ShipOrdered)} | {H(t, PlayedCrew.ShipLaunched)} | {H(t, Works[0])} | {(t.jobs == 0 ? "-" : $"{minutes / t.jobs:0}")} | {t.Earned / System.Math.Max(1.0, minutes):0.0} | {row.shareEnd} | {Short(row):0.0} | {(Holds(row) ? "hold" : "miss: " + Misses(row))} |");
            }
        TestContext.Out?.WriteLine(sb.ToString());
    }

    [Test, Category("Long")]
    public void ThePacingTable()
    {
        var rows40 = new List<Row>();
        var rows150 = new List<Row>();
        var sb = new StringBuilder();
        foreach (int seed in new[] { 1, 2, 3 })
            foreach (var (plays, who) in new[] { (CrewPlays.Everything, "everything"), (CrewPlays.AsksOnly, "asks only"), (CrewPlays.TradeOnly, "trade only") })
            {
                var r = Play(seed, plays, 150);
                r.at40.who = who;
                rows40.Add(r.at40);
                rows150.Add(Snap(r, who, seed));
                sb.AppendLine($"  seed {seed}, {who}: {r.sea.samples} samples of the weather; the downs {r.sea.KmBetween(Home, Downs):0.0} km, Rik {r.sea.KmBetween(Home, Rik):0.0}, the cove {r.sea.KmBetween(Home, Cove):0.0}, the harbour {r.sea.KmBetween(Home, Harbour):0.0}, the forest island {r.sea.KmBetween(Home, Forest):0.0}; by canoe home to the downs {r.sea.WayKm(Home, Downs, AskPace.Default.canoeReachKm):0.0} km");
            }
        var all = new List<Row>(rows40);
        all.AddRange(rows150);
        TestContext.Out?.WriteLine("The runs:");
        TestContext.Out?.WriteLine(sb.ToString());
        TestContext.Out?.WriteLine("Hours of play to each thing bought:");
        TestContext.Out?.WriteLine(Milestones(all));
        TestContext.Out?.WriteLine("What it earned (asks' coins and goods at their worth, and cargo sold less bought), by the boat in use:");
        TestContext.Out?.WriteLine(Earnings(all));
        TestContext.Out?.WriteLine("Where the time went, and what it holds:");
        TestContext.Out?.WriteLine(Times(all));
        TestContext.Out?.WriteLine("The economy with this crew:");
        TestContext.Out?.WriteLine(Steady(all));
        TestContext.Out?.WriteLine(Spent(all));
        foreach (var rows in new[] { rows40, rows150 })
            foreach (var who in new[] { "everything", "asks only", "trade only" }) TestContext.Out?.WriteLine(Kinds(who, rows.FindAll(x => x.who == who)));
    }

    sealed class Rules
    {
        public string name;
        public System.Func<AskPace> pace = () => null;
        public System.Func<CrewPace> crew = () => null;
        public System.Func<ShipPrice> price = () => null;
        public bool peopledOnly = true;
        public float askIslandsKm;
    }

    static AskPace Before(System.Action<AskPace> also = null)
    {
        var p = new AskPace { onDelivery = false, nearAsks = 0, nearMost = 6, canoeStandingTimes = 1f, deliveredStanding = 0 };
        also?.Invoke(p);
        return p;
    }

    static readonly Rules[] Changes =
    {
        new Rules { name = "before (K09)", pace = () => Before(), crew = () => new CrewPace { costs = CrewCosts.ByWorldDay, forgetDays = 0, leaveUnsold = false, shipKitAtCity = false, pileAtHome = false, onTheWayToTheShip = false, oldestFirst = false }, peopledOnly = false },
        new Rules { name = "0. the crew mended (forgets a board's pay after 6 days, leaves what it cannot sell, carries only the ship's goods the city lacks, piles the canoe's timber at home, takes only asks on its way while it fetches the ship's goods, does the oldest ask first)", pace = () => Before(), crew = () => new CrewPace { costs = CrewCosts.ByWorldDay }, peopledOnly = false },
        new Rules { name = "1. pay on delivery", pace = () => Before(p => p.onDelivery = true), crew = () => new CrewPace { costs = CrewCosts.ByWorldDay } },
        new Rules { name = "2. more asks nearby", pace = () => Before(p => { p.nearAsks = AskPace.Default.nearAsks; p.nearMost = AskPace.Default.nearMost; }), crew = () => new CrewPace { costs = CrewCosts.ByWorldDay }, peopledOnly = false, askIslandsKm = AskPace.Default.nearKm },
        new Rules { name = "3a. costs by the player's minutes", pace = () => Before(), crew = () => new CrewPace { costs = CrewCosts.ByPlayedMinutes }, peopledOnly = false },
        new Rules { name = "3b. costs at a quarter the rate", pace = () => Before(), crew = () => new CrewPace { costs = CrewCosts.Lighter, lighterTimes = 4f }, peopledOnly = false },
        new Rules { name = "4a. standing double in the canoe", pace = () => Before(p => p.canoeStandingTimes = 2f), crew = () => new CrewPace { costs = CrewCosts.ByWorldDay }, peopledOnly = false },
        new Rules { name = "4b. delivering to the city counts (with 1)", pace = () => Before(p => { p.onDelivery = true; p.deliveredStanding = 1; }), crew = () => new CrewPace { costs = CrewCosts.ByWorldDay } },
        new Rules { name = "all together", askIslandsKm = AskPace.Default.nearKm },
        new Rules { name = "all, costs by the player's minutes instead", crew = () => new CrewPace { costs = CrewCosts.ByPlayedMinutes }, askIslandsKm = AskPace.Default.nearKm },
        new Rules { name = "all but pay on delivery", pace = () => new AskPace { onDelivery = false }, peopledOnly = false, askIslandsKm = AskPace.Default.nearKm },
        new Rules { name = "all but more asks nearby", pace = () => new AskPace { nearAsks = 0, nearMost = 6 } },
        new Rules { name = "all but standing double in the canoe", pace = () => new AskPace { canoeStandingTimes = 1f }, askIslandsKm = AskPace.Default.nearKm },
        new Rules { name = "all but delivered standing", pace = () => new AskPace { deliveredStanding = 0 }, askIslandsKm = AskPace.Default.nearKm },
    };

    static readonly int[] FiveSeeds = { 1, 2, 3, 4, 5 };

    static string Gap(CrewTally t, params AskBoat[] eras)
    {
        double s = 0.0;
        int jobs = 0;
        foreach (var e in eras)
        {
            s += t.eraSeconds[(int)e];
            jobs += t.eraJobs[(int)e];
        }
        return jobs == 0 ? "-" : $"{s / 60.0 / jobs:0}";
    }

    static (Row at40, Row at150, Run run) PlayRules(Rules rules, int seed)
    {
        var sea = new Sea(seed, true, rules.peopledOnly, rules.askIslandsKm);
        var r = Play(seed, CrewPlays.Everything, 150, true, rules.pace(), rules.crew(), rules.price(), sea);
        return (r.at40, Snap(r, rules.name, seed), r);
    }

    static string PaceRow(Rules rules, int seed, Row a, Row b) =>
        $"| {rules.name} | {seed} | {H(b.t, PlayedCrew.Canoe)} | {H(b.t, PlayedCrew.ShipOrdered)} | {Gap(b.t, AskBoat.Raft)} | {Gap(b.t, AskBoat.Canoe)} | {Gap(b.t, AskBoat.Raft, AskBoat.Canoe)} | {Gap(b.t, AskBoat.Ship)} | {a.shareEnd} / {b.shareEnd} | {b.climb} | {b.poorest} | {b.richestShare} | {Short(b):0.0} | {(Holds(a) ? "hold" : Misses(a))} | {(Holds(b) ? "hold" : Misses(b))} |";

    const string PaceHead = "| rules | seed | the canoe (h) | the ship ordered (h) | minutes a paid job: raft | canoe | raft and canoe | ship | the crew's share %, 40 h / 150 h | climb | longest poor | richest % | short % | economy at 40 h | economy at 150 h |\n|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|";

    [Test, Category("Long")]
    public void ThePaceAgainstTheReference()
    {
        var sb = new StringBuilder("The crew that does everything, 40 and 150 hours of play, seeds 1 to 5, each rule of K29 alone and together, against the owner's reference (the canoe at 1.5 to 3 h, the ship ordered at 5 to 9, a paid job every 20 to 35 minutes in the raft's and the canoe's eras):\n");
        foreach (int seed in FiveSeeds)
        {
            var sea = new Sea(seed);
            sb.AppendLine($"  seed {seed}: the city {sea.KmBetween(Home, Downs):0.0} km off, by canoe {sea.WayKm(Home, Downs, AskPace.Default.canoeReachKm):0.0} km; Rik {sea.KmBetween(Home, Rik):0.0}, the cove {sea.KmBetween(Home, Cove):0.0}, the harbour {sea.KmBetween(Home, Harbour):0.0}, the forest island {sea.KmBetween(Home, Forest):0.0}; {new Sea(seed, true, true, AskPace.Default.nearKm).Places.Count - 6} more islands within a raft's reach of a settlement");
        }
        sb.AppendLine(PaceHead);
        var missed = new List<string>();
        var kinds = new StringBuilder();
        foreach (var rules in Changes)
        {
            var at40 = new List<Row>();
            var at150 = new List<Row>();
            foreach (int seed in FiveSeeds)
            {
                var (a, b, _) = PlayRules(rules, seed);
                at40.Add(a);
                at150.Add(b);
                sb.AppendLine(PaceRow(rules, seed, a, b));
            }
            if (rules.name == "all together") missed.AddRange(MissedOverSeeds(at150));
            kinds.AppendLine(Kinds(rules.name, at40)).AppendLine(Kinds(rules.name, at150));
        }
        TestContext.Out?.WriteLine(sb.ToString());
        TestContext.Out?.WriteLine(kinds.ToString());
        Assert.IsEmpty(missed, "the economy's targets at 150 hours, the middle seed of five and no seed over a fifth beyond, on K29's rules");
    }

    [Test, Category("Long")]
    public void TheEconomysTargetsHoldAtAHundredAndFiftyHoursWithABarterVillageAndHomesMarketRuns()
    {
        var rules = System.Array.Find(Changes, x => x.name == "all together");
        var sb = new StringBuilder(PaceHead + "\n");
        var rows = new List<Row>();
        foreach (int seed in FiveSeeds)
        {
            int far = -1;
            var r = Play(seed, CrewPlays.Everything, 150, true, rules.pace(), rules.crew(), rules.price(), new Sea(seed, true, rules.peopledOnly, rules.askIslandsKm), (e, sea) =>
            {
                far = sea.AddFar();
                Barter.Add(e, sea, far, SettlementKind.Village, sea.GoodsOf(far), FarFish);
            });
            Assert.GreaterOrEqual(far, 0, $"seed {seed}: a barter village");
            var b = Snap(r, "with a barter village", seed);
            sb.AppendLine(PaceRow(new Rules { name = "with a barter village" }, seed, r.at40, b) + $" trade runs {b.t.swapRuns}, gaining {b.t.swapGain}; market runs {b.t.marketRuns}");
            rows.Add(b);
        }
        TestContext.Out?.WriteLine(sb.ToString());
        Assert.IsEmpty(MissedOverSeeds(rows), "the economy's targets at 150 hours with a barter village and home's market runs, K29's rules\n" + sb);
    }
}
