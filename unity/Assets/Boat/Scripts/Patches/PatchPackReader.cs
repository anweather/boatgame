using System.Text;

// The packed patches read back (PatchPack), a number at a time as PatchPackWriter wrote them; bytes that end too soon or a number that never does are a FormatException, for the caller to begin the thing clean.
sealed class PatchPackReader
{
    readonly byte[] b;
    int n;

    public PatchPackReader(byte[] b) => this.b = b ?? throw new System.FormatException("no patches");

    public bool AtEnd => n == b.Length;

    public int At => n;

    public byte Byte()
    {
        if (n >= b.Length) throw new System.FormatException("the patches end too soon");
        return b[n++];
    }

    public ulong Var()
    {
        ulong v = 0;
        for (int shift = 0; shift < 64; shift += 7)
        {
            byte x = Byte();
            v |= (ulong)(x & 0x7F) << shift;
            if (x < 0x80) return v;
        }
        throw new System.FormatException("a number too long");
    }

    public int Signed()
    {
        ulong v = Var();
        return (int)((uint)v >> 1) ^ -(int)((uint)v & 1);
    }

    public long Long()
    {
        long v = 0;
        for (int k = 0; k < 8; k++) v |= (long)Byte() << (8 * k);
        return v;
    }

    public double Double() => System.BitConverter.Int64BitsToDouble(Long());

    public float Float()
    {
        int bits = 0;
        for (int k = 0; k < 4; k++) bits |= Byte() << (8 * k);
        return System.BitConverter.Int32BitsToSingle(bits);
    }

    public string Text()
    {
        int len = (int)Var();
        if (len < 0 || n + len > b.Length) throw new System.FormatException("the patches end too soon");
        var s = Encoding.UTF8.GetString(b, n, len);
        n += len;
        return s;
    }
}
