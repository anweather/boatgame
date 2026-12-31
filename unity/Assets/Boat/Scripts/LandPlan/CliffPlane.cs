// A corner of a broken cliff's finest skin as it lies on the card with its triangle's edges (711), its fields in the order Unity lays them: place, the first plane where a tangent would lie, look, way, then the other three planes, for a dark place keeps its own numbers in the channels after those. A plane is the way of a face beyond a sharp edge folded into two numbers, how far off it lies from the corner, and how wide the edge may wear with how that grows along it in two bytes; minus one there means the face of a block the stone runs into (CliffEdges, WornRock.hlsl).
using System.Runtime.InteropServices;
using UnityEngine;

[StructLayout(LayoutKind.Sequential)]
public struct CliffWornCorner
{
    public Vector3 at;
    public CliffPlane first;
    public Color32 look, way;
    public CliffPlane second, third, fourth;

    public const int Bytes = 52;
}

[StructLayout(LayoutKind.Sequential)]
public struct CliffPlane
{
    public short x, y, off, wide;

    public const float Farthest = 16f, Widest = 0.25f, Steepest = 0.25f;
    const int Steps = 127;

    public static CliffPlane Of(Vector3 n, float off, float wide, float grows)
    {
        float sum = Mathf.Abs(n.x) + Mathf.Abs(n.y) + Mathf.Abs(n.z), a = n.x / sum, b = n.y / sum;
        if (n.z < 0f) (a, b) = ((1f - Mathf.Abs(b)) * (a >= 0f ? 1f : -1f), (1f - Mathf.Abs(a)) * (b >= 0f ? 1f : -1f));
        return new CliffPlane { x = Share(a), y = Share(b), off = Share(off / Farthest), wide = Both(wide, grows) };
    }

    public static CliffPlane Beside(Vector3 n, float off)
    {
        var plane = Of(n, off, 0f, 0f);
        plane.wide = -1;
        return plane;
    }

    static short Both(float wide, float grows) => (short)(1 + Mathf.RoundToInt(Mathf.Clamp(wide / Widest, -1f, 1f) * Steps + Steps) + 256 * Mathf.RoundToInt(Mathf.Clamp01(grows / Steepest * 0.5f + 0.5f) * Steps));

    public float WideSeen => wide <= 0 ? 0f : Widest * ((wide - 1) % 256 - Steps) / Steps;

    static short Share(float v) => (short)Mathf.RoundToInt(Mathf.Clamp(v, -1f, 1f) * 32767f);

    public Vector4 Seen => new(x / 32767f, y / 32767f, off / 32767f, wide / 32767f);

    public Vector3 Way
    {
        get
        {
            float a = x / 32767f, b = y / 32767f, c = 1f - Mathf.Abs(a) - Mathf.Abs(b), t = Mathf.Max(-c, 0f);
            return new Vector3(a + (a >= 0f ? -t : t), b + (b >= 0f ? -t : t), c).normalized;
        }
    }
}
