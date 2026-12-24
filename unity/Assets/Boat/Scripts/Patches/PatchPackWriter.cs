using System.Text;

// The bytes a thing's patches are packed into (PatchPack): numbers in as few bytes as they need, a signed one folded so that small ones either side of nothing are short; the last byte first, on every machine.
sealed class PatchPackWriter
{
    byte[] b = new byte[256];
    int n;

    void Room(int k)
    {
        if (n + k > b.Length) System.Array.Resize(ref b, System.Math.Max(b.Length * 2, n + k));
    }

    public void Byte(byte v)
    {
        Room(1);
        b[n++] = v;
    }

    public void Var(ulong v)
    {
        Room(10);
        while (v >= 0x80)
        {
            b[n++] = (byte)(v | 0x80);
            v >>= 7;
        }
        b[n++] = (byte)v;
    }

    public void Signed(int v) => Var((ulong)(uint)((v << 1) ^ (v >> 31)));

    public void Long(long v)
    {
        for (int k = 0; k < 8; k++) Byte((byte)(v >> (8 * k)));
    }

    public void Double(double v) => Long(System.BitConverter.DoubleToInt64Bits(v));

    public void Float(float v)
    {
        int bits = System.BitConverter.SingleToInt32Bits(v);
        for (int k = 0; k < 4; k++) Byte((byte)(bits >> (8 * k)));
    }

    public void Text(string s)
    {
        var bytes = Encoding.UTF8.GetBytes(s);
        Var((ulong)bytes.Length);
        Room(bytes.Length);
        System.Array.Copy(bytes, 0, b, n, bytes.Length);
        n += bytes.Length;
    }

    public byte[] ToArray()
    {
        var r = new byte[n];
        System.Array.Copy(b, r, n);
        return r;
    }
}
