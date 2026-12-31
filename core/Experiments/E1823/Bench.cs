// The castle island as its game shaders are handed it (#1823), for the bench (tools/castle-bench/bench.mjs): the ground in plain colours, the trodden ground, every built piece, the waters, each plant at its levels, the painted sheet, the lamps; and for each place of the page (stops.json) or eye told, which plants stand there at which level. Kept in the folder; only the eyes are made anew when it is there.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.Json;
using UnityEngine;

public static class Bench
{
    static string folder;
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    static void Kept<T>(string name, IEnumerable<T> all) where T : struct => File.WriteAllBytes(Path.Combine(folder, name), MemoryMarshal.AsBytes<T>(all.ToArray()).ToArray());

    static string N(float v) => v.ToString("0.####", Inv);

    static string V(Vector3 v) => $"[{N(v.x)},{N(v.y)},{N(v.z)}]";

    static IEnumerable<float> Of(Vector3 a, Vector3 b) => new[] { a.x, a.y, a.z, b.x, b.y, b.z };

    public static void Write(string into, float sunUp, string[] eyes)
    {
        folder = into;
        var isle = new CastleIsle();
        var stands = new CastleStands(isle.woods, isle.lamps.ConvertAll(l => l.at));
        var told = new List<string>();
        var pieces = new CastleIslePieces(isle);
        void Mesh(string name, string kind, int corners, IEnumerable<float> each, List<int> tris, Vector3 low, Vector3 high, float from, float to, bool runs = false)
        {
            string file = $"m{told.Count}";
            Kept(file + ".bin", each);
            Kept(file + "-tris.bin", tris);
            told.Add($"{{\"name\":\"{name}\",\"kind\":\"{kind}\",\"file\":\"{file}\",\"count\":{tris.Count},\"low\":{V(low)},\"high\":{V(high)},\"from\":{N(from)},\"to\":{N(to)},\"runs\":{(runs ? 1 : 0)}}}");
        }
        foreach (var p in pieces.pieces) Mesh(p.name, "built", p.at.Count, Enumerable.Range(0, p.at.Count).SelectMany(k => Of(p.at[k], p.up[k]).Concat(new[] { p.colour[k].r, p.colour[k].g, p.colour[k].b, p.colour[k].a, p.laid[k].x, p.laid[k].y, p.laid[k].z })), p.tris, p.low, p.high, p.from, Mathf.Min(p.to, 99999f));
        var cane = CastleIslePieces.Cut("cane", CastleSpout.Cane());
        Quaternion way = Quaternion.Euler(0f, -isle.spout.degrees, 0f) * Quaternion.Euler(0f, 0f, CastleSpout.Lean(12.0));
        var pivot = isle.spout.at + Vector3.up * CastleSpout.High;
        Mesh("cane", "built", cane.at.Count, Enumerable.Range(0, cane.at.Count).SelectMany(k => Of(pivot + way * cane.at[k], way * cane.up[k]).Concat(new[] { cane.colour[k].r, cane.colour[k].g, cane.colour[k].b, cane.colour[k].a, cane.laid[k].x, cane.laid[k].y, cane.laid[k].z })), cane.tris, pivot - Vector3.one, pivot + Vector3.one, 0f, 99999f);
        foreach (var p in pieces.waters) Mesh(p.name, "water", p.at.Count, Enumerable.Range(0, p.at.Count).SelectMany(k => Of(p.at[k], p.up[k]).Concat(new[] { p.uv[k].x, p.uv[k].y, p.colour[k].r, p.colour[k].g, p.colour[k].b, p.colour[k].a })), p.tris, p.low, p.high, 0f, 99999f, p.runs);
        foreach (var p in new CastleTreads(isle, new CastleSpared(isle)).pieces) Mesh("trodden", "trod", p.at.Count, Enumerable.Range(0, p.at.Count).SelectMany(k => Of(p.at[k], p.up[k]).Concat(new[] { p.cover[k].r / 255f, p.cover[k].g / 255f, p.cover[k].b / 255f, p.cover[k].a / 255f, p.more[k].x, p.more[k].y, p.more[k].z })), p.tris, p.low, p.high, 0f, 99999f);
        Ground(isle, Mesh);
        var kinds = new List<string>();
        foreach (var kind in stands.kinds)
            for (int l = 0; l < kind.levels.Length; l++)
            {
                var level = kind.levels[l];
                if (level.plant.tris.Count == 0) continue;
                string file = $"p{kinds.Count}";
                Kept(file + ".bin", Enumerable.Range(0, level.plant.at.Count).SelectMany(k => Of(level.plant.at[k], level.plant.up[k]).Concat(new[] { level.tint[k].r, level.tint[k].g, level.tint[k].b, level.tint[k].a, level.cut[k].x, level.cut[k].y, level.cut[k].z, level.cut[k].w, level.sway[k].x, level.sway[k].y, level.sway[k].z, level.sway[k].w })));
                Kept(file + "-tris.bin", level.plant.tris);
                kinds.Add($"{{\"name\":\"{kind.tree}{kind.form}-{l}\",\"file\":\"{file}\",\"count\":{level.plant.tris.Count},\"shades\":{(l < 2 ? 1 : 0)}}}");
            }
        using (var sheet = File.Create(Path.Combine(folder, "sheet.f32")))
            foreach (var mip in IslandSprayPaint.CastleSheet()) sheet.Write(MemoryMarshal.AsBytes<Color>(mip));
        Vector4 leaf = LeafLight.Shown(1f, sunUp, WoodsAtDusk.On), dusk = LeafLight.Dusked(1f, sunUp, WoodsAtDusk.On);
        File.WriteAllText(Path.Combine(folder, "isle.json"), $"{{\"sheet\":[{IslandSprayPaint.Wide},{IslandSprayPaint.CastleHigh},{IslandSprayPaint.Mips}],\"leaf\":[{N(leaf.x)},{N(leaf.y)},{N(leaf.z)},{N(leaf.w)}],\"dusk\":[{N(dusk.x)},{N(dusk.y)},{N(dusk.z)},{N(dusk.w)}],\"meshes\":[{string.Join(",\n", told)}],\"kinds\":[{string.Join(",\n", kinds)}],\"lamps\":[{string.Join(",", isle.lamps.Select(l => V(l.at)))}],\"eyes\":[{string.Join(",\n", eyes.Select((e, k) => Eye(isle, stands, e, k)))}]}}");
    }

