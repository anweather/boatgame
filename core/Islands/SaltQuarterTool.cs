// The white salt city's quarter as a town, drawn without the Editor (docs/design/studies/city-from-ground/quarters/salt/plan.md): its key map in flat colours (ways by their rank, quarters, squares, greens, works, water, lamps, gates, landmarks), the map of where people walk at dawn, noon and dusk with each way as wide as it is used, and the table of each home's walk to sweet water, the green, the market, its work and the landing, over the plan's own ways. Usage: salt-quarter <folder>.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

[PlaceTool("salt-quarter")]
public static class SaltQuarterTool
{
    const float FromX = 130f, FromZ = 50f, ToX = 400f, ToZ = 395f, Step = 0.25f;

    static Color C(float r, float g, float b) => new(r, g, b);

    sealed class Net
    {
        public readonly List<Vector2> at = new();
        readonly List<List<(int to, float far, string way)>> next = new();

        public Net(SaltQuarterPlan p)
        {
            var on = new List<(int from, int to, SaltWay way)>();
            foreach (var w in p.ways)
            {
                int from = at.Count, n = Mathf.Max(1, Mathf.CeilToInt(w.Length / 1.5f));
                for (int i = 0; i <= n; i++)
                {
                    at.Add(w.At(w.Length * i / n).at);
                    next.Add(new List<(int, float, string)>());
                    if (i > 0) Join(at.Count - 2, at.Count - 1, w.name);
                }
                on.Add((from, at.Count, w));
            }
            foreach (var (from, to, way) in on)
                for (int i = from; i < to; i++)
                    foreach (var (a, b, other) in on)
                    {
                        if (other == way || other.Off(at[i]) > other.half + way.half * 0.4f + 0.5f) continue;
                        int near = Enumerable.Range(a, b - a).OrderBy(k => Vector2.Distance(at[k], at[i])).First();
                        Join(i, near, way.half > other.half ? way.name : other.name);
                    }
        }

        void Join(int a, int b, string way)
        {
            float far = Vector2.Distance(at[a], at[b]);
            next[a].Add((b, far, way));
            next[b].Add((a, far, way));
        }

        public int Nearest(Vector2 p) => Enumerable.Range(0, at.Count).OrderBy(k => Vector2.Distance(at[k], p)).First();

        public (float far, List<int> path) Walk(Vector2 a, Vector2 b)
        {
            int from = Nearest(a), to = Nearest(b);
            var best = Enumerable.Repeat(float.MaxValue, at.Count).ToArray();
            var back = new int[at.Count];
            var todo = new PriorityQueue<int, float>();
            best[from] = 0f;
            back[from] = -1;
            todo.Enqueue(from, 0f);
            while (todo.TryDequeue(out int k, out float d))
            {
                if (d > best[k]) continue;
                if (k == to) break;
                foreach (var (n, far, _) in next[k])
                    if (d + far < best[n])
                    {
                        best[n] = d + far;
                        back[n] = k;
                        todo.Enqueue(n, d + far);
                    }
            }
            var path = new List<int>();
            for (int k = to; k >= 0 && best[to] < float.MaxValue; k = back[k]) path.Add(k);
            return (best[to] + Vector2.Distance(at[from], a) + Vector2.Distance(at[to], b), path);
        }
    }

    static Vector2 Door(SettlementBuilding b)
    {
        var w = CottageDress.World(b, new Vector3(b.mirrored ? b.wide - 1.2f : 1.2f, 0f, -0.6f));
        return new Vector2(w.x, w.z);
    }

    static readonly Vector2 Market = new(243f, 214f), Quay = new(250f, 74f), Store = new(331f, 226f), Yard = new(243f, 305f), Boil = new(172f, 306f), Salting = new(233f, 72f), Pans = new(180f, 205.7f), Cones = new(246f, 280f), Load = new(345f, 255f);

    static (string name, Vector2 at) Work(SettlementBuilding b, int k) => b.kit == SaltQuarterKit.Vault ? k % 3 == 0 ? ("the pans", Pans) : k % 3 == 1 ? ("the salt hill", Yard) : ("the boiling house", Boil)
        : b.kit == SaltQuarterKit.Shop ? ("its own shop", Door(b))
        : b.household.use switch { "chief weigher" => ("the store", Store), "barge captain" => ("the quay", Quay), "gate keeper" => ("the sea gate", new Vector2(240f, 156f)), "pan keeper" => ("the cone pan", Cones), "flock reader" => ("the pans", Pans), "date grower" => ("the green", new Vector2(306f, 174f)), "lamp maker" => ("the glass house", new Vector2(188f, 306f)), _ => ("its own front room", Door(b)) };

