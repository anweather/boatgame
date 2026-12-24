using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The crown of the peak as a place (docs/design/studies/city-from-ground/quarters/peak-crown/): its plan, its kinds of building, its people by the hour, what glows and what stirs, and as its ground the tops of its pinnacles, far over a floor nobody sees (the cloud lies between).
public sealed class PeakDrawn : ITestGround
{
    public static readonly MadePlace[] Places =
    {
        new(PeakCrown.Key, PeakCrown.Settlement, () => new PeakDrawn(), new PlaceKit(PeakKit.Kinds, PeakKit.Make, PeakKit.Said, PeakKit.Features))
        {
            people = () => PeakCrown.Plan.houses.Sum(h => h.people),
            folk = CrownFolk.At,
            glows = new PlaceGlow[] { new(CrownParts.Horn, 0.5f), new(CrownParts.Flame, 1.1f, burns: true) },
            heights = () => Walked(),
            stirs = () =>
            {
                _ = PeakCrown.Settlement();
                return PeakWorks.Moving.ToArray();
            },
            afar = PeakAfar.Seen,
            wholeUnderfoot = true,
            aloft = true,
        },
    };

    static IEnumerable<(string name, Vector3[] line, float half)> Walked()
    {
        var p = PeakCrown.Plan;
        foreach (var w in p.ways)
        {
            var h = w.door ? p.houses.First(x => w.name == $"to {x.name}") : null;
            var within = h == null ? default : h.Door - h.front * (h.kit == PeakKit.Watch ? 1.9f : 1.15f);
            yield return (w.name, h == null ? w.line : w.line.Append(new Vector3(within.x, h.floor + (h.kit == PeakKit.Watch ? 0.31f : PeakKit.FloorTop), within.y)).ToArray(), w.half);
        }
        foreach (var b in p.bridges) yield return (b.name, Enumerable.Range(0, 25).Select(k => b.At(k / 24f)).ToArray(), b.half);
        foreach (var s in p.stairs) yield return (s.name, Enumerable.Range(0, 97).Select(k => s.At(k / 96f)).ToArray(), s.wide * 0.5f);
    }

    static readonly ConcurrentDictionary<(int, int), float> stands = new();

    const float Nowhere = -64f, Span = 600f, Grain = 0.5f;

    static readonly Lazy<float[]> grid = new(() =>
    {
        int n = (int)(Span / Grain) + 1;
        var h = new float[n * n];
        var p = PeakCrown.Plan;
        LowWork.For(0, n, j =>
        {
            for (int i = 0; i < n; i++) h[j * n + i] = Mathf.Max(Nowhere, PeakCrown.TopAt(p, new Vector2(i * Grain, j * Grain)));
        });
        return h;
    });

    public string Key => PeakCrown.Key;
    public float Size => Span;
    public float Water => -60f;
    public float Stands(float x, float z) => stands.GetOrAdd((Mathf.RoundToInt(x * 0.5f), Mathf.RoundToInt(z * 0.5f)), at => CrownRock.Stands(PeakCrown.Plan, new Vector2(at.Item1 * 2f, at.Item2 * 2f)));
    public float WaterAt(float x, float z) => float.NegativeInfinity;
    public float Folded(float v) => v;
    public float Height(float x, float z)
    {
        int n = (int)(Span / Grain) + 1;
        float u = Mathf.Clamp(x / Grain, 0f, n - 1.001f), v = Mathf.Clamp(z / Grain, 0f, n - 1.001f);
        int i = (int)u, j = (int)v;
        var h = grid.Value;
        float a = h[j * n + i], b = h[j * n + i + 1], c = h[(j + 1) * n + i], d = h[(j + 1) * n + i + 1];
        if (Mathf.Min(Mathf.Min(a, b), Mathf.Min(c, d)) <= Nowhere + 0.01f) return h[Mathf.RoundToInt(v) * n + Mathf.RoundToInt(u)];
        return Mathf.Lerp(Mathf.Lerp(a, b, u - i), Mathf.Lerp(c, d, u - i), v - j);
    }

    public TestPalette Palette => new(new Color(0.4f, 0.43f, 0.22f), new Color(0.56f, 0.5f, 0.29f), new Color(0.66f, 0.56f, 0.36f), new Color(0.5f, 0.45f, 0.36f), new Color(0.4f, 0.37f, 0.32f), new Color(0.6f, 0.56f, 0.48f), new Color(0.6f, 0.58f, 0.55f),
        new Color(0.62f, 0.58f, 0.5f), new Color(0.9f, 0.9f, 0.88f), new Color(0.72f, 0.66f, 0.54f));

