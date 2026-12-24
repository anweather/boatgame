using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using UnityEngine;

// A strange island told in plain files for the walk page's maker, from a clone that plants them (feature/202-ashore-strange until it is merged): `isletold <folder> <seed> <key> [box=x0,z0,x1,z1] [way=x,z;x,z... (a path worn before anything is planted, so that all keeps off it)] [worn=... (one worn after, past what stands there: only the low things on it go)] [gorge (its worn gorge and broken cliffs too: GorgeTold)] [pools=<seed> (an island of pools and its stone and water instead of the world's island: PoolTold)]` writes isle.json (where its landing, trail, view, hearth and shore are), ground.bin (heights a metre apart), fine.bin and wide.bin (each cell's colour, and how much grass, half a metre apart in the box one walks in and two metres apart over all of it), rocks.bin (its rocks' faces) and flora.json with flora-shapes.bin and flora-places.bin (every plant's shapes at three levels with a colour a corner, and where each stands). Every place in metres from the island's corner.
public static class Program
{
    const float Step = 1f, Fine = 0.5f, Wide = 2f;

    static float R(float v) => float.IsFinite(v) ? Mathf.Round(v * 1000f) / 1000f : 0f;

    static float[] P(Vector3 v) => new[] { R(v.x), R(v.y), R(v.z) };

    static float S(float from, float to, float x)
    {
        float t = Mathf.Clamp01((x - from) / (to - from));
        return t * t * (3f - 2f * t);
    }

