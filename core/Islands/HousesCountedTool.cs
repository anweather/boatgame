// The island tool's `houses-counted <theme> [cities 10 | seeds 5,7,26] [off] [worst]`: a great city's buildings as the game lays them with every kind in its own shape (or, with off, as without the switch), over the first cities of its kind the worlds have: how many of each kind are laid from their recipe, and what is wrong with each: nothing but a roof on posts, a foot off the ground, a floor with the ground through it, a door shut in by the ground or hung over it, a door with no street before it, a building in a neighbour, over a street or in the sea; with the worst place of each, and the whole city's corners and materials near, plain and block.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

[PlaceTool("houses-counted")]
public static class HousesCountedTool
{
    public const int Seeds = 60;
    public const float Hangs = 0.05f, Pokes = 0.15f, DoorSunk = 0.2f, DoorOver = 0.4f, StreetWithin = 20f, InNeighbour = 0.3f, StreetBeside = 6f, StreetOver = 0.6f, OnStreet = 0.3f, Step = 0.5f, SunkBeside = 3f, SunkBy = 1f;

    public static readonly string[] Faults = { "plain", "posts only", "foot in the air", "ground through the floor", "door in the ground", "door over the ground", "no street at the door", "street over the door", "sunk beside a street", "in a neighbour", "over a street", "in the sea" };

    public sealed class Found
    {
        public int seed;
        public string name;
        public CityPlan plan;
        public CityBlocks blocks;
        public Func<Vector2, float> ground;
        public readonly List<(string kind, string fault, float by, Vector2 at)> faults = new();
        public readonly Dictionary<string, int> kinds = new();
    }

    public static IEnumerable<(int seed, PlacedIsland island, WorldSites sites)> Cities(string theme, int many, IEnumerable<int> seeds = null) =>
        (seeds ?? Enumerable.Range(1, Seeds)).AsParallel().AsOrdered().Select(seed =>
        {
            var placed = IslandLayout.All(seed, Horizon.Avoid(seed));
            var sites = WorldSites.Make(seed, placed);
            return sites.cityKeys.Where(k => sites.ThemeOf(k).id == theme).Select(k => (seed, placed.First(p => p.key == k), sites)).Take(1).ToList();
        }).AsEnumerable().SelectMany(x => x).Take(many);

    public static Found Lay(int seed, PlacedIsland island, WorldSites sites, bool whole)
    {
        var (shape, made) = IslandsKeptInTheCore.Settled(seed, island, SiteGrant.City, sites.OrderOf(island));
        return Lay(seed, shape, made.city, whole);
    }

    public static Found Lay(int seed, IslandShape shape, CityPlan plan, bool whole)
    {
        float Ground(Vector2 p) => Mathf.Max(shape.Height(p), shape.banks.Masonry(p));
        var found = new Found { seed = seed, name = plan.name, plan = plan, ground = Ground, blocks = new CityBlocks { waitingLaid = whole } };
        var stood = new List<(string kind, Vector2 mid, Vector2 front, float wide, float deep)>();
        foreach (var p in plan.plots)
        {
            if (!CityBlocks.Drawn(p)) continue;
            string kind = p.type.kit ?? p.type.name;
            found.kinds[kind] = found.kinds.GetValueOrDefault(kind) + 1;
            int kits = found.blocks.kits.Count;
            found.blocks.Add(p, Ground, 0f, plan.slip);
            if (found.blocks.kits.Count == kits)
            {
                found.faults.Add((kind, CityBlocks.HoldsWater(p) || found.blocks.blocks[^1].open ? "posts only" : "plain", 1f, p.Building));
                continue;
            }
            Judge(found, found.blocks.kits[^1], kind);
            stood.Add((kind, p.Building, p.front.normalized, p.BuildingWidth, p.BuildingDepth));
        }
        for (int i = 0; i < stood.Count; i++)
            for (int j = i + 1; j < stood.Count; j++)
            {
                float into = Into(stood[i], stood[j]);
                if (into > InNeighbour) found.faults.Add((stood[i].kind, "in a neighbour", into, stood[i].mid));
            }
        found.blocks.Market(plan, Ground);
        found.blocks.Walkways(plan, Ground, 0f);
        return found;
    }

