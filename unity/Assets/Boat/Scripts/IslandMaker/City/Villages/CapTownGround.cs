using System;
using System.Collections.Generic;
using UnityEngine;

// The ground of the town in the caps as it is drawn and walked on in play: its heights and colours half a metre apart, made once (The), and its land cut into square tiles, each half a metre fine near and two metres far; where the land goes down to the beach the tiles dive under the isle's own ground (CapTownIsle), which draws the shore, so neither edge shows.
public sealed class CapTownGround
{
    public const float Step = 0.5f, Tile = 32f, DivesFrom = 0.45f, DivesTo = 0.2f, Dive = 0.3f, LeftOut = 0.12f, Skirt = 0.35f;
    public const int Quads = 64, FarQuads = 16;

    public sealed class CapTownPiece
    {
        public Vector3 foot;
        public Vector3[] vertices, normals;
        public Vector2[] uvs;
        public int[] near, far;
        public float tall;
    }

    static Func<CapTownGround> source = () => new CapTownGround(TestGrounds.Of(CapLanding.Key));
    static readonly Lazy<CapTownGround> the = new(() => source());

    public static CapTownGround The => the.Value;

    public static void ComesFrom(Func<CapTownGround> from) => source = from;

    public readonly ITestGround ground;
    public readonly int across;
    public readonly float[] heights;
    public readonly Color32[] colours, turf;

    public CapTownGround(ITestGround ground)
    {
        this.ground = ground;
        across = Mathf.RoundToInt(ground.Size / Step) + 1;
        heights = TestGroundPicture.Heights(ground, Step, across);
        colours = new Color32[across * across];
        turf = new Color32[across * across];
        var palette = ground.Palette;
        LowWork.For(0, across, j =>
        {
            for (int i = 0; i < across; i++)
            {
                int at = j * across + i;
                colours[at] = TestGroundPicture.Painted(ground, palette, heights, across, i, j, Step, out float slope, out float hollow);
                if (colours[at].a < 8) continue;
                var look = ground.Look(i * Step, j * Step, heights[at], slope, hollow);
                turf[at] = new Color(look.lush, look.seeding, 0f, look.Grass);
            }
        });
    }

    public CapTownGround(ITestGround ground, int across, float[] heights, Color32[] colours, Color32[] turf)
    {
        this.ground = ground;
        this.across = across;
        this.heights = heights;
        this.colours = colours;
        this.turf = turf;
    }

    int Index(float x, float z) => Mathf.Clamp(Mathf.RoundToInt(z / Step), 0, across - 1) * across + Mathf.Clamp(Mathf.RoundToInt(x / Step), 0, across - 1);

    public const float LandOver = 0.5f;

    public float LandBetween(Vector3 from, Vector3 to, float step)
    {
        float length = new Vector2(to.x - from.x, to.z - from.z).magnitude, land = 0f;
        int steps = Mathf.Max(1, Mathf.CeilToInt(length / step));
        for (int i = 0; i < steps; i++)
        {
            var p = Vector3.Lerp(from, to, (i + 0.5f) / steps);
            if (p.x > 0f && p.z > 0f && p.x < CapLandingGround.Span && p.z < CapLandingGround.Span && HeightAt(p.x, p.z) > LandOver) land += length / steps;
        }
        return land;
    }

    public float HeightAt(float x, float z)
    {
        float u = Mathf.Clamp(x / Step, 0f, across - 1.001f), v = Mathf.Clamp(z / Step, 0f, across - 1.001f);
        int i = (int)u, j = (int)v, a = j * across + i;
        u -= i;
        v -= j;
        return Mathf.Lerp(Mathf.Lerp(heights[a], heights[a + 1], u), Mathf.Lerp(heights[a + across], heights[a + across + 1], u), v);
    }

    public Color32 ColourAt(float x, float z) => colours[Index(x, z)];

