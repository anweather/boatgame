using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

// A beach of the game's own islands for the sea bench (--beach home|coral|black, or mouth: the Valley Island's river where it meets the sea): the island made as the game makes it (GroundStep, PalmsStep, RocksStep and PlantsStep in the core), its ground and rocks as the mesh Land.shader takes, its palms, beach plants and wrack, a raft afloat and a pole ashore as a mesh of plain colours, a walk of footprints as the soft sand's square (SandPatchPlan) near and as Footprints' quads beyond, the sea's bed by ShoreField, and the maps and colours the ground is shaded with; and the beach's frame: a place on the still water's line, the way inland and along. Usage: seainputs beach <folder> <home|coral|black> <seed>.
public static class BeachLand
{
    const float Reach = 700f;

    static string folder, stage;
    static CayPlan cay;
    static Vector2 stood;
    static bool village;
    static readonly List<string> textures = new(), globals = new();

    static string F(float v) => float.IsFinite(v) ? v.ToString("R", CultureInfo.InvariantCulture) : "0";

    static void Global(string name, params float[] v) => globals.Add($"    \"{name}\": [{string.Join(", ", v.Select(F))}]");

    static void Shade(string name, Color c)
    {
        var l = c.linear;
        Global(name, l.r, l.g, l.b, 1f);
    }

    static void Raw(string file, float[] data)
    {
        var bytes = new byte[data.Length * 4];
        Buffer.BlockCopy(data, 0, bytes, 0, bytes.Length);
        File.WriteAllBytes(Path.Combine(folder, file), bytes);
    }

    static void Texture(string name, int w, int h, int channels, float[] data)
    {
        string file = name.TrimStart('_') + ".f32";
        Raw(file, data);
        textures.Add($"    \"{name}\": {{ \"dims\": 2, \"width\": {w}, \"height\": {h}, \"depth\": 1, \"mips\": 1, \"channels\": {channels}, \"wrap\": \"clamp\", \"filter\": \"linear\", \"file\": \"{file}\" }}");
    }

    sealed class Built
    {
        public readonly List<float> corners = new();
        public readonly List<int> tris = new();

        public int Corner(Vector3 p, Vector3 n, float a, float b)
        {
            corners.AddRange(new[] { p.x, p.y, p.z, n.x, n.y, n.z, a, b });
            return corners.Count / 8 - 1;
        }

        public void Face(int a, int b, int c) { tris.Add(a); tris.Add(b); tris.Add(c); }

        public void Write(string name)
        {
            Raw(name + "-vertices.bin", corners.ToArray());
            var bytes = new byte[tris.Count * 4];
            Buffer.BlockCopy(tris.ToArray(), 0, bytes, 0, bytes.Length);
            File.WriteAllBytes(Path.Combine(folder, name + "-triangles.bin"), bytes);
            Global("_Bench_" + name, tris.Count);
        }
    }

    static float Packed(Color c)
    {
        int B(float v) => Mathf.RoundToInt(Mathf.Sqrt(Mathf.Clamp01(v)) * 255f);
        return B(c.r) * 65536 + B(c.g) * 256 + B(c.b);
    }

    static IslandPlan Plan(string place, int seed) => place switch
    {
        "home" or "village" => IslandPlan.Home(seed),
        "coral" => IslandPlan.Wreck(seed),
        "cay" => new IslandWorld(new IslandOptions(cayMade: true)).Wreck(seed),
        "black" => IslandPlan.Forest(seed),
        "valley" or "mouth" => Valley(seed, place == "mouth"),
        _ => throw new ArgumentException($"no beach {place}: home, village, coral, black, valley, mouth or cay"),
    };

    static IslandPlan Valley(int seed, bool rivered)
    {
        var world = new IslandWorld();
        string under = AppContext.BaseDirectory;
        while (!Directory.Exists(Path.Combine(under, "unity/Assets/StreamingAssets/ValleyIsle"))) under = Path.GetDirectoryName(under);
        world.RiversToFollow = rivered;
        ValleyIsleDress.HandIn(world, Path.Combine(under, "unity/Assets/StreamingAssets/ValleyIsle"), rivered);
        return world.Valley(seed);
    }