    static float Into((string kind, Vector2 mid, Vector2 front, float wide, float deep) a, (string kind, Vector2 mid, Vector2 front, float wide, float deep) b)
    {
        float least = float.MaxValue;
        foreach (var axis in new[] { a.front, new Vector2(a.front.y, -a.front.x), b.front, new Vector2(b.front.y, -b.front.x) })
        {
            float Half((string kind, Vector2 mid, Vector2 front, float wide, float deep) k) => Mathf.Abs(Vector2.Dot(k.front, axis)) * k.deep * 0.5f + Mathf.Abs(Vector2.Dot(new Vector2(k.front.y, -k.front.x), axis)) * k.wide * 0.5f;
            least = Mathf.Min(least, Half(a) + Half(b) - Mathf.Abs(Vector2.Dot(a.mid - b.mid, axis)));
        }
        return least;
    }

    static bool Said;

    static float Along(CityStreet s, Vector2 at, Func<Vector2, float> ground)
    {
        if (!s.level) return ground(at);
        var best = (far: float.MaxValue, high: 0f);
        for (int i = 1; i < s.way.points.Count; i++)
        {
            Vector3 a = s.way.points[i - 1], b = s.way.points[i];
            Vector2 p = new(a.x, a.z), along = new Vector2(b.x, b.z) - p;
            float t = Mathf.Clamp01(Vector2.Dot(at - p, along) / Mathf.Max(1e-4f, along.sqrMagnitude)), far = (p + along * t - at).magnitude;
            if (far < best.far) best = (far, Mathf.Lerp(a.y, b.y, t));
        }
        return best.high;
    }


    static float Over(CityStreet s, CityBlocks.Laid k, Vector2 front)
    {
        float most = 0f, reach = s.way.halfWidth + SunkBeside, halfWide = k.recipe.frontage * 0.5f, halfDeep = k.recipe.depth * 0.5f;
        Vector2 side = new(front.y, -front.x), mid = k.plot.Building;
        for (int i = 1; s.level && i < s.way.points.Count; i++)
        {
            Vector3 a = s.way.points[i - 1], b = s.way.points[i];
            for (float t = 0f; t <= 1f; t += Step / Mathf.Max(Step, (b - a).magnitude))
            {
                var p = Vector3.Lerp(a, b, t);
                var to = new Vector2(p.x, p.z) - mid;
                float x = Mathf.Max(0f, Mathf.Abs(Vector2.Dot(to, side)) - halfWide), z = Mathf.Max(0f, Mathf.Abs(Vector2.Dot(to, front)) - halfDeep);
                if (x * x + z * z < reach * reach) most = Mathf.Max(most, p.y - k.corner.y);
            }
        }
        return most;
    }

    static Vector2 Ends(CityStreet s, Vector2 at)
    {
        var best = (far: float.MaxValue, at: Vector2.zero);
        foreach (var p in s.way.points)
            if ((new Vector2(p.x, p.z) - at).magnitude is var far && far < best.far) best = (far, new Vector2(p.x, p.z));
        return best.at;
    }

