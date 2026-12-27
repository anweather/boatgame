// An island the old song could end on (#1625), shaped by hand and the same in every world: what each of the three candidates says (its shape before the rain, where water runs, where the camp, the village, the high place and the ship are, what grows where, its stone) and what they share: the shape laid on a 2 m grid, worn by rain, its streams cut and its falls hung, its ways found on foot. Metres round the island's middle, x east and z (a Vector2's y) north, up from the sea.
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public sealed class Stream
{
    public readonly List<Vector2> line = new();
    public readonly List<float> level = new();
    public float wide = 3f;
}

public sealed class Fall
{
    public Vector2 lip, foot;
    public float top, bottom, wide;
}

public sealed class Pool
{
    public Vector2 at;
    public float radius, level;
}

public sealed class Trail
{
    public string name;
    public List<Vector2> line = new();
    public float metres, steepest, climb, minutes;
}

public sealed class Grown
{
    public Vector3 foot;
    public float high, turn, tone, shownTo = float.MaxValue;
    public Plant plant;
    public int shape;
    public Matrix4x4? placed;
}

public enum Plant { Palm, Dome, Tiers, Spreading, Bush, Fern, Tuft, Broadleaf, Flowering, Stone }

public abstract class SongIsland
{
    public const int Cells = 1200;
    public const float Cell = 2f, HalfSide = Cells * Cell * 0.5f, WalkSpeed = 1.5f, SteepestWay = 0.7f, Graded = 0.55f, VillageRound = 55f;

    public abstract string Key { get; }
    public abstract string Name { get; }
    public abstract float HomeBearing { get; }
    protected abstract Vector2 LandingNear { get; }
    public abstract Vector2 Camp { get; }
    public abstract Vector2 Village { get; }
    public abstract Vector2 Growing { get; }
    public abstract Vector2 High { get; }
    public abstract Vector2 Anchorage { get; }
    public abstract float Clinging { get; }
    public abstract Color Stone { get; }
    public abstract Color StoneDark { get; }

    protected abstract float Before(Vector2 p);
    protected abstract float Wears(Vector2 p, float height);
    protected abstract void Waters();
    protected virtual float After(Vector2 p, float height) => height;
    public abstract float Wood(Vector2 p, float height, float slope);
    public abstract float Palms(Vector2 p, float height, float slope);
    public virtual bool Vaulted(Vector2 p, out float under, out float over)
    {
        under = over = 0f;
        return false;
    }
    public virtual void Vault(out Vector3[,] under, out Vector3[,] over) => under = over = null;
    public virtual Vector2[] ByWayOf => Array.Empty<Vector2>();

    public Vector2 Landing { get; private set; }
    public float[] heights;
    public readonly List<Stream> streams = new();
    public readonly List<Fall> falls = new();
    public readonly List<Pool> pools = new();
    public readonly List<Trail> ways = new();
    float[] shade, wayOff, waterOff;

    public static Vector2 Middle(int i, int j) => new((i + 0.5f) * Cell - HalfSide, (j + 0.5f) * Cell - HalfSide);

    public SongIsland Made()
    {
        heights = new float[Cells * Cells];
        Each((k, p) => heights[k] = Before(p));
        Rain.Wear(heights, Cells, Cell, (k, h) => Wears(Middle(k % Cells, k / Cells), h));
        var worn = (float[])heights.Clone();
        Each((k, p) => heights[k] = After(p, worn[k]));
        Waters();
        Shaded();
        waterOff = new float[Cells * Cells];
        Each((k, p) => waterOff[k] = ToWater(p));
        Landing = Shored(LandingNear);
        if (!Vaulted(High, out _, out _)) Levelled(High, 8f, 13f);
        var ledge = Ledge();
        if (ledge != null) Benched(ledge);
        for (int round = 0; round < 3; round++)
        {
            var up = Walked("", Camp, High, ByWayOf);
            if (up.steepest <= Graded) break;
            Trodden(up.line);
        }
        foreach (var (name, from, to, by) in Walks()) ways.Add(Walked(name, from, to, by));
        wayOff = new float[Cells * Cells];
        Each((k, p) =>
        {
            float off = 99f;
            if (heights[k] > 0f)
                foreach (var w in ways) off = Mathf.Min(off, Shaping.Off(w.line, p, false, out _));
            wayOff[k] = off;
        });
        return this;
    }

