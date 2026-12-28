using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The ground of any place of the list as it is drawn and walked on in play, all of it as numbers, so the game never works the place out again: half a metre apart in a window round the town, coarsely over its whole isle and the sea bed round it, the land past the square the place was drawn on let down to the sea bed (Deep) within the rim asked for; its colours, its turf, its stones, tufts and trees. It is the place's ground (ITestGround) for whatever draws or asks one. Near the window's edge the fine ground lies on the coarse one; inside, the coarse one lies under it (UnderAt).
public sealed class TownLand : ITestGround
{
    public const float Step = 0.5f, Margin = 36f, Merges = 12f, Meets = 6f, Under = 0.6f, Deep = 28f, UnderFrom = 0.25f, UnderTo = 0.8f, FallsLeast = 40f, FallsBy = 0.7f, RimLeft = 20f;
    public const float DivesFrom = 0.45f, DivesTo = 0.2f, Dive = 0.3f, LeftOut = 0.12f, Skirt = 0.35f;
    public const int Quads = 64, FarQuads = 16;

    public sealed class Piece
    {
        public Vector3 foot;
        public Vector3[] vertices, normals;
        public Vector2[] uvs;
        public int[] near, far;
    }

    public readonly string key;
    public readonly float size, sea, farFrom, farStep;
    public readonly TestPalette palette;
    public readonly Vector2 from;
    public readonly int across, along, farAcross;
    public readonly float[] heights, farHeights;
    public readonly Color32[] colours, turf, farColours;
    public readonly TestGroundScatter scatter;
    public readonly bool granite, littered;

    public string Key => key;
    public float Size => size;
    public float Water => sea;
    public float WaterAt(float x, float z) => float.NegativeInfinity;
    public TestPalette Palette => palette;
    public float Folded(float v) => v;
    public bool Granite => granite;
    public bool Littered => littered;
    public TestGroundScatter Scatter() => scatter;

    public TownLand(string key, float size, float sea, TestPalette palette, bool granite, bool littered, Vector2 from, int across, int along, float[] heights, Color32[] colours, Color32[] turf, float farFrom, float farStep, int farAcross, float[] farHeights, Color32[] farColours, TestGroundScatter scatter)
    {
        this.key = key;
        this.size = size;
        this.sea = sea;
        this.palette = palette;
        this.granite = granite;
        this.littered = littered;
        this.from = from;
        this.across = across;
        this.along = along;
        this.heights = heights;
        this.colours = colours;
        this.turf = turf;
        this.farFrom = farFrom;
        this.farStep = farStep;
        this.farAcross = farAcross;
        this.farHeights = farHeights;
        this.farColours = farColours;
        this.scatter = scatter;
    }

    public static (Vector2 lo, Vector2 hi) TownIn(SettlementPlan plan)
    {
        var lo = Vector2.one * float.MaxValue;
        var hi = -lo;
        void Take(Vector2 p) => (lo, hi) = (Vector2.Min(lo, p), Vector2.Max(hi, p));
        foreach (var b in plan.buildings) Take(b.at);
        foreach (var (line, _) in plan.ways) foreach (var p in line) Take(p);
        foreach (var (line, _, _) in plan.decks) foreach (var p in line) Take(p);
        foreach (var (_, corner, _) in plan.pieces) Take(new Vector2(corner.x, corner.z));
        return (lo, hi);
    }

