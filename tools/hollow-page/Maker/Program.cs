// Makes the hollow for its page: wears the rock, lays the town on it, lays the light into both, and writes them as plain streams a square at a time, with the lamps, the places people stand, the ladders and the ways said beside them. Usage: hollowmaker <folder> [--quick (coarse rock, no second light)] [--dark (no light at all, to walk on)].
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public static class Program
{
    const float Square = 24f, Unit = 0.002f;

    public static void Main(string[] args)
    {
        string folder = args[0];
        bool quick = args.Contains("--quick");
        Bake.dark = args.Contains("--dark");
        Directory.CreateDirectory(folder);
        var clock = System.Diagnostics.Stopwatch.StartNew();
        void Said(string what) => Console.WriteLine($"hollow: {what}");
        var solid = new HollowSolid();
        Town.solid = solid;
        float k = quick ? 1.7f : 1.25f;
        var xs = HollowSkin.Lines(-164f, 194f, x => k * (x < -112f ? 1.1f : x < 92f ? 0.62f : 1.05f));
        var ys = HollowSkin.Lines(-10f, 151f, y => k * (y < -1.2f ? 1.1f : y < 23f ? 0.5f : y < 45f ? 0.7f : Mathf.Min(1.8f, 0.7f + (y - 45f) * 0.1f)));
        var zs = HollowSkin.Lines(-196f, 152f, z => k * (z < -66f ? 1.1f : z < 140f ? 0.62f : 1.05f));
        var skin = HollowSkin.Made(solid, xs, ys, zs);
        Said($"rock of {skin.tris.Count / 3} triangles on {xs.Length} x {ys.Length} x {zs.Length}, {clock.Elapsed.TotalSeconds:0.0} s");
        var s = new Shapes();
        Town.Lay(s);
        int town = s.to.tris.Count / 3;
        Said($"town of {town} triangles, {s.lamps.Count} lamps, {s.stands.Count} places for people, {clock.Elapsed.TotalSeconds:0.0} s");
        var m = s.to;
        if (args.Contains("--echo"))
        {
            Echo.Tell(folder, solid, Said);
            return;
        }
        if (args.Contains("--count"))
        {
            foreach (var g in Enumerable.Range(0, town).GroupBy(t => (Look.All[m.look[m.tris[t * 3]]].name, m.fine.Contains(t * 3))).OrderByDescending(g => g.Count()).Take(26)) Said($"{g.Count()} {g.Key}");

            return;
        }
        for (int i = 0; i < m.way.Count; i++)
            if (float.IsNaN(m.way[i].x) || m.way[i].sqrMagnitude < 0.01f) m.way[i] = Vector3.up;
        var far = new Shapes { far = true };
        Town.Lay(far);
        int farFrom = m.at.Count;
        for (int i = 0; i < far.to.at.Count; i++) m.Corner(far.to.at[i], far.to.way[i].sqrMagnitude < 0.01f || float.IsNaN(far.to.way[i].x) ? Vector3.up : far.to.way[i], far.to.along[i], far.to.look[i], far.to.tint[i]);
        foreach (int t in far.to.tris) m.tris.Add(farFrom + t);
        int rock = m.at.Count;
        var ways = new Vector3[skin.at.Count];
        var looks = new (byte look, byte tint)[skin.at.Count];
        Parallel.For(0, skin.at.Count, i =>
        {
            ways[i] = solid.Out(skin.at[i]);
            looks[i] = Made(solid, skin.at[i], ways[i]);
        });
        for (int i = 0; i < skin.at.Count; i++) m.Corner(skin.at[i], ways[i], Vector3.up, looks[i].look, looks[i].tint);
        foreach (int t in skin.tris) m.tris.Add(rock + t);
        int rockFar = m.at.Count;
        const float Wide = 3f;
        var plain = HollowSkin.Made(solid, HollowSkin.Lines(-164f, 194f, x => x < -112f || x > 92f ? 3f : 2.1f), HollowSkin.Lines(-10f, 151f, y => y < 42f ? 1.5f : Wide), HollowSkin.Lines(-196f, 152f, z => z < -66f ? 3f : 2.1f));
        for (int i = 0; i < plain.at.Count; i++)
        {
            var way = solid.Out(plain.at[i], 0.8f);
            var (look, tint) = Made(solid, plain.at[i], way);
            m.Corner(plain.at[i], way, Vector3.up, look, tint);
        }
        foreach (int t in plain.tris) m.tris.Add(rockFar + t);
        Said($"from far: {far.to.tris.Count / 3} triangles of town, {plain.tris.Count / 3} of rock");
        int probes = m.at.Count;
        foreach (var at in Probes()) m.Corner(at, Vector3.up, Vector3.up, Look.Of("skylit"), 128);
        var stops = new List<int>();
        for (int t = 0; t < m.tris.Count; t += 3)
        {
            var kind = Look.All[m.look[m.tris[t]]].kind;
            if (kind is Kind.Glow or Kind.Water || m.tris[t] >= rockFar || m.tris[t] >= farFrom && m.tris[t] < rock) continue;
            for (int c = 0; c < 3; c++) stops.Add(m.tris[t + c]);
        }
        Echo.Tell(folder, solid, Said);
        var farRock = new List<int>();
        foreach (int t in plain.tris) farRock.Add(rockFar + t);
        var bake = new Bake(m, stops, s.lamps, Said, quick, rock, rockFar, farRock, probes);
        Air(folder, bake, probes);
        Write(folder, m, bake, s, farFrom, rock, rockFar, Said);
        Said($"whole, {clock.Elapsed.TotalSeconds:0.0} s");
    }

    static (byte look, byte tint) Made(HollowSolid solid, Vector3 p, Vector3 n)
    {
        float noise = GorgeNoise.At(p.x / 13f, p.y / 13f, p.z / 13f, 91), fine = GorgeNoise.At(p.x / 4f, p.y / 9f, p.z / 4f, 92), paved = 0f;
        var c = solid.At(p.x, p.z);
        if (p.y < c.floor + 0.5f && c.floor > 0.3f && n.y > 0.5f)
            foreach (var w in HollowPlan.Ways)
            {
                float d = HollowPlan.Off(w.at, p.x, p.z, out float up);
                if (Mathf.Abs(up - p.y) < 1f && w.name is not ("the long stair" or "the smith's way" or "the quiet walk" or "the way to the shout")) paved = Mathf.Max(paved, d < w.wide * 0.5f - 0.05f ? 0.55f + 0.45f * (1f - d / (w.wide * 0.5f)) : 0.55f * Mathf.Clamp01((w.wide * 0.5f + 0.55f - d) / 0.6f));
            }
        if (p.y < 3.4f && p.y > 2.6f && n.y > 0.5f)
            foreach (var (at, reach) in HollowPlan.Pads)
                if (at.y == 3f && at.x > 0f && at.x < 30f) paved = Mathf.Max(paved, Mathf.Clamp01((reach + 0.4f - Mathf.Sqrt((at.x - p.x) * (at.x - p.x) + (at.z - p.z) * (at.z - p.z))) / 0.8f));
        float flow = Mathf.Clamp01(0.5f + 0.8f * (noise + 0.25f * fine - 0.12f)) * (p.y > 34f ? 0.8f : 1f);
        flow = Mathf.Max(flow, Mathf.Clamp01((c.pillar + 6f) / 4f));
        if (p.x > 90f) flow = Mathf.Max(flow, HollowSolid.White(p.x, p.z) * Mathf.Clamp01((p.y - c.floor) / 3f) * Mathf.Clamp01((c.roof - 4f - p.y) / 7f));
        float terrace = Mathf.Clamp01((p.x + 106f) / 5f) * Mathf.Clamp01((c.floor + 4.2f - p.y) / 2f) * (p.y > 0.9f ? 1f : 0f) * Mathf.Clamp01(p.x > -2f ? (p.z + 34f - Mathf.Max(0f, 30f - p.x) * 0.6f) / 8f : 1f);
        flow = Mathf.Max(flow, terrace);
        return (Look.Of("rock"), (byte)Mathf.RoundToInt(255f * Mathf.Clamp01(paved > 0f ? 0.5f + 0.5f * paved : 0.5f * flow)));
    }

    public static readonly Vector3 AirFrom = new(-130f, 0.7f, -100f);
    public static readonly (int x, int y, int z) AirMany = (78, 18, 81);
    const float AirStep = 3f;

    static IEnumerable<Vector3> Probes()
    {
        for (int k = 0; k < AirMany.z; k++)
            for (int j = 0; j < AirMany.y; j++)
                for (int i = 0; i < AirMany.x; i++) yield return AirFrom + new Vector3(i, j, k) * AirStep;
    }

    static void Air(string folder, Bake b, int first)
    {
        int n = AirMany.x * AirMany.y * AirMany.z;
        using var f = new BinaryWriter(File.Create(Path.Combine(folder, "air.bin")));
        for (int i = first; i < first + n; i++)
        {
            var l = b.lamp[i];
            float most = MathF.Max(l.X, MathF.Max(l.Y, l.Z)), k = most > 0f ? 255f / most : 0f;
            f.Write((byte)Mathf.RoundToInt(l.X * k));
            f.Write((byte)Mathf.RoundToInt(l.Y * k));
            f.Write((byte)Mathf.RoundToInt(l.Z * k));
            f.Write(Logged(most));
            f.Write(Small(b.from[i].X));
            f.Write(Small(b.from[i].Y));
            f.Write(Small(b.from[i].Z));
            f.Write(Logged(b.day[i]));
            for (int q = 0; q < Bake.Moments; q++) f.Write(Logged(b.spot[q][i]));
        }
    }

    static byte Logged(float v) => v <= 6.2e-5f ? (byte)0 : (byte)Mathf.Clamp(Mathf.RoundToInt((Mathf.Log(v) / 0.6931472f + 14f) * 12.75f), 1, 255);

    static sbyte Small(float v) => (sbyte)Mathf.Clamp(Mathf.RoundToInt(v * 127f), -127, 127);

    static void Write(string folder, Mesh m, Bake b, Shapes s, int farFrom, int rock, int rockFar, Action<string> said)
    {
        var squares = new Dictionary<(int, int, int), List<int>>();
        for (int t = 0; t < m.tris.Count; t += 3)
        {
            Vector3 p = m.at[m.tris[t]], q = m.at[m.tris[t + 1]], r = m.at[m.tris[t + 2]], mid = (p + q + r) / 3f;
            var look = Look.All[m.look[m.tris[t]]];
            int layer = m.tris[t] >= rockFar ? 4 : m.tris[t] >= rock ? 0 : m.tris[t] >= farFrom ? 5 : m.fine.Contains(t) ? 2 : 1;
            var key = (Mathf.FloorToInt(mid.x / Square), Mathf.FloorToInt(mid.z / Square), look.kind == Kind.Water && layer < 4 ? 3 : layer);
            if (!squares.TryGetValue(key, out var l)) squares[key] = l = new List<int>();
            l.Add(t);
        }
        var streams = Enumerable.Range(0, 28).Select(_ => new MemoryStream()).ToArray();
        var order = new MemoryStream();
        var heads = new StringBuilder("[");
        int corners = 0, triangles = 0;
        foreach (var (key, list) in squares.OrderBy(x => x.Key.Item3).ThenBy(x => x.Key.Item1).ThenBy(x => x.Key.Item2))
        {
            int at = 0;
            while (at < list.Count)
            {
                var number = new Dictionary<int, int>();
                var own = new List<int>();
                var tri = new List<int>();
                for (; at < list.Count && own.Count < 65000; at++)
                    for (int c = 0; c < 3; c++)
                    {
                        int v = m.tris[list[at] + c];
                        if (!number.TryGetValue(v, out int i))
                        {
                            number[v] = i = own.Count;
                            own.Add(v);
                        }
                        tri.Add(i);
                    }
                Vector3 lo = Vector3.one * 1e9f, hi = -lo;
                foreach (int v in own)
                {
                    lo = Vector3.Min(lo, m.at[v]);
                    hi = Vector3.Max(hi, m.at[v]);
                }
                float unit = Mathf.Max(Unit, Mathf.Max(hi.x - lo.x, Mathf.Max(hi.y - lo.y, hi.z - lo.z)) / 65000f);
                if (key.Item3 is 0 or 4) unit = 0.0026f;
                lo = new Vector3(Mathf.Floor(lo.x / unit) * unit, Mathf.Floor(lo.y / unit) * unit, Mathf.Floor(lo.z / unit) * unit);
                foreach (int v in own)
                {
                    var p = (m.at[v] - lo) / unit;
                    int o = 0;
                    void Put(int value) => streams[o++].WriteByte((byte)value);
                    foreach (float c in new[] { p.x, p.y, p.z })
                    {
                        int u = Mathf.Clamp(Mathf.RoundToInt(c), 0, 65535);
                        Put(u & 255);
                        Put(u >> 8);
                    }
                    Put(m.look[v]);
                    Put(m.tint[v]);
                    var w = m.way[v];
                    Put((byte)Small(w.x));
                    Put((byte)Small(w.y));
                    Put((byte)Small(w.z));
                    Put(Mathf.Clamp(Mathf.RoundToInt(b.open[v] * 255f), 0, 255));
                    var l = b.lamp[v];
                    float most = Mathf.Max(l.X, Mathf.Max(l.Y, l.Z)), k = most > 0f ? 255f / most : 0f;
                    Put(Mathf.RoundToInt(l.X * k));
                    Put(Mathf.RoundToInt(l.Y * k));
                    Put(Mathf.RoundToInt(l.Z * k));
                    Put(Logged(most));
                    var f = b.from[v];
                    Put((byte)Small(f.X));
                    Put((byte)Small(f.Y));
                    Put((byte)Small(f.Z));
                    Put(Logged(b.day[v]));
                    var g = m.along[v];
                    if (g.y < 0f || g.y == 0f && g.x < 0f) g = -g;
                    Put((byte)Small(g.x));
                    Put((byte)Small(g.z));
                    for (int q = 0; q < Bake.Moments; q++) Put(Logged(b.spot[q][v]));
                    Put(0);
                }
                int was = 0;
                foreach (int i in tri)
                {
                    int step = i - was;
                    was = i;
                    uint z = (uint)((step << 1) ^ (step >> 31));
                    while (z > 127)
                    {
                        order.WriteByte((byte)(z & 127 | 128));
                        z >>= 7;
                    }
                    order.WriteByte((byte)z);
                }
                if (heads.Length > 1) heads.Append(',');
                heads.Append(FormattableString.Invariant($"[{key.Item3},{own.Count},{tri.Count},{lo.x:0.#####},{lo.y:0.#####},{lo.z:0.#####},{unit:0.######},{hi.x:0.##},{hi.y:0.##},{hi.z:0.##},{key.Item1},{key.Item2}]"));
                corners += own.Count;
                triangles += tri.Count / 3;
            }
        }
        heads.Append(']');
        using (var f = File.Create(Path.Combine(folder, "shapes.bin")))
        {
            foreach (var x in streams) x.WriteTo(f);
            order.WriteTo(f);
        }
        static string N(float v) => v.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture);
        static string P(Vector3 v) => $"[{N(v.x)},{N(v.y)},{N(v.z)}]";
        var told = new StringBuilder("{");
        told.Append($"\"corners\":{corners},\"cells\":{heads},");
        told.Append("\"looks\":[" + string.Join(",", Look.All.Select(l => $"{{\"name\":\"{l.name}\",\"kind\":{(int)l.kind},\"c\":[{N(l.r)},{N(l.g)},{N(l.b)}],\"smooth\":{N(l.smooth)},\"glows\":{N(l.glows)}}}")) + "],");
        told.Append("\"lamps\":[" + string.Join(",", s.lamps.Select(l => $"[{N(l.at.x)},{N(l.at.y)},{N(l.at.z)},{N(l.strength)},{N(l.size)},{N(l.r)},{N(l.g)},{N(l.b)},{(l.inside ? 1 : 0)}]")) + "],");
        told.Append("\"stands\":[" + string.Join(",", s.stands.Select(l => $"[\"{l.what}\",{N(l.at.x)},{N(l.at.y)},{N(l.at.z)},{N(l.faces)},{N(l.high)}]")) + "],");
        told.Append("\"ladders\":[" + string.Join(",", s.ladders.Select(l => $"{{\"foot\":{P(l.foot)},\"head\":{P(l.head)},\"stand\":{P(l.stand)},\"top\":{P(l.top)}}}")) + "],");
        told.Append("\"ways\":[" + string.Join(",", HollowPlan.Ways.Select(w => $"{{\"name\":\"{w.name}\",\"wide\":{N(w.wide)},\"at\":[{string.Join(",", w.at.Select(P))}]}}")) + "],");
        told.Append("\"sites\":[" + string.Join(",", HollowSites.All.Select(h => $"{{\"name\":\"{h.name}\",\"kind\":\"{h.kind}\",\"at\":{P(h.at)},\"faces\":{N(h.faces)},\"wide\":{N(h.wide)},\"deep\":{N(h.deep)}}}")) + "],");
        told.Append($"\"air\":{{\"from\":{P(AirFrom)},\"step\":{N(AirStep)},\"many\":[{AirMany.x},{AirMany.y},{AirMany.z}]}},");
        told.Append("\"rooms\":" + File.ReadAllText(Path.Combine(folder, "rooms.json")) + ",");
        told.Append("\"sledges\":" + Loose.Told(folder) + ",");
        told.Append($"\"ledge\":{P(HollowPlan.Ledge)},\"looks_from_ledge\":{P(HollowPlan.LedgeLooks)},\"mouth\":{P(HollowSun.Mouth)},\"mouthRadius\":{N(HollowSun.MouthRadius)},\"moments\":[{string.Join(",", Enumerable.Range(0, Bake.Moments).Select(k => N(Bake.MomentAt(k))))}],\"north\":{N(HollowSun.North)},\"today\":{N(HollowSun.Today)},\"minutes\":{N(HollowSun.Minutes)}}}");
        File.WriteAllText(Path.Combine(folder, "told.json"), told.ToString());
        said($"{corners} corners and {triangles} triangles in {squares.Count} squares");
    }
}