    static void Ground(FjordTownTool.Sheet s, bool pale)
    {
        for (int j = 0; j < s.h; j++)
            for (int i = 0; i < s.w; i++)
            {
                float x = FromX + (i + 0.5f) * Step, z = FromZ + (j + 0.5f) * Step, y = SaltGround.HeightAt(x, z);
                var c = y < 0f ? C(0.62f, 0.78f, 0.82f) : y < 1.2f ? C(0.9f, 0.89f, 0.86f) : C(0.96f, 0.95f, 0.93f);
                foreach (var p in SaltGround.Pans)
                    if (x > p.x0 && x < p.x1 && z > p.z0 && z < p.z1) c = Color.Lerp(C(0.98f, 0.86f, 0.85f), C(0.93f, 0.55f, 0.62f), p.pink / 3f);
                foreach (var g in SaltGround.Greens)
                    if (x > g.x0 && x < g.x1 && z > g.z0 && z < g.z1) c = C(0.62f, 0.78f, 0.48f);
                float hill = Vector2.Distance(new Vector2(x, z), SaltGround.Hill) / SaltQuarterWorks.HillReach;
                if (hill < 1f) c = Color.Lerp(C(1f, 1f, 1f), C(0.78f, 0.78f, 0.84f), Mathf.Repeat(hill * 6f, 1f) * 0.5f);
                if (pale) c = Color.Lerp(c, C(1f, 1f, 1f), 0.45f);
                s.pic.Set(i, s.h - 1 - j, c.r, c.g, c.b);
            }
    }

    static Vector2[] Corners(SettlementBuilding b)
    {
        Vector2 a = b.Across * (b.wide * 0.5f), f = b.front * (b.deep * 0.5f);
        return new[] { b.at - a - f, b.at + a - f, b.at + a + f, b.at - a + f };
    }

    static void Key(SaltQuarterPlan p, string into)
    {
        var s = new FjordTownTool.Sheet(FromX, FromZ, ToX, ToZ, Step);
        Ground(s, false);
        foreach (var w in p.ways.OrderByDescending(w => (int)w.rank))
            for (int i = 1; i < w.line.Length; i++)
                s.Line(w.line[i - 1], w.line[i], w.half * 2f, w.rank switch { SaltRank.Main => C(0.98f, 0.8f, 0.36f), SaltRank.Street => C(0.99f, 0.9f, 0.62f), SaltRank.Lane => C(0.8f, 0.74f, 0.62f), SaltRank.Dike => C(0.74f, 0.72f, 0.74f), _ => C(0.52f, 0.4f, 0.5f) }, 0.95f);
        s.Fill(new[] { new Vector2(225f, 203.2f), new Vector2(263f, 203.2f), new Vector2(263f, 238.2f), new Vector2(225f, 238.2f) }, C(0.99f, 0.7f, 0.3f), 1f);
        foreach (var (b, _, _) in p.buildings)
        {
            var tint = b.kit switch
            {
                SaltQuarterKit.Store => C(0.55f, 0.2f, 0.55f),
                SaltQuarterKit.Cistern => C(0.1f, 0.3f, 0.75f),
                SaltQuarterKit.Shop => C(0.9f, 0.42f, 0.3f),
                SaltQuarterKit.Works => C(0.5f, 0.46f, 0.6f),
                SaltQuarterKit.Gate => C(0.25f, 0.25f, 0.3f),
                SaltQuarterKit.Vault => C(0.66f, 0.5f, 0.38f),
                _ => b.household.standing == Standing.High ? C(0.98f, 0.98f, 1f) : C(0.86f, 0.8f, 0.78f),
            };
            s.Fill(Corners(b), C(0.35f, 0.3f, 0.32f), 1f);
            var inner = Corners(b).Select(q => Vector2.Lerp(q, b.at, 0.06f)).ToArray();
            s.Fill(inner, tint, 1f);
            var door = b.kit is SaltQuarterKit.Store or SaltQuarterKit.Cistern or SaltQuarterKit.Works ? b.at + b.front * (b.deep * 0.5f - 0.6f) : Vector2.Lerp(Door(b), b.at, 0.12f);
            s.Dot(door, 0.7f, C(0.1f, 0.1f, 0.1f));
        }
        foreach (var l in p.lamps) s.Dot(new Vector2(l.x, l.z), 0.7f, C(1f, 0.6f, 0f));
        foreach (var (_, at) in p.waters)
        {
            s.Dot(at, 2.2f, C(1f, 1f, 1f));
            s.Dot(at, 1.7f, C(0.05f, 0.25f, 0.8f));
        }
        foreach (var at in new[] { new Vector2(355f, 226f), SaltGround.Hill, new Vector2(240f, 154f), SaltGround.Dome }) s.Dot(at, 1.1f, C(0.9f, 0.05f, 0.2f));
        s.pic.Save(into);
    }

