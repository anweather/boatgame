using System;
using System.IO;
using System.Text.RegularExpressions;
using UnityEngine;

// The ground of an island read from its island file (I21; the glossary's isle's file): the 5e game's island.json (the grid, its cell and height units, the looks' names) and island.bin (an int16 height a cell in height units over the sea, then a MadeLook byte a cell, each plane row by row from the north-west corner), answering the islands' plan's questions as a made island's ground does (IMadeGround): heights between the cells' middles, the look of the cell a point is in, how far inland (from the sea joined to the file's edge), cliff as rock. Local is metres east (x) and north (y) of the island's middle; past the file's edge its edge cells stand. No ways, no reef; its looks a plain palette until the island maker dresses it (I23, Dressed: another palette outside a kept middle square, the valley keeping the plain one, blended into it over a band outside, I30).
public sealed partial class IsleFileGround : IMadeGround
{
    public const string HeaderName = "island.json", RowsName = "island.bin";

    public readonly int w, h, highest, lowest;
    public readonly float cell, unit;
    readonly short[] heights;
    readonly byte[] looks;
    readonly Color[] palette, outside;
    readonly float keptHalf, blend;
    float[] inland;
    public Func<MadeLook, Color, Vector2, Color> covers;

    public static readonly Color[] Plain =
    {
        new Color(0.86f, 0.80f, 0.62f),
        new Color(0.42f, 0.56f, 0.28f),
        new Color(0.36f, 0.47f, 0.25f),
        new Color(0.47f, 0.45f, 0.40f),
        new Color(0.55f, 0.52f, 0.47f),
        new Color(0.55f, 0.46f, 0.34f),
        new Color(0.25f, 0.38f, 0.45f),
        new Color(0.27f, 0.42f, 0.48f),
        new Color(0.62f, 0.60f, 0.30f),
        new Color(0.10f, 0.25f, 0.33f),
    };

    IsleFileGround(int w, int h, float cell, float unit, int highest, int lowest, short[] heights, byte[] looks, Color[] palette)
    {
        this.w = w;
        this.h = h;
        this.cell = cell;
        this.unit = unit;
        this.highest = highest;
        this.lowest = lowest;
        this.heights = heights;
        this.looks = looks;
        this.palette = palette ?? Plain;
    }

    IsleFileGround(IsleFileGround of, Color[] outside, float keptHalf, float blend)
        : this(of.w, of.h, of.cell, of.unit, of.highest, of.lowest, of.heights, of.looks, of.palette)
    {
        this.outside = outside;
        this.keptHalf = keptHalf;
        this.blend = blend;
        inland = of.Inland();
        Worn = of.Worn;
    }

    public IsleFileGround Dressed(Color[] outside, float keptHalf, float blend = 0f) => new IsleFileGround(this, outside, keptHalf, blend);

    public float Kept(Vector2 local)
    {
        if (outside == null) return 1f;
        float past = Mathf.Max(Mathf.Abs(local.x), Mathf.Abs(local.y)) - keptHalf;
        if (past <= 0f) return 1f;
        if (past >= blend) return 0f;
        float u = 1f - past / blend;
        return u * u * (3f - 2f * u);
    }

    public static IsleFileGround Read(string folder, Color[] palette = null) =>
        Of(File.ReadAllText(Path.Combine(folder, HeaderName)), File.ReadAllBytes(Path.Combine(folder, RowsName)), palette);

    public static IsleFileGround Of(string header, byte[] rows, Color[] palette = null)
    {
        var cells = Regex.Match(header, "\"cells\"\\s*:\\s*\\[\\s*(\\d+)\\s*,\\s*(\\d+)\\s*\\]");
        if (!cells.Success) throw new FormatException("the island file's header names no cells [w, h]");
        int w = int.Parse(cells.Groups[1].Value), h = int.Parse(cells.Groups[2].Value);
        float cell = Number(header, "cellMetres"), unit = Number(header, "heightUnit");
        var names = Regex.Match(header, "\"looks\"\\s*:\\s*\\[([^\\]]*)\\]");
        if (!names.Success) throw new FormatException("the island file's header names no looks");
        var want = Enum.GetNames(typeof(MadeLook));
        var got = Regex.Matches(names.Groups[1].Value, "\"([^\"]*)\"");
        if (got.Count != want.Length) throw new FormatException($"the island file names {got.Count} looks, the game has {want.Length}");
        for (int k = 0; k < want.Length; k++)
            if (got[k].Groups[1].Value != want[k]) throw new FormatException($"the island file's look {k} is {got[k].Groups[1].Value}, the game's is {want[k]}");
        int n = w * h;
        if (rows.Length != n * 3) throw new FormatException($"the island file's rows are {rows.Length} bytes, {w} x {h} cells need {n * 3}");
        var heights = new short[n];
        int most = int.MinValue, least = int.MaxValue;
        for (int k = 0; k < n; k++)
        {
            heights[k] = (short)(rows[2 * k] | (rows[2 * k + 1] << 8));
            most = Math.Max(most, heights[k]);
            least = Math.Min(least, heights[k]);
        }
        var looks = new byte[n];
        Array.Copy(rows, 2 * n, looks, 0, n);
        foreach (var l in looks)
            if (l >= want.Length) throw new FormatException($"the island file has a look {l}, past the game's {want.Length}");
        if ((int)Number(header, "highest") != most || (int)Number(header, "lowest") != least) throw new FormatException("the island file's highest or lowest is not its rows'");
        return new IsleFileGround(w, h, cell, unit, most, least, heights, looks, palette);
    }

    static float Number(string header, string name)
    {
        var m = Regex.Match(header, "\"" + name + "\"\\s*:\\s*(-?[0-9.]+)");
        if (!m.Success) throw new FormatException($"the island file's header names no {name}");
        return float.Parse(m.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture);
    }

