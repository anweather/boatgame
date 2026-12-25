using System.Collections.Generic;
using UnityEngine;

// The upright joints of a cliff's beds (C184): each bed cut by the seed into columns along the cliff, wide or narrow by its kind of rock, leaning and curving as they rise, and how far a column's face stands proud or is turned on its ridge.
public sealed class CliffJoints
{
    public const float ProudColonnade = 0.55f, ProudEntablature = 0.2f, ProudSheeted = 0.35f, FacetSlope = 0.58f;
    const float Ds = CliffFrame.Step;

    readonly CliffBeds beds;
    readonly int seed, salt;
    readonly float length;
    float[][] columnsOf;

    public CliffJoints(CliffBeds beds, int seed, int salt, float length)
    {
        this.beds = beds;
        this.seed = seed;
        this.salt = salt;
        this.length = length;
    }

    public float[] Columns(int b)
    {
        columnsOf ??= new float[beds.beds.Count][];
        if (columnsOf[b] != null) return columnsOf[b];
        var bed = beds.beds[b];
        var made = new List<float>();
        float at = -6f - Seeded.Unit(seed, salt + 50, b) * 2f;
        for (int j = 0; at < length + 6f; j++)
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

    public float CentreAt(int b, int j, float z)
    {
        var joints = Columns(b);
        j = Mathf.Clamp(j, 0, joints.Length - 2);
        float foot = 0.5f * (joints[j] + joints[j + 1]);
        return foot + Shift(b, foot, z);
    }

    public static bool Columned(CliffBedKind kind) => kind == CliffBedKind.Colonnade || kind == CliffBedKind.Entablature || kind == CliffBedKind.Sheeted;

    public static float Round(CliffBedKind kind) => kind == CliffBedKind.Sheeted ? 0.4f : 0.25f;

    public static float Proud(CliffBedKind kind) => kind == CliffBedKind.Colonnade ? ProudColonnade : kind == CliffBedKind.Entablature ? ProudEntablature : ProudSheeted;

    public float Facet(int b, int j, float foot)
    {
        var joints = Columns(b);
        j = Mathf.Clamp(j, 0, joints.Length - 2);
        float left = joints[j], wide = joints[j + 1] - left;
        float ridge = left + wide * (0.3f + 0.4f * Seeded.Unit(seed, salt + 59, b, j));
        float slope = FacetSlope * (0.45f + 0.55f * Seeded.Unit(seed, salt + 61, b, j));
        return slope * Mathf.Abs(foot - ridge);
    }
}
