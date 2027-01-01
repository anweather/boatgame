// The broken cliffs of a made island written for bench.mjs (--cliffs): their rock at the finenesses the eye would be shown, or no finer than BENCH_CLIFFS_AT, and their turf; and with --gorge the worn gorge's (#203), with its water, its spray and its bridge.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

public sealed class GorgeLaid
{
    public static bool Dark, Again;

    readonly string folder;
    readonly RaisedIsland island;
    readonly GorgeRock rock;
    readonly IBrokenRock whole;
    readonly Dictionary<CliffKey, (int rock, int turf)> made = new();
    readonly GorgeWater water;
    readonly GorgeThings things;

    GorgeLaid(string folder, RaisedIsland island, IBrokenRock whole)
    {
        this.whole = whole;
        rock = JoinedRock.GorgeIn(whole);
        this.folder = folder;
        this.island = island;
        var clock = System.Diagnostics.Stopwatch.StartNew();
        if (rock == null) return;
        water = new GorgeWater(rock);
        System.Console.WriteLine($"gorge water {clock.Elapsed.TotalSeconds:0.0} s");
        things = new GorgeThings(rock);
        Piece("things", things.shape);
        Piece("sheet", water.sheet);
        Piece("stream", water.stream);
        Piece("mist", water.mist);
        if (Dark) Cave();
    }

    static readonly int Coarsest = int.Parse(System.Environment.GetEnvironmentVariable("BENCH_CLIFFS_AT") ?? "-1");

    public bool Any => rock != null;

    public static GorgeLaid Of(string folder, RaisedIsland island)
    {
        if (island.Of<BrokenCliffsStep.Made>().rock is not { } rock) return null;
        if (Again) (rock as ILooksAgain)?.LookAgain();
        return new GorgeLaid(folder, island, rock);
    }

    public string Globals()
    {
        var look = island.Of<BrokenCliffsStep.Made>().look;
        string V(Vector4 v) => $"[{v.x},{v.y},{v.z},{v.w}]";
        string Layers() => JoinedRock.LayersIn(island.Of<BrokenCliffsStep.Made>().rock) is { } l ? $"\"_RockLaid\":{V(l.Laid)},\"_RockBedded\":{V(l.Bedded)},\"_RockParted\":{V(l.Parted)},\"_RockLined\":{V(l.Lined)},\"_RockWatered\":{V(l.Watered)},{Flows(l.page.flows)}{Masses(l.page.masses)}" : "";
        string Flows(LayerFlows f) => f == null ? "" : $"\"_RockFlowsLow\":{V(f.Lower)},\"_RockFlowsHigh\":{V(f.Upper)},\"_RockFlowsWay\":{V(f.Way)},\"_RockFlowsWorn\":{V(f.Worn)},";
        string Masses(RockMasses m) => m == null ? "" : $"\"_BenchMasses\":[1,0,0,0],\"_RockFlowsLow\":{V(m.Sizes)},\"_RockFlowsHigh\":{V(m.Leaning)},\"_RockFlowsWay\":{V(m.Rounding)},";
        string calm = island.Of<BrokenCliffsStep.Made>().rock is IslandCliffs { cliffs: { aslant: not null } } ? "\"_BenchCalm\":[1,0,0,0]," : "";
        string grit = island.Of<BrokenCliffsStep.Made>().rock is IslandCliffs { cliffs: { stoned: true } } ? "\"_BenchGrit\":[1,0,0,0]," : "";
        return $"{{{calm}{grit}{Layers()}\"_RockOld\":{V(look.old)},\"_RockDark\":{V(look.dark)},\"_RockFresh\":{V(look.fresh)},\"_RockSoft\":{V(look.soft)},\"_RockTurf\":{V(look.turf)},\"_RockLawn\":{V(look.lawn)},{(rock == null ? "" : Hung() + ",")}\"_RockBand\":[0,1,0,0],\"_RockPlace\":[0,0,0,0],\"_FallsFoot\":[{(rock == null ? "0,0,0,0" : $"{water.foot.x},{water.foot.z},2.2,{water.foot.y}")}]}}";
    }

    string Hung()
    {
        var b = things.bridge;
        var on = new List<BridgeLoad> { new() { along = b.length * 0.5f, side = 0.1f } };
        b.Until(100.0, on, 6f);
        for (int k = 1; k < 9; k++) b.Until(100.0 + 4.0 * k, on, 6f);
        var p = b.Pose;
        var cave = rock.line.Place(0f, 0f, rock.line.steps[8].water + 2f);
        return $"\"_BridgeFrom\":[{b.a.x},{b.a.y},{b.a.z},{b.b.y}],\"_BridgeWay\":[{b.way.x},{RopeBridge.Sag},{b.way.y},{b.length}],\"_BridgeGive\":[{p.give1},{p.give2},{p.give3},0],\"_BridgeSwing\":[{p.swing1},{p.swing2},{p.twist},0],\"_CaveAt\":[{things.slab.x},{things.slab.y},{things.slab.z},9]";
    }

