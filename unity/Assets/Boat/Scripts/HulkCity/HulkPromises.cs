using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;

// What a city of hulks promises (#1794), each asked of the laid plan and told with what is wrong and where: ships that lie clear of each other with water under them and their bows to the swell of their own place; every door and deck walked to from the landing by more than one way round, with no dead end but for a reason and no ladder; nothing between two riding ships torn by the swell the place gets, asked at sixteen moments of it, and how much more they would bear; the fires downwind; a berth a ship can come to.
public sealed class HulkPromises
{
    public sealed class Promise
    {
        public string name, found;
        public readonly List<string> wrong = new();
    }

    public const int Moments = 16;
    public const float Lap = 0.3f, BrowEasy = 0.45f, BrowStep = 0.62f, PlankEasy = 0.42f, PlankStep = 1.05f, GangwayEasy = 0.42f, StreetEasy = 0.12f;
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public readonly HulkCity city;
    public readonly List<Promise> all = new();

    public int Wrong => all.Sum(p => p.wrong.Count);

    HulkLandingPlan Plan => city.Plan;

    Promise Asked(string name)
    {
        var p = new Promise { name = name };
        all.Add(p);
        return p;
    }

    static string F(string format, params object[] with) => string.Format(Inv, format, with);

    public HulkPromises(HulkCity city)
    {
        this.city = city;
        Homes();
        Clear();
        Water();
        Bows();
        var net = new HulkNet(Plan);
        Walked(net);
        Rounds(net);
        Ends();
        Steep();
        Holds();
        Smoke();
        Berth();
        Breaks();
        Ashore();
    }

    void Homes()
    {
        var p = Asked("homes");
        p.found = $"{city.pack.Homes} in {city.pack.moored.Count(m => m.homes > 0)} ships";
        if (city.pack.Homes < 120) p.wrong.Add($"{city.pack.Homes} homes are no city");
        var t = Asked("a ship for every trade");
        var missing = city.recipe.trades.Concat(city.recipe.works).Where(n => Plan.buildings.All(b => b.household.name != n)).ToList();
        t.found = $"{city.recipe.trades.Length + city.recipe.works.Length - missing.Count} of {city.recipe.trades.Length + city.recipe.works.Length}";
        t.wrong.AddRange(missing.Select(m => $"{m} has no berth"));
    }

    void Clear()
    {
        var p = Asked("no ship on another or in a way");
        p.wrong.AddRange(HulkLanding.Faults(Plan));
        p.found = $"{Plan.buildings.Count} ships";
    }

    void Water()
    {
        var p = Asked("water enough under every ship");
        float least = float.MaxValue;
        foreach (var b in Plan.buildings)
        {
            float under = city.water.Under(city.place.World(b.at)), needs = HulkCity.NeedsUnder(b, city.recipe);
            least = Mathf.Min(least, under - needs);
            if (under < needs) p.wrong.Add(F("{0} has {1:0.0} m under her and wants {2:0.0}", b.household.name, under, needs));
        }
        p.found = F("the least is {0:0.0} m more than she needs; {1:0.0} m under the flagship", least, city.water.Under(city.place.at));
    }

    void Ashore()
    {
        var p = Asked("a way ashore on foot");
        p.found = Plan.Way(HulkShoreWalk.Name) is { } w ? F("{0:0} m of walk on casks to the beach", HulkLanding.LengthOf(w.line)) : F("none, the shore is {0:0} m off: by boat", city.place.shore);
    }

    static Vector2 Head(SettlementBuilding b) => b.kit switch
    {
        HulkLandingKit.HighStern => -b.front,
        HulkLandingKit.Flagship => b.front,
        _ => (b.mirrored ? -1f : 1f) * b.Across is var a && a.y < 0f ? a : -a,
    };

    void Bows()
    {
        var p = Asked("bows to the swell of their own place");
        float sum = 0f, most = 0f;
        int n = 0;
        foreach (var b in Plan.buildings.Where(b => b.kit is HulkLandingKit.HighStern or HulkLandingKit.Broadside or HulkLandingKit.Flagship))
        {
            float off = Vector2.Angle(city.place.Way(Head(b)), city.water.SwellAt(city.place.World(b.at)).from);
            sum += off;
            n++;
            most = Mathf.Max(most, off);
            if (off > 35f) p.wrong.Add(F("{0} lies {1:0} degrees across it", b.household.name, off));
        }
        p.found = F("{0:0} degrees off on average, {1:0} at most, of {2} ships", sum / n, most, n);
    }

    static int Landed(HulkNet net, HulkLandingPlan plan) => net.Near(plan.Way(HulkLanding.FingerName).line[1], w => w.name == HulkLanding.FingerName);

    int DoorOf(HulkNet net, SettlementBuilding b) => b.kit == HulkLandingKit.Flagship ? net.Near(b.at, w => w.kind == HulkWayKind.Deck && w.name.StartsWith(HulkLanding.Flag)) : net.Near(HulkLanding.DoorOf(b), w => w.name == $"{b.household.name}'s brow");

