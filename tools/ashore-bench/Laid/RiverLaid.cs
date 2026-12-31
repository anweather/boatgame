// The valley isle's river (#1756, --river) written for bench.mjs: its water, its falls, and its stones and wood as the first eye would be shown them; and the eyes that stand by it, `r<course>:<along>:<aside>:<up>`, metres down the river, the outlet, the rill or the brook (0 to 3), to the left of its middle and over the ground or the water, whichever is higher; `k<brook>:<along>:<aside>:<up>>...` the same by a brook (#1819).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

public static class BrookWhole
{
    static readonly System.Runtime.CompilerServices.ConditionalWeakTable<RaisedIsland, BrookRaisingStep.Laid> known = new();

    public static BrookRaisingStep.Laid Of(RaisedIsland island) => island.Of<BrookRaisingStep.Made>().make is { } make ? known.GetValue(island, _ => make()) : null;
}

public sealed class RiverWhole
{
    static readonly System.Runtime.CompilerServices.ConditionalWeakTable<RaisedIsland, RiverWhole> known = new();

    public readonly RiverLand land;
    public readonly RiverThings things;
    public readonly RiverMade.All all;
    public readonly IslandPlantStand.Laid[] stood;

    RiverWhole(RaisedIsland island)
    {
        var made = island.Of<RiverRaisingStep.Made>().river.Begin().Result;
        (land, things, all) = (made.land, made.things, made.Whole());
        stood = RiverRaisingStep.GrownAt(made, island.Centre).stood;
    }

    public static RiverWhole Of(RaisedIsland island) => island.Of<RiverRaisingStep.Made>().land == null ? null : known.GetValue(island, i => new RiverWhole(i));
}

public static class RiverLaid
{
    public static (Vector3, Vector3) Told(string name)
    {
        var both = name[1..].Split('>').Select(one => one.Split(':').Select(x => float.Parse(x, CultureInfo.InvariantCulture)).ToArray()).Select(v => new Vector3(v[0], v[1], v[2])).ToArray();
        return (both[0], both[1]);
    }

    public static (Vector3, Vector3) Eye(string name, BrookLand land)
    {
        Vector3 At(string one)
        {
            var v = one.TrimStart('k').Split(':').Select(x => float.Parse(x, CultureInfo.InvariantCulture)).ToArray();
            var s = land.brooks[(int)v[0]].steps[Mathf.Clamp((int)(v[1] / Brook.Every), 0, land.brooks[(int)v[0]].steps.Length - 1)];
            var p = s.at + new Vector2(-s.way.y, s.way.x) * v[2];
            return new Vector3(p.x, Mathf.Max(land.At(p).ground, s.level) + v[3], p.y);
        }
        var both = name.Split('>');
        return (At(both[0]), At(both[1]));
    }

    public static bool Is(string name) => name[0] == 'w' && name.Length > 1 && (char.IsDigit(name[1]) || name[1] == '-') || name[0] == 'r' && name.Length > 1 && char.IsDigit(name[1]);

    static (Vector3, Vector3) ByTheFall(string name, GreatFall great)
    {
        Vector3 At(string one)
        {
            var v = one.TrimStart('w').Split(':').Select(x => float.Parse(x, CultureInfo.InvariantCulture)).ToArray();
            var p = great.Out(new Vector2(v[0], v[1]));
            return new Vector3(p.x, great.fall.foot + v[2], p.y);
        }
        var both = name.Split('>');
        return (At(both[0]), At(both[1]));
    }

    public static (Vector3, Vector3) Eye(string name, RiverLand land)
    {
        if (name[0] == 'w') return ByTheFall(name, land.great);
        Vector3 At(string one)
        {
            var v = one.TrimStart('r').Split(':').Select(x => float.Parse(x, CultureInfo.InvariantCulture)).ToArray();
            var s = land.courses[(int)v[0]].At(v[1]);
            var p = s.at + new Vector2(-s.way.y, s.way.x) * v[2];
            var here = land.At(p);
            return new Vector3(p.x, Mathf.Max(here.ground, here.level > -100f ? here.level - 0.4f : 0f) + v[3], p.y);
        }
        var both = name.Split('>');
        return (At(both[0]), At(both[1]));
    }