    void Cave()
    {
        var clock = System.Diagnostics.Stopwatch.StartNew();
        var box = GorgeDark.Laid(rock);
        foreach (var (name, all) in new[] { ("light", box.light), ("way", box.way) })
        {
            var v = new List<float>();
            foreach (var c in all) v.AddRange(new[] { c.r / 255f, c.g / 255f, c.b / 255f, c.a / 255f });
            Bytes.Write(Path.Combine(folder, $"dark-{name}.bin"), v);
        }
        string V(Vector3 v) => System.FormattableString.Invariant($"[{v.x},{v.y},{v.z}]");
        File.WriteAllText(Path.Combine(folder, "dark.json"), $"{{\"low\":{V(box.low)},\"size\":{V(box.size)},\"cells\":[{box.across},{box.up},{box.deep}],\"torch\":{V(things.OnSlab(0f, 0f))}}}");
        System.Console.WriteLine($"the cave's dark laid in {clock.Elapsed.TotalSeconds:0.0} s, {box.Count} cells");
    }

    public string Counts() => $"{{\"sheet\":{water.sheet.tris.Count},\"stream\":{water.stream.tris.Count},\"mist\":{water.mist.tris.Count},\"things\":{things.shape.tris.Count}}}";

    void Piece(string name, FallsShape.Piece p) => Written(folder, "gorge", name, p);

    public static void Written(string folder, string whose, string name, FallsShape.Piece p)
    {
        var normals = new Vector3[p.at.Count];
        for (int t = 0; t < p.tris.Count; t += 3)
        {
            var n = Vector3.Cross(p.at[p.tris[t + 1]] - p.at[p.tris[t]], p.at[p.tris[t + 2]] - p.at[p.tris[t]]);
            for (int c = 0; c < 3; c++) normals[p.tris[t + c]] += n;
        }
        var v = new List<float>();
        for (int k = 0; k < p.at.Count; k++)
        {
            Vector3 a = p.at[k], n = normals[k].normalized;
            Color c = p.tint[k];
            v.AddRange(name == "mist" ? new[] { a.x, a.y, a.z, c.r, c.g, c.b, c.a, p.uv[k].x, p.uv[k].y, p.more[k].x, p.more[k].y, p.more[k].z, p.more[k].w } : new[] { a.x, a.y, a.z, n.x, n.y, n.z, c.r, c.g, c.b, c.a, p.uv[k].x, p.uv[k].y, p.more[k].x, p.more[k].y, p.more[k].z, p.more[k].w });
        }
        Bytes.Write(Path.Combine(folder, $"{whose}-{name}.bin"), v);
        Bytes.Write(Path.Combine(folder, $"{whose}-{name}-tris.bin"), p.tris);
    }

    public string Before(Vector3 eye)
    {
        var shown = new List<CliffKey>();
        void Down(CliffKey key)
        {
            var under = whole.Chunks.Under(key);
            if (under.Length > 0 && key.level != Coarsest && whole.Chunks.Away(key, eye) < whole.Chunks.Within(under[0]))
                foreach (var u in under) Down(u);
            else shown.Add(key);
        }
        foreach (var key in whole.Chunks.At(0)) Down(key);
        var clock = System.Diagnostics.Stopwatch.StartNew();
        var fresh = shown.Where(k => !made.ContainsKey(k)).ToArray();
        var done = new (int rock, int turf)[fresh.Length];
        LowWork.For(0, fresh.Length, k => done[k] = Write(fresh[k]));
        System.Console.WriteLine($"gorge chunks {fresh.Length} of {shown.Count} by level {string.Join(' ', shown.GroupBy(x => x.level).Select(x => $"{x.Key}:{x.Count()}"))}, {done.Sum(d => (long)d.rock + d.turf) / 3} triangles, {clock.Elapsed.TotalSeconds:0.0} s");
        for (int k = 0; k < fresh.Length; k++) made[fresh[k]] = done[k];
        if (System.Environment.GetEnvironmentVariable("BENCH_FEET_COUNT") == "1") System.Console.WriteLine(FeetEyes.Counted(whole, shown));
        var json = new StringBuilder("[");
        foreach (var key in shown) json.Append(json.Length > 1 ? "," : "").Append($"{{\"id\":\"{Name(key)}\",\"rock\":{made[key].rock},\"turf\":{made[key].turf},\"worn\":{(BrokenCliffsStep.Wears(whole, key) ? "true" : "false")}}}");
        foreach (var key in whole.Chunks.At(0))
            if (!shown.Contains(key) && Core(key) is > 0 and var core) json.Append(json.Length > 1 ? "," : "").Append($"{{\"id\":\"{Name(key)}c\",\"rock\":{core},\"turf\":0,\"core\":true}}");
        return json.Append(']').ToString();
    }

