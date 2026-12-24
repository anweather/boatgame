using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using UnityEngine;

// Home's hill told in plain files for the walk page's maker, from a clone that plants it (feature/202-home-planted until it is merged): `hilltold <folder> <x0,z0,x1,z1 the box one walks in>`: the same files as Isle/ writes, the grown home island raised with -home-planted, in the same metres as the page's home village (HomeIslandGround's corner), so that one walks from the one place into the other; and the hill path, the way on to the stream, the stream and the fall.
public static class Program
{
    const float Step = 1f, Fine = 0.5f, Wide = 2f, Size = 1740f;
    static readonly Vector2 HomeCorner = new(-1180f, -550f);

    static float R(float v) => float.IsFinite(v) ? Mathf.Round(v * 1000f) / 1000f : 0f;

    static float S(float from, float to, float x)
    {
        float t = Mathf.Clamp01((x - from) / (to - from));
        return t * t * (3f - 2f * t);
    }

    public static int Main(string[] args)
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        string folder = args[0];
        Directory.CreateDirectory(folder);
        if (args.Length > 1 && args[1] == "sheets")
        {
            foreach (string name in args.Skip(2))
            {
                bool own = !int.TryParse(name, out int numbered);
                var pixels = own ? IslandSprayPaint.Sheet(Enum.Parse<LeafSheet>(name))[0] : SprayPaint.Sheet(numbered)[0];
                File.WriteAllBytes(Path.Combine(folder, name + ".rgba"), pixels.SelectMany(c => new[] { c.gamma.r, c.gamma.g, c.gamma.b, c.a }).Select(v => (byte)Mathf.RoundToInt(Mathf.Clamp01(v) * 255f)).ToArray());
            }
            return 0;
        }
        CutLeaves.On = HomeFall.On = true;
        HomePlanted.RoostsOf = Colony.RoostsOf;
        IslandWorld.Current.PlantHome(true);
        HomeVillageLaid.Made = true;
        HomeVillageLaid.Fill();
        var plan = IslandPlan.Home(1);
        var island = new RaisedIsland(plan, 1);
        foreach (var step in RaisingStep.ByMake) step.Make(island);
        var home = plan.planted.home;
        home.Ready();
        var middle = plan.centre - HomeCorner;
        var corner = new Vector3(middle.x, 0f, middle.y);
        float High(Vector2 p) => BeachPlants.GroundAt(island.heights, island.n, island.step, plan.half, p);
        int side = Mathf.RoundToInt(Size / Step) + 1;
        using (var w = new BinaryWriter(File.Create(Path.Combine(folder, "ground.bin"))))
            for (int j = 0; j < side; j++)
                for (int i = 0; i < side; i++) w.Write(High(new Vector2(i * Step, j * Step) - middle));
        var palette = GroundPalette.HomePlanted;
        Color sand = palette.sand.linear, grass = palette.grass.linear, lush = palette.lush.linear, dry = palette.dry.linear, earth = palette.earth.linear, rock = palette.rock.linear, worn = palette.worn.linear, litter = palette.litter.linear;
        var hill = home.walk.path;
        var onward = home.walk.onward;
        float Off(List<Vector2> run, Vector2 p)
        {
            float best = 1e9f;
            for (int k = 1; k < run.Count; k++)
            {
                var ab = run[k] - run[k - 1];
                float t = Mathf.Clamp01(Vector2.Dot(p - run[k - 1], ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f));
                best = Mathf.Min(best, (run[k - 1] + ab * t - p).sqrMagnitude);
            }
            return Mathf.Sqrt(best);
        }
        float N(Vector2 p, float wide, int salt) => PlantFields.At(1, salt, p, wide);
        var bed = island.Of<WaterfallStep.Made>().home.along.Select(v => new Vector2(v.x, v.z)).ToArray();
        float Dry(Vector2 p)
        {
            float best = 1e9f;
            foreach (var b in bed) best = Mathf.Min(best, (b - p).sqrMagnitude);
            return best > 100f ? 1f : S(3.5f, 5.2f, Mathf.Sqrt(best) + 0.9f * N(p, 1.4f, 39) - 0.45f);
        }
        (Color colour, float grass) At(Vector2 p, bool far)
        {
            float h = High(p), slope = new Vector2(High(p + Vector2.right * 1.5f) - High(p - Vector2.right * 1.5f), High(p + Vector2.up * 1.5f) - High(p - Vector2.up * 1.5f)).magnitude / 3f, upright = Mathf.Min(1f, 1f / Mathf.Sqrt(1f + slope * slope) + 0.17f * S(6f, 40f, h));
            if (far && h < -1.5f) return (sand * 0.8f, 0f);
            float rough = far ? 0.5f : 0.6f * N(p, 1.1f, 31) + 0.4f * N(p, 3.7f, 32), patchy = N(p, 16f, 33), mid = N(p, 12f, 34), near = far ? 0.5f : N(p, 4.7f, 35);
            var l = island.layers.At(p);
            float shade = island.shade != null ? island.shade.At(p).y : 0f;
            float wet = Mathf.Clamp01(l.lush * 0.9f + shade * 2.6f + (l.patch - 0.5f) * 0.6f + (mid - 0.5f) * 0.4f + (near - 0.5f) * 0.35f), dried = 0.9f * S(0.3f, 0.9f, l.dry * 0.9f + (0.5f - l.patch) * 0.5f + (mid - 0.5f) * 0.7f + (near - 0.5f) * 0.35f - wet * 0.6f), bare = 1f - S(0.42f, 0.58f, upright + (rough - 0.5f) * 0.12f);
            var c = Color.Lerp(Color.Lerp(grass, lush, wet), dry, dried) * ((0.8f + 0.4f * mid) * (0.9f + 0.2f * rough));
            float under = palette.litterShare * S(0.08f, 0.3f, shade + (near - 0.5f) * 0.1f);
            c = Color.Lerp(c, litter * (0.8f + 0.4f * rough), under);
            c = Color.Lerp(c, earth * (0.85f + 0.3f * rough), S(0.86f, 0.7f, upright) * 0.6f);
            float green = S(1.7f, 3.6f, h + (patchy - 0.5f) * 2.2f + (rough - 0.5f) * 0.8f) * S(0.45f, 0.62f, upright);
            c = Color.Lerp(sand * (0.86f + 0.24f * rough), c, green);
            c = Color.Lerp(c, rock * (0.7f + 0.6f * rough), bare);
            float trod = Mathf.Max(S(1.05f, 0.7f, Off(hill, p) + (N(p, 1.2f, 36) - 0.5f) * 0.5f), S(0.72f, 0.42f, Off(onward, p) + (N(p, 1.3f, 37) - 0.5f) * 0.55f)), pad = S(HillPath.Pad * 0.55f, HillPath.Pad * 0.3f, (p - home.walk.top).magnitude + (near - 0.5f) * 2f);
            c = Color.Lerp(c, worn * Mathf.Lerp(0.8f, 1.08f, rough), Mathf.Max(trod, pad * 0.8f) * 0.94f);
            if (h < 0.55f) c *= Mathf.Lerp(0.72f, 1f, S(0.05f, 0.55f, h));
            return (c, (far ? 1f : Dry(p)) * green * (1f - bare) * (1f - trod) * (1f - pad) * (1f - 0.75f * under) * Mathf.Lerp(0.45f, 1f, far ? 0.5f : N(p, 7f, 38)));
        }
        void Coloured(string name, float x0, float z0, int wide, int deep, float step)
        {
            var cells = new (Color colour, float grass)[wide * deep];
            System.Threading.Tasks.Parallel.For(0, deep, j =>
            {
                for (int i = 0; i < wide; i++) cells[j * wide + i] = At(new Vector2(x0 + i * step, z0 + j * step) - middle, step > 1f);
            });
            using var w = new BinaryWriter(File.Create(Path.Combine(folder, name)));
            foreach (var c in cells)
            {
                var g = c.colour.gamma;
                foreach (float v in new[] { g.r, g.g, g.b, c.grass }) w.Write((byte)Mathf.RoundToInt(Mathf.Clamp01(step > 1f ? Mathf.Round(v * 26f) / 26f : v) * 255f));
            }
        }
        var box = args[1].Split(',').Select(float.Parse).ToArray();
        int fw = Mathf.RoundToInt((box[2] - box[0]) / Fine) + 1, fd = Mathf.RoundToInt((box[3] - box[1]) / Fine) + 1, ww = Mathf.RoundToInt(Size / Wide) + 1;
        Coloured("fine.bin", box[0], box[1], fw, fd, Fine);
        Coloured("wide.bin", 0f, 0f, ww, ww, Wide);
        var said = args.Skip(2).Where(a => a.Contains('=')).ToDictionary(a => a.Split('=')[0], a => a.Split('=')[1].Split(',').Select(float.Parse).ToArray());
        float[] reach = said.TryGetValue("reach", out var reaches) ? reaches : new[] { 55f, 110f, 900f };
        var round = said.TryGetValue("round", out var rounds) ? rounds : null;
        float AwayFrom(Vector2 p) => round == null ? Mathf.Min(Off(hill, p), Off(onward, p)) : Enumerable.Range(0, round.Length / 2).Min(k => (p + middle - new Vector2(round[2 * k], round[2 * k + 1])).magnitude);
                int faces = 0;
        using (var w = new BinaryWriter(File.Create(Path.Combine(folder, "rocks.bin"))))
            foreach (var cut in island.Of<RocksStep.Made>().cut?.ConvertAll(c => c.levels[0]) ?? new List<RocksStep.Level>())
                for (int k = 0; k + 2 < cut.tris.Length; k += 3)
                {
                    var at = Enumerable.Range(0, 3).Select(c => cut.verts[cut.tris[k + c]] + corner).ToArray();
                    if (AwayFrom(new Vector2(at[0].x, at[0].z) - middle) > 210f) continue;
                    foreach (var p in at) foreach (float v in new[] { p.x, p.y, p.z }) w.Write(v);
                    var n = cut.normals[cut.tris[k]];
                    float crust = Mathf.Clamp01(cut.lichens[cut.tris[k]].x) * 0.5f, tone = 0.8f + 0.35f * N(new Vector2(at[0].x, at[0].z), 1.7f, 41);
                    var tint = Color.Lerp(rock * tone, new Color(0.24f, 0.26f, 0.17f), crust).gamma;
                    foreach (float v in new[] { n.x, n.y, n.z, tint.r, tint.g, tint.b }) w.Write(v);
                    faces++;
                }
        var grown = island.Of<IslandPlantsStep.Made>();
        grown.laid = IslandPlantStand.Lay(IslandPlantsStep.Whole(island));
        var stands = Stands.Today(island);
        var fell = island.Of<WaterfallStep.Made>().home;
        Fell.Write(folder, fell, corner);
        foreach (var s in stands)
        {
            float tall = s.levels[0].shape.verts.Max(v => v.y);
            s.places.RemoveAll(m =>
            {
                var p = new Vector2(m.m03, m.m23);
                float off = AwayFrom(p), high = tall * new Vector3(m.m01, m.m11, m.m21).magnitude;
                return off > (high < 1f ? reach[0] : high < 3f ? reach[1] : reach[2]);
            });
        }
        stands.RemoveAll(s => s.places.Count == 0);
        if (args.Contains("village")) Fell.Village(stands, plan);
        if (args.Contains("ferns")) Fell.Green(stands, fell);
        Flora.Write(folder, stands, corner, Size);
        float[] P(Vector2 p) => new[] { R(p.x + middle.x), R(High(p)), R(p.y + middle.y) };
        var stream = plan.Grown.streams.OrderBy(s => s.at.Min(p => (p - plan.centre - onward[^1]).magnitude)).First();
        var falls = island.Of<WaterfallStep.Made>().shape;
        var sheet = falls?.sheet.at.Select(v => v + corner).ToList();
        File.WriteAllText(Path.Combine(folder, "isle.json"), JsonSerializer.Serialize(new
        {
            biome = "home", seed = 1, key = 0, side, step = Step, size = Size, fine = new { x = box[0], z = box[1], wide = fw, deep = fd, step = Fine }, whole = new { wide = ww, step = Wide }, weather = new[] { 0.92f, -0.4f },
            view = P(home.walk.top), seat = P(home.walk.seat), tall = P(home.gardens.tree.Value), oldTree = P(home.oldTree.Value), trail = new[] { hill.Select(P).ToArray(), onward.Select(P).ToArray() }, landings = Array.Empty<float[]>(), sites = Array.Empty<float[]>(), shore = Array.Empty<float[]>(),
            stream = stream.at.Select(p => P(p - plan.centre)).ToArray(), beds = home.gardens.beds.Select(b => P(b.middle)).ToArray(),
            fall = sheet == null || sheet.Count == 0 || fell != null ? null : new { lip = sheet.OrderByDescending(v => v.y).Take(4).Aggregate(Vector3.zero, (a, v) => a + v * 0.25f) is var lip ? new[] { R(lip.x), R(lip.y), R(lip.z) } : null, foot = sheet.OrderBy(v => v.y).Take(4).Aggregate(Vector3.zero, (a, v) => a + v * 0.25f) is var foot ? new[] { R(foot.x), R(foot.y), R(foot.z) } : null },
        }));
        foreach (var s in stands.OrderByDescending(s => s.places.Count)) Console.WriteLine($"hill: {s.name}: {s.places.Count}; triangles {string.Join(", ", s.levels.Select(l => $"{l.shape.Tris} to {l.to:0}"))}");
        Console.WriteLine($"hill: the box {fw} x {fd}, {faces} faces of rock");
        return 0;
    }
}