    Vector2 Shored(Vector2 near)
    {
        float best = float.MaxValue;
        var at = near;
        for (float z = -90f; z <= 90f; z += Cell)
            for (float x = -90f; x <= 90f; x += Cell)
            {
                var p = near + new Vector2(x, z);
                float h = Height(p), off = (p - near).magnitude;
                if (h < 0.25f || h > 0.7f || off >= best) continue;
                best = off;
                at = p;
            }
        return at;
    }

    protected virtual IEnumerable<(string, Vector2, Vector2, Vector2[])> Walks()
    {
        yield return ("the landing to the camp", Landing, Camp, Array.Empty<Vector2>());
        yield return ("the camp to the water", Camp, WaterDrawn, Array.Empty<Vector2>());
        yield return ("the camp to the village", Camp, Village, Array.Empty<Vector2>());
        yield return ("the camp to the high place", Camp, High, ByWayOf);
    }

    public abstract Vector2 WaterDrawn { get; }

    static void Each(Action<int, Vector2> does) => Parallel.For(0, Cells, j =>
    {
        for (int i = 0; i < Cells; i++) does(j * Cells + i, Middle(i, j));
    });

    static float Read(float[] grid, Vector2 p)
    {
        float fx = Mathf.Clamp((p.x + HalfSide) / Cell - 0.5f, 0f, Cells - 1.001f), fy = Mathf.Clamp((p.y + HalfSide) / Cell - 0.5f, 0f, Cells - 1.001f);
        int i = (int)fx, j = (int)fy, k = j * Cells + i;
        float u = fx - i, v = fy - j;
        float low = grid[k] + (grid[k + 1] - grid[k]) * u, high = grid[k + Cells] + (grid[k + Cells + 1] - grid[k + Cells]) * u;
        return low + (high - low) * v;
    }

    public float Height(Vector2 p) => Read(heights, p);

    public float Open(Vector2 p) => Read(shade, p);

    public float WayOff(Vector2 p) => wayOff == null ? 99f : Read(wayOff, p);

    public float WaterOff(Vector2 p) => Read(waterOff, p);

    public Vector2 Falling(Vector2 p, float over = Cell) => new Vector2(Height(p + new Vector2(over, 0f)) - Height(p - new Vector2(over, 0f)), Height(p + new Vector2(0f, over)) - Height(p - new Vector2(0f, over))) / (2f * over);

    public float Slope(Vector2 p) => Falling(p).magnitude;

    float ToWater(Vector2 p)
    {
        float off = 99f;
        foreach (var s in streams) off = Mathf.Min(off, Shaping.Off(s.line, p, false, out _) - s.wide * 0.5f);
        foreach (var l in pools) off = Mathf.Min(off, (p - l.at).magnitude - l.radius);
        return off;
    }

    void Shaded()
    {
        shade = new float[Cells * Cells];
        var wide = heights;
        var sums = new float[Cells * Cells];
        foreach (int round in new[] { 4, 14, 40 })
        {
            var soft = Softened(wide, round);
            float reach = round * Cell;
            for (int k = 0; k < sums.Length; k++) sums[k] += Mathf.Clamp((soft[k] - heights[k]) / reach, -0.5f, 1.2f);
        }
        for (int k = 0; k < sums.Length; k++) shade[k] = Mathf.Clamp(1f - 0.55f * sums[k], 0.35f, 1.1f);
    }

    static float[] Softened(float[] from, int round)
    {
        var across = new float[from.Length];
        var both = new float[from.Length];
        Parallel.For(0, Cells, j =>
        {
            double sum = 0;
            for (int i = -round; i < Cells; i++)
            {
                if (i + round < Cells) sum += Mathf.Max(from[j * Cells + i + round], -3f);
                if (i - round - 1 >= 0) sum -= Mathf.Max(from[j * Cells + i - round - 1], -3f);
                if (i >= 0) across[j * Cells + i] = (float)(sum / (Mathf.Min(i + round, Cells - 1) - Mathf.Max(i - round, 0) + 1));
            }
        });
        Parallel.For(0, Cells, i =>
        {
            double sum = 0;
            for (int j = -round; j < Cells; j++)
            {
                if (j + round < Cells) sum += across[(j + round) * Cells + i];
                if (j - round - 1 >= 0) sum -= across[(j - round - 1) * Cells + i];
                if (j >= 0) both[j * Cells + i] = (float)(sum / (Mathf.Min(j + round, Cells - 1) - Mathf.Max(j - round, 0) + 1));
            }
        });
        return both;
    }