    public static float Green(Vector2 at)
    {
        var s = PeakCrown.Plan.Of(PeakCrown.Saddle);
        float far = Vector2.Distance(at, s.at), broken = TestGround.Noise(at.x / 2.1f, at.y / 2.1f, 9701);
        float green = Mathf.Max(Mathf.Clamp01((13.4f + 1.4f * broken - far) / 1.6f), 0.8f * Mathf.Clamp01((TestGround.Noise(at.x / 5.2f, at.y / 5.2f, 9703) + 0.4f * broken + 0.24f) / 0.3f));
        foreach (var (name, dx, dz, round) in new[] { (PeakCrown.Goats, -2f, -13f, 5f), (PeakCrown.Goats, 9f, 3f, 6f), (PeakCrown.Goats, -7f, 10f, 5f), (PeakCrown.Weavers, -5f, 12f, 4.5f), (PeakCrown.Crown, 16f, 6f, 8f), (PeakCrown.Crown, 6f, -24f, 6f), (PeakCrown.Tooth, -3f, 4f, 4f), (PeakCrown.Kites, -5f, 3f, 5f), (PeakCrown.Nets, -1f, 9f, 5f) })
            green = Mathf.Max(green, 0.75f * Mathf.Clamp01((round * (1f + 0.35f * broken) - Vector2.Distance(at, PeakCrown.Plan.Of(name).at + new Vector2(dx, dz))) / 1.4f));
        foreach (var w in PeakCrown.Plan.ways)
            for (int i = 1; i < w.line.Length && green > 0f; i++)
            {
                Vector2 a = new(w.line[i - 1].x, w.line[i - 1].z), ab = new Vector2(w.line[i].x, w.line[i].z) - a;
                float off = Vector2.Distance(at, a + ab * Mathf.Clamp01(Vector2.Dot(at - a, ab) / Mathf.Max(1e-4f, ab.sqrMagnitude))) - w.half;
                green *= Mathf.Clamp01((off - 0.05f) / 0.5f);
            }
        foreach (var h in PeakCrown.Plan.houses) green *= Mathf.Clamp01((Vector2.Distance(h.at, at) - Mathf.Max(h.wide, h.deep) * 0.5f - 0.2f) / 0.5f);
        return green;
    }

    public TestLook Look(float x, float z, float height, float slope, float hollow)
    {
        if (height < -50f) return new TestLook(0f, 0f, 0f, 0f, 0f, 0f, 1f);
        float green = slope > 0.8f ? 0f : Green(new Vector2(x, z));
        return new TestLook(0f, 0f, 0f, 0.1f * (1f - green), 0.5f + 0.4f * TestGround.Noise(x / 6f, z / 6f, 9702), 0.3f, 0.9f * (1f - green));
    }

    public TestGroundScatter Scatter() => new();
}

public static class PeakAfar
{
    public static IEnumerable<(Vector3 a, Vector3 b, Vector3 c, Color colour)> Seen()
    {
        var rock = new[] { new Color(0.62f, 0.57f, 0.49f), new Color(0.54f, 0.5f, 0.44f), new Color(0.7f, 0.65f, 0.55f) };
        var p = PeakCrown.Plan;
        IEnumerable<(Vector3, Vector3, Vector3, Color)> Cone(Vector2 at, float top, float bottom, float r0, float grow, int sides, int rows, int seed, float rough, Func<float, float> first = null)
        {
            Vector3 P(int i, int j)
            {
                float a = 2f * Mathf.PI * (i % sides) / sides, v = j / (float)rows, y = Mathf.Lerp(top, bottom, Mathf.Pow(v, 1.2f)), down = top - y, r = (first != null ? first(a) : r0) + grow * down + 0.0011f * grow * down * down;
                float rib = Mathf.Abs(TestGround.Noise(6f * Mathf.Cos(a) + 3f * seed, 6f * Mathf.Sin(a) + y / 170f, seed)) * 2f - 1f, fine = TestGround.Noise(17f * Mathf.Cos(a), 17f * Mathf.Sin(a) + y / 40f, seed + 1);
                r *= 1f + (j == 0 ? 0f : rough) * (0.5f * rib + 0.22f * fine);
                return new Vector3(at.x + Mathf.Sin(a) * Mathf.Max(0.1f, r), y, at.y + Mathf.Cos(a) * Mathf.Max(0.1f, r));
            }
            for (int i = 0; i < sides; i++)
                for (int j = 0; j < rows; j++)
                {
                    var c = rock[Mathf.Abs((i * 7 + j * 13 + seed) * 31 % 7) % 3];
                    yield return (P(i, j), P(i + 1, j), P(i + 1, j + 1), c);
                    yield return (P(i, j), P(i + 1, j + 1), P(i, j + 1), c);
                }
        }
        foreach (var s in p.stacks)
            foreach (var t in Cone(s.at, CrownRock.Foot + 1.5f, -1150f, s.round, 0.17f, 40, 26, s.seed, 0.3f, a => s.Rim(new Vector2(Mathf.Sin(a), Mathf.Cos(a))) * 1.05f + Mathf.Max(0f, 0.0011f * Mathf.Pow(s.terraces.Max(t => t.level) - CrownRock.Foot, 2f) - s.waist * s.round * 0f) * 0.9f)) yield return t;
        foreach (var t in Cone(new Vector2(300f, 285f), -150f, -1150f, 26f, 0.62f, 64, 26, 401, 0.42f)) yield return t;
        foreach (var (x, z, top, wide, seed) in new[] { (-4200f, 1500f, -330f, 0.75f, 501), (-6900f, -2600f, -420f, 0.9f, 502), (2600f, 5200f, -380f, 0.8f, 503), (8200f, 2100f, -250f, 0.8f, 504), (5400f, -5200f, -430f, 1f, 505), (-1500f, -7400f, -360f, 0.8f, 506), (-9500f, 5200f, -180f, 0.7f, 507), (-3300f, 700f, -470f, 0.8f, 508) })
            foreach (var t in Cone(new Vector2(x, z), top, -1200f, 6f, wide, 22, 9, seed, 0.75f)) yield return t;
    }
}