    public float Reach => w * cell * 0.5f;

    public float Peak => Mathf.Max(highest * unit, 1f);

    public System.Collections.Generic.IReadOnlyList<WornPath> WornPaths(int seed) => Array.Empty<WornPath>();

    public Vector2 Middle(int x, int y) => new Vector2((x + 0.5f - w * 0.5f) * cell, (h * 0.5f - y - 0.5f) * cell);

    public float HeightOf(int x, int y) => heights[y * w + x] * unit;

    public MadeLook LookOf(int x, int y) => (MadeLook)looks[y * w + x];

    int At(int x, int y) => Mathf.Clamp(y, 0, h - 1) * w + Mathf.Clamp(x, 0, w - 1);

    struct Four
    {
        public int a, b, c, d;
        public float u, v;

        public float Mix(float at, float bt, float ct, float dt)
        {
            float top = at + (bt - at) * u, bottom = ct + (dt - ct) * u;
            return top + (bottom - top) * v;
        }
    }

    Four Around(Vector2 local)
    {
        float fx = local.x / cell + w * 0.5f - 0.5f, fy = h * 0.5f - 0.5f - local.y / cell;
        int x = Mathf.FloorToInt(fx), y = Mathf.FloorToInt(fy);
        return new Four { a = At(x, y), b = At(x + 1, y), c = At(x, y + 1), d = At(x + 1, y + 1), u = fx - x, v = fy - y };
    }

    public float HeightAt(Vector2 local)
    {
        var f = Around(local);
        return f.Mix(heights[f.a], heights[f.b], heights[f.c], heights[f.d]) * unit;
    }

    float Cliff(int k) => looks[k] == (byte)MadeLook.Cliff ? 1f : 0f;

    float Sand(int k) => looks[k] == (byte)MadeLook.Beach ? MadeLooks.SandHeld : -MadeLooks.SandHeld;

    public float Shape(Vector2 local, out float coral, out float rock, out float ashore)
    {
        var inlandAt = Inland();
        var f = Around(local);
        coral = 0f;
        rock = f.Mix(Cliff(f.a), Cliff(f.b), Cliff(f.c), Cliff(f.d));
        ashore = f.Mix(inlandAt[f.a], inlandAt[f.b], inlandAt[f.c], inlandAt[f.d]);
        return f.Mix(heights[f.a], heights[f.b], heights[f.c], heights[f.d]) * unit;
    }

    public MadeLook GroundAt(Vector2 local)
    {
        float fx = local.x / cell + w * 0.5f, fy = h * 0.5f - local.y / cell;
        if (fx < 0f || fy < 0f || fx >= w || fy >= h) return MadeLook.Sea;
        return (MadeLook)looks[(int)fy * w + (int)fx];
    }

    public MadeLook UnderAt(Vector2 local, out float sand)
    {
        if (Worn) return UnderSand(local, GroundAt(local), out sand);
        var f = Around(local);
        sand = f.Mix(Sand(f.a), Sand(f.b), Sand(f.c), Sand(f.d));
        return GroundAt(local);
    }

    public Vector3 WayAt(Vector2 local) => Vector3.zero;

    public Color Look(MadeLook look) => (outside ?? palette)[(int)look];

    public Color Look(MadeLook look, Vector2 local)
    {
        float kept = Kept(local);
        var own = kept >= 1f ? palette[(int)look] : kept <= 0f ? outside[(int)look] : Color.Lerp(outside[(int)look], palette[(int)look], kept);
        return covers != null ? covers(look, own, local) : own;
    }

    public Color LookAt(Vector2 local) => Look(GroundAt(local), local);

    public Color Stone(IslandRocks.Kind kind) => Look(MadeLook.Cliff);

    float[] Inland()
    {
        if (System.Threading.Volatile.Read(ref inland) is { } known) return known;
        lock (looks)
        {
            if (inland != null) return inland;
            int n = w * h;
            var toSea = Spread(k => looks[k] == (byte)MadeLook.Sea);
            var toLand = Spread(k => looks[k] != (byte)MadeLook.Sea);
            var at = new float[n];
            for (int k = 0; k < n; k++)
                at[k] = looks[k] == (byte)MadeLook.Sea ? -(toLand[k] - 0.5f) * cell : (toSea[k] - 0.5f) * cell;
            System.Threading.Volatile.Write(ref inland, at);
            return at;
        }
    }

    float[] Spread(Func<int, bool> from)
    {
        const float Far = 1e6f, Across = 1.41421356f;
        var d = new float[w * h];
        for (int k = 0; k < d.Length; k++) d[k] = from(k) ? 0f : Far;
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                int k = y * w + x;
                float best = d[k];
                if (x > 0) best = Mathf.Min(best, d[k - 1] + 1f);
                if (y > 0)
                {
                    best = Mathf.Min(best, d[k - w] + 1f);
                    if (x > 0) best = Mathf.Min(best, d[k - w - 1] + Across);
                    if (x < w - 1) best = Mathf.Min(best, d[k - w + 1] + Across);
                }
                d[k] = best;
            }
        for (int y = h - 1; y >= 0; y--)
            for (int x = w - 1; x >= 0; x--)
            {
                int k = y * w + x;
                float best = d[k];
                if (x < w - 1) best = Mathf.Min(best, d[k + 1] + 1f);
                if (y < h - 1)
                {
                    best = Mathf.Min(best, d[k + w] + 1f);
                    if (x < w - 1) best = Mathf.Min(best, d[k + w + 1] + Across);
                    if (x > 0) best = Mathf.Min(best, d[k + w - 1] + Across);
                }
                d[k] = best;
            }
        return d;
    }
}
