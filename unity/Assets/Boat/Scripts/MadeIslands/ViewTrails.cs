using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

// The trails to a view of the ordinary islands (D35, D36, -trails-to-views): which islands have one, where it goes and what its seat gives away, fixed by the world's seed. The footpath is the planting's own (IslandGrowth's trail from a landing to a height); at its landing stands a rag on a stick, half way something worth a stop, at its end a seat, a cairn and a gap in the trees toward one goal: a raft on a reef, an island behind this one, smoke and lamps on another shore, or a canoe with her sail up on a shore of this island no path goes to. A goal counts only if it stands big enough to be noticed, is hidden from the landing and from the water a crew comes in by, and is open from the seat; an island with none gets no seat. From home outward every island whose nearest neighbour does not look for homes first does so itself, and the others look for an island behind, a raft or a canoe and never for homes, so that two in a row seldom show the same. Homes are given away by the lamp at their landing, the one thing here that is seen after dark (LitHomes): hidden from the way in, open from the seat over the other island's own ground and the curve of the world. Metres round the island's middle, bearings from north by east.
public static class ViewTrails
{
    public const float ShortestPath = 45f, LeastClimb = 8f, GapHalf = 5f, GapWidens = 0.05f, GapLongest = 230f, SeatClear = 4.5f, HiddenShare = 0.45f, SeatBack = 1.6f, SitsAt = 1.25f;
    public const float IsleTall = 0.3f, IsleWide = 1.2f, IsleFarthest = 14000f, HomesFarthest = 14000f, LampLeast = 1.2f, RaftNearest = 110f, RaftFarthest = 520f, RaftShallow = -0.15f, RaftDeep = -2.2f, RaftClear = 7f, CanoeNearest = 80f, CanoeFarthest = 300f, CanoeLow = 0.5f, CanoeHigh = 1.8f, CanoeHull = 1.3f, CanoeLong = TrailPieces.CanoeLong, FromAPath = 45f, BrowLeast = 0.7f;
    public const int Salt = 9200, RaftBearings = 48, HomesLookedAt = 5, HomesAtOnce = 4;
    public static readonly Vector2 CairnBehind = new(-2.6f, 1.6f);
    public static readonly float[] Brow = { 0f, 13f, 26f, 39f, 52f, 65f };
    public static readonly float[] WayIn = { 60f, 300f, 900f, 2000f };

    static readonly ConditionalWeakTable<PlantedIsland, ViewTrail> given = new();
    static readonly Dictionary<(int seed, int count), Dictionary<int, TrailGoal>> asked = new();

    public static ViewTrail On(IslandPlan plan) => plan?.planted != null && given.TryGetValue(plan.planted, out var t) ? t : null;

    public static Dictionary<int, TrailGoal> Asks(int worldSeed, List<PlacedIsland> placed, WorldSites sites)
    {
        lock (asked)
        {
            if (asked.TryGetValue((worldSeed, placed.Count), out var known)) return known;
            var askers = placed.Where(p => sites.GrantOf(p) != SiteGrant.City && p.recipe.peak >= LeastClimb).OrderBy(p => World.Distance(p.centre, World.HomeCentre)).ThenBy(p => p.key).ToList();
            var got = new Dictionary<int, TrailGoal>();
            var done = new List<PlacedIsland>();
            foreach (var p in askers)
            {
                var near = done.OrderBy(o => World.Distance(o.centre, p.centre)).Take(2).Select(o => got[o.key]).ToList();
                bool homes = near.Count == 0 || near[0] != TrailGoal.Homes;
                var last = near.Find(o => o != TrailGoal.Homes);
                got[p.key] = homes ? TrailGoal.Homes : near.Exists(o => o != TrailGoal.Homes) ? last == TrailGoal.Raft ? TrailGoal.Canoe : TrailGoal.Raft : Seeded.Unit(worldSeed, p.key, Salt) < 0.5f ? TrailGoal.Raft : TrailGoal.Canoe;
                done.Add(p);
            }
            return asked[(worldSeed, placed.Count)] = got;
        }
    }

    public static TrailGoal Near(int worldSeed, int key, TrailGoal asks) => asks != TrailGoal.Homes ? asks : Seeded.Unit(worldSeed, key, Salt + 6) < 0.5f ? TrailGoal.Raft : TrailGoal.Canoe;

