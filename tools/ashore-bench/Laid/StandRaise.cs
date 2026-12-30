// What an island hands over on the game's own thread once it is made (brief 572, StandWait): `ashorelaid.dll stand-raise <seed> <key,key,...> [--pieces] [--was] [switches]` says for each how many pieces its ground, rocks, broken rock, maps and stones come in, the largest that is handed over in one go, how many frames all of them take at the 2 ms a frame the game gives (FrameShare.BudgetMs) by what a megabyte costs (HandedOver.MsAMegabyte, measured on the PC), and what is still worked out on the workers meanwhile (a big island's squares, the surf's shore). What each step hands over is written down here after its RaiseInParts in unity/; with --was as it handed over before this brief. Plants drawn many at once are not counted.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static partial class StandWait
{
    const int CornerWithLooks = 72, PlainCorner = 40, RockCorner = 20;

    sealed class HandedPieces
    {
        public readonly List<(string what, long bytes)> all = new();
        public bool was;

        public void One(string what, long bytes)
        {
            if (bytes > 0) all.Add((what, bytes));
        }

        public void Map(string what, long bytes)
        {
            for (long from = 0; from < bytes; from += HandedOver.SliceBytes) One(what, Math.Min(HandedOver.SliceBytes, bytes - from));
            One(what + ", sent", bytes);
        }

        public void Cut(string what, long bytes)
        {
            for (long from = 0; from < bytes; from += HandedOver.SliceBytes) One(what, Math.Min(HandedOver.SliceBytes, bytes - from));
        }

        public void Whole(string what, long bytes)
        {
            if (was) One(what, bytes);
            else Cut(what, bytes);
        }

        public void Runs(string what, int many, IEnumerable<long> each)
        {
            int k = 0;
            foreach (var run in each.GroupBy(_ => k++ / (was ? many : 1))) One(what, run.Sum());
        }

        public void Joined(string what, float square, int corner, IEnumerable<(Vector3 lo, Vector3 hi, int corners, int tris)> pieces)
        {
            var groups = new Dictionary<(int, int), List<long>>();
            foreach (var (lo, hi, corners, _) in pieces)
            {
                var middle = (lo + hi) * 0.5f;
                var key = (Mathf.FloorToInt(middle.x / square), Mathf.FloorToInt(middle.z / square));
                if (!groups.TryGetValue(key, out var group)) groups[key] = group = new List<long>();
                group.Add((long)corners * corner);
            }
            foreach (var group in groups.Values)
            {
                if (was)
                {
                    One(what, group.Sum());
                    continue;
                }
                long handed = 0;
                foreach (long bytes in group)
                {
                    if (handed > 0 && handed + bytes > HandedOver.SliceBytes)
                    {
                        One(what, handed);
                        handed = 0;
                    }
                    handed += bytes;
                }
                One(what, handed);
            }
        }
    }

    static double Timed(Action work)
    {
        double from = Now;
        LowWork.First(work).Wait();
        return Now - from;
    }

    static HandedPieces HandedBy(RaisedIsland island, bool was, out double squares, out double levels, out double shore)
    {
        var p = new HandedPieces { was = was };
        var g = island.Of<GroundStep.Made>();
        int corner = g.points?.Looked ?? island.looks != null ? CornerWithLooks : PlainCorner;
        var made = new GroundPoints.Square[g.points?.Squares ?? 0];
        var tiles = g.tiles ?? new GroundTiles.Tile[g.points?.Tiles ?? 0];
        squares = Timed(() =>
        {
            if (g.points == null) return;
            LowWork.For(0, tiles.Length, k => tiles[k] = g.points.TileOf(k));
            LowWork.For(0, made.Length, k => made[k] = g.points.SquareOf(k));
        });
        foreach (var t in tiles)
        {
            p.One("ground, solid tile's corners", t.verts.Length * 12L);
            p.Cut("ground, solid tile's triangles", t.tris.Length * 4L);
        }
        if (g.skin != null) p.Whole("ground, the fine skin", g.skin.verts.Length * (12L + 12 + 16 + (g.skinLooks != null ? 32 : 0)) + g.skin.tris.Length * 4L);
        var drawn = g.points != null ? made.Where(s => s != null).Select(s => s.of).ToList() : g.squares;
        if (drawn == null) p.Whole("ground, all of it", island.n * (long)island.n * corner + g.tris.Length * 4L);
        else
        {
            foreach (var square in drawn)
                p.One("ground, a square", square.levels.Take(GroundStep.OwnShapes).Sum(l => l.corners.Length * (long)corner + l.tris.Length * 4L));
            p.Joined("ground, joined squares", GroundStep.JoinedSquare, corner, drawn.SelectMany(s => s.levels.Skip(GroundStep.OwnShapes).Select(l => (s.lo, s.hi, l.corners.Length, l.tris.Length))));
        }
        var rock = island.Of<BrokenCliffsStep.Made>();
        foreach (var k in rock.kept ?? Array.Empty<BrokenCliffsStep.Handed>())
        {
            p.One("broken rock, a piece", k.rock.Bytes + (k.Turfed ? k.turfTris.Length * 2L + (k.madeTurf?.Length ?? 0) * 72L : 0L));
            if (!k.core.Empty) p.One("broken rock, its inside", k.core.Bytes);
        }
        if (rock.kept != null) p.Joined("broken rock, joined", BrokenCliffsStep.JoinedSquare, RockCorner, rock.kept.Select(k => (k.lo, k.hi, k.rock.corners?.Length ?? 0, 0)));
        var rocks = island.Of<RocksStep.Made>();
        levels = 0.0;
        if (rocks.rocks.rocks.Count > 0)
        {
            levels = Timed(() => RocksStep.Whole(island));
            p.Whole("rocks, the one that is stood on", rocks.rocks.verts.Length * (was ? 72L : 12L) + rocks.rocks.tris.Length * 4L);
            p.Runs("rocks, a square", 8, rocks.cut.Select(cut => cut.levels.Take(RocksStep.OwnShapes).Sum(l => l.verts.Length * 72L + l.tris.Length * 4L)));
            p.Joined("rocks, joined squares", RocksStep.JoinedSquare, 72, rocks.cut.SelectMany(c => c.levels.Skip(RocksStep.OwnShapes).Select(l => (c.square.lo, c.square.hi, l.verts.Length, 0))));
            p.One("rocks, far", (rocks.rocks.farVerts?.Length ?? 0) * 72L + (rocks.rocks.farTris?.Length ?? 0) * 4L);
        }
        p.Runs("a path's stones", 12, (island.Of<PathStonesStep.Made>().pieces ?? new List<PathStonesStep.Piece>()).Select(stone => stone.levels.Sum(l => l.verts.Length * 40L + l.tris.Length * 4L)));
        long points = island.n * (long)island.n;
        p.Map("the ground's layers", points * 4);
        if (island.shade != null) p.Map("the trees' shade", island.shade.rg.Length);
        if (island.Of<GroundLookStep.Made>().pathNear is { } path) p.Map("near the paths", path.cells.Length * (long)System.Runtime.InteropServices.Marshal.SizeOf(path.cells[0]));
        p.Map("the sea's bed", points * 16);
        p.Map("the shore's way", points * 16);
        p.Cut("the sea's bed, for the surf", points * 32);
        p.One("ground, far, a list", g.farVerts.Length * 16L);
        p.One("ground, far, a list", g.farVerts.Length * 16L);
        p.One("ground, far, a list", g.farVerts.Length * 16L);
        p.One("ground, far, a list", g.farVerts.Length * 12L);
        p.One("ground, far, a list", g.farVerts.Length * 12L);
        p.Cut("ground, far, triangles", g.farTris.Length * 4L);
        shore = Timed(() => ShoreField.Make(BrokenCliffsStep.Shoals(island), island.n, island.step, island.plan.reefAt > 0f || island.plan.laid is { Reefed: true }));
        return p;
    }

    public static int Raised(int seed, string[] keys, bool pieces, bool was)
    {
        AsTheGame();
        Warmed(seed);
        Console.WriteLine("| island | points across | pieces | MB | frames at 2 ms | the largest at once | ms of it | pieces over 2 ms | the squares, on the workers, s | the rocks' | the surf's shore |\n|---|---|---|---|---|---|---|---|---|---|---|");
        foreach (string key in keys)
        {
            var (island, _) = MadeOnce(seed, int.Parse(key));
            var p = HandedBy(island, was, out double squares, out double levels, out double shore);
            RaisingStep.TakeAllBack(island);
            long sum = p.all.Sum(x => x.bytes);
            var (what, most) = p.all.OrderByDescending(x => x.bytes).First();
            Console.WriteLine($"| {key} | {island.n} | {p.all.Count} | {sum / 1048576.0:0.0} | {Frames(p)} | {what} | {HandedOver.Ms(most):0.0} | {p.all.Count(x => HandedOver.Ms(x.bytes) > HandedOver.MostMs)} | {squares:0.00} | {levels:0.00} | {shore:0.00} |");
            if (!pieces) continue;
            foreach (var kind in p.all.GroupBy(x => x.what).OrderByDescending(k => k.Max(x => x.bytes))) Console.WriteLine($"  {kind.Key}: {kind.Count()}, {kind.Sum(x => x.bytes) / 1048576.0:0.00} MB, the largest {kind.Max(x => x.bytes) / 1048576.0:0.00} MB, {HandedOver.Ms(kind.Max(x => x.bytes)):0.0} ms");
        }
        return 0;
    }

    static int Frames(HandedPieces p)
    {
        int frames = 0;
        double spent = double.MaxValue;
        foreach (var (_, bytes) in p.all)
        {
            if (spent >= FrameShare.BudgetMs) (frames, spent) = (frames + 1, 0.0);
            spent += HandedOver.Ms(bytes);
        }
        return frames;
    }
}
