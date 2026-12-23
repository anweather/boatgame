// The ten hours of one crew looked at minute by minute: from the passed stretches of its play (Passed) come the place, the job, the boat and the world's hour; from the game's own weather the sky, the fog and the wind; from Eyes the ways the heads turn; from View what fills each look. A minute is written as the share of each thing at each distance by the three guesses (the middle of the look, the whole picture evenly, what draws an eye), and as the names of all it saw, so the first sight of anything can be told.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public sealed class Minute
{
    public string what, doing, place, kind, light;
    public float hour, sun, fog, see, x, z;
    public bool stormOver;
    public int isle;
    public readonly float[,,] share = new float[3, Things.Count, 3];
    public readonly SortedSet<string> names = new(StringComparer.Ordinal);
    public Dictionary<(Thing, int), float>[] raw;
}

public sealed class Watch
{
    public const int Minutes = 600, LooksATurn = 2;
    const float PassedWithin = 1500f, Eye = 1.62f, NamedFrom = 0.004f, FreshAfter = 8f, FreshTimes = 2f, Curve = 2000000f, ChartShare = 0.05f;

    static readonly float[] middle = Eyes.Middle();
    static readonly HashSet<string> shoreGoods = new() { "coconut", "salted fish", "salt", "pearl", "mud crab", "seabird egg", "guano" };
    static readonly HashSet<string> openGoods = new() { "flax", "wool", "cheese", "grain", "goat hide", "deer hide", "aloe", "peat", "pumice", "obsidian", "feathers", "red dye", "cider" };

    readonly int seed;
    readonly WholeWorld world;
    readonly List<Passed> passed;
    readonly int players;
    readonly Func<int, Vector2, Ground> groundOf;
    readonly EveningWeather sea;
    readonly PaceSettings pace = PaceSettings.Default;
    readonly Dictionary<int, Isle> isles;

    public Watch(int seed, WholeWorld world, List<Passed> passed, int players, Func<int, Vector2, Ground> groundOf, EveningWeather sea)
    {
        this.seed = seed;
        this.world = world;
        this.passed = passed;
        this.players = players;
        this.groundOf = groundOf;
        this.sea = sea;
        isles = world.isles.ToDictionary(i => i.key);
    }

    static float Bearing(Vector2 way) => Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg;

    float Unit(int minute, int which) => Seeded.Unit(seed * 7919 + minute * 131 + players, which);

    (Passed p, int k, float share) StretchAt(int minute)
    {
        double played = (minute + 0.5) * 60.0;
        int k = passed.FindLastIndex(p => p.played <= played);
        var s = passed[Math.Max(0, k)];
        return (s, Math.Max(0, k), Mathf.Clamp01((float)((played - s.played) / Math.Max(s.minutes, 1e-9))));
    }

    IEnumerable<int> LandNear(Vector2 at) => world.isles.Where(i => (i.centre - at).magnitude - i.land < PassedWithin).Select(i => i.key);

    public Minute[] All()
    {
        var wanted = new Dictionary<int, Vector2>();
        for (int m = 0; m < Minutes; m++)
        {
            var (p, k, share) = StretchAt(m);
            var from = LastAtSea(k);
            if (p.what != "sailing") wanted.TryAdd(p.place, from);
            foreach (int key in LandNear(p.what == "sailing" ? p.at : isles[p.place].centre)) wanted.TryAdd(key, p.at);
        }
        foreach (var w in wanted) groundOf(w.Key, w.Value);
        var minutes = new Minute[Minutes];
        Parallel.For(0, Minutes, () => (new View(), new WeatherCells.Systems()), (m, _, own) =>
        {
            minutes[m] = See(m, own.Item1, own.Item2);
            return own;
        }, _ => { });
        Drawn(minutes);
        return minutes;
    }

    Vector2 LastAtSea(int k)
    {
        for (int i = k; i >= 0; i--)
            if (passed[i].what == "sailing") return passed[i].at;
        return isles[EveningWorld.WreckKey].centre;
    }

    public Action<int, int, View> Shown;

