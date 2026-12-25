using System;
using System.Collections.Generic;
using UnityEngine;

// A cliff as the water cut it (C184, the study docs/design/studies/cliffs.md): in its own frame (CliffFrame) each row, half a metre high at a place along it, holds how far out its rock reaches, so a row can reach out over a row cut back below it (a notch, a cave, an overhang, the recess behind a fall); the ground over it and the floor at its foot as two height maps. The processes run once as the island is made: here the sea's notch by exposure and bed hardness, gullies cut back by the rain that runs over the lip, seeps where a permeable bed lies on a tight one, weathering that sets soft beds back and leaves hard ones as ledges, frost at the top; its beds' joints are CliffJoints, the rock that falls when undercut CliffCollapse, the platform and talus at its foot CliffPlatform; once settled, a signed distance is read out of it (CliffDistance).
public enum CliffPart { Face, Top, Floor, Block }

public sealed class CliffFace
{
    public const float Dz = 0.5f, Dg = 1f, Repose = 0.67f, Ds = CliffFrame.Step;
    public const float WaveLow = -2.5f, WaveHigh = 9f, CaveDamp = 10f, CaveWindow = 12f;
    public const float TargetWindow = 20f, FrostDepth = 5f, Shelter = 0.6f, ShelterFade = 0.5f;
    public const float TalusGuard = 2.5f, TalusWear = 0.12f;
    public const float RecessRound = 0.6f;
    public const float SetBackShare = 0.45f, SetBackLeast = 0.25f, SetBackMost = 1.1f, ReliefFrom = 12.5f, ReliefOver = 2.5f;
    internal const float Far = 1000f;

    public sealed class FallenBlock
    {
        public float s, n, z, along, outward, high, turn;
        public int bed;
        public Vector3 chipA, chipB;
        public float cutA, cutB;
    }

    public readonly struct Cut
    {
        public readonly float s, half, n, reach, low, high;

        public Cut(float s, float half, float n, float reach, float low, float high)
        {
            this.s = s;
            this.half = half;
            this.n = n;
            this.reach = reach;
            this.low = low;
            this.high = high;
        }

        public float Distance(float ps, float pn, float pz)
        {
            float across = Mathf.Abs(ps - s) - half;
            float mid = (low + high) * 0.5f, a = reach * 0.5f, b = (high - low) * 0.5f;
            float u = (pn - n) / a, v = Mathf.Max(0f, pz - mid) / b;
            float round = (Mathf.Sqrt(u * u + v * v) - 1f) * Mathf.Min(a, b);
            float below = low - pz;
            return Mathf.Max(across, Mathf.Max(round, below));
        }
    }

    public readonly struct Dyke
    {
        public readonly float s, half;

        public Dyke(float s, float half)
        {
            this.s = s;
            this.half = half;
        }
    }

    public readonly CliffFrame frame;
    public readonly CliffBeds beds;
    public readonly int seed, salt, ns, nz, gs, gn;
    public readonly float inland, outer, zLow, zHigh;
    public readonly float[] front, top, floor;
    public readonly float[] exposure, weak, hardness, talus, lipArea, weight, oldReach, seep, topZ;
    public readonly bool[] active;
    public readonly List<FallenBlock> blocks = new();
    public readonly List<Cut> cuts = new();
    public readonly List<Dyke> dykes = new();
    public int steps, rubble;
    public float removed;
    internal readonly short[] bedOf;
    internal readonly CliffJoints joints;
    readonly float[] wash;
    readonly double[] sums;
    CliffCollapse collapse;
    CliffDistance settled;

    public CliffFace(CliffFrame frame, CliffBeds beds, int seed, int salt, float inland, float outer, float zLow, float zHigh, Func<float, float, float> topAt, Func<float, float, float> floorAt, float startFront)
    {
        this.frame = frame;
        this.beds = beds;
        this.seed = seed;
        this.salt = salt;
        this.inland = inland;
        this.outer = outer;
        this.zLow = zLow;
        this.zHigh = zHigh;
        joints = new CliffJoints(beds, seed, salt, frame.length);
        ns = frame.at.Length;
        nz = Mathf.CeilToInt((zHigh - zLow) / Dz);
        gs = Mathf.FloorToInt(frame.length / Dg) + 1;
        gn = Mathf.FloorToInt((inland + outer) / Dg) + 1;
        front = new float[ns * nz];
        top = new float[gs * gn];
        floor = new float[gs * gn];
        exposure = new float[ns];
        weak = new float[ns];
        hardness = new float[ns];
        talus = new float[ns];
        lipArea = new float[ns];
        weight = new float[ns];
        oldReach = new float[ns];
        seep = new float[ns];
        topZ = new float[ns];
        active = new bool[ns];
        wash = new float[ns];
        sums = new double[ns + 1];
        for (int a = 0; a < gs; a++)
            for (int b = 0; b < gn; b++)
            {
                top[a * gn + b] = topAt(a * Dg, -inland + b * Dg);
                floor[a * gn + b] = floorAt(a * Dg, -inland + b * Dg);
            }
        bedOf = new short[ns * nz];
        for (int i = 0; i < ns; i++)
        {
            weak[i] = 1f;
            hardness[i] = 1f;
            weight[i] = 1f;
            active[i] = true;
            var at = frame.World(i * Ds, 0f);
            for (int k = 0; k < nz; k++)
            {
                bedOf[i * nz + k] = (short)beds.At(at, Row(k));
                front[i * nz + k] = startFront;
            }
        }
    }