    sealed class Ground
    {
        public IslandShape shape;
        public IslandGrowth growth;
        public float reach, canopy;

        public float Trees(Vector2 p) => canopy > 0f && growth.GroundAt(p) is IslandGround.Low or IslandGround.Mid ? canopy : 0f;

        public bool Sees(Vector3 eye, Vector3 at, float gap)
        {
            var from = new Vector2(eye.x, eye.z);
            var flat = new Vector2(at.x, at.z) - from;
            float run = flat.magnitude, step = Mathf.Max(2f, growth.ground.cell);
            for (float t = step; t < run - 6f; t += step)
            {
                var p = from + flat * (t / run);
                if (Mathf.Abs(p.x) >= reach || Mathf.Abs(p.y) >= reach) continue;
                float h = growth.Height(p);
                if (h <= 0f) continue;
                if (h + (t > gap ? Trees(p) : 0f) > Mathf.Lerp(eye.y, at.y, t / run)) return false;
            }
            return true;
        }
    }

    public static ViewTrail Of(int worldSeed, PlacedIsland p, WorldSites sites, List<PlacedIsland> placed, IslandShape shape, IslandGrowth growth, Func<PlacedIsland, LitHomes> homesOf, Func<Vector2, bool> taken, Action<List<PlacedIsland>> ahead = null)
    {
        if (!Asks(worldSeed, placed, sites).TryGetValue(p.key, out var asks)) return null;
        bool homesFirst = asks is TrailGoal.Homes;
        var other = Near(worldSeed, p.key, asks);
        foreach (var goal in homesFirst ? new[] { TrailGoal.Homes, TrailGoal.Isle, other } : new[] { TrailGoal.Isle, asks })
            if (With(goal, worldSeed, p, sites, placed, shape, growth, homesOf, taken, null, ahead) is { } t) return t;
        return null;
    }

