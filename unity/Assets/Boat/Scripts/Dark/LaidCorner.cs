// The light laid on one corner as the graphics card is handed it: sixteen bytes in the corner's own spare numbers (TEXCOORD4 to TEXCOORD7, four bytes each, in this order, a stream of its own beside the mesh), the lamps' light and the sky's share kept as square roots so that the dark has as many steps as the bright. A corner nothing was laid on reads as nought, which no laid one is. The shader reads it back by the same sums (Shaders/DarkPlaces.hlsl).
using System.Runtime.InteropServices;
using UnityEngine;

[StructLayout(LayoutKind.Sequential)]
public struct LaidCorner
{
    public const int Bytes = 16, Groups = 128;
    public const float Brightest = 6f, BrightestThrown = 0.25f;

    public Color32 first, second, way, thrown;

    static byte Share(float v) => (byte)Mathf.RoundToInt(255f * Mathf.Sqrt(Mathf.Clamp01(v)));

    static float Back(byte b) => b / 255f * (b / 255f);

    static byte Signed(float v) => (byte)Mathf.Clamp(Mathf.RoundToInt(127f * v) + 128, 1, 255);

    static float SignedBack(byte b) => (b - 128) / 127f;

    public static LaidCorner Of(in LaidOne laid)
    {
        float sure = Mathf.Min(1f, laid.way.magnitude);
        var way = sure > 1e-4f ? laid.way / sure : Vector3.up;
        float sum = Mathf.Abs(way.x) + Mathf.Abs(way.y) + Mathf.Abs(way.z), x = way.x / sum, z = way.z / sum;
        if (way.y < 0f) (x, z) = ((1f - Mathf.Abs(z)) * (x < 0f ? -1f : 1f), (1f - Mathf.Abs(x)) * (z < 0f ? -1f : 1f));
        Vector3 a = laid.first / Brightest, b = laid.second / Brightest;
        var t = laid.thrown / BrightestThrown;
        return new LaidCorner
        {
            first = new Color32(Share(a.x), Share(a.y), Share(a.z), Share(laid.sky)),
            second = new Color32(Share(b.x), Share(b.y), Share(b.z), Share(sure)),
            way = new Color32(Signed(x), Signed(z), (byte)laid.firstGroup, (byte)laid.secondGroup),
            thrown = new Color32(Share(t.x), Share(t.y), Share(t.z), Share(t.w)),
        };
    }

    public LaidOne Read()
    {
        float x = SignedBack(way.r), z = SignedBack(way.g), y = 1f - Mathf.Abs(x) - Mathf.Abs(z);
        if (y < 0f) (x, z) = ((1f - Mathf.Abs(z)) * (x < 0f ? -1f : 1f), (1f - Mathf.Abs(x)) * (z < 0f ? -1f : 1f));
        return new LaidOne
        {
            first = new Vector3(Back(first.r), Back(first.g), Back(first.b)) * Brightest,
            second = new Vector3(Back(second.r), Back(second.g), Back(second.b)) * Brightest,
            sky = Back(first.a),
            way = new Vector3(x, y, z).normalized * Back(second.a),
            firstGroup = way.b,
            secondGroup = way.a,
            thrown = new Vector4(Back(thrown.r), Back(thrown.g), Back(thrown.b), Back(thrown.a)) * BrightestThrown,
        };
    }

    public static LaidCorner[] Of(LaidOne[] all)
    {
        var corners = new LaidCorner[all.Length];
        for (int i = 0; i < all.Length; i++) corners[i] = Of(all[i]);
        return corners;
    }
}
