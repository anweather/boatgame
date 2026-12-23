// A settlement walked by its key (TownWalk): its ground, buildings with their doors open, pieces, fences, boats and things gathered as they are drawn, each its own source; then every home's floors, every stair, ladder and bridge, every way, door leaf and window judged, and what is wrong said as a fault with its place.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public sealed class WalkFault
{
    public readonly string kind, who, what;
    public readonly Vector3 at;
    public readonly float weight;

    public WalkFault(string kind, string who, string what, Vector3 at, float weight)
    {
        this.kind = kind;
        this.who = who;
        this.what = what;
        this.at = at;
        this.weight = weight;
    }

    public override string ToString() => $"{kind} | {who} | {what} | {at.x:0.0}, {at.y:0.0}, {at.z:0.0}";
}

public sealed class TownWalked
{
    public const float RoomLeast = 1.2f, UpperLeast = 0.6f, HeadRoomOnStair = 1.62f, OpensLeast = 60f, WayGap = 0.8f, FloorShare = 0.35f, FloorLeast = 0.3f, HeadLand = 0.25f;

    public sealed class Source
    {
        public string name, kind;
        public KitRecipe recipe;
        public Vector3 corner;
        public Quaternion turn;
        public bool mirrored;
        public int building = -1;
        public KitMesh mesh;
        public List<Vector3> triangles;
        public List<int> skin;
        public Vector3 lo, hi;

        public Vector3 World(Vector3 p) => corner + turn * (mirrored ? new Vector3(recipe.frontage - p.x, p.y, p.z) : p);

        public Vector3 Local(Vector3 p)
        {
            var q = Quaternion.Inverse(turn) * (p - corner);
            return mirrored ? new Vector3(recipe.frontage - q.x, q.y, q.z) : q;
        }

        public string Look(int triangle) => skin[triangle] < 0 ? CityLooks.Thatch : mesh.skins[skin[triangle]].look;
    }

    public readonly string key;
    public readonly SettlementPlan plan;
    public readonly ITestGround ground;
    public readonly List<Source> sources = new();
    public readonly TownWalk walk;
    public readonly List<WalkFault> faults = new();
    public readonly SortedDictionary<string, (int walked, int wrong)> counted = new();
    public Vector3 start;
    public readonly KitMesh drawn;

    public readonly MadePlace place;

    public TownWalked(string key) : this(PlaceList.Find(key), TestGroundVillages.Plan(key), TestGrounds.Use(key))
    {
    }

    public TownWalked(MadePlace place) : this(place, place.Plan, place.Ground)
    {
    }

    TownWalked(MadePlace place, SettlementPlan plan, ITestGround ground)
    {
        this.place = place;
        this.plan = plan;
        this.ground = ground;
        key = place.key;
        _ = ground.Height(0f, 0f);
        drawn = TownWalkMaker.Drawn(place);
        Shared();
        Again(TownWalkMaker.Drawn(place));
        var trodden = plan.buildings.Select(b => (b.at - Vector2.one * 8f, b.at + Vector2.one * 8f)).ToList();
        foreach (var (_, line, half) in TownWalkMaker.Ways(place))
            for (int k = 1; k < line.Length; k++)
            {
                int n = Mathf.Max(1, Mathf.CeilToInt(Vector2.Distance(line[k - 1], line[k]) / 3f));
                for (int i = 0; i < n; i++)
                {
                    Vector2 a = Vector2.Lerp(line[k - 1], line[k], i / (float)n), b = Vector2.Lerp(line[k - 1], line[k], (i + 1f) / n), o = Vector2.one * (half + 1.5f);
                    trodden.Add((Vector2.Min(a, b) - o, Vector2.Max(a, b) + o));
                }
            }
        walk = new TownWalk(sources.Select((s, i) => (i, s.triangles)).ToList(), trodden, ground.Height, ground.Water);
        Started();
        Judge();
    }

    bool Lands(Vector2 p, float within) => walk.SetDown(new Vector3(p.x, Mathf.Max(ground.Height(p.x, p.y), ground.Water), p.y), within, 2.5f);

    void Started()
    {
        float before = 0f;
        bool swam = false;
        foreach (var (name, line, half) in TownWalkMaker.Ways(place))
        {
            bool first = before == 0f;
            if (Met(line, half)) continue;
            var from = line.Where(p => Lands(p, 1.2f)).Take(1).ToList();
            if (from.Count == 0) continue;
            if (first) start = new Vector3(from[0].x, 0f, from[0].y);
            walk.waded = false;
            walk.Walk();
            Ladders();
            bool byWater = swam && walk.waded;
            swam |= walk.waded;
            float area = walk.Area, more = area - before;
            before = area;
            if (!first && !byWater) faults.Add(new WalkFault("cut", $"{name}{On(from[0])}", $"not come to from where the walk began; set down on it, a person walks {more:0} m2 more", walk.Near(new Vector3(from[0].x, Mathf.Max(ground.Height(from[0].x, from[0].y), ground.Water), from[0].y), 1.5f, 2.5f, 2.5f).Where(q => q.reached).Select(q => q.at).DefaultIfEmpty(new Vector3(from[0].x, ground.Water, from[0].y)).First() + Vector3.up * 0.8f, 12f + Mathf.Min(8f, more / 1000f)));
        }
        Count("walk", faults.Any(f => f.kind == "cut"));
    }

    string On(Vector2 p)
    {
        var by = walk.Spots(p - Vector2.one, p + Vector2.one, ground.Water - 0.3f, 200f).Where(q => q.stands && q.source >= 0).Select(q => sources[q.source].name).GroupBy(n => n).OrderByDescending(g => g.Count()).FirstOrDefault();
        return by == null ? "" : $" ({by.Key})";
    }

