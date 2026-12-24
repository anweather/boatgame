// One frame's triangles followed to the screen on the processor (#1647): what the game hands the graphics card for the camera and for each of the sun's four shadow squares, drawn into a depth buffer of the hills alone and one of everything solid, so that every triangle can be told apart: out of the picture, behind a hill, smaller than two pixels, or seen; and how many pixels each part's leaves are paid for.
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

public sealed class Batch
{
    public string part;
    public IReadOnlyList<Vector3> corners;
    public IReadOnlyList<int> tris;
    public List<Matrix4x4> places;
    public Vector3 lo, hi;
    public bool casts, hides, hidden, shadowOnly, clips;
    public int draws = 1, passes = 2;

    public int Copies => places?.Count ?? 1;

    public long Triangles => (long)Copies * (tris.Count / 3);

    public static Batch Of(string part, IReadOnlyList<Vector3> corners, IReadOnlyList<int> tris, bool casts, bool hides = false)
    {
        var b = new Batch { part = part, corners = corners, tris = tris, casts = casts, hides = hides, lo = Vector3.one * float.MaxValue, hi = Vector3.one * float.MinValue };
        foreach (int k in tris)
        {
            b.lo = Vector3.Min(b.lo, corners[k]);
            b.hi = Vector3.Max(b.hi, corners[k]);
        }
        return b;
    }
}

public sealed class Tally
{
    public long camera, shadow, outside, behind, small, seen, paid, shown, tiny;
    public int draws, shadowDraws, handed;
    public readonly long[] cascades = new long[4];

    public void Add(Tally o)
    {
        camera += o.camera;
        shadow += o.shadow;
        outside += o.outside;
        behind += o.behind;
        small += o.small;
        seen += o.seen;
        paid += o.paid;
        shown += o.shown;
        tiny += o.tiny;
        draws += o.draws;
        shadowDraws += o.shadowDraws;
        handed += o.handed;
        for (int k = 0; k < 4; k++) cascades[k] += o.cascades[k];
    }
}

public sealed class Counted
{
    public const int Wide = 1920, High = 1080, ShadowTexels = 2048;
    public const float Near = 0.1f, ShadowTo = 50f;
    public static readonly float[] Splits = { 0f, 0.08f, 0.24f, 0.5f, 1f };

    readonly Vector3 eye, right, up, ahead, toSun, sunRight, sunUp;
    readonly float across, along;
    readonly int[] hills = new int[Wide * High], solid = new int[Wide * High];

    public Counted(Vector3 eye, Vector3 at, float fov, Vector3 toSun)
    {
        this.eye = eye;
        this.toSun = toSun;
        ahead = (at - eye).normalized;
        right = Vector3.Cross(Vector3.up, ahead).normalized;
        up = Vector3.Cross(ahead, right);
        along = High * 0.5f / Mathf.Tan(fov * 0.5f * Mathf.Deg2Rad);
        across = along;
        sunRight = Vector3.Cross(Mathf.Abs(toSun.y) > 0.99f ? Vector3.forward : Vector3.up, toSun).normalized;
        sunUp = Vector3.Cross(toSun, sunRight);
    }

    public bool InView(Vector3 lo, Vector3 hi)
    {
        float w = Wide * 0.5f / across, h = High * 0.5f / along;
        bool Out(Vector3 n) => Vector3.Dot(new Vector3(n.x > 0f ? hi.x : lo.x, n.y > 0f ? hi.y : lo.y, n.z > 0f ? hi.z : lo.z) - eye, n) < 0f;
        return !(Out(ahead) || Out(ahead * w + right) || Out(ahead * w - right) || Out(ahead * h + up) || Out(ahead * h - up));
    }

    public (Vector3 middle, float radius) Cascade(int k)
    {
        float from = Mathf.Max(Near, Splits[k] * ShadowTo), to = Splits[k + 1] * ShadowTo;
        float wide = Mathf.Sqrt(Wide * (float)Wide + High * (float)High) * 0.5f / along;
        float off = Mathf.Min(to, (from + to) * 0.5f * (1f + wide * wide));
        return (eye + ahead * off, Mathf.Sqrt((to - off) * (to - off) + wide * wide * to * to));
    }

