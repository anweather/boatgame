using System;
using System.Collections.Generic;
using UnityEngine;

// How far a point lies from a cliff's rock, read out of the face once it has settled (C184): a bound, positive in the air and negative in the rock, never more than the true distance; near a surface its height over it by the slope there, further off the most of all the rows and heights within each of Reaches, and round the fallen blocks (chipped, kept by 8 m along the cliff) and the cuts through it.
public sealed class CliffDistance
{
    static readonly float[] Reaches = { 2f, 8f, 32f };
    const float Dz = CliffFace.Dz, Dg = CliffFace.Dg, Ds = CliffFace.Ds, Far = CliffFace.Far, FacetSlope = CliffJoints.FacetSlope;

    readonly CliffFace face;
    readonly CliffJoints joints;
    readonly int seed, salt, ns, nz, gs, gn, blockCount;
    readonly float zLow;
    readonly float[] front;
    readonly List<CliffFace.FallenBlock> blocks;
    readonly float[] frontSlope, topSlope, floorSlope;
    readonly float[][] frontMost, topMost, floorMost;
    readonly List<int>[] blockBuckets;

    public CliffDistance(CliffFace face)
    {
        this.face = face;
        joints = face.joints;
        (seed, salt, ns, nz, gs, gn, zLow, front, blocks) = (face.seed, face.salt, face.ns, face.nz, face.gs, face.gn, face.zLow, face.front, face.blocks);
        float[] top = face.top, floor = face.floor;
        frontSlope = FrontSlopes();
        topSlope = Slopes(top);
        floorSlope = Slopes(floor);
        frontMost = new float[Reaches.Length][];
        topMost = new float[Reaches.Length][];
        floorMost = new float[Reaches.Length][];
        for (int r = 0; r < Reaches.Length; r++)
        {
            frontMost[r] = Dilate(front, ns, nz, Mathf.CeilToInt(Reaches[r] / Ds), Mathf.CeilToInt(Reaches[r] / Dz));
            topMost[r] = Dilate(top, gs, gn, Mathf.CeilToInt(Reaches[r] / Dg), Mathf.CeilToInt(Reaches[r] / Dg));
            floorMost[r] = Dilate(floor, gs, gn, Mathf.CeilToInt(Reaches[r] / Dg), Mathf.CeilToInt(Reaches[r] / Dg));
        }
        blockBuckets = new List<int>[Mathf.CeilToInt(face.frame.length / 8f) + 1];
        for (int j = 0; j < blocks.Count; j++)
        {
            var b = blocks[j];
            Chip(b, j);
            float r = 0.5f * Mathf.Sqrt(b.along * b.along + b.outward * b.outward);
            int a0 = Mathf.Clamp(Mathf.FloorToInt((b.s - r) / 8f), 0, blockBuckets.Length - 1), a1 = Mathf.Clamp(Mathf.FloorToInt((b.s + r) / 8f), 0, blockBuckets.Length - 1);
            for (int a = a0; a <= a1; a++) (blockBuckets[a] ??= new List<int>()).Add(j);
        }
        blockCount = blocks.Count;
    }

    float Grid(float[] g, float s, float n) => face.Grid(g, s, n);

    float TopAt(float s, float n) => face.TopAt(s, n);

    float FloorAt(float s, float n) => face.FloorAt(s, n);

    float Front(float s, float z) => face.Front(s, z);

    static float Sq(float x) => x * x;

    float[] FrontSlopes()
    {
        var slope = new float[ns * nz];
        for (int i = 0; i < ns; i++)
            for (int k = 0; k < nz; k++)
            {
                float most = 0f;
                for (int di = -1; di <= 1; di++)
                    for (int dk = -1; dk <= 1; dk++)
                    {
                        int a = i + di, b = k + dk;
                        if (a < 0 || b < 0 || a >= ns - 1 || b >= nz - 1) continue;
                        float f = front[a * nz + b];
                        float ls = Mathf.Abs(front[(a + 1) * nz + b] - f) / Ds * 1.6f + FacetSlope, lz = Mathf.Abs(front[a * nz + b + 1] - f) / Dz * 1.3f;
                        most = Mathf.Max(most, ls * ls + lz * lz);
                    }
                slope[i * nz + k] = Mathf.Sqrt(1f + most);
            }
        return slope;
    }