    bool Met(Vector2[] line, float half)
    {
        for (int k = 1; k < line.Length; k++)
            for (float t = 0f; t <= 1f; t += 0.5f)
            {
                var p = Vector2.Lerp(line[k - 1], line[k], t);
                if (walk.Spots(p - Vector2.one * half, p + Vector2.one * half, -50f, 200f).Any(q => q.reached)) return true;
            }
        return false;
    }

    void Shared()
    {
        var by = drawn.Parted.ToDictionary(o => (o.kind ?? "", o.index));
        for (int i = 0; i < plan.buildings.Count; i++)
        {
            var h = plan.buildings[i];
            var (corner, turn) = TownWalkMaker.Stands(h, place);
            var o = by[(QuarterPieces.Building, i)];
            sources.Add(new Source { name = h.household.name ?? h.kit ?? "a cottage", kind = h.kit ?? "cottage", building = i, corner = corner, turn = turn, mirrored = h.mirrored, recipe = h.kit == null ? null : o.recipe });
            Taken(sources[^1], o);
        }
        for (int i = 0; i < plan.pieces.Count; i++)
        {
            var o = by[(QuarterPieces.Piece, i)];
            sources.Add(new Source { name = o.recipe.type, kind = "piece", recipe = o.recipe, corner = o.corner, turn = o.turn });
            Taken(sources[^1], o);
        }
        sources.Add(new Source { name = "the fences, boats, racks and things", kind = "rest" });
        Taken(sources[^1], by[("", 0)]);
        int laid = drawn.Triangles + drawn.thatch.triangles.Count / 3, walked = sources.Sum(s => s.triangles.Count / 3);
        Count("drawn", laid != walked);
        if (laid != walked) faults.Add(new WalkFault("drawn", key, $"{laid} triangles are drawn and {walked} walked", default, 20f));
    }

    void Taken(Source s, KitMesh.Owned o)
    {
        s.mesh = drawn;
        s.triangles = new List<Vector3>();
        s.skin = new List<int>();
        foreach (var (k, from, to) in o.triangles)
        {
            var skin = drawn.skins[k];
            for (int i = from; i < to; i++) s.triangles.Add(skin.vertices[skin.triangles[i]]);
            for (int i = from; i < to; i += 3) s.skin.Add(k);
        }
        foreach (var (from, to) in o.straw)
        {
            for (int i = from; i < to; i++) s.triangles.Add(drawn.thatch.vertices[drawn.thatch.triangles[i]]);
            for (int i = from; i < to; i += 3) s.skin.Add(-1);
        }
        s.lo = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
        s.hi = -s.lo;
        foreach (var v in s.triangles)
        {
            s.lo = Vector3.Min(s.lo, v);
            s.hi = Vector3.Max(s.hi, v);
        }
    }

    public static string Unlike(KitMesh one, KitMesh.Owned a, KitMesh other, KitMesh.Owned b)
    {
        static Dictionary<string, (int n, double x, double y, double z)> Said(KitMesh m, KitMesh.Owned o)
        {
            var by = new Dictionary<string, (int, double, double, double)>();
            foreach (var (k, from, to) in o.triangles)
            {
                var skin = m.skins[k];
                by.TryGetValue(skin.look, out var q);
                for (int i = from; i < to; i++)
                {
                    var v = skin.vertices[skin.triangles[i]];
                    q = (q.Item1 + 1, q.Item2 + v.x, q.Item3 + v.y, q.Item4 + v.z);
                }
                by[skin.look] = q;
            }
            int straw = o.straw.Sum(r => r.to - r.from);
            if (straw > 0) by[CityLooks.Thatch] = (straw, 0.0, 0.0, 0.0);
            return by;
        }
        Dictionary<string, (int n, double x, double y, double z)> p = Said(one, a), q = Said(other, b);
        foreach (string look in p.Keys.Union(q.Keys))
        {
            p.TryGetValue(look, out var u);
            q.TryGetValue(look, out var v);
            if (u.n != v.n) return $"{u.n / 3} triangles of {look}, {v.n / 3} the second time";
            if (Math.Max(Math.Abs(u.x - v.x), Math.Max(Math.Abs(u.y - v.y), Math.Abs(u.z - v.z))) > 0.001 * u.n) return $"{look} lies elsewhere the second time";
        }
        return null;
    }

    void Again(KitMesh second)
    {
        var by = second.Parted.ToDictionary(o => (o.kind ?? "", o.index));
        foreach (var o in drawn.Parted)
        {
            string unlike = by.TryGetValue((o.kind ?? "", o.index), out var b) ? Unlike(drawn, o, second, b) : "is not there the second time";
            Count("made again", unlike != null);
            string who = o.kind == QuarterPieces.Building ? sources[o.index].name : o.recipe?.type ?? "the fences, boats, racks and things";
            if (unlike != null) faults.Add(new WalkFault("made again", who, $"the town made a second time is not the town that is drawn: {unlike}", o.corner + Vector3.up, 15f));
        }
    }

    public sealed class Climb
    {
        public Source on;
        public string kind, name;
        public bool crawled, laddered;
        public List<Vector3> treads;

        public Vector3 Foot => treads[0];
        public Vector3 Head => treads[^1];
        public float Rise => Head.y - Foot.y;
        public float Run => Enumerable.Range(1, treads.Count - 1).Sum(i => new Vector2(treads[i].x - treads[i - 1].x, treads[i].z - treads[i - 1].z).magnitude);
        public bool ByHand => kind != "bridge" && Rise > TownWalk.Steepest * Run;
    }

    List<Climb> climbs;