    Minute See(int m, View v, WeatherCells.Systems systems)
    {
        var (p, k, share) = StretchAt(m);
        double time = p.world + p.seconds * share;
        var g = p.what == "sailing" && p.doing != "coast" ? null : groundOf(p.place, p.at);
        Job job;
        Vector2 at, heading = Vector2.up;
        bool aboard = false;
        float eyeUp = Eye;
        if (p.what == "sailing")
        {
            aboard = true;
            job = Job.Helm;
            if (p.doing == "coast")
            {
                float turn = (Unit(m, 1) + share) * 360f;
                var out_ = IslandPlan.Compass(turn);
                at = g.centre + g.ShoreToward(out_) + out_ * 110f;
                heading = new Vector2(out_.y, -out_.x);
            }
            else
            {
                Vector2 to = k + 1 < passed.Count && passed[k + 1].what == "sailing" ? passed[k + 1].at : Off(k + 1 < passed.Count ? passed[k + 1].place : p.place, p.at);
                if ((to - p.at).magnitude > 12000f) to = p.at;
                at = Vector2.Lerp(p.at, to, share);
                heading = to - p.at;
                if (heading.magnitude < 1f && k > 0) heading = p.at - passed[k - 1].at;
                heading = heading.magnitude < 1f ? Vector2.up : heading.normalized;
            }
        }
        else (job, at, aboard, heading) = Ashore(m, p, g, share);
        float latitude = Warmth.Latitude(at.y), hour = pace.HourAt(time, 0f, at);
        var n = WeatherHereNow.Of(new WeatherHereNow.Asked { seed = seed, at = at, world = time, weather = pace.Weather(time), hour = hour, latitude = latitude, drift = 1f, pace = pace, systems = systems });
        var (moon, lit) = EveningSkies.Moon(n.light.sunWay, hour, latitude, EveningSkies.MoonDays(time, pace));
        float sun = Mathf.Asin(Mathf.Clamp(n.light.sunWay.y, -1f, 1f)) * Mathf.Rad2Deg, moonUp = Mathf.Asin(Mathf.Clamp(moon.y, -1f, 1f)) * Mathf.Rad2Deg;
        var seen = n.sky.Seen;
        bool foggy = n.fog.look >= 0.3f, wet = n.rain >= 0.3f, grey = seen.overcast >= 0.235f || seen.mid >= 0.5f || wet;
        string light = sun < -8f ? moonUp > 5f && lit >= 0.3f && seen.overcast < 0.5f ? "moonlit" : "dark" : sun <= 8f ? "low sun" : "day";
        var sky = light is "moonlit" or "dark" ? Thing.NightSky : grey ? Thing.GreySky : light == "low sun" ? Thing.LowSunSky : Thing.FairSky;
        var minute = new Minute { what = p.what, doing = p.doing, hour = hour, sun = sun, light = light, fog = n.fog.look, see = Mathf.Min(n.fog.see, 1e5f), x = at.x, z = at.y, stormOver = seen.storm >= 0.5f, raw = new[] { new Dictionary<(Thing, int), float>(), new Dictionary<(Thing, int), float>(), new Dictionary<(Thing, int), float>() } };
        var near = NearestTo(at);
        minute.isle = p.what == "sailing" && p.doing != "coast" ? near.key : p.place;
        minute.place = p.what == "sailing" ? (near.centre - at).magnitude - near.land > 2000f ? "at sea" : "near an island" : isles[p.place].name;
        minute.kind = Kind(p.what == "sailing" ? near : isles[p.place], minute.place == "at sea");
        var boat = aboard ? BoatFor(p, at, time, heading, n.wind) : null;
        v.see = Mathf.Min(minute.see, SeaAt(at, time).see);
        v.foggy = foggy;
        v.sky = sky;
        var lands = LandNear(at).Select(key => (key, ground: groundOf(key, at))).ToList();
        var pull = new float[Things.Count];
        for (int t = 0; t < Things.Count; t++) pull[t] = Things.Pull((Thing)t);
        var counts = new Dictionary<string, int>();
        int eyesDone = 0;
        float toBow = Bearing(heading);
        foreach (var (who, whoShare) in Pairs(aboard))
        {
            var place = aboard ? who == 0 ? boat.helm : boat.places[(who - 1) % boat.places.Length] : Vector3.zero;
            float ground = aboard ? 0f : Mathf.Max(0.2f, g.At(at - g.centre));
            if (!aboard && job == Job.Load) ground = Mathf.Max(ground, 1f);
            var stand = at;
            if (aboard) stand += IslandPlan.Compass(toBow) * place.z + IslandPlan.Compass(toBow + 90f) * place.x;
            var does = aboard && job == Job.Helm && who > 0 ? Job.Aboard : job;
            var turns = Eyes.Of(does);
            for (int t = 0; t <= turns.Length; t++)
            {
                bool chart = t == turns.Length;
                if (chart && !(aboard && p.what == "sailing")) continue;
                var turn = chart ? new Turn(Toward.Down, ChartShare, -30f, 10f) : turns[t];
                for (int again = 0; again < LooksATurn; again++)
                {
                    float jitter = (Unit(m, 40 + who * 64 + t * 8 + again) * 2f - 1f) * turn.spread;
                    v.at = stand;
                    v.up = (aboard ? place.y : ground) + eyeUp;
                    v.aim = Aim(turn.toward, m, job, stand, heading, g, near, aboard, who, boat) + jitter;
                    v.pitch = turn.pitch + (Unit(m, 41 + who * 64 + t * 8 + again) * 2f - 1f) * 3f;
                    v.Begin();
                    foreach (var (key, land) in lands) v.Land(land, key);
                    foreach (var i in world.isles)
                        if (!lands.Exists(l => l.key == i.key) && (i.centre - at).magnitude < 45000f) v.FarIsle(i, Curve);
                    foreach (var s in Beside(m, p, g, aboard, who, boat, stand, heading, ground)) v.Stand(s, stand, -1);
                    if (aboard) v.Boat(boat, new Vector3(place.x, v.up, place.z), toBow);
                    if (chart) v.InHand(Thing.Chart, 0.7f, 0.8f, 0.5f);
                    else Hold(v, does, turn, p.boat, who);
                    v.Fogged();
                    Shown?.Invoke(m, eyesDone, v);
                    Weigh(v, minute, whoShare * turn.share / LooksATurn, pull, counts);
                    eyesDone++;
                }
            }
        }
        int cells = eyesDone * View.Wide * View.High;
        foreach (var c in counts)
            if (c.Value >= cells * NamedFrom) minute.names.Add(c.Key);
        minute.names.Add($"sky {(foggy ? "fog" : wet ? "rain" : sky.ToString())} {light}");
        if (minute.stormOver) minute.names.Add("a storm overhead");
        for (int guess = 0; guess < 3; guess++)
        {
            float sum = 0f;
            foreach (float s in minute.raw[guess].Values) sum += s;
            foreach (var key in minute.raw[guess].Keys.ToList()) minute.raw[guess][key] /= sum;
        }
        return minute;
    }