    public static TownLand Of(MadePlace place, float rim, float sea, float coarse)
    {
        var ground = place.isle?.Invoke() ?? place.Ground;
        float size = ground.Size;
        if (ground.Water > -100f && ground.Water < sea) sea = ground.Water;
        var (lo, hi) = TownIn(place.Plan);
        const float tile = Quads * Step;
        int Down(float v) => Mathf.FloorToInt(Mathf.Clamp(v - Margin, 0f, size - tile) / tile);
        int Up(float v) => Mathf.Min(Mathf.FloorToInt(size / tile), Mathf.CeilToInt((v + Margin) / tile));
        int i0 = Down(lo.x), j0 = Down(lo.y), i1 = Up(hi.x), j1 = Up(hi.y);
        var from = new Vector2(i0, j0) * tile;
        int across = (i1 - i0) * Quads + 1, along = (j1 - j0) * Quads + 1, wide = Mathf.Max(across, along);
        var shifted = new Shifted(ground, from);
        var fine = TestGroundPicture.Heights(shifted, Step, wide);
        var (heights, colours, turf, palette) = Near(ground, from, across, along, wide, shifted, fine);
        float half = size * 0.5f + rim;
        int n = Mathf.CeilToInt(half * 2f / coarse / 4f) * 4 + 1;
        float farStep = half * 2f / (n - 1);
        var (farHeights, farColours) = Far(rim, sea, ground, size, palette, n, farStep);
        MeetTheFar(rim, from, across, along, heights, n, farStep, farHeights);
        var kept = KeptOn(ground, from, across, along);
        return new TownLand(place.key, size, sea, palette, ground.Granite, ground.Littered, from, across, along, heights, colours, turf, -rim, farStep, n, farHeights, farColours, kept);
    }

    static (float[] heights, Color32[] colours, Color32[] turf, TestPalette palette) Near(ITestGround ground, Vector2 from, int across, int along, int wide, Shifted shifted, float[] fine)
    {
        var heights = new float[across * along];
        var colours = new Color32[across * along];
        var turf = new Color32[across * along];
        var palette = ground.Palette;
        LowWork.For(0, along, j =>
        {
            for (int i = 0; i < across; i++)
            {
                int at = j * across + i;
                heights[at] = fine[j * wide + i];
                colours[at] = TestGroundPicture.Painted(shifted, palette, fine, wide, i, j, Step, out float slope, out float hollow);
                if (colours[at].a < 8) continue;
                var look = ground.Look(from.x + i * Step, from.y + j * Step, heights[at], slope, hollow);
                turf[at] = new Color(look.lush, look.seeding, 0f, look.Grass);
            }
        });
        return (heights, colours, turf, palette);
    }

    static (float[] farHeights, Color32[] farColours) Far(float rim, float sea, ITestGround ground, float size, TestPalette palette, int n, float farStep)
    {
        var farHeights = new float[n * n];
        var farColours = new Color32[n * n];
        float Fallen(float x, float z)
        {
            if (ground.WholeIsle) return ground.Height(x, z);
            float cx = Mathf.Clamp(x, 0f, size), cz = Mathf.Clamp(z, 0f, size), h = ground.Height(cx, cz), off = new Vector2(x - cx, z - cz).magnitude;
            if (off <= 0f) return h;
            float falls = Mathf.Clamp(FallsLeast + FallsBy * Mathf.Max(0f, h - sea), FallsLeast, Mathf.Max(FallsLeast, rim - RimLeft));
            return Mathf.Lerp(h, sea - Deep, Mathf.SmoothStep(0f, 1f, off / falls));
        }
        LowWork.For(0, n, j =>
        {
            for (int i = 0; i < n; i++)
            {
                float x = i * farStep - rim, z = j * farStep - rim, h = farHeights[j * n + i] = Fallen(x, z);
                if (h < sea - 1f) continue;
                const float r = 1.5f;
                float dx = (Fallen(x + r, z) - Fallen(x - r, z)) / (2f * r), dz = (Fallen(x, z + r) - Fallen(x, z - r)) / (2f * r), slope = Mathf.Sqrt(dx * dx + dz * dz);
                bool past = !ground.WholeIsle && (x < 0f || z < 0f || x > size || z > size);
                Color c = past && slope > TestGrounds.FaceFrom ? palette.rock : TestGroundPicture.Seen(ground, palette, past ? Mathf.Clamp(x, 0f, size) : x, past ? Mathf.Clamp(z, 0f, size) : z, h, slope, 0f);
                if (past && h < sea + 1.4f) c = palette.sand;
                c.a = 1f;
                farColours[j * n + i] = c;
            }
        });
        return (farHeights, farColours);
    }

    static void MeetTheFar(float rim, Vector2 from, int across, int along, float[] heights, int n, float farStep, float[] farHeights)
    {
        LowWork.For(0, along, j =>
        {
            for (int i = 0; i < across; i++)
            {
                float within = Mathf.Min(Mathf.Min(i, across - 1 - i), Mathf.Min(j, along - 1 - j)) * Step;
                if (within >= Meets) continue;
                float x = from.x + i * Step + rim, z = from.y + j * Step + rim;
                heights[j * across + i] = Mathf.Lerp(Between(farHeights, n, n, x / farStep, z / farStep), heights[j * across + i], Mathf.SmoothStep(0f, 1f, within / Meets));
            }
        });
    }