    public IReadOnlyList<Climb> Climbs => climbs ??= Found();

    const float ClimbLeast = 0.45f, TreadWide = 0.12f, TreadArea = 0.035f, LadderRungs = 3f, FlightEnds = 0.75f;

    List<Climb> Found()
    {
        var all = new List<Climb>();
        foreach (var s in sources)
        {
            if (s.recipe == null || s.name.StartsWith("children")) continue;
            foreach (var c in s.recipe.climbs)
                if (c.treads.Count > 1) all.Add(new Climb { on = s, kind = "stair", name = c.what, crawled = c.crawled, treads = c.treads.Select(s.World).ToList() });
            int own = all.Count;
            var solids = s.recipe.All.Where(o => o.part >= 0).ToLookup(o => o.part);
            for (int p = 0; p < s.recipe.parts.Count; p++)
            {
                var part = s.recipe.parts[p];
                if (part is not KitPart.Stair and not KitPart.Bridge) continue;
                List<Vector3> treads = new(), rungs = new();
                foreach (var o in solids[p])
                {
                    var axes = new[] { (o.turn * Vector3.right, o.size.x), (o.turn * Vector3.up, o.size.y), (o.turn * Vector3.forward, o.size.z) };
                    int up = Enumerable.Range(0, 3).OrderByDescending(i => Mathf.Abs(axes[i].Item1.y)).First();
                    if (Mathf.Abs(axes[up].Item1.y) < 0.985f) continue;
                    float a = Mathf.Abs(axes[(up + 1) % 3].Item2), b = Mathf.Abs(axes[(up + 2) % 3].Item2);
                    bool rung = part == KitPart.Stair && Mathf.Max(a, b) > 0.25f && Mathf.Max(a, b) < 0.9f && Mathf.Min(a, b) >= 0.025f;
                    if (!rung && (Mathf.Min(a, b) < TreadWide || a * b < TreadArea)) continue;
                    (rung && (Mathf.Min(a, b) < TreadWide || a * b < TreadArea) ? rungs : treads).Add(s.World(o.at + Vector3.up * (Mathf.Abs(axes[up].Item2) * 0.5f)));
                }
                if (treads.Count < 3) treads.AddRange(rungs);
                if (treads.Count < 2) continue;
                if (part == KitPart.Bridge)
                {
                    var far = treads.OrderByDescending(t => Vector3.Distance(t, treads[0])).First();
                    treads = treads.OrderBy(t => Vector3.Distance(t, far)).ToList();
                    if (Vector3.Distance(treads[0], treads[^1]) < 1.2f) continue;
                }
                else
                {
                    treads = treads.GroupBy(t => Mathf.RoundToInt(t.y * 20f)).OrderBy(g => g.Key).Select(g => g.Aggregate(Vector3.zero, (x, y) => x + y) / g.Count()).ToList();
                    if (treads[^1].y - treads[0].y < ClimbLeast) continue;
                }
                all.Add(new Climb { on = s, kind = part == KitPart.Bridge ? "bridge" : "stair", name = part == KitPart.Bridge ? "a bridge" : "a stair", treads = treads });
            }
            var walkedUp = all.Skip(own).ToList();
            foreach (var (foot, head, _) in s.recipe.ladders)
                if (Laddered(s, foot, head) is var l && !walkedUp.Exists(c => Vector3.Distance(c.Foot, l.Foot) < FlightEnds && Vector3.Distance(c.Head, l.Head) < FlightEnds)) all.Add(l);
        }
        foreach (var c in all) if (c.ByHand) c.kind = "ladder";
        return all;
    }

    const float RungsApart = 0.25f;

    static Climb Laddered(Source s, Vector3 foot, Vector3 head)
    {
        int n = Mathf.Max(2, Mathf.CeilToInt((head.y - foot.y) / RungsApart));
        return new Climb { on = s, kind = "stair", name = "a ladder", laddered = true, treads = Enumerable.Range(0, n + 1).Select(i => s.World(Vector3.Lerp(foot, head, i / (float)n))).ToList() };
    }

    bool Wet(Climb c) => c.kind != "bridge" && ground.Height(c.Foot.x, c.Foot.z) < ground.Water - 0.3f && c.Foot.y < ground.Water + 0.6f;

    readonly HashSet<Climb> gripped = new();

    void Ladders()
    {
        for (bool more = true; more;)
        {
            more = false;
            foreach (var c in Climbs.Where(c => c.ByHand && !gripped.Contains(c)))
            {
                if (!Wet(c) && !walk.Near(c.Foot, 0.75f, 0.9f, 0.35f).Any(q => q.reached)) continue;
                gripped.Add(c);
                if (!walk.Near(c.Head, 0.75f, 0.35f, 0.55f).Any(q => q.stands)) continue;
                foreach (var q in walk.Near(c.Head, 0.75f, 0.35f, 0.55f).Where(q => q.stands && !q.reached).ToList()) walk.SetDown(q.at, 0.05f, 0.05f);
                walk.Walk();
                more = true;
            }
        }
    }

    void Count(string kind, bool wrong)
    {
        counted.TryGetValue(kind, out var c);
        counted[kind] = (c.walked + 1, c.wrong + (wrong ? 1 : 0));
    }

    void Judge()
    {
        var found = new List<WalkFault>[sources.Count];
        foreach (var s in sources.Where(s => s.building >= 0 && s.recipe != null)) Home(s);
        foreach (var h in plan.buildings.Where(h => h.kit == null)) Cottage(h);
        foreach (var c in Climbs) Climbed(c);
        foreach (var (name, line, half) in TownWalkMaker.Ways(place)) Way(name, line, half);
        foreach (var (name, line, half) in TownWalkMaker.Heights(place)) Through(name, line, half);
        Parallel.For(0, sources.Count, i =>
        {
            found[i] = new List<WalkFault>();
            if (sources[i].building >= 0 && sources[i].recipe != null) Looked(sources[i], found[i]);
        });
        foreach (var f in found) faults.AddRange(f);
        faults.Sort((a, b) => b.weight.CompareTo(a.weight));
    }