    Isle NearestTo(Vector2 at) => world.isles.OrderBy(i => (i.centre - at).magnitude - i.land).First();

    SeaNow SeaAt(Vector2 at, double time)
    {
        lock (sea) return sea.At(at, time);
    }

    static string Kind(Isle i, bool atSea) => atSea ? "open sea" : i.key == EveningWorld.HomeKey ? "home" : i.key == EveningWorld.WreckKey ? "wreck cay" : i.key == EveningWorld.ForestKey ? "forest island" : i.people == SettlementKind.City ? "city " + i.theme : i.people != null ? "peopled isle " + i.biome : "empty isle " + i.biome;

    IEnumerable<(int who, float share)> Pairs(bool aboard)
    {
        if (!aboard || players == 1)
        {
            yield return (0, 1f);
            yield break;
        }
        yield return (0, 1f / players);
        for (int who = 1; who < Math.Min(players, 3); who++) yield return (who, (players - 1f) / players / (Math.Min(players, 3) - 1));
    }

    Vector2 Off(int place, Vector2 from)
    {
        var g = groundOf(place, from);
        return g.centre + g.landing + g.landingOut * 160f;
    }

    (Job, Vector2, bool, Vector2) Ashore(int m, Passed p, Ground g, float share)
    {
        Vector2 landing = g.centre + g.landing, spot = g.centre + g.spot, inward = -g.landingOut;
        string doing = p.doing.StartsWith("gather ") ? "gather" : p.doing;
        switch (doing)
        {
            case "land":
                if (share < 0.35f) return (Job.ComeIn, landing + g.landingOut * Mathf.Lerp(160f, 8f, share / 0.35f), true, inward);
                return (Job.Walk, Vector2.Lerp(landing, spot, Mathf.Clamp01((share - 0.5f) / 0.5f) * 0.92f), false, inward);
            case "talk":
            case "song":
                return (Job.Talk, spot, false, inward);
            case "load":
                return (Job.Load, landing + inward * (g.home ? 1f : 4f), false, inward);
            case "fish":
                return (Job.Fish, g.centre + Aside(g), false, g.landingOut);
            case "sound":
                return (Job.Fish, landing + g.landingOut * 90f, true, inward);
            case "build":
                return (Job.Build, spot, false, inward);
            case "mend":
                return (Job.Build, landing + inward * 6f, false, inward);
            case "water":
                return (Job.Gather, g.centre + Working(g, "wood"), false, inward);
            case "hill":
                return share < 0.4f ? (Job.Walk, Vector2.Lerp(spot, g.centre + g.top, share / 0.4f), false, (g.centre + g.top - spot).normalized) : (Job.Hill, g.centre + g.top, false, inward);
            case "gather":
                string good = p.doing.Substring(7);
                return (Job.Gather, g.centre + (shoreGoods.Contains(good) ? Aside(g) : Working(g, openGoods.Contains(good) ? "open" : "wood")), false, inward);
        }
        return p.what == "nothing to do" && (g.home || g.town) ? (Job.Wait, spot, false, inward) : (Job.Wait, landing + inward * 5f, false, g.landingOut);
    }

