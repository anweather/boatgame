using System;
using System.Collections.Generic;
using UnityEngine;

// The cheap shape a building is given from afar (#1766): faces laid in sheets, round bands, posts and single plates, each with where it lies on its own small chart (DotsAMetre) for a picture, and the group whose edges are shaded softly together (Soft).
public sealed class AfarShape
{
    public sealed class Chart
    {
        public readonly int wide, high;
        public readonly bool round, dark;

        public Chart(float across, float up, bool round, float dots, bool dark = false)
        {
            this.dark = dark;
            wide = Mathf.Max(1, Mathf.CeilToInt(across * dots));
            high = Mathf.Max(1, Mathf.CeilToInt(up * dots));
            this.round = round;
        }
    }

    public readonly struct Face
    {
        public readonly Vector3[] at;
        public readonly Vector2[] on;
        public readonly int soft, chart;

        public Face(Vector3[] at, Vector2[] on, int soft, int chart)
        {
            this.at = at;
            this.on = on;
            this.soft = soft;
            this.chart = chart;
        }

        Vector3 Twice
        {
            get
            {
                var way = Vector3.zero;
                for (int i = 1; i + 1 < at.Length; i++) way += Vector3.Cross(at[i] - at[0], at[i + 1] - at[0]);
                return way;
            }
        }

        public Vector3 Way => Twice.normalized;

        public float Area => Twice.magnitude * 0.5f;
    }

    public const int Hard = -1;
    public const float DotsAMetre = 6f;
    const float Flat = 1e-3f;

    public readonly List<Face> faces = new();
    public readonly List<Chart> charts = new();
    public readonly List<string> looks = new();
    readonly float dots;
    int softs;

    public AfarShape(float dots = DotsAMetre) => this.dots = dots;

    public int Triangles
    {
        get
        {
            int n = 0;
            foreach (var f in faces) n += f.at.Length - 2;
            return n;
        }
    }

    public int Soft() => softs++;

    public static bool Apart(Vector3 a, Vector3 b) => (a - b).sqrMagnitude > Flat * Flat;

    void Laid(int soft, int chart, Vector3[] at, Vector2[] on)
    {
        var kept = new List<int>();
        for (int i = 0; i < at.Length; i++)
            if (Apart(at[i], at[(i + 1) % at.Length])) kept.Add(i);
        if (kept.Count >= 3) faces.Add(new Face(kept.ConvertAll(i => at[i]).ToArray(), kept.ConvertAll(i => on[i]).ToArray(), soft, chart));
    }

    public void Add(int soft, params Vector3[] at)
    {
        Vector3 along = (at[1] - at[0]).normalized, up = Vector3.Cross(Vector3.Cross(at[1] - at[0], at[2] - at[0]), along).normalized;
        var on = Array.ConvertAll(at, p => new Vector2(Vector3.Dot(p - at[0], along), Vector3.Dot(p - at[0], up)));
        Vector2 lo = on[0], hi = on[0];
        foreach (var p in on) (lo, hi) = (Vector2.Min(lo, p), Vector2.Max(hi, p));
        var chart = new Chart(hi.x - lo.x, hi.y - lo.y, false, dots);
        charts.Add(chart);
        Laid(soft, charts.Count - 1, at, Array.ConvertAll(on, p => new Vector2((p.x - lo.x) / Mathf.Max(Flat, hi.x - lo.x) * chart.wide, (p.y - lo.y) / Mathf.Max(Flat, hi.y - lo.y) * chart.high)));
    }

    public void Dark(params Vector3[] at)
    {
        charts.Add(new Chart(0f, 0f, false, dots, true));
        Laid(Hard, charts.Count - 1, at, Array.ConvertAll(at, _ => Vector2.one * 0.5f));
    }

    public void Facing(int soft, Vector3 outward, params Vector3[] at)
    {
        if (Vector3.Dot(Vector3.Cross(at[1] - at[0], at[2] - at[0]), outward) < 0f) Array.Reverse(at);
        Add(soft, at);
    }

    public void Upright(Vector3 lo, Vector3 hi)
    {
        Vector3 At(int i, float y) => new(i % 4 is 1 or 2 ? hi.x : lo.x, y, i % 4 < 2 ? hi.z : lo.z);
        for (int i = 0; i < 4; i++) Add(Hard, At(i, lo.y), At(i + 1, lo.y), At(i + 1, hi.y), At(i, hi.y));
        Add(Hard, At(0, hi.y), At(1, hi.y), At(2, hi.y), At(3, hi.y));
    }

