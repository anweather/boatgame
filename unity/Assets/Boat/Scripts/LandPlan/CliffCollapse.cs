using System;
using System.Collections.Generic;
using UnityEngine;

// Rock falling from a cliff that is undercut (C184): row on row upward, each joint's column (CliffJoints) that hangs out over what holds it by more than its bed bears falls back along the bed's own spacing of joints as far as that bed goes up, and is asked again above; hard beds leave blocks at the foot, the rest talus. A bed with wide joints bridges a gap from beside it. Made once the face's hardness is set, for what each place holds is worked out here.
public sealed class CliffCollapse
{
    public const float Bridge = 2f, BridgeJoint = 2f, DykeHolds = 1.5f;
    public const int MostBlocksPer10m = 3;
    const float Dz = CliffFace.Dz, Ds = CliffFace.Ds, Far = CliffFace.Far, FrostDepth = CliffFace.FrostDepth;

    readonly CliffFace face;
    readonly CliffBeds beds;
    readonly int seed, salt, ns, nz, bLow, nb;
    readonly float zHigh;
    readonly float[] front, topZ, hardness, talus;
    readonly short[] bedOf;
    readonly List<CliffFace.FallenBlock> blocks;
    readonly int[] runTop, checkTo;
    readonly float[] support, ahead, behind, held;
    readonly long[] keys;
    readonly bool[] bridged;
    int fellTo;

    public CliffCollapse(CliffFace face)
    {
        this.face = face;
        (beds, seed, salt, ns, nz, zHigh) = (face.beds, face.seed, face.salt, face.ns, face.nz, face.zHigh);
        (front, topZ, hardness, talus, bedOf, blocks) = (face.front, face.topZ, face.hardness, face.talus, face.bedOf, face.blocks);
        support = new float[ns];
        ahead = new float[ns];
        behind = new float[ns];
        checkTo = new int[ns];
        keys = new long[ns * nz];
        held = new float[ns * nz];
        bridged = new bool[ns * nz];
        bLow = int.MaxValue;
        int bHigh = int.MinValue;
        foreach (short b in bedOf)
        {
            bLow = Mathf.Min(bLow, b);
            bHigh = Mathf.Max(bHigh, b);
        }
        nb = bHigh - bLow + 1;
        runTop = new int[ns * nb];
        for (int i = 0; i < ns; i++)
            for (int k = 0; k < nz; k++) runTop[i * nb + bedOf[i * nz + k] - bLow] = k;
        for (int i = 0; i < ns; i++)
            for (int k = 0; k < nz; k++)
            {
                keys[i * nz + k] = Key(i, k);
                held[i * nz + k] = BedOf(i, k).Holds * Mathf.Min(hardness[i], DykeHolds);
                bridged[i * nz + k] = BedOf(i, k).joint >= BridgeJoint;
            }
    }

    float Row(int k) => face.Row(k);

    int RowOf(float z) => face.RowOf(z);

    CliffBed BedOf(int i, int k) => face.BedOf(i, k);

    float Holds(int i, int k)
    {
        var bed = BedOf(i, k);
        float h = bed.Holds * Mathf.Min(hardness[i], DykeHolds);
        if (Row(k) > topZ[i] - FrostDepth) h *= 0.5f;
        return h;
    }

    public void Fall(Func<int, float> random, float changedTo)
    {
        int reach = Mathf.RoundToInt(Bridge / Ds);
        float highest = 0f;
        for (int i = 0; i < ns; i++) highest = Mathf.Max(highest, topZ[i]);
        int kFrom = Mathf.Max(1, RowOf(CliffFace.WaveLow - 1f)), kTo = Mathf.Min(nz - 1, RowOf(highest));
        int ceiling = changedTo >= zHigh ? kTo : RowOf(changedTo);
        for (int i = 0; i < ns; i++) checkTo[i] = ceiling;
        int reachTo = ceiling;
        for (int k = kFrom; k <= kTo && k <= reachTo; k++)
        {
            int needed = 0;
            for (int i = 0; i < ns; i++)
                if (k <= checkTo[i]) needed++;
            if (needed == 0) continue;
            if (needed * 4 > ns) Widest(k - 1, reach);
            else
                for (int i = 0; i < ns; i++)
                    if (k <= checkTo[i]) support[i] = Support(i, k - 1, reach);
            int start = -1, count = 0;
            long id = long.MinValue;
            float overhang = 0f, holds = 0f;
            for (int i = 0; i <= ns; i++)
            {
                bool has = i < ns && k <= checkTo[i] && Row(k) < topZ[i];
                long here = has ? keys[i * nz + k] : long.MinValue;
                if (count > 0 && (!has || here != id))
                {
                    if (overhang > holds / count)
                    {
                        Fail(k, start, i, id, random);
                        for (int j = Mathf.Max(0, start - reach); j < Mathf.Min(ns, i + reach); j++) checkTo[j] = Mathf.Max(checkTo[j], fellTo + 1);
                        reachTo = Mathf.Max(reachTo, fellTo + 1);
                    }
                    count = 0;
                    overhang = 0f;
                    holds = 0f;
                }
                if (!has) continue;
                if (count == 0)
                {
                    start = i;
                    id = here;
                }
                float under = bridged[i * nz + k] ? support[i] : front[i * nz + k - 1];
                overhang = Mathf.Max(overhang, front[i * nz + k] - under);
                holds += Row(k) > topZ[i] - FrostDepth ? held[i * nz + k] * 0.5f : held[i * nz + k];
                count++;
            }
        }
    }