    const float Thick = 0.05f;

    static int Entered(List<(Vector3 lo, Vector3 hi)> floors, KitRecipe r) => floors.Count == 0 || r.doors.Count == 0 ? 0 : Enumerable.Range(0, floors.Count).OrderBy(i => Mathf.Abs(floors[i].lo.y - r.doors[0].at.y)).First();

    IEnumerable<TownWalk.Spot> On(Source s, (Vector3 lo, Vector3 hi) floor, float level, float below = 0.12f, float above = 0.14f)
    {
        var corners = new[] { floor.lo, floor.hi, new Vector3(floor.lo.x, 0f, floor.hi.z), new Vector3(floor.hi.x, 0f, floor.lo.z) }.Select(s.World).ToArray();
        var lo = new Vector2(corners.Min(c => c.x), corners.Min(c => c.z));
        var hi = new Vector2(corners.Max(c => c.x), corners.Max(c => c.z));
        var heights = new[] { floor.lo, floor.hi, new Vector3(floor.lo.x, 0f, floor.hi.z), new Vector3(floor.hi.x, 0f, floor.lo.z) }.Select(c => s.World(new Vector3(c.x, level, c.z)).y).ToArray();
        foreach (var q in walk.Spots(lo, hi, heights.Min() - below - Thick, heights.Max() + above + Thick))
        {
            var p = s.Local(q.at);
            if (p.y < level - below || p.y > level + above) continue;
            if (p.x >= floor.lo.x && p.x <= floor.hi.x && p.z >= floor.lo.z && p.z <= floor.hi.z) yield return q;
        }
    }

    void Cottage(SettlementBuilding h)
    {
        var at = CottageDress.Corner(h);
        var door = at + Along(h) * (CottageDress.DoorAt(h) + 0.45f) + h.front * 0.9f;
        bool come = walk.Near(new Vector3(door.x, h.floor, door.y), 0.8f, 1.5f, 0.5f).Any(q => q.reached);
        if (!come) faults.Add(new WalkFault("cottage door", h.household.name ?? "a cottage", "nobody can come to its door", new Vector3(door.x, h.floor + 1f, door.y), 8f));
        Count("cottage door", !come);
    }

    static Vector2 Along(SettlementBuilding h)
    {
        var x = Quaternion.Euler(0f, h.Turn, 0f) * Vector3.right;
        return new Vector2(x.x, x.z);
    }

    void Home(Source s)
    {
        var r = s.recipe;
        bool wrong = false;
        void Say(string what, Vector3 at, float weight)
        {
            wrong = true;
            faults.Add(new WalkFault("home", s.name, what, at, weight));
        }
        if (r.doors.Count == 0)
        {
            if (r.shut == null) Say("has no door", s.World(new Vector3(r.frontage * 0.5f, 1f, 0f)), 5f);
            Count("home", wrong);
            return;
        }
        var d = r.doors[0];
        var sill = s.World(d.at);
        if (!walk.Near(s.World(d.at + new Vector3(0f, 0f, -1.1f)), 0.9f, 1.2f, 0.4f).Any(q => q.reached)) Say("nobody can come to its door", sill + Vector3.up, 10f);
        else if (!walk.Near(s.World(d.at + new Vector3(0f, 0f, 0.7f)), 0.45f, 0.4f, 0.4f).Any(q => q.reached)) Say("its door is come to but not gone in at", sill + Vector3.up, 9f);
        var floors = TownWalkMaker.Floors(r);
        int entered = Entered(floors, r);
        for (int i = 0; i < floors.Count; i++)
        {
            float level = i == entered ? d.at.y : floors[i].lo.y;
            int stands = 0, reached = 0;
            foreach (var q in On(s, floors[i], level))
            {
                if (q.clear > 90f || !q.stands) continue;
                stands++;
                if (q.reached) reached++;
            }
            float a = reached * TownWalk.Cell * TownWalk.Cell, all = stands * TownWalk.Cell * TownWalk.Cell;
            Floors.Add((s.name, i, a, all));
            var mid = s.World(new Vector3((floors[i].lo.x + floors[i].hi.x) * 0.5f, level + 1f, (floors[i].lo.z + floors[i].hi.z) * 0.5f));
            if (a < Mathf.Min(i == entered ? RoomLeast : UpperLeast, 0.8f * all) || all < FloorLeast || a < FloorShare * all) Say($"{(i == entered ? "its floor" : $"its floor {level:0.0} m up")}: {a:0.0} of {all:0.0} m2 reached", mid, i == entered ? 7f : 8f);
        }
        Count("home", wrong);
    }

    public readonly List<(string who, int floor, float reached, float all)> Floors = new();

    const float Aside = TownWalk.Wide * 0.5f, SideShare = 0.25f;

    List<(Vector3 t, (float y, int source)? over)> Overhead(Climb c)
    {
        var middle = c.treads.Select(t => (t, over: walk.Over(t, 0.45f, HeadRoomOnStair))).Where(q => q.over != null).ToList();
        if (middle.Count > 0) return middle;
        var sides = new List<(Vector3 t, (float y, int source)? over)>();
        for (int i = 0; i < c.treads.Count; i++)
        {
            var way = c.treads[Mathf.Min(i + 1, c.treads.Count - 1)] - c.treads[Mathf.Max(0, i - 1)];
            var side = new Vector3(way.z, 0f, -way.x).normalized * Aside;
            var hit = new[] { side, -side }.Select(o => walk.Over(c.treads[i] + o, 0.45f, HeadRoomOnStair)).Where(o => o != null).OrderBy(o => o.Value.y).FirstOrDefault();
            if (hit != null) sides.Add((c.treads[i], hit));
        }
        return sides.Count > SideShare * c.treads.Count ? sides : middle;
    }