    static int Water(string folder, string name, List<RiverWater.Piece> sheets, bool falls)
    {
        var (v, t) = (new List<float>(), new List<int>());
        foreach (var p in sheets.Where(p => p.falls == falls))
        {
            bool pools = !falls && IslandWorld.Current.TornFalls;
            int from = v.Count / (pools ? 19 : 15);
            for (int k = 0; k < p.at.Count; k++)
            {
                v.AddRange(new[] { p.at[k].x, p.at[k].y, p.at[k].z, p.run[k].x, p.run[k].y, p.run[k].z, p.run[k].w, p.more[k].x, p.more[k].y, p.more[k].z, p.more[k].w, p.way[k].x, p.way[k].y, p.way[k].z, p.way[k].w });
                if (!pools) continue;
                var pool = p.pool.Count > 0 ? p.pool[k] : Vector4.zero;
                v.AddRange(new[] { pool.x, pool.y, pool.z, pool.w });
            }
            t.AddRange(p.tris.Select(x => x + from));
        }
        Bytes.Write(Path.Combine(folder, $"river-{name}.bin"), v);
        Bytes.Write(Path.Combine(folder, $"river-{name}-tris.bin"), t);
        return t.Count;
    }

    static void Picture(string folder)
    {
        if (!IslandWorld.Current.TornFalls) return;
        var all = new List<float>();
        var mip = TornPicture.Made().Select(b => b / 255f).ToArray();
        for (int side = TornPicture.Side; side >= 1; side /= 2)
        {
            all.AddRange(mip);
            var (from, wide) = (mip, side);
            mip = new float[side * side];
            for (int k = 0; side > 1 && k < mip.Length; k++)
            {
                int x = k / 4 % (side / 2) * 2, y = k / 4 / (side / 2) * 2, c = k % 4;
                float At(int right, int down) => from[((y + down) * wide + x + right) * 4 + c];
                mip[k] = 0.25f * (At(0, 0) + At(1, 0) + At(0, 1) + At(1, 1));
            }
        }
        Bytes.Write(Path.Combine(folder, "torn.f32"), all);
    }

    public static void FallsAgain(string folder)
    {
        Picture(folder);
        var land = RiverGround.In(PlaceScene.Valley(1).made).land;
        var sheets = RiverWater.Whole(land, new RiverThings(land, new Color(0.5f, 0.5f, 0.5f)).stones);
        int water = Water(folder, "water", sheets, false), falls = Water(folder, "falls", sheets, true);
        string file = Path.Combine(folder, "scene.json"), scene = File.ReadAllText(file);
        File.Delete(file);
        File.WriteAllText(file, System.Text.RegularExpressions.Regex.Replace(scene, "\"river\":\\{\"water\":\\d+,\"falls\":\\d+", $"\"river\":{{\"water\":{water},\"falls\":{falls}"));
        foreach (var f in land.EveryFall) Console.WriteLine(FormattableString.Invariant($"fall at {f.at.x:0.0}:{f.at.y:0.0} toward {f.way.x:0.00}:{f.way.y:0.00}, {f.top:0.0} down to {f.foot:0.0}, {2f * f.half:0.0} wide"));
        Console.WriteLine($"falls of {land.EveryFall.Count()} in {falls / 3} triangles, water in {water / 3}");
    }

    static IEnumerable<RiverWater.Piece> TornOverBrooks(BrookLand land, float least) =>
        from b in land.brooks
        from k in Enumerable.Range(0, b.steps.Length)
        let s = b.steps[k]
        where s.drop > least
        select TornFall.Of(new RiverFall { lip = k, at = s.at + s.way * Brook.Every, way = s.way, top = s.level, foot = s.level - s.drop, half = s.half }, land.seed, TornFall.Peat(land.biome));