    public static int Main(string[] args)
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        string folder = args[0];
        int seed = int.Parse(args[1]), key = int.Parse(args[2]);
        Directory.CreateDirectory(folder);
        IslandPlantsSwitch.On = true;
#if GORGE
        bool worn_ = args.Contains("gorge");
        if (worn_)
        {
            GorgeSwitch.On = BrokenCliffsStep.On = true;
            GorgesAnswered.Fill();
            CliffsAnswered.Fill();
            BrokenCliffsStep.Folder = Path.Combine("unity/Assets/StreamingAssets", WallSets.FolderName);
        }
#endif
        if (args.FirstOrDefault(a => a.StartsWith("pools=")) is { } pooled) return PoolTold.Isle(folder, int.Parse(pooled.Substring(6)), args, Told);
        var placed = IslandLayout.All(seed, IslandWorld.Current.HandMade(seed)).First(p => p.key == key);
        var source = MadeIslands.Use();
        source.Only = key;
        var into = new List<IslandPlan>();
        source.In(seed, placed.i, placed.j, into);
        return Told(folder, into[0], seed, key, args, worn_);
    }

    static int Told(string folder, IslandPlan plan, int seed, int key, string[] args, bool worn_)
    {
        var island = new RaisedIsland(plan, seed);
        float edge = Mathf.Floor(plan.half / Wide) * Wide - Wide;
        List<Vector2> Asked(string name) => args.FirstOrDefault(a => a.StartsWith(name + "="))?.Substring(name.Length + 1).Split(';').Select(p => p.Split(',')).Select(p => new Vector2(float.Parse(p[0]) - edge, float.Parse(p[1]) - edge)).ToList();
        if (Asked("way") is { } first)
        {
            var run = IslandPlantsHanded.Walked(first.Select(p => new Vector3(p.x, 0f, p.y)).ToList(), seed);
            plan.planted.trodden.Add(run);
            for (int k = 1; k < run.Count; k++) plan.planted.Add(run[k - 1], run[k], PlantedIsland.TroddenHalf);
        }
        foreach (var step in RaisingStep.ByMake) step.Make(island);
        var ground = (MadeGround)plan.made;
        var planted = plan.planted;
        string biome = planted.biome;
        float half = Mathf.Floor(plan.half / Wide) * Wide - Wide, size = half * 2f;
        var corner = new Vector3(half, 0f, half);
        Func<Vector2, float> over_ = null;
#if GORGE
        if (JoinedRock.GorgeIn(island.Of<BrokenCliffsStep.Made>().rock) is { } gorge_) over_ = p => gorge_.InHole(p.x - 1.1f, p.y - 1.1f) && gorge_.InHole(p.x + 1.1f, p.y - 1.1f) && gorge_.InHole(p.x - 1.1f, p.y + 1.1f) && gorge_.InHole(p.x + 1.1f, p.y + 1.1f) ? gorge_.TopAt(p.x, p.y) : float.NaN;
#endif
        float High(Vector2 p) => over_ != null && over_(p) is var top_ && !float.IsNaN(top_) ? top_ : BeachPlants.GroundAt(island.heights, island.n, island.step, plan.half, p);
        int side = Mathf.RoundToInt(size / Step) + 1;
        using (var w = new BinaryWriter(File.Create(Path.Combine(folder, "ground.bin"))))
            for (int j = 0; j < side; j++)
                for (int i = 0; i < side; i++) w.Write(High(new Vector2(i * Step - half, j * Step - half)));
        var shore = new List<float[]>();
        for (int a = 0; a < 360; a += 3)
        {
            var way = new Vector2(Mathf.Sin(a * Mathf.Deg2Rad), Mathf.Cos(a * Mathf.Deg2Rad));
            float r = half - 4f;
            while (r > 20f && High(way * r) < 0f) r -= 0.5f;
            shore.Add(new[] { R(way.x * r + half), R(way.y * r + half) });
        }
        var later = Asked("worn") is { } asks ? IslandPlantsHanded.Walked(asks.Select(p => new Vector3(p.x, 0f, p.y)).ToList(), seed) : null;
        if (later != null) planted.trodden.Add(later);
        var palette = GroundPalette.Of(ground);
        Color sand = palette.sand.linear, worn = palette.worn.linear, rock = palette.rock.linear;
        var runs = planted.trodden;
        float OffTrail(Vector2 p)
        {
            float best = 1e9f;
            foreach (var run in runs)
                for (int k = 1; k < run.Count; k++)
                {
                    var ab = run[k] - run[k - 1];
                    float t = Mathf.Clamp01(Vector2.Dot(p - run[k - 1], ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f));
                    best = Mathf.Min(best, (run[k - 1] + ab * t - p).sqrMagnitude);
                }
            return Mathf.Sqrt(best);
        }
        float N(Vector2 p, float wide, int salt) => PlantFields.At(seed, salt, p, wide);
        Func<Vector2, bool> bare_ = null;
        Func<Vector2, float> turf_ = null;
#if GORGE
        if (island.Of<BrokenCliffsStep.Made>().rock is { } broken) bare_ = p => broken.InHole(p.x, p.y);
        if (JoinedRock.GorgeIn(island.Of<BrokenCliffsStep.Made>().rock) is { } worn__) turf_ = p => GorgeTold.Turfed(worn__, p);
#endif
        (Color colour, float grass) At(Vector2 p, bool far)
        {
            float h = High(p), slope = new Vector2(High(p + Vector2.right) - High(p - Vector2.right), High(p + Vector2.up) - High(p - Vector2.up)).magnitude * 0.5f;
            var c = IslandLooks(ground, p, out bool water, out var over);
            float rough = 0.6f * N(p, 1.1f, 31) + 0.4f * N(p, 3.7f, 32);
            if (water) return (c, 0f);
            if (bare_ != null && bare_(p)) return (c, turf_ == null ? 0f : turf_(p) * (0.4f + 0.5f * N(p, 1.3f, 38)));
            float sandy = S(-0.05f, 0.05f, over.w - 8f + (N(p, 3.2f, 33) - 0.5f) * 0.24f), away = OffTrail(p) + (N(p, 1.3f, 34) - 0.5f) * 0.55f;
            float roadly = over.z > 0f ? S(-0.1f, 0.1f, over.z - 8f - new Vector2(over.x, over.y).magnitude + (N(p, 1.1f, 35) - 0.5f) * 0.25f) : 0f, trod = Mathf.Max(roadly, S(0.72f, 0.42f, away));
            float bare = S(0.7f, 1.3f, slope);
            c = Color.Lerp(c, rock, 0.6f * bare);
            c = Color.Lerp(c, sand, sandy);
            c = Color.Lerp(c, worn * Mathf.Lerp(0.82f, 1.08f, rough), trod * 0.92f);
            c *= 0.84f + 0.32f * rough;
            if (h < 0.55f) c *= Mathf.Lerp(0.72f, 1f, S(0.05f, 0.55f, h));
            if (biome == "ashgarden" && h > 1.5f)
            {
                float hot = N2(p);
                var ring = hot > 0.6f ? new Color(0.5f, 0.04f, 0.02f) : hot > 0.54f ? new Color(0.55f, 0.14f, 0.02f) : hot > 0.48f ? new Color(0.55f, 0.36f, 0.04f) : hot > 0.42f ? new Color(0.6f, 0.57f, 0.5f) : new Color(0.13f, 0.08f, 0.38f);
                c = Color.Lerp(c, ring, (far ? 0.42f : 0.15f) * (1f - trod) * (1f - sandy) * S(0.3f, 0.4f, N(p, 7f, 3)));
            }
            if (biome == "whalefall") c *= 0.74f;
            float warm = N2(p), grass = biome switch
            {
                "ashgarden" => 0.62f * S(0.56f, 0.4f, warm),
                "fungus" => 0.5f * S(0.42f, 0.6f, N(p, 7f, 36)),
                "whalefall" => 0.75f * S(0.36f, 0.6f, N(p, 13f, 37)),
                _ => 0.5f,
            };
            if (bare_ != null)
                for (int k = 0; k < 24; k++)
                {
                    float r = 1.4f * (1 + k / 8), a = k * Mathf.PI / 4f;
                    if (turf_ != null && turf_(p) >= 0f || !bare_(p + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r)) continue;
                    grass *= S(0f, 1f, (r - 1.4f) / 4.2f + 0.9f * N(p, 1.3f, 38) - 0.15f);
                    break;
                }
            grass *= (1f - sandy) * (1f - trod) * (1f - bare) * S(0.8f, 1.5f, h);
            return (c, grass);
        }
        float N2(Vector2 p) => PlantFields.At(planted.seed, PlantFields.HeatSalt, p, PlantFields.HeatWide);
        void Coloured(string name, float x0, float z0, int wide, int deep, float step)
        {
            var cells = new (Color colour, float grass)[wide * deep];
            System.Threading.Tasks.Parallel.For(0, deep, j =>
            {
                for (int i = 0; i < wide; i++) cells[j * wide + i] = At(new Vector2(x0 + i * step, z0 + j * step), step > 1f);
            });
            using var w = new BinaryWriter(File.Create(Path.Combine(folder, name)));
            foreach (var c in cells)
            {
                var g = c.colour.gamma;
                foreach (float v in new[] { g.r, g.g, g.b, c.grass }) w.Write((byte)Mathf.RoundToInt(Mathf.Clamp01(v) * 255f));
            }
        }
        var all = runs.SelectMany(r => r).ToList();
        var view = planted.view ?? Vector2.zero;
        all.Add(view);
        foreach (var r in planted.rounds) if (all.Min(q => (q - r.at).magnitude) < 12f) all.Add(r.at);
        var asked = args.FirstOrDefault(a => a.StartsWith("box="))?.Substring(4).Split(',').Select(float.Parse).ToArray();
        float Down(float v) => Mathf.Clamp(Mathf.Floor(v / Wide) * Wide, -half, half);
        float[] box = asked != null ? new[] { asked[0] - half, asked[1] - half, asked[2] - half, asked[3] - half } : new[] { Down(all.Min(p => p.x) - 44f), Down(all.Min(p => p.y) - 44f), Down(all.Max(p => p.x) + 46f), Down(all.Max(p => p.y) + 46f) };
        int fw = Mathf.RoundToInt((box[2] - box[0]) / Fine) + 1, fd = Mathf.RoundToInt((box[3] - box[1]) / Fine) + 1, ww = Mathf.RoundToInt(size / Wide) + 1;
        Coloured("fine.bin", box[0], box[1], fw, fd, Fine);
        Coloured("wide.bin", -half, -half, ww, ww, Wide);

#if GORGE
        if (worn_)
        {
            if (island.Of<BrokenCliffsStep.Made>().rock is PoolCliffs pools_) PoolTold.Write(folder, island, pools_, corner);
            else GorgeTold.Write(folder, island, corner, size, p => { var (c, grass) = At(p, false); return (c.gamma, grass); });
            if (args.Contains("rockonly")) return 0;
        }
#endif

        int faces = 0;
        using (var w = new BinaryWriter(File.Create(Path.Combine(folder, "rocks.bin"))))
            foreach (var cut in (island.Of<RocksStep.Made>().cut ?? new List<RocksStep.Cut>()).Select(c => c.levels[0]))
                for (int k = 0; k + 2 < cut.tris.Length; k += 3)
                {
                    Vector3 n = Vector3.zero;
                    for (int c = 0; c < 3; c++)
                    {
                        var p = cut.verts[cut.tris[k + c]] + corner;
                        n += cut.normals[cut.tris[k + c]];
                        w.Write(p.x);
                        w.Write(p.y);
                        w.Write(p.z);
                    }
                    var made = cut.looks != null ? cut.looks[cut.tris[k]] : new Vector4(rock.r, rock.g, rock.b, 1f);
                    float crust = Mathf.Clamp01(cut.lichens[cut.tris[k]].x) * 0.35f, tone = 0.8f + 0.35f * N(new Vector2(cut.verts[cut.tris[k]].x, cut.verts[cut.tris[k]].z), 1.7f, 41);
                    var tint = Color.Lerp(new Color(made.x, made.y, made.z) * (tone * StoneShare(biome)), new Color(0.24f, 0.25f, 0.17f), crust).gamma;
                    foreach (float v in new[] { n.x, n.y, n.z, tint.r, tint.g, tint.b }) w.Write(v);
                    faces++;
                }
        var stands = Stands.Today(island);
        if (later != null)
            foreach (var s in stands.Where(s => s.levels[0].shape.verts.Max(v => v.y) < 2.2f)) s.places.RemoveAll(m => later.Any(q => (q - new Vector2(m.m03, m.m23)).sqrMagnitude < 9f) && OffTrail(new Vector2(m.m03, m.m23)) < 0.8f);
        Mended.All(stands);
        Flora.Write(folder, stands, corner, size);
        object Of(string name) => stands.Where(s => s.name.StartsWith(name, StringComparison.Ordinal)).SelectMany(s => s.places).Select(m => new[] { R(m.m03 + half), R(m.m13), R(m.m23 + half), R(Mathf.Atan2(m.m02, m.m22)), R(new Vector3(m.m00, m.m10, m.m20).magnitude) }).ToArray();
        File.WriteAllText(Path.Combine(folder, "isle.json"), JsonSerializer.Serialize(new
        {
            biome, seed, key, side, step = Step, size, fine = new { x = R(box[0] + half), z = R(box[1] + half), wide = fw, deep = fd, step = Fine }, whole = new { wide = ww, step = Wide }, weather = new[] { R(planted.weatherFrom.x), R(planted.weatherFrom.y) },
            view = new[] { R(view.x + half), R(High(view)), R(view.y + half) }, trail = runs.Select(r => r.Select(p => new[] { R(p.x + half), R(High(p)), R(p.y + half) }).ToArray()).ToArray(),
            landings = planted.rounds.Where(r => r.reach == IslandPlantsHanded.LandingRound).Select(r => new[] { R(r.at.x + half), R(High(r.at)), R(r.at.y + half) }).ToArray(), sites = planted.rounds.Where(r => r.reach != IslandPlantsHanded.LandingRound && r.reach != IslandPlantsHanded.ViewRound).Select(r => new[] { R(r.at.x + half), R(High(r.at)), R(r.at.y + half), R(r.reach) }).ToArray(), shore,
            stands = new Dictionary<string, object> { ["Hearth"] = Of("Hearth"), ["Seat"] = Of("Seat"), ["WindWall"] = Of("WindWall"), ["WarmPools"] = Of("WarmPools"), ["SulphurVent"] = Of("SulphurVent"), ["WhaleRibs"] = Of("WhaleRibs"), ["JawGate"] = Of("JawGate"), ["Backbone"] = Of("Backbone"), ["GiantCap 3"] = Of("GiantCap 3"), ["StormLeft"] = Of("StormLeft"), ["Cairn 1"] = Of("Cairn 1") },
        }));
        foreach (var s in stands.OrderByDescending(s => s.places.Count)) Console.WriteLine($"isle: {s.name}: {s.places.Count}; triangles {string.Join(", ", s.levels.Select(l => $"{l.shape.Tris} to {l.to:0}"))}");
        Console.WriteLine($"isle: {biome}, {size:0} m across, the box {fw} x {fd}, {faces} faces of rock, the ground's own step {island.step:0.00}");
        return 0;
    }

    static float StoneShare(string biome) => biome == "ashgarden" ? 0.5f : biome == "whalefall" ? 0.72f : 1f;

    static Color IslandLooks(MadeGround ground, Vector2 p, out bool water, out Vector4 over)
    {
        lock (ground) return MadeLooks.Drawn(ground, p, out water, out over);
    }
}