    string Upto(Climb c)
    {
        int been = c.treads.FindLastIndex(t => walk.Near(t, 0.3f, 0.06f, 0.06f).Any(q => q.reached));
        if (been < 0) return $", nor any of its steps, the first at {c.Foot.x:0.0}, {c.Foot.y:0.00}, {c.Foot.z:0.0}{string.Concat(walk.Near(c.Foot, 0.2f, 0.05f, 0.05f).Take(1).Select(q => q.stands ? ", which can be stood on" : ", stopped by " + walk.Stopped(q.at)))}";
        if (been == c.treads.Count - 1) return $", climbed to its last step at {c.Head.y:0.00}";
        var next = walk.Near(c.treads[been + 1], 0.25f, 0.05f, 0.05f).OrderBy(q => new Vector2(q.at.x - c.treads[been + 1].x, q.at.z - c.treads[been + 1].z).magnitude).FirstOrDefault();
        return $", climbed to step {been + 1} of {c.treads.Count}; the next, {c.treads[been + 1].y - c.treads[been].y:0.00} up, {(next.stands ? "can be stood on" : "is stopped by " + walk.Stopped(next.at))}";
    }

    static string Nearest(Source s, Vector3 p)
    {
        int best = 0;
        float least = float.MaxValue;
        for (int t = 0; t < s.triangles.Count; t += 3)
        {
            float d = ((s.triangles[t] + s.triangles[t + 1] + s.triangles[t + 2]) / 3f - p).sqrMagnitude;
            if (d < least) (best, least) = (t / 3, d);
        }
        return s.Look(best);
    }

    const float CrawlHigh = 0.8f, CrawlLeast = 0.6f;

    void Climbed(Climb c)
    {
        bool wrong = false;
        void Say(string what, Vector3 at, float weight)
        {
            wrong = true;
            faults.Add(new WalkFault(c.kind, c.on.name, $"{c.name}, {c.Rise:0.0} m up: {what}", at, weight));
        }
        string By(int source, Vector3 near) => source < 0 ? "the ground" : $"{(sources[source] == c.on ? "its own building" : sources[source].name)} ({Nearest(sources[source], near)})";
        if (!Wet(c) && !walk.Near(c.Foot, 0.8f, 0.45f, 0.35f).Any(q => q.reached)) Say(c.kind == "bridge" ? "its one end is not come to" : "its foot is not come to", c.Foot + Vector3.up * 0.5f, 6f);
        var heads = walk.Near(c.Head, 0.95f, c.kind == "bridge" ? 0.35f : 0.12f, 0.5f).Where(q => q.reached).ToList();
        var past = heads.Where(q => c.treads.Take(c.treads.Count - 1).All(t => new Vector2(t.x - q.at.x, t.z - q.at.z).magnitude > 0.2f || Mathf.Abs(t.y - q.at.y) > 0.05f)).ToList();
        if (c.crawled)
        {
            float lies = walk.Near(c.Head, 1.2f, 0.35f, 0.6f).Count(q => q.source >= 0 && q.clear > CrawlHigh) * TownWalk.Cell * TownWalk.Cell;
            if (lies < CrawlLeast) Say($"no room to crawl in at its head: {lies:0.0} m2", c.Head, 6f);
        }
        else if (heads.Count == 0) Say(c.kind == "bridge" ? "its other end is not come to" : "its head is not come to" + Upto(c), c.Head + Vector3.up * 0.5f, 6.5f);
        else if (past.Count * TownWalk.Cell * TownWalk.Cell < HeadLand) Say("no room to stand at its head", c.Head + Vector3.up * 0.5f, 5f);
        if (c.kind != "ladder")
        {
            var low = Overhead(c);
            if (low.Count > 0)
            {
                var worst = low.OrderBy(q => q.over.Value.y).First();
                Say($"on {low.Count} of its {c.treads.Count} steps a person meets {By(worst.over.Value.source, new Vector3(worst.t.x, worst.over.Value.y, worst.t.z))}, the lowest {worst.over.Value.y - worst.t.y:0.0} m over the step", worst.t + Vector3.up * 1.2f, 4f + low.Count / (float)c.treads.Count);
            }
        }
        else
        {
            var barred = c.treads.Select(t => (t, over: walk.Over(t, 0.45f, 1.2f))).Where(q => q.over != null && q.over.Value.source != sources.IndexOf(c.on)).ToList();
            if (barred.Count > 0) Say($"{By(barred[0].over.Value.source, barred[0].t + Vector3.up * 0.8f)} stands in it", barred[0].t + Vector3.up * 0.5f, 5f);
        }
        Count(c.kind, wrong);
    }