    void Walked(HulkNet net)
    {
        var p = Asked("doors walked to from the landing");
        var (far, _) = net.From(Landed(net, Plan));
        var doors = Plan.buildings.Select(b => (b, far: far[DoorOf(net, b)])).ToList();
        foreach (var d in doors.Where(d => d.far > 1e6f)) p.wrong.Add($"nobody gets to {d.b.household.name}");
        var there = doors.Where(d => d.far <= 1e6f).Select(d => d.far).OrderBy(x => x).ToList();
        p.found = F("{0} of {1}; {2:0} m to the middle one, {3:0} m to the farthest", there.Count, doors.Count, there[there.Count / 2], there[^1]);
        foreach (var w in Plan.ways.Where(w => w.kind == HulkWayKind.Door && Vector2.Distance(w.line[^1], w.line[^2]) > 3.4f)) p.wrong.Add(F("{0} is {1:0.0} m long", w.name, Vector2.Distance(w.line[^1], w.line[^2])));
    }

    void Rounds(HulkNet net)
    {
        var p = Asked("more than one way round to a door");
        int root = net.Near(Plan.Way(HulkLanding.FingerName).line[0], w => w.name == HulkPack.Quay);
        var single = net.OneWay(root);
        int all_ = 0, lone = 0;
        foreach (var b in Plan.buildings.Where(b => b.kit != HulkLandingKit.Flagship))
        {
            all_++;
            int onto = net.Near(Plan.Way($"{b.household.name}'s brow").line[^1], w => w.Afloat);
            if (!single[onto]) continue;
            lone++;
            if (!city.recipe.works.Contains(b.household.name)) p.wrong.Add($"one raft adrift cuts off {b.household.name}");
        }
        p.found = $"{all_ - lone} of {all_}; the {lone} on the float are meant to be cut loose";
    }

    void Ends()
    {
        var p = Asked("no dead end without a reason");
        int ends = 0;
        foreach (var w in Plan.ways.Where(w => w.Afloat))
            foreach (var end in new[] { w.line[0], w.line[^1] })
            {
                ends++;
                bool met = Plan.ways.Any(o => o != w && o.kind != HulkWayKind.Door && SettlementSums.Nearest(o.line, end, out _) < o.half + w.half + 0.35f), worth = Plan.places.Any(q => q.use != HulkUse.Water && Vector2.Distance(q.at, end) < q.reach + w.half + 1.5f);
                if (!met && !worth) p.wrong.Add(F("{0} at {1:0}:{2:0} ends in open water", w.name, end.x, end.y));
            }
        p.found = $"{ends} ends";
    }

    void Steep()
    {
        var p = Asked("every way walked, none climbed");
        float street = 0f, gangway = 0f;
        foreach (var w in Plan.ways.Where(w => w.kind is not (HulkWayKind.Door or HulkWayKind.Bridge or HulkWayKind.Deck)))
            for (int i = 1; i < w.line.Length; i++)
            {
                float run = Vector2.Distance(w.line[i], w.line[i - 1]), rise = Mathf.Abs(w.up[i] - w.up[i - 1]) / Mathf.Max(0.1f, run);
                bool climbs = w.kind == HulkWayKind.Gangway;
                if (climbs) gangway = Mathf.Max(gangway, run < 4f ? 0f : rise);
                else street = Mathf.Max(street, rise);
                if (rise > (climbs ? run < 4f ? 9f : GangwayEasy : StreetEasy)) p.wrong.Add(F("{0} rises {1:0} in 100", w.name, rise * 100f));
            }
        p.found = F("streets {0:0} in 100 at most, gangways {1:0}; no ladder", street * 100f, gangway * 100f);
    }

    float Torn(HulkSwell[] seas, Promise tell)
    {
        float most = 0f;
        foreach (var w in Plan.ways.Where(w => w.kind == HulkWayKind.Door))
        {
            float low = float.MaxValue, high = 0f;
            foreach (var sea in seas)
            {
                var (door, street) = HulkLandingWorks.BrowEnds(Plan, w, sea);
                float run = new Vector2(door.x - street.x, door.z - street.z).magnitude, rise = Mathf.Abs(door.y - street.y), one = rise / Mathf.Max(BrowStep, BrowEasy * run);
                most = Mathf.Max(most, one);
                if (one > 1f && tell != null)
                {
                    tell.wrong.Add(F("{0} rises {1:0.00} m over {2:0.0}", w.name, rise, run));
                    break;
                }
                float length = (door - street).magnitude;
                (low, high) = (Mathf.Min(low, length), Mathf.Max(high, length));
            }
        }
        foreach (var (from, to, _) in Plan.spans)
        {
            float low = float.MaxValue, high = 0f;
            foreach (var sea in seas)
            {
                Vector3 a = HulkLanding.Gate(Plan, from, sea), b = HulkLanding.Gate(Plan, to, sea);
                float run = new Vector2(a.x - b.x, a.z - b.z).magnitude, rise = Mathf.Abs(a.y - b.y), one = rise / Mathf.Max(PlankStep, PlankEasy * run);
                most = Mathf.Max(most, one);
                if (one > 1f && tell != null)
                {
                    tell.wrong.Add(F("the plank from {0} to {1} rises {2:0.00} m over {3:0.0}", from.hull, to.hull, rise, run));
                    break;
                }
                (low, high) = (Mathf.Min(low, (a - b).magnitude), Mathf.Max(high, (a - b).magnitude));
            }
            float pulled = (high - low) / Lap;
            most = Mathf.Max(most, pulled);
            if (pulled > 1f && tell != null) tell.wrong.Add(F("the plank from {0} to {1} is pulled {2:0.00} m", from.hull, to.hull, high - low));
        }
        return most;
    }

