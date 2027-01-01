// The stone fallen at the foot of an island's broken cliffs (#1660): a cone poured at each place along the foot, tall below a gully, steep at its head and flatter at its toe, the highest of them all kept a metre apart in tiles; behind the old face it runs on into the hollows. It never stands steeper than loose stone can beside ground that is kept, nor on the brink of a lower cliff.
using System.Collections.Generic;
using UnityEngine;

public sealed class CliffFoot
{
    public const int Wide = 32;
    const float Bucket = 16f, Widest = 21f, CutOff = 16f, CutOffInMasses = 22f, SinksFrom = 2.5f, Sinks = 5f, EasesOver = 6f, EasedDown = 7f;

    readonly struct Cone
    {
        public readonly float x, z, from, tall, reach;

        public Cone(float x, float z, float from, float tall)
        {
            this.x = x;
            this.z = z;
            this.from = from;
            this.tall = tall;
            reach = tall / BrokenCliffs.LooseLies;
        }
    }

    readonly BrokenCliffs of;
    readonly List<Cone> cones = new();
    readonly List<int>[] near;
    readonly float[][] tiles;
    readonly int across, buckets;

    public CliffFoot(BrokenCliffs of)
    {
        this.of = of;
        across = Mathf.CeilToInt(2f * of.half / Wide) + 1;
        buckets = Mathf.CeilToInt(2f * of.half / Bucket) + 1;
        tiles = new float[across * across][];
        near = new List<int>[buckets * buckets];
    }

    public void Pour(float x, float z, float from, float tall)
    {
        int i = Mathf.FloorToInt((x + of.half) / Bucket), j = Mathf.FloorToInt((z + of.half) / Bucket);
        (near[j * buckets + i] ??= new List<int>()).Add(cones.Count);
        cones.Add(new Cone(x, z, from, tall));
    }

    public void Lay()
    {
        var asked = new bool[tiles.Length];
        var some = new List<int>();
        foreach (var c in cones)
            for (int j = Tile(c.z - Widest); j <= Tile(c.z + Widest); j++)
                for (int i = Tile(c.x - Widest); i <= Tile(c.x + Widest); i++)
                {
                    if (i < 0 || j < 0 || i >= across || j >= across || asked[j * across + i]) continue;
                    asked[j * across + i] = true;
                    some.Add(j * across + i);
                }
        LowWork.For(0, some.Count, k => tiles[some[k]] = of.Faced || of.stoned ? Slumped(some[k] % across, some[k] / across) : Laid(some[k] % across, some[k] / across));
    }

    const int Many = (Wide + 1) * (Wide + 1);

    public void Tell(RockFeet into)
    {
        var at = new List<int>();
        for (int k = 0; k < tiles.Length; k++)
            if (tiles[k] != null) at.Add(k);
        into.footAt = at.ToArray();
        into.foot = new float[at.Count * Many];
        for (int k = 0; k < at.Count; k++) tiles[at[k]].CopyTo(into.foot, k * Many);
    }

    public void Take(RockFeet from)
    {
        for (int k = 0; k < from.footAt.Length; k++) System.Array.Copy(from.foot, k * Many, tiles[from.footAt[k]] = new float[Many], 0, Many);
    }

    int Tile(float v) => Mathf.FloorToInt((v + of.half) / Wide);

    float[] Laid(int ti, int tj)
    {
        const int S = Wide + 1;
        var all = new float[S * S];
        var some = new List<Cone>();
        float x0 = ti * Wide - of.half, z0 = tj * Wide - of.half;
        for (int j = Mathf.Max(0, Mathf.FloorToInt((tj * Wide - Widest) / Bucket)); j <= Mathf.Min(buckets - 1, Mathf.FloorToInt((tj * Wide + Wide + Widest) / Bucket)); j++)
            for (int i = Mathf.Max(0, Mathf.FloorToInt((ti * Wide - Widest) / Bucket)); i <= Mathf.Min(buckets - 1, Mathf.FloorToInt((ti * Wide + Wide + Widest) / Bucket)); i++)
                if (near[j * buckets + i] != null)
                    foreach (int k in near[j * buckets + i]) some.Add(cones[k]);
        for (int z = 0; z < S; z++)
            for (int x = 0; x < S; x++) all[z * S + x] = High(x0 + x, z0 + z, some);
        return all;
    }

    const int Slumps = 7;
    const float SlumpSteep = 0.9f;

    float[] Slumped(int ti, int tj)
    {
        const int S = Wide + 1, W = S + 2 * Slumps;
        float x0 = ti * Wide - of.half - Slumps, z0 = tj * Wide - of.half - Slumps;
        var some = Near(x0, z0, W);
        float[] heap = new float[W * W], face = new float[W * W];
        for (int k = 0; k < heap.Length; k++) (heap[k], face[k]) = (High(x0 + k % W, z0 + k / W, some), of.PlanedTop(x0 + k % W, z0 + k / W));
        for (int pass = 0; pass < Slumps; pass++)
        {
            var before = (float[])heap.Clone();
            for (int k = W + 1; k < W * W - W - 1; k++)
                if (before[k] > BrokenCliffs.NoHeap) heap[k] = Mathf.Min(before[k], LeastBeside(before, face, k, W) + SlumpSteep);
        }
        var all = new float[S * S];
        for (int k = 0; k < all.Length; k++) all[k] = heap[(k / S + Slumps) * W + k % S + Slumps];
        return all;
    }

    static float LeastBeside(float[] heap, float[] face, int k, int row)
    {
        float least = float.MaxValue;
        for (int c = 0; c < 4; c++)
        {
            int o = k + (c == 0 ? 1 : c == 1 ? -1 : c == 2 ? row : -row);
            least = Mathf.Min(least, Mathf.Max(heap[o], face[o]));
        }
        return least;
    }

