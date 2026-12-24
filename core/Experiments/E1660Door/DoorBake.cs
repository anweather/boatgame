// The making of the whole ring (#1660), a square of it at a time: every square cuts the same tree of rock (its cuts go by their path, so two squares agree on every block they share), lets its own falls go in four turns so no two neighbours fall at once, and hands on which blocks are gone; then the heaps at the foot are laid from all the falls, and each square is skinned and its last falls' stones settled. What each step gives is kept in a folder, for a look at the next.
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

public struct LooseStone
{
    public Vector3 at;
    public float volume;
    public int winter, key;
}

public sealed class DoorPiece
{
    public Vector3[] at;
    public int[] tris;
    public byte[] look;
    public List<RockPiece> stones = new();
}

public sealed class DoorBake
{
    public const float Tile = 96f, Margin = 24f;
    public const int Seed = 1660, Winters = 40, Fresh = 220;
    static readonly Vector3 lo = new(-640f, -24f, -640f), hi = new(640f, 360f, 640f);

    public readonly DoorField field;
    public readonly ColumnStand? stand;
    readonly float[] lip;
    readonly ConcurrentDictionary<ulong, byte> gone = new();
    readonly ConcurrentBag<(Vector3 at, float volume)> fell = new();
    readonly ConcurrentBag<LooseStone> loose = new();
    public DoorHeaps heaps;
    DoorHold hold;
    public Action<string> says = _ => { };

    public DoorBake(DoorField field, ColumnStand? stand)
    {
        this.field = field;
        this.stand = stand;
        lip = field.big.Rims();
    }

    public IEnumerable<(int i, int j)> Tiles()
    {
        for (int j = -6; j < 6; j++)
            for (int i = -6; i < 6; i++)
                if (Any(i, j)) yield return (i, j);
    }

    bool Any(int i, int j)
    {
        for (float z = j * Tile - 8f; z <= (j + 1) * Tile + 8f; z += 4f)
            for (float x = i * Tile - 8f; x <= (i + 1) * Tile + 8f; x += 4f)
                if (field.big.Rocky(x, z) > -8f) return true;
        return false;
    }

    float Lip(Vector3 p) => DoorBig.Of(lip, p.x, p.z);

    static bool Seaway(Vector3 p, float more) => p.x < 60f && Mathf.Abs(p.z - DoorIsland.DoorNorth) < DoorIsland.HalfWide * 1.1f + more;

    bool Spared(Vector3 p)
    {
        if (p.y < 0.5f || field.big.Rocky(p.x, p.z) < 6f) return true;
        if (field.big.Kept(p.x, p.z) < 7f && p.y > field.big.Height(p.x, p.z) - 16f) return true;
        if (p.x < -210f && p.x > -440f && Mathf.Abs(p.z - DoorIsland.DoorNorth) < 58f && p.y < 116f) return true;
        return DoorBig.FanAt(new Vector2(p.x, p.z)) is var fan && p.y < fan + 2f && p.y > fan - 30f && fan > -14f;
    }

    RockTree Cut(int i, int j)
    {
        float cx = (i + 0.5f) * Tile, cz = (j + 0.5f) * Tile;
        return new RockTree(RockKind.Basalt, Seed, lo, hi, 0f, field.Old, (p, round) => Mathf.Abs(p.x - cx) < Tile * 0.5f + Margin + round && Mathf.Abs(p.z - cz) < Tile * 0.5f + Margin + round && field.big.Rocky(p.x, p.z) > -14f - round);
    }

    float Uneven(Vector3 p) => Mathf.Clamp01(field.big.Rocky(p.x, p.z) / 9f) * Mathf.Clamp01((field.big.Kept(p.x, p.z) - 1f) / 10f + (p.y < field.big.Height(p.x, p.z) - 14f ? 1f : 0f)) * Mathf.Clamp01(0.7f + 1.7f * Shaping.Rough(new Vector2(p.x + 0.7f * p.z, p.y * 1.3f), 46f, 2, 96));

    bool[] Before(RockTree tree)
    {
        var g = new bool[tree.leaves.Count];
        for (int l = 0; l < g.Length; l++) g[l] = gone.ContainsKey(tree.paths[l]);
        return g;
    }