    float FrontSlope(float s, float z)
    {
        float fi = Mathf.Clamp(s / Ds, 0f, ns - 1.001f), fk = Mathf.Clamp((z - zLow) / Dz - 0.5f, 0f, nz - 1.001f);
        int i = (int)fi, k = (int)fk;
        float ti = fi - i, tk = fk - k;
        int c = i * nz + k;
        return Mathf.Lerp(Mathf.Lerp(frontSlope[c], frontSlope[c + 1], tk), Mathf.Lerp(frontSlope[c + nz], frontSlope[c + nz + 1], tk), ti);
    }

    static Vector3 Abs(Vector3 v) => new(Mathf.Abs(v.x), Mathf.Abs(v.y), Mathf.Abs(v.z));

    float FaceAt(float s, float z)
    {
        int i = Mathf.Clamp(Mathf.RoundToInt(s / Ds), 0, ns - 1), k = Mathf.Clamp(face.RowOf(z), 0, nz - 1);
        int b = face.bedOf[i * nz + k];
        var kind = face.beds.beds[b].kind;
        if (!CliffJoints.Columned(kind)) return Front(s, z);
        int j = joints.ColumnAt(b, s, z, out float edge, out _, out int beside, out float foot);
        float mine = Front(joints.CentreAt(b, j, z), z) - joints.Facet(b, j, foot);
        float r = CliffJoints.Round(kind);
        if (edge >= r) return mine;
        float other = Front(joints.CentreAt(b, beside, z), z) - joints.Facet(b, beside, foot);
        float t = 0.5f + 0.5f * edge / r;
        t = t * t * (3f - 2f * t);
        float low = Mathf.Min(mine, other), high = Mathf.Max(mine, other);
        return mine >= other ? Mathf.Lerp(low, high, t) : Mathf.Lerp(high, low, t);
    }

    void Chip(CliffFace.FallenBlock b, int j)
    {
        b.chipA = Chipped(j, 80);
        b.chipB = Chipped(j, 84);
        b.cutA = Mathf.Lerp(0.25f, 0.45f, Seeded.Unit(seed, salt + 88, j));
        b.cutB = Mathf.Lerp(0.3f, 0.5f, Seeded.Unit(seed, salt + 89, j));
    }

    Vector3 Chipped(int j, int k)
    {
        var d = new Vector3(Seeded.Unit(seed, salt + k, j) * 2f - 1f, Seeded.Unit(seed, salt + k + 1, j) * 1.4f - 0.2f, Seeded.Unit(seed, salt + k + 2, j) * 2f - 1f);
        return d.sqrMagnitude < 1e-4f ? Vector3.up : d.normalized;
    }