    public bool InShadow(int k, Vector3 lo, Vector3 hi)
    {
        var (c, r) = Cascade(k);
        Vector3 m = (lo + hi) * 0.5f - c, e = (hi - lo) * 0.5f;
        float Reach(Vector3 n) => Mathf.Abs(n.x) * e.x + Mathf.Abs(n.y) * e.y + Mathf.Abs(n.z) * e.z;
        return Mathf.Abs(Vector3.Dot(m, sunRight)) < r + Reach(sunRight) && Mathf.Abs(Vector3.Dot(m, sunUp)) < r + Reach(sunUp) && Vector3.Dot(m, toSun) > -r - Reach(toSun);
    }

    bool Seen(Vector3 p, out Vector3 at)
    {
        var d = p - eye;
        float z = Vector3.Dot(d, ahead);
        at = new Vector3(Wide * 0.5f + across * Vector3.Dot(d, right) / z, High * 0.5f - along * Vector3.Dot(d, up) / z, 1f / z);
        return z > Near;
    }

    delegate void Each(ref Tally into, in Vector3 a, in Vector3 b, in Vector3 c, bool ahead);

    void Over(Batch b, Tally sum, Each each)
    {
        int count = b.corners.Count, whole = b.tris.Count / 3;
        var corners = b.corners as Vector3[] ?? new List<Vector3>(b.corners).ToArray();
        var tris = b.tris as int[] ?? new List<int>(b.tris).ToArray();
        int copies = b.Copies, slice = copies > 1 ? whole : 20000;
        int jobs = copies > 1 ? copies : (whole + slice - 1) / slice;
        Parallel.For(0, jobs, () => (sum: new Tally(), at: new Vector3[count], ok: new bool[count]), (job, _, own) =>
        {
            int from = copies > 1 ? 0 : job * slice, to = copies > 1 ? whole : Math.Min(whole, from + slice);
            if (copies > 1 || b.places != null)
            {
                var m = b.places[copies > 1 ? job : 0];
                for (int k = 0; k < count; k++) own.ok[k] = Seen(m.MultiplyPoint3x4(corners[k]), out own.at[k]);
            }
            else
                for (int t = from * 3; t < to * 3; t++) own.ok[tris[t]] = Seen(corners[tris[t]], out own.at[tris[t]]);
            for (int t = from; t < to; t++)
            {
                int i = tris[t * 3], j = tris[t * 3 + 1], k = tris[t * 3 + 2];
                each(ref own.sum, own.at[i], own.at[j], own.at[k], own.ok[i] && own.ok[j] && own.ok[k]);
            }
            return own;
        }, own =>
        {
            lock (sum) sum.Add(own.sum);
        });
    }

    static bool Box(in Vector3 a, in Vector3 b, in Vector3 c, out int x0, out int y0, out int x1, out int y1)
    {
        x0 = Mathf.Max(0, Mathf.CeilToInt(Mathf.Min(a.x, Mathf.Min(b.x, c.x)) - 0.5f));
        y0 = Mathf.Max(0, Mathf.CeilToInt(Mathf.Min(a.y, Mathf.Min(b.y, c.y)) - 0.5f));
        x1 = Mathf.Min(Wide - 1, Mathf.FloorToInt(Mathf.Max(a.x, Mathf.Max(b.x, c.x)) - 0.5f));
        y1 = Mathf.Min(High - 1, Mathf.FloorToInt(Mathf.Max(a.y, Mathf.Max(b.y, c.y)) - 0.5f));
        return x1 >= x0 && y1 >= y0;
    }

    static float Area(in Vector3 a, in Vector3 b, in Vector3 c) => (b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x);

