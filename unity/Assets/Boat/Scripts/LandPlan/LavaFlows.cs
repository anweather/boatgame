// The Evening Door as it was made (#1660), after the Faroes, the north of Skye, Antrim and eastern Iceland: lava that ran out sheet over sheet, each with a thickness of its own, all dipping gently one way through the whole mountain, its walls, its stacks and the stone round its arch. From below, a flow is a thin red soil baked by it, straight columns, a mass of small crooked ones, a rubbly top. Says of any place which flow it lies in, how far up it and in which of its parts, and how far that part has weathered back from the face. Shaders/RockColumns.hlsl counts by the same numbers (RockColumnsTests). Metres round the island's middle, north counted from the arch's own line.
using UnityEngine;

public enum FlowPart { Soil, Columns, Mass, Rubble }

public readonly struct FlowHere
{
    public readonly int flow;
    public readonly float up, thick, soil, columns, rubble;

    public FlowHere(int flow, float up, float thick, float soil, float columns, float rubble)
    {
        this.flow = flow;
        this.up = up;
        this.thick = thick;
        this.soil = soil;
        this.columns = columns;
        this.rubble = rubble;
    }

    public FlowPart Part => up < soil ? FlowPart.Soil : up < columns ? FlowPart.Columns : up < rubble ? FlowPart.Mass : FlowPart.Rubble;
}

public static class LavaFlows
{
    public const float DipEast = 0.014f, DipNorth = 0.047f, ArchEast = -310f;

    static readonly float[] tops = { -4f, 50f, 73f, 90f, 131f, 146f, 167f, 185f, 217f, 234f, 268f, 288f, 330f, 400f };
    static readonly float[] standing = { 0.8f, 0.88f, 0.72f, 0.64f, 0.66f, 0.1f, 0.46f, 0.15f, 0.55f, 0.12f, 0.52f, 0.3f, 0.5f, 0.5f };
    static readonly float[] soils = { 0f, 1.6f, 2.2f, 1.2f, 2.6f, 1.4f, 1.9f, 1.1f, 2.4f, 1.3f, 2.5f, 1.2f, 2f, 2f };

    public static int Count => tops.Length;

    public static float Swell(float x, float y, float z) => 1.3f * Mathf.Sin(x / 83f + z / 117f + y / 57f) + 0.9f * Mathf.Sin(z / 53f - x / 97f + y / 41f);

    public static float Level(Vector3 p) => p.y - DipEast * (p.x - ArchEast) - DipNorth * p.z - Swell(p.x, p.y, p.z);

    public static FlowHere At(Vector3 p, float ragged)
    {
        float level = Level(p);
        int k = 0;
        while (k < tops.Length - 1 && level > tops[k]) k++;
        float from = k == 0 ? -60f : tops[k - 1], thick = tops[k] - from, soil = soils[k];
        return new FlowHere(k, level - from, thick, soil, soil + standing[k] * (thick - soil) + ragged * Mathf.Min(1f, 0.04f * thick), thick - Mathf.Min(4.5f, 0.16f * thick));
    }

    public static float TopOf(int flow, float x, float z)
    {
        float y = tops[flow];
        for (int k = 0; k < 5; k++) y = tops[flow] + DipEast * (x - ArchEast) + DipNorth * z + Swell(x, y, z);
        return y;
    }

    public static float Back(in FlowHere f)
    {
        float over = Mathf.Clamp01((f.up - f.rubble) / (f.thick - f.rubble)), beneath = 1f - Mathf.Clamp01((f.up - 0.55f * f.soil) / (0.7f * f.soil + 0.01f)), rounded = 0.5f + 0.09f * Mathf.Min(f.thick, 36f);
        float mass = Mathf.Clamp01((f.up - f.columns) / 1.6f);
        return rounded * over * over + (0.7f + 0.65f * f.soil) * beneath * beneath * (3f - 2f * beneath) + 0.55f * mass;
    }
}