    public float Row(int k) => zLow + (k + 0.5f) * Dz;

    public int RowOf(float z) => Mathf.Clamp(Mathf.FloorToInt((z - zLow) / Dz), 0, nz - 1);

    public CliffBed BedOf(int i, int k) => beds.beds[bedOf[i * nz + k]];

    public float FrontAt(int i, int k) => front[i * nz + k];

    public void SetFront(int i, float value)
    {
        for (int k = 0; k < nz; k++) front[i * nz + k] = value;
    }

    public float TopAt(float s, float n) => Grid(top, s, n);

    public float FloorAt(float s, float n) => Grid(floor, s, n);

    internal float Grid(float[] g, float s, float n)
    {
        float fa = Mathf.Clamp(s / Dg, 0f, gs - 1.001f), fb = Mathf.Clamp((n + inland) / Dg, 0f, gn - 1.001f);
        int a = (int)fa, b = (int)fb;
        float ta = fa - a, tb = fb - b;
        int c = a * gn + b;
        return Mathf.Lerp(Mathf.Lerp(g[c], g[c + 1], tb), Mathf.Lerp(g[c + gn], g[c + gn + 1], tb), ta);
    }

    public float Front(float s, float z)
    {
        float fi = Mathf.Clamp(s / Ds, 0f, ns - 1.001f), fk = Mathf.Clamp((z - zLow) / Dz - 0.5f, 0f, nz - 1.001f);
        int i = (int)fi, k = (int)fk;
        float ti = fi - i, tk = fk - k;
        int c = i * nz + k;
        return Mathf.Lerp(Mathf.Lerp(front[c], front[c + 1], tk), Mathf.Lerp(front[c + nz], front[c + nz + 1], tk), ti);
    }

    float WaveAt(float z) => Mathf.Exp(-Sq((z - 0.8f) / 1.6f)) + 0.35f * Mathf.Exp(-Sq((z - 3f) / 3f));

    static float Sq(float x) => x * x;

    public float TalusHeight(int i) => Mathf.Sqrt(2f * talus[i] * Repose);

    public float MidFront(int i)
    {
        int k0 = RowOf(2f), k1 = RowOf(Mathf.Max(6f, 0.4f * topZ[i]));
        float sum = 0f;
        for (int k = k0; k <= k1; k++) sum += front[i * nz + k];
        return sum / (k1 - k0 + 1);
    }

    public float Undercut(int i)
    {
        float above = -Far;
        for (int k = RowOf(4f); k <= RowOf(12f); k++) above = Mathf.Max(above, front[i * nz + k]);
        float most = 0f;
        for (int k = RowOf(-1f); k <= RowOf(4f); k++) most = Mathf.Max(most, above - front[i * nz + k]);
        return most;
    }

    public void Tops()
    {
        int mid = RowOf(2f);
        for (int i = 0; i < ns; i++) topZ[i] = Mathf.Max(TopAt(i * Ds, -0.5f), TopAt(i * Ds, Mathf.Clamp(front[i * nz + mid], -inland, -0.5f)));
    }

    public void TopsAt(float n)
    {
        for (int i = 0; i < ns; i++) topZ[i] = TopAt(i * Ds, n);
    }

    public void Sea(float rate)
    {
        steps++;
        int k0 = RowOf(WaveLow), k1 = RowOf(WaveHigh);
        int reach = Mathf.RoundToInt(CaveWindow / Ds);
        for (int i = 0; i < ns; i++) wash[i] = active[i] && weight[i] > 0f ? rate * exposure[i] * weight[i] * weak[i] * Guard(i) / hardness[i] : 0f;
        for (int k = k0; k <= k1; k++)
        {
            float wave = WaveAt(Row(k));
            for (int i = 0; i < ns; i++) sums[i + 1] = sums[i] + front[i * nz + k];
            for (int i = 0; i < ns; i++)
            {
                if (wash[i] <= 0f) continue;
                int a = Mathf.Max(0, i - reach), b = Mathf.Min(ns, i + reach + 1);
                float around = (float)((sums[b] - sums[a]) / (b - a));
                int c = i * nz + k;
                float deep = Mathf.Max(0f, around - front[c]) / CaveDamp;
                float cave = 1f / (1f + deep + 0.5f * deep * deep);
                front[c] = Mathf.Max(front[c] - wash[i] * wave * cave / BedOf(i, k).Hardness, -inland + 6f);
            }
        }
    }

