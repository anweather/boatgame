// The valley isle's river (#1756, --river) written for bench.mjs: its water, its falls, and its stones and wood as the first eye would be shown them; and the eyes that stand by it, `r<course>:<along>:<aside>:<up>`, metres down the river, the outlet, the rill or the brook (0 to 3), to the left of its middle and over the ground or the water, whichever is higher.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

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
    public static bool Is(string name) => name[0] == 'r' && name.Length > 1 && char.IsDigit(name[1]);

    public static (Vector3, Vector3) Eye(string name, RiverLand land)
    {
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

    public static string Write(string folder, RaisedIsland island, List<Vector3> eyes)
    {
        if (RiverWhole.Of(island) is not { } g) return null;
        int Water(string name, bool falls)
        {
            var (v, t) = (new List<float>(), new List<int>());
            foreach (var p in g.all.water.Where(p => p.falls == falls))
            {
                int from = v.Count / 15;
                for (int k = 0; k < p.at.Count; k++) v.AddRange(new[] { p.at[k].x, p.at[k].y, p.at[k].z, p.run[k].x, p.run[k].y, p.run[k].z, p.run[k].w, p.more[k].x, p.more[k].y, p.more[k].z, p.more[k].w, p.way[k].x, p.way[k].y, p.way[k].z, p.way[k].w });
                t.AddRange(p.tris.Select(x => x + from));
            }
            Bytes.Write(Path.Combine(folder, $"river-{name}.bin"), v);
            Bytes.Write(Path.Combine(folder, $"river-{name}-tris.bin"), t);
            return t.Count;
        }
        int water = Water("water", false), falls = Water("falls", true);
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
        for (int step = 0; step < 40; step++) g.things.life.Step(0.1f, Vector3.one * 1e5f);
        foreach (var eye in eyes)
        {
            var seen = new RiverPieces.Piece();
            RiverLifeShape.Seen(seen, g.things.life, eye);
            Add(seen);
        }
        for (int level = 0; level < 3; level++)
            foreach (var p in g.all.laid[level])
            {
                if (eyes.Min(e => { int shown = RiverThings.LevelAt(p.corner, e); return shown < 0 ? 9 : shown; }) != level) continue;
                Add(p);
            }
        Bytes.Write(Path.Combine(folder, "river-things.bin"), c);
        Bytes.Write(Path.Combine(folder, "river-things-tris.bin"), tris);
        Console.WriteLine($"river: {g.things.stones.Count} stones, {g.things.trunks.Count} trunks and sticks, {g.things.life.trout.Count} that swim or creep, {tris.Count / 3} triangles of them, water {water / 3}, falls {falls / 3}");
        return $"{{\"water\":{water},\"falls\":{falls},\"lake\":{lake},\"things\":{tris.Count}}}";
    }
}
