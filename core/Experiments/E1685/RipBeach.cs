// The trial beach of #1685: a straight, gentle beach (1 in 22 under water, as the made islands') on an island of its own, facing the wind, with a hill behind it, and one of three beds: the slope alone, a strip 0.7 m deeper from the water's edge out, or a sandbar along the beach with a trough inside it; the gap through it of a given width at a given place, the sand scooped in behind it. Local places are metres along the beach and metres inland of the straight water's line.
using UnityEngine;

public enum RipBed { Plain, Strip, Bar }

public sealed class RipBeach
{
    public const int Cells = 512;
    public const float Cell = 2f, HalfSide = Cells * Cell * 0.5f, Slope = 1f / 22f, BarOut = 36f, BarDeep = 1f, StripDeeper = 0.7f, Facing = 53.130102f;
    const float ShoreAt = -80f, Straight = 250f, HillFoot = 34f, HillTop = 62f, HillHigh = 13.4f, Back = 330f;

    public readonly RipBed bed;
    public readonly float width, at;
    public readonly bool gap;

    public RipBeach(RipBed bed, float width, float at)
    {
        this.bed = bed;
        this.width = width;
        this.at = at;
        gap = width > 0f && bed != RipBed.Plain;
    }

    public static Vector2 Inland => new(Mathf.Sin(Facing * Mathf.Deg2Rad), Mathf.Cos(Facing * Mathf.Deg2Rad));
    public static Vector2 Along => new(Inland.y, -Inland.x);

    public static Vector2 World(float along, float inland) => Along * along + Inland * (inland + ShoreAt);

    public static Vector2 Local(Vector2 p) => new(Vector2.Dot(p, Along), Vector2.Dot(p, Inland) - ShoreAt);

    public float Through(float along) => gap ? Mathf.Clamp01((width * 0.5f + 2f - Mathf.Abs(along - at)) / 4f) : 0f;

    public float Edge(float along)
    {
        float edge = 1.1f * Mathf.Sin(along * 0.071f + 0.6f) + 0.8f * Mathf.Sin(along * 0.163f + 2.1f);
        float past = Mathf.Max(0f, Mathf.Abs(along) - Straight);
        edge += past * past / 160f;
        float off = (along - at) / (0.45f * width + 4f);
        return gap ? edge + 4f * Mathf.Exp(-off * off) : edge;
    }

    static float Bump(float v, float round) => Mathf.Exp(-v * v / (round * round));

    float Sea(float along, float off)
    {
        float deep = off < 88f ? off * Slope : 4f + (off - 88f) / 12f, through = Through(along);
        if (bed == RipBed.Strip) deep += StripDeeper * through * Shaping.Between(0f, 6f, off);
        if (bed != RipBed.Bar) return -Mathf.Min(deep, 30f);
        float bar = (BarOut * Slope - BarDeep) * Bump(off - BarOut, off < BarOut ? 6f : 8f), trough = 0.55f * Bump(off - 20f, 7f);
        float wander = 0.12f * Mathf.Sin(along * 0.047f + 1.3f) + 0.08f * Mathf.Sin(along * 0.113f);
        deep += trough - bar * (1f - through) * (1f + wander) + 0.35f * through * Bump(off - BarOut, 9f);
        return -Mathf.Min(deep, 30f);
    }

    static float Land(float along, float up)
    {
        float sand = Mathf.Min(up / 12f, 2.3f + 0.25f * Mathf.Sin(along * 0.05f));
        float hill = HillHigh * (1f + 0.12f * Mathf.Sin(along * 0.021f + 0.4f)) - 2.3f;
        return sand + hill * Shaping.Between(HillFoot, HillTop, up);
    }

    public float Height(Vector2 local)
    {
        float off = Edge(local.x) - local.y;
        float front = off > 0f ? Sea(local.x, off) : Land(local.x, -off);
        return Mathf.Min(front, (Back - local.y) / 6f);
    }

    public static Vector2 Middle(int i, int j) => new((i + 0.5f) * Cell - HalfSide, (j + 0.5f) * Cell - HalfSide);

    public float[] Grid()
    {
        var heights = new float[Cells * Cells];
        System.Threading.Tasks.Parallel.For(0, Cells, j =>
        {
            for (int i = 0; i < Cells; i++) heights[j * Cells + i] = Height(Local(Middle(i, j)));
        });
        return heights;
    }
}