    static void Judge(Found found, CityBlocks.Laid k, string kind)
    {
        var r = k.recipe;
        var front = k.plot.front.normalized;
        Vector2 At(float x, float z) => KitOnGround.Placed(r, k.corner, front, k.mirrored, x, z);
        void Fault(string fault, float by, Vector2 at) => found.faults.Add((kind, fault, by, at));
        bool afloat = r.Rides || k.plot.type.floating || KitBuildings.City(r.city).Lashed;
        float gap = afloat ? 0f : KitOnGround.Gap(r, k.corner, front, k.mirrored, found.ground);
        if (gap > Hangs) Fault("foot in the air", gap, k.plot.Building);
        float through = 0f, wet = 0f, street = 0f;
        CityStreet most = null;
        var solids = new List<(Vector3 lo, Vector3 hi)>();
        foreach (var s in r.near)
        {
            s.Bounds(out var lo, out var hi);
            solids.Add((lo, hi));
        }
        var streets = found.plan.streets.FindAll(s => s.way.Nearest(k.plot.Building, out _) < s.way.halfWidth + StreetWithin + Mathf.Max(r.frontage, r.depth) + 5f);
        bool legs = afloat || CityBlocks.HoldsWater(k.plot);
        foreach (var (lo, hi) in solids)
        {
            if (hi.y > 2.5f || hi.x - lo.x < 1f || hi.z - lo.z < 1f || hi.y - lo.y > 0.6f || lo.y < -0.05f) continue;
            for (float x = lo.x + 0.3f; x < hi.x; x += 1f)
                for (float z = lo.z + 0.3f; z < hi.z; z += 1f) through = Mathf.Max(through, found.ground(At(x, z)) - (k.corner.y + hi.y));
        }
        if (through > Pokes) Fault("ground through the floor", through, k.plot.Building);
        for (float x = Step * 0.5f; x < r.frontage; x += Step)
            for (float z = Step * 0.5f; z < r.depth; z += Step)
            {
                bool built = solids.Exists(b => x > b.lo.x && x < b.hi.x && z > b.lo.z && z < b.hi.z);
                if (!built) continue;
                var at = At(x, z);
                wet = Mathf.Max(wet, -found.ground(at));
                foreach (var s in streets)
                {
                    if (s.kind == CityStreetKind.Bridge) continue;
                    float over = s.way.halfWidth - s.way.Nearest(at, out _);
                    if (over > street) (street, most) = (over, s);
                }
            }
        if (street > OnStreet)
        {
            Fault("over a street", street, k.plot.Building);
            if (Said) Console.WriteLine($"  {found.seed} {kind}: {street:0.00} over {(most == k.plot.street ? "its own" : "another")} {most.kind} {most.rank} {most.way.halfWidth * 2f:0.0} wide, its middle {Vector2.Dot(Ends(most, k.plot.Building) - k.plot.Building, front):0.0} before it, plot {k.plot.width:0.0} x {k.plot.depth:0.0}, building {k.plot.BuildingDepth:0.0} deep");
        }
        float sunk = afloat ? 0f : streets.Where(s => s.kind != CityStreetKind.Bridge).Select(s => Over(s, k, front)).DefaultIfEmpty(0f).Max();
        if (sunk > SunkBy) Fault("sunk beside a street", sunk, k.plot.Building);
        if (wet > 0.1f && !legs) Fault("in the sea", wet, k.plot.Building);
        foreach (var d in r.doors.Take(1))
        {
            var before = At(d.at.x, d.at.z - 0.6f);
            var way = KitDoorstep.Underfoot(r, d, k.corner, front, k.mirrored, KitDoorstep.WithItsStreet(k.plot, found.ground));
            float buried = KitDoorstep.Buried(way, d.at.y), drop = KitDoorstep.Drop(way, d.at.y, out _);
            if (buried > DoorSunk) Fault("door in the ground", buried, before);
            if (drop > DoorOver && !afloat) Fault("door over the ground", drop, before);
            float nearest = float.MaxValue;
            for (float out_ = 0.5f; out_ < StreetWithin; out_ += Step)
            {
                var at = At(d.at.x, d.at.z - out_);
                foreach (var s in streets)
                    if (s.way.Nearest(at, out _) < s.way.halfWidth + 0.5f) nearest = Mathf.Min(nearest, out_);
                if (nearest < float.MaxValue) break;
            }
            if (nearest < StreetBeside && k.plot.street != null && k.plot.street.way.Nearest(At(d.at.x, d.at.z - nearest), out _) < k.plot.street.way.halfWidth + 1f)
            {
                float above = Along(k.plot.street, At(d.at.x, d.at.z - nearest), found.ground) - (k.corner.y + d.at.y);
                if (above > StreetOver) Fault("street over the door", above, before);
            }
            if (nearest > StreetWithin) Fault("no street at the door", StreetWithin, before);
        }
    }

    public const float Touches = 0.06f;

    public static List<(string look, Vector3 lo, Vector3 hi)> InTheAir(KitRecipe r)
    {
        var all = r.near.ConvertAll(s =>
        {
            s.Bounds(out var lo, out var hi);
            return (s.look, lo, hi);
        });
        var held = new bool[all.Count];
        var next = new Queue<int>();
        void Hold(int i)
        {
            if (held[i]) return;
            held[i] = true;
            next.Enqueue(i);
        }
        for (int i = 0; i < all.Count; i++)
            if (all[i].lo.y <= KitOnGround.OnTheGround) Hold(i);
        while (next.Count > 0)
        {
            var a = all[next.Dequeue()];
            for (int j = 0; j < all.Count; j++)
            {
                var b = all[j];
                if (!held[j] && a.lo.x <= b.hi.x + Touches && b.lo.x <= a.hi.x + Touches && a.lo.y <= b.hi.y + Touches && b.lo.y <= a.hi.y + Touches && a.lo.z <= b.hi.z + Touches && b.lo.z <= a.hi.z + Touches) Hold(j);
            }
        }
        return all.Where((_, i) => !held[i]).ToList();
    }