    protected Stream Run(float wide, float deep, float bank, float mouth, params Vector2[] through)
    {
        var s = new Stream { wide = wide };
        s.line.AddRange(Shaping.Curve(through, false, 3f));
        float level = float.MaxValue;
        for (int k = 0; k < s.line.Count; k++)
        {
            var p = s.line[k];
            if (k > 0 && k < s.line.Count - 1) p = s.line[k] += new Vector2(Shaping.Noise(p.x / 23f, p.y / 23f, 71), Shaping.Noise(p.x / 23f, p.y / 23f, 72)) * 3f * Mathf.Min(1f, Mathf.Min(k, s.line.Count - 1 - k) / 6f);
            level = Mathf.Min(level - 0.004f, Mathf.Max(Height(p) - 0.5f, mouth));
            s.level.Add(level);
        }
        streams.Add(s);
        Each((k, p) =>
        {
            float off = Shaping.Off(s.line, p, false, out int at);
            if (off > wide * 0.5f + bank) return;
            float bed = s.level[at] - deep, side = Mathf.Max(0f, off - wide * 0.5f);
            float cut = off < wide * 0.5f ? bed + deep * 0.8f * Mathf.Pow(off / (wide * 0.5f), 2f) : s.level[at] + side * 0.35f + side * side * 0.06f;
            heights[k] = Shaping.Least(heights[k], cut, 0.4f);
        });
        return s;
    }

    protected Pool Filled(Vector2 at, float radius, float level, float deep, float open = 1.3f)
    {
        var l = new Pool { at = at, radius = radius, level = level };
        pools.Add(l);
        Each((k, p) =>
        {
            float off = (p - at).magnitude;
            if (off > radius * 4f) return;
            float bowl = off < radius ? level - deep * (1f - off * off / (radius * radius)) : level + (off - radius) * 0.45f + Mathf.Max(0f, off - open * radius) * 6f;
            heights[k] = Mathf.Min(heights[k], bowl);
            if (off < radius * 1.25f && off >= radius) heights[k] = Mathf.Max(heights[k], level + 0.15f);
        });
        return l;
    }

    protected Fall Hung(Vector2 lip, Vector2 foot, float top, float bottom, float wide)
    {
        var f = new Fall { lip = lip, foot = foot, top = top, bottom = bottom, wide = wide };
        falls.Add(f);
        return f;
    }

    protected Trail Walked(string name, Vector2 from, Vector2 to, Vector2[] by)
    {
        var t = new Trail { name = name };
        var at = from;
        foreach (var next in new List<Vector2>(by) { to })
        {
            var part = OnFoot.Find(Surface, WetAt, at, next);
            if (t.line.Count > 0) part.RemoveAt(0);
            t.line.AddRange(part);
            at = next;
        }
        for (int k = 1; k < t.line.Count; k++)
        {
            float run = (t.line[k] - t.line[k - 1]).magnitude, up = Surface(t.line[k]) - Surface(t.line[k - 1]);
            t.metres += run;
            t.climb += Mathf.Max(0f, up);
        }
        for (float s = 0f; s < t.metres - 8f; s += 4f)
        {
            Vector2 a = At(t.line, s), b = At(t.line, s + 8f);
            t.steepest = Mathf.Max(t.steepest, Mathf.Abs(Surface(b) - Surface(a)) / 8f);
        }
        t.minutes = t.metres / WalkSpeed / 60f;
        return t;
    }

    void Levelled(Vector2 at, float round, float bank)
    {
        float level = Height(at);
        Each((k, p) => heights[k] = Mathf.Lerp(level, heights[k], Shaping.Ease(((p - at).magnitude - round) / bank)));
    }

    protected virtual List<Vector3> Ledge() => null;