    void Fall(int i, int j)
    {
        var tree = Cut(i, j);
        bool Mine(Vector3 p) => p.x >= i * Tile && p.x < (i + 1) * Tile && p.z >= j * Tile && p.z < (j + 1) * Tile;
        var falls = new RockFalls(tree, field.Old, p => !Mine(p) || Spared(p), Lip, 0.5f, Before(tree), true);
        float whole = 0f;
        for (int l = 0; l < falls.rock.Length; l++)
            if (falls.rock[l] > 0f && tree.Block(l).Corners()[0] is var c && Mine(c) && !Spared(c)) whole += falls.rock[l];
        if (whole < 50f) return;
        falls.Winters(1, Winters, w => 0.024f * w, 0.27f, whole);
        int recent = falls.falls.Count;
        for (float sum = 0f; recent > 0 && sum < 0.015f * whole; recent--) sum += falls.falls[recent - 1].volume;
        var was = new bool[tree.leaves.Count];
        var broken = new RockBreaking(tree, field.Old, was, 0.5f);
        for (int f = 0; f < falls.falls.Count; f++)
        {
            var one = falls.falls[f];
            fell.Add((one.middle, one.volume));
            if (f >= recent) broken.Fall(one);
            var n = tree.nodes[one.node];
            byte order = (byte)(1 + 254L * f / falls.falls.Count);
            for (int l = n.from; l < n.to; l++)
                if (!was[l] && falls.gone[l] && falls.wentAt[l] > 0)
                {
                    was[l] = true;
                    gone[tree.paths[l]] = order;
                }
        }
        int key = 0;
        foreach (var p in broken.pieces) loose.Add(new LooseStone { at = p.at, volume = p.volume, winter = Winters, key = ((i + 6) * 12 + j + 6) * 200000 + key++ });
    }