    void Way(string name, Vector2[] line, float half)
    {
        float unreached = 0f;
        Vector2 from = default;
        bool wrong = false;
        void Close(Vector2 to)
        {
            if (unreached > WayGap)
            {
                wrong = true;
                var mid = Vector2.Lerp(from, to, 0.5f);
                faults.Add(new WalkFault("way", $"{name}{On(from)}", $"not walked for {unreached:0.0} m, from {from.x:0.0}, {from.y:0.0} to {to.x:0.0}, {to.y:0.0}", new Vector3(mid.x, Mathf.Max(ground.Water, ground.Height(mid.x, mid.y)) + 0.8f, mid.y), 3f + Mathf.Min(3f, unreached * 0.2f)));
            }
            unreached = 0f;
        }
        for (int k = 1; k < line.Length; k++)
        {
            float length = Vector2.Distance(line[k - 1], line[k]);
            int n = Mathf.Max(1, Mathf.CeilToInt(length / 0.4f));
            for (int i = 0; i < n; i++)
            {
                var p = Vector2.Lerp(line[k - 1], line[k], (i + 0.5f) / n);
                float reach = Mathf.Max(0.3f, half);
                bool been = walk.Spots(p - Vector2.one * reach, p + Vector2.one * reach, -50f, 200f).Any(q => q.reached);
                bool swum = !been && ground.Height(p.x, p.y) < ground.Water - TownWalk.Wades && !name.Contains("bridge") && !walk.Spots(p - Vector2.one * reach, p + Vector2.one * reach, ground.Water, 200f).Any(q => q.stands);
                if (been || swum) Close(p);
                else
                {
                    if (unreached == 0f) from = p;
                    unreached += length / n;
                }
            }
        }
        Close(line[^1]);
        Count("way", wrong);
    }

    void Through(string name, Vector3[] line, float half)
    {
        var ladders = climbs.Where(c => c.ByHand).Select(c => (c.Foot, c.Head)).ToList();
        float up = TownWalk.Step + 0.3f, within = Mathf.Max(0.5f, half);
        bool Come(Vector3 a, Vector3 b, float length) => walk.Way(a, b, ladders, within, up, 2.2f * length + 5f) != null;
        var at = new List<Vector3> { line[0] };
        float whole = 0f;
        for (int k = 1; k < line.Length; k++)
        {
            float length = Vector3.Distance(line[k - 1], line[k]);
            whole += length;
            int n = Mathf.Max(1, Mathf.CeilToInt(length / 1.5f));
            for (int i = 1; i <= n; i++) at.Add(Vector3.Lerp(line[k - 1], line[k], i / (float)n));
        }
        at.RemoveAll(p => walk.Way(p, p, ladders, within, up, 0f) == null);
        if (at.Count < 2) return;
        bool cut = false;
        if (!Come(at[0], at[^1], whole))
            for (int k = 1; k < at.Count && !cut; k++)
            {
                if (Come(at[k - 1], at[k], Vector3.Distance(at[k - 1], at[k]))) continue;
                cut = true;
                faults.Add(new WalkFault("through", name, $"no going on along it, from {at[k - 1].x:0.0}, {at[k - 1].y:0.0}, {at[k - 1].z:0.0} to {at[k].x:0.0}, {at[k].y:0.0}, {at[k].z:0.0}", Vector3.Lerp(at[k - 1], at[k], 0.5f) + Vector3.up * 0.8f, 4f));
            }
        Count("through", cut);
    }

    public sealed class Rays
    {
        const float Grid = 0.4f;
        readonly Dictionary<(int, int), List<int>> cells = new();
        readonly List<Vector3> v = new();
        readonly List<int> source = new(), triangle = new();
        readonly TownWalked town;

        public Rays(TownWalked town, Vector3 lo, Vector3 hi)
        {
            this.town = town;
            for (int s = 0; s < town.sources.Count; s++)
            {
                var o = town.sources[s];
                if (o.lo.x > hi.x || o.hi.x < lo.x || o.lo.z > hi.z || o.hi.z < lo.z || o.lo.y > hi.y || o.hi.y < lo.y) continue;
                for (int t = 0; t < o.triangles.Count; t += 3)
                {
                    Vector3 a = o.triangles[t], b = o.triangles[t + 1], c = o.triangles[t + 2];
                    var p = Vector3.Min(a, Vector3.Min(b, c));
                    var q = Vector3.Max(a, Vector3.Max(b, c));
                    if (p.x > hi.x || q.x < lo.x || p.z > hi.z || q.z < lo.z || p.y > hi.y || q.y < lo.y) continue;
                    int id = source.Count;
                    source.Add(s);
                    triangle.Add(t / 3);
                    v.Add(a);
                    v.Add(b);
                    v.Add(c);
                    for (int x = At(Mathf.Max(p.x, lo.x)); x <= At(Mathf.Min(q.x, hi.x)); x++)
                        for (int z = At(Mathf.Max(p.z, lo.z)); z <= At(Mathf.Min(q.z, hi.z)); z++)
                        {
                            if (!cells.TryGetValue((x, z), out var list)) cells[(x, z)] = list = new List<int>();
                            list.Add(id);
                        }
                }
            }
        }

        static int At(float x) => Mathf.FloorToInt(x / Grid);

        public IEnumerable<(float far, int source, int triangle)> Hits(Vector3 from, Vector3 to)
        {
            var way = to - from;
            var seen = new HashSet<int>();
            for (int x = At(Mathf.Min(from.x, to.x)); x <= At(Mathf.Max(from.x, to.x)); x++)
                for (int z = At(Mathf.Min(from.z, to.z)); z <= At(Mathf.Max(from.z, to.z)); z++)
                {
                    if (!cells.TryGetValue((x, z), out var list)) continue;
                    foreach (int id in list)
                    {
                        Vector3 a = v[id * 3], e = v[id * 3 + 1] - a, f = v[id * 3 + 2] - a, h = Vector3.Cross(way, f);
                        float d = Vector3.Dot(e, h);
                        if (Mathf.Abs(d) < 1e-9f) continue;
                        var s = from - a;
                        float u = Vector3.Dot(s, h) / d;
                        if (u < 0f || u > 1f) continue;
                        var q = Vector3.Cross(s, e);
                        float w = Vector3.Dot(way, q) / d;
                        if (w < 0f || u + w > 1f) continue;
                        float t = Vector3.Dot(f, q) / d;
                        if (t >= 0f && t <= 1f && seen.Add(id)) yield return (t * way.magnitude, source[id], triangle[id]);
                    }
                }
        }

