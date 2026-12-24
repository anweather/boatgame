// A crew of one or two played through its first three hours from the wreck cay (the brief of 2026-12-22): it builds the raft, crosses to the village, reads each place's board, takes the asks its kind of crew would, sails there at its boat's pace in the seed's own weather by the game's hurry rules, does them, comes back, is paid and spends. Every rule is the game's own class: AskBoard, Journal, Economy, Shipyard, Provisions, Hurry, the weather; this file holds the clock, the passages and the work; EveningChoice what it chooses.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed partial class EveningCrew
{
    const double Step = 60.0, MostPassage = 5 * 3600.0, MostWait = 2 * 3600.0, SignsForget = 600.0, LooksBack = 1500.0;
    const float DeckEye = 2.5f, BeachEye = 2.5f, StormLead = 900f, Harms = 1f / 3f, NightSun = -0.1f;
    const string Parcel = "parcel", Passenger = "passenger", Water = "fresh water";

    public readonly Evening e = new();
    public readonly EveningWorld world;
    public readonly EveningSea sea;
    public readonly EveningWeather weather;
    public readonly EveningRules rules;
    public readonly Temper temper;
    public readonly Economy economy;
    public readonly Journal journal = new();
    public readonly Hoard purse = new(HoardKind.Purse), chest = new(HoardKind.Chest), cargo = new(HoardKind.Strongbox), kit = new(HoardKind.Strongbox), kept = new(HoardKind.Chest);
    public readonly Provisions provisions = new();
    public readonly Shipyard yard;
    public readonly List<Harm> harm = new();
    public readonly int players;
    public double now, played;
    public AskBoat boat = AskBoat.Raft;
    int at = EveningWorld.WreckKey, day, cargoTo = -1;
    Vector2 pos;
    double foodClock, signPlayed = double.NaN, signWorld, signLast, windPlayed = double.NaN;
    bool under, galing, held, finished, carriesAll;
    float raftReach, reachNow;
    double mostPassage = MostPassage;

    partial void Ticked(double world, double real, string what);
    partial void Rigged(ref float metresASecond, SeaNow sea, Vector2 heading);
    partial void Holds(ref float kg);
    partial void AtPort(Settlement s);
    partial void ToTheShip(ref bool gone);
    partial void TakesNone(ref bool none);
    partial void ShipKit(string good, ref int count);
    partial void ShipHeld(ref bool blocked);
    partial void WorkedOn(Ask a);
    partial void Hung(List<Ask> board);
    partial void Began(int to);
    partial void Came(int to);
    partial void WentAshore(Isle isle);
    partial void Cares(ref float forCoins, ref int forNew);
    partial void Dares(ref float km);
    partial void Climbs(ref bool climbs);
    partial void Shelters(ref bool heeds);
    partial void CameUp(Isle isle);
    partial void RidesOut(ref float metresASecond, SeaNow sea, Vector2 heading);
    partial void Restless(ref bool none);
    partial void LyingElsewhere(ref long coins);
    partial void LeftBehind(string good, int count);
    partial void OnTheStick(string good, ref bool cut);
    partial void Hears(double seconds, double real);
    partial void Follows(ref bool gone);
    partial void WantsToGo(ref bool wonders);
    readonly List<(double played, double world, Vector2 at)> track = new();
    public readonly List<Passed> passed = new();
    readonly long coinsAtStart;
    readonly Dictionary<string, Ask> known = new();
    readonly Dictionary<string, Offered> noted = new();
    readonly Dictionary<string, double> takenAt = new();
    readonly HashSet<string> dropped = new(), done = new();
    readonly HashSet<int> told = new();

    static readonly int Home = EveningWorld.HomeKey;

    public EveningCrew(EveningWorld world, EveningWeather weather, Temper temper, int players, EveningRules rules)
    {
        this.world = world;
        this.weather = weather;
        this.temper = temper;
        this.players = players;
        this.rules = rules;
        sea = new EveningSea(world);
        e.seed = world.seed;
        e.players = players;
        e.crew = temper.name;
        economy = new Economy(world.seed);
        foreach (var i in world.isles)
        {
            if (i.people == null) continue;
            economy.Add(i.key == Home ? Settlement.Home(world.seed, i.key, i.Goods, i.Fish) : Settlement.Make(world.seed, i.key, i.people.Value, i.Goods, i.Fish));
        }
        economy.At(Home).works = new VillageWorks(Home, world.city) { wornInDay = false };
        if (rules.homeLane && world.city >= 0) economy.Lane(Home, world.city);
        economy.reserveMilli = rules.reserveMilli;
        economy.marketCapsPay = rules.marketCapsPay;
        yard = new Shipyard(world.city, rules.price);
        raftReach = rules.pace.raftReachKm;
        if (rules.canoeKitKept)
            foreach (var g in Shipyard.GoodsFor(Build.Canoe)) economy.At(Home).chest.MoveGood(kept, g.good, g.count);
        journal.deliveredStanding = rules.pace.deliveredStanding;
        pos = sea.Of(at).centre;
        coinsAtStart = Coins;
        if (world.city >= 0) e.cityKm = (int)sea.KmBetween(Home, world.city);
    }

    long Coins
    {
        get
        {
            long coins = economy.Coins(purse, chest, cargo, kit, kept, provisions.stores);
            LyingElsewhere(ref coins);
            return coins;
        }
    }

    public float Reach => reachNow > 0f ? reachNow : boat == AskBoat.Raft ? raftReach : boat == AskBoat.Canoe ? rules.pace.canoeReachKm : 1000f;

    float Hour => rules.weather.HourAt(now, 0f);

    int Held => purse.coins + chest.coins;

    float Carried => new[] { purse, cargo, kit, provisions.stores }.Sum(h => h.goods.Sum(g => g.Value * Goods.Of(g.Key).kg));

    float Room => Hold - Carried;

    float Hold
    {
        get
        {
            float kg = Ashore.Kg(boat);
            Holds(ref kg);
            return kg;
        }
    }

    bool Over => played >= e.length || finished;

    void Say(string text) => e.log.Add((played, now, text));

    void New(string kind, string what) => e.seen.Add((played, kind, what));

    void Spent(string what, int coins)
    {
        if (coins > 0) e.spent[what] = (e.spent.TryGetValue(what, out var n) ? n : 0) + coins;
    }

    public Evening Play()
    {
        Begin();
        for (int guard = 0; !Over && guard < 5000; guard++)
        {
            double was = now;
            Call();
            if (Over) break;
            Onward();
            if (now <= was) Pass(Step, 1.0, "waiting");
        }
        e.standing = world.city >= 0 ? journal.Standing(world.city) : 0;
        e.coins = Held;
        e.worldSeconds = now;
        foreach (var a in journal.asks)
            if (a.state == AskState.Failed && noted.TryGetValue(a.id, out var o)) o.failed = true;
        if (Coins != coinsAtStart) throw new InvalidOperationException($"seed {e.seed}: {coinsAtStart} coins at the start, {Coins} at the end");
        return e;
    }

    void Begin()
    {
        sea.sighted.Add(EveningWorld.WreckKey);
        sea.sighted.Add(Home);
        sea.visited.Add(EveningWorld.WreckKey);
        sea.visited.Add(Home);
        New("landed", "the wreck cay");
        Say($"{(players == 1 ? "You wake" : "The two of you wake")} wrecked on a low cay. Smoke stands over the water: a village.");
        Pass((players == 1 ? Ashore.RaftBuiltByOne : Ashore.RaftBuiltByTwo) * 60.0, 1.0, "ashore");
        Say("The raft is built from what washed up: logs, a mast, a strip of sail.");
        New("boat", "the raft");
        Pass(Ashore.FirstCrossing * 60.0, 1.0, "sailing");
        Say("Off the dock a dark band comes down the wind; the gust takes the mast and you row the last of it.");
        New("weather", "the first gust");
        New("landed", "the village");
        at = Home;
        pos = sea.Of(Home).centre;
        Pass(Ashore.NewMast * 60.0, 1.0, "ashore");
        Pass(Ashore.HomeHill * 60.0, 1.0, "ashore");
        LookRound(sea.Of(Home).peak + BeachEye, "from the hill over the village");
    }

    void Pass(double seconds, double times, string what)
    {
        times = Math.Max(1.0, times);
        for (int guard = 0; seconds > 1e-6 && guard < 10000; guard++)
        {
            double step = Math.Min(seconds, (day + 1) * GameDay.Seconds - now);
            passed.Add(new Passed(played, step / times, now, step, pos, at, what));
            now += step;
            seconds -= step;
            played += step / times;
            e.time[what] = (e.time.TryGetValue(what, out var t) ? t : 0.0) + step / times;
            Ticked(step, step / times, what);
            Hears(step, step / times);
            foodClock += step / CrewPace.Default.lighterTimes;
            if (foodClock >= GameDay.Seconds)
            {
                foodClock -= GameDay.Seconds;
                provisions.Eat(players);
                economy.At(Home).works.Wear();
            }
            if (now < (day + 1) * GameDay.Seconds - 1e-6) continue;
            now = Math.Max(now, (day + 1) * GameDay.Seconds);
            day++;
            economy.Day();
        }
        foreach (var a in journal.Lapse(now))
        {
            if (dropped.Contains(a.id)) continue;
            Say($"Too late now for {Short(a)}.");
            noted[a.id].failed = true;
        }
        foreach (var a in Active())
            if (now - takenAt[a.id] > CrewPace.Default.dropAfterDays * GameDay.Seconds) dropped.Add(a.id);
        e.purse.Add((played, Held, Blocked));
    }

    List<Ask> Active() => journal.asks.Where(a => (a.state == AskState.Taken || a.state == AskState.Done) && !dropped.Contains(a.id)).ToList();

    void Record(DeedKind kind, string what, int where, int count) => journal.Record(new Deed(kind, what, where, count, now));

    bool Daylight(SeaNow s) => s.sun > NightSun;

    void LookRound(float eye, string from)
    {
        var s = weather.At(pos, now);
        if (!Daylight(s)) return;
        var fresh = new List<Isle>();
        foreach (var i in world.isles)
        {
            if (sea.sighted.Contains(i.key) || !sea.Sees(pos, eye, s.see, i)) continue;
            sea.sighted.Add(i.key);
            Record(DeedKind.Sighted, "", i.key, 1);
            fresh.Add(i);
        }
        if (fresh.Count == 0) return;
        New("sighted", string.Join(", ", fresh.Select(i => i.name)));
        Say(fresh.Count == 1 ? $"New land {from}: {Called(fresh[0].key)}." : $"New land {from}: {fresh.Count} islands, the nearest {Called(fresh.OrderBy(i => (i.centre - pos).magnitude).First().key)}.");
    }

    float SpeedFor(Vector2 from, Vector2 to) => Speed(weather.At(from, now), (to - from).normalized);

    float Speed(SeaNow s, Vector2 heading)
    {
        float v = BoatWay.MetresASecond(boat, s, heading);
        Rigged(ref v, s, heading);
        RidesOut(ref v, s, heading);
        return v;
    }

    float LandNear(Vector2 p) => world.isles.Min(i => (i.centre - p).magnitude - i.land);

    static bool Storming(SeaNow s) => s.comes || s.overhead;

    static bool HurryStops(SeaNow s) => s.signs == Hurry.Why.Storm;

    bool HeedsSigns
    {
        get
        {
            bool heeds = temper.heedsSigns;
            Shelters(ref heeds);
            return heeds;
        }
    }

    void WaitOutWeather()
    {
        var s = weather.At(pos, now);
        bool storm = HeedsSigns && Storming(s);
        if (!storm && s.level < BoatWay.Gale) return;
        double was = now;
        if (storm) e.stormsWaited++;
        while (!Over && now - was < MostWait)
        {
            s = weather.At(pos, now);
            if (!(HeedsSigns && Storming(s)) && s.level < BoatWay.Gale) break;
            Pass(300.0, Ashore.RestTimes, "waiting for weather");
        }
        Say(storm ? $"The sky says storm. {Crew} stayed ashore {(now - was) / 60.0 / Ashore.RestTimes:0} minutes until it had gone by." : $"Too much wind to put out; {(now - was) / 60.0 / Ashore.RestTimes:0} minutes' wait.");
    }

    string Crew => players == 1 ? "You" : "The two of you";

    bool Go(int to)
    {
        WaitOutWeather();
        if (Over) return false;
        var way = sea.Way(at, to, Reach);
        if (way == null) return false;
        BuyCargo(to);
        Began(to);
        double began = played, world0 = now;
        for (int k = 1; k < way.Count; k++)
        {
            var from = sea.Of(way[k - 1]);
            var next = sea.Of(way[k]);
            var dir = (next.centre - from.centre).normalized;
            float gone = Mathf.Min(from.land, (next.centre - from.centre).magnitude * 0.45f);
            pos = from.centre + dir * gone;
            float length = sea.LegKm(way[k - 1], way[k]) * 1000f + (k > 1 ? EveningSea.RoundAnIsleKm * 1000f : 0f);
            if (Sail(pos + dir * length, null, way[k])) continue;
            return false;
        }
        e.passages.Add((played - began) / 60.0);
        Arrive(to, $"{(boat == AskBoat.Raft ? "The raft" : boat == AskBoat.Canoe ? "The canoe" : "The ship")} came in at {(sea.visited.Contains(to) ? Called(to) : "a new shore")} after {(played - began) / 60.0:0} minutes ({(now - world0) / 3600.0:0.0} hours by the sun's clock).");
        return true;
    }

    bool Sail(Vector2 goal, Func<bool> until, int landfall)
    {
        double began = now;
        track.Clear();
        while (now - began < mostPassage && !Over)
        {
            var left = goal - pos;
            if (left.magnitude < 1f || until != null && until()) return true;
            var s = weather.At(pos, now);
            track.Add((played, now, pos));
            if (Meet(s) && HeedsSigns && landfall >= 0 && Shelter(goal)) return false;
            float v = Speed(s, left.normalized);
            double dt = v > 0.01f ? Math.Min(Step, left.magnitude / v) : Step;
            held |= HurryStops(s);
            if (!Storming(s)) held = false;
            bool stopped = HurryStops(s) || landfall >= 0 && left.magnitude < Hurry.Ahead(v);
            float top = stopped ? 1f : Hurry.TopFor(LandNear(pos) / rules.landShare, float.PositiveInfinity, v);
            Pass(dt, top, "sailing");
            pos += left.normalized * (float)(v * dt);
            e.km += v * dt / 1000.0;
            LookRound(DeckEye, "from the deck");
        }
        if (Over) return true;
        Say($"No way made for hours; {Crew.ToLowerInvariant()} gave the passage up.");
        Arrive(world.isles.Where(i => sea.sighted.Contains(i.key)).OrderBy(i => (i.centre - pos).magnitude - i.land).First().key);
        return false;
    }

    bool Meet(SeaNow s)
    {
        bool sign = s.comes;
        bool first = false;
        if (sign || s.overhead)
        {
            if (double.IsNaN(signPlayed))
            {
                first = true;
                signPlayed = played;
                signWorld = now;
                if (!s.overhead) Say("High cloud thickens and the light goes grey: a storm is on its way.");
            }
            signLast = now;
        }
        else if (now - signLast > SignsForget) signPlayed = double.NaN;
        if (s.overhead && !under) Struck(s);
        under = s.overhead;
        if (s.level >= 3f)
        {
            if (double.IsNaN(windPlayed)) windPlayed = played;
        }
        else windPlayed = double.NaN;
        bool gale = s.level >= BoatWay.Gale && !s.overhead;
        if (gale && !galing) e.dangers.Add(new Danger { played = played, warnedPlayed = played - windPlayed, size = s.level });
        galing = gale;
        return first;
    }

    void Struck(SeaNow s)
    {
        e.dangers.Add(Before(new Danger { played = played, warnedPlayed = played - signPlayed, warnedWorld = now - signWorld, size = s.size, storm = true, stopped = held }));
        if (e.seen.All(x => x.what != "a storm")) New("weather", "a storm");
        if (s.size < Harms)
        {
            Say("Rain comes down over the boat, no worse than wet.");
            Record(DeedKind.Weathered, "storm", Deed.AtSea, 1);
            return;
        }
        Record(DeedKind.Weathered, "storm", Deed.AtSea, 1);
        harm.Add(boat == AskBoat.Raft ? Harm.Holed : Harm.PartedLine);
        bool lost = boat == AskBoat.Raft && cargo.goods.Count > 0;
        if (boat == AskBoat.Raft) cargo.goods.Clear();
        Say($"A {Storms.Kind(s.size)} storm is on the boat. No way can be made; {(boat == AskBoat.Raft ? "a log splits" : "a line parts")}{(lost ? " and the cargo goes over the side" : "")}.");
    }

    Danger Before(Danger d)
    {
        double left = track[0].world;
        for (double back = now; back > now - LooksBack; back -= EveningWeather.Every)
        {
            int k = back <= left ? 0 : track.FindLastIndex(t => t.world <= back);
            double before = played - track[k].played + Math.Max(0.0, left - back);
            var (comes, veil, tower) = weather.SignsAt(track[k].at, back);
            if (comes) d.comesBefore = before;
            if (veil) d.veilBefore = before;
            if (tower) d.towerBefore = before;
        }
        return d;
    }

    bool Shelter(Vector2 goal)
    {
        var near = world.isles.Where(i => sea.sighted.Contains(i.key)).OrderBy(i => (i.centre - pos).magnitude - i.land).First();
        float metres = Mathf.Max(0f, (near.centre - pos).magnitude - near.land), v = Mathf.Max(0.3f, SpeedFor(pos, near.centre));
        if (metres / v > StormLead || (goal - pos).magnitude <= metres) return false;
        e.turnedBack++;
        Say($"{Crew} ran for {Called(near.key)}.");
        Pass(metres / v, 1.0, "sailing");
        e.km += metres / 1000.0;
        Arrive(near.key);
        return true;
    }

    void Arrive(int to, string how = null)
    {
        at = to;
        pos = sea.Of(to).centre;
        Pass(Ashore.Land(boat), 1.0, "ashore");
        if (how != null) Say(how);
        e.landed++;
        Came(to);
        if (sea.sighted.Add(to)) Record(DeedKind.Sighted, "", to, 1);
        if (!sea.visited.Add(to)) return;
        var i = sea.Of(to);
        New("landed", i.name);
        Say($"First time ashore at {i.name}: {i.Biome.name.ToLowerInvariant()}{(i.draw.Length > 0 ? $", {i.draw}" : "")}{(i.people == null ? "; nobody lives here" : "")}.");
        if (to == world.city) e.cityAt = played;
        WentAshore(i);
        bool climbs = temper.climbs;
        Climbs(ref climbs);
        if (climbs)
        {
            Pass(Ashore.Hilltop * 60.0, 1.0, "ashore");
            CameUp(i);
            LookRound(i.peak + BeachEye, $"from the top of {i.name}");
        }
    }

    string Called(int place)
    {
        if (place == Home) return "the village";
        var i = sea.Of(place);
        if (sea.Of(place).HandMade || sea.visited.Contains(place)) return i.name;
        var d = i.centre - pos;
        string[] winds = { "north", "north-east", "east", "south-east", "south", "south-west", "west", "north-west" };
        int k = Mathf.RoundToInt(Mathf.Repeat(Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg, 360f) / 45f) % 8;
        return $"an island {Mathf.Max(0.1f, (d.magnitude - i.land) / 1000f):0.0} km {winds[k]}";
    }
}