    static void Flow(SaltQuarterPlan p, Net net, string into)
    {
        var homes = p.buildings.Where(b => b.people > 0 && b.building.kit != SaltQuarterKit.Gate).ToList();
        var hours = new List<(Vector2 from, Vector2 to, float how)>[] { new(), new(), new() };
        for (int k = 0; k < homes.Count; k++)
        {
            var b = homes[k].building;
            float people = homes[k].people;
            var door = Door(b);
            var work = Work(b, k).at;
            var well = p.waters.OrderBy(w => net.Walk(door, w.at).far).First().at;
            var green = p.plays.OrderBy(w => net.Walk(door, w.at).far).First().at;
            hours[0].Add((door, well, people * 0.4f));
            hours[0].Add((door, work, people * 0.6f));
            hours[0].Add((door, Market, people * 0.3f));
            hours[1].Add((work, door, people * 0.35f));
            hours[1].Add((door, well, people * 0.15f));
            hours[2].Add((work, Market, people * 0.35f));
            hours[2].Add((Market, door, people * 0.6f));
            hours[2].Add((door, green, people * 0.3f));
        }
        foreach (var (h, a, b, how) in new[] { (0, Yard, Load, 14f), (0, Boil, Load, 5f), (0, Quay, Market, 10f), (0, Load, Quay, 9f), (1, Quay, Market, 5f), (1, Yard, Load, 3f), (2, Yard, Load, 12f), (2, Store, Market, 8f), (2, Quay, Market, 12f), (2, Pans, Yard, 6f), (2, Salting, Market, 5f) }) hours[h].Add((a, b, how));
        var sheets = new List<FjordTownTool.Sheet>();
        foreach (var hour in hours)
        {
            var s = new FjordTownTool.Sheet(FromX, FromZ, ToX, ToZ, Step * 2f);
            for (int j = 0; j < s.h; j++)
                for (int i = 0; i < s.w; i++)
                {
                    float x = FromX + (i + 0.5f) * Step * 2f, z = FromZ + (j + 0.5f) * Step * 2f;
                    bool pan = SaltGround.Pans.Any(q => x > q.x0 && x < q.x1 && z > q.z0 && z < q.z1);
                    var c = pan ? C(0.98f, 0.9f, 0.9f) : SaltGround.HeightAt(x, z) < 0f ? C(0.86f, 0.92f, 0.94f) : C(0.99f, 0.98f, 0.97f);
                    s.pic.Set(i, s.h - 1 - j, c.r, c.g, c.b);
                }
            foreach (var (b, _, _) in p.buildings) s.Fill(Corners(b), C(0.84f, 0.82f, 0.84f), 1f);
            var used = new Dictionary<(int, int), float>();
            foreach (var (from, to, how) in hour)
            {
                var path = net.Walk(from, to).path;
                for (int i = 1; i < path.Count; i++)
                {
                    var key = (Mathf.Min(path[i], path[i - 1]), Mathf.Max(path[i], path[i - 1]));
                    used[key] = used.GetValueOrDefault(key) + how;
                }
            }
            foreach (var ((a, b), how) in used.OrderBy(u => u.Value)) s.Line(net.at[a], net.at[b], 0.5f + Mathf.Sqrt(how) * 0.62f, Color.Lerp(C(0.98f, 0.72f, 0.45f), C(0.75f, 0.1f, 0.25f), Mathf.Clamp01(how / 60f)), 1f);
            sheets.Add(s);
        }
        var all = new Picture(sheets.Sum(s => s.w) + 16, sheets[0].h);
        int off = 0;
        foreach (var s in sheets)
        {
            for (int j = 0; j < s.h; j++)
                for (int i = 0; i < s.w; i++)
                {
                    int from = (j * s.w + i) * 3, to = (j * all.width + off + i) * 3;
                    for (int c = 0; c < 3; c++) all.rgb[to + c] = s.pic.rgb[from + c];
                }
            off += s.w + 8;
        }
        all.Save(into);
    }