    static Vector2 Aside(Ground g)
    {
        float turn = Bearing(g.landing);
        for (float off = 60f; off < 260f; off += 20f)
        {
            var way = IslandPlan.Compass(turn + off / Mathf.Max(60f, g.landing.magnitude) * Mathf.Rad2Deg);
            var shore = g.ShoreToward(way);
            if (shore.magnitude > 1f) return shore - way * 1.5f;
        }
        return g.landing;
    }

    readonly System.Collections.Concurrent.ConcurrentDictionary<(Ground, string), Vector2> workings = new();

    Vector2 Working(Ground g, string kind) => workings.GetOrAdd((g, kind), _ =>
    {
        var best = g.spot;
        float bestScore = float.NegativeInfinity;
        for (int k = 0; k < 60; k++)
        {
            var p = g.spot + IslandPlan.Compass(k * 47f) * (25f + 125f * (k % 12) / 12f);
            if (g.At(p) < 1.2f || g.cover[g.Cell(p)] is Thing.Rock or Thing.TownStreet) continue;
            int trees = g.all.Count(s => s.thing is Thing.Tree or Thing.Palm && (s.at - p).magnitude < 18f);
            float score = (kind == "wood" ? trees : -trees) - (p - g.spot).magnitude * 0.01f - (g.cover[g.Cell(p)] == Thing.Field && kind == "open" ? -3f : 0f);
            if (score <= bestScore) continue;
            bestScore = score;
            best = p;
        }
        return best;
    });

    float Aim(Toward toward, int m, Job job, Vector2 stand, Vector2 heading, Ground g, Isle near, bool aboard, int who, BoatSeen boat)
    {
        float bow = Bearing(heading);
        switch (toward)
        {
            case Toward.Mate when players > 1:
                return aboard ? who == 0 ? bow : bow + 180f : bow + 360f * Unit(m, 7);
            case Toward.Land:
                if (job == Job.Hill)
                {
                    var other = world.isles.Where(i => i.key != near.key).OrderBy(i => (i.centre - stand).magnitude).Take(4).ElementAt((int)(Unit(m, 8) * 3.99f));
                    return Bearing(other.centre - stand);
                }
                return Bearing(near.centre - stand);
            case Toward.Boat:
                return Bearing(g.centre + g.landing + g.landingOut * 4f - stand);
            case Toward.Fire when g != null && (g.home || g.peopled):
            case Toward.Person when g != null && g.peopled:
                return Bearing(g.centre + g.spot - (g.home ? new Vector2(2.4f, 1.8f) : Vector2.zero) - stand + new Vector2(0.01f, 0f));
            case Toward.Seaward when g != null:
                return Bearing(g.landingOut);
            case Toward.Fire when g != null:
                return Bearing(g.landingOut);
            case Toward.Inland:
                return bow;
            case Toward.Ahead:
            case Toward.SailUp:
                return bow;
            case Toward.Astern:
                return bow + 180f;
        }
        return 360f * Unit(m, 9 + (int)toward);
    }

