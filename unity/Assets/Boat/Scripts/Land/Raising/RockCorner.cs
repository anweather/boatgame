using System.Runtime.InteropServices;
using UnityEngine;

// A corner of an island's rocks as the graphics card holds it (660): its place as it was, to the bit, so no two rocks part and nothing flickers; its way in four small numbers, what the ground's shader reads of its colour in four more, and its lichen in halves: 28 bytes where it was 72, and 36 on an island whose rocks wear made looks, which are kept in halves for they may pass one. The card opens them itself; the shader reads what it read. Seen says what it reads, for the benches and the tests.
[StructLayout(LayoutKind.Sequential)]
public struct RockCorner
{
    public Vector3 position;
    public uint normal, color, lichenXY, lichenZW;

    public static RockCorner Of(Vector3 at, Vector3 way, Color colour, Vector4 lichen) => new()
    {
        position = at,
        normal = Signed(way.x) | Signed(way.y) << 8 | Signed(way.z) << 16,
        color = Share(colour.r) | Share(colour.g) << 8 | Share(colour.b) << 16 | Share(colour.a) << 24,
        lichenXY = Halves(lichen.x, lichen.y), lichenZW = Halves(lichen.z, lichen.w),
    };

    static uint Signed(float v) => (uint)(byte)(sbyte)Mathf.RoundToInt(Mathf.Clamp(v, -1f, 1f) * 127f);

    static uint Share(float v) => (uint)Mathf.RoundToInt(Mathf.Clamp01(v) * 255f);

    public static uint Halves(float a, float b) => Half(a) | Half(b) << 16;

    static uint Half(float v)
    {
        int bits = System.BitConverter.SingleToInt32Bits(v), sign = bits >> 16 & 0x8000, power = (bits >> 23 & 0xFF) - 112, rest = bits & 0x7FFFFF;
        if (power <= 0)
        {
            if (power < -10) return (uint)sign;
            int small = (rest | 0x800000) >> 13 - power;
            return (uint)(sign | small + 1 >> 1);
        }
        if (power >= 31) return (uint)(sign | 0x7BFF);
        int whole = sign | power << 10 | rest >> 13;
        return (uint)(whole + (rest >> 12 & 1));
    }

    static float Whole(uint h)
    {
        int power = (int)(h >> 10 & 31), rest = (int)(h & 1023);
        float v = power == 0 ? rest / 1024f * 6.103515625e-5f : (1f + rest / 1024f) * Mathf.Pow(2f, power - 15);
        return (h & 0x8000) != 0 ? -v : v;
    }

    static float Opened(uint of, int at) => Mathf.Max(-1f, (sbyte)(of >> at) / 127f);

    static float Shared(uint of, int at) => (of >> at & 255) / 255f;

    public Vector3 WaySeen => new(Opened(normal, 0), Opened(normal, 8), Opened(normal, 16));

    public Color ColourSeen => new(Shared(color, 0), Shared(color, 8), Shared(color, 16), Shared(color, 24));

    public Vector4 LichenSeen => FourSeen(lichenXY, lichenZW);

    public static Vector4 FourSeen(uint xy, uint zw) => new(Whole(xy & 0xFFFF), Whole(xy >> 16), Whole(zw & 0xFFFF), Whole(zw >> 16));
}

[StructLayout(LayoutKind.Sequential)]
public struct RockCornerLooked
{
    public Vector3 position;
    public uint normal, color, lookXY, lookZW, lichenXY, lichenZW;

    public static RockCornerLooked Of(in RockCorner c, Vector4 look) => new()
    {
        position = c.position, normal = c.normal, color = c.color, lookXY = RockCorner.Halves(look.x, look.y), lookZW = RockCorner.Halves(look.z, look.w), lichenXY = c.lichenXY, lichenZW = c.lichenZW,
    };

    public Vector4 LookSeen => RockCorner.FourSeen(lookXY, lookZW);
}