    static string Water(Found f) => string.Join(", ", f.blocks.kits.GroupBy(k => k.recipe.type).Select(g => $"{g.Key} {g.First().corner.y:0.00} (waterline {g.First().recipe.waterline:0.00})")) + "; streets " + string.Join(", ", f.plan.streets.GroupBy(s => s.kind).Select(g => $"{g.Count()} {g.Key} {g.Min(s => s.way.points.Min(p => p.y)):0.0} to {g.Max(s => s.way.points.Max(p => p.y)):0.0} level {g.Count(s => s.level)}"));

    static int Homes()
    {
        foreach (var line in Enumerable.Range(1, Seeds).AsParallel().AsOrdered().SelectMany(seed =>
        {
            var placed = IslandLayout.All(seed, Horizon.Avoid(seed));
            var sites = WorldSites.Make(seed, placed);
            return sites.cityKeys.Select(k => (theme: sites.ThemeOf(k), biome: placed.First(p => p.key == k).recipe.biome.id)).Where(c => c.theme.home == c.biome).Select(c => (c.theme.id, seed)).ToList();
        }).GroupBy(c => c.id)) Console.WriteLine($"{line.Key}: {string.Join(",", line.Select(c => c.seed).Distinct().Take(8))}");
        return 0;
    }

    static string SeenThrough(KitRecipe r)
    {
        var all = r.near.ConvertAll(s =>
        {
            s.Bounds(out var lo, out var hi);
            return (lo, hi);
        });
        r.Extent(out var from, out var to);
        float up = r.doors.Count > 0 ? r.doors[0].at.y + 1.2f : 1.2f;
        int across = 0, along = 0;
        for (int i = 3; i <= 7; i++)
        {
            float z = Mathf.Lerp(from.z, to.z, i / 10f), x = Mathf.Lerp(from.x, to.x, i / 10f);
            if (!all.Exists(b => b.lo.y < up && b.hi.y > up && b.lo.z < z && b.hi.z > z)) across++;
            if (!all.Exists(b => b.lo.y < up && b.hi.y > up && b.lo.x < x && b.hi.x > x)) along++;
        }
        return across + along == 0 ? "" : $"  {r.type}: seen through from its side at {across} of 5, from its front at {along} of 5\n";
    }

    static int Kinds(string city)
    {
        var kit = KitBuildings.City(city);
        foreach (var t in kit.types)
        {
            if (!t.open && t.role is not (BuildingRole.Street or BuildingRole.Sacred or BuildingRole.Shipyard)) Console.Write(SeenThrough(KitBuildings.Make(kit, t, 1, 0)));
            var loose = new Dictionary<string, (int count, Vector3 at)>();
            int near = 0, doors = 0, corners = 0;
            float outside = 0f;
            foreach (int v in KitBuildings.Variants(1, 6))
            {
                var r = KitBuildings.Make(kit, t, 1 + v, v);
                near = Mathf.Max(near, r.near.Count);
                doors = Mathf.Max(doors, r.doors.Count);
                var mesh = new KitMesh { leavesApart = true };
                mesh.Add(r, Vector3.zero, Quaternion.identity);
                corners = Mathf.Max(corners, mesh.skins.Sum(s => s.vertices.Count));
                r.Extent(out var lo, out var hi);
                outside = Mathf.Max(outside, Mathf.Max(Mathf.Max(-lo.x, hi.x - r.frontage), Mathf.Max(-lo.z, hi.z - r.depth)));
                foreach (var (look, a, b) in InTheAir(r)) loose[look] = (loose.GetValueOrDefault(look).count + 1, (a + b) * 0.5f);
            }
            foreach (int v in KitBuildings.Variants(1, 6).Take(3))
            {
                var r = KitBuildings.Make(kit, t, 1 + v, v);
                foreach (var d in r.doors)
                {
                    var way = KitDoorstep.Underfoot(r, d, new Vector3(0f, 0f, 0f), Vector2.up, false, _ => 0f);
                    float drop = KitDoorstep.Drop(way, d.at.y, out int where);
                    if (drop > KitDoorstep.Stride) Console.WriteLine($"  {t.name} variation {v}: on flat ground a drop of {drop:0.00} at {where * KitDoorstep.Every:0.0} m out from its door at {d.at.y:0.00} (z {d.at.z:0.0})");
                }
            }
            Console.WriteLine($"{t.name}: {near} parts, {corners} corners, {doors} doors, {outside:0.0} m past its plot{(loose.Count > 0 ? "; IN THE AIR " + string.Join(", ", loose.Select(l => $"{l.Value.count} {l.Key} at {l.Value.at.x:0.0},{l.Value.at.y:0.0},{l.Value.at.z:0.0}")) : "")}");
        }
        return 0;
    }