    public void Falls(string kept, ICollection<(int i, int j)> tiles, Action<string> say)
    {
        if (!File.Exists(kept))
        {
            for (int turn = 0; turn < 4; turn++)
            {
                var now = tiles.Where(t => ((t.i & 1) + 2 * (t.j & 1)) == turn).ToList();
                Parallel.ForEach(Partitioner.Create(now, EnumerablePartitionerOptions.NoBuffering), new ParallelOptions { MaxDegreeOfParallelism = 4 }, t =>
                {
                    Fall(t.i, t.j);
                    if (Environment.GetEnvironmentVariable("DOOR_SAY") != null) say($"  square {t.i},{t.j}");
                });
                say($"falls, turn {turn + 1} of 4: {fell.Count} so far, {gone.Count} blocks gone");
            }
            using var w = new BinaryWriter(File.Create(kept));
            w.Write(gone.Count);
            foreach (var g in gone.OrderBy(g => g.Key))
            {
                w.Write(g.Key);
                w.Write(g.Value);
            }
            w.Write(fell.Count);
            foreach (var (at, volume) in fell.OrderBy(f => f.at.x).ThenBy(f => f.at.z).ThenBy(f => f.at.y))
            {
                w.Write(at.x);
                w.Write(at.y);
                w.Write(at.z);
                w.Write(volume);
            }
            w.Write(loose.Count);
            foreach (var s in loose.OrderBy(s => s.key))
            {
                w.Write(s.at.x);
                w.Write(s.at.y);
                w.Write(s.at.z);
                w.Write(s.volume);
                w.Write(s.winter);
                w.Write(s.key);
            }
        }
        gone.Clear();
        fell.Clear();
        loose.Clear();
        using var r = new BinaryReader(new MemoryStream(File.ReadAllBytes(kept)));
        for (int k = r.ReadInt32(); k > 0; k--) gone[r.ReadUInt64()] = r.ReadByte();
        var all = new List<(Vector3, float)>();
        for (int k = r.ReadInt32(); k > 0; k--) all.Add((new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle()), r.ReadSingle()));
        for (int k = r.ReadInt32(); k > 0; k--) loose.Add(new LooseStone { at = new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle()), volume = r.ReadSingle(), winter = r.ReadInt32(), key = r.ReadInt32() });
        heaps = new DoorHeaps(field.big, all);
        say($"{all.Count} falls, {all.Sum(f => f.Item2):0} m3, {gone.Count} blocks gone, {loose.Count} loose stones");
    }

    public void Hold(string kept, IReadOnlyList<(int i, int j)> tiles, Action<string> say)
    {
        hold = new DoorHold(this, tiles, kept, say);
        Drop();
    }

    public DoorHold Holding => hold;

    public bool LetGo(ulong path) => gone.TryAdd(path, 252);

    void Drop()
    {
        int key = 60000000;
        foreach (var (at, volume) in hold.fell)
        {
            float left = Mathf.Min(volume, MostFallen);
            for (int k = 0; k < MostParts && left > 0.45f; k++, key++)
            {
                float own = Mathf.Min(left, Greatest) * (0.3f + 0.35f * Seeded.Unit(Seed, 17130, key));
                float wide = 0.4f * Mathf.Pow(volume, 0.3333f);
                loose.Add(new LooseStone { at = at + new Vector3(Seeded.Unit(Seed, 17131, key) - 0.5f, Seeded.Unit(Seed, 17132, key) - 0.5f, Seeded.Unit(Seed, 17133, key) - 0.5f) * (2f * wide), volume = own, winter = Winters, key = key });
                left -= own;
            }
        }
    }

    const float MostFallen = 160f, Greatest = 45f;
    const int MostParts = 5;

    public bool MayLie(RockPiece p, Vector3 at) => !Seaway(at, p.round) && field.big.Kept(at.x, at.z) >= p.round + 1f;

    public DoorBody Body(int i, int j)
    {
        var tree = Cut(i, j);
        var g = new bool[tree.leaves.Count];
        var went = new int[g.Length];
        for (int l = 0; l < g.Length; l++)
            if (gone.TryGetValue(tree.paths[l], out byte at)) (g[l], went[l]) = (true, at);
        return new DoorBody(field, tree, new WornRock(tree, field.Old, 2.6f, 0.85f, Uneven), g, went, heaps, stand, hold);
    }

    public DoorPiece Kept(string folder, int i, int j, float step, bool stones)
    {
        string path = Path.Combine(folder, $"skin-{stand?.ToString() ?? "Blocks"}-{step.ToString(System.Globalization.CultureInfo.InvariantCulture)}-{(stones ? 1 : 0)}-{i}-{j}.bin");
        if (!File.Exists(path))
        {
            var made = Skin(i, j, step, stones);
            using var w = new BinaryWriter(File.Create(path + ".part"));
            w.Write(made.at.Length);
            w.Write(System.Runtime.InteropServices.MemoryMarshal.AsBytes(made.at.AsSpan()));
            w.Write(made.look.Length);
            w.Write(System.Runtime.InteropServices.MemoryMarshal.AsBytes(made.tris.AsSpan()));
            w.Write(made.look);
            w.Write(made.stones.Count);
            foreach (var p in made.stones)
            {
                foreach (float v in new[] { p.at.x, p.at.y, p.at.z, p.turn.x, p.turn.y, p.turn.z, p.turn.w, p.volume }) w.Write(v);
                w.Write(p.leaf);
                w.Write(p.winter);
            }
            w.Close();
            File.Move(path + ".part", path, true);
        }
        using var r = new BinaryReader(new MemoryStream(File.ReadAllBytes(path)));
        var piece = new DoorPiece { at = new Vector3[r.ReadInt32()] };
        r.Read(System.Runtime.InteropServices.MemoryMarshal.AsBytes(piece.at.AsSpan()));
        piece.look = new byte[r.ReadInt32()];
        piece.tris = new int[piece.look.Length * 3];
        r.Read(System.Runtime.InteropServices.MemoryMarshal.AsBytes(piece.tris.AsSpan()));
        r.Read(piece.look);
        for (int k = r.ReadInt32(); k > 0; k--)
        {
            Vector3 at = new(r.ReadSingle(), r.ReadSingle(), r.ReadSingle());
            Quaternion turn = new(r.ReadSingle(), r.ReadSingle(), r.ReadSingle(), r.ReadSingle());
            float volume = r.ReadSingle();
            var p = DoorStones.Of(r.ReadInt32(), volume);
            (p.at, p.turn, p.winter) = (at, turn, r.ReadInt32());
            p.Stand();
            piece.stones.Add(p);
        }
        return piece;
    }

    public DoorPiece Skin(int i, int j, float step, bool stones)
    {
        var body = Body(i, j);
        says($"  {i},{j} cut");
        float x0 = i * Tile, z0 = j * Tile, more = 8f * step;
        Vector3 from = new(x0 - more, -16f, z0 - more), to = new(x0 + Tile + more, 352f, z0 + Tile + more);
        var skin = new RockSkin(body).Made(from, to, step, p => p.x >= x0 && p.x < x0 + Tile && p.z >= z0 && p.z < z0 + Tile);
        says($"  {i},{j} skinned, {skin.tris.Count / 3} faces");
        var used = new int[skin.at.Count];
        var at = new List<Vector3>();
        var piece = new DoorPiece { tris = new int[skin.tris.Count], look = new byte[skin.tris.Count / 3] };
        for (int k = 0; k < skin.tris.Count; k++)
        {
            int v = skin.tris[k];
            if (used[v] == 0)
            {
                at.Add(skin.at[v]);
                used[v] = at.Count;
            }
            piece.tris[k] = used[v] - 1;
        }
        piece.at = at.ToArray();
        Parallel.For(0, piece.look.Length, t =>
        {
            Vector3 a = piece.at[piece.tris[3 * t]], b = piece.at[piece.tris[3 * t + 1]], c = piece.at[piece.tris[3 * t + 2]];
            piece.look[t] = body.Look((a + b + c) / 3f, Vector3.Cross(b - a, c - a).normalized);
        });
        says($"  {i},{j} looked");
        if (stones) piece.stones = Settled(i, j, body);
        says($"  {i},{j} settled {piece.stones.Count}");
        return piece;
    }

    public List<RockPiece> Strewn(IEnumerable<(int i, int j)> tiles, int round)
    {
        const int Each = 400;
        var some = new List<RockPiece>();
        foreach (var (i, j) in tiles)
            for (int k = round * Each; k < (round + 1) * Each; k++)
            {
                var at = new Vector2((i + Shaping.Unit(k, i + 50, 1701)) * Tile, (j + Shaping.Unit(k, j + 50, 1702)) * Tile);
                float level = heaps.Level(new Vector3(at.x, 99f, at.y));
                if (level < -4f || Shaping.Unit(k, i + 13 * j, 1703) > 0.55f) continue;
                float u = Shaping.Unit(k, i - 7 * j, 1704), low = Mathf.Clamp01(1f - level / 30f);
                int key = 50000000 + ((i + 6) * 12 + j + 6) * 20000 + k, shape = DoorStones.Shape(key);
                float U(int what) => Seeded.Unit(Seed, 17100 + what, key);
                var p = DoorStones.Of(shape, 0.15f + (1.5f + 16f * low) * u * u * u * u);
                (p.leaf, p.winter, p.at) = (shape, 30, new Vector3(at.x, level + 0.4f * p.round, at.y));
                p.turn = Quaternion.AngleAxis(360f * U(2), new Vector3(U(3) - 0.5f, U(4) - 0.5f, U(5) - 0.5f).normalized);
                some.Add(p);
            }
        return some;
    }

    List<RockPiece> Settled(int i, int j, DoorBody body)
    {
        float x0 = i * Tile, z0 = j * Tile;
        bool Mine(Vector3 p) => p.x >= x0 && p.x < x0 + Tile && p.z >= z0 && p.z < z0 + Tile;
        var some = loose.Where(s => Mine(s.at) && s.volume > 0.45f).OrderBy(s => s.key >= 60000000 ? 0f : Seeded.Unit(Seed, 17120, s.key) / Mathf.Pow(s.volume, 0.3f)).Take(Fresh).OrderBy(s => s.winter).ThenBy(s => s.at.y).ThenBy(s => s.key).ToList();
        if (some.Count == 0) return new List<RockPiece>();
        float top = Mathf.Min(350f, some.Max(s => s.at.y) + 8f);
        Vector3 a = new(x0 - 30f, -16f, z0 - 30f), b = new(x0 + Tile + 30f, top, z0 + Tile + 30f);
        var skin = new RockSkin(body);
        var settle = new RockSettling(skin, new RockClearance(a, b, body.Solid), RockKind.Basalt.rubs, 0f);
        says($"  {i},{j} cleared");
        foreach (var s in some)
        {
            float U(int what) => Seeded.Unit(Seed, 17100 + what, s.key);
            var shape = DoorStones.Shape(s.key);
            var p = DoorStones.Of(shape, s.volume);
            p.leaf = shape;
            p.winter = s.winter;
            p.at = s.at;
            var way = field.Out(s.at, 3f);
            way = new Vector3(way.x, 0f, way.z).normalized;
            for (int k = 0; k < 30 && field.Old(p.at) < p.round * 0.8f; k++) p.at += way * 0.6f + Vector3.up * 0.1f;
            settle.Drop(p, way * (0.8f + 3.2f * U(0)) + new Vector3(U(1) - 0.5f, 0f, U(6) - 0.5f) * 2f, new Vector3(U(2) - 0.5f, U(3) - 0.5f, U(4) - 0.5f) * (2.4f / Mathf.Max(0.6f, p.round)), way, U(5) < 0.12f ? 999f : Mathf.Max(8f, heaps.Level(p.at) + 6f));
        }
        settle.lying.RemoveAll(p => p.at.y < -7f || p.at.x < a.x + 2f || p.at.x > b.x - 2f || p.at.z < a.z + 2f || p.at.z > b.z - 2f || Seaway(p.at, p.round) || field.big.Kept(p.at.x, p.at.z) < p.round + 1f);
        return settle.lying;
    }
}
