// What each draw of a great city is (brief 691): `ashorelaid.dll city-draws <seed> <theme,theme> [switches]` lays each of the world's cities with the game's own sums and packed meshes, and says from the quay and from 300 m off it every draw of its tiles, ground, furniture and squares by what it is, its level and its paint, in the picture and in the sun's four squares, how many of them no dot of the picture is left of, and what all of it holds. `--was` counts it as the sixth build draws it, each look with its own depth and shade.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public sealed partial class Where
{
    public static int CityDraws(string[] args)
    {
        const string resources = "unity/Assets/Resources";
        List<(string, string)> Kept(string of) => Directory.GetFiles(Path.Combine(resources, of), "*.json").OrderBy(f => f, StringComparer.Ordinal).Select(f => (Path.GetFileName(f), File.ReadAllText(f))).ToList();
        int seed = int.Parse(args[1]);
        PlanFacesFilled.Fill();
        BrokenCliffsStep.Folder = Folder;
        LandFirst.By = new HulkCitiesFirst(new LandFirstCities(Kept(CityRecipes.Folder), File.ReadAllText(Path.Combine(resources, CityRecipes.Folder, LandFirstCities.Chosen + ".txt")), Kept(CityRecipes.TownFolder), CommandLine.Has(DirtStays.Flag)), Kept(HulkRecipe.Folder));
        MadeIslands.Use(false);
        var made = (MadeIslands)IslandPlan.Source;
        foreach (string theme in args[2].Split(','))
        {
            if (made.CityOf(seed, theme) is not { } placed)
            {
                Console.WriteLine($"no {theme} city in world {seed}: {string.Join(" ", CityThemes.All.Select(t => t.id).Where(t => made.CityOf(seed, t) != null))}");
                continue;
            }
            Drawn(made, seed, theme, placed);
        }
        return 0;
    }

    static void Drawn(MadeIslands made, int seed, string theme, PlacedIsland placed)
    {
        var near = new List<IslandPlan>();
        IslandPlan.Near(seed, placed.centre, 1f, near);
        var plan = near.Find(p => (p.centre - placed.centre).sqrMagnitude < 1f);
        var island = new RaisedIsland(plan, seed);
        LowWork.Run(() => RaisingStep.MakeAll(island, () => 0.0)).Wait();
        var city = made.SitesOf(seed, placed.key).city;
        var shape = (plan.made as MadeGround)?.shape;
        float Ground(Vector2 local) => shape != null ? Mathf.Max(plan.Height(local + placed.centre), shape.banks.Masonry(local)) : plan.Height(local + placed.centre);
        float line = (city.reach > float.NegativeInfinity ? city.reach : 0f) + CityShore.Margin - 0.3f;
        var sums = new CitySums(city, Ground, line, 0f, new HashSet<CityPaving.Surface>()) { shape = shape, afarFolder = Path.Combine(Path.GetTempPath(), "city-draws") };
        sums.Sum();
        if (sums.houses.shapedLater != null) LowWork.Run(sums.houses.shapedLater).Wait();
        var later = sums.pieces.FromAfar();
        LowWork.For(0, sums.pieces.all.Count, k => sums.pieces.all[k].Make());
        LowWork.For(0, later.Count, k => later[k].piece.Make());
        var things = CityThings(sums);
        Console.WriteLine($"\n# {theme}: {city.name}, its island's middle at {placed.centre.x:0.0} {placed.centre.y:0.0}, {sums.pieces.tiles.Count} tiles; {things.Sum(t => t.bytes) / 1e6:0.0} MB of meshes, {things.Count} draws in all of it at every level");
        var (qf, qt) = CityPaving.QuayLine(city);
        Vector2 quay = (qf + qt) * 0.5f, sea = city.seaward.normalized, off = quay + sea * 300f, on = quay + sea * 6f;
        float top = Mathf.Max(Ground(quay), 0.6f);
        foreach (var (name, eye, at) in new[]
        {
            ("the quay", new Vector3(on.x, top + 1.7f, on.y), new Vector3(quay.x - sea.x * 100f, top + 12f, quay.y - sea.y * 100f)),
            ("300 m off", new Vector3(off.x, 6f, off.y), new Vector3(quay.x, 12f, quay.y)),
        })
        {
            var sun = Sky.SunDirection(12f, Warmth.Latitude(placed.centre.y));
            var view = new Counted(eye, at, 60f, sun);
            var shown = things.Where(t => t.Shown(eye)).ToList();
            var handed = shown.Select(t => t.handed).ToList();
            for (int k = 0; k < handed.Count; k++) handed[k].batch.part = "#" + k;
            var land = Land(island, plan, seed);
            var tally = view.Of(handed.Select(h => h.batch).Append(land).ToList());
            Console.WriteLine($"\n## {theme}, {name}: eye {eye} at {at}");
            var seen = handed.Select((h, k) => (h, t: tally.GetValueOrDefault("#" + k))).Where(x => x.t != null).ToList();
            Hidden(seen, h => (h.what.Split(',')[0], h.level, h.square), "tiles");
            Told("by level", seen, h => h.what + " " + h.level);
            Told("by paint", seen, h => h.what + " " + h.level + " " + h.material, 24);
            Told("by tile", seen, h => h.what + " " + h.level + " " + h.square, 8);
        }
    }

    static Batch Land(RaisedIsland island, IslandPlan plan, int seed)
    {
        int n = island.n;
        var at = new Vector3[n * n];
        var tris = new List<int>();
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                at[j * n + i] = new Vector3(i * island.step - plan.half, island.heights[j * n + i], j * island.step - plan.half);
                if (i + 1 < n && j + 1 < n && Mathf.Max(island.heights[j * n + i], island.heights[(j + 1) * n + i + 1]) > -1f) tris.AddRange(new[] { j * n + i, (j + 1) * n + i, j * n + i + 1, j * n + i + 1, (j + 1) * n + i, (j + 1) * n + i + 1 });
            }
        return Batch.Of("the land", at, tris, false, true);
    }

    sealed class CityThing
    {
        public Handed handed;
        public Vector3 middle;
        public float from, to;
        public long bytes;
        public GatheredSets.Set apart, together;

        public bool Shown(Vector3 eye) => (apart == null || !GatheredSets.Gathers(apart, eye)) && (together == null || GatheredSets.Gathers(together, eye)) && (middle - eye).magnitude is var away && away >= from && away < to;
    }

    static string PaintOf(KitPaintAsk p) => p.by switch
    {
        PaintedBy.Palette or PaintedBy.Given => p.by.ToString(),
        PaintedBy.Together => "together " + p.key.paint,
        PaintedBy.Grain => $"{p.look} ({p.grain.name})",
        _ => p.by + " " + p.look,
    };

    static List<CityThing> CityThings(CitySums sums)
    {
        var all = new List<CityThing>();
        void Put(string what, string level, string square, List<PackedMesh> packed, Vector3 middle, float from, float to, bool casts)
        {
            if (packed == null) return;
            foreach (var m in packed)
            {
                var at = m.placed != null ? Array.ConvertAll(m.placed, c => c.at) : Array.ConvertAll(m.plain, c => c.at);
                int[] tris = m.many ?? Array.ConvertAll(m.few, t => (int)t);
                var runs = CommandLine.Has("--was") ? new List<ShadeRuns.Run>() : ShadeRuns.Of(m.parts.Select(p => (p.from, p.count, (p.paint.look != null ? ShadeRuns.Order(p.paint.look) : ShadeRuns.OrderOfPaint(p.paint.key.paint)) switch { 0 => 2, 1 => 0, _ => ShadeRuns.Own })).ToList());
                void One(string what, string paint, int first, int count, bool shades, bool once, long bytes)
                {
                    var b = Batch.Of("", at, tris.AsSpan(first, count).ToArray(), shades);
                    (b.lo, b.hi, b.passes) = (m.least, m.most, once ? 1 : 2);
                    all.Add(new CityThing { handed = new(what, level, square, paint, b), middle = middle, from = from, to = to, bytes = bytes });
                }
                for (int k = 0; k < m.parts.Length; k++)
                {
                    bool joined = runs.Exists(r => r.Holds(k));
                    One(what, PaintOf(m.parts[k].paint), m.parts[k].from, m.parts[k].count, casts && !joined, joined, m.Bytes * m.parts[k].count / Math.Max(1, tris.Length));
                }
                foreach (var run in runs) One(what + ", shade and depth of all looks", "sides " + run.sides, run.from, run.count, casts, true, 0L);
            }
        }
        static Vector3 Middle(params List<PackedMesh>[] of)
        {
            Vector3 lo = Vector3.one * float.MaxValue, hi = -lo;
            foreach (var m in of.Where(l => l != null).SelectMany(l => l)) (lo, hi) = (Vector3.Min(lo, m.least), Vector3.Max(hi, m.most));
            return (lo + hi) * 0.5f;
        }
        int n = 0;
        var sets = new GatheredSets();
        void Gathered(GatheredSets.Set set, List<PackedMesh> packed, Vector3 middle, int first)
        {
            if (packed == null || packed.Count == 0 || CommandLine.Has("--was")) return;
            set.middles.Add(middle);
            set.packed.AddRange(packed);
            for (int k = first; k < all.Count; k++) all[k].apart = set;
        }
        foreach (var l in sums.pieces.tiles)
        {
            var middle = Middle(l.block?.packed, l.plain.packed, l.whole.packed);
            float whole = l.tile.works ? EarthworksLaid.WholeTo : StandIns.CityWhole, plain = l.tile.works ? EarthworksLaid.PaintedTo : StandIns.CityPlain;
            string what = l.tile.works ? "walls" : "houses", square = (n++).ToString();
            Put(what, "whole", square, l.whole.packed, middle, 0f, whole, true);
            Put(what, "plain", square, l.plain.packed, middle, whole, plain, true);
            int first = all.Count;
            Put(what, "block", square, l.block?.packed, middle, plain, StandIns.CityBlockTo, true);
            if (l.tile.works) Gathered(sets.OfWalls(l.tile.at), l.block?.packed, middle, first);
        }
        foreach (var p in sums.pieces.ground) Put("ground", "", "", p.packed, p.at, 0f, float.MaxValue, false);
        foreach (var (p, size) in sums.pieces.furniture)
        {
            int first = all.Count;
            if (p.packed != null) Put("furniture", SmallLevels.Fades(size) ? $"to {SmallLevels.ClassLine(size)} m" : "large", (n++).ToString(), p.packed, Middle(p.packed), 0f, SmallLevels.Fades(size) ? SmallLevels.ClassLine(size) : StandIns.CityPlain, true);
            float to = SmallLevels.Fades(size) ? SmallLevels.ClassLine(size) : StandIns.CityPlain;
            if (p.packed != null && to >= StandIns.CityPlain) Gathered(sets.OfFurniture(p.at, size, to), p.packed, Middle(p.packed), first);
        }
        foreach (var (key, set) in sets.all)
        {
            if (!GatheredSets.Pays(set))
            {
                set.middles.Clear();
                continue;
            }
            int first = all.Count;
            Put(key.walls ? "walls" : "furniture", "gathered", $"{key.x}:{key.z}", GatheredSets.Joined(set.packed), Vector3.zero, 0f, float.MaxValue, true);
            for (int k = first; k < all.Count; k++) all[k].together = set;
        }
        if (sums.squares == null) return all;
        List<PackedMesh> Packed(KitMesh m) => KitPacked.Meshes("", KitPacked.Paletted(m, true));
        foreach (var q in sums.squares.squares)
        {
            string name = q.laid.site.name;
            Put("square's houses", "whole", name, Packed(q.houses), q.Middle, 0f, q.Whole, true);
            Put("square's houses", "plain", name, Packed(q.housesPlain), q.Middle, q.Whole, StandIns.CityPlain, true);
            Put("square's houses", "block", name, Packed(q.housesBlock), q.Middle, StandIns.CityPlain, StandIns.CityBlockTo, true);
            Put("square's things", "whole", name, Packed(q.things), q.Middle, 0f, q.Whole, true);
            Put("square's things", "plain", name, Packed(q.thingsPlain), q.Middle, q.Whole, SquaresLaid.ThingsTo, true);
        }
        return all;
    }
}
