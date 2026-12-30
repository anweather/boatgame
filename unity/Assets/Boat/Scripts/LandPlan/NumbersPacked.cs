// Numbers of an island's ground written small and read back the very same (brief 572, LandKept): each is told by how its bits differ from what its neighbours to the left, above and above left would have it (whole numbers only, so every processor finds the same), small differences up and down in turns, and the four bytes of all of them laid apart, so that those nearly always nought lie together and pack to nothing. Rows are `wide` long. Lists of whole numbers are told by their steps (PutSteps), a rock's blocks by the seven corners of each cube before (PutBlocks), records with their bytes laid apart (PutApart).
using System;
using System.IO;
using System.Runtime.InteropServices;

public static class NumbersPacked
{
    const byte Nothing = 0, AllNought = 1, Told = 2;

    public static void PutNear(this BinaryWriter w, float[] all, int wide)
    {
        w.Write(all == null ? Nothing : Array.TrueForAll(all, v => BitConverter.SingleToInt32Bits(v) == 0) ? AllNought : Told);
        if (all == null) return;
        w.Write(all.Length);
        w.Write(wide);
        if (Array.TrueForAll(all, v => BitConverter.SingleToInt32Bits(v) == 0)) return;
        w.Write(Apart(MemoryMarshal.Cast<float, int>(all.AsSpan()), wide));
    }

    public static float[] TakeNear(this BinaryReader r)
    {
        byte how = r.ReadByte();
        if (how == Nothing) return null;
        var all = new float[r.ReadInt32()];
        int wide = r.ReadInt32();
        if (how == AllNought) return all;
        if (how != Told) throw new InvalidDataException("numbers told in no known way");
        Together(Bytes(r, all.Length * 4), MemoryMarshal.Cast<float, int>(all.AsSpan()), wide);
        return all;
    }

    public static void PutNearBytes(this BinaryWriter w, byte[] all, int wide, int each)
    {
        int n = all.Length / each, row = wide * each;
        var apart = new byte[all.Length];
        for (int k = 0; k < all.Length; k++)
        {
            bool first = k % row < each, top = k < row;
            int left = first ? 0 : all[k - each], above = top ? 0 : all[k - row], corner = first || top ? 0 : all[k - row - each];
            apart[k % each * n + k / each] = (byte)(all[k] - (left + above - corner));
        }
        w.Write(wide);
        w.Write(all.Length);
        w.Write(apart);
    }

    public static byte[] TakeNearBytes(this BinaryReader r, int each)
    {
        int row = r.ReadInt32() * each, many = r.ReadInt32(), n = many / each;
        var apart = Bytes(r, many);
        var all = new byte[many];
        for (int o = 0; o < each; o++)
            for (int from = o; from < many; from += row)
            {
                int left = 0, corner = 0;
                for (int k = from; k < from - o + row && k < many; k += each)
                {
                    int above = k >= row ? all[k - row] : 0;
                    left = (byte)(left + above - corner + apart[o * n + k / each]);
                    corner = above;
                    all[k] = (byte)left;
                }
            }
        return all;
    }

    static byte[] ApartOf(ReadOnlySpan<byte> all, int each)
    {
        int n = all.Length / each;
        var apart = new byte[all.Length];
        for (int o = 0; o < each; o++)
            for (int k = 0; k < n; k++) apart[o * n + k] = all[k * each + o];
        return apart;
    }

    static void TogetherOf(byte[] apart, Span<byte> into, int each)
    {
        int n = into.Length / each;
        for (int o = 0; o < each; o++)
            for (int k = 0; k < n; k++) into[k * each + o] = apart[o * n + k];
    }

    static byte[] Bytes(BinaryReader r, int many)
    {
        var all = r.ReadBytes(many);
        return all.Length == many ? all : throw new EndOfStreamException();
    }

    public static void PutApart<T>(this BinaryWriter w, T[] all) where T : unmanaged
    {
        w.Write(all?.Length ?? -1);
        if (all == null || all.Length == 0) return;
        var bytes = MemoryMarshal.AsBytes(all.AsSpan());
        w.Write(ApartOf(bytes, bytes.Length / all.Length));
    }

    public static T[] TakeApart<T>(this BinaryReader r) where T : unmanaged
    {
        int count = r.ReadInt32();
        if (count < 0) return null;
        var all = new T[count];
        if (count == 0) return all;
        var bytes = MemoryMarshal.AsBytes(all.AsSpan());
        TogetherOf(Bytes(r, bytes.Length), bytes, bytes.Length / count);
        return all;
    }

    public static void PutSteps(this BinaryWriter w, int[] all)
    {
        w.Write(all?.Length ?? -1);
        if (all == null) return;
        var steps = new int[all.Length];
        for (int k = 0; k < steps.Length; k++) steps[k] = Turned(unchecked(all[k] - (k > 0 ? all[k - 1] : 0)));
        w.Write(ApartOf(MemoryMarshal.AsBytes(steps.AsSpan()), 4));
    }

    public static int[] TakeSteps(this BinaryReader r)
    {
        int count = r.ReadInt32();
        if (count < 0) return null;
        var all = new int[count];
        TogetherOf(Bytes(r, count * 4), MemoryMarshal.AsBytes(all.AsSpan()), 4);
        for (int k = 0; k < count; k++) all[k] = unchecked(Back(all[k]) + (k > 0 ? all[k - 1] : 0));
        return all;
    }