        public string Name(int s, int t) => $"{town.sources[s].name} ({town.sources[s].Look(t)})";
    }

    static readonly string[] Soft = { "plait", "linen", "cloth", "mat", "net", "rope", "madder", "woad", "tannin", "window", "gutpane" };

    void Looked(Source s, List<WalkFault> found)
    {
        var r = s.recipe;
        int me = s.building;
        var rays = new Rays(this, s.lo - new Vector3(0.2f, 0.2f, 0.2f), s.hi + new Vector3(0.2f, 0.2f, 0.2f));
        int doors = 0;
        foreach (var l in r.Leaves)
        {
            doors++;
            if (l.store) continue;
            var rest = l.At(l.opens, false).Select(o => new KitLeaf.Boxed(o)).ToList();
            bool Mine(int source, int triangle)
            {
                if (source != me) return false;
                for (int k = 0; k < 3; k++)
                {
                    var p = s.Local(s.triangles[triangle * 3 + k]);
                    if (!rest.Any(b => p.x > b.lo.x - 0.03f && p.x < b.hi.x + 0.03f && p.y > b.lo.y - 0.03f && p.y < b.hi.y + 0.03f && p.z > b.lo.z - 0.03f && p.z < b.hi.z + 0.03f)) return false;
                }
                return true;
            }
            if (l.opens < OpensLeast) found.Add(new WalkFault("door", s.name, $"its door leaf opens {l.opens:0} degrees only, stopped by {l.FirstHit(l.Near(r), l.opens + KitLeaf.Step) ?? Stopped(rays, s, l, Mine)}", s.World(l.hinge + new Vector3(0f, 1f, 0f)), 3f));
            string hit = null;
            Vector3 where = default;
            for (float a = 0f; a <= l.opens + 0.1f && hit == null; a += 7.5f)
                foreach (float y in new[] { 0.35f, 0.7f, 1.1f, 1.6f })
                {
                    Vector3 p = s.World(l.Place(new Vector3(0.12f, y, -l.thick * 0.5f), a)), q = s.World(l.Place(new Vector3(l.wide - 0.04f, y, -l.thick * 0.5f), a));
                    foreach (var (far, source, triangle) in rays.Hits(p, q))
                    {
                        if (Mine(source, triangle)) continue;
                        hit = $"its door leaf, {a:0} degrees open, goes into {rays.Name(source, triangle)}";
                        where = p + (q - p).normalized * far;
                        break;
                    }
                    if (hit != null) break;
                }
            if (hit != null) found.Add(new WalkFault("door", s.name, hit, where, 3.5f));
        }
        (string outside, string inside) Across(Vector3 at, float round, Vector3 from, bool panesOut)
        {
            var out_ = Outward(r, at, from);
            Vector3 side = out_ == Vector3.up ? Vector3.right : new Vector3(-out_.z, 0f, out_.x), rise = out_ == Vector3.up ? Vector3.forward : Vector3.up;
            int outside = 0, inside = 0, under = 0;
            string first = null, within = null;
            for (int i = -1; i <= 1; i++)
                for (int j = -1; j <= 1; j++)
                {
                    var p = at + side * (0.55f * round * i) + rise * (0.55f * round * j);
                    bool Hard((float far, int source, int triangle) q) => !Soft.Any(sources[q.source].Look(q.triangle).Contains);
                    var o = rays.Hits(s.World(p + out_ * (panesOut ? 0.12f : 0.62f)), s.World(p + out_ * (panesOut ? 0.75f : 1.25f))).Where(Hard).OrderBy(q => q.far).FirstOrDefault();
                    if (o.far > 0f)
                    {
                        outside++;
                        if (j < 0) under++;
                        first ??= rays.Name(o.source, o.triangle);
                    }
                    var n = rays.Hits(s.World(p - out_ * (panesOut ? 0.6f : 0f)), s.World(p - out_ * (panesOut ? 1.05f : 0.5f))).Where(Hard).OrderBy(q => q.far).FirstOrDefault();
                    if (n.far > 0f)
                    {
                        inside++;
                        within ??= rays.Name(n.source, n.triangle);
                    }
                }
            return (outside >= 5 && under >= 2 ? first : null, inside >= 4 ? within : null);
        }
        foreach (var (at, round, from, panesOut) in TownWalkMaker.Windows(r))
        {
            var seen = from.Select(f => Across(at, round, f, panesOut)).ToList();
            if (seen.All(o => o.outside != null)) found.Add(new WalkFault("window", s.name, $"{seen[0].outside} stands across its window outside", s.World(at), 2f));
            if (seen.All(o => o.inside != null)) found.Add(new WalkFault("window", s.name, $"{seen[0].inside} stands across its window inside", s.World(at), 2f));
        }
        var strangers = new Dictionary<int, (int n, Vector3 at)>();
        var floors = TownWalkMaker.Floors(r);
        for (int i = 0; i < floors.Count; i++)
        {
            float level = i == Entered(floors, r) && r.doors.Count > 0 ? r.doors[0].at.y : floors[i].lo.y;
            var been = On(s, floors[i], level).Where(q => q.reached && q.clear < 90f && q.source == me).Select(q => q.at).ToList();
            if (been.Count == 0) continue;
            var cells = new HashSet<(int, int)>(been.Select(q => (Mathf.FloorToInt(q.x / 0.24f), Mathf.FloorToInt(q.z / 0.24f))));
            float y = s.World(new Vector3(0f, level, 0f)).y;
            foreach (var (at, source) in walk.Within(new Vector2(been.Min(q => q.x), been.Min(q => q.z)), new Vector2(been.Max(q => q.x), been.Max(q => q.z)), y + 0.25f, y + 1.7f))
            {
                if (source == me || !cells.Contains((Mathf.FloorToInt(at.x / 0.24f), Mathf.FloorToInt(at.z / 0.24f)))) continue;
                strangers.TryGetValue(source, out var o);
                strangers[source] = (o.n + 1, at);
            }
        }
        foreach (var (source, (n, at)) in strangers) if (n > 1) found.Add(new WalkFault("room", s.name, $"{sources[source].name} comes through its room", at, 4f));
        Through(s, floors, rays, found);
        lock (counted)
        {
            for (int i = 0; i < doors; i++) Count("door", i < found.Count(f => f.kind == "door"));
            int windows = TownWalkMaker.Windows(r).Count(), wrong = found.Where(f => f.kind == "window").Select(f => f.at).Distinct().Count();
            for (int i = 0; i < windows; i++) Count("window", i < wrong);
            Count("room", found.Any(f => f.kind == "room" || f.kind == "furniture"));
        }
    }