    public static int Make(string into, string place, int seed, string stage = "woken", float side = 0f, float ahead = 0f)
    {
        folder = into;
        Directory.CreateDirectory(folder);
        PlanFacesFilled.Fill();
        village = place == "village";
        if (village)
        {
            TroddenLook.Shown = true;
            HomeVillageLaid.Fill();
        }
        IslandPlan.FocusSeed = seed;
        var plan = Plan(place, seed);
        var island = new RaisedIsland(plan, seed);
        foreach (var step in RaisingStep.ByMake)
            if (step is GroundStep or PalmsStep or RocksStep or PlantsStep) step.Make(island);
        MadeWhole.Fill(island);
        int n = island.n;
        float grid = island.step;
        float High(Vector2 local) => place == "mouth" ? plan.Height(plan.centre + local) : BeachPlants.GroundAt(island.heights, n, grid, plan.half, local);

        cay = plan.cay;
        var said = stage.Split('+');
        stage = BeachLand.stage = said[0];
        CayLand.Lamp = said.Length < 2 ? CayLand.LampAt.Nowhere : said[1] switch { "stick" => CayLand.LampAt.OnItsStick, "frame" => CayLand.LampAt.ByTheFrame, "raft" => CayLand.LampAt.OnTheRaft, _ => throw new ArgumentException($"no lamp at {said[1]}: stick, frame or raft") };
        ReefGrowing.AsInLife = Environment.GetEnvironmentVariable("BENCH_REEF_IN_LIFE") == "1";
        stood = new Vector2(side, ahead);
        var (shore, inland) = cay != null ? (Vector2.zero, cay.ahead) : Frame(place, plan, island, High);
        var along = new Vector2(inland.y, -inland.x);
        Ground(island, plan, shore);
        Grown(island, plan, shore, inland, along, seed, High);
        Prints(plan, shore, inland, along, High, place != "mouth");
        River(plan, shore);
        Reefs(plan, shore, inland, High);
        Bed(island, plan);
        Maps(island, plan);
        SandLaid.Keep(folder, RunningSandStep.StandsOn(island));
        var at = plan.centre + shore;
        if (cay != null)
        {
            const int grid2 = 340;
            var heights = new float[grid2 * grid2];
            for (int j = 0; j < grid2; j++)
                for (int i = 0; i < grid2; i++) heights[j * grid2 + i] = High(cay.Local(new Vector2((i - grid2 / 2) * 0.5f, (j - grid2 / 2) * 0.5f)));
            Raw("own-heights.bin", heights);
            var smoke = CayLand.SmokeFoot(seed);
            Global("_BenchSmoke", smoke.x, smoke.y, smoke.z, 140f);
        }
        var sb = new StringBuilder("{\n");
        sb.Append($"  \"place\": \"{place}\", \"kind\": \"{plan.kind}\", \"shore\": [{F(at.x)}, {F(at.y)}], \"inland\": [{F(inland.x)}, {F(inland.y)}], \"half\": {F(plan.half)}, \"grid\": {F(grid)}, \"points\": {n},\n");
        sb.Append($"  \"profile\": [{string.Join(", ", Enumerable.Range(-30, 71).Select(k => F(High(shore + inland * k))))}],\n");
        sb.Append("  \"textures\": {\n").Append(string.Join(",\n", textures)).Append("\n  },\n");
        sb.Append("  \"globals\": {\n").Append(string.Join(",\n", globals)).Append("\n  }\n}\n");
        File.WriteAllText(Path.Combine(folder, "beach.json"), sb.ToString());
        return 0;
    }