    public TestLook TurfAt(float x, float z)
    {
        Color c = turf[Index(x, z)];
        return new TestLook(1f - c.a, 0f, 0f, 0f, c.r, c.g);
    }

    public static float Dived(float height) => height - Dive * (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(DivesTo, DivesFrom, height)));

    public List<CapTownPiece> Pieces()
    {
        var normals = new Vector3[across * across];
        LowWork.For(0, across, j =>
        {
            for (int i = 0; i < across; i++)
            {
                var rise = TestGroundPicture.Rises(heights, across, i, j, Step);
                normals[j * across + i] = new Vector3(-rise.x, 1f, -rise.y).normalized;
            }
        });
        normals = TestGroundPicture.Steadied(normals, across);
        int side = (across - 1) / Quads;
        var all = new CapTownPiece[side * side];
        LowWork.For(0, all.Length, k => all[k] = Cut(k % side * Quads, k / side * Quads, normals));
        var kept = new List<CapTownPiece>();
        foreach (var p in all) if (p != null) kept.Add(p);
        return kept;
    }

    CapTownPiece Cut(int i0, int j0, Vector3[] normals)
    {
        int n = Quads + 1;
        float high = float.MinValue, low = float.MaxValue;
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                float h = heights[(j0 + j) * across + i0 + i];
                high = Mathf.Max(high, h);
                low = Mathf.Min(low, h);
            }
        if (high < LeftOut) return null;
        var p = new CapTownPiece { foot = new Vector3((i0 + Quads * 0.5f) * Step, Mathf.Max(0f, low), (j0 + Quads * 0.5f) * Step), tall = high - low };
        var vertices = new List<Vector3>(n * n + 4 * n);
        var turned = new List<Vector3>(n * n + 4 * n);
        var uvs = new List<Vector2>(n * n + 4 * n);
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++) Put(i, j, 0f);
        void Put(int i, int j, float down)
        {
            int a = (j0 + j) * across + i0 + i;
            vertices.Add(new Vector3((i0 + i) * Step, Dived(heights[a]) - down, (j0 + j) * Step) - p.foot);
            turned.Add(normals[a]);
            uvs.Add(new Vector2((i0 + i + 0.5f) / across, (j0 + j + 0.5f) / across));
        }
        p.near = Grid(1, i0, j0);
        var far = new List<int>(Grid(Quads / FarQuads, i0, j0));
        int every = Quads / FarQuads;
        for (int side = 0; side < 4; side++)
            for (int k = 0; k < Quads; k += every)
            {
                (int i, int j) a = At(side, k), b = At(side, k + every);
                int first = vertices.Count;
                Put(a.i, a.j, Skirt);
                Put(b.i, b.j, Skirt);
                int up = a.j * n + a.i, next = b.j * n + b.i;
                far.AddRange(new[] { up, next, first + 1, up, first + 1, first });
            }
        p.far = far.ToArray();
        p.vertices = vertices.ToArray();
        p.normals = turned.ToArray();
        p.uvs = uvs.ToArray();
        return p;
    }

    static (int i, int j) At(int side, int k) => side switch
    {
        0 => (k, 0),
        1 => (Quads, k),
        2 => (Quads - k, Quads),
        _ => (0, Quads - k),
    };

    int[] Grid(int every, int i0, int j0)
    {
        int n = Quads + 1;
        var triangles = new List<int>();
        for (int j = 0; j < Quads; j += every)
            for (int i = 0; i < Quads; i += every)
            {
                float high = float.MinValue;
                for (int c = 0; c < 4; c++) high = Mathf.Max(high, heights[(j0 + j + c / 2 * every) * across + i0 + i + c % 2 * every]);
                if (high < LeftOut) continue;
                int a = j * n + i, b = a + every, d = a + every * n, e = d + every;
                triangles.Add(a);
                triangles.Add(d);
                triangles.Add(b);
                triangles.Add(b);
                triangles.Add(d);
                triangles.Add(e);
            }
        return triangles.ToArray();
    }
}