    float Guard(int i)
    {
        float h = -0.9f + TalusHeight(i);
        return h > 0.3f ? Mathf.Exp(-(h - 0.3f) / TalusGuard) : 1f;
    }

    public void Recess(float rate, float centre, float half, float bench, float roof)
    {
        steps++;
        for (int i = 0; i < ns; i++)
        {
            float q = Mathf.Abs(i * Ds - centre);
            float p = Mathf.Pow(Mathf.Clamp01(1f - Sq(q / half)), RecessRound);
            if (p <= 0f) continue;
            for (int k = RowOf(bench); k < nz && Row(k) < roof; k++)
            {
                float t = Mathf.Clamp01((Row(k) - bench) / (roof - bench));
                float w = 0.5f + 0.5f * Mathf.Sin(Mathf.PI * Mathf.Clamp01(t * 1.1f));
                int c = i * nz + k;
                front[c] = Mathf.Max(front[c] - rate * p * w / BedOf(i, k).Hardness, -inland + 2f);
            }
        }
    }

    void Break()
    {
        for (int i = 0; i < ns; i++)
            for (int k = 0; k < nz; k++)
            {
                int c = i * nz + k, b = bedOf[c];
                var bed = beds.beds[b];
                if (!CliffJoints.Columned(bed.kind) || Row(k) > topZ[i] - Dz) continue;
                int j = joints.ColumnAt(b, i * Ds, Row(k), out _, out _, out _);
                float length = Mathf.Lerp(1.2f, 4.5f, Seeded.Unit(seed, salt + 54, b, j));
                float rise = Row(k) - bed.bottom + Seeded.Unit(seed, salt + 55, b, j) * length;
                int piece = Mathf.FloorToInt(rise / length);
                float relief = Mathf.Clamp01((Row(k) - ReliefFrom) / ReliefOver);
                front[c] += (Seeded.Unit(seed, salt + 58, b, j) - 0.5f) * 2f * CliffJoints.Proud(bed.kind) * relief;
                if (Seeded.Unit(seed, salt + 56, b * 4096 + j, piece) < Mathf.Lerp(0.35f, SetBackShare, relief)) front[c] -= Mathf.Lerp(0.1f, SetBackLeast, relief) + Mathf.Lerp(0.45f, SetBackMost, relief) * Seeded.Unit(seed, salt + 57, b * 4096 + j, piece);
            }
    }

    public void Weather(float rate, Func<int, float> fault)
    {
        int k0 = RowOf(WaveHigh * 0.5f);
        for (int i = 0; i < ns; i++)
        {
            if (weight[i] <= 0f) continue;
            float cleft = fault(i);
            for (int k = k0 + 2; k < nz - 2 && Row(k) < topZ[i]; k++)
            {
                int c = i * nz + k;
                float near = Mathf.Max(front[c - 2], front[c + 2]);
                float recess = near - front[c];
                float shelter = recess > Shelter ? Mathf.Exp(-(recess - Shelter) / ShelterFade) : 1f;
                var bed = BedOf(i, k);
                float frost = Row(k) > topZ[i] - FrostDepth ? 2.5f : 1f;
                float wet = 1f;
                if (bed.Permeability >= 0.35f && seep[i] > 0f)
                {
                    int below = RowOf(Row(k) - 1f);
                    if (BedOf(i, below).Permeability <= 0.1f) wet += 2f * seep[i];
                }
                front[c] -= rate * weight[i] * shelter * frost * wet * (1f + 1.5f * cleft) / (bed.Hardness * hardness[i]);
            }
        }
    }

    public void Gullies(float rate, float most)
    {
        for (int i = 0; i < ns; i++)
        {
            float a = lipArea[i];
            if (a <= 0f) continue;
            float hang = topZ[i] - (topZ[i] + 1f) * Mathf.Clamp01(a / most);
            for (int k = RowOf(hang); k < nz && Row(k) < topZ[i] + Dz; k++)
            {
                int c = i * nz + k;
                float cut = rate * Mathf.Sqrt(a) * 0.001f / BedOf(i, k).Hardness;
                if (front[c] - cut < -inland + 10f) continue;
                front[c] -= cut;
                talus[i] += cut * Dz * 0.3f;
            }
        }
    }