    readonly Dictionary<CliffKey, int> cores = new();

    int Core(CliffKey key)
    {
        if (cores.TryGetValue(key, out int known)) return known;
        BrokenCliffsStep.Work(island.plan, whole, key, out var c);
        if (c.core == null || c.core.tris.Length == 0) return cores[key] = 0;
        Rock(Name(key) + "c", c.core);
        return cores[key] = c.core.tris.Length;
    }

    void Rock(string name, CliffPiece.Part part)
    {
        var v = new List<float>(part.corners.Length * 11);
        foreach (var k in part.corners) v.AddRange(new[] { k.at.x, k.at.y, k.at.z, k.look.r / 255f, k.look.g / 255f, k.look.b / 255f, k.look.a / 255f, k.way.r / 255f, k.way.g / 255f, k.way.b / 255f, k.way.a / 255f });
        Bytes.Write(Path.Combine(folder, name + ".bin"), v);
        Bytes.Write(Path.Combine(folder, name + "-tris.bin"), part.tris);
    }

    public (Vector3 eye, Vector3 at) Eye(string name)
    {
        var both = name.Substring(1).Split('>');
        Vector3 Read(string one, bool stands)
        {
            if (one[0] == 'b')
            {
                var w = System.Array.ConvertAll(one.Substring(1).Split(':'), x => float.Parse(x, System.Globalization.CultureInfo.InvariantCulture));
                return things.bridge.Place(things.bridge.length * w[0], w[1], w[2]);
            }
            if (one[0] == 'w')
            {
                var w = System.Array.ConvertAll(one.Substring(1).Split(':'), x => float.Parse(x, System.Globalization.CultureInfo.InvariantCulture));
                rock.line.WayHigh(w[1], (int)w[0], out float high);
                var on = rock.line.Place(w[1], rock.solid.Kerb(w[1], (int)w[0]) + 0.95f, 0f);
                on.y = rock.TopAt(on.x, on.z, high + 1.6f) + w[2];
                return on;
            }
            if (one == "slab") return things.OnSlab(0f, 0f);
            var v = System.Array.ConvertAll(one.Split(':'), x => float.Parse(x, System.Globalization.CultureInfo.InvariantCulture));
            var p = rock.line.Place(v[0], v[1], 0f);
            if (v[0] < 0f || v[0] > rock.line.Length - 2f)
            {
                int end = v[0] < 0f ? 0 : rock.line.Length - 1;
                var s = rock.line.steps[end];
                var flat = s.at + s.down * (v[0] - end) + rock.line.Across(end) * v[1];
                p = new Vector3(flat.x, 0f, flat.y);
            }
            float water = rock.line.Water(v[0]);
            float from = v.Length > 3 ? water + v[3] : water + 3f;
            p.y = !stands ? water + v[2] : v.Length > 3 && v[3] == 0f ? v[2] : rock.TopAt(p.x, p.z, from) + v[2];
            return p;
        }
        return (Read(both[0], true), Read(both[1], false));
    }

    static string Name(CliffKey k) => $"g{k.level}_{k.x}_{k.y}_{k.z}".Replace('-', 'm');

    (int, int) Write(CliffKey key)
    {
        var piece = BrokenCliffsStep.Work(island.plan, whole, key, out var c);
        Rock(Name(key), c.rock);
        if (piece.rock.worn != null)
        {
            WornBin.Written(Path.Combine(folder, Name(key) + "w"), piece.rock);
            File.WriteAllText(Path.Combine(folder, Name(key) + "w-upto.txt"), c.rock.curtain.ToString());
        }
        if (!piece.Turfed) return (c.rock.tris.Length, 0);
        var t = new List<float>();
        foreach (var k in piece.turf ?? Array.Empty<GroundStep.Packed>()) t.AddRange(new[] { k.position.x, k.position.y, k.position.z, k.normal.x, k.normal.y, k.normal.z, k.color.r, k.color.g, k.color.b, k.color.a }.Concat(new float[12]));
        foreach (var k in piece.madeTurf ?? Array.Empty<GroundStep.PackedLooks>()) t.AddRange(new[] { k.position.x, k.position.y, k.position.z, k.normal.x, k.normal.y, k.normal.z, k.color.r, k.color.g, k.color.b, k.color.a, k.look.x, k.look.y, k.look.z, k.look.w, k.over.x, k.over.y, k.over.z, k.over.w, 0f, 0f, 0f, 0f });
        Bytes.Write(Path.Combine(folder, Name(key) + "t.bin"), t);
        Bytes.Write(Path.Combine(folder, Name(key) + "t-tris.bin"), System.Array.ConvertAll(piece.turfTris, x => (int)x));
        return (c.rock.tris.Length, piece.turfTris.Length);
    }
}