    public static ViewTrail With(TrailGoal goal, int worldSeed, PlacedIsland p, WorldSites sites, List<PlacedIsland> placed, IslandShape shape, IslandGrowth growth, Func<PlacedIsland, LitHomes> homesOf, Func<Vector2, bool> taken, Action<string> why = null, Action<List<PlacedIsland>> ahead = null)
    {
        var trail = growth.trail;
        float climbs = trail.points.Count > 1 ? trail.eye.y - Views.Eye - trail.points[0].y : 0f;
        if (trail.length < ShortestPath || climbs < LeastClimb || !IslandGrowth.Walkable(trail)) { why?.Invoke($"path {(trail.length < ShortestPath ? "short" : climbs < LeastClimb ? "low" : "unwalkable")}"); return null; }
        var g = new Ground { shape = shape, growth = growth, reach = growth.reach, canopy = shape.recipe.biome.canopy };
        var t = new ViewTrail { goal = goal, seed = unchecked(p.key * 31 + worldSeed * 7919) & 0x7fffff, length = trail.length, climbs = climbs, start = trail.landing };
        foreach (var q in trail.points) t.line.Add(new Vector2(q.x, q.z));
        var landed = new Vector3(trail.landing.x, growth.Height(trail.landing) + Views.Eye, trail.landing.y);
        var out_ = (trail.landing.sqrMagnitude > 1f ? trail.landing : Vector2.up).normalized;
        var eye = trail.eye;

        bool SeenBy(Vector3 from, Vector2 at, float top, float gap)
        {
            float shows = top - Outlook.Sunk(from.y, (at - new Vector2(from.x, from.z)).magnitude);
            return shows > 0f && g.Sees(from, new Vector3(at.x, shows, at.y), gap);
        }

        bool Hidden(Vector2 at, float top)
        {
            if (SeenBy(landed, at, top, Views.Clearing)) return false;
            foreach (float off in WayIn)
            {
                var w = trail.landing + out_ * off;
                if (SeenBy(new Vector3(w.x, Outlook.BoatEye, w.y), at, top, 0f)) return false;
            }
            return true;
        }

        bool Take(Vector2 at, float top, float tall, float wide, string of)
        {
            var seen = new Vector3(at.x, top - Outlook.Sunk(trail.eye.y, (at - trail.view).magnitude), at.y);
            var toward = (at - trail.view).normalized;
            bool open = false;
            foreach (float past in Brow)
            {
                var stand = trail.view + toward * past;
                float h = growth.Height(stand);
                if (h < (trail.eye.y - Views.Eye) * BrowLeast || past > 0f && !Walks(growth, trail.view, stand)) break;
                eye = new Vector3(stand.x, h + SitsAt, stand.y);
                open = g.Sees(eye, seen, GapLongest);
                if (open) break;
            }
            if (!open)
            {
                why?.Invoke("not open");
                return false;
            }
            if (!Hidden(at, top))
            {
                why?.Invoke("not hidden");
                return false;
            }
            t.at = at;
            t.of = of;
            t.tall = tall;
            t.wide = wide;
            t.eye = eye;
            t.seat = new Vector2(eye.x, eye.z);
            var off = at - t.seat;
            t.away = off.magnitude;
            t.faces = Mathf.Repeat(Mathf.Atan2(off.x, off.y) * Mathf.Rad2Deg, 360f);
            t.seenFrom = SeenFrom(g, t, seen);
            if (t.seenFrom > HiddenShare) why?.Invoke("seen on the path");
            return t.seenFrom <= HiddenShare;
        }

        int Ahead(List<PlacedIsland> others, int from)
        {
            var asked = new List<PlacedIsland>();
            for (; from < others.Count && asked.Count < HomesAtOnce; from++)
                if (MayShowHomes(g, sites, p, others[from], eye)) asked.Add(others[from]);
            ahead(asked);
            return from;
        }

        bool found = false;
        int looked = 0;
        if (goal == TrailGoal.Raft)
        {
            int turn = (int)(Seeded.Unit(worldSeed, p.key, Salt + 1) * RaftBearings);
            for (float d = RaftNearest; d <= RaftFarthest && !found; d += 14f)
                for (int k = 0; k < RaftBearings && !found; k++)
                {
                    var at = trail.view + IslandShape.Compass((k + turn) % RaftBearings * 360f / RaftBearings) * d;
                    if (Shallow(shape, at)) found = Take(at, TrailPieces.MastHigh * 0.5f, Mathf.Atan2(TrailPieces.MastHigh, d) * Mathf.Rad2Deg, Mathf.Atan2(TrailPieces.RaftLong, d) * Mathf.Rad2Deg, "");
                }
        }
        else if (goal == TrailGoal.Canoe)
        {
            int turn = (int)(Seeded.Unit(worldSeed, p.key, Salt + 1) * RaftBearings);
            for (float d = CanoeNearest; d <= CanoeFarthest && !found; d += 8f)
                for (int k = 0; k < RaftBearings && !found; k++)
                {
                    var at = trail.view + IslandShape.Compass((k + turn) % RaftBearings * 360f / RaftBearings) * d;
                    if (Strand(growth, shape, trail, at)) found = Take(at, growth.Height(at) + CanoeHull, Mathf.Atan2(CanoeLong * 0.86f, d) * Mathf.Rad2Deg, Mathf.Atan2(CanoeLong, d) * Mathf.Rad2Deg, "");
                }
        }
        else
        {
            var others = placed.Where(o => o.key != p.key && World.Distance(o.centre, p.centre) < IsleFarthest).OrderBy(o => World.Distance(o.centre, p.centre)).ToList();
            int known = 0;
            foreach (var o in others)
            {
                var isle = FarIsle.Of(o, sites);
                var by = goal == TrailGoal.Isle ? Giveaways.Skyline : Giveaways.Smoke;
                var off = World.Offset(p.centre, o.centre);
                float away = off.magnitude, tall = Outlook.TallInTheEye(eye.y, isle.top * by.ofTheTop + by.over, away), wide = 2f * Mathf.Atan2(isle.reach, away) * Mathf.Rad2Deg;
                if (goal == TrailGoal.Homes)
                {
                    if (looked >= HomesLookedAt || away > HomesFarthest || tall < Giveaways.Smoke.leastTall || !Clears(g, eye, off)) continue;
                    if (ahead != null && others.IndexOf(o) >= known) known = Ahead(others, others.IndexOf(o));
                    if (homesOf(o) is not { } homes) continue;
                    looked++;
                    for (int k = 0; k < homes.lamps.Length; k++)
                    {
                        var lamp = homes.lamps[k];
                        var at = off + new Vector2(lamp.x, lamp.z);
                        float up = lamp.y - Outlook.Sunk(eye.y, at.magnitude);
                        if (found || up < LampLeast || !homes.ShowsTo(k, trail.view - off, eye.y)) continue;
                        found = Take(at, lamp.y, tall, wide, isle.name + " ");
                    }
                    if (found) break;
                    continue;
                }
                if (tall < IsleTall || wide < IsleWide || sites.GrantOf(o) != SiteGrant.City && !TrailFinds.Holds(o, sites)) continue;
                if (!Take(off, isle.top * 0.75f, tall, wide, isle.name + " ")) continue;
                found = true;
                break;
            }
        }
        if (!found) return null;
        if (TrailFinds.Deal(worldSeed, placed, sites).TryGetValue(p.key, out var had)) t.find = TrailFinds.For(goal, had);
        Lay(t, g, trail, worldSeed, p.key);
        return taken != null && (taken(t.seat) || taken(t.stop) || taken(t.start)) ? null : t;
    }