    static (Vector2 shore, Vector2 inland) Frame(string place, IslandPlan plan, RaisedIsland island, Func<Vector2, float> high)
    {
        if (place == "village") return (plan.village - plan.centre, -plan.villageWay.normalized);
        if (place == "mouth")
        {
            var steps = RiverGround.In(plan.made).land.courses.Find(c => c.name == "outlet").steps;
            var last = steps.First(s => s.level < MouthAt);
            return (last.at, -last.way);
        }
        if (place == "valley")
        {
            var toSea = IslandPlan.Compass(273f);
            float out_ = plan.half - 1f;
            while (high(toSea * out_) < 0f) out_ -= 0.25f;
            return (toSea * out_, -toSea);
        }
        var rocks = island.Of<RocksStep.Made>().rocks;
        var best = (score: float.MaxValue, shore: Vector2.zero, inland: Vector2.up);
        float middle = Mathf.Atan2(plan.villageWay.x, plan.villageWay.y);
        for (int k = -60; k <= 60; k++)
        {
            float a = place == "home" ? middle + k * 0.015f : k * Mathf.PI / 60f;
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
            if (place == "home" && (plan.centre + p - plan.dockFrom).magnitude < 45f) score += 200f;
            if (score < best.score) best = (score, p, up);
        }
        Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "beach: {0} at {1:0},{2:0}, how far from the wanted slope {3:0.0}", place, plan.centre.x + best.shore.x, plan.centre.y + best.shore.y, best.score));
        return (best.shore, best.inland);
    }

    const float MouthAt = 0.05f, RiverWithin = 120f;

    static void River(IslandPlan plan, Vector2 shore)
    {
        var (corners, tris) = (new List<float>(), new List<int>());
        if (RiverGround.In(plan.made)?.land is { } land)
            foreach (var piece in RiverWater.Whole(land, new RiverThings(land, Color.black).stones))
            {
                if (piece.falls || (new Vector2(piece.at[0].x, piece.at[0].z) - shore).magnitude > RiverWithin) continue;
                int first = corners.Count / 15;
                for (int k = 0; k < piece.at.Count; k++)
                {
                    var p = piece.at[k];
                    corners.AddRange(new[] { p.x, p.y, p.z });
                    foreach (var v in new[] { piece.run[k], piece.more[k], piece.way[k] }) corners.AddRange(new[] { v.x, v.y, v.z, v.w });
                }
                tris.AddRange(piece.tris.Select(t => t + first));
            }
        Raw("river-vertices.bin", corners.ToArray());
        File.WriteAllBytes(Path.Combine(folder, "river-triangles.bin"), tris.SelectMany(BitConverter.GetBytes).ToArray());
        Global("_Bench_river", tris.Count);
    }

    static void Ground(RaisedIsland island, IslandPlan plan, Vector2 shore)
    {
        var mesh = new Built();
        int n = island.n;
        var index = new int[n * n];
        Array.Fill(index, -1);
        var skin = RiverGround.In(plan.made) != null ? island.Of<GroundStep.Made>().skin : null;
        int At(int k)
        {
            if (index[k] < 0) index[k] = mesh.Corner(island.verts[k], island.normals[k], island.colors[k].r, island.colors[k].g);
            return index[k];
        }
        for (int j = 0; j + 1 < n; j++)
            for (int i = 0; i + 1 < n; i++)
            {
                int k = j * n + i;
                if (skin != null && skin.Holds(i, j)) continue;
                var v = island.verts[k];
                if ((new Vector2(v.x, v.z) - shore).magnitude > Reach || v.y < -45f) continue;
                mesh.Face(At(k), At(k + n), At(k + 1));
                mesh.Face(At(k + 1), At(k + n), At(k + n + 1));
            }
        if (skin != null)
        {
            int first = mesh.corners.Count / 8;
            for (int k = 0; k < skin.verts.Length; k++) mesh.Corner(skin.verts[k], skin.normals[k], skin.colors[k].r, skin.colors[k].g);
            foreach (int t in skin.tris) mesh.tris.Add(first + t);
        }
        foreach (var cut in island.Of<RocksStep.Made>().cut?.ConvertAll(c => c.levels[0]) ?? new List<RocksStep.Level>())
        {
            if ((new Vector2(cut.verts[0].x, cut.verts[0].z) - shore).magnitude > Reach) continue;
            int first = mesh.corners.Count / 8;
            for (int k = 0; k < cut.verts.Length; k++) mesh.Corner(cut.verts[k], cut.normals[k], cut.colors[k].r, cut.colors[k].g);
            foreach (int t in cut.tris) mesh.tris.Add(first + t);
        }
        if (cay != null) HomeFloor(mesh, plan);
        mesh.Write("ground");
        Global("_BenchCentre", plan.centre.x, 0f, plan.centre.y, 0f);
    }

    static void HomeFloor(Built mesh, IslandPlan plan)
    {
        const float step = 6f, reach = 900f;
        var home = IslandPlan.Home(IslandPlan.FocusSeed);
        int n = Mathf.RoundToInt(2f * reach / step) + 1, first = mesh.corners.Count / 8;
        var at = new Vector3[n * n];
        var looks = new Vector2[n * n];
        System.Threading.Tasks.Parallel.For(0, n * n, k =>
        {
            var local = new Vector2(k % n * step - reach, k / n * step - reach);
            float h = home.Shape(plan.centre + local, out float coral, out float rock, out _);
            at[k] = new Vector3(local.x, h, local.y);
            looks[k] = new Vector2(coral, rock);
        });
        bool Within(int k) => Mathf.Abs(at[k].x + plan.centre.x - home.centre.x) < home.half && Mathf.Abs(at[k].z + plan.centre.y - home.centre.y) < home.half && at[k].y < 0f;
        for (int k = 0; k < at.Length; k++)
        {
            int i = Mathf.Clamp(k % n, 1, n - 2), j = Mathf.Clamp(k / n, 1, n - 2), m = j * n + i;
            mesh.Corner(at[k], new Vector3(at[m - 1].y - at[m + 1].y, 2f * step, at[m - n].y - at[m + n].y).normalized, looks[k].x, looks[k].y);
        }
        for (int j = 0; j + 1 < n; j++)
            for (int i = 0; i + 1 < n; i++)
            {
                int k = j * n + i;
                if (!Within(k) || !Within(k + 1) || !Within(k + n) || !Within(k + n + 1)) continue;
                mesh.Face(first + k, first + k + n, first + k + 1);
                mesh.Face(first + k + 1, first + k + n, first + k + n + 1);
            }
    }

    static void Grown(RaisedIsland island, IslandPlan plan, Vector2 shore, Vector2 inland, Vector2 along, int seed, Func<Vector2, float> high)
    {
        Built mesh = new(), raft = new(), weed = new();
        var centre = new Vector3(plan.centre.x, 0f, plan.centre.y);
        void Lay(IReadOnlyList<Vector3> verts, IReadOnlyList<Vector3> normals, Func<int, Color> colour, IEnumerable<int> tris, Vector3 at, float turn, Vector3 size, float kind, Built into = null)
        {
            into ??= mesh;
            var q = Quaternion.Euler(0f, turn, 0f);
            int first = into.corners.Count / 8;
            for (int k = 0; k < verts.Count; k++)
            {
                var v = verts[k];
                var m = normals[k];
                into.Corner(centre + at + q * new Vector3(v.x * size.x, v.y * size.y, v.z * size.z), (q * new Vector3(m.x / size.x, m.y / size.y, m.z / size.z)).normalized, Packed(colour(k)), kind);
            }
            foreach (int t in tris) into.tris.Add(first + t);
        }
        foreach (var palm in island.Of<PalmsStep.Made>().palms)
        {
            float off = (palm.Foot - shore).magnitude;
            if (off > 420f) continue;
            float tall = PalmPlan.Height(palm.shape);
            var m = PalmShape.Build(PalmPlan.Seed(seed, palm.shape), tall, off < 90f ? PalmShape.Detail.Whole : off < 200f ? PalmShape.Detail.Plain : PalmShape.Detail.Distant);
            var foot = new Vector3(palm.Foot.x, high(palm.Foot) - 0.1f, palm.Foot.y);
            Lay(m.vertices, m.normals, k => new Color(0.17f, 0.135f, 0.1f), m.triangles[0], foot, palm.turn, Vector3.one * palm.size, 2f);
            Lay(m.vertices, m.normals, k => FrondPlan.Colour(FrondPlan.AgeOf(m.uv[k].x), m.uv[k].y).linear, m.triangles[1], foot, palm.turn, Vector3.one * palm.size, 1f);
        }
        PlantStand.Prepare();
        var shapes = (ForestShapes.Shape[])typeof(PlantStand).GetField("shapes", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static).GetValue(null);
        foreach (var piece in island.Of<PlantsStep.Made>().beach ?? new List<BeachPlants.Piece>())
        {
            if ((piece.Local - shore).magnitude > 120f) continue;
            var s = shapes[(int)PlantStand.Of(piece.kind)];
            Lay(s.verts, s.normals, k => s.colors[k], s.tris, piece.at, piece.turn, piece.size, piece.kind is BeachPlants.Kind.Vine or BeachPlants.Kind.SeaGrass ? 1f : 2f, piece.kind == BeachPlants.Kind.Weed ? weed : mesh);
        }
        foreach (var piece in island.Of<PlantsStep.Made>().inland ?? new List<InlandPlants.Piece>())
        {
            var local = new Vector2(piece.at.x, piece.at.z);
            if ((local - shore).magnitude > 110f) continue;
            var s = shapes[(int)PlantStand.Of(piece.kind)];
            Lay(s.verts, s.normals, k => s.colors[k], s.tris, piece.at, piece.turn, piece.size, 1f);
        }
        void Box(Vector3 middle, Vector3 half, Quaternion turned, Color c)
        {
            for (int a = 0; a < 3; a++)
                foreach (float way in new[] { -1f, 1f })
                {
                    Vector3 N = Vector3.zero, U = Vector3.zero, V = Vector3.zero;
                    N[a] = way;
                    U[(a + 1) % 3] = half[(a + 1) % 3];
                    V[(a + 2) % 3] = half[(a + 2) % 3];
                    int Put(float i, float j) => raft.Corner(middle + turned * (N * half[a] + U * i + V * j), turned * N, Packed(c), 2f);
                    int p = Put(-1f, -1f), q = Put(1f, -1f), r = Put(1f, 1f), s = Put(-1f, 1f);
                    raft.Face(p, q, r);
                    raft.Face(p, r, s);
                }
        }
        if (cay != null)
        {
            var (count, words) = CayLand.Stand(plan, high, seed, stage, stood, (v, m, colour, tris, at, kind) => Lay(v, m, colour, tris, at, 0f, Vector3.one, kind));
            var lamp = centre + CayLand.LampStands;
            Global("_BenchCayLamp", lamp.x, lamp.y, lamp.z, CayLand.Lamp is CayLand.LampAt.ByTheFrame or CayLand.LampAt.OnTheRaft ? 1f : 0f);
            Console.WriteLine($"cay: {count} triangles in its recipes: {words}; {island.Of<PalmsStep.Made>().palms.Count} palms, top {island.heights.Max():0.00} m");
        }
        var raftAt = shore - inland * 19f + along * 9f;
        var afloat = centre + new Vector3(raftAt.x, 0.04f, raftAt.y);
        Global("_BenchAfloat", afloat.x, afloat.z);
        var heading = Quaternion.Euler(0f, Mathf.Atan2(inland.x, inland.y) * Mathf.Rad2Deg + 35f, 0f);
        Color log = new(0.2f, 0.145f, 0.095f), spar = new(0.26f, 0.2f, 0.13f), cloth = new(0.62f, 0.55f, 0.42f);
        if (cay == null) for (int i = 0; i < 8; i++) Box(afloat + heading * new Vector3(-1.05f + 0.3f * i, 0.02f, 0.06f * (i * 5 % 3 - 1)), new Vector3(0.135f, 0.13f, 2f), heading, log * (0.85f + 0.05f * (i * 3 % 5)));
        if (cay == null) foreach (float z in new[] { -1.5f, 0f, 1.4f }) Box(afloat + heading * new Vector3(0f, 0.2f, z), new Vector3(1.2f, 0.06f, 0.07f), heading, spar);
        if (cay == null) Box(afloat + heading * new Vector3(0f, 1.7f, 1.4f), new Vector3(0.06f, 1.6f, 0.06f), heading, spar);
        if (cay == null) Box(afloat + heading * new Vector3(0f, 3f, 1.35f), new Vector3(1.4f, 0.05f, 0.05f), heading, spar);
        Box(afloat + heading * new Vector3(0f, 2f, 1.38f), new Vector3(1.3f, 0.95f, 0.015f), heading, cloth);
        raft.Write("raft");
        weed.Write("weed");
        mesh.Write("grown");
    }

    const float ReefPatch = 28f, ReefWithin = 36f, ReefThick = 0.85f;

    static void Reefs(IslandPlan plan, Vector2 shore, Vector2 inland, Func<Vector2, float> high)
    {
        var mesh = new Built();
        var shape = new ReefShape(0);
        Vector2[] stood = { shore - inland * 14f, shore - inland * 84f };
        int reach = Mathf.CeilToInt(plan.half / ReefPatch);
        for (int z = -reach; z <= reach; z++)
            for (int x = -reach; x <= reach; x++)
            {
                var local = new Vector2(x, z) * ReefPatch;
                if (Array.TrueForAll(stood, s => (local + Vector2.one * (ReefPatch * 0.5f) - s).magnitude > ReefWithin)) continue;
                var growing = new ReefGrowing(plan, plan.centre + local, ReefPatch, ReefThick, x, z);
                var rows = growing.Rows(shape, (Vector2 at, float guess, out float height) => { height = high(at - plan.centre); return true; });
                while (rows.MoveNext()) { }
                var normals = new Vector3[shape.verts.Count];
                for (int t = 0; t < shape.tris.Count; t += 3)
                {
                    int a = shape.tris[t], b = shape.tris[t + 1], c = shape.tris[t + 2];
                    var n = Vector3.Cross(shape.verts[b] - shape.verts[a], shape.verts[c] - shape.verts[a]);
                    normals[a] += n;
                    normals[b] += n;
                    normals[c] += n;
                }
                int first = mesh.corners.Count / 8;
                for (int k = 0; k < normals.Length; k++) mesh.Corner(shape.verts[k], normals[k].normalized, Packed(shape.colors[k]), Mathf.Floor(shape.sway[k].x * 100f) + Mathf.Clamp(shape.sway[k].y / 7f, 0f, 0.99f));
                foreach (int t in shape.tris) mesh.tris.Add(first + t);
            }
        mesh.Write("reef");
    }

    static void Prints(IslandPlan plan, Vector2 shore, Vector2 inland, Vector2 along, Func<Vector2, float> high, bool walked)
    {
        var steps = new List<(Vector2 at, Vector2 way, bool left)>();
        void Walk(Vector2 from, Vector2 to, float bend)
        {
            var way = (to - from).normalized;
            var side = new Vector2(way.y, -way.x);
            float length = (to - from).magnitude;
            int count = Mathf.FloorToInt(length / 0.7f);
            for (int k = 0; k < count; k++)
            {
                float t = k * 0.7f / length;
                var at = from + way * (k * 0.7f) + side * (bend * Mathf.Sin(t * Mathf.PI) + (k % 2 == 0 ? 0.1f : -0.1f));
                var facing = (way + side * (bend * Mathf.PI / length * Mathf.Cos(t * Mathf.PI))).normalized;
                if (high(at) > 0.33f) steps.Add((plan.centre + at, facing, k % 2 != 0));
            }
        }
        if (cay == null && walked)
        {
            Walk(shore + along * 1.6f, shore + inland * 22f + along * 4f, 0.8f);
            Walk(shore + inland * 6.5f - along * 40f, shore + inland * 6.5f + along * 38f, 1.2f);
        }
        else if (cay != null && stage != "woken")
        {
            Vector2 At(float s, float a) => cay.Local(new Vector2(s, a));
            Walk(At(0f, 22f), At(7.4f, 25.8f), 0.4f);
            Walk(At(7f, 25f), At(0.6f, 28f), 0.3f);
            Walk(At(1f, 23f), At(23f, 20.4f), 1.2f);
            Walk(At(24f, 19.6f), At(34f, 11.6f), -0.6f);
            Walk(At(-0.4f, 21f), At(4.6f, -11.6f), 1.6f);
        }
        var middle = cay != null ? plan.centre + cay.Local(stood) : plan.centre + shore + inland * 5f + along * 2f;
        var corner = SandPatchPlan.Corner(middle);
        int n = SandPatchPlan.Texels;
        var patch = new float[n * n * 2];
        System.Threading.Tasks.Parallel.For(0, n, j =>
        {
            for (int i = 0; i < n; i++) patch[(j * n + i) * 2 + 1] = high(corner + new Vector2(i + 0.5f, j + 0.5f) * SandPatchPlan.Texel - plan.centre);
        });
        foreach (var s in steps)
        {
            var stamp = SandPatchPlan.Print(new Vector3(s.at.x, 0f, s.at.y), new Vector3(s.way.x, 0f, s.way.y), s.left);
            float raised = SandPatchPlan.PrintRimFor(stamp, corner);
            var from = SandPatchPlan.TexelsFrom(stamp, corner, out int size);
            for (int j = Mathf.Max(from.y, 0); j < Mathf.Min(from.y + size, n); j++)
                for (int i = Mathf.Max(from.x, 0); i < Mathf.Min(from.x + size, n); i++)
                {
                    float pressed = SandPatchPlan.PrintPressed(corner + new Vector2(i + 0.5f, j + 0.5f) * SandPatchPlan.Texel - stamp.at, stamp.way, stamp.left, out float rim);
                    patch[(j * n + i) * 2] += stamp.amount * (rim * raised - pressed);
                }
        }
        Texture("_SandPatchTex", n, n, 2, patch);
        Global("_SandPatchRect", corner.x, corner.y, 1f / SandPatchPlan.Side, 1f);
        const float drawn = 24f, spacing = 0.06f;
        var drawnFrom = new Vector2(Mathf.Round((middle.x - drawn * 0.5f) / spacing), Mathf.Round((middle.y - drawn * 0.5f) / spacing)) * spacing;
        Global("_SandDrawRect", drawnFrom.x, drawnFrom.y, drawn, 0f);
        Global("_SandIslandOrigin", plan.centre.x, 0f, plan.centre.y, 0f);
        var soft = new Built();
        int m = Mathf.RoundToInt(drawn / spacing);
        for (int j = 0; j <= m; j++)
            for (int i = 0; i <= m; i++) soft.Corner(new Vector3(drawnFrom.x + i * spacing, 0f, drawnFrom.y + j * spacing), Vector3.up, 0f, 0f);
        for (int j = 0; j < m; j++)
            for (int i = 0; i < m; i++)
            {
                int k = j * (m + 1) + i;
                soft.Face(k, k + m + 1, k + 1);
                soft.Face(k + 1, k + m + 1, k + m + 2);
            }
        soft.Write("soft");
        var quads = new Built();
        foreach (var s in steps)
        {
            var d = s.at - drawnFrom;
            if (d.x > 0f && d.y > 0f && d.x < drawn && d.y < drawn) continue;
            var local = s.at - plan.centre;
            var up = new Vector3(high(local - Vector2.right) - high(local + Vector2.right), 2f, high(local - Vector2.up) - high(local + Vector2.up)).normalized;
            var ahead = Vector3.Cross(Vector3.Cross(up, new Vector3(s.way.x, 0f, s.way.y)), up).normalized;
            var right = Vector3.Cross(up, ahead).normalized;
            Vector3 at = new Vector3(s.at.x, high(local) + 0.012f, s.at.y), back = at - ahead * 0.14f, front = at + ahead * 0.14f, side = right * 0.055f;
            float l = s.left ? 1f : 0f, r = 1f - l;
            int a = quads.Corner(back - side, ahead, l, 0f), b = quads.Corner(back + side, ahead, r, 0f), c = quads.Corner(front + side, ahead, r, 1f), e = quads.Corner(front - side, ahead, l, 1f);
            quads.Face(a, c, b);
            quads.Face(a, e, c);
        }
        quads.Write("prints");
    }

    static void Bed(RaisedIsland island, IslandPlan plan)
    {
        int n = island.n;
        var (cells, ways) = ShoreField.Make(island.heights, n, island.step, plan.reefAt > 0f);
        float[] bed = new float[n * n * 4], shore = new float[n * n * 4];
        for (int k = 0; k < n * n; k++)
        {
            (bed[k * 4], bed[k * 4 + 1], bed[k * 4 + 2], bed[k * 4 + 3]) = (cells[k].x, cells[k].y, cells[k].z, cells[k].w);
            (shore[k * 4], shore[k * 4 + 1], shore[k * 4 + 2]) = (ways[k].x, ways[k].y, ways[k].z);
        }
        Texture("_SeaBed", n, n, 4, bed);
        Texture("_SeaShoreWay", n, n, 4, shore);
        float side = n * island.step;
        Global("_SeaBedRect", plan.centre.x - plan.half - island.step * 0.5f, plan.centre.y - plan.half - island.step * 0.5f, 1f / side, 1f);
        Global("_SeaBedShown", 1f);
    }

    static void Maps(RaisedIsland island, IslandPlan plan)
    {
        var layers = island.layers;
        Texture("_GroundLayers", layers.width, layers.height, 4, Array.ConvertAll(layers.rgba, b => b / 255f));
        Global("_GroundLayersRect", layers.corner.x, layers.corner.y, layers.Per.x, layers.Per.y);
        var shade = island.shade;
        if (shade != null)
        {
            Texture("_PalmShade", shade.width, shade.height, 2, Array.ConvertAll(shade.rg, b => b / 255f));
            Global("_PalmShadeRect", shade.corner.x, shade.corner.y, shade.Per.x, shade.Per.y);
        }
        var look = GrownGroundLook.Of(plan);
        Global("_GrownLook", look.x, look.y, look.z, look.w);
        var p = plan.cay != null ? GroundPalette.Cay : GroundPalette.For(plan.kind);
        Shade("_Sand", p.sand);
        Shade("_BenchSandAfter", BeachSands.For(plan));
        Shade("_Grass", p.grass);
        Shade("_Lush", p.lush);
        Shade("_Dry", p.dry);
        Shade("_Earth", p.earth);
        Shade("_Rock", p.rock);
        Shade("_Worn", p.worn);
        Shade("_Litter", p.litter);
        Shade("_Reef", new Color(0.42f, 0.33f, 0.24f));
        Global("_Wet", p.wet);
        Global("_Columns", p.columns);
        Global("_LitterShare", p.litterShare);
        Global("_PathFarLook", 45f, 90f, 0.16f, 0.12f);
        if (!village) Global("_PathNearRect", 0f, 0f, 0f, 0f);
        else Village(plan);
    }

    static void Village(IslandPlan plan)
    {
        var g = plan.VillageGround;
        float[] F4(byte[] b) => Array.ConvertAll(b, v => v / 255f);
        Texture("_VillageGround", g.width, g.height, 4, F4(g.rgba));
        Global("_VillageGroundRect", g.Rect.x, g.Rect.y, g.Rect.z, g.Rect.w);
        var near = PathNear.Of(plan.WornPaths(), plan.centre);
        Texture("_PathNear", near.wide, near.deep, 4, F4(near.cells));
        Global("_PathNearRect", near.Rect.x, near.Rect.y, near.Rect.z, near.Rect.w);
        Texture("_PathKinds", PathNear.Kinds, PathEarthLook.Rows, 4, F4(PathEarthLook.Bytes()));
        var t = g.trodden;
        Texture("_TroddenMap", t.wide, t.deep, 4, F4(t.rgba));
        Global("_TroddenRect", t.Rect.x, t.Rect.y, t.Rect.z, t.Rect.w);
    }
}
