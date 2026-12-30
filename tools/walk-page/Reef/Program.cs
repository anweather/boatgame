using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using UnityEngine;

// The reef off home's beach told in plain files for the walk page's maker: `reeftold <folder>`: the grown home island's ground, colours, rocks and beach plants as Hill/ tells them, round the beach the sea bench draws from (BeachLand's frame, so that the two can be laid beside each other); what grows on the reef by ReefGrowing, a patch at a time at three finenesses; the waves of a fair breeze and of the first trip's, by SeaWaves; the island's shoals by Shoal and each fish's shape by FishShape.
public static class Program
{
    const float Step = 1f, Fine = 0.5f, Wide = 2f, Size = 1740f, ReefPatch = 28f, ReefThick = 0.85f, Cut = 7f;
    static readonly Vector2 HomeCorner = new(-1180f, -550f);

    static float R(float v) => float.IsFinite(v) ? Mathf.Round(v * 1000f) / 1000f : 0f;

    static float S(float from, float to, float x)
    {
        float t = Mathf.Clamp01((x - from) / (to - from));
        return t * t * (3f - 2f * t);
    }

    static (Vector2 shore, Vector2 inland) Beach(IslandPlan plan, RaisedIsland island, Func<Vector2, float> high)
    {
        var rocks = island.Of<RocksStep.Made>().rocks;
        var best = (score: float.MaxValue, shore: Vector2.zero, inland: Vector2.up);
        float middle = Mathf.Atan2(plan.villageWay.x, plan.villageWay.y);
        for (int k = -60; k <= 60; k++)
        {
            float a = middle + k * 0.015f;
            var way = new Vector2(Mathf.Sin(a), Mathf.Cos(a));
            float r = plan.half - 1f;
            while (r > 5f && high(way * r) < 0f) r -= 0.5f;
            var p = way * r;
            var up = new Vector2(high(p + Vector2.right * 3f) - high(p - Vector2.right * 3f), high(p + Vector2.up * 3f) - high(p - Vector2.up * 3f)).normalized;
            float score = 0f;
            for (int i = -8; i <= 8; i++)
            {
                var q = p + new Vector2(up.y, -up.x) * (i * 4f);
                score += Mathf.Abs(high(q + up * 12f) - 1.3f) + 0.5f * Mathf.Abs(high(q - up * 12f) + 1.2f) + 0.3f * Mathf.Abs(high(q - up * 25f) + 2.4f) + Mathf.Abs(high(q));
            }
            if (rocks?.rocks != null)
                foreach (var rock in rocks.rocks)
                    if ((new Vector2(rock.at.x, rock.at.z) - p).magnitude < 25f) score += 0.6f;
            if ((plan.centre + p - plan.dockFrom).magnitude < 45f) score += 200f;
            if (score < best.score) best = (score, p, up);
        }
        return (best.shore, best.inland);
    }