    List<Cone> Near(float x0, float z0, float wide)
    {
        var some = new List<Cone>();
        int From(float v) => Mathf.Clamp(Mathf.FloorToInt((v + of.half) / Bucket), 0, buckets - 1);
        int i0 = From(x0 - Widest), j0 = From(z0 - Widest), many = From(x0 + wide + Widest) - i0 + 1, rows = From(z0 + wide + Widest) - j0 + 1;
        for (int k = 0; k < many * rows; k++)
            if (near[(j0 + k / many) * buckets + i0 + k % many] is { } here) some.AddRange(here.ConvertAll(one => cones[one]));
        return some;
    }

    float High(float x, float z, List<Cone> some)
    {
        bool eases = of.layers?.masses != null;
        float ground = of.Drawn(x, z), top = BrokenCliffs.NoHeap, sum = 0f, weight = 0f, nearest = Widest, risen = 0f, most = BrokenCliffs.NoHeap;
        foreach (var c in some)
        {
            float dx = x - c.x, dz = z - c.z, d = dx * dx + dz * dz;
            if (d >= Widest * Widest) continue;
            d = Mathf.Sqrt(d);
            float over = d < c.reach ? c.from + c.tall * (1f - d / c.reach) * (1f - 0.3f * d / c.reach) - ground : c.from - 0.9f * (d - c.reach) - ground;
            if (over > 0f) over *= Mathf.Clamp01((ground - c.from + 4f) * 0.5f);
            over -= 5f * Mathf.Max(0f, c.from - 3.5f - ground);
            if (eases && over < -SinksFrom) over += Sinks * (over + SinksFrom);
            if (over > (eases ? -CutOffInMasses : -CutOff)) top = of.feet ? Joined(top, ground + over, ref most) : Mathf.Max(top, ground + over);
            if (ground < c.from + c.tall || ground > c.from + 45f) continue;
            float joins = eases ? Mathf.Clamp01((ground - c.from - c.tall) / EasesOver) * Mathf.Clamp01((c.from + 45f - ground) / EasesOver) * Mathf.Clamp01((Widest - d) / EasesOver) : 1f, w = 1f / (4f + d * d) * joins;
            sum += w * w * (c.from + c.tall);
            weight += w * w;
            nearest = Mathf.Min(nearest, d + Widest * (1f - joins));
            risen = Mathf.Max(risen, joins);
        }
        if (weight > 0f)
        {
            float behind = sum / weight + BrokenCliffs.RisesIn * nearest - 1.5f * Mathf.Max(0f, nearest - 9f);
            if (eases) behind -= EasedDown * (1f - risen);
            if (behind < ground - 1f) top = Mathf.Max(top, behind);
        }
        if (top <= ground) return top;
        top = ground + (top - ground) * (1f - of.Brink(x, z));
        return Mathf.Max(ground - 0.6f, of.Clear(x, z, top));
    }

    const float Rounds = 2.2f, RoundsMost = 0.9f;

    static float Joined(float top, float with, ref float most)
    {
        most = Mathf.Max(most, with);
        float apart = Mathf.Abs(top - with), high = Mathf.Max(top, with);
        if (apart >= Rounds) return high;
        float near = 1f - apart / Rounds;
        return Mathf.Min(high + 0.25f * Rounds * near * near, most + RoundsMost);
    }

    public float At(float x, float z)
    {
        float u = x + of.half, v = z + of.half;
        int i = Mathf.FloorToInt(u / Wide), j = Mathf.FloorToInt(v / Wide);
        if (i < 0 || j < 0 || i >= across || j >= across) return BrokenCliffs.NoHeap;
        var t = tiles[j * across + i];
        if (t == null) return BrokenCliffs.NoHeap;
        u -= i * Wide;
        v -= j * Wide;
        int a = Mathf.Min(Wide - 1, (int)u), b = Mathf.Min(Wide - 1, (int)v), o = b * (Wide + 1) + a;
        u -= a;
        v -= b;
        if (Mathf.Min(Mathf.Min(t[o], t[o + 1]), Mathf.Min(t[o + Wide + 1], t[o + Wide + 2])) <= BrokenCliffs.NoHeap) return BrokenCliffs.NoHeap;
        float low = t[o] + (t[o + 1] - t[o]) * u, high = t[o + Wide + 1] + (t[o + Wide + 2] - t[o + Wide + 1]) * u;
        return low + (high - low) * v;
    }

    public float Highest(float x, float z, float step)
    {
        int parts = Mathf.CeilToInt(step);
        float most = BrokenCliffs.NoHeap;
        for (int k = 0; k < (parts + 1) * (parts + 1); k++) most = Mathf.Max(most, At(x + step * (k % (parts + 1)) / parts, z + step * (k / (parts + 1)) / parts));
        return most;
    }

    public bool Over(float x, float z, float step)
    {
        int i = Tile(x), j = Tile(z);
        if (i < 0 || j < 0 || i >= across || j >= across || (tiles[j * across + i] == null && (i + 1 >= across || tiles[j * across + i + 1] == null) && (j + 1 >= across || tiles[(j + 1) * across + i] == null))) return false;
        int parts = Mathf.CeilToInt(step);
        for (int b = 0; b <= parts; b++)
            for (int a = 0; a <= parts; a++)
            {
                float px = x + step * a / parts, pz = z + step * b / parts;
                if (At(px, pz) > of.Drawn(px, pz) + 0.02f) return true;
            }
        return false;
    }
}
