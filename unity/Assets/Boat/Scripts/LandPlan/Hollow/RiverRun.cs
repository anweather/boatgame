// The water of a river that runs through a net of passages, asked at any place: how high it stands, which way and how fast it goes (as much water as the arm carries through as much room as it has there: slow where it is wide, quick where it is narrow, still or turning back beside the stream), how white it is, and how far along which arm one is.
using System.Collections.Generic;
using UnityEngine;

public struct RiverPlace
{
    public int passage, step;
    public float along, off, half, level, deep, speed, slope;
    public Vector2 way;
}

public sealed class RiverRun
{
    public const float Grid = 4f, Shape = 0.8f, Middle = 1.22f, Edge = 0.72f, Stops = 1.45f, Turns = 0.1f, Farthest = 40f;

    public readonly PassageRock rock;
    public readonly List<WornPassage> arms = new();
    readonly List<float[]> alongs = new();
    readonly float west, south;
    readonly int wide, deep;
    readonly short[][] nearest;

    public RiverRun(PassageRock rock, string[] names)
    {
        this.rock = rock;
        float loX = float.MaxValue, loZ = float.MaxValue, hiX = float.MinValue, hiZ = float.MinValue;
        foreach (string name in names)
        {
            var arm = rock.net.Named(name);
            arms.Add(arm);
            var along = new float[arm.points.Length];
            for (int i = 0; i < arm.points.Length; i++)
            {
                var p = arm.points[i].at;
                if (i > 0) along[i] = along[i - 1] + Flat(arm.points[i - 1].at, p);
                loX = Mathf.Min(loX, p.x - Farthest);
                loZ = Mathf.Min(loZ, p.z - Farthest);
                hiX = Mathf.Max(hiX, p.x + Farthest);
                hiZ = Mathf.Max(hiZ, p.z + Farthest);
            }
            alongs.Add(along);
        }
        west = loX;
        south = loZ;
        wide = Mathf.CeilToInt((hiX - loX) / Grid) + 1;
        deep = Mathf.CeilToInt((hiZ - loZ) / Grid) + 1;
        nearest = new short[arms.Count][];
        for (int a = 0; a < arms.Count; a++)
        {
            var points = arms[a].points;
            var kept = new short[wide * deep];
            for (int j = 0; j < deep; j++)
                for (int i = 0; i < wide; i++)
                {
                    float x = west + (i + 0.5f) * Grid, z = south + (j + 0.5f) * Grid, least = Farthest * Farthest;
                    int best = -1;
                    for (int k = 0; k < points.Length; k++)
                    {
                        float dx = points[k].at.x - x, dz = points[k].at.z - z, d = dx * dx + dz * dz;
                        if (d >= least) continue;
                        least = d;
                        best = k;
                    }
                    kept[j * wide + i] = (short)best;
                }
            nearest[a] = kept;
        }
    }

    static float Flat(Vector3 a, Vector3 b) => Mathf.Sqrt((a.x - b.x) * (a.x - b.x) + (a.z - b.z) * (a.z - b.z));

    public float LongOf(int arm) => alongs[arm][alongs[arm].Length - 1];

    public int ArmNamed(string name)
    {
        for (int a = 0; a < arms.Count; a++) if (arms[a].name == name) return a;
        return -1;
    }