    static bool MayShowHomes(Ground g, WorldSites sites, PlacedIsland p, PlacedIsland o, Vector3 eye)
    {
        var isle = FarIsle.Of(o, sites);
        var off = World.Offset(p.centre, o.centre);
        float away = off.magnitude;
        return away <= HomesFarthest && Outlook.TallInTheEye(eye.y, isle.top * Giveaways.Smoke.ofTheTop + Giveaways.Smoke.over, away) >= Giveaways.Smoke.leastTall && Clears(g, eye, off);
    }

    static bool Clears(Ground g, Vector3 eye, Vector2 off)
    {
        foreach (float past in Brow)
        {
            var at = new Vector2(eye.x, eye.z) + (off - new Vector2(eye.x, eye.z)).normalized * past;
            if (g.Sees(new Vector3(at.x, eye.y, at.y), new Vector3(off.x, 3f, off.y), GapLongest)) return true;
        }
        return false;
    }

    static bool Walks(IslandGrowth growth, Vector2 a, Vector2 b)
    {
        int n = Mathf.Max(1, Mathf.CeilToInt((b - a).magnitude));
        float run = (b - a).magnitude / n, was = growth.Height(a);
        for (int s = 1; s <= n; s++)
        {
            var q = Vector2.Lerp(a, b, s / (float)n);
            float h = growth.Height(q);
            if (Mathf.Abs(h - was) / run > HillPath.Walkable || growth.GroundAt(q) is IslandGround.River or IslandGround.Lake) return false;
            was = h;
        }
        return true;
    }

    static bool Strand(IslandGrowth growth, IslandShape shape, GrowthTrail trail, Vector2 at)
    {
        float h = growth.Height(at);
        if (h < CanoeLow || h > CanoeHigh || growth.GroundAt(at) != IslandGround.Beach || (at - trail.landing).magnitude < 2f * FromAPath || trail.From(at) < FromAPath) return false;
        foreach (var w in shape.ways)
            if (w.kind != WayKind.Bridge && w.NearestWithin(at, FromAPath, out float d, out _) && d < FromAPath) return false;
        for (int k = 0; k < 8; k++)
            if (growth.Height(at + IslandShape.Compass(45f * k) * (CanoeLong * 0.5f)) is < 0.05f or > 2.8f) return false;
        return true;
    }

    static bool Shallow(IslandShape shape, Vector2 at)
    {
        for (int k = 0; k <= 8; k++)
        {
            float h = shape.Height(k == 0 ? at : at + IslandShape.Compass(45f * k) * RaftClear);
            if (h > RaftShallow || h < RaftDeep) return false;
        }
        return true;
    }

    static float SeenFrom(Ground g, ViewTrail t, Vector3 at)
    {
        int seen = 0, all = 0;
        for (int k = 1; k < t.line.Count; k++)
            for (int s = 0; s < 4; s++)
            {
                var p = Vector2.Lerp(t.line[k - 1], t.line[k], s / 4f);
                all++;
                if (g.Sees(new Vector3(p.x, g.growth.Height(p) + Views.Eye, p.y), at, Views.Clearing)) seen++;
            }
        return seen / (float)Mathf.Max(1, all);
    }

