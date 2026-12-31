using UnityEngine;

// The points of an island's ground as its mesh holds them, and its squares and solid tiles cut from them (#1727). A small island's are read from the arrays it was made with; a big one keeps none (80 bytes a point, 2 million points) and has each worked out again from its heights and its plan when a square of it is wanted, to the same bit. Corners in a square's shapes count along the square's own rows.
public sealed class GroundPoints
{
    public struct Point
    {
        public Vector3 position, normal;
        public Color color;
        public Vector4 look, over;
    }

    public sealed class Square
    {
        public LandLevels of;
        public Point[] points;
    }

    readonly RaisedIsland island;
    readonly IThinnedSquares known;
    readonly System.Func<int, int, bool> hole;
    readonly int n, across, tilesAcross;

    public readonly float low = float.MaxValue, high = float.MinValue;

    public GroundPoints(RaisedIsland island, System.Func<int, int, bool> hole, IThinnedSquares known = null)
    {
        this.island = island;
        this.hole = hole;
        this.known = known;
        n = island.n;
        across = DrawnGround.Across(n);
        tilesAcross = GroundTiles.Across(n);
        foreach (float h in island.heights) (low, high) = (Mathf.Min(low, h), Mathf.Max(high, h));
    }

    public int Squares => across * across;

    public int Tiles => tilesAcross * tilesAcross;

    public System.Func<int, int, bool> Hole => hole;

    public bool Looked => island.plan.made != null;

    public Vector3 PlaceAt(int k) => new(-island.plan.half + k % n * island.step, island.heights[k], -island.plan.half + k / n * island.step);

    public Color ColourAt(int k) => At(k).color;

    public Point At(int k)
    {
        if (island.verts != null) return new Point { position = island.verts[k], normal = island.normals[k], color = island.colors[k], look = Looked ? island.looks[k] : default, over = Looked ? island.overs[k] : default };
        var plan = island.plan;
        var point = new Point { position = PlaceAt(k), normal = GrassPlan.GroundNormal(island.heights, n, island.step, k % n, k / n) };
        var local = new Vector2(point.position.x, point.position.z);
        plan.Shape(plan.centre + local, out float coral, out float rock, out _);
        bool water = false;
        if (plan.made != null) point.look = MadeLooks.Drawn(plan.made, local, out water, out point.over);
        point.color = new Color(coral, rock, 0f, water ? 0f : 1f);
        return point;
    }

    public Square SquareOf(int k)
    {
        var (i0, i1) = DrawnGround.Span(n, k % across);
        var (j0, j1) = DrawnGround.Span(n, k / across);
        int w = i1 - i0 + 1, h = j1 - j0 + 1;
        System.Func<int, int, bool> here = hole == null ? null : (i, j) => hole(i0 + i, j0 + j);
        var whole = GroundTiles.Grid(w, h, here);
        if (whole.Length == 0)
        {
            known?.Told(k, null);
            return null;
        }
        var points = new Point[w * h];
        for (int c = 0; c < points.Length; c++) points[c] = At((j0 + c / w) * n + i0 + c % w);
        var at = System.Array.ConvertAll(points, p => p.position);
        var of = new LandLevels(ThinGround.From);
        var tris = known?.Of(k);
        of.levels.Add(LandLevels.Own(whole, points.Length));
        of.Bound(at);
        if (tris == null)
        {
            var thin = new ThinGround(w, h, at, System.Array.ConvertAll(points, p => p.normal), System.Array.ConvertAll(points, p => p.color), here);
            tris = System.Array.ConvertAll(ThinGround.Slacks, thin.At);
            known?.Told(k, tris);
        }
        foreach (var level in tris) of.levels.Add(LandLevels.Own(level, points.Length));
        return new Square { of = of, points = points };
    }

    public GroundTiles.Tile TileOf(int k)
    {
        int i0 = GroundTiles.From(n, tilesAcross, k % tilesAcross), j0 = GroundTiles.From(n, tilesAcross, k / tilesAcross);
        int w = GroundTiles.To(n, tilesAcross, k % tilesAcross) - i0 + 1, h = GroundTiles.To(n, tilesAcross, k / tilesAcross) - j0 + 1;
        var verts = new Vector3[w * h];
        for (int c = 0; c < verts.Length; c++) verts[c] = PlaceAt((j0 + c / w) * n + i0 + c % w);
        return new GroundTiles.Tile { verts = verts, tris = GroundTiles.Grid(w, h, hole == null ? null : (i, j) => hole(i0 + i, j0 + j)) };
    }
}
