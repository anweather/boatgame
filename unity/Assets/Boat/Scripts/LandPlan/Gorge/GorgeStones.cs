// The boulders a gorge's stream has rolled round (#203): a heap in the outflow of each pool, a scatter along the banks, big ones where the walls have let go, and the small white cairn stones that lead up the way and behind the falls (D2: whoever reads them finds the cave); each a rounded lump of the same stone, laid into the chunks it lies in.
using System.Collections.Generic;
using UnityEngine;

public struct GorgeStone
{
    public Vector3 at;
    public Vector3 size;
    public float turn;
    public int salt;
    public bool cairn;
}

public sealed class GorgeStones
{
    public const float Finest = 0.18f, Near = 0.35f, Feet = 0.9f, Coarse = 2.2f, Rounded = 0.6f, Small = 0.3f, Flat = 0.55f;

    public readonly List<GorgeStone> all = new();
    readonly GorgeSolid of;

    static float LeastAt(int level) => level == CliffKey.Coarsest ? Coarse : level == CliffKey.Feet ? Feet : level == CliffKey.Near ? Near : Finest;

    public GorgeStones(GorgeSolid of)
    {
        this.of = of;
        var line = of.line;
        int seed = line.given.seed;
        float U(int k, int what) => GorgeNoise.Hash(k, what, 9, seed + 90);
        int count = Mathf.RoundToInt(line.Length * 5f);
        for (int k = 0; k < count; k++)
        {
            float s = 4f + U(k, 1) * (line.Length - 10f), sill = Mathf.Max(GorgeLine.Hump(s, 18f, 34f), GorgeLine.Hump(s, line.LowerFrom - 14f, line.LowerFrom + 4f), GorgeLine.Hump(s, line.LowerTo - 4f, line.LowerTo + 12f));
            bool lower = s > line.LowerFrom && s < line.LowerTo - 2f;
            if (lower && U(k, 2) > 0.1f || U(k, 2) > 0.45f + 0.55f * sill) continue;
            var step = line.steps[Mathf.Clamp((int)s, 0, line.Length - 1)];
            float n = Mathf.Lerp(-step.wideB, step.wideA, U(k, 3)), u = U(k, 4), size = 0.16f + 0.35f * u + 0.95f * u * u * u * u * u * u * (0.6f + 0.6f * sill);
            if (s < GorgeLine.PoolAt + GorgeLine.PoolRound - 2f)
            {
                float turn = U(k, 5) * 6.2831853f;
                float r = GorgeLine.PoolRound - 0.6f - 1.8f * U(k, 6);
                s = GorgeLine.PoolAt + r * Mathf.Cos(turn);
                n = r * Mathf.Sin(turn);
                size = Mathf.Min(size, 0.55f);
            }
            float tread = n - (step.channel + step.half + 1.3f);
            if (size > 0.3f && s > 20f && tread > -0.7f && tread < 0.9f) size = 0.24f;
            Put(s, n, size, k, U(k, 7), U(k, 8), false);
        }
        for (float s = 14f; s < line.Length - 30f; s += s < 30f ? 3.2f : 9.5f)
        {
            var step = line.steps[(int)s];
            Cairn(s, s < 24f ? Mathf.Sqrt(Mathf.Max(1f, 103f - (s - GorgeLine.PoolAt) * (s - GorgeLine.PoolAt))) : step.channel + step.half + 2.3f, (int)(s * 10f));
        }
        for (int k = 0; k < 4; k++) Cairn(4.5f - 3.1f * k, 10.2f - 2.2f * k, 900 + k);
    }

    void Cairn(float s, float n, int salt)
    {
        for (int k = 0; k < 3; k++) Put(s, n, 0.17f - 0.045f * k, salt * 7 + k, 0.4f, 0.8f, true, 0.02f + 0.17f * k);
    }

    void Put(float s, float n, float size, int salt, float turn, float flat, bool cairn, float over = 0f)
    {
        var p = of.line.Place(s, n, 0f);
        if (s < 1f)
        {
            var first = of.line.steps[0];
            var at = first.at + first.down * s + of.line.Across(0) * n;
            p = new Vector3(at.x, 0f, at.y);
        }
        float from = of.line.Water(s) + 3.2f, y = from;
        while (y > from - 9f && of.Rock(new Vector3(p.x, y, p.z)) <= 0f) y -= 0.06f;
        if (y > from - 0.1f || !cairn && size > Small && !Lies(new Vector3(p.x, y, p.z), size)) return;
        all.Add(new GorgeStone { at = new Vector3(p.x, y + size * (cairn ? 0.35f : 0.12f) + over, p.z), size = new Vector3(size * (1f + 0.35f * flat), size * (0.62f + 0.2f * flat), size), turn = turn * 6.2831853f, salt = salt, cairn = cairn });
    }

