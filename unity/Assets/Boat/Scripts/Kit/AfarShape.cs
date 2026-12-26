using System;
using System.Collections.Generic;
using UnityEngine;

// The cheap shape a building is given from afar (#1766): faces laid in sheets, round bands, posts and single plates, each with where it lies on its own small chart (DotsAMetre) for a picture, and the group whose edges are shaded softly together (Soft).
public sealed class AfarShape
{
    public sealed class Chart
    {
        public readonly int wide, high;
        public readonly bool round;

        public Chart(float across, float up, bool round)
        {
            wide = Mathf.Max(1, Mathf.CeilToInt(across * DotsAMetre));
            high = Mathf.Max(1, Mathf.CeilToInt(up * DotsAMetre));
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

        public Vector3 Way
        {
            get
            {
                var way = Vector3.zero;
                for (int i = 1; i + 1 < at.Length; i++) way += Vector3.Cross(at[i] - at[0], at[i + 1] - at[0]);
                return way.normalized;
            }
        }
    }

    public const int Hard = -1;
    public const float DotsAMetre = 6f;
    const float Flat = 1e-3f;

    public readonly List<Face> faces = new();
    public readonly List<Chart> charts = new();
    int softs;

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

    void Laid(int soft, int chart, Vector3[] at, Vector2[] on)
    {
        var kept = new List<int>();
        for (int i = 0; i < at.Length; i++)
            if ((at[i] - at[(i + 1) % at.Length]).sqrMagnitude > Flat * Flat) kept.Add(i);
        if (kept.Count >= 3) faces.Add(new Face(kept.ConvertAll(i => at[i]).ToArray(), kept.ConvertAll(i => on[i]).ToArray(), soft, chart));
    }

    public void Add(int soft, params Vector3[] at)
    {
        Vector3 along = (at[1] - at[0]).normalized, up = Vector3.Cross(Vector3.Cross(at[1] - at[0], at[2] - at[0]), along).normalized;
        var on = Array.ConvertAll(at, p => new Vector2(Vector3.Dot(p - at[0], along), Vector3.Dot(p - at[0], up)));
        Vector2 lo = on[0], hi = on[0];
        foreach (var p in on) (lo, hi) = (Vector2.Min(lo, p), Vector2.Max(hi, p));
        var chart = new Chart(hi.x - lo.x, hi.y - lo.y, false);
        charts.Add(chart);
        Laid(soft, charts.Count - 1, at, Array.ConvertAll(on, p => new Vector2((p.x - lo.x) / Mathf.Max(Flat, hi.x - lo.x) * chart.wide, (p.y - lo.y) / Mathf.Max(Flat, hi.y - lo.y) * chart.high)));
    }

    public void Facing(int soft, Vector3 outward, params Vector3[] at)
    {
        if (Vector3.Dot(Vector3.Cross(at[1] - at[0], at[2] - at[0]), outward) < 0f) Array.Reverse(at);
        Add(soft, at);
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
        var chart = new Chart(along[columns], up[rows], round);
        charts.Add(chart);
        Vector2 On(int i, int j) => new(along[i] / along[columns] * chart.wide, up[j] / up[rows] * chart.high);
        for (int j = 0; j < rows; j++)
            for (int i = 0; i < columns; i++)
                Laid(soft, charts.Count - 1, new[] { at(i, j), at(i + 1, j), at(i + 1, j + 1), at(i, j + 1) }, new[] { On(i, j), On(i + 1, j), On(i + 1, j + 1), On(i, j + 1) });
    }

    public void Post(Vector3 foot, Vector3 top, float thick, int sides = 3) =>
        Round(sides, 1, (i, j) => (j == 0 ? foot : top) + new Vector3(Mathf.Sin(2f * Mathf.PI * i / sides), 0f, Mathf.Cos(2f * Mathf.PI * i / sides)) * (thick * 0.5f), Soft());

    public void Take(AfarShape other)
    {
        foreach (var f in other.faces) faces.Add(new Face(f.at, f.on, f.soft == Hard ? Hard : f.soft + softs, f.chart + charts.Count));
        charts.AddRange(other.charts);
        softs += other.softs;
    }

    public AfarShape Moved(Quaternion by, Vector3 to)
    {
        var moved = new AfarShape { softs = softs };
        foreach (var f in faces) moved.faces.Add(new Face(Array.ConvertAll(f.at, p => to + by * p), f.on, f.soft, f.chart));
        moved.charts.AddRange(charts);
        return moved;
    }
}