    static void Ground(CastleIsle isle, Action<string, string, int, IEnumerable<float>, List<int>, Vector3, Vector3, float, float, bool> mesh)
    {
        const int By = 128;
        int Wide = IslandPlan.PointsOf(CastleIsleRock.Half, CastleIsleGround.Step, out float step);
        for (int j0 = 0; j0 + 1 < Wide; j0 += By)
            for (int i0 = 0; i0 + 1 < Wide; i0 += By)
            {
                int w = Mathf.Min(By, Wide - 1 - i0), h = Mathf.Min(By, Wide - 1 - j0);
                var each = new List<float>();
                var tris = new List<int>();
                Vector3 low = Vector3.one * 1e9f, high = Vector3.one * -1e9f;
                for (int j = 0; j <= h; j++)
                    for (int i = 0; i <= w; i++)
                    {
                        var p = new Vector2((i0 + i) * step - CastleIsleRock.Half, (j0 + j) * step - CastleIsleRock.Half);
                        var at = new Vector3(p.x, isle.land.Height(p), p.y);
                        var up = isle.land.Up(p);
                        var c = CastleIsleGround.Painted(isle, p, up.y < 0.75f ? new Color(0.50f, 0.48f, 0.44f) : new Color(0.30f, 0.34f, 0.17f));
                        each.AddRange(Of(at, up));
                        foreach (float v in new[] { c.r, c.g, c.b }) each.Add(Mathf.Pow(v, 2.2f) * 0.8f);
                        each.Add(1f);
                        (low, high) = (Vector3.Min(low, at), Vector3.Max(high, at));
                        if (i == w || j == h) continue;
                        int k = j * (w + 1) + i;
                        tris.AddRange(new[] { k, k + w + 1, k + 1, k + 1, k + w + 1, k + w + 2 });
                    }
                if (high.y > -12f) mesh("ground", "ground", each.Count / 10, each, tris, low, high, 0f, 99999f, false);
            }
    }

    static string Eye(CastleIsle isle, CastleStands stands, string asked, int which)
    {
        using var read = JsonDocument.Parse(asked);
        var v = read.RootElement;
        float Num(string name, float given) => v.TryGetProperty(name, out var e) ? e.GetSingle() : given;
        float[] All(string name) => v.TryGetProperty(name, out var e) ? e.EnumerateArray().Select(x => x.GetSingle()).ToArray() : null;
        float yaw = Num("yaw", 0f) * Mathf.Deg2Rad, pitch = Num("pitch", 0f) * Mathf.Deg2Rad, wide = Num("wide", 62f), aspect = Num("aspect", 16f / 9f);
        Vector3 eye;
        if (v.TryGetProperty("way", out var named))
        {
            var w = isle.land.plan.Way(named.GetString());
            int k = Mathf.RoundToInt(Num("at", 0f) * (w.at.Length - 1));
            var d = w.at[Mathf.Min(k + 1, w.at.Length - 1)] - w.at[Mathf.Max(k - 1, 0)];
            yaw += Mathf.Atan2(d.x, d.y);
            var beside = w.Beside(k, Num("beside", 0f));
            eye = new Vector3(beside.x, w.high[k] + Num("up", 1.62f), beside.y);
        }
        else if (All("on") is { } on) eye = new Vector3(on[0], (on.Length > 2 ? on[2] : isle.land.Height(new Vector2(on[0], on[1]))) + 1.62f, on[1]);
        else
        {
            var e = All("eye");
            eye = new Vector3(e[0], e[1], e[2]);
        }
        var ahead = new Vector3(Mathf.Sin(yaw) * Mathf.Cos(pitch), Mathf.Sin(pitch), Mathf.Cos(yaw) * Mathf.Cos(pitch));
        float up = Mathf.Tan(wide * 0.5f * Mathf.Deg2Rad), corner = Mathf.Atan(up * Mathf.Sqrt(1f + aspect * aspect)) * Mathf.Rad2Deg;
        stands.Pick(eye, ahead, corner, Mathf.Tan(31f * Mathf.Deg2Rad) / up);
        var drawn = new List<string>();
        int n = 0;
        foreach (var kind in stands.kinds)
            foreach (var level in kind.levels)
            {
                if (level.plant.tris.Count == 0) continue;
                if (level.places.Count > 0)
                {
                    Kept($"e{which}-{n}.places", level.places);
                    drawn.Add($"[{n},{level.places.Count}]");
                }
                n++;
            }
        string name = v.TryGetProperty("name", out var said) ? said.GetString() : v.GetProperty("key").GetString();
        return $"{{\"name\":\"{name}\",\"eye\":{V(eye)},\"at\":{V(eye + ahead)},\"fov\":{N(wide)},\"plants\":[{string.Join(",", drawn)}]}}";
    }
}