    static TestGroundScatter KeptOn(ITestGround ground, Vector2 from, int across, int along)
    {
        var all = ground.Scatter();
        var kept = new TestGroundScatter();
        Vector2 a = from, b = from + new Vector2(across - 1, along - 1) * Step;
        bool Seen(Vector3 p) => p.x > a.x && p.z > a.y && p.x < b.x && p.z < b.y;
        kept.stones.AddRange(all.stones.Where(s => Seen(s.at)));
        kept.tufts.AddRange(all.tufts.Where(s => Seen(s.at)));
        kept.trees.AddRange(all.trees);
        return kept;
    }

    sealed class Shifted : ITestGround
    {
        readonly ITestGround of;
        readonly Vector2 by;

        public Shifted(ITestGround of, Vector2 by) => (this.of, this.by) = (of, by);

        public string Key => of.Key;
        public float Size => of.Size;
        public float Water => of.Water;
        public float WaterAt(float x, float z) => of.WaterAt(x + by.x, z + by.y);
        public TestPalette Palette => of.Palette;
        public float Height(float x, float z) => of.Height(Mathf.Min(x + by.x, of.Size), Mathf.Min(z + by.y, of.Size));
        public TestLook Look(float x, float z, float height, float slope, float hollow) => of.Look(x + by.x, z + by.y, height, slope, hollow);
        public float Folded(float v) => of.Folded(v);
        public float Ragged => of.Ragged;
        public TestGroundScatter Scatter() => of.Scatter();
    }

    static float Between(float[] on, int across, int along, float u, float v)
    {
        u = Mathf.Clamp(u, 0f, across - 1.001f);
        v = Mathf.Clamp(v, 0f, along - 1.001f);
        int i = (int)u, j = (int)v, a = j * across + i;
        u -= i;
        v -= j;
        return Mathf.Lerp(Mathf.Lerp(on[a], on[a + 1], u), Mathf.Lerp(on[a + across], on[a + across + 1], u), v);
    }

    public float Within(float x, float z) => Mathf.Min(Mathf.Min(x - from.x, from.x + (across - 1) * Step - x), Mathf.Min(z - from.y, from.y + (along - 1) * Step - z));

    public float FarAt(float x, float z) => Between(farHeights, farAcross, farAcross, (x - farFrom) / farStep, (z - farFrom) / farStep);

    public float Height(float x, float z) => Within(x, z) >= 0f ? Between(heights, across, along, (x - from.x) / Step, (z - from.y) / Step) : FarAt(x, z);

    const float LandOver = 0.5f;

    public float LandBetween(Vector3 from, Vector3 to, float step)
    {
        float length = new Vector2(to.x - from.x, to.z - from.z).magnitude, land = 0f;
        int steps = Mathf.Max(1, Mathf.CeilToInt(length / step));
        for (int i = 0; i < steps; i++)
        {
            var p = Vector3.Lerp(from, to, (i + 0.5f) / steps);
            if (Within(p.x, p.z) > 0f && Height(p.x, p.z) > sea + LandOver) land += length / steps;
        }
        return land;
    }