    void Benched(List<Vector3> ledge)
    {
        var line = new List<Vector2>();
        foreach (var p in ledge) line.Add(new Vector2(p.x, p.z));
        for (int round = 0; round < 6; round++)
        {
            var soft = new List<Vector2>(line);
            for (int k = 1; k < line.Count - 1; k++) soft[k] = line[k] * 0.5f + (line[k - 1] + line[k + 1]) * 0.25f;
            line = soft;
        }
        var fine = Shaping.Curve(line, false, 2f);
        var level = new float[fine.Count];
        float whole = 0f, along = 0f;
        for (int k = 1; k < fine.Count; k++) whole += (fine[k] - fine[k - 1]).magnitude;
        for (int k = 0; k < fine.Count; k++)
        {
            if (k > 0) along += (fine[k] - fine[k - 1]).magnitude;
            level[k] = Mathf.Lerp(ledge[0].y, ledge[^1].y, along / whole);
        }
        Bench(fine, level);
    }

    void Bench(List<Vector2> fine, float[] level)
    {
        const float Half = 2.2f, Bank = 6.5f;
        Each((k, p) =>
        {
            if (heights[k] < 1f) return;
            float off = Shaping.Off(fine, p, false, out int at);
            if (off < Half + Bank) heights[k] = Mathf.Lerp(level[at], heights[k], Shaping.Ease((off - Half) / Bank));
        });
    }

    void Trodden(List<Vector2> line)
    {
        var fine = Shaping.Curve(line, false, 2f);
        var level = new float[fine.Count];
        for (int k = 0; k < level.Length; k++) level[k] = Surface(fine[k]);
        for (int round = 0; round < 900; round++)
            for (int k = 1; k < level.Length; k++)
            {
                if (Vaulted(fine[k], out _, out _) && Vaulted(fine[k - 1], out _, out _)) continue;
                float most = 0.46f * (fine[k] - fine[k - 1]).magnitude, step = level[k] - level[k - 1];
                if (Mathf.Abs(step) <= most) continue;
                float past = 0.5f * (step - Mathf.Sign(step) * most);
                if (k > 1) level[k - 1] += past;
                if (k < level.Length - 1) level[k] -= past;
            }
        Bench(fine, level);
    }

    public static Vector2 At(List<Vector2> line, float metres)
    {
        for (int k = 1; k < line.Count; k++)
        {
            float run = (line[k] - line[k - 1]).magnitude;
            if (metres <= run) return Vector2.Lerp(line[k - 1], line[k], run > 0f ? metres / run : 0f);
            metres -= run;
        }
        return line[^1];
    }

    bool WetAt(Vector2 p)
    {
        if (Surface(p) < 0.1f) return true;
        foreach (var l in pools)
            if ((p - l.at).magnitude < l.radius) return true;
        return false;
    }

    public float Surface(Vector2 p) => Vaulted(p, out _, out float over) ? Mathf.Max(over, Height(p)) : Height(p);

    public float Gentle(Vector2 middle, float round = VillageRound)
    {
        int all = 0, good = 0;
        for (float z = -round; z <= round; z += 5f)
            for (float x = -round; x <= round; x += 5f)
            {
                var off = new Vector2(x, z);
                if (off.magnitude > round) continue;
                all++;
                var p = middle + off;
                float h = Height(p);
                if (h > 2.5f && h < 30f && Falling(p, 5f).magnitude <= 0.3f && WaterOff(p) > 0f) good++;
            }
        return good / (float)all;
    }

    public (float land, float highest, Vector2 top) Size()
    {
        int land = 0;
        float highest = 0f;
        var top = Vector2.zero;
        for (int k = 0; k < heights.Length; k++)
        {
            if (heights[k] > 0f) land++;
            if (heights[k] <= highest) continue;
            highest = heights[k];
            top = Middle(k % Cells, k / Cells);
        }
        return (land * Cell * Cell / 10000f, highest, top);
    }

    public static SongIsland Of(string key) => key switch
    {
        "sail" => new SailIsland(),
        "sisters" => new SistersIsland(),
        "door" => new DoorIsland(),
        _ => throw new ArgumentException($"no island {key}: sail, sisters or door"),
    };

    public static readonly string[] Keys = { "sail", "sisters", "door" };
}