    static float[] Dilate(float[] a, int rows, int cols, int ra, int rb)
    {
        var across = new float[a.Length];
        var line = new float[Mathf.Max(rows, cols)];
        var ahead = new float[line.Length];
        var behind = new float[line.Length];
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++) line[j] = a[i * cols + j];
            Widen(line, cols, rb, ahead, behind);
            for (int j = 0; j < cols; j++) across[i * cols + j] = line[j];
        }
        var both = new float[a.Length];
        for (int j = 0; j < cols; j++)
        {
            for (int i = 0; i < rows; i++) line[i] = across[i * cols + j];
            Widen(line, rows, ra, ahead, behind);
            for (int i = 0; i < rows; i++) both[i * cols + j] = line[i];
        }
        return both;
    }

    static void Widen(float[] line, int count, int reach, float[] ahead, float[] behind)
    {
        int w = 2 * reach + 1;
        for (int i = 0; i < count; i++) ahead[i] = i % w == 0 ? line[i] : Mathf.Max(ahead[i - 1], line[i]);
        for (int i = count - 1; i >= 0; i--) behind[i] = i == count - 1 || (i + 1) % w == 0 ? line[i] : Mathf.Max(behind[i + 1], line[i]);
        for (int i = 0; i < count; i++) line[i] = Mathf.Max(behind[Mathf.Max(0, i - reach)], ahead[Mathf.Min(count - 1, i + reach)]);
    }

    float[] Slopes(float[] g)
    {
        var l = new float[gs * gn];
        for (int a = 0; a < gs; a++)
            for (int b = 0; b < gn; b++)
            {
                float most = 0f;
                for (int da = -1; da <= 1; da++)
                    for (int db = -1; db <= 1; db++)
                    {
                        int x = a + da, y = b + db;
                        if (x < 0 || y < 0 || x >= gs - 1 || y >= gn - 1) continue;
                        float f = g[x * gn + y];
                        float ls = Mathf.Abs(g[(x + 1) * gn + y] - f) / Dg * 1.3f, ln = Mathf.Abs(g[x * gn + y + 1] - f) / Dg;
                        most = Mathf.Max(most, ls * ls + ln * ln);
                    }
                l[a * gn + b] = Mathf.Sqrt(1f + most);
            }
        return l;
    }

    public float Rock(float s, float n, float z)
    {
        float t = TopAt(s, n), f = FaceAt(s, z), fl = FloorAt(s, n);
        float dTop = Bound(z - t, (z - t) / Grid(topSlope, s, n), z, topMost, g => Grid(g, s, n));
        float dFace = Bound(n - f, (n - f) / FrontSlope(s, z), n, frontMost, g => Rows(g, s, z));
        float d = Mathf.Max(dTop, dFace);
        float dFloor = Bound(z - fl, (z - fl) / Grid(floorSlope, s, n), z, floorMost, g => Grid(g, s, n));
        d = Mathf.Min(d, dFloor);
        d = Mathf.Min(d, Blocks(s, n, z));
        foreach (var cut in face.cuts) d = Mathf.Max(d, -cut.Distance(s, n, z));
        return d;
    }

    public CliffPart PartAt(float s, float n, float z)
    {
        float top = Mathf.Abs(z - TopAt(s, n)), face = Mathf.Abs(n - FaceAt(s, z)), floor = Mathf.Abs(z - FloorAt(s, n)), block = Mathf.Abs(Blocks(s, n, z));
        float least = Mathf.Min(Mathf.Min(top, face), Mathf.Min(floor, block));
        if (least == block) return CliffPart.Block;
        if (least == face) return CliffPart.Face;
        if (least == floor) return CliffPart.Floor;
        return CliffPart.Top;
    }

    float Bound(float over, float local, float at, float[][] most, Func<float[], float> highest)
    {
        if (over <= 0f) return local;
        float d = Mathf.Min(local, 0.5f);
        for (int r = 0; r < Reaches.Length; r++) d = Mathf.Max(d, Mathf.Min(at - highest(most[r]), Reaches[r]));
        return d;
    }

    float Rows(float[] g, float s, float z)
    {
        float fi = Mathf.Clamp(s / Ds, 0f, ns - 1.001f), fk = Mathf.Clamp((z - zLow) / Dz - 0.5f, 0f, nz - 1.001f);
        int i = (int)fi, k = (int)fk;
        int c = i * nz + k;
        return Mathf.Max(Mathf.Max(g[c], g[c + 1]), Mathf.Max(g[c + nz], g[c + nz + 1]));
    }

    public float Void(float s, float n, float z, float face)
    {
        float f = Front(s, z);
        return Mathf.Max((f - n) / FrontSlope(s, z), n - face);
    }

    float Blocks(float s, float n, float z)
    {
        if (blockCount == 0) return Far;
        int a = Mathf.FloorToInt(s / 8f);
        if (a < 0 || a >= blockBuckets.Length || blockBuckets[a] == null) return Far;
        float best = Far;
        foreach (int j in blockBuckets[a])
        {
            var b = blocks[j];
            float r = Mathf.Deg2Rad * b.turn, c = Mathf.Cos(r), sn = Mathf.Sin(r);
            float ds = s - b.s, dn = n - b.n;
            float u = c * ds + sn * dn, v = -sn * ds + c * dn, w = z - (b.z + b.high * 0.5f);
            float round = 0.06f * Mathf.Min(b.along, Mathf.Min(b.outward, b.high));
            float qx = Mathf.Abs(u) - b.along * 0.5f + round, qy = Mathf.Abs(v) - b.outward * 0.5f + round, qz = Mathf.Abs(w) - b.high * 0.5f + round;
            float outside = Mathf.Sqrt(Sq(Mathf.Max(qx, 0f)) + Sq(Mathf.Max(qy, 0f)) + Sq(Mathf.Max(qz, 0f)));
            float d = outside + Mathf.Min(Mathf.Max(qx, Mathf.Max(qy, qz)), 0f) - round;
            var half = new Vector3(b.along, b.high, b.outward) * 0.5f;
            var at = new Vector3(u, w, v);
            d = Mathf.Max(d, Vector3.Dot(at, b.chipA) - b.cutA * Mathf.Abs(Vector3.Dot(half, Abs(b.chipA))) * 2.2f);
            d = Mathf.Max(d, Vector3.Dot(at, b.chipB) - b.cutB * Mathf.Abs(Vector3.Dot(half, Abs(b.chipB))) * 2.2f);
            best = Mathf.Min(best, d);
        }
        return best;
    }
}