    public bool On(int arm, float x, float z, out RiverPlace place)
    {
        place = default;
        int i = Mathf.FloorToInt((x - west) / Grid), j = Mathf.FloorToInt((z - south) / Grid);
        if (i < 0 || j < 0 || i >= wide || j >= deep) return false;
        int near = nearest[arm][j * wide + i];
        if (near < 0) return false;
        var points = arms[arm].points;
        float least = float.MaxValue, on = 0f, past = 0f;
        int best = -1;
        for (int k = Mathf.Max(0, near - 5); k < Mathf.Min(points.Length - 1, near + 5); k++)
        {
            var a = points[k].at;
            var b = points[k + 1].at;
            float dx = b.x - a.x, dz = b.z - a.z, t = ((x - a.x) * dx + (z - a.z) * dz) / Mathf.Max(dx * dx + dz * dz, 1e-5f), held = Mathf.Clamp01(t);
            float ox = x - a.x - dx * held, oz = z - a.z - dz * held, d = ox * ox + oz * oz;
            if (d >= least) continue;
            least = d;
            best = k;
            on = held;
            past = k == 0 && t < 0f || k == points.Length - 2 && t > 1f ? 1f : 0f;
        }
        if (best < 0) return false;
        var p = points[best];
        var q = points[best + 1];
        float wx = q.at.x - p.at.x, wz = q.at.z - p.at.z, m = Mathf.Max(Mathf.Sqrt(wx * wx + wz * wz), 1e-4f), off = Mathf.Sqrt(least);
        place.passage = arm;
        place.step = best;
        place.along = alongs[arm][best] + m * on;
        place.way = new Vector2(wx / m, wz / m);
        place.off = (x - p.at.x) * wz - (z - p.at.z) * wx >= 0f ? off : -off;
        place.half = Mathf.Lerp(p.wide, q.wide, on) * 0.5f;
        place.deep = Mathf.Lerp(p.deep, q.deep, on);
        place.level = Mathf.Lerp(p.at.y + p.deep, q.at.y + q.deep, on);
        place.slope = (p.at.y + p.deep - q.at.y - q.deep) / m;
        place.speed = arms[arm].flow / (place.half * 2f * place.deep * Shape);
        if (past > 0f) place.off += place.off >= 0f ? 100f : -100f;
        return true;
    }

    static float Weight(RiverPlace p)
    {
        float over = Mathf.Abs(p.off) / p.half;
        return over > 25f ? 0.0001f / (over * over) : over < 1.7f ? 0.02f + (1.7f - over) * (1.7f - over) : 0.02f / (over - 0.7f);
    }

    static bool Beside(RiverPlace p, float y) => y > p.level - 6.5f && y < p.level + 3.5f;

    public bool At(float x, float y, float z, out RiverPlace place)
    {
        place = default;
        float most = 0f;
        for (int a = 0; a < arms.Count; a++)
        {
            if (!On(a, x, z, out var here) || !Beside(here, y)) continue;
            float w = Weight(here);
            if (w <= most) continue;
            most = w;
            place = here;
        }
        return most > 0f;
    }

    public float Level(float x, float y, float z)
    {
        float sum = 0f, whole = 0f;
        for (int a = 0; a < arms.Count; a++)
        {
            if (!On(a, x, z, out var here) || !Beside(here, y)) continue;
            float w = Weight(here);
            sum += here.level * w;
            whole += w;
        }
        return whole > 0f ? sum / whole : PassageRock.Dry;
    }

    public Vector2 Current(float x, float y, float z)
    {
        float cx = 0f, cz = 0f, whole = 0f;
        for (int a = 0; a < arms.Count; a++)
        {
            if (!On(a, x, z, out var here) || !Beside(here, y)) continue;
            float w = Weight(here), over = Mathf.Abs(here.off) / here.half;
            whole += w;
            if (over > 6f) continue;
            float share = over < 1f ? Middle - Edge * over * over : over < Stops ? (Middle - Edge) * (Stops - over) / (Stops - 1f) : -Turns * Mathf.Clamp01((over - Stops) * 2f) * Mathf.Clamp01(3f - over);
            float speed = here.speed * share, closing = 0f;
            var points = arms[a].points;
            if (over < 1f) closing = (points[here.step + 1].wide - points[here.step].wide) * 0.5f / Mathf.Max(PassageNet.StepLong * 0.5f, Flat(points[here.step].at, points[here.step + 1].at)) * here.off / here.half * speed;
            cx += w * (here.way.x * speed + here.way.y * closing);
            cz += w * (here.way.y * speed - here.way.x * closing);
        }
        return whole > 0f ? new Vector2(cx / whole, cz / whole) : Vector2.zero;
    }

    public float White(float x, float y, float z)
    {
        if (!At(x, y, z, out var here)) return 0f;
        float over = Mathf.Abs(here.off) / here.half;
        return Mathf.Clamp01(here.slope * 26f - 0.18f) * Mathf.Clamp01(1.5f - over);
    }

    public float Wave(float x, float z, float white, float clock)
    {
        if (white <= 0f) return 0f;
        return white * (0.15f * Mathf.Sin(x * 1.3f + z * 0.9f - clock * 1.1f) + 0.1f * Mathf.Sin(x * 0.7f - z * 2.3f + clock * 2.3f) + 0.06f * Mathf.Sin(x * 3.1f + z * 2.7f - clock * 4.1f));
    }
}