    public void Wear(float rate)
    {
        for (int i = 0; i < ns; i++) wash[i] = talus[i];
        for (int i = 1; i < ns - 1; i++) talus[i] = wash[i] * 0.8f + (wash[i - 1] + wash[i + 1]) * 0.1f;
        for (int i = 0; i < ns; i++) talus[i] = Mathf.Max(0f, talus[i] - rate * exposure[i] * (talus[i] * TalusWear + 0.1f));
        for (int j = blocks.Count - 1; j >= 0; j--)
        {
            var b = blocks[j];
            int i = Mathf.Clamp(Mathf.RoundToInt(b.s / Ds), 0, ns - 1);
            float shrink = 1f - 0.004f * rate * exposure[i];
            b.along *= shrink;
            b.outward *= shrink;
            b.high *= shrink;
            if (Mathf.Min(b.along, Mathf.Min(b.outward, b.high)) < 0.6f) blocks.RemoveAt(j);
        }
    }

    public int Reached(float target)
    {
        int reach = Mathf.RoundToInt(TargetWindow / Ds);
        var sum = new double[ns + 1];
        var count = new int[ns + 1];
        for (int i = 0; i < ns; i++)
        {
            bool plain = hardness[i] <= 1f && weak[i] < 1.5f;
            sum[i + 1] = sum[i] + (plain ? MidFront(i) : 0f);
            count[i + 1] = count[i] + (plain ? 1 : 0);
        }
        int still = 0;
        for (int i = 0; i < ns; i++)
        {
            if (!active[i]) continue;
            int a = Mathf.Max(0, i - reach), b = Mathf.Min(ns, i + reach + 1);
            int n = count[b] - count[a];
            if (n == 0 || (sum[b] - sum[a]) / n <= target * weight[i]) active[i] = false;
            else still++;
        }
        return still;
    }

    public void CarveGullies(float most)
    {
        for (int a = 0; a < gs; a++)
        {
            int i = Mathf.Clamp(Mathf.RoundToInt(a * Dg / Ds), 0, ns - 1);
            float area = lipArea[i];
            if (area <= 0f) continue;
            float hang = topZ[i] - (topZ[i] + 1f) * Mathf.Clamp01(area / most);
            float deep = Mathf.Min(0.35f * (topZ[i] - hang) + 1f, 10f) * Mathf.Clamp01(area / (most * 0.05f));
            float lip = front[i * nz + RowOf(topZ[i] - 1f)];
            for (int b = 0; b < gn; b++)
            {
                float n = -inland + b * Dg;
                float fade = n > lip ? 1f : Mathf.Exp((n - lip) / 18f) * Mathf.Clamp01((n + inland - 4f) / 8f);
                top[a * gn + b] -= deep * fade;
            }
        }
    }

    public void Settle()
    {
        foreach (var b in blocks)
        {
            if (b.high > b.along) (b.high, b.along) = (b.along, b.high);
            if (b.high > b.outward) (b.high, b.outward) = (b.outward, b.high);
            float r = Mathf.Deg2Rad * b.turn, c = Mathf.Cos(r) * 0.45f, sn = Mathf.Sin(r) * 0.45f;
            float low = FloorAt(b.s, b.n);
            for (int u = -1; u <= 1; u += 2)
                for (int v = -1; v <= 1; v += 2)
                    low = Mathf.Min(low, FloorAt(b.s + c * u * b.along - sn * v * b.outward, b.n + sn * u * b.along + c * v * b.outward));
            b.z = low - b.high * 0.15f;
        }
        Break();
        for (int i = 0; i < ns; i++)
        {
            int last = RowOf(topZ[i]);
            while (last > 0 && Row(last) >= topZ[i]) last--;
            for (int k = last + 1; k < nz; k++) front[i * nz + k] = front[i * nz + last];
        }
        settled = new CliffDistance(this);
    }

    public void Collapse(Func<int, float> random) => Collapse(random, float.MaxValue);

    public void Collapse(Func<int, float> random, float changedTo) => (collapse ??= new CliffCollapse(this)).Fall(random, changedTo);

    public void Platform(Func<float, float, float> noise) => new CliffPlatform(this).Lay(noise);

    public float Spread(float s) => new CliffPlatform(this).Spread(s);

    public float Rock(float s, float n, float z) => settled.Rock(s, n, z);

    public CliffPart PartAt(float s, float n, float z) => settled.PartAt(s, n, z);

    public float Void(float s, float n, float z, float face) => settled.Void(s, n, z, face);

    public float[] Columns(int b) => joints.Columns(b);

    public float SeepAt(float s) => seep[Mathf.Clamp(Mathf.RoundToInt(s / Ds), 0, ns - 1)];
}
