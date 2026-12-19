using System;
using System.Collections.Generic;
using UnityEngine;

// A cliff as the water cut it (C184, the study docs/design/studies/cliffs.md): in its own frame (CliffFrame) each row, half a metre high at a place along it, holds how far out its rock reaches, so a row can reach out over a row cut back below it (a notch, a cave, an overhang, the recess behind a fall); the ground over it and the floor at its foot as two height maps; the processes run once as the island is made: the sea's notch by exposure and bed hardness, collapse along each bed's joints when it is undercut past what it holds, blocks and talus at the foot worn by the sea, the wave-cut platform left behind, gullies cut back by the rain that runs over the lip, seeps where a permeable bed lies on a tight one, weathering that sets soft beds back and leaves hard ones as ledges, frost at the top; and out of it a signed distance (a bound, never more than the true distance).
public enum CliffPart { Face, Top, Floor, Block }

public sealed class CliffFace
{
    public const float Dz = 0.5f, Dg = 1f, Repose = 0.67f, Ds = CliffFrame.Step;
    public const float WaveLow = -2.5f, WaveHigh = 9f, CaveDamp = 10f, CaveWindow = 12f;
    public const float Bridge = 2f, BridgeJoint = 2f, TargetWindow = 20f, FrostDepth = 5f, Shelter = 0.6f, ShelterFade = 0.5f;
    public const int MostBlocksPer10m = 3;
    public static readonly float[] Reaches = { 2f, 8f, 32f };
    public const float TalusGuard = 2.5f, TalusWear = 0.12f, DykeHolds = 1.5f, ShelfFrom = -0.75f, ConeShare = 0.6f;
    public const float RecessRound = 0.6f;
    public const float ProudColonnade = 0.55f, ProudEntablature = 0.2f, ProudSheeted = 0.35f, SetBackShare = 0.45f, SetBackLeast = 0.25f, SetBackMost = 1.1f, FacetSlope = 0.58f, ReliefFrom = 12.5f, ReliefOver = 2.5f;
    public const float ConeLeast = 0.1f, ConeMost = 1.8f, ConeSpreadLong = 70f, ConeSpreadShort = 23f;
    public const float RubbleFrom = 0.6f, RubblePerMetre = 0.9f, RubbleLeast = 0.3f, RubbleMost = 2.2f;
    const float Far = 1000f;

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
    float[] frontSlope, topSlope, floorSlope;
    float[][] frontMost, topMost, floorMost;
    readonly short[] bedOf;
    readonly int[] runK0, runK1;
    readonly int bLow, bHigh, nb;
    readonly float[] support, wash, spare;
    readonly double[] sums;
    List<int>[] blockBuckets;
    long[] keys;
    int fellTo;
    int[] checkTo;
    float[] held;
    bool[] bridged;
    int blockCount;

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
        support = new float[ns];
        wash = new float[ns];
        spare = new float[ns];
        sums = new double[ns + 1];
        for (int a = 0; a < gs; a++)
            for (int b = 0; b < gn; b++)
            {
                top[a * gn + b] = topAt(a * Dg, -inland + b * Dg);
                floor[a * gn + b] = floorAt(a * Dg, -inland + b * Dg);
            }
        bedOf = new short[ns * nz];
        bLow = int.MaxValue;
        bHigh = int.MinValue;
        for (int i = 0; i < ns; i++)
        {
            weak[i] = 1f;
            hardness[i] = 1f;
            weight[i] = 1f;
            active[i] = true;
            var at = frame.World(i * Ds, 0f);
            for (int k = 0; k < nz; k++)
            {
                int b = beds.At(at, Row(k));
                bedOf[i * nz + k] = (short)b;
                bLow = Mathf.Min(bLow, b);
                bHigh = Mathf.Max(bHigh, b);
                front[i * nz + k] = startFront;
            }
        }
        nb = bHigh - bLow + 1;
        runK0 = new int[ns * nb];
        runK1 = new int[ns * nb];
        for (int i = 0; i < ns * nb; i++) runK0[i] = -1;
        for (int i = 0; i < ns; i++)
            for (int k = 0; k < nz; k++)
            {
                int r = i * nb + bedOf[i * nz + k] - bLow;
                if (runK0[r] < 0) runK0[r] = k;
                runK1[r] = k;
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

    float Grid(float[] g, float s, float n)
    {
        float fa = Mathf.Clamp(s / Dg, 0f, gs - 1.001f), fb = Mathf.Clamp((n + inland) / Dg, 0f, gn - 1.001f);
        int a = (int)fa, b = (int)fb;
        float ta = fa - a, tb = fb - b;
        int c = a * gn + b;
        return Mathf.Lerp(Mathf.Lerp(g[c], g[c + 1], tb), Mathf.Lerp(g[c + gn], g[c + gn + 1], tb), ta);
    }

    float GridSlope(float[] l, float s, float n) => Grid(l, s, n);

    public float Front(float s, float z)
    {
        float fi = Mathf.Clamp(s / Ds, 0f, ns - 1.001f), fk = Mathf.Clamp((z - zLow) / Dz - 0.5f, 0f, nz - 1.001f);
        int i = (int)fi, k = (int)fk;
        float ti = fi - i, tk = fk - k;
        int c = i * nz + k;
        return Mathf.Lerp(Mathf.Lerp(front[c], front[c + 1], tk), Mathf.Lerp(front[c + nz], front[c + nz + 1], tk), ti);
    }

    float FrontSlope(float s, float z)
    {
        float fi = Mathf.Clamp(s / Ds, 0f, ns - 1.001f), fk = Mathf.Clamp((z - zLow) / Dz - 0.5f, 0f, nz - 1.001f);
        int i = (int)fi, k = (int)fk;
        float ti = fi - i, tk = fk - k;
        int c = i * nz + k;
        return Mathf.Lerp(Mathf.Lerp(frontSlope[c], frontSlope[c + 1], tk), Mathf.Lerp(frontSlope[c + nz], frontSlope[c + nz + 1], tk), ti);
    }

    float WaveAt(float z) => Mathf.Exp(-Sq((z - 0.8f) / 1.6f)) + 0.35f * Mathf.Exp(-Sq((z - 3f) / 3f));

    static float Sq(float x) => x * x;

    static Vector3 Abs(Vector3 v) => new(Mathf.Abs(v.x), Mathf.Abs(v.y), Mathf.Abs(v.z));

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

    public float Holds(int i, int k)
    {
        var bed = BedOf(i, k);
        float h = bed.Holds * Mathf.Min(hardness[i], DykeHolds);
        if (Row(k) > topZ[i] - FrostDepth) h *= 0.5f;
        return h;
    }

    public void Collapse(Func<int, float> random) => Collapse(random, float.MaxValue);

    public void Collapse(Func<int, float> random, float changedTo)
    {
        int reach = Mathf.RoundToInt(Bridge / Ds);
        float highest = 0f;
        for (int i = 0; i < ns; i++) highest = Mathf.Max(highest, topZ[i]);
        int kFrom = Mathf.Max(1, RowOf(WaveLow - 1f)), kTo = Mathf.Min(nz - 1, RowOf(highest));
        if (keys == null) Prepare();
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

    void Prepare()
    {
        checkTo = new int[ns];
        keys = new long[ns * nz];
        held = new float[ns * nz];
        bridged = new bool[ns * nz];
        for (int i = 0; i < ns; i++)
            for (int k = 0; k < nz; k++)
            {
                keys[i * nz + k] = Key(i, k);
                held[i * nz + k] = BedOf(i, k).Holds * Mathf.Min(hardness[i], DykeHolds);
                bridged[i * nz + k] = BedOf(i, k).joint >= BridgeJoint;
            }
    }

    long Key(int i, int k)
    {
        int b = bedOf[i * nz + k];
        int column = ColumnAt(b, i * Ds, Row(k), out _, out _, out _);
        return ((long)b << 33) | (hardness[i] > 1f ? 1L << 32 : 0L) | (uint)(column + 1);
    }

    float[][] columnsOf;

    public float[] Columns(int b)
    {
        columnsOf ??= new float[beds.beds.Count][];
        if (columnsOf[b] != null) return columnsOf[b];
        var bed = beds.beds[b];
        var made = new List<float>();
        float at = -6f - Seeded.Unit(seed, salt + 50, b) * 2f;
        for (int j = 0; at < frame.length + 6f; j++)
        {
            made.Add(at);
            float u = Seeded.Unit(seed, salt + 51, b, j);
            at += bed.kind switch
            {
                CliffBedKind.Colonnade => Mathf.Clamp(Mathf.Lerp(0.5f, 3f, Mathf.Pow(u, 1.7f)) * bed.joint / 1.05f, 0.5f, 3f),
                CliffBedKind.Entablature => Mathf.Lerp(0.3f, 1f, u),
                CliffBedKind.Sheeted => bed.joint * Mathf.Lerp(0.6f, 1.6f, u),
                _ => Mathf.Max(bed.joint, Ds) * Mathf.Lerp(0.7f, 1.3f, u),
            };
        }
        made.Add(at);
        return columnsOf[b] = made.ToArray();
    }

    public float Shift(int b, float s, float z)
    {
        var bed = beds.beds[b];
        float rise = z - bed.bottom;
        float p1 = Seeded.Unit(seed, salt + 52, b) * 6.2832f, p2 = Seeded.Unit(seed, salt + 53, b) * 6.2832f;
        float lean = 0.12f * Mathf.Sin(s / 31f + p1) + 0.07f * Mathf.Sin(s / 9.7f + p2);
        float curve = 0.01f * Mathf.Sin(s / 17f + p2);
        float shift = lean * rise + curve * rise * rise;
        if (bed.kind == CliffBedKind.Entablature) shift += 0.25f * Mathf.Sin(rise * 1.3f + s * 0.8f + p1) + 0.12f * Mathf.Sin(rise * 2.6f - s * 1.1f + p2);
        return shift;
    }

    public int ColumnAt(int b, float s, float z, out float edge, out float centre, out int beside) => ColumnAt(b, s, z, out edge, out centre, out beside, out _);

    public int ColumnAt(int b, float s, float z, out float edge, out float centre, out int beside, out float foot)
    {
        foot = s - Shift(b, s, z);
        foot = s - Shift(b, foot, z);
        var joints = Columns(b);
        int lo = 0, hi = joints.Length - 1;
        while (hi - lo > 1)
        {
            int mid = (lo + hi) / 2;
            if (joints[mid] <= foot) lo = mid;
            else hi = mid;
        }
        float left = foot - joints[lo], right = joints[lo + 1] - foot;
        edge = Mathf.Min(left, right);
        beside = left < right ? lo - 1 : lo + 1;
        centre = 0.5f * (joints[lo] + joints[lo + 1]);
        return lo;
    }

    float CentreAt(int b, int j, float z)
    {
        var joints = Columns(b);
        j = Mathf.Clamp(j, 0, joints.Length - 2);
        float foot = 0.5f * (joints[j] + joints[j + 1]);
        return foot + Shift(b, foot, z);
    }

    public static bool Columned(CliffBedKind kind) => kind == CliffBedKind.Colonnade || kind == CliffBedKind.Entablature || kind == CliffBedKind.Sheeted;

    static float Round(CliffBedKind kind) => kind == CliffBedKind.Sheeted ? 0.4f : 0.25f;

    static float Proud(CliffBedKind kind) => kind == CliffBedKind.Colonnade ? ProudColonnade : kind == CliffBedKind.Entablature ? ProudEntablature : ProudSheeted;

    float Facet(int b, int j, float foot)
    {
        var joints = Columns(b);
        j = Mathf.Clamp(j, 0, joints.Length - 2);
        float left = joints[j], wide = joints[j + 1] - left;
        float ridge = left + wide * (0.3f + 0.4f * Seeded.Unit(seed, salt + 59, b, j));
        float slope = FacetSlope * (0.45f + 0.55f * Seeded.Unit(seed, salt + 61, b, j));
        return slope * Mathf.Abs(foot - ridge);
    }

    public void Break()
    {
        for (int i = 0; i < ns; i++)
            for (int k = 0; k < nz; k++)
            {
                int c = i * nz + k, b = bedOf[c];
                var bed = beds.beds[b];
                if (!Columned(bed.kind) || Row(k) > topZ[i] - Dz) continue;
                int j = ColumnAt(b, i * Ds, Row(k), out _, out _, out _);
                float length = Mathf.Lerp(1.2f, 4.5f, Seeded.Unit(seed, salt + 54, b, j));
                float rise = Row(k) - bed.bottom + Seeded.Unit(seed, salt + 55, b, j) * length;
                int piece = Mathf.FloorToInt(rise / length);
                float relief = Mathf.Clamp01((Row(k) - ReliefFrom) / ReliefOver);
                front[c] += (Seeded.Unit(seed, salt + 58, b, j) - 0.5f) * 2f * Proud(bed.kind) * relief;
                if (Seeded.Unit(seed, salt + 56, b * 4096 + j, piece) < Mathf.Lerp(0.35f, SetBackShare, relief)) front[c] -= Mathf.Lerp(0.1f, SetBackLeast, relief) + Mathf.Lerp(0.45f, SetBackMost, relief) * Seeded.Unit(seed, salt + 57, b * 4096 + j, piece);
            }
    }

    float FaceAt(float s, float z)
    {
        int i = Mathf.Clamp(Mathf.RoundToInt(s / Ds), 0, ns - 1), k = Mathf.Clamp(RowOf(z), 0, nz - 1);
        int b = bedOf[i * nz + k];
        var kind = beds.beds[b].kind;
        if (!Columned(kind)) return Front(s, z);
        int j = ColumnAt(b, s, z, out float edge, out _, out int beside, out float foot);
        float mine = Front(CentreAt(b, j, z), z) - Facet(b, j, foot);
        float r = Round(kind);
        if (edge >= r) return mine;
        float other = Front(CentreAt(b, beside, z), z) - Facet(b, beside, foot);
        float t = 0.5f + 0.5f * edge / r;
        t = t * t * (3f - 2f * t);
        float low = Mathf.Min(mine, other), high = Mathf.Max(mine, other);
        return mine >= other ? Mathf.Lerp(low, high, t) : Mathf.Lerp(high, low, t);
    }

    void Widest(int k, int reach)
    {
        int w = 2 * reach + 1;
        for (int i = 0; i < ns; i++)
        {
            float f = front[i * nz + k];
            wash[i] = i % w == 0 ? f : Mathf.Max(wash[i - 1], f);
        }
        for (int i = ns - 1; i >= 0; i--)
        {
            float f = front[i * nz + k];
            spare[i] = i == ns - 1 || (i + 1) % w == 0 ? f : Mathf.Max(spare[i + 1], f);
        }
        for (int i = 0; i < ns; i++)
        {
            int a = Mathf.Max(0, i - reach), b = Mathf.Min(ns - 1, i + reach);
            if (hardness[a] == hardness[i] && hardness[b] == hardness[i] && hardness[(a + b) / 2] == hardness[i]) support[i] = Mathf.Max(spare[a], wash[b]);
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
            int k1 = runK1[i * nb + b - bLow];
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
        for (int i = from; i < to; i++) fellTo = Mathf.Max(fellTo, runK1[i * nb + b - bLow]);
        if (fell <= 0f) return;
        removed += fell;
        float width = (to - from) * Ds;
        float kept = fell;
        if (bed.Hard && bed.Thick >= 1.2f && fell > 1f)
        {
            float a = Mathf.Min(Mathf.Max(bed.joint, 0.8f), 4f), o = Mathf.Min(Mathf.Max(jn, 0.8f), 4f), h = Mathf.Min(bed.Thick, bed.kind == CliffBedKind.Colonnade ? 4f : 3f);
            if (bed.kind == CliffBedKind.Colonnade) (a, h) = (h, a);
            float sAt = (from + to) * 0.5f * Ds + (random(0) - 0.5f) * width;
            int i = Mathf.Clamp(Mathf.RoundToInt(sAt / Ds), 0, ns - 1);
            float run = 1f + (0.2f + 0.6f * random(1)) * Mathf.Sqrt(Mathf.Max(height, 1f)) * 1.4f;
            blocks.Add(new FallenBlock { s = sAt, n = front[i * nz + RowOf(1f)] + run + o * 0.5f, along = a, outward = o, high = h, turn = random(2) * 180f, bed = b });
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

    public void Platform(Func<float, float, float> noise)
    {
        int shelf = RowOf(ShelfFrom);
        for (int i = 0; i < ns; i++)
            for (int k = 0; k < shelf; k++) front[i * nz + k] = Mathf.Min(front[i * nz + k], front[i * nz + shelf]);
        int water = RowOf(0.25f);
        var cone = new float[ns];
        float tallest = 0f;
        for (int i = 0; i < ns; i++)
        {
            cone[i] = TalusHeight(i) * weight[i] * ConeShare * Spread(i * Ds);
            tallest = Mathf.Max(tallest, cone[i]);
        }
        int reach = Mathf.CeilToInt(tallest / Repose / Ds);
        for (int a = 0; a < gs; a++)
        {
            int i = Mathf.Clamp(Mathf.RoundToInt(a * Dg / Ds), 0, ns - 1);
            float toe = front[i * nz + water], old = Mathf.Max(oldReach[i], toe + 2f);
            float geo = Mathf.Max(0f, weak[i] - 1.5f) * 0.8f;
            float foot = -0.9f;
            float h = TalusHeight(i);
            for (int b = 0; b < gn; b++)
            {
                float n = -inland + b * Dg, s = a * Dg;
                int c = a * gn + b;
                float seabed = floor[c];
                float rough = noise(s, n);
                float made;
                if (n < toe) made = -0.6f + 0.4f * rough;
                else if (n <= old) made = Mathf.Max(foot - 0.045f * (n - toe) - geo + 0.35f * rough, -3.4f);
                else
                {
                    float edge = Mathf.Max(foot - 0.045f * (old - toe) - geo, -3.4f);
                    made = Mathf.Lerp(edge, seabed, Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((n - old) / Mathf.Max(outer - 8f - old, 4f))));
                }
                float pile = TalusAt(cone, front, water, i, reach, n);
                if (pile > -10f) made = Mathf.Max(made, foot + pile);
                floor[c] = Mathf.Lerp(seabed, made, weight[i]);
            }
        }
        Rubble(cone, water);
    }

    public float Spread(float s)
    {
        float broad = Along(s, ConeSpreadLong, 72), short_ = Along(s, ConeSpreadShort, 73);
        return Mathf.Lerp(ConeLeast, ConeMost, Mathf.Clamp01(broad * 0.7f + short_ * 0.5f - 0.1f));
    }

    float Along(float s, float length, int k)
    {
        float x = s / length;
        int a = Mathf.FloorToInt(x);
        float t = x - a;
        t = t * t * (3f - 2f * t);
        return Mathf.Lerp(Seeded.Unit(seed, salt + k, a), Seeded.Unit(seed, salt + k, a + 1), t);
    }

    void Rubble(float[] cone, int water)
    {
        int made = 0;
        for (int i = 0; i < ns; i += 2)
        {
            float h = cone[i];
            if (h < RubbleFrom) continue;
            float toe = front[i * nz + water], spread = h / Repose;
            int count = Mathf.FloorToInt(h * RubblePerMetre * 2f * Ds + Seeded.Unit(seed, salt + 74, i));
            for (int q = 0; q < count; q++)
            {
                float u = Seeded.Unit(seed, salt + 75, i, q), v = Seeded.Unit(seed, salt + 76, i, q), size = Seeded.Unit(seed, salt + 77, i, q);
                float big = Mathf.Lerp(RubbleLeast, RubbleMost, size * size);
                float r = spread * Mathf.Sqrt(u) * 0.9f, a = v * Mathf.PI;
                blocks.Add(new FallenBlock
                {
                    s = i * Ds + Mathf.Cos(a) * r, n = toe + Mathf.Sin(a) * r, along = big * Mathf.Lerp(0.8f, 1.6f, v), outward = big,
                    high = big * Mathf.Lerp(0.5f, 0.9f, u), turn = Seeded.Unit(seed, salt + 78, i, q) * 180f, bed = bedOf[i * nz + water]
                });
                made++;
            }
        }
        rubble = made;
    }

    void Chip(FallenBlock b, int j)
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

    float TalusAt(float[] cone, float[] fronts, int water, int i, int reach, float n)
    {
        float best = -100f;
        for (int j = Mathf.Max(0, i - reach); j <= Mathf.Min(ns - 1, i + reach); j++)
        {
            if (cone[j] <= 0.05f) continue;
            float toe = fronts[j * nz + water];
            if (n < toe - 2f) continue;
            float ds = (j - i) * Ds, dn = Mathf.Max(0f, n - toe);
            float r = Mathf.Sqrt(ds * ds + dn * dn);
            float rounded = r < 1.5f ? 0.75f + r * r / 6f : r;
            best = Mathf.Max(best, cone[j] - rounded * Repose);
        }
        return best;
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
        frontSlope = new float[ns * nz];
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
                frontSlope[i * nz + k] = Mathf.Sqrt(1f + most);
            }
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
        blockBuckets = new List<int>[Mathf.CeilToInt(frame.length / 8f) + 1];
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
        float dTop = Bound(z - t, (z - t) / GridSlope(topSlope, s, n), z, topMost, g => Grid(g, s, n));
        float dFace = Bound(n - f, (n - f) / FrontSlope(s, z), n, frontMost, g => Rows(g, s, z));
        float d = Mathf.Max(dTop, dFace);
        float dFloor = Bound(z - fl, (z - fl) / GridSlope(floorSlope, s, n), z, floorMost, g => Grid(g, s, n));
        d = Mathf.Min(d, dFloor);
        d = Mathf.Min(d, Blocks(s, n, z));
        foreach (var cut in cuts) d = Mathf.Max(d, -cut.Distance(s, n, z));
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

    public float SeepAt(float s) => seep[Mathf.Clamp(Mathf.RoundToInt(s / Ds), 0, ns - 1)];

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