    HulkSwell[] Seas(float high) => Enumerable.Range(0, Moments).Select(k => new HulkSwell(high * 0.5f, city.recipe.water.length, city.recipe.water.length * k / Moments)).ToArray();

    void Holds()
    {
        var p = Asked("no gangway torn at the swell the place gets");
        Torn(Seas(city.place.swell), p);
        float parted = city.pack.through.SelectMany(s => Seas(city.place.swell).Select(sea => HulkThrough.Apart(s, sea))).Append(0f).Max();
        foreach (var y in city.pack.yards.Where(y => y.kind == HulkYardKind.Green))
            if (Seas(city.place.swell).Max(sea => HulkThrough.Apart(y.Lies, sea, 0.5f)) is var step && step > HulkThrough.Mostly) p.wrong.Add(F("{0} and its row part by {1:0.00} m", y.name, step));
        if (parted > HulkThrough.Mostly) p.wrong.Add(F("the street and the ship it runs through part by {0:0.00} m", parted));
        float bears = city.place.swell;
        while (bears < 4f && Torn(Seas(bears + 0.1f), null) <= 1f) bears += 0.1f;
        p.found = F("{0:0.0} m there of {1:0.0} m outside; {2} brows and {3} planks bear {4:0.0} m; the ship over the street stays within {5:0} cm of it", city.place.swell, city.place.openly, Plan.ways.Count(w => w.kind == HulkWayKind.Door), Plan.spans.Count, bears, parted * 100f);
        if (city.place.swell > city.recipe.water.most) p.wrong.Add(F("the place gets {0:0.0} m of swell, more than {1:0.0}", city.place.swell, city.recipe.water.most));
    }

    void Smoke()
    {
        var p = Asked("the smoke goes over the fewest homes");
        Vector2 carried = -city.land.weatherFrom;
        int under = 0, homes = 0;
        var fires = Plan.buildings.Where(b => city.recipe.works.Contains(b.household.name) && b.kit == HulkLandingKit.CutHull).ToList();
        foreach (var b in Plan.buildings.Where(b => b.kit != HulkLandingKit.CutHull))
        {
            homes++;
            if (fires.Any(f => city.place.Way(b.at - f.at) is var way && way.magnitude < 160f && Vector2.Angle(way, carried) < 14f)) under++;
        }
        p.found = $"{under} of {homes} ships lie under it";
        if (under > homes / 5) p.wrong.Add($"{under} ships lie in the smoke");
    }

    void Breaks()
    {
        if (city.pack.dock is not { } dock) return;
        var p = Asked("a breaking yard with water in it and nothing before its mouth");
        float least = float.MaxValue;
        for (float along = -0.5f; along <= 1f; along += 0.25f)
            foreach (float s in new[] { -0.5f, 0f, 0.5f })
            {
                var at = dock.at - dock.front * (along * CityThemes.YardDeep) + dock.Across * (s * CityThemes.YardWide);
                least = Mathf.Min(least, city.water.Under(city.place.World(at)));
                if (along > 0.55f && (Plan.OffHulls(at) < 2f || Plan.OffDeck(at) < 2f)) p.wrong.Add(F("something lies {0:0} m before it", (along - 0.5f) * CityThemes.YardDeep));
            }
        foreach (var b in Plan.buildings.Where(b => dock.OffPlot(b.at) < Mathf.Max(b.wide, b.deep) * 0.5f)) p.wrong.Add($"{b.household.name} lies in it");
        bool RunsIn(HulkWay w) => Enumerable.Range(0, Mathf.CeilToInt(HulkLanding.LengthOf(w.line))).Any(s => dock.OffPlot(HulkLanding.Along(w.line, s, out _)) < w.half + 0.2f);
        p.wrong.AddRange(Plan.ways.Where(w => w.Afloat && w.name != HulkPack.BreakersWay && RunsIn(w)).Select(w => $"{w.name} runs into it"));
        p.found = F("{0:0.0} m of water at the least", least);
        if (least < city.recipe.water.deep) p.wrong.Add(F("only {0:0.0} m of water in it", least));
    }

    void Berth()
    {
        var p = Asked("a ship comes alongside in quiet water");
        var at = city.place.World(city.pack.berth);
        float under = city.water.Under(at), swell = city.water.SwellAt(at).high;
        p.found = F("{0:0.0} m of water, {1:0.0} m of swell", under, swell);
        if (under < city.recipe.water.ships) p.wrong.Add(F("only {0:0.0} m of water at the berth", under));
    }
}