    static string Table(SaltQuarterPlan p, Net net)
    {
        var t = new StringBuilder("| Home | People | Sweet water (m) | Green (m) | Market (m) | Work (m) | Landing (m) |\n|---|---:|---:|---:|---:|---:|---:|\n");
        var all = new List<float[]>();
        var homes = p.buildings.Where(b => b.people > 0 && b.building.kit != SaltQuarterKit.Gate).ToList();
        for (int k = 0; k < homes.Count; k++)
        {
            var b = homes[k].building;
            var door = Door(b);
            var (work, at) = Work(b, k);
            var row = new[] { p.waters.Min(w => net.Walk(door, w.at).far), p.plays.Min(w => net.Walk(door, w.at).far), net.Walk(door, Market).far, work.StartsWith("its own") ? 0f : net.Walk(door, at).far, net.Walk(door, Quay).far };
            all.Add(row);
            t.Append($"| {b.household.name} | {homes[k].people} | {row[0]:0} | {row[1]:0} | {row[2]:0} | {(row[3] > 0f ? $"{row[3]:0}, {work}" : work)} | {row[4]:0} |\n");
        }
        float Middle(int c) => all.Select(r => r[c]).OrderBy(v => v).ElementAt(all.Count / 2);
        t.Append($"| **the middle home** | | {Middle(0):0} | {Middle(1):0} | {Middle(2):0} | {Middle(3):0} | {Middle(4):0} |\n| **the furthest** | | {all.Max(r => r[0]):0} | {all.Max(r => r[1]):0} | {all.Max(r => r[2]):0} | {all.Max(r => r[3]):0} | {all.Max(r => r[4]):0} |\n");
        int main = 0, lit = 0;
        foreach (var w in p.ways.Where(w => w.rank == SaltRank.Main))
            for (float s = 0f; s < w.Length; s += 1f, main++)
                if (p.lamps.Any(l => Vector2.Distance(new Vector2(l.x, l.z), w.At(s).at) < 9f)) lit++;
        t.Append($"\nOf the main ways, {100f * lit / main:0}% lies within 9 m of a lamp. {p.lamps.Count} street lamps, {p.buildings.Count} buildings, {homes.Count} homes, {p.People} people.\n");
        int seen = 0, spots = 0;
        var marks = new[] { (at: new Vector2(355.6f, 226f), high: SaltStore.Top + 1.5f), (at: SaltGround.Hill, high: SaltQuarterWorks.HillHigh), (at: SaltGround.Dome, high: 9.5f), (at: new Vector2(234f, 154f), high: 20f) };
        foreach (var w in p.ways)
            for (float s = 1f; s < w.Length; s += 6f, spots++)
            {
                var from = w.At(s).at;
                bool any = marks.Any(m =>
                {
                    float far = Vector2.Distance(from, m.at);
                    for (float d = 1f; d < far - 24f; d += 1f)
                    {
                        var q = Vector2.Lerp(from, m.at, d / far);
                        float sight = Mathf.Lerp(3.2f, m.high - 1f, d / far);
                        foreach (var (b, _, _) in p.buildings)
                        {
                            var o = q - b.at;
                            if (Mathf.Abs(Vector2.Dot(o, b.Across)) < b.wide * 0.5f && Mathf.Abs(Vector2.Dot(o, b.front)) < b.deep * 0.5f && Vector2.Distance(b.at, m.at) > 24f && (SaltQuarterKit.Tall(b) ? 8.4f : 5.8f) > sight) return false;
                        }
                    }
                    return true;
                });
                if (any) seen++;
            }
        t.Append($"From {100f * seen / spots:0}% of the ways' length the store's tower, the hill, the blue dome or the gate stands clear over the roofs (awnings and mats not counted).\n");
        return t.ToString();
    }

    public static int Run(string[] args)
    {
        string folder = args.Length > 1 ? args[1] : ".";
        Directory.CreateDirectory(folder);
        _ = TestGroundVillages.Plan(SaltQuarter.Key);
        var p = SaltGround.Plan;
        var net = new Net(p);
        Key(p, Path.Combine(folder, "key.png"));
        Flow(p, net, Path.Combine(folder, "flow.png"));
        string table = Table(p, net);
        File.WriteAllText(Path.Combine(folder, "table.md"), "# Each home's walks (metres, by the plan's own ways)\n\n" + table);
        Console.WriteLine(table[(table.LastIndexOf("the middle home", StringComparison.Ordinal) - 4)..]);
        foreach (var w in p.ways) Console.WriteLine($"{w.name,-26} {w.rank,-7} {w.half * 2f:0.0} m wide, {w.Length:0} m: {w.why}");
        var clashes = SaltQuarter.Clashes(p);
        foreach (var c in clashes) Console.WriteLine($"  CLASH: {c}");
        return clashes.Count == 0 ? 0 : 1;
    }
}