    IEnumerable<Standing> Beside(int m, Passed p, Ground g, bool aboard, int who, BoatSeen boat, Vector2 stand, Vector2 heading, float ground)
    {
        float bow = Bearing(heading);
        for (int other = 0; other < Math.Min(players, 4); other++)
        {
            if (other == who) continue;
            if (aboard)
            {
                var a = other == 0 ? boat.helm : boat.places[(other - 1) % boat.places.Length];
                var mine = who == 0 ? boat.helm : boat.places[(who - 1) % boat.places.Length];
                var off = a - mine;
                yield return new Standing { thing = Thing.Friend, at = stand + IslandPlan.Compass(bow) * off.z + IslandPlan.Compass(bow + 90f) * off.x, foot = a.y, high = 1.72f, reach = 0.3f };
                continue;
            }
            yield return new Standing { thing = Thing.Friend, at = stand + IslandPlan.Compass(bow + 360f * Unit(m, 7) + (other - 1) * 50f) * (2f + 3f * Unit(m, 60 + other)), foot = ground, high = 1.72f, reach = 0.3f };
        }
        if (aboard) yield break;
        if (p.doing is "talk" or "song" && g.peopled) yield return new Standing { thing = g.home ? Thing.Villager : g.town ? Thing.TownPeople : Thing.CountryPeople, at = stand + (g.home ? new Vector2(-1.5f, -1.1f) : new Vector2(1.6f, 0f)), foot = ground, high = 1.7f, reach = 0.3f };
        bool ship = p.boat == AskBoat.Ship;
        var moored = g.centre + g.landing + g.landingOut * (ship ? g.home || g.town ? 14f : 45f : 4f);
        yield return new Standing { thing = Thing.OwnBoat, at = moored, foot = 0f, high = ship ? 5f : 0.6f, reach = ship ? 11f : 2f };
        yield return new Standing { thing = Thing.OwnBoat, at = moored, foot = 0f, high = ship ? 17f : 4.2f, reach = ship ? 3.6f : 0.4f };
    }

    static void Hold(View v, Job job, Turn turn, AskBoat boat, int who)
    {
        if (job == Job.Helm && who == 0) v.InHand(boat == AskBoat.Ship ? Thing.Held : Thing.RaftOar, 0.16f, 0.16f, 0.62f);
        else if (job == Job.Fish) v.InHand(Thing.Held, 0.05f, 0.42f, 0.6f);
        else if (job == Job.Load && turn.toward != Toward.Round) v.InHand(Thing.Held, 0.4f, 0.28f, 0.5f);
        else if (job is Job.Gather or Job.Build && turn.toward is Toward.Task or Toward.Down) v.InHand(Thing.Held, 0.24f, 0.26f, 0.58f);
    }

    BoatSeen BoatFor(Passed p, Vector2 at, double time, Vector2 heading, Vector2 wind)
    {
        var now = SeaAt(at, time);
        float off = Mathf.DeltaAngle(Bearing(heading), Bearing(now.toward)), yard = Mathf.Clamp(off * 0.5f, -50f, 50f) * Mathf.Deg2Rad;
        if (p.boat == AskBoat.Ship) return BoatSeen.Ship(yard);
        return BoatSeen.Raft(yard, p.what == "sailing" && BoatWay.Sailed(AskBoat.Raft, now, heading) > BoatWay.Rowed(AskBoat.Raft, now));
    }

