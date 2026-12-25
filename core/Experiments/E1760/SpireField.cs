// The field of spires on the bank's deep shoulder (#1760), from the seed: eleven of unlike shapes, heights and widths, a few close together and the rest strewn, one with an arch; the bed heaped at their feet, the stones fallen from them (the family of #1759), the scrub on their tops, and how far any place on the water is from their stone.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class SpireField
{
    static readonly (SpireShape shape, float x, float z, float high, float round)[] Planned =
    {
        (SpireShape.Tower, 0f, 0f, 88f, 15.5f),
        (SpireShape.Needle, 48f, 26f, 57f, 7.4f),
        (SpireShape.Arch, -74f, -30f, 43f, 17f),
        (SpireShape.Fin, 92f, -58f, 66f, 12f),
        (SpireShape.Stump, 30f, -52f, 19f, 9f),
        (SpireShape.Twin, -44f, 88f, 51f, 15f),
        (SpireShape.Block, 160f, 62f, 34f, 18f),
        (SpireShape.Needle, -128f, 42f, 38f, 5.2f),
        (SpireShape.Tower, -176f, -84f, 74f, 11.5f),
        (SpireShape.Stump, -20f, -128f, 15.5f, 5.6f),
        (SpireShape.Fin, 226f, -20f, 28f, 7f),
    };

    public readonly List<Spire> spires = new();
    public readonly SandBank bank;
    public readonly Vector2 middle;
    public readonly List<LaidRock> stones = new();
    readonly SpireSpec[] specs;

    public SpireField(SandBank bank)
    {
        this.bank = bank;
        middle = bank.SpiresAt;
        var strata = new Strata(bank.seed, middle);
        specs = Planned.Select((s, k) => new SpireSpec
        {
            shape = s.shape,
            at = middle + new Vector2(s.x + 22f * (U(1, k) - 0.5f), s.z + 22f * (U(2, k) - 0.5f)),
            high = s.high * Mathf.Lerp(0.92f, 1.04f, U(3, k)),
            round = s.round * Mathf.Lerp(0.92f, 1.1f, U(4, k)),
            turn = s.shape == SpireShape.Arch ? -18f + 36f * U(5, k) : 360f * U(5, k),
            bed = s.shape == SpireShape.Arch ? -5f : -8.5f,
            seed = bank.seed * 1000 + 17 * k,
            strata = strata,
        }).ToArray();
        spires.AddRange(specs.AsParallel().AsOrdered().Select(s => new Spire(s)));
        bank.under = Heaped;
    }

    float U(int what, int k) => Seeded.Unit(bank.seed, 17500 + what, k);

    public float Heaped(Vector2 p)
    {
        if ((p - middle).sqrMagnitude > 420f * 420f) return -1e9f;
        float best = -1e9f;
        foreach (var s in spires)
        {
            float r = (p - s.spec.at).magnitude;
            if (r > s.reach + 60f) continue;
            float off = Mathf.Max(0f, s.Whole(new Vector3(p.x - s.spec.at.x, -2.5f, p.y - s.spec.at.y)));
            float heap = Mathf.Lerp(-2.6f, -9.5f, Mathf.Pow(Mathf.Clamp01(off / 36f), 0.8f)) + 0.7f * RockNoise.At(p.x / 7f, p.y / 7f, 5);
            if (s.spec.shape == SpireShape.Arch)
            {
                var o = p - s.HoleAt;
                float aside = Mathf.Abs(Vector2.Dot(o, new Vector2(s.HoleWay.y, -s.HoleWay.x)));
                heap = Mathf.Lerp(heap, Mathf.Min(heap, -3.4f), Shaping.Between(9f, 4f, aside));
            }
            best = Mathf.Max(best, heap);
        }
        return best;
    }

    public void Fallen(OneRock[] of)
    {
        float Ground(Vector2 p) => bank.At(p).high;
        var laying = new OneRockLaid(of, bank.seed, Ground, _ => true);
        foreach (var (s, k) in spires.Select((s, k) => (s, k)))
        {
            int many = 7 + (int)(s.spec.round * 0.9f), heavy = (int)(360f * U(10, k));
            for (int j = 0; j < many; j++)
            {
                int id = k * 100 + j;
                float a = heavy + 200f * (U(11, id) + U(12, id) - 1f), big = Mathf.Lerp(0.7f, 3.9f, U(13, id) * U(14, id));
                var way = new Vector2(Mathf.Cos(a * Mathf.Deg2Rad), Mathf.Sin(a * Mathf.Deg2Rad));
                float r = 0f;
                while (r < 70f && s.Off(new Vector3(way.x * r, 0f, way.y * r)) < 0.2f + big * 0.4f) r += 0.7f;
                var p = s.spec.at + way * (r + 7f * U(15, id) * U(16, id));
                if (spires.Any(o => o.spec.shape == SpireShape.Arch && Mathf.Abs(Vector2.Dot(p - o.HoleAt, new Vector2(o.HoleWay.y, -o.HoleWay.x))) < 6.5f + big && (p - o.HoleAt).magnitude < 60f)) continue;
                laying.Lay(p, big, 0.36f, 0.8f, new OneRockLaid.Mix(U(17, id) < 0.5f ? OneRockLaid.Broken : OneRockLaid.Weathered, OneRockLaid.Slab));
            }
        }
        for (int j = 0; j < laying.rocks.Count; j++)
        {
            var r = laying.rocks[j];
            float wants = Mathf.Lerp(-1.3f, 0.5f, U(18, j)) * r.size * 0.75f;
            if (U(19, j) < 0.6f && r.at.y < wants && r.size > 1f) r.at.y = Mathf.Max(r.at.y, Mathf.Min(wants, r.at.y + 1.6f * r.size));
            stones.Add(r);
        }
    }

    public (byte[] off, int n, Vector2 lo, float step) Waterline(OneRock[] of)
    {
        const int n = 720;
        const float step = 1f;
        var lo = middle - Vector2.one * (n * step / 2f);
        var told = new byte[n * n * 2];
        System.Threading.Tasks.Parallel.For(0, n, j =>
        {
            for (int i = 0; i < n; i++)
            {
                var p = lo + new Vector2(i + 0.5f, j + 0.5f) * step;
                for (int level = 0; level < 2; level++)
                {
                    float y = level == 0 ? -SandBank.Tide : SandBank.Tide, best = 12f;
                    foreach (var s in spires)
                        if ((p - s.spec.at).magnitude < s.reach + 14f) best = Mathf.Min(best, s.Off(new Vector3(p.x - s.spec.at.x, y, p.y - s.spec.at.y)));
                    foreach (var r in stones)
                        if ((new Vector2(r.at.x, r.at.z) - p).magnitude < 12f + 2.2f * r.size) best = Mathf.Min(best, of[r.which].off.Of(r.Into(new Vector3(p.x, y, p.y))) * r.size);
                    told[(j * n + i) * 2 + level] = (byte)Mathf.RoundToInt(Mathf.Clamp01((best + 1f) / 13f) * 255f);
                }
            }
        });
        return (told, n, lo, step);
    }

    public static List<LaidRock> Stacked(Spire s, OneRock[] of)
    {
        var laid = new List<LaidRock>();
        float U(int what, int k) => Seeded.Unit(s.spec.seed, 17900 + what, k);
        int id = 0;
        for (float y = s.spec.bed; y < s.spec.high;)
        {
            float size = Mathf.Lerp(2.4f, 4.6f, U(1, id)) * Mathf.Clamp(s.spec.round / 11f, 0.7f, 1.6f);
            int round = Mathf.Max(3, Mathf.RoundToInt(2f * Mathf.PI * s.spec.round / (size * 2.3f)));
            for (int k = 0; k < round; k++, id++)
            {
                float a = 360f * (k + 0.6f * U(2, id)) / round, r = 0f;
                var way = new Vector3(Mathf.Cos(a * Mathf.Deg2Rad), 0f, Mathf.Sin(a * Mathf.Deg2Rad));
                while (r < 60f && s.Whole(new Vector3(way.x * r, y, way.z * r)) < 0f) r += 0.6f;
                if (r < 0.5f) continue;
                laid.Add(new LaidRock { at = way * Mathf.Max(0f, r - size * 0.75f) + Vector3.up * (y + size * (U(3, id) - 0.5f)), size = size * Mathf.Lerp(0.8f, 1.25f, U(4, id)), which = U(5, id) < 0.8f ? 0 : 3, mirrored = U(6, id) < 0.5f, turn = Quaternion.Euler(0f, -a + 90f + 30f * (U(7, id) - 0.5f), 0f) * Quaternion.Euler(0f, 0f, 24f * (U(8, id) - 0.5f)) * Quaternion.Euler(90f * (int)(4f * U(9, id)) + 20f * U(10, id), 0f, 0f) });
            }
            y += size * 1.35f;
        }
        return laid;
    }
}
