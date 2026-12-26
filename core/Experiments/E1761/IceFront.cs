// The game's own ice wall round one crevasse (#1761), asked as a body: IceStrip's columns, 2.5 m apart as the game draws them, laid in the page's metres (nought at the cave's mouth, the sea to the south, ice to the north), and how far any place is before that face.
using System.Collections.Concurrent;
using System.Collections.Generic;
using UnityEngine;

public sealed class IceFront
{
    public const float Crevasse = 35855f, MouthAside = 30f;

    public readonly int seed;
    public readonly float worldX, worldZ;
    readonly Dictionary<int, (float[] outward, float[] up, float[] set, float shade)> columns = new();
    const float Each = IceStrip.FineStep;
    const int From = -100, To = 100;
    readonly List<Vector3> shelter = new();
    readonly Vector3[] ways;
    readonly ConcurrentDictionary<int, float> lines = new();

    public IceFront(int seed)
    {
        this.seed = seed;
        worldX = World.West + Crevasse + MouthAside;
        for (int c = From; c <= To; c++) columns[c] = Column(c * Each);
        worldZ = 0f;
        worldZ = Face(0f, 0.6f);
        var at = new List<Vector3>();
        for (int c = From; c <= To; c++) for (int row = 0; row < IceStrip.Rows; row++) at.Add(new Vector3(c * Each, columns[c].up[row], Line(c * Each) - columns[c].outward[row]));
        IceStrip.Shelter(at, shelter);
        ways = new Vector3[at.Count];
        IceStrip.Normals(at.ToArray(), To - From + 1, 0, To - From, ways);
    }

    public (float[] outward, float[] up, float[] set, float shade) Column(float x)
    {
        float[] outward = new float[IceStrip.Rows], up = new float[IceStrip.Rows], set = new float[IceStrip.Rows];
        float shade = IceStrip.ColumnAt(seed, worldX + x, outward, up, set);
        return (outward, up, set, shade);
    }

    public float Line(float x) => IceWall.FaceZ(seed, worldX + x) - worldZ;

    (int c, int row, float t, float s, bool upper) Within(float x, float y)
    {
        float u = Mathf.Clamp(x / Each, From, To - 0.001f);
        int c = Mathf.FloorToInt(u), row = 0;
        float t = u - c;
        float[] a = columns[c].up, b = columns[c + 1].up;
        float Seam(int r) => Mathf.Lerp(a[r], b[r], t);
        while (row + 2 < IceStrip.Rows && y > Seam(row + 1)) row++;
        bool upper = y > Mathf.Lerp(a[row + 1], b[row], t);
        float s = upper ? (Seam(row + 1) - y) / Mathf.Max(b[row + 1] - b[row], 1e-3f) : (y - Seam(row)) / Mathf.Max(a[row + 1] - a[row], 1e-3f);
        return (c, row, t, Mathf.Max(s, upper ? 0f : -1e4f), upper);
    }

    static float On((int c, int row, float t, float s, bool upper) at, System.Func<int, int, float> of)
    {
        var (c, row, t, s, upper) = at;
        if (upper) return of(c + 1, row + 1) + (1f - t) * (of(c, row + 1) - of(c + 1, row + 1)) + s * (of(c + 1, row) - of(c + 1, row + 1));
        return of(c, row) + t * (of(c + 1, row) - of(c, row)) + s * (of(c, row + 1) - of(c, row));
    }

    public float Face(float x, float y) => On(Within(x, y), (c, row) => Line(c) - columns[c].outward[row]);

    float Line(int c)
    {
        if (!lines.TryGetValue(c, out float line)) lines[c] = line = IceWall.FaceZ(seed, worldX + c * Each);
        return line - worldZ;
    }

    public float Top(float x, int row)
    {
        float u = Mathf.Clamp(x / Each, From, To - 0.001f);
        int c = Mathf.FloorToInt(u);
        return Mathf.Lerp(columns[c].up[row], columns[c + 1].up[row], u - c);
    }

    public (float row, float set, float shade, Vector3 shelter, Vector3 way) Look(float x, float y)
    {
        var at = Within(x, y);
        int S(int c, int row) => (c - From) * IceStrip.Rows + row;
        float Of(System.Func<int, int, float> f) => On(at, f);
        var kept = new Vector3(Of((c, r) => shelter[S(c, r)].x), Of((c, r) => shelter[S(c, r)].y), Of((c, r) => shelter[S(c, r)].z));
        var way = new Vector3(Of((c, r) => ways[S(c, r)].x), Of((c, r) => ways[S(c, r)].y), Of((c, r) => ways[S(c, r)].z));
        return (Of((_, r) => r), Of((c, r) => columns[c].set[r]), Of((c, _) => columns[c].shade), kept, way.normalized);
    }

    public float Before(Vector3 p) => Face(p.x, p.y) - p.z;
}