    static object Reef(string folder, IslandPlan plan, Vector2 shore, Vector2 inland, Vector2 along, Func<Vector2, float> high)
    {
        var shape = new ReefShape(0);
        int reach = Mathf.CeilToInt(plan.half / ReefPatch);
        for (int z = -reach; z <= reach; z++)
            for (int x = -reach; x <= reach; x++)
            {
                var local = new Vector2(x, z) * ReefPatch;
                var off = local + Vector2.one * (ReefPatch * 0.5f) - shore;
                float side = Vector2.Dot(off, along), outward = -Vector2.Dot(off, inland);
                if (Mathf.Abs(side) > 95f || outward < -10f || outward > 190f) continue;
                var growing = new ReefGrowing(plan, plan.centre + local, ReefPatch, ReefThick, x, z);
                var rows = growing.Rows(shape, (Vector2 at, float guess, out float height) => { height = high(at - plan.centre); return true; });
                while (rows.MoveNext()) { }
            }
        var pieces = shape.told.GroupBy(g => (x: Mathf.FloorToInt((g.at.x - HomeCorner.x) / Cut), z: Mathf.FloorToInt((g.at.z - HomeCorner.y) / Cut))).OrderBy(g => g.Key).ToArray();
        var bytes = Enumerable.Range(0, ReefTold.Bytes).Select(_ => new MemoryStream()).ToArray();
        var said = new List<object>();
        foreach (var g in pieces)
        {
            var from = new Vector3(g.Key.x * Cut, 0f, g.Key.z * Cut);
            foreach (var t in g) t.Write(bytes, new Vector3(t.at.x - HomeCorner.x, t.at.y, t.at.z - HomeCorner.y) - from);
            said.Add(new { x = from.x, z = from.z, n = g.Count(), lo = R(g.Min(t => t.at.y) - 0.4f), hi = R(g.Max(t => t.at.y + t.size * 1.4f)) });
        }
        using (var w = File.Create(Path.Combine(folder, "reef.bin")))
            foreach (var b in bytes) b.WriteTo(w);
        Console.WriteLine($"reef: {pieces.Length} pieces, {shape.told.Count} things, {shape.verts.Count} corners in the last patch");
        return new { cut = Cut, things = shape.told.Count, pieces = said };
    }

    static object Waves(SeaWeather weather, double time)
    {
        var w = new SeaWaves();
        w.Build(QuickRun.Seed, weather);
        w.Advance(time);
        return new { wind = new[] { R(weather.windToward.x), R(weather.windToward.y) }, speed = R(weather.WindSpeed), height = R(w.SignificantHeight), waves = Enumerable.Range(0, w.drawn).Select(i => w.waves[i]).Select(v => new[] { v.dir.x, v.dir.y, v.k, v.a, v.q, v.omega, v.phase0 }).ToArray() };
    }

    static object Fish(Shoal s) => new { kind = s.kind.name, s.seed, home = new[] { R(s.home.x - HomeCorner.x), R(s.home.y), R(s.home.z - HomeCorner.y) }, range = R(s.range), bed = R(s.bed), every = R(s.every), strikeFor = R(s.strikeFor) };

    static object Shape(FishKind kind)
    {
        var m = FishShape.Build(kind);
        return new { kind.name, kind.length, kind.count, back = new[] { kind.back.r, kind.back.g, kind.back.b }, belly = new[] { kind.belly.r, kind.belly.g, kind.belly.b }, kind.cruise, at = m.vertices.SelectMany(v => new[] { R(v.x), R(v.y), R(v.z) }).ToArray() };
    }