    bool Lies(Vector3 at, float size)
    {
        if (of.Out(at, 0.3f).y < Flat) return false;
        for (int k = 0; k < 4; k++)
        {
            var side = new Vector3(k == 0 ? 1f : k == 1 ? -1f : 0f, 0f, k == 2 ? 1f : k == 3 ? -1f : 0f) * (size * 0.75f);
            if (of.Rock(at + side + Vector3.up * (size * 0.8f)) > 0f || of.Rock(at + side - Vector3.up * (size * 0.5f)) < 0f) return false;
        }
        return true;
    }

    public void Into(CliffKey key, List<CliffPiece.Corner> corners, List<int> tris, List<Vector3> stands, List<int> standing)
    {
        Vector3 lo = key.Lo, hi = lo + Vector3.one * key.Size;
        foreach (var stone in all)
        {
            if (stone.at.x < lo.x || stone.at.y < lo.y || stone.at.z < lo.z || stone.at.x >= hi.x || stone.at.y >= hi.y || stone.at.z >= hi.z) continue;
            if (stone.size.x < (stone.cairn ? 0f : LeastAt(key.level)) || stone.cairn && key.level < CliffKey.Near) continue;
            int first = corners.Count, met = stands?.Count ?? 0;
            float c = Mathf.Cos(stone.turn), s = Mathf.Sin(stone.turn), open = of.Open(stone.at + Vector3.up * stone.size.y, Vector3.up);
            var fine = key.level == CliffKey.Finest && stone.size.x > Rounded ? Finer : key.level == CliffKey.Finest || stone.size.x > (key.level == CliffKey.Near ? Rounded : 1.2f) ? Fine : Plain;
            float water = 0f;
            if (of.Where(stone.at.x, stone.at.z, out float along, out _)) water = of.line.Water(along);
            for (int k = 0; k < fine.at.Length; k++)
            {
                var p = fine.at[k];
                float lump = 1f + 0.2f * GorgeNoise.At(p.x * 1.4f + stone.salt, p.y * 1.4f, p.z * 1.4f, 7) + 0.07f * GorgeNoise.At(p.x * 3.7f, p.y * 3.7f + stone.salt, p.z * 3.7f, 8);
                var q = new Vector3(p.x * stone.size.x, p.y * stone.size.y, p.z * stone.size.z) * lump;
                var way = new Vector3(p.x / stone.size.x, p.y / stone.size.y, p.z / stone.size.z).normalized;
                var at = stone.at + new Vector3(q.x * c - q.z * s, q.y, q.x * s + q.z * c);
                float wet = Mathf.Clamp01(1f - (at.y - water - 0.15f) / 0.5f);
                corners.Add(new CliffPiece.Corner { at = at, way = CliffPiece.Packed(new Vector3(way.x * c - way.z * s, way.y, way.x * s + way.z * c)), look = new Color32((byte)(255f * Mathf.Max(wet, stone.cairn ? 0f : 0.25f)), (byte)(stone.cairn ? 255 : 40 + 150 * GorgeNoise.Hash(stone.salt, 1, 2, 3)), GorgeRock.Wall, (byte)(255f * open * (0.7f + 0.3f * way.y))) });
                if (stone.size.x >= 0.35f) stands?.Add(at);
            }
            foreach (int t in fine.tris)
            {
                tris.Add(first + t);
                if (stone.size.x >= 0.35f) standing?.Add(met + t);
            }
        }
    }

    static readonly (Vector3[] at, int[] tris) Plain = Ball(1), Fine = Ball(2), Finer = Ball(3);

    static (Vector3[], int[]) Ball(int parted)
    {
        var at = new List<Vector3> { Vector3.right, Vector3.left, Vector3.up, Vector3.down, Vector3.forward, Vector3.back };
        var tris = new List<int> { 2, 4, 0, 2, 0, 5, 2, 5, 1, 2, 1, 4, 3, 0, 4, 3, 5, 0, 3, 1, 5, 3, 4, 1 };
        for (int pass = 0; pass < parted; pass++)
        {
            var known = new Dictionary<(int, int), int>();
            int Between(int a, int b)
            {
                var key = a < b ? (a, b) : (b, a);
                if (known.TryGetValue(key, out int had)) return had;
                at.Add((at[a] + at[b]).normalized);
                return known[key] = at.Count - 1;
            }
            var next = new List<int>();
            for (int t = 0; t < tris.Count; t += 3)
            {
                int a = tris[t], b = tris[t + 1], c = tris[t + 2], ab = Between(a, b), bc = Between(b, c), ca = Between(c, a);
                next.AddRange(new[] { a, ab, ca, ab, b, bc, ca, bc, c, ab, bc, ca });
            }
            tris = next;
        }
        return (at.ToArray(), tris.ToArray());
    }
}
