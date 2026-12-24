// A passage told: between points on the chart, by raft or ship, in the wind and the streams of the moment it leaves. The way is the quickest a crew plans who knows the belts and the streams (WindsTool.PlanCost, PassageStudy.Way), its minutes are the game's own sum (PassageStudy.Sail: plain, and with the time hurried as the game hurries it), and along it is said what is seen, met and passed, and where nothing is.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class PassageTold
{
    const float Eye = 2.5f, Every = 500f, WhalesWithin = 1500f, PoolsWithin = 700f, TradersWithin = 4000f, PassesWithin = 1500f, FogFrom = WeatherAhead.FogHere;

    public sealed class Ground
    {
        public Vector2 centre;
        public float reach;
        public int n;
        public short[] heights;
    }

    readonly struct Seen
    {
        public readonly int key;
        public readonly Horizon.Spot spot;
        public readonly float reach;

        public Seen(int key, Vector2 at, float top, float width, float reach) => (this.key, spot, this.reach) = (key, new Horizon.Spot { at = at, top = top, width = width }, reach);
    }

    readonly WorldHeld world;
    readonly Dictionary<int, Ground> grounds;
    readonly WindsTool.Study study;
    readonly List<Seen> islands = new();
    readonly List<Horizon.Spot> one = new(1);

    public PassageTold(WorldHeld world, Dictionary<int, Ground> grounds, Func<float, float, float>[] madeGood)
    {
        this.world = world;
        this.grounds = grounds;
        study = new WindsTool.Study { seed = world.seed, pace = world.foglessPace, belts = world.belts, currents = world.currents, madeGood = madeGood };
        foreach (var p in world.placed)
            islands.Add(new Seen(p.key, p.centre, p.recipe.peak + (p.recipe.biome.growth.Length > 0 ? Horizon.Trees : 0f), 2f * p.recipe.radius * Mathf.Sqrt(p.recipe.stretch), p.recipe.LandReach));
        foreach (var (key, _, plan) in world.Handed()) islands.Add(new Seen(key, plan.centre, (plan.Grown != null ? GrownHome.Peak : plan.peak) + Horizon.Trees, 2f * WorldHeld.LandReach(key, plan), WorldHeld.LandReach(key, plan)));
    }

    public static Func<float, float, float> MadeGood(string table, string boat)
    {
        var knots = new float[WindsTool.Levels.Length, WindsTool.Offs.Length];
        int rows = 0;
        foreach (var line in table.Split('\n'))
        {
            var parts = line.Split('|');
            if (parts.Length != 3 || parts[0] != boat || !int.TryParse(parts[1], out int level)) continue;
            var row = parts[2].Trim().Split(' ');
            for (int k = 0; k < row.Length; k++) knots[level - 1, k] = float.Parse(row[k], System.Globalization.CultureInfo.InvariantCulture);
            rows++;
        }
        if (rows != WindsTool.Levels.Length) throw new ArgumentException($"no speeds for {boat}");
        return PassageStudy.MadeGoodTabled(PassageStudy.SpeedOf(WindsTool.Levels, WindsTool.Offs, knots));
    }

    static List<Vector2> InOneFrame(Vector2[] points)
    {
        var way = new List<Vector2> { World.Wrap(points[0]) };
        for (int k = 1; k < points.Length; k++) way.Add(new Vector2(World.Near(points[k].x, way[k - 1].x), points[k].y));
        float middle = (way.Min(p => p.x) + way.Max(p => p.x)) * 0.5f, shift = World.Near(middle, World.HomeCentre.x) - middle;
        return way.Select(p => p + Vector2.right * shift).ToList();
    }

    static bool[] OpenSea(PassageStudy sea)
    {
        var open = new bool[sea.blocked.Length];
        var line = new Stack<int>();
        void Reach(int i, int j)
        {
            int k = i + j * sea.nx;
            if (!sea.Inside(i, j) || open[k] || sea.blocked[k]) return;
            open[k] = true;
            line.Push(k);
        }
        for (int i = 0; i < sea.nx; i++)
        {
            Reach(i, 0);
            Reach(i, sea.nz - 1);
        }
        for (int j = 0; j < sea.nz; j++)
        {
            Reach(0, j);
            Reach(sea.nx - 1, j);
        }
        while (line.Count > 0)
        {
            int k = line.Pop(), i = k % sea.nx, j = k / sea.nx;
            Reach(i + 1, j);
            Reach(i - 1, j);
            Reach(i, j + 1);
            Reach(i, j - 1);
        }
        return open;
    }

    static Vector2 Afloat(PassageStudy sea, bool[] open, Vector2 at)
    {
        var (i, j) = sea.CellOf(at);
        var best = at;
        float nearest = float.MaxValue;
        for (int round = 0; round < Mathf.CeilToInt(PassageStudy.Margin / PassageStudy.Cell) && (round - 1) * PassageStudy.Cell < nearest; round++)
            for (int b = -round; b <= round; b++)
                for (int a = -round; a <= round; a++)
                {
                    if (Mathf.Max(Mathf.Abs(a), Mathf.Abs(b)) != round || !sea.Inside(i + a, j + b) || !open[i + a + (j + b) * sea.nx]) continue;
                    float off = (sea.At(i + a, j + b) - at).magnitude;
                    if (off >= nearest) continue;
                    nearest = off;
                    best = sea.At(i + a, j + b);
                }
        return best;
    }

    List<int> Near(List<Vector2> points)
    {
        var lo = points.Aggregate(Vector2.Min) - Vector2.one * PassageStudy.Margin;
        var hi = points.Aggregate(Vector2.Max) + Vector2.one * PassageStudy.Margin;
        float middle = (lo.x + hi.x) * 0.5f;
        bool Within(Vector2 c, float reach) => World.Near(c.x, middle) > lo.x - reach && World.Near(c.x, middle) < hi.x + reach && c.y > lo.y - reach && c.y < hi.y + reach;
        var near = world.placed.Where(p => Within(p.centre, p.recipe.Reach)).Select(p => p.key).ToList();
        foreach (var (key, _, plan) in world.Handed())
            if (key != WorldHeld.Home && key != WorldHeld.Cay && key != WorldHeld.Forest && Within(plan.centre, plan.half)) near.Add(key);
        return near;
    }

    public int[] Wants(Vector2[] points) => Near(InOneFrame(points)).Where(k => !grounds.ContainsKey(k)).ToArray();

    public string Told(Vector2[] asked, int boat, double depart)
    {
        var points = InOneFrame(asked);
        float middle = (points.Min(p => p.x) + points.Max(p => p.x)) * 0.5f;
        var isles = Near(points).Select(k => grounds[k]).Select(g => new PassageStudy.Isle
        {
            centre = new Vector2(World.Near(g.centre.x, middle), g.centre.y),
            reach = g.reach,
            height = q => ThinGround.HeightIn(g.heights, g.n, g.reach, q - new Vector2(World.Near(g.centre.x, middle), g.centre.y)),
        }).ToList();
        study.sea = PassageStudy.Around(world.seed, isles, points);
        var open = OpenSea(study.sea);
        var way = new List<Vector2>();
        double leaves = depart;
        var o = new Said().Open();
        var legs = new Said().Row();
        float plain = 0f, hurried = 0f, head = 0f, still = 0f, carried = 0f, km = 0f;
        int stops = 0;
        for (int k = 1; k < points.Count; k++)
        {
            var from = way.Count > 0 ? way[^1] : Afloat(study.sea, open, points[k - 1]);
            var to = Afloat(study.sea, open, points[k]);
            var leg = study.sea.Way(from, to, WindsTool.PlanCost(study, WindsTool.Both, boat, 1f));
            if (leg.Count < 2 && (to - from).magnitude > PassageStudy.Cell) return o.Of("cannot", $"there is no way by sea to point {k + 1}").Close().ToString();
            if (leg.Count < 2) continue;
            var sailed = study.sea.Sail(leg, study.madeGood[boat], study.WindOf(WindsTool.Both), study.CurrentOf(WindsTool.Both), leaves);
            legs.Open().Of("km", PassageStudy.LengthOf(leg) / 1000f, 1).Of("plain", sailed.plainMinutes, 1).Of("hurried", sailed.hurriedMinutes, 1).Close();
            plain += sailed.plainMinutes;
            hurried += sailed.hurriedMinutes;
            head += sailed.headwindMinutes;
            still += sailed.stalledMinutes;
            carried += sailed.carriedKm;
            stops += sailed.landStops;
            km += PassageStudy.LengthOf(leg) / 1000f;
            leaves += sailed.worldSeconds;
            way.AddRange(way.Count == 0 ? leg : leg.Skip(1));
            if (!sailed.arrived) return o.Of("cannot", "she is not there after sixty hours of the world's time: no wind serves on this way").Close().ToString();
        }
        if (way.Count < 2) return o.Of("cannot", "the points are in one place").Close().ToString();
        o.Of("km", km, 1).Of("plain", plain, 1).Of("hurried", hurried, 1).Of("headwind", head, 1).Of("becalmed", still, 1).Of("carried", carried, 1).Of("stops", stops).Of("leaves", depart).Of("arrives", leaves);
        o.Name("legs").Raw(legs.End().ToString());
        o.Row("way");
        foreach (var p in way) o.At(p);
        o.End();
        Along(o, way, boat, depart, leaves);
        return o.Close().ToString();
    }

    void Along(Said o, List<Vector2> way, int boat, double depart, double arrives)
    {
        var points = PassageStudy.Along(way, Every).ToList();
        var hidden = new HashSet<int>();
        var closest = new Dictionary<int, (float off, float minute)>();
        var whalesMet = new HashSet<long>();
        var poolsMet = new HashSet<Vector2>();
        var tradersMet = new HashSet<(SeaLane, int)>();
        var whales = new List<WhaleGroup>();
        var pools = new List<Whirlpool>();
        var traders = new List<TraderPlace>();
        var systems = new WeatherCells.Systems();
        var pieces = new List<(float from, float to, float kmFrom, float kmTo)>();
        double at = depart;
        float km = 0f, darkMinutes = 0f, emptyFrom = 0f, emptyKm = 0f;
        bool wasDark = false, wasStorm = false, wasFog = false, wasStream = false, wasEmpty = false, first = true;
        var takes = Takes(points, boat, depart, arrives);
        o.Row("met");
        void Say(string kind, string what, Vector2 p, float minute, int key = 0) => o.Open().Of("kind", kind).Of("what", what).Of("minute", minute, 1).Of("km", km, 1).Of("x", World.Wrap(p.x)).Of("z", p.y).Of("key", key).Close();
        for (int k = 0; k < points.Count; k++)
        {
            var p = points[k];
            var here = World.Wrap(p);
            float minute = (float)((at - depart) / 60.0);
            var m = WeatherAhead.At(world.seed, here, at, world.foglessPace, 0f, Sky.DefaultLatitude, systems);
            var bank = Fog.At(world.seed, here, world.pace.Weather(at), world.pace);
            bool dark = m.sunHeight < 0f, storm = m.storm > WeatherAhead.StormOverhead, fog = bank.fog > FogFrom, stream = world.currents.StreamShare(here) > 0.5f;
            if (!first && dark != wasDark) Say("light", dark ? "night falls" : "day breaks", p, minute);
            if (storm && !wasStorm) Say("storm", "a storm comes over", p, minute);
            if (fog && !wasFog) Say("fog", "fog", p, minute);
            if (stream && !wasStream) Say("stream", world.currents.StreamWay(here).x > 0f ? "into a stream going east" : "into a stream going west", p, minute);
            float reach = Mathf.Min(Air.ReachIn(m.local.humidity), Fog.SeeFar(bank, world.pace));
            int inSight = 0;
            foreach (var s in islands)
            {
                float off = World.Distance(here, s.spot.at) - s.reach;
                if (off < PassesWithin && (!closest.TryGetValue(s.key, out var had) || off < had.off)) closest[s.key] = (off, minute);
                one.Clear();
                one.Add(s.spot);
                bool seen = off < 300f || Horizon.Seen(one, here, Eye, reach) > 0;
                if (!seen) continue;
                inSight++;
                if (!hidden.Add(s.key) || first) continue;
                Say("sight", $"{Named(s.key)} comes in sight, {off / 1000f:0.0} km off", s.spot.at, minute, s.key);
            }
            world.whales.Near(here, WhalesWithin, at, whales);
            foreach (var g in whales)
                if (whalesMet.Add(g.Key)) Say("whales", g.Count == 1 ? "a lone old whale" : $"{g.Count} whales", World.Wrap(world.whales.PlaceAt(g.road, g.place, at)), minute);
            Whirlpools.Near(world.seed, here, PoolsWithin, pools);
            foreach (var w in pools)
                if (poolsMet.Add(w.centre)) Say("pool", "a whirlpool close by", World.Wrap(w.centre), minute);
            world.sites.TradersNear(here, TradersWithin, at, traders);
            foreach (var t in traders)
                if (!t.docked && tradersMet.Add((t.lane, t.trader))) Say("trader", $"a trader from {world.sites.NameOf(t.from)} to {world.sites.NameOf(t.to)}", t.at, minute);
            bool empty = inSight == 0 && whales.Count == 0 && traders.Count == 0 && !storm;
            if (empty && !wasEmpty) (emptyFrom, emptyKm) = (minute, km);
            if (!empty && wasEmpty) pieces.Add((emptyFrom, minute, emptyKm, km));
            (wasDark, wasStorm, wasFog, wasStream, wasEmpty, first) = (dark, storm, fog, stream, empty, false);
            if (k + 1 >= points.Count) break;
            if (dark) darkMinutes += (float)(takes[k] / 60.0);
            at += takes[k];
            km += (points[k + 1] - p).magnitude / 1000f;
        }
        float whole = (float)((at - depart) / 60.0);
        if (wasEmpty) pieces.Add((emptyFrom, whole, emptyKm, km));
        o.End().Of("dark", darkMinutes, 1).Row("passed");
        foreach (var (key, near) in closest.OrderBy(c => c.Value.minute)) o.Open().Of("key", key).Of("name", Named(key)).Of("off", Mathf.Max(0f, near.off)).Of("minute", near.minute, 1).Close();
        o.End().Row("empty");
        foreach (var e in pieces.Where(e => e.to - e.from >= 1f).OrderByDescending(e => e.to - e.from).Take(5)) o.Open().Of("from", e.from, 1).Of("to", e.to, 1).Of("kmFrom", e.kmFrom, 1).Of("kmTo", e.kmTo, 1).Close();
        o.End();
    }

    double[] Takes(List<Vector2> points, int boat, double depart, double arrives)
    {
        var takes = new double[points.Count];
        double at = depart;
        for (int k = 0; k + 1 < points.Count; k++)
        {
            var piece = study.sea.Sail(new List<Vector2> { points[k], points[k + 1] }, study.madeGood[boat], study.WindOf(WindsTool.Both), study.CurrentOf(WindsTool.Both), at);
            float metres = (points[k + 1] - points[k]).magnitude;
            takes[k] = piece.km > 0f ? piece.worldSeconds * metres / (piece.km * 1000f) : piece.worldSeconds;
            at += takes[k];
        }
        double share = (arrives - depart) / Math.Max(at - depart, 1.0);
        for (int k = 0; k < takes.Length; k++) takes[k] *= share;
        return takes;
    }

    string Named(int key)
    {
        if (world.byKey.TryGetValue(key, out var p)) return $"{world.sites.NameOf(key)}, {p.recipe.biome.name.ToLowerInvariant()}";
        return world.Handed().First(h => h.key == key).name.ToLowerInvariant();
    }
}