    public static int Main(string[] args)
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        string folder = args[0];
        Directory.CreateDirectory(folder);
        PlanFacesFilled.Fill();
        UnderwaterClear.Shown = 1f;
        HomePlanted.RoostsOf = Colony.RoostsOf;
        IslandWorld.Current.PlantHome(true);
        HomeVillageLaid.Made = true;
        HomeVillageLaid.Fill();
        var plan = IslandPlan.Home(1);
        var island = new RaisedIsland(plan, 1);
        foreach (var step in RaisingStep.ByMake) step.Make(island);
        MadeWhole.Fill(island);
        var middle = plan.centre - HomeCorner;
        var corner = new Vector3(middle.x, 0f, middle.y);
        float High(Vector2 p) => BeachPlants.GroundAt(island.heights, island.n, island.step, plan.half, p);
        var (shore, inland) = Beach(plan, island, High);
        var along = new Vector2(inland.y, -inland.x);
        int side = Mathf.RoundToInt(Size / Step) + 1;
        using (var w = new BinaryWriter(File.Create(Path.Combine(folder, "ground.bin"))))
            for (int j = 0; j < side; j++)
                for (int i = 0; i < side; i++) w.Write(Mathf.Max(High(new Vector2(i * Step, j * Step) - middle), -60f));
        var palette = GroundPalette.HomePlanted;
        Color sand = palette.sand.linear, grass = palette.grass.linear, lush = palette.lush.linear, dry = palette.dry.linear, rock = palette.rock.linear, reefRock = new Color(0.42f, 0.33f, 0.24f).linear;
        float N(Vector2 p, float wide, int salt) => PlantFields.At(1, salt, p, wide);
        (Color colour, float grass) At(Vector2 p, bool far)
        {
            float h = High(p), slope = new Vector2(High(p + Vector2.right * 1.5f) - High(p - Vector2.right * 1.5f), High(p + Vector2.up * 1.5f) - High(p - Vector2.up * 1.5f)).magnitude / 3f, upright = 1f / Mathf.Sqrt(1f + slope * slope);
            float rough = far ? 0.5f : 0.6f * N(p, 1.1f, 31) + 0.4f * N(p, 3.7f, 32), patchy = N(p, 16f, 33), mid = N(p, 12f, 34);
            if (h < 0.2f)
            {
                plan.Shape(plan.centre + p, out float coral, out float stone, out _);
                var bed = Color.Lerp(sand * (0.86f + 0.24f * rough), reefRock * (0.7f + 0.6f * rough), Mathf.Clamp01(Mathf.Max(coral * 1.3f, S(0.86f, 0.62f, upright))));
                return (Color.Lerp(bed, rock * (0.7f + 0.6f * rough), Mathf.Clamp01(stone)), 0f);
            }
            var l = island.layers.At(p);
            float wet = Mathf.Clamp01(l.lush * 0.9f + (l.patch - 0.5f) * 0.6f + (mid - 0.5f) * 0.4f), dried = 0.9f * S(0.3f, 0.9f, l.dry * 0.9f + (0.5f - l.patch) * 0.5f + (mid - 0.5f) * 0.7f - wet * 0.6f), bare = 1f - S(0.42f, 0.58f, upright + (rough - 0.5f) * 0.12f);
            var c = Color.Lerp(Color.Lerp(grass, lush, wet), dry, dried) * ((0.8f + 0.4f * mid) * (0.9f + 0.2f * rough));
            float green = S(1.7f, 3.6f, h + (patchy - 0.5f) * 2.2f + (rough - 0.5f) * 0.8f) * S(0.45f, 0.62f, upright);
            c = Color.Lerp(Color.Lerp(sand * (0.86f + 0.24f * rough), c, green), rock * (0.7f + 0.6f * rough), bare);
            if (h < 0.55f) c *= Mathf.Lerp(0.72f, 1f, S(0.05f, 0.55f, h));
            return (c, green * (1f - bare));
        }
        var spot = shore + middle;
        var ends = new[] { spot + inland * 40f + along * 80f, spot + inland * 40f - along * 80f, spot - inland * 175f + along * 80f, spot - inland * 175f - along * 80f };
        float x0 = Mathf.Floor(ends.Min(e => e.x)), z0 = Mathf.Floor(ends.Min(e => e.y)), x1 = Mathf.Ceil(ends.Max(e => e.x)), z1 = Mathf.Ceil(ends.Max(e => e.y));
        void Coloured(string name, float fromX, float fromZ, int wide, int deep, float step)
        {
            var cells = new (Color colour, float grass)[wide * deep];
            System.Threading.Tasks.Parallel.For(0, deep, j =>
            {
                for (int i = 0; i < wide; i++) cells[j * wide + i] = At(new Vector2(fromX + i * step, fromZ + j * step) - middle, step > 1f);
            });
            using var w = new BinaryWriter(File.Create(Path.Combine(folder, name)));
            foreach (var c in cells)
            {
                var g = c.colour.gamma;
                foreach (float v in new[] { g.r, g.g, g.b, c.grass }) w.Write((byte)Mathf.RoundToInt(Mathf.Clamp01(step > 1f ? Mathf.Round(v * 26f) / 26f : v) * 255f));
            }
        }
        int fw = Mathf.RoundToInt((x1 - x0) / Fine) + 1, fd = Mathf.RoundToInt((z1 - z0) / Fine) + 1, ww = Mathf.RoundToInt(Size / Wide) + 1;
        Coloured("fine.bin", x0, z0, fw, fd, Fine);
        Coloured("wide.bin", 0f, 0f, ww, ww, Wide);
        int faces = 0;
        using (var w = new BinaryWriter(File.Create(Path.Combine(folder, "rocks.bin"))))
            foreach (var cut in island.Of<RocksStep.Made>().cut ?? new List<RocksStep.Cut>())
                for (int k = 0; k + 2 < cut.tris.Length; k += 3)
                {
                    var at = Enumerable.Range(0, 3).Select(c => cut.verts[cut.tris[k + c]] + corner).ToArray();
                    if ((new Vector2(at[0].x, at[0].z) - spot).magnitude > 190f) continue;
                    foreach (var p in at) foreach (float v in new[] { p.x, p.y, p.z }) w.Write(v);
                    var n = cut.normals[cut.tris[k]];
                    var tint = (rock * (0.8f + 0.35f * N(new Vector2(at[0].x, at[0].z), 1.7f, 41))).gamma;
                    foreach (float v in new[] { n.x, n.y, n.z, tint.r, tint.g, tint.b }) w.Write(v);
                    faces++;
                }
        var stands = Stands.Today(island);
        foreach (var s in stands)
        {
            float tall = s.levels[0].shape.verts.Max(v => v.y);
            s.places.RemoveAll(m => (new Vector2(m.m03, m.m23) - shore).magnitude > (tall * new Vector3(m.m01, m.m11, m.m21).magnitude < 1.5f ? 60f : 170f));
        }
        stands.RemoveAll(s => s.places.Count == 0);
        Flora.Write(folder, stands, corner, Size);
        float[] P(Vector2 p) => new[] { R(p.x + middle.x), R(High(p)), R(p.y + middle.y) };
        var reef = Reef(folder, plan, shore, inland, along, High);
        var calm = QuickRun.FirstTripWind(QuickRun.TourClock, double.NaN);
        var shoals = Shoal.Of(plan);
        var profile = Enumerable.Range(-6, 40).Select(k => R(High(shore - inland * (k * 5f)))).ToArray();
        File.WriteAllText(Path.Combine(folder, "under.json"), JsonSerializer.Serialize(new { reef, sea = Waves(calm, QuickRun.TourClock), kinds = FishKind.All.Select(Shape).ToArray(), shoals = shoals.Select(Fish).ToArray(), shore = P(shore), inland = new[] { inland.x, inland.y }, sand = new[] { sand.r, sand.g, sand.b } }));
        File.WriteAllText(Path.Combine(folder, "isle.json"), JsonSerializer.Serialize(new
        {
            biome = "home", seed = 1, key = 0, side, step = Step, size = Size, fine = new { x = x0, z = z0, wide = fw, deep = fd, step = Fine }, whole = new { wide = ww, step = Wide }, weather = new[] { 0.92f, -0.4f },
            trail = new[] { Enumerable.Range(0, 8).Select(k => P(shore + inland * (12f - k * 3f))).ToArray() }, landings = Array.Empty<float[]>(), sites = Array.Empty<float[]>(), shore = Array.Empty<float[]>(),
        }));
        Console.WriteLine($"reef: the beach at {spot}, inland {inland}, village {plan.village + middle - plan.centre}; the box {fw} x {fd} from {x0},{z0}; {faces} faces of rock");
        Console.WriteLine($"reef: the bed each 5 m from 30 m inland: {string.Join(" ", profile.Select(v => v.ToString("0.0")))}");
        foreach (var s in shoals) Console.WriteLine($"shoal: {s.kind.name} {(new Vector2(s.home.x, s.home.z) - plan.centre - shore).magnitude:0} m from the beach, out {-Vector2.Dot(new Vector2(s.home.x, s.home.z) - plan.centre - shore, inland):0}, deep {s.home.y:0.0}");
        return 0;
    }
}
