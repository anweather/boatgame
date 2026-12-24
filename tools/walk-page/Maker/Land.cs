using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

// The ground under a place for the walk page: its heights and its colours on two grids, half a metre apart round the town and two metres apart out to the ground's edge, each number said as how far it lies from what its neighbours make likely.
public sealed class Land
{
    const float Fine = 0.5f, Coarse = 2f;
    const int Shades = 63;

    sealed class Grid
    {
        public string name;
        public float x, z, step;
        public int wide, deep;
        public byte[] heights, colours;
    }

    readonly List<Grid> grids = new();
    readonly float HighStep = 0.01f;
    readonly ITestGround ground;
    readonly List<(Soup soup, Vector3 corner, Quaternion turn, float size)> stood;

    public Land(MadePlace place, SettlementPlan plan, ITestGround ground, float beyond, Vector2? out_, bool sheer, IEnumerable<(Soup soup, Vector3 corner, Quaternion turn, float size)> stood)
    {
        this.ground = ground;
        if (sheer) HighStep = ground is IColoured ? 0.02f : 0.03f;
        this.stood = stood.ToList();
        var at = plan.buildings.Select(b => b.at).DefaultIfEmpty(Vector2.one * ground.Size * 0.5f).ToList();
        float x0 = at.Min(p => p.x) - beyond, x1 = at.Max(p => p.x) + beyond, z0 = at.Min(p => p.y) - beyond, z1 = at.Max(p => p.y) + beyond;
        if (out_ is { } o) (x0, x1, z0, z1) = (Mathf.Min(x0, o.x), Mathf.Max(x1, o.x), Mathf.Min(z0, o.y - 26f), Mathf.Max(z1, o.y + 26f));
        if (ground is IColoured told) (x0, z0, x1, z1) = told.Box;
        float Down(float v) => Mathf.Clamp(Mathf.Floor(v / Coarse) * Coarse, 0f, ground.Size);
        grids.Add(Made("fine", Down(x0), Down(z0), Down(x1 + (ground is IColoured ? 0f : Coarse)), Down(z1 + (ground is IColoured ? 0f : Coarse)), Fine));
        grids.Add(Made("coarse", 0f, 0f, ground.Size, ground.Size, Coarse));
    }

    Grid Made(string name, float x0, float z0, float x1, float z1, float step)
    {
        var g = new Grid { name = name, x = x0, z = z0, step = step, wide = Mathf.RoundToInt((x1 - x0) / step) + 1, deep = Mathf.RoundToInt((z1 - z0) / step) + 1 };
        var high = new int[g.wide * g.deep];
        var shade = new int[4][];
        for (int c = 0; c < 4; c++) shade[c] = new int[high.Length];
        _ = ground.Height(x0, z0);
        var told = ground as IColoured;
        if (told == null) _ = TestGrounds.LookAt(ground, x0, z0);
        var bed = ground.Palette.bed;
        Parallel.For(0, g.deep, j =>
        {
            for (int i = 0; i < g.wide; i++)
            {
                float x = Mathf.Min(x0 + i * step, ground.Size - 0.01f), z = Mathf.Min(z0 + j * step, ground.Size - 0.01f), h = ground.Height(x, z);
                high[j * g.wide + i] = Mathf.RoundToInt(h / HighStep);
                var own = told?.ColourAt(x, z);
                var look = own.HasValue || h < ground.Water - 1.5f ? default : TestGrounds.LookAt(ground, x, z);
                var c = own.HasValue ? own.Value.colour : h < ground.Water - 1.5f ? bed : ground.Palette.Of(look);
                float grass = own.HasValue ? own.Value.grass : h < ground.Water + 0.05f ? 0f : look.Grass * (0.4f + 0.6f * look.lush);
                int k = j * g.wide + i;
                shade[0][k] = Of(c.r);
                shade[1][k] = Of(c.g);
                shade[2][k] = Of(c.b);
                shade[3][k] = Mathf.RoundToInt(Mathf.Clamp01(grass) * 15f);
            }
        });
        if (step == Fine) Shadowed(g, shade);
        g.heights = Told(high, g.wide, true);
        g.colours = shade.SelectMany(s => Told(s, g.wide, false)).ToArray();
        return g;
    }

    void Shadowed(Grid g, int[][] shade)
    {
        const float Over = 1.1f, Most = 0.42f, Spacing = 0.3f;
        var near = new float[g.wide * g.deep];
        void Mark(Vector3 p)
        {
            float u = (p.x - g.x) / g.step, v = (p.z - g.z) / g.step;
            int i = Mathf.RoundToInt(u), j = Mathf.RoundToInt(v);
            if (i < 1 || j < 1 || i >= g.wide - 1 || j >= g.deep - 1) return;
            float over = p.y - ground.Height(p.x, p.z);
            if (over < -0.2f || over > Over) return;
            near[j * g.wide + i] = Mathf.Max(near[j * g.wide + i], 1f - Mathf.Max(0f, over) / Over);
        }
        foreach (var (soup, corner, turn, size) in stood)
            for (int t = 0; t < soup.triangles.Count; t += 3)
            {
                Vector3 a = corner + turn * (soup.corners[soup.triangles[t]] * size), b = corner + turn * (soup.corners[soup.triangles[t + 1]] * size), c = corner + turn * (soup.corners[soup.triangles[t + 2]] * size);
                int many = Mathf.Clamp(Mathf.CeilToInt(Mathf.Max((a - b).magnitude, Mathf.Max((b - c).magnitude, (c - a).magnitude)) / Spacing), 1, 60);
                for (int i = 0; i <= many; i++)
                    for (int j = 0; i + j <= many; j++) Mark(a + (b - a) * (i / (float)many) + (c - a) * (j / (float)many));
            }
        for (int j = 1; j < g.deep - 1; j++)
            for (int i = 1; i < g.wide - 1; i++)
            {
                float sum = 0f;
                for (int y = -1; y <= 1; y++)
                    for (int x = -1; x <= 1; x++) sum += near[(j + y) * g.wide + i + x] * (x == 0 && y == 0 ? 4f : x == 0 || y == 0 ? 2f : 1f);
                float left = 1f - Most * Mathf.Min(1f, sum / 11f);
                for (int c = 0; c < 3; c++) shade[c][j * g.wide + i] = Mathf.RoundToInt(shade[c][j * g.wide + i] * left);
            }
    }

    static int Of(float c) => Mathf.RoundToInt(Mathf.Clamp01(c) * Shades);

    static byte[] Told(int[] v, int wide, bool two)
    {
        var low = new byte[v.Length];
        var high = new byte[two ? v.Length : 0];
        for (int k = 0; k < v.Length; k++)
        {
            int left = k % wide > 0 ? v[k - 1] : k >= wide ? v[k - wide] : 0, up = k >= wide ? v[k - wide] : left, corner = k % wide > 0 && k >= wide ? v[k - wide - 1] : left;
            int d = v[k] - (two ? left + up - corner : left);
            uint z = (uint)((d << 1) ^ (d >> 31));
            low[k] = (byte)z;
            if (two) high[k] = (byte)(z >> 8);
        }
        return low.Concat(high).ToArray();
    }

    public object[] Said => grids.Select(g => (object)new { g.name, g.x, g.z, g.step, g.wide, g.deep, high = HighStep, shades = Shades }).ToArray();

    public IEnumerable<(string, byte[])> Parts() => grids.SelectMany(g => new[] { ($"{g.name}-heights", g.heights), ($"{g.name}-colours", g.colours) });
}
