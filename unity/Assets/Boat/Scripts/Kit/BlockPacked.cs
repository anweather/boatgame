using System;
using UnityEngine;

// A picture and its smaller copies packed into the blocks the graphics card reads (BC3, four by four pixels in sixteen bytes) on a worker (#1709, the islands' leaf sheets), so the main thread only hands the bytes over: Unity's own packing of a sheet this size holds the frame up. Alpha and colour each lie on the line between a block's two ends; clear pixels have no say in the colour's.
public static class BlockPacked
{
    static int Blocks(int side) => Math.Max(1, (side + 3) / 4);

    public static int Bytes(int wide, int high, int mips, bool opaque = false)
    {
        int sum = 0;
        for (int m = 0; m < mips; m++) sum += Blocks(wide >> m) * Blocks(high >> m) * (opaque ? 8 : 16);
        return sum;
    }

    public static byte[] Packed(Color[][] mips, int wide, int high, bool opaque = false)
    {
        var into = new byte[Bytes(wide, high, mips.Length, opaque)];
        int at = 0, each = opaque ? 8 : 16;
        for (int m = 0; m < mips.Length; m++)
        {
            int w = Math.Max(1, wide >> m), h = Math.Max(1, high >> m), across = Blocks(w), down = Blocks(h), from = at;
            var picture = mips[m];
            LowWork.For(0, down, row =>
            {
                Span<Color> block = stackalloc Color[16];
                Span<byte> whole = stackalloc byte[16];
                for (int column = 0; column < across; column++)
                {
                    for (int k = 0; k < 16; k++) block[k] = picture[Math.Min(row * 4 + k / 4, h - 1) * w + Math.Min(column * 4 + k % 4, w - 1)].gamma;
                    Block(block, whole);
                    whole.Slice(16 - each).CopyTo(new Span<byte>(into, from + (row * across + column) * each, each));
                }
            });
            at += across * down * each;
        }
        return into;
    }

    static int Byte(float v) => Mathf.Clamp(Mathf.RoundToInt(v * 255f), 0, 255);

    static ushort Short(Vector3 c) => (ushort)(Mathf.Clamp(Mathf.RoundToInt(c.x * 31f), 0, 31) << 11 | Mathf.Clamp(Mathf.RoundToInt(c.y * 63f), 0, 63) << 5 | Mathf.Clamp(Mathf.RoundToInt(c.z * 31f), 0, 31));

    static Vector3 Long(ushort c) => new((c >> 11) / 31f, (c >> 5 & 63) / 63f, (c & 31) / 31f);

    static void Block(ReadOnlySpan<Color> from, Span<byte> into)
    {
        int low = 255, high = 0;
        foreach (var c in from) (low, high) = (Math.Min(low, Byte(c.a)), Math.Max(high, Byte(c.a)));
        into[0] = (byte)high;
        into[1] = (byte)low;
        ulong alphas = 0;
        if (high > low)
            for (int k = 0; k < 16; k++)
            {
                int step = Mathf.RoundToInt((high - Byte(from[k].a)) * 7f / (high - low)), code = step == 0 ? 0 : step == 7 ? 1 : step + 1;
                alphas |= (ulong)code << (k * 3);
            }
        for (int k = 0; k < 6; k++) into[2 + k] = (byte)(alphas >> (k * 8));

        Vector3 mean = Vector3.zero, lo = Vector3.one, hi = Vector3.zero;
        float sum = 0f;
        foreach (var c in from)
        {
            float w = c.a + 0.02f;
            var v = new Vector3(c.r, c.g, c.b);
            mean += v * w;
            sum += w;
            if (c.a < 0.15f) continue;
            (lo, hi) = (Vector3.Min(lo, v), Vector3.Max(hi, v));
        }
        mean *= 1f / sum;
        if (hi.x < lo.x) (lo, hi) = (mean, mean);
        Vector3 axis = hi - lo, a = mean, b = mean;
        for (int turn = 0; turn < 3; turn++)
        {
            var next = Vector3.zero;
            foreach (var c in from)
            {
                var v = new Vector3(c.r, c.g, c.b) - mean;
                next += v * (Vector3.Dot(v, axis) * (c.a + 0.02f));
            }
            if (next.sqrMagnitude < 1e-12f) break;
            axis = next.normalized;
        }
        if (axis.sqrMagnitude > 1e-9f)
        {
            axis = axis.normalized;
            float least = 0f, most = 0f;
            foreach (var c in from)
            {
                if (c.a < 0.15f) continue;
                float t = Vector3.Dot(new Vector3(c.r, c.g, c.b) - mean, axis);
                (least, most) = (Mathf.Min(least, t), Mathf.Max(most, t));
            }
            (a, b) = (mean + axis * (most * 0.95f), mean + axis * (least * 0.95f));
        }
        ushort first = Short(a), second = Short(b);
        if (first < second) (first, second) = (second, first);
        into[8] = (byte)first;
        into[9] = (byte)(first >> 8);
        into[10] = (byte)second;
        into[11] = (byte)(second >> 8);
        uint colours = 0;
        Vector3 one = Long(first), two = Long(second), way = two - one;
        float length = way.sqrMagnitude;
        if (length > 1e-9f)
            for (int k = 0; k < 16; k++)
            {
                int step = Mathf.Clamp(Mathf.RoundToInt(3f * Vector3.Dot(new Vector3(from[k].r, from[k].g, from[k].b) - one, way) / length), 0, 3);
                uint code = step == 0 ? 0u : step == 3 ? 1u : (uint)step + 1u;
                colours |= code << (k * 2);
            }
        for (int k = 0; k < 4; k++) into[12 + k] = (byte)(colours >> (k * 8));
    }

    public static Color At(byte[] packed, int from, int wide, int x, int y)
    {
        int at = from + (y / 4 * (wide / 4) + x / 4) * 16, k = y % 4 * 4 + x % 4;
        ulong alphas = 0;
        for (int i = 0; i < 6; i++) alphas |= (ulong)packed[at + 2 + i] << (i * 8);
        int code = (int)(alphas >> (k * 3) & 7), high = packed[at], low = packed[at + 1];
        float a = code == 0 ? high : code == 1 ? low : ((8 - code) * high + (code - 1) * low) / 7f;
        Vector3 one = Long((ushort)(packed[at + 8] | packed[at + 9] << 8)), two = Long((ushort)(packed[at + 10] | packed[at + 11] << 8));
        int step = packed[at + 12 + k / 4] >> (k % 4 * 2) & 3;
        var c = step == 0 ? one : step == 1 ? two : Vector3.Lerp(one, two, (step - 1) / 3f);
        return new Color(c.x, c.y, c.z, a / 255f);
    }
}