    float Support(int i, int k, int reach)
    {
        float most = -Far;
        int a = Mathf.Max(0, i - reach), b = Mathf.Min(ns - 1, i + reach);
        for (int j = a; j <= b; j++)
            if (hardness[j] == hardness[i]) most = Mathf.Max(most, front[j * nz + k]);
        return most;
    }

    long Key(int i, int k)
    {
        int b = bedOf[i * nz + k];
        int column = face.joints.ColumnAt(b, i * Ds, Row(k), out _, out _, out _);
        return ((long)b << 33) | (hardness[i] > 1f ? 1L << 32 : 0L) | (uint)(column + 1);
    }

    void Widest(int k, int reach)
    {
        int w = 2 * reach + 1;
        for (int i = 0; i < ns; i++)
        {
            float f = front[i * nz + k];
            ahead[i] = i % w == 0 ? f : Mathf.Max(ahead[i - 1], f);
        }
        for (int i = ns - 1; i >= 0; i--)
        {
            float f = front[i * nz + k];
            behind[i] = i == ns - 1 || (i + 1) % w == 0 ? f : Mathf.Max(behind[i + 1], f);
        }
        for (int i = 0; i < ns; i++)
        {
            int a = Mathf.Max(0, i - reach), b = Mathf.Min(ns - 1, i + reach);
            if (hardness[a] == hardness[i] && hardness[b] == hardness[i] && hardness[(a + b) / 2] == hardness[i]) support[i] = Mathf.Max(behind[a], ahead[b]);
            else
            {
                float most = -Far;
                for (int j = a; j <= b; j++)
                    if (hardness[j] == hardness[i]) most = Mathf.Max(most, front[j * nz + k]);
                support[i] = most;
            }
        }
    }

    void Fail(int k, int from, int to, long id, Func<int, float> random)
    {
        int b = (int)(id >> 33);
        var bed = beds.beds[b];
        float jn = Mathf.Max(bed.joint, Ds);
        float offN = Seeded.Unit(seed, salt + 60, b, (int)(id & 0x7fffffff)) * jn;
        float fell = 0f, height = 0f;
        for (int i = from; i < to; i++)
        {
            int k1 = runTop[i * nb + b - bLow];
            float limit = (bridged[i * nz + k] ? support[i] : front[i * nz + k - 1]) + 0.3f * Holds(i, k);
            float snapped = Mathf.Floor((limit - offN) / jn) * jn + offN;
            for (int r = k; r <= k1 && Row(r) < topZ[i] + Dz; r++)
            {
                int c = i * nz + r;
                if (front[c] <= snapped) continue;
                fell += (front[c] - snapped) * Dz * Ds;
                height = Mathf.Max(height, Row(r));
                front[c] = snapped;
            }
        }
        fellTo = k;
        for (int i = from; i < to; i++) fellTo = Mathf.Max(fellTo, runTop[i * nb + b - bLow]);
        if (fell <= 0f) return;
        face.removed += fell;
        float width = (to - from) * Ds;
        float kept = fell;
        if (bed.Hard && bed.Thick >= 1.2f && fell > 1f)
        {
            float a = Mathf.Min(Mathf.Max(bed.joint, 0.8f), 4f), o = Mathf.Min(Mathf.Max(jn, 0.8f), 4f), h = Mathf.Min(bed.Thick, bed.kind == CliffBedKind.Colonnade ? 4f : 3f);
            if (bed.kind == CliffBedKind.Colonnade) (a, h) = (h, a);
            float sAt = (from + to) * 0.5f * Ds + (random(0) - 0.5f) * width;
            int i = Mathf.Clamp(Mathf.RoundToInt(sAt / Ds), 0, ns - 1);
            float run = 1f + (0.2f + 0.6f * random(1)) * Mathf.Sqrt(Mathf.Max(height, 1f)) * 1.4f;
            blocks.Add(new CliffFace.FallenBlock { s = sAt, n = front[i * nz + RowOf(1f)] + run + o * 0.5f, along = a, outward = o, high = h, turn = random(2) * 180f, bed = b });
            kept = Mathf.Max(0f, fell - a * o * h);
            Thin(sAt);
        }
        float share = kept * 0.6f / Mathf.Max(width, Ds);
        for (int i = from; i < to; i++) talus[i] += share;
    }

    void Thin(float s)
    {
        int near = 0, oldest = -1;
        for (int j = 0; j < blocks.Count; j++)
            if (Mathf.Abs(blocks[j].s - s) < 5f)
            {
                near++;
                if (oldest < 0) oldest = j;
            }
        if (near > MostBlocksPer10m && oldest >= 0) blocks.RemoveAt(oldest);
    }
}