    static (Vector2 at, Vector2 way) Along(List<Vector2> line, float metres)
    {
        for (int k = 1; k < line.Count; k++)
        {
            var ab = line[k] - line[k - 1];
            float l = ab.magnitude;
            if (l < 1e-3f) continue;
            if (metres <= l || k == line.Count - 1) return (line[k - 1] + ab * Mathf.Clamp01(metres / l), ab / l);
            metres -= l;
        }
        return (line[0], Vector2.up);
    }

    static void Lay(ViewTrail t, Ground g, GrowthTrail trail, int worldSeed, int key)
    {
        var way = IslandShape.Compass(t.faces);
        var (first, along) = Along(t.line, 7f);
        t.start = first;
        t.startWay = Mathf.Repeat(Mathf.Atan2(along.x, along.y) * Mathf.Rad2Deg, 360f);
        var (half, on) = Along(t.line, t.length * 0.55f);
        t.stop = half + new Vector2(on.y, -on.x) * (Seeded.Unit(worldSeed, key, Salt + 2) < 0.5f ? 2.1f : -2.1f);
        t.stopKind = (int)(Seeded.Unit(worldSeed, key, Salt + 3) * 3f);
        float brow = (t.seat - trail.view).magnitude;
        if (brow > 1f)
        {
            var side = new Vector2(way.y, -way.x) * (Seeded.Unit(worldSeed, key, Salt + 4) < 0.5f ? 1f : -1f);
            int n = Mathf.Max(2, Mathf.CeilToInt(brow / 4f));
            for (int k = 0; k <= n; k++) t.on.Add(Vector2.Lerp(trail.view, t.seat - way * SeatBack, k / (float)n) + side * (Mathf.Sin(Mathf.PI * k / n) * Mathf.Min(3f, brow * 0.09f)));
        }
        for (float d = 4f; d < Mathf.Min(GapLongest, t.away - 4f); d += 4f)
        {
            var p = t.seat + way * d;
            float h = g.growth.Height(p), trees = g.Trees(p), line = Mathf.Lerp(t.eye.y, Sill(t), d / t.away);
            if (trees > 0f && h + trees > line - 1f) t.felled.Add((p, GapHalf + GapWidens * d));
        }
        for (int k = 0; k < t.felled.Count && t.stumps.Count < 5; k += 2)
        {
            var (p, reach) = t.felled[k];
            t.stumps.Add(p + new Vector2(way.y, -way.x) * ((k % 4 == 0 ? 1f : -1f) * reach * 0.6f));
        }
    }

    static float Sill(ViewTrail t) => t.goal is TrailGoal.Raft or TrailGoal.Canoe ? 0.5f : 0f;

    public static IEnumerable<(Vector2 at, float reach)> Kept(ViewTrail t)
    {
        yield return (t.start, 2.2f);
        yield return (t.stop, 1.6f);
        yield return (t.seat, SeatClear);
        if (t.goal == TrailGoal.Canoe) yield return (t.at, CanoeLong * 0.7f);
        foreach (var f in t.felled) yield return f;
    }

    public static ViewTrail Give(int worldSeed, PlacedIsland p, WorldSites sites, List<PlacedIsland> placed, IslandShape shape, IslandGrowth growth, IslandPlan plan, Func<PlacedIsland, LitHomes> homesOf, Action<List<PlacedIsland>> ahead = null)
    {
        var t = Of(worldSeed, p, sites, placed, shape, growth, homesOf, plan.bare, ahead);
        if (t == null) return null;
        foreach (var (at, reach) in Kept(t)) plan.planted.rounds.Add(new PlantedIsland.Round { at = at, reach = reach });
        var way = IslandShape.Compass(t.faces);
        plan.planted.overlook = Vector2.zero;
        if (plan.planted.view.HasValue) plan.planted.view = t.seat - way * CairnBehind.y + new Vector2(way.y, -way.x) * CairnBehind.x - PathMarks.CairnFrom(plan.planted.seed);
        if (t.on.Count > 1)
        {
            plan.planted.trodden.Add(t.on);
            for (int k = 1; k < t.on.Count; k++) plan.planted.Add(t.on[k - 1], t.on[k], PlantedIsland.TroddenHalf);
        }
        given.Add(plan.planted, t);
        return t;
    }
}