    static void Pixels(in Vector3 a, in Vector3 b, in Vector3 c, Action<int, float> each)
    {
        float area = Area(a, b, c);
        if (Mathf.Abs(area) < 1e-9f || !Box(a, b, c, out int x0, out int y0, out int x1, out int y1)) return;
        for (int y = y0; y <= y1; y++)
            for (int x = x0; x <= x1; x++)
            {
                var p = new Vector3(x + 0.5f, y + 0.5f, 0f);
                float u = Area(p, b, c) / area, v = Area(a, p, c) / area, w = 1f - u - v;
                if (u < 0f || v < 0f || w < 0f) continue;
                each(y * Wide + x, u * a.z + v * b.z + w * c.z);
            }
    }

    static void Deeper(int[] into, int at, float z)
    {
        int bits = BitConverter.SingleToInt32Bits(z), was = Volatile.Read(ref into[at]);
        while (bits > was)
        {
            int now = Interlocked.CompareExchange(ref into[at], bits, was);
            if (now == was) return;
            was = now;
        }
    }

    public Dictionary<string, Tally> Of(List<Batch> batches)
    {
        var parts = new Dictionary<string, Tally>();
        Tally Part(string name) => parts.TryGetValue(name, out var t) ? t : parts[name] = new Tally();
        var drawn = batches.FindAll(b => !b.shadowOnly && !b.hidden && InView(b.lo, b.hi));
        foreach (var b in drawn)
            Over(b, new Tally(), (ref Tally _, in Vector3 i, in Vector3 j, in Vector3 k, bool ok) =>
            {
                if (!ok) return;
                Pixels(i, j, k, (at, z) =>
                {
                    if (b.hides) Deeper(hills, at, z);
                    Deeper(solid, at, z);
                });
            });
        foreach (var b in drawn)
        {
            var t = Part(b.part);
            t.draws += b.draws;
            t.handed += b.draws * b.passes;
            t.camera += b.Triangles;
            Over(b, t, (ref Tally sum, in Vector3 i, in Vector3 j, in Vector3 k, bool ok) =>
            {
                float l = Mathf.Min(i.x, Mathf.Min(j.x, k.x)), r = Mathf.Max(i.x, Mathf.Max(j.x, k.x)), top = Mathf.Min(i.y, Mathf.Min(j.y, k.y)), foot = Mathf.Max(i.y, Mathf.Max(j.y, k.y));
                if (!ok || r < 0f || l > Wide || foot < 0f || top > High)
                {
                    sum.outside++;
                    return;
                }
                float area = Mathf.Abs(Area(i, j, k)) * 0.5f;
                bool any = false, hidden = true;
                int paid = 0, shown = 0;
                Pixels(i, j, k, (at, z) =>
                {
                    any = true;
                    float bits = BitConverter.Int32BitsToSingle(hills[at]), last = BitConverter.Int32BitsToSingle(solid[at]);
                    if (z < bits * 0.999f) return;
                    hidden = false;
                    paid++;
                    if (z >= last * 0.99999f) shown++;
                });
                if (!any)
                {
                    var m = (i + j + k) / 3f;
                    int x = Mathf.Clamp(Mathf.FloorToInt(m.x), 0, Wide - 1), y = Mathf.Clamp(Mathf.FloorToInt(m.y), 0, High - 1);
                    hidden = m.z < BitConverter.Int32BitsToSingle(hills[y * Wide + x]) * 0.999f;
                }
                sum.paid += paid;
                sum.shown += shown;
                if (hidden) sum.behind++;
                else if (area < 2f) sum.small++;
                else sum.seen++;
            });
        }
        var shade = new ShadeThrown(eye, toSun);
        for (int k = 0; k < 4; k++)
        {
            foreach (var b in batches)
            {
                if (!b.casts || !shade.Falls(b.lo, b.hi) || !InShadow(k, b.lo, b.hi)) continue;
                var t = Part(b.part);
                t.shadow += b.Triangles;
                t.cascades[k] += b.Triangles;
                t.shadowDraws += b.draws;
                t.handed += b.draws;
            }
        }
        return parts;
    }
}
