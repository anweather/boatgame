using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using UnityEngine;

// Packs a castle town for its page (#1824): town.json says what lies where in town.bin, whose parts are the shapes by piece of ground, how near they are seen and in which step they were built, then the heights and what the ground is laid with.
static class PagePacked
{
    public const float Unit = 0.005f;

    sealed class Batch
    {
        public int x, z, seen, step, room, quads, triangles;
        public float size;
        public readonly MemoryStream bytes = new();
    }

    public static void Write(CastleTown town, string folder, object more, bool quick)
    {
        var rock = new CastleRock(town.plan, town.mason).Lay();
        var batches = new Dictionary<(int, int, int, int, int), Batch>();
        int at = -1;
        foreach (var f in town.Faces)
        {
            at++;
            int spins = town.plan.turning.FindIndex(t => at >= t.first && at < t.last);
            Vector3 mid = (f.a + f.c) * 0.5f;
            float size = CastleWeight.Size(f.seen);
            var key = (Mathf.FloorToInt(mid.x / size), Mathf.FloorToInt(mid.z / size), (int)f.seen, spins >= 0 ? 200 + spins : (int)f.step, (int)f.room);
            if (!batches.TryGetValue(key, out var b)) batches[key] = b = new Batch { x = key.Item1, z = key.Item2, seen = key.Item3, step = key.Item4, room = key.Item5, size = size };
            Lay(b, f);
        }
        File.WriteAllText(Path.Combine(folder, "town-rooms.json"), JsonSerializer.Serialize(RoomsTold.Town(town.plan)));
        using var bin = File.Create(Path.Combine(folder, "town.bin"));
        var parts = new Dictionary<string, object>();
        void Part(string name, byte[] bytes, object told)
        {
            while (bin.Position % 4 != 0) bin.WriteByte(0);
            parts[name] = new { from = bin.Position, bytes = bytes.Length, told };
            bin.Write(bytes);
        }
        var all = new MemoryStream();
        var list = new List<object>();
        foreach (var b in batches.Values.OrderBy(b => b.seen).ThenBy(b => b.step))
        {
            list.Add(new[] { (int)(b.x * b.size), (int)(b.z * b.size), b.seen, b.step, (int)(all.Position / 64), b.quads, b.triangles, b.room });
            b.bytes.WriteTo(all);
        }
        Part("shapes", all.ToArray(), list);
        foreach (var (name, bytes, told) in RoomsTold.Parts(town)) Part(name, bytes, told);
        Part("before", Shorts(Heights(town.plan, false)), new { cell = CastleGround.Cell, wide = CastleGround.Wide, deep = CastleGround.Deep, at = new[] { CastleGround.West, CastleGround.South } });
        Part("after", Shorts(Heights(town.plan, true)), null);
        const float coarse = 8f;
        const int across = 201;
        Part("land", Shorts(from j in Enumerable.Range(0, across) from i in Enumerable.Range(0, across) select town.plan.land.High(new Vector2(CastleLand.Low + i * coarse, CastleLand.Low + j * coarse))), new { cell = coarse, wide = across, deep = across, at = new[] { CastleLand.Low, CastleLand.Low } });
        Part("holes", rock.Holes(), new { cell = CastleRock.Step, wide = CastleRock.HolesWide, deep = CastleRock.HolesDeep, at = new[] { CastleRock.HoleWest, CastleRock.HoleSouth } });
        foreach (var (name, bytes, told) in Ground.Parts(town.plan)) Part(name, bytes, told);
        var walk = new CastleWalk(town.plan, town.Faces, new Vector2(478f, -22f));
        var starts = new MemoryStream();
        var highs = new MemoryStream();
        var start = new BinaryWriter(starts);
        var high = new BinaryWriter(highs);
        int kept = 0;
        for (int cell = 0; cell < CastleWalk.Wide * CastleWalk.Deep; cell++)
        {
            start.Write(kept);
            for (int k = walk.starts[cell]; k < walk.starts[cell + 1]; k++)
                if (walk.ReachedFloor(k))
                {
                    high.Write((short)Mathf.RoundToInt(walk.floors[k] * 100f));
                    kept++;
                }
        }
        start.Write(kept);
        Part("walk", starts.ToArray(), new { cell = CastleWalk.Cell, wide = CastleWalk.Wide, deep = CastleWalk.Deep, at = new[] { CastleWalk.West, CastleWalk.South } });
        Part("walkHigh", highs.ToArray(), null);
        if (!quick) Promises.Write(town, walk, folder);
        Console.WriteLine($"{kept} of {walk.floors.Count} floors reached from the quay");
        var trees = new MemoryStream();
        var tree = new BinaryWriter(trees);
        foreach (var t in CastleTrees.Of(town.plan))
            foreach (float v in new[] { t.at.x, t.at.y, t.foot, t.high, (float)t.kind, t.step }) tree.Write(v);
        Part("trees", trees.ToArray(), null);
        foreach (var (name, bytes, told) in FolkTold.Parts(town.plan)) Part(name, bytes, told);
        foreach (var (name, bytes, told) in WoodTold.Parts()) Part(name, bytes, told);
        File.WriteAllText(Path.Combine(folder, "town.json"), JsonSerializer.Serialize(new { plan = PlanTold.Told(town.plan), parts, more, turning = town.plan.turning.Select(t => new { at = new[] { t.at.x, t.at.y, t.at.z }, axis = new[] { t.axis.x, t.axis.y, t.axis.z }, t.pace, part = (int)t.part, t.gate, t.swing, other = new[] { t.other.x, t.other.y, t.other.z }, travel = new[] { t.travel.x, t.travel.y, t.travel.z }, t.every, t.phase }), smokes = town.plan.smokes.SelectMany(p => new[] { p.x, p.y, p.z }) }));
        Console.WriteLine($"{town.Faces.Count} faces, {batches.Count} pieces, {bin.Position / 1e6:F1} MB");
    }