    public void Round(int sides, int rows, Func<int, int, Vector3> at, int soft) => Sheet(sides, rows, (i, j) => at(i % sides, j), soft, true);

    public void Along(int columns, int rows, Func<int, int, Vector3> at, int soft) => Sheet(columns, rows, at, soft, false);

    void Sheet(int columns, int rows, Func<int, int, Vector3> at, int soft, bool round)
    {
        float[] along = new float[columns + 1], up = new float[rows + 1];
        for (int i = 0; i < columns; i++)
        {
            float most = 0f;
            for (int j = 0; j <= rows; j++) most = Mathf.Max(most, (at(i + 1, j) - at(i, j)).magnitude);
            along[i + 1] = along[i] + most;
        }
        for (int j = 0; j < rows; j++)
        {
            float mean = 0f;
            for (int i = 0; i < columns; i++) mean += (at(i, j + 1) - at(i, j)).magnitude / columns;
            up[j + 1] = up[j] + mean;
        }
        var chart = new Chart(along[columns], up[rows], round, dots);
        charts.Add(chart);
        Vector2 On(int i, int j) => new(along[i] / along[columns] * chart.wide, up[j] / up[rows] * chart.high);
        for (int j = 0; j < rows; j++)
            for (int i = 0; i < columns; i++)
                Laid(soft, charts.Count - 1, new[] { at(i, j), at(i + 1, j), at(i + 1, j + 1), at(i, j + 1) }, new[] { On(i, j), On(i + 1, j), On(i + 1, j + 1), On(i, j + 1) });
    }

    public void Post(Vector3 foot, Vector3 top, float thick, int sides = 3) =>
        Round(sides, 1, (i, j) => (j == 0 ? foot : top) + new Vector3(Mathf.Sin(2f * Mathf.PI * i / sides), 0f, Mathf.Cos(2f * Mathf.PI * i / sides)) * (thick * 0.5f), Soft());

    public void Pole(Vector3 foot, Vector3 top, float thick)
    {
        var along = (top - foot).normalized;
        var side = Vector3.Cross(along, Mathf.Abs(along.y) > 0.7f ? Vector3.right : Vector3.up).normalized;
        var other = Vector3.Cross(side, along);
        Vector3 Out(int i) => (side * Mathf.Sin(2f * Mathf.PI * i / 3f) + other * Mathf.Cos(2f * Mathf.PI * i / 3f)) * (thick * 0.5f);
        Round(3, 1, (i, j) => (j == 0 ? foot : top) + Out(i), Hard);
    }

    public static AfarShape Of(KitMesh mesh)
    {
        var s = new AfarShape();
        foreach (var k in mesh.skins)
            for (int i = 0; i < k.triangles.Count;)
            {
                s.Add(Hard, Fan(k.triangles, ref i).ConvertAll(v => k.vertices[v]).ToArray());
                while (s.looks.Count < s.faces.Count) s.looks.Add(k.look);
            }
        return s;
    }

    static List<int> Fan(List<int> triangles, ref int i)
    {
        int first = triangles[i], second = triangles[i + 1], last = triangles[i + 2];
        bool turned = second > last;
        var fan = new List<int> { second, last };
        for (i += 3; i < triangles.Count && triangles[i] == first; i += 3)
        {
            int b = triangles[i + 1], c = triangles[i + 2];
            if (b == last) fan.Add(last = c);
            else if (c == second) fan.Insert(0, second = b);
            else break;
        }
        fan.Insert(turned ? fan.Count : 0, first);
        return fan;
    }

    public void Take(AfarShape other)
    {
        foreach (var f in other.faces) faces.Add(new Face(f.at, f.on, f.soft == Hard ? Hard : f.soft + softs, f.chart + charts.Count));
        charts.AddRange(other.charts);
        softs += other.softs;
    }

    public AfarShape Moved(Quaternion by, Vector3 to)
    {
        var moved = new AfarShape(dots) { softs = softs };
        foreach (var f in faces) moved.faces.Add(new Face(Array.ConvertAll(f.at, p => to + by * p), f.on, f.soft, f.chart));
        moved.charts.AddRange(charts);
        return moved;
    }
}