    public static void PutSteps(this BinaryWriter w, ushort[] all)
    {
        w.Write(all?.Length ?? -1);
        if (all == null) return;
        var steps = new short[all.Length];
        for (int k = 0; k < steps.Length; k++) steps[k] = Turned(unchecked((short)(all[k] - (k > 0 ? all[k - 1] : 0))));
        w.Write(ApartOf(MemoryMarshal.AsBytes(steps.AsSpan()), 2));
    }

    public static ushort[] TakeShortSteps(this BinaryReader r)
    {
        int count = r.ReadInt32();
        if (count < 0) return null;
        var all = new ushort[count];
        var steps = new short[count];
        TogetherOf(Bytes(r, count * 2), MemoryMarshal.AsBytes(steps.AsSpan()), 2);
        for (int k = 0; k < count; k++) all[k] = unchecked((ushort)(Back(steps[k]) + (k > 0 ? all[k - 1] : 0)));
        return all;
    }

    const int BlocksAtOnce = 64;

    static int CornerSum(ReadOnlySpan<short> all, int k, int x, int y, int z, int side)
    {
        int right = 2, up = 2 * side, on = 2 * side * side, sum = 0;
        if (x > 0) sum += all[k - right];
        if (y > 0) sum += all[k - up];
        if (z > 0) sum += all[k - on];
        if (x > 0 && y > 0) sum -= all[k - right - up];
        if (x > 0 && z > 0) sum -= all[k - right - on];
        if (y > 0 && z > 0) sum -= all[k - up - on];
        return x > 0 && y > 0 && z > 0 ? sum + all[k - right - up - on] : sum;
    }

    public static void PutBlocks(this BinaryWriter w, short[] all, int side)
    {
        int each = side * side * side * 2;
        var steps = new short[all.Length];
        for (int from = 0; from < all.Length; from += each)
            for (int c = 0; c < each; c++) steps[from + c] = Turned(unchecked((short)(all[from + c] - CornerSum(all.AsSpan(from, each), c, c / 2 % side, c / 2 / side % side, c / 2 / side / side, side))));
        w.Write(all.Length);
        w.Write(ApartOf(MemoryMarshal.AsBytes(steps.AsSpan()), 2));
    }

    public static short[] TakeBlocks(this BinaryReader r, int side)
    {
        int n = r.ReadInt32(), each = side * side * side * 2, blocks = n / each;
        var apart = Bytes(r, n * 2);
        var all = new short[n];
        LowWork.For(0, (blocks + BlocksAtOnce - 1) / BlocksAtOnce, part =>
        {
            for (int b = part * BlocksAtOnce; b < Math.Min(blocks, (part + 1) * BlocksAtOnce); b++) Block(apart, n, b * each, all.AsSpan(b * each, each), side);
        });
        return all;
    }

    static void Block(byte[] apart, int n, int from, Span<short> block, int side)
    {
        for (int z = 0, c = 0; z < side; z++)
            for (int y = 0; y < side; y++)
                for (int x = 0; x < side; x++, c += 2)
                {
                    block[c] = unchecked((short)(Back((short)(apart[from + c] | apart[n + from + c] << 8)) + CornerSum(block, c, x, y, z, side)));
                    block[c + 1] = unchecked((short)(Back((short)(apart[from + c + 1] | apart[n + from + c + 1] << 8)) + CornerSum(block, c + 1, x, y, z, side)));
                }
    }

    static int Turned(int off) => (off << 1) ^ (off >> 31);

    static int Back(int told) => (int)((uint)told >> 1) ^ -(told & 1);

    static short Turned(short off) => (short)((off << 1) ^ (off >> 15));

    static short Back(short told) => (short)((ushort)told >> 1 ^ -(told & 1));

    static int InOrder(int bits) => bits ^ ((bits >> 31) & 0x7fffffff);

    static byte[] Apart(ReadOnlySpan<int> all, int wide)
    {
        int n = all.Length;
        var bytes = new byte[n * 4];
        for (int k = 0; k < n; k++)
        {
            int left = k % wide > 0 ? InOrder(all[k - 1]) : 0, above = k >= wide ? InOrder(all[k - wide]) : 0, corner = k % wide > 0 && k >= wide ? InOrder(all[k - wide - 1]) : 0;
            int off = unchecked(InOrder(all[k]) - (left + above - corner));
            int told = Turned(off);
            bytes[k] = (byte)told;
            bytes[n + k] = (byte)(told >> 8);
            bytes[2 * n + k] = (byte)(told >> 16);
            bytes[3 * n + k] = (byte)((uint)told >> 24);
        }
        return bytes;
    }

    static void Together(byte[] bytes, Span<int> into, int wide)
    {
        int n = into.Length;
        for (int from = 0; from < n; from += wide)
        {
            int left = 0, corner = 0;
            for (int k = from; k < Math.Min(n, from + wide); k++)
            {
                int told = bytes[k] | bytes[n + k] << 8 | bytes[2 * n + k] << 16 | bytes[3 * n + k] << 24;
                int above = from > 0 ? into[k - wide] : 0;
                left = unchecked(left + above - corner + Back(told));
                corner = above;
                into[k] = left;
            }
        }
        for (int k = 0; k < n; k++) into[k] = InOrder(into[k]);
    }
}
