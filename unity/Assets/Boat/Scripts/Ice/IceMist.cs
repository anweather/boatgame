using System.Collections.Generic;
using UnityEngine;

// The mist before the ice wall (W03): how thick it lies at a place along the wall over quarter hours of the world's clock, how far one sees in it, and its curtains standing before the face as mesh data, a layer each at MistLayers off it.
public static class IceMist
{
    public const float MistSee = 450f, MistThinnest = 9000f, ClearSee = 60000f, MistTime = 900f, MistCell = 8000f;
    public const float MistEach = 100f;
    const int MistSalt = 7305;
    static readonly float[] MistLayers = { 40f, 320f, 1000f, 2200f, 4000f };
    static readonly float[] MistHeights = { -4f, 40f, 110f, 260f };

    public static float Thick(int seed, float x, double world)
    {
        double t = world / MistTime;
        double whole = System.Math.Floor(t);
        float f = (float)(t - whole);
        int g = (int)(((long)whole % 100000 + 100000) % 100000);
        float a = 0.5f + 0.5f * IceWall.Smooth(seed, x, MistCell, MistSalt + 2 * g), b = 0.5f + 0.5f * IceWall.Smooth(seed, x, MistCell, MistSalt + 2 * g + 2);
        return Mathf.SmoothStep(0f, 1f, Mathf.Lerp(a, b, f * f * (3f - 2f * f)));
    }

    public static float See(int seed, Vector2 at, double world)
    {
        float off = IceWall.Line - at.y;
        if (off >= IceWall.MistFrom) return float.PositiveInfinity;
        float atLine = Mathf.Exp(Mathf.Lerp(Mathf.Log(MistThinnest), Mathf.Log(MistSee), Thick(seed, at.x, world)));
        return atLine * Mathf.Pow(ClearSee / atLine, Mathf.Max(0f, off) / IceWall.MistFrom);
    }

    public static int MistColumns => Mathf.RoundToInt(2f * IceStrip.Span / MistEach) + 1;

    public static float Foremost => MistLayers[^1];

    public static float Highest => MistHeights[^1];

    public static int MistLayerCount => MistLayers.Length;

    public static int MistRows => MistHeights.Length;

    public static void Mist(int seed, float middle, List<Vector3> points, List<Vector2> uv, List<int> triangles)
    {
        points.Clear();
        uv.Clear();
        triangles.Clear();
        int columns = MistColumns, rows = MistHeights.Length;
        for (int layer = 0; layer < MistLayers.Length; layer++)
            for (int c = 0; c < columns; c++)
            {
                float x = middle - IceStrip.Span + c * MistEach, face = IceWall.FaceZ(seed, x);
                for (int row = 0; row < rows; row++)
                {
                    points.Add(new Vector3(x, MistHeights[row], face - MistLayers[layer]));
                    uv.Add(new Vector2(x, MistLayers[layer]));
                }
                if (c == 0) continue;
                int a0 = (layer * columns + c - 1) * rows, b0 = a0 + rows;
                for (int row = 0; row + 1 < rows; row++)
                {
                    triangles.Add(a0 + row); triangles.Add(a0 + row + 1); triangles.Add(b0 + row);
                    triangles.Add(b0 + row); triangles.Add(a0 + row + 1); triangles.Add(b0 + row + 1);
                }
            }
    }

    public static void MistThick(int seed, float middle, double world, List<Color> colors)
    {
        colors.Clear();
        int columns = MistColumns, rows = MistHeights.Length;
        for (int layer = 0; layer < MistLayers.Length; layer++)
            for (int c = 0; c < columns; c++)
            {
                float thick = Thick(seed, middle - IceStrip.Span + c * MistEach, world);
                for (int row = 0; row < rows; row++) colors.Add(new Color(thick, (float)layer / (MistLayers.Length - 1), 0f, 1f));
            }
    }
}