    public static string Write(string folder, RaisedIsland island, List<Vector3> eyes)
    {
        var g = RiverWhole.Of(island);
        var brooks = BrookWhole.Of(island)?.brooks;
        if (g == null && brooks == null) return null;
        Picture(folder);
        var sheets = (g?.all.water ?? new List<RiverWater.Piece>()).Concat(brooks?.water ?? new List<RiverWater.Piece>()).ToList();
        if (Environment.GetEnvironmentVariable("BENCH_BROOK_FALLS") is { } least && brooks != null) sheets.AddRange(TornOverBrooks(brooks.land, float.Parse(least, CultureInfo.InvariantCulture)));
        int water = Water(folder, "water", sheets, false), falls = Water(folder, "falls", sheets, true);
        int lake = 0;
        if (island.Of<LakeSheetStep.Made>().sheet is { } sheet)
        {
            Bytes.Write(Path.Combine(folder, "river-lake.bin"), sheet.at.SelectMany((p, k) => new[] { p.x, p.y, p.z, sheet.water[k].x, sheet.water[k].y, sheet.water[k].z, sheet.water[k].w }).ToList());
            Bytes.Write(Path.Combine(folder, "river-lake-tris.bin"), sheet.tris);
            lake = sheet.tris.Count;
        }
        var (c, tris) = (new List<float>(), new List<int>());
        void Add(RiverPieces.Piece p)
        {
            int from = c.Count / 14;
            for (int k = 0; k < p.at.Count; k++) c.AddRange(new[] { p.at[k].x, p.at[k].y, p.at[k].z, p.normal[k].x, p.normal[k].y, p.normal[k].z, p.tint[k].x, p.tint[k].y, p.tint[k].z, p.tint[k].w, p.more[k].x, p.more[k].y, p.more[k].z, p.more[k].w });
            tris.AddRange(p.tris.Select(x => x + from));
        }
        for (int step = 0; g != null && step < 40; step++) g.things.life.Step(0.1f, Vector3.one * 1e5f);
        foreach (var eye in g != null ? eyes : new List<Vector3>())
        {
            var seen = new RiverPieces.Piece();
            RiverLifeShape.Seen(seen, g.things.life, eye);
            Add(seen);
        }
        for (int level = 0; g != null && level < 3; level++)
            foreach (var p in g.all.laid[level])
                if (eyes.Min(e => { int shown = RiverThings.LevelAt(p.corner, e); return shown < 0 ? 9 : shown; }) == level) Add(p);
        foreach (var s in brooks?.stretches ?? new List<BrookMade.Stretch>())
        {
            int level = eyes.Min(e => { int shown = BrookMade.LevelAt(s.middle, e); return shown < 0 ? 9 : shown; });
            if (level < 2) Add(level == 0 ? s.near : s.far);
        }
        Bytes.Write(Path.Combine(folder, "river-things.bin"), c);
        Bytes.Write(Path.Combine(folder, "river-things-tris.bin"), tris);
        Console.WriteLine($"river: {g?.things.stones.Count ?? 0} stones, {g?.things.trunks.Count ?? 0} trunks and sticks, {g?.things.life.trout.Count ?? 0} that swim or creep; brooks: {brooks?.land.brooks.Count ?? 0}, {brooks?.land.brooks.Sum(b => b.Length) ?? 0:0} m, {brooks?.things.stones.Count ?? 0} stones, {brooks?.things.planks.Count ?? 0} planks, {brooks?.grown.Count ?? 0} plants; {tris.Count / 3} triangles of them, water {water / 3}, falls {falls / 3}");
        return $"{{\"water\":{water},\"falls\":{falls},\"lake\":{lake},\"things\":{tris.Count},\"glintLess\":{(brooks != null && g == null ? BrookRaisingStep.GlintLess : 0f).ToString(CultureInfo.InvariantCulture)}}}";
    }
}
