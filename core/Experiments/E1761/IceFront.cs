// The game's own ice wall round one crevasse (#1761), asked as a body: IceStrip's columns, 2.5 m apart as the game draws them, laid in the page's metres (nought at the cave's mouth, the sea to the south, ice to the north), and how far any place is before that face.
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
    }

    public (float[] outward, float[] up, float[] set, float shade) Column(float x)
    {
        float[] outward = new float[IceStrip.Rows], up = new float[IceStrip.Rows], set = new float[IceStrip.Rows];
        float shade = IceStrip.ColumnAt(seed, worldX + x, outward, up, set);
        return (outward, up, set, shade);
    }

    public float Line(float x) => IceWall.FaceZ(seed, worldX + x) - worldZ;

    float Back(int c, float y, float line)
    {
        var (outward, up, _, _) = columns[Mathf.Clamp(c, From, To)];
        for (int row = 0; row + 1 < IceStrip.Rows; row++)
        {
            if (y > up[row + 1]) continue;
            return line - Mathf.Lerp(outward[row], outward[row + 1], Mathf.InverseLerp(up[row], up[row + 1], y));
        }
        return 1e4f;
    }

    public float Face(float x, float y)
    {
        float u = x / Each;
        int c = Mathf.FloorToInt(u);
        float a = Back(c, y, Line(c * Each)), b = Back(c + 1, y, Line((c + 1) * Each));
        return Mathf.Lerp(a, b, u - c);
    }

    public (float set, float shade, Vector3 shelter) Look(float x, float y)
    {
        int c = Mathf.Clamp(Mathf.RoundToInt(x / Each), From, To);
        var (_, up, set, shade) = columns[c];
        int row = 0;
        while (row + 2 < IceStrip.Rows && y > up[row + 1]) row++;
        float t = Mathf.InverseLerp(up[row], up[row + 1], y);
        int s = (c - From) * IceStrip.Rows + row;
        return (Mathf.Lerp(set[row], set[row + 1], t), shade, Vector3.Lerp(shelter[s], shelter[s + 1], t));
    }

    public float Before(Vector3 p) => Face(p.x, p.y) - p.z;
}