    public static int Run(string[] args)
    {
        if (args[1] == "kinds") return Kinds(args[2]);
        if (args[1] == "homes") return Homes();
        string theme = args[1];
        int many = args.Length > 2 && int.TryParse(args[2], out int n) ? n : 10;
        var seeds = args.Length > 2 && args[2].Contains(',') ? args[2].Split(',').Select(int.Parse).ToList() : null;
        bool whole = !args.Contains("off");
        Said = args.Contains("streets");
        var asked = Cities(theme, many, seeds).ToList();
        var all = new Found[asked.Count];
        Parallel.For(0, asked.Count, i => all[i] = Lay(asked[i].seed, asked[i].island, asked[i].sites, whole));
        Console.WriteLine($"{theme}, {all.Length} cities ({string.Join(", ", all.Select(f => $"{f.seed} {f.name}"))}), {all.Sum(f => f.kinds.Values.Sum())} buildings, whole {whole}");
        Console.WriteLine("| kind | buildings | " + string.Join(" | ", Faults) + " |");
        Console.WriteLine("|---|---|" + string.Concat(Faults.Select(_ => "---|")));
        string Row(string name, int count, IEnumerable<(string kind, string fault, float by, Vector2 at)> of) =>
            $"| {name} | {count} | " + string.Join(" | ", Faults.Select(x => of.Count(f => f.fault == x) is var c && c == 0 ? "" : $"{c} ({of.Where(f => f.fault == x).Max(f => f.by):0.0})")) + " |";
        foreach (var kind in all.SelectMany(f => f.kinds.Keys).Distinct().OrderByDescending(k => all.Sum(f => f.kinds.GetValueOrDefault(k))))
            Console.WriteLine(Row(kind, all.Sum(f => f.kinds.GetValueOrDefault(kind)), all.SelectMany(f => f.faults).Where(f => f.kind == kind)));
        Console.WriteLine(Row("all", all.Sum(f => f.kinds.Values.Sum()), all.SelectMany(f => f.faults)));
        if (args.Contains("worst"))
            foreach (var g in all.SelectMany(f => f.faults.Select(x => (f.seed, x))).GroupBy(x => (x.x.kind, x.x.fault)))
            {
                var w = g.OrderByDescending(x => x.x.by).First();
                Console.WriteLine($"{w.x.kind}: {w.x.fault} {w.x.by:0.00} at seed {w.seed} {w.x.at.x:0.0},{w.x.at.y:0.0}");
            }
        if (args.Contains("each"))
            foreach (var f in all)
                foreach (var x in f.faults.Where(x => x.fault != "no street at the door").Take(40)) Console.WriteLine($"{f.seed} {x.kind}: {x.fault} {x.by:0.00} at {x.at.x:0.0},{x.at.y:0.0}");
        if (args.Contains("off")) return 0;
        if (args.Contains("water")) Console.WriteLine(Water(all[0]));
        Weighed(all[0]);
        return 0;
    }

    static void Weighed(Found f)
    {
        foreach (var (level, mesh) in new[] { ("near", new KitMesh { leavesApart = true }), ("plain", new KitMesh { plain = true, plainBones = true, leavesWithin = true, leavesApart = true, slim = true }), ("block", new KitMesh()) })
        {
            foreach (var k in f.blocks.kits)
                if (level == "block") mesh.AddBlock(k.recipe, k.corner, k.turn, k.mirrored);
                else mesh.Add(k.recipe, k.corner, k.turn, k.mirrored);
            Console.WriteLine($"{f.name} {level}: {mesh.skins.Sum(s => s.vertices.Count)} vertices, {mesh.skins.Sum(s => s.triangles.Count / 3)} triangles, {mesh.skins.Count} materials, {f.blocks.kits.Count} kits");
        }
    }
}