    static IEnumerable<float> Heights(CastlePlan plan, bool after)
    {
        for (int j = 0; j < CastleGround.Deep; j++)
            for (int i = 0; i < CastleGround.Wide; i++) yield return after ? plan.ground.At(i, j) : plan.land.High(new Vector2(CastleGround.West + i * CastleGround.Cell, CastleGround.South + j * CastleGround.Cell));
    }

    public static byte[] Shorts(IEnumerable<float> of)
    {
        var to = new MemoryStream();
        var w = new BinaryWriter(to);
        foreach (float v in of) w.Write((short)Mathf.RoundToInt(Mathf.Clamp(v, -160f, 160f) * 200f));
        return to.ToArray();
    }

    static void Lay(Batch b, CastleFace f)
    {
        var w = new BinaryWriter(b.bytes);
        void Corner(Vector3 p, Vector3 n, byte worn)
        {
            w.Write((short)Mathf.RoundToInt((p.x - b.x * b.size) / Unit));
            w.Write((short)Mathf.RoundToInt((p.y - 60f) / Unit));
            w.Write((short)Mathf.RoundToInt((p.z - b.z * b.size) / Unit));
            w.Write((byte)f.stuff);
            w.Write((byte)(f.indoors ? 1 : 0));
            w.Write((sbyte)Mathf.RoundToInt(n.x * 127f));
            w.Write((sbyte)Mathf.RoundToInt(n.y * 127f));
            w.Write((sbyte)Mathf.RoundToInt(n.z * 127f));
            w.Write((sbyte)0);
            w.Write(f.tint.r);
            w.Write(f.tint.g);
            w.Write(f.tint.b);
            w.Write(worn);
        }
        Corner(f.a, f.na, f.wa);
        Corner(f.b, f.nb, f.wb);
        Corner(f.c, f.nc, f.wc);
        Corner(f.d, f.nd, f.wd);
        b.quads++;
        b.triangles += f.triangle ? 1 : 2;
    }
}