    const float ByTheWall = 0.6f, UnderTheTop = 0.4f;

    static Vector3 Outward(KitRecipe r, Vector3 at, Vector3 from)
    {
        foreach (var s in r.storeys.Where(s => s.windows.Any(w => w.at == at)))
            if (Mathf.Min(Mathf.Min(at.x - s.lo.x, s.hi.x - at.x), Mathf.Min(at.z - s.lo.z, s.hi.z - at.z)) > ByTheWall && s.hi.y - at.y < UnderTheTop) return Vector3.up;
        var out_ = at - from;
        out_.y = 0f;
        return out_.normalized;
    }

    static string Stopped(Rays rays, Source s, KitLeaf l, Func<int, int, bool> mine)
    {
        for (float a = Mathf.Max(0f, l.opens); a <= l.opens + KitLeaf.Bites + KitLeaf.Step; a += KitLeaf.Step)
            foreach (float y in KitLeaf.Heights)
                foreach (var (far, source, triangle) in rays.Hits(s.World(l.Place(new Vector3(KitLeaf.Along, y, -l.thick * 0.5f), a)), s.World(l.Place(new Vector3(l.wide, y, -l.thick * 0.5f), a))))
                    if (!mine(source, triangle)) return $"{rays.Name(source, triangle)}, {y:0.0} m up, {far:0.0} m along it";
        return "nothing";
    }

    const float InTheWall = 0.5f;

    void Through(Source s, List<(Vector3 lo, Vector3 hi)> floors, Rays rays, List<WalkFault> found)
    {
        if (floors.Count == 0) return;
        var r = s.recipe;
        var said = new Dictionary<string, (int n, Vector3 at)>();
        var panes = TownWalkMaker.Windows(r).ToList();
        void Try(string what, Vector3 p)
        {
            bool High((Vector3 lo, Vector3 hi) q) => p.y > q.lo.y + 0.12f && p.y < q.lo.y + 1.9f;
            int f = floors.FindLastIndex(q => High(q) && p.x > q.lo.x - InTheWall && p.x < q.hi.x + InTheWall && p.z > q.lo.z - InTheWall && p.z < q.hi.z + InTheWall);
            if (f < 0) f = floors.FindLastIndex(High);
            if (f < 0) return;
            var mid = new Vector3((floors[f].lo.x + floors[f].hi.x) * 0.5f, p.y, (floors[f].lo.z + floors[f].hi.z) * 0.5f);
            var out_ = p - mid;
            if (out_.magnitude < 0.5f || panes.Any(q => Vector3.Distance(q.at, p) < q.round + 0.25f)) return;
            Vector3 from = s.World(p), way = s.World(p + out_.normalized) - from;
            float side = Mathf.Min(p.x - floors[f].lo.x, floors[f].hi.x - p.x), end = Mathf.Min(p.z - floors[f].lo.z, floors[f].hi.z - p.z);
            var straight = s.World(p + (side < end ? new Vector3(Mathf.Sign(out_.x), 0f, 0f) : new Vector3(0f, 0f, Mathf.Sign(out_.z)))) - from;
            if (new[] { way, straight }.Any(w => rays.Hits(from + w * 0.02f, from + w * 1.5f).Any(h => h.source == s.building))) return;
            float wall = rays.Hits(from - way * 0.03f, from - way * 0.8f).Where(h => h.source == s.building && !s.Look(h.triangle).EndsWith(KitMesh.Indoors) && !s.Look(h.triangle).Contains("flame")).Select(h => h.far).DefaultIfEmpty(0f).Min();
            if (wall < 0.05f) return;
            said.TryGetValue(what, out var o);
            said[what] = (o.n + 1, from);
        }
        foreach (var g in r.grown.Where(g => g.within))
            for (int i = 0; i < g.vertices.Count; i += Mathf.Max(1, g.vertices.Count / 300)) Try(g.look, g.vertices[i]);
        foreach (var o in r.inside.Concat(r.within))
        {
            o.Bounds(out var a, out var b);
            if (b.y - a.y < 1.6f && Mathf.Max(b.x - a.x, b.z - a.z) < 2f) Try(o.look, o.at);
        }
        foreach (var (what, (n, at)) in said) if (n >= 3) found.Add(new WalkFault("furniture", s.name, $"{what} of its inside comes out through its wall", at, 1.5f));
    }
}