    void Weigh(View v, Minute minute, float share, float[] pull, Dictionary<string, int> counts)
    {
        const float Even = 1f / (View.Wide * View.High);
        for (int k = 0; k < v.things.Length; k++)
        {
            var thing = v.things[k];
            if (thing == Thing.Sea && v.far[k] > 1e5f) thing = v.sky;
            int band = Things.Sky(thing) ? 2 : v.far[k] < View.NearTo ? 0 : v.far[k] < View.MiddleTo ? 1 : 2;
            float mid = 0.7f * middle[k] + 0.3f * Even;
            Into(minute.raw[0], (thing, band), share * mid);
            Into(minute.raw[1], (thing, band), share * Even);
            Into(minute.raw[2], (thing, band), share * (0.5f * middle[k] + 0.5f * Even) * pull[(int)thing]);
            string name = NameOf(thing, v.isle[k], v.far[k]);
            if (name != null) counts[name] = counts.TryGetValue(name, out int c) ? c + 1 : 1;
            if (v.isle[k] < 0 || band == 2 || thing is Thing.Shallows or Thing.Reef or Thing.FarIsland) continue;
            string shore = "the shore of " + isles[v.isle[k]].name;
            counts[shore] = counts.TryGetValue(shore, out int s) ? s + 1 : 1;
        }
    }

    static void Into(Dictionary<(Thing, int), float> into, (Thing, int) key, float w) => into[key] = into.TryGetValue(key, out float had) ? had + w : w;

    string NameOf(Thing thing, int isle, float far)
    {
        if (Things.Sky(thing)) return null;
        if (isle < 0) return thing.ToString();
        var i = isles[isle];
        if (thing == Thing.FarIsland) return "land " + i.name;
        if (thing is Thing.TownHouse or Thing.TownStreet or Thing.TownPeople) return thing + " " + i.theme + (far < View.MiddleTo ? "" : " from afar");
        if (thing is Thing.Tree or Thing.Palm or Thing.Bush or Thing.Grass or Thing.Rock or Thing.Sand) return far < View.MiddleTo ? thing + " " + i.biome : null;
        return thing.ToString();
    }

    static void Drawn(Minute[] minutes)
    {
        var last = new Dictionary<(Thing, int), int>();
        for (int m = 0; m < minutes.Length; m++)
        {
            var at = minutes[m];
            var third = at.raw[2];
            float sum = 0f;
            foreach (var key in third.Keys.ToList())
            {
                var id = (key.Item1, key.Item1 is Thing.FarIsland or Thing.TownHouse or Thing.CountryHome ? at.isle : 0);
                if (third[key] > 0.004f)
                {
                    if (!last.TryGetValue(id, out int was) || m - was > FreshAfter) third[key] *= FreshTimes;
                    last[id] = m;
                }
                sum += third[key];
            }
            foreach (var key in third.Keys.ToList()) third[key] /= sum;
            for (int guess = 0; guess < 3; guess++)
                foreach (var kv in at.raw[guess]) at.share[guess, (int)kv.Key.Item1, kv.Key.Item2] = kv.Value;
        }
    }

    public static void Written(StringBuilder sb, int seed, string crew, Minute[] minutes)
    {
        var inv = CultureInfo.InvariantCulture;
        var met = new HashSet<string>();
        for (int m = 0; m < minutes.Length; m++)
        {
            var at = minutes[m];
            var fresh = at.names.Where(met.Add).ToList();
            sb.Append(string.Join('\t', seed, crew, m, at.what, at.doing, at.place, at.kind, at.light, at.hour.ToString("0.0", inv), at.sun.ToString("0", inv), at.fog.ToString("0.00", inv), at.stormOver ? 1 : 0)).Append('\t');
            for (int t = 0; t < Things.Count; t++)
                for (int band = 0; band < 3; band++)
                {
                    float a = at.share[0, t, band], b = at.share[1, t, band], c = at.share[2, t, band];
                    if (a < 0.002f && b < 0.002f && c < 0.002f) continue;
                    sb.Append((Thing)t).Append(':').Append(band).Append(':').Append(a.ToString("0.###", inv)).Append(':').Append(b.ToString("0.###", inv)).Append(':').Append(c.ToString("0.###", inv)).Append(' ');
                }
            sb.Append('\t').AppendJoin(';', fresh).Append('\n');
        }
    }
}
