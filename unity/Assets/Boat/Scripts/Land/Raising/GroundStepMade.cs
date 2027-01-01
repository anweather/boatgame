using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

// An island's ground worked out off the main thread (T79), the half the core holds: its heights, vertices, normals and colours on the plan's grid, the holes the fine ground and the cut rock take, the solid tiles, the ground's layers and the far grid; packing the vertices as the mesh holds them and raising it are GroundStep.cs.
public sealed partial class GroundStep : RaisingStep
{
    public sealed partial class Made
    {
        public int[] tris, farTris;
        public Packed[] packed;
        public PackedLooks[] packedLooks;
        public Vector3[] farVerts, farNormals;
        public Color[] farColors;
        public Vector4[] farLooks, farOvers;
        public GroundTiles.Tile[] tiles;
        public List<LandLevels> squares;
        public FineGround skin;
        public UnderfootCells cells;
        public FineSquare[] skinSquares;
        internal UnderfootBare bare;
        public GroundPoints points { get; set; }
        public Vector4[] skinLooks, skinOvers;

        public void SkinHandedOver()
        {
            (skinLooks, skinOvers, skinSquares) = (null, null, null);
            skin?.LetEarthGo();
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct Packed
    {
        public Vector3 position, normal;
        public Color color;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct PackedLooks
    {
        public Vector3 position, normal;
        public Color color;
        public Vector4 look, over;
    }

    public const int OwnShapes = 2;
    public const float JoinedSquare = 768f;

    public override int MakeOrder => 0;
    public override int RaiseOrder => 0;

    static partial void PackForTheMesh(RaisedIsland island, Made g, System.Func<int, int, bool> hole);

    static void HomeRows(RaisedIsland island, System.Action<int> row)
    {
        var plan = island.plan;
        int n = island.n;
        if (!WorkKept.On || plan.Grown == null)
        {
            GridRows.Each(n, row);
            return;
        }
        string print = WorkKept.Print("home's ground", plan).Said();
        float[] heights = null;
        Vector2[] looks = null;
        if (WorkKept.Read(print, r => (heights, looks, plan.Grown.LandShare) = (r.Take<float>(), r.Take<Vector2>(), r.ReadSingle())) && looks.Length == n * n)
        {
            island.heights = heights;
            GridRows.Each(n, j =>
            {
                for (int k = j * n; k < (j + 1) * n; k++)
                {
                    island.verts[k] = new Vector3(-plan.half + (k - j * n) * island.step, heights[k], -plan.half + j * island.step);
                    island.colors[k] = new Color(looks[k].x, looks[k].y, 0f, 1f);
                }
            });
            return;
        }
        GridRows.Each(n, row);
        (heights, looks) = (island.heights, System.Array.ConvertAll(island.colors, c => new Vector2(c.r, c.g)));
        WorkKept.Write(print, w =>
        {
            w.Put(heights);
            w.Put(looks);
            w.Write(plan.Grown.LandShare);
        });
    }

    public override void Make(RaisedIsland island)
    {
        var plan = island.plan;
        int n = plan.GridPoints(out float step);
        island.n = n;
        island.step = step;
        island.heights = new float[n * n];
        if (Big(plan) && (GroundTiles.Across(n) > 1 || plan.made is not ICutGround { Openings: { Count: > 0 } }))
        {
            MakeBig(island);
            return;
        }
        island.verts = new Vector3[n * n];
        island.normals = new Vector3[n * n];
        island.colors = new Color[n * n];
        var made = plan.made;
        System.Func<IslandPlan, List<FineArea>> areasOf = WorkedOf(plan) is { } worked ? p => worked.Fine(p.centre) : IslandPlan.FineAreasOf;
        var laying = areasOf == null ? null : LowWork.Run(() => areasOf(plan));
        BrokenCliffsStep.Ahead(island);
        island.looks = made != null ? new Vector4[n * n] : null;
        island.overs = made != null ? new Vector4[n * n] : null;
        void Row(int j)
        {
            for (int i = 0; i < n; i++)
            {
                var local = new Vector2(-plan.half + i * step, -plan.half + j * step);
                float h = plan.Shape(plan.centre + local, out float coral, out float rock, out _);
                island.heights[j * n + i] = h;
                island.verts[j * n + i] = new Vector3(local.x, h, local.y);
                island.colors[j * n + i] = new Color(coral, rock, 0f, 1f);
                if (made == null) continue;
                island.looks[j * n + i] = MadeLooks.Drawn(made, local, out bool water, out island.overs[j * n + i]);
                if (water) island.colors[j * n + i].a = 0f;
            }
        }
        if (made == null) HomeRows(island, Row);
        else GridRows.Each(n, Row);
        BrokenCliffsStep.Under(island);
        BrokenCliffsStep.Begin(island);
        var layers = LowWork.Run(() => GroundLayers.Make(island.heights, n, step, plan.half, GroundLayers.WeatherFrom(island.worldSeed), plan.seed, plan.AnchorShift, GrownGroundLook.WetOf(plan)));
        GridRows.Each(n, j =>
        {
            for (int i = 0; i < n; i++) island.normals[j * n + i] = GrassPlan.GroundNormal(island.heights, n, step, i, j);
        });
        var g = island.Of<Made>();
        var areas = laying?.Result;
        if (!BrokenCliffsStep.On && IsleFileGround.WornUnder(made) is { } worn) (areas ??= new List<FineArea>()).AddRange(worn.Scarps(plan.centre, step));
        var cliffHole = CliffsStep.Hole(island);
        var brokenHole = cliffHole == null ? BrokenCliffsStep.Hole(island) : null;
        SkinOffTheRock.GivesWay(areas, WorkedOf(plan), plan, step, island.Of<BrokenCliffsStep.Made>().rock);
        areas = PathStepsStep.Plan(island, areas);
        var (truth, rocks, sill) = RiversOffTheRock.Laid(island, areas);
        g.skin = areas != null && areas.Count > 0 ? FineGround.Of(areas, island.heights, k => island.colors[k], n, step, plan.half, plan.centre, PathStepsStep.Truth(island, truth), WorkedOf(plan)?.Edges, rocks, sill) : null;
        if (g.skin != null && !g.skin.Any) g.skin = null;
        PathStepsStep.Sink(island, g.skin);
        if (UnderfootLook.On && made == null) g.bare = UnderfootBare.Of(plan, GroundLookStep.Worked(island).Any);
        var streamed = GravelFine.CellsOf(island.Of<UnderfootStep.Made>().gravel = UnderfootLook.On ? GravelFine.On(made, island.heights, n, step, plan.half) : null);
        if (g.skin != null) g.skinSquares = FineSquare.Of(g.skin.Drawn, g.skin.tris, UnderfootLook.On, g.bare?.Among(g.skin.verts, g.skin.normals, g.skin.colors), streamed);
        if (made != null) SkinLooked(g, made);
        island.fine = g.skin;
        System.Func<int, int, bool> fineHole = g.skin == null ? null : g.skin.Holds;
        cliffHole ??= brokenHole;
        System.Func<int, int, bool> hole = cliffHole == null ? fineHole : fineHole == null ? cliffHole : (i, j) => fineHole(i, j) || cliffHole(i, j);
        if (GroundOpeningsStep.Hole(island) is { } opened) hole = hole is { } others ? (i, j) => others(i, j) || opened(i, j) : opened;
        island.colorBytes = new Color32[n * n];
        for (int k = 0; k < n * n; k++) island.colorBytes[k] = island.colors[k];
        g.tris = GroundTiles.Grid(n, n, hole);
        g.tiles = GroundTiles.Across(n) > 1 ? GroundTiles.Cut(island.verts, n, hole) : null;
        g.squares = g.tiles != null ? Squares(island, hole) : null;
        if (UnderfootLook.On && g.squares == null) g.cells = UnderfootCells.Sort(island.verts, g.tris, g.bare?.Among(island.verts, island.normals, island.colors), streamed);
        PackForTheMesh(island, g, hole);
        island.layers = layers.Result;
        Far(island, g, new GroundPoints(island, null), brokenHole);
    }

    public static void StonesStand(RaisedIsland island, StoneFeet stones)
    {
        var g = island.Of<Made>();
        if (g.bare == null || stones == null || stones.feet.Count == 0) return;
        g.bare = g.bare.ButBeside(FootMap.Beside(stones));
        var streamed = GravelFine.CellsOf(island.Of<UnderfootStep.Made>().gravel);
        if (g.skinSquares != null) g.skinSquares = FineSquare.Of(g.skin.Drawn, g.skin.tris, UnderfootLook.On, g.bare.Among(g.skin.verts, g.skin.normals, g.skin.colors), streamed);
        if (g.cells != null) g.cells = UnderfootCells.Sort(island.verts, g.tris, g.bare.Among(island.verts, island.normals, island.colors), streamed);
        TilesAgain(island, g);
    }

    static partial void TilesAgain(RaisedIsland island, Made g);

    static IWorkedLand WorkedOf(IslandPlan plan) => plan.made as BrookGround ?? plan.made as RiverGround as IWorkedLand ?? plan.made as LedgesGround ?? plan.laid as IWorkedLand ?? plan.made as IWorkedLand;

    public static bool Big(IslandPlan plan) => plan.planted is { bySquares: true };

    static void MakeBig(RaisedIsland island)
    {
        var plan = island.plan;
        int n = island.n;
        float step = island.step;
        island.colorBytes = new Color32[n * n];
        var laying = WorkedOf(plan) is { } worked ? worked.Fine(plan.centre) : IslandPlan.FineAreasOf?.Invoke(plan);
        BrokenCliffsStep.Ahead(island);
        if (!GroundKept.Points(island.Kept, n, ref island.heights, ref island.colorBytes)) GridRows.Each(n, j =>
        {
            for (int k = j * n; k < (j + 1) * n; k++)
            {
                var local = new Vector2(-plan.half + k % n * step, -plan.half + j * step);
                island.heights[k] = plan.Shape(plan.centre + local, out float coral, out float rock, out _);
                bool water = false;
                if (plan.made != null) MadeLooks.Drawn(plan.made, local, out water, out _);
                island.colorBytes[k] = new Color(coral, rock, 0f, water ? 0f : 1f);
            }
        });
        BrokenCliffsStep.Begin(island);
        var layers = LowWork.Run(() => GroundKept.Layers(island.Kept, () => GroundLayers.Make(island.heights, n, step, plan.half, GroundLayers.WeatherFrom(island.worldSeed), plan.seed, plan.AnchorShift, GrownGroundLook.WetOf(plan))));
        var g = island.Of<Made>();
        var bare = new GroundPoints(island, null);
        var brokenHole = BrokenCliffsStep.Hole(island);
        SkinOffTheRock.GivesWay(laying, WorkedOf(plan), plan, step, island.Of<BrokenCliffsStep.Made>().rock);
        laying = PathStepsStep.Plan(island, laying);
        var (truth, rocks, sill) = RiversOffTheRock.Laid(island, laying);
        g.skin = laying != null && laying.Count > 0 ? FineGround.Of(laying, island.heights, FineGround.AskedOnce(bare.ColourAt), n, step, plan.half, plan.centre, PathStepsStep.Truth(island, truth), WorkedOf(plan)?.Edges, rocks, sill) : null;
        if (g.skin != null && !g.skin.Any) g.skin = null;
        PathStepsStep.Sink(island, g.skin);
        var streamed = GravelFine.CellsOf(island.Of<UnderfootStep.Made>().gravel = UnderfootLook.On ? GravelFine.On(plan.made, island.heights, n, step, plan.half) : null);
        var cutting = g.skin != null ? LowWork.Run(() => FineSquare.Of(g.skin.Drawn, g.skin.tris, UnderfootLook.On, null, streamed)) : null;
        if (plan.made != null) SkinLooked(g, plan.made);
        g.skinSquares = cutting?.Result;
        island.fine = g.skin;
        System.Func<int, int, bool> fineHole = g.skin == null ? null : g.skin.Holds;
        int squares = DrawnGround.Across(n);
        g.points = new GroundPoints(island, brokenHole == null ? fineHole : fineHole == null ? brokenHole : (i, j) => fineHole(i, j) || brokenHole(i, j), new ThinnedKept(island.Kept, squares * squares));
        island.layers = layers.Result;
        Far(island, g, bare, brokenHole);
    }

    static void SkinLooked(Made g, IMadeGround made)
    {
        if (g.skin == null) return;
        g.skinLooks = new Vector4[g.skin.verts.Length];
        g.skinOvers = new Vector4[g.skin.verts.Length];
        GridRows.Each(g.skinLooks.Length, k => g.skinLooks[k] = MadeLooks.Drawn(made, new Vector2(g.skin.verts[k].x, g.skin.verts[k].z), out _, out g.skinOvers[k]));
    }

    public static void Whole(RaisedIsland island)
    {
        var g = island.Of<Made>();
        if (g.points is not { } points) return;
        int n = island.n;
        var all = new GroundPoints.Point[n * n];
        GridRows.Each(n, j =>
        {
            for (int k = j * n; k < (j + 1) * n; k++) all[k] = points.At(k);
        });
        island.verts = System.Array.ConvertAll(all, p => p.position);
        island.normals = System.Array.ConvertAll(all, p => p.normal);
        island.colors = System.Array.ConvertAll(all, p => p.color);
        island.looks = points.Looked ? System.Array.ConvertAll(all, p => p.look) : null;
        island.overs = points.Looked ? System.Array.ConvertAll(all, p => p.over) : null;
        g.tris = GroundTiles.Grid(n, n, points.Hole);
        g.squares = Squares(island, points.Hole);
    }

    static void Far(RaisedIsland island, Made g, GroundPoints points, System.Func<int, int, bool> brokenHole)
    {
        int n = island.n;
        bool looked = points.Looked;
        int m = (n - 1) / 4 + 1;
        g.farVerts = new Vector3[m * m];
        g.farNormals = new Vector3[m * m];
        g.farColors = new Color[m * m];
        g.farLooks = looked ? new Vector4[m * m] : null;
        g.farOvers = looked ? new Vector4[m * m] : null;
        for (int k = 0; k < m * m; k++)
        {
            var p = points.At(k / m * 4 * n + k % m * 4);
            (g.farVerts[k], g.farNormals[k], g.farColors[k]) = (p.position, p.normal, p.color);
            if (looked) (g.farLooks[k], g.farOvers[k]) = (p.look, new Vector4(0f, 0f, 0f, p.over.w));
        }
        Streamed(island, g);
        g.farTris = GroundTiles.Grid(m, m);
        if (brokenHole == null) return;
        var far = FarGround.Of(island.heights, n, island.step, island.plan.half, brokenHole);
        g.farTris = far.tris;
        g.farVerts = far.verts;
        var from = System.Array.ConvertAll(far.from, k => points.At(k));
        g.farNormals = System.Array.ConvertAll(from, p => p.normal);
        g.farColors = System.Array.ConvertAll(from, p => p.color);
        if (!looked) return;
        g.farLooks = System.Array.ConvertAll(from, p => p.look);
        g.farOvers = System.Array.ConvertAll(from, p => new Vector4(0f, 0f, 0f, p.over.w));
        Streamed(island, g);
    }

    static void Streamed(RaisedIsland island, Made g)
    {
        if (g.farLooks == null || island.plan.made is not IStreamsSeen { Streams: { } streams }) return;
        float square = island.step * 4f;
        for (int k = 0; k < g.farVerts.Length; k++)
        {
            var p = new Vector2(g.farVerts[k].x, g.farVerts[k].z);
            if (!streams.At(p, square, out _, out float covers) || island.plan.made.GroundAt(p) is MadeLook.Sea || g.farColors[k].a < 0.5f && covers < 0.05f) continue;
            float grown = g.farLooks[k].w;
            g.farLooks[k] = streams.Over(p, square, g.farLooks[k]);
            g.farLooks[k].w = Mathf.Lerp(grown, 1f, covers);
            g.farColors[k].a = 1f;
        }
    }

    static List<LandLevels> Squares(RaisedIsland island, System.Func<int, int, bool> hole)
    {
        int n = island.n, across = DrawnGround.Across(n);
        var laid = new LandLevels[across * across];
        GridRows.Each(laid.Length, k =>
        {
            var (i0, i1) = DrawnGround.Span(n, k % across);
            var (j0, j1) = DrawnGround.Span(n, k / across);
            int w = i1 - i0 + 1, h = j1 - j0 + 1;
            System.Func<int, int, bool> here = hole == null ? null : (i, j) => hole(i0 + i, j0 + j);
            var whole = GroundTiles.Grid(w, h, here);
            if (whole.Length == 0) return;
            var from = new int[w * h];
            for (int c = 0; c < from.Length; c++) from[c] = (j0 + c / w) * n + i0 + c % w;
            var square = laid[k] = new LandLevels(ThinGround.From);
            square.levels.Add(Placed(LandLevels.Own(whole, from.Length), from));
            square.Bound(island.verts);
            var thin = new ThinGround(w, h, CornerPiece.Taken(island.verts, from), CornerPiece.Taken(island.normals, from), CornerPiece.Taken(island.colors, from), here);
            foreach (var slack in ThinGround.Slacks) square.levels.Add(Placed(LandLevels.Own(thin.At(slack), from.Length), from));
        });
        var squares = new List<LandLevels>();
        foreach (var square in laid)
            if (square != null) squares.Add(square);
        return squares;
    }

    static CornerPiece Placed(CornerPiece piece, int[] from)
    {
        for (int k = 0; k < piece.corners.Length; k++) piece.corners[k] = from[piece.corners[k]];
        return piece;
    }
}