    public float UnderAt(float x, float z)
    {
        float h = Height(x, z), within = Mathf.Clamp01((Within(x, z) - farStep) / Merges);
        if (within <= 0f || h < sea + UnderFrom) return h;
        float least = h;
        for (int k = 0; k < 8; k++)
        {
            float a = k * Mathf.PI * 0.25f;
            least = Mathf.Min(least, Height(x + Mathf.Cos(a) * farStep, z + Mathf.Sin(a) * farStep));
        }
        least = Mathf.Max(least, sea + UnderFrom);
        float down = h - least + Under * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(UnderFrom, UnderTo, h - sea));
        return h - down * within;
    }

    public Color32 ColourAt(float x, float z)
    {
        if (Within(x, z) >= 0f) return colours[Mathf.RoundToInt((z - from.y) / Step) * across + Mathf.RoundToInt((x - from.x) / Step)];
        int i = Mathf.Clamp(Mathf.RoundToInt((x - farFrom) / farStep), 0, farAcross - 1), j = Mathf.Clamp(Mathf.RoundToInt((z - farFrom) / farStep), 0, farAcross - 1);
        return farColours[j * farAcross + i];
    }

    public TestLook Look(float x, float z, float height, float slope, float hollow) => TurfAt(x, z);

    public TestLook TurfAt(float x, float z)
    {
        if (Within(x, z) < 0f) return new TestLook(1f, 0f, 0f, 0f, 0f);
        Color c = turf[Mathf.RoundToInt((z - from.y) / Step) * across + Mathf.RoundToInt((x - from.x) / Step)];
        return new TestLook(1f - c.a, 0f, 0f, 0f, c.r, c.g);
    }

    public float Peak => farHeights.Max() - sea;

    float Dived(float height) => height - Dive * (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(DivesTo, DivesFrom, height - sea)));

    public List<Piece> Pieces()
    {
        var normals = new Vector3[across * along];
        LowWork.For(0, along, j =>
        {
            float H(int i, int k) => heights[Mathf.Clamp(k, 0, along - 1) * across + Mathf.Clamp(i, 0, across - 1)];
            for (int i = 0; i < across; i++) normals[j * across + i] = new Vector3((H(i - 1, j) - H(i + 1, j)) / (2f * Step), 1f, (H(i, j - 1) - H(i, j + 1)) / (2f * Step)).normalized;
        });
        int wide = (across - 1) / Quads, deep = (along - 1) / Quads;
        var all = new Piece[wide * deep];
        LowWork.For(0, all.Length, k => all[k] = Cut(k % wide * Quads, k / wide * Quads, normals));
        return all.Where(p => p != null).ToList();
    }

    Piece Cut(int i0, int j0, Vector3[] normals)
    {
        const int n = Quads + 1;
        float high = float.MinValue, low = float.MaxValue;
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                float h = heights[(j0 + j) * across + i0 + i];
                high = Mathf.Max(high, h);
                low = Mathf.Min(low, h);
            }
        if (high < sea + LeftOut) return null;
        var p = new Piece { foot = new Vector3(from.x + (i0 + Quads * 0.5f) * Step, Mathf.Max(sea, low), from.y + (j0 + Quads * 0.5f) * Step) };
        var vertices = new List<Vector3>(n * n + 4 * n);
        var turned = new List<Vector3>(n * n + 4 * n);
        var uvs = new List<Vector2>(n * n + 4 * n);
        void Put(int i, int j, float down)
        {
            int a = (j0 + j) * across + i0 + i;
            vertices.Add(new Vector3(from.x + (i0 + i) * Step, Dived(heights[a]) - down, from.y + (j0 + j) * Step) - p.foot);
            turned.Add(normals[a]);
            uvs.Add(new Vector2((i0 + i + 0.5f) / across, (j0 + j + 0.5f) / along));
        }
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++) Put(i, j, 0f);
        const int every = Quads / FarQuads;
        p.near = Grid(1, i0, j0);
        var far = new List<int>(Grid(every, i0, j0));
        for (int side = 0; side < 4; side++)
            for (int k = 0; k < Quads; k += every)
            {
                var (ai, aj) = At(side, k);
                var (bi, bj) = At(side, k + every);
                int first = vertices.Count, up = aj * n + ai, next = bj * n + bi;
                Put(ai, aj, Skirt);
                Put(bi, bj, Skirt);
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
        const int n = Quads + 1;
        var triangles = new List<int>();
        for (int j = 0; j < Quads; j += every)
            for (int i = 0; i < Quads; i += every)
            {
                float high = float.MinValue;
                for (int c = 0; c < 4; c++) high = Mathf.Max(high, heights[(j0 + j + c / 2 * every) * across + i0 + i + c % 2 * every]);
                if (high < sea + LeftOut) continue;
                int a = j * n + i, b = a + every, d = a + every * n, e = d + every;
                triangles.AddRange(new[] { a, d, b, b, d, e });
            }
        return triangles.ToArray();
    }
}
