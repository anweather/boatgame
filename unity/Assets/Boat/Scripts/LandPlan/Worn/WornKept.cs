using System.IO;
using System.IO.Compression;

// The valley isle's worn mountains kept as a file beside the isle's own (#1770): what WornValley makes of it, for it hangs on nothing but that file and the five places, and takes over a second to work out; so nobody waits for it and every machine has the same mountains. How much higher or lower each cell of the middle stands, each less the one before it, and its look, packed. Made anew by `dotnet run --project core/Experiments/E1770 -c Release -- worn-file <the isle's folder>` after any change to the isle's file or to WornValley, and held to it by WornValleyTests.
public static class WornKept
{
    public const string Name = "worn.bin";
    const int Mark = 0x1770, Reaches = 864, FromWest = WornValley.FromWest * WornValley.Every, FromNorth = WornValley.FromNorth * WornValley.Every;

    public static IsleFileGround Read(string folder, IsleFileGround before)
    {
        string at = Path.Combine(folder, Name);
        return File.Exists(at) ? Of(File.ReadAllBytes(at), before) : null;
    }

    static int Cell(int k, int w) => (k / Reaches + FromNorth) * w + k % Reaches + FromWest;

    public static IsleFileGround Of(byte[] packed, IsleFileGround before)
    {
        const int Many = Reaches * Reaches;
        using var whole = new MemoryStream();
        using (var from = new DeflateStream(new MemoryStream(packed), CompressionMode.Decompress)) from.CopyTo(whole);
        var bytes = whole.ToArray();
        if (bytes.Length != 8 + Many * 3 || System.BitConverter.ToInt32(bytes, 0) != Mark || System.BitConverter.ToInt32(bytes, 4) != before.w) return null;
        var by = new short[Many];
        var looks = (byte[])before.Looks.Clone();
        int last = 0;
        for (int k = 0; k < Many; k++)
        {
            last += (short)(bytes[8 + k] | bytes[8 + Many + k] << 8);
            by[k] = (short)last;
            looks[Cell(k, before.w)] = bytes[8 + 2 * Many + k];
        }
        return before.Raised(k => by[k], k => Cell(k, before.w), Many, looks);
    }

    public static byte[] Pack(IsleFileGround before, IsleFileGround worn)
    {
        const int Many = Reaches * Reaches;
        var bytes = new byte[8 + Many * 3];
        System.BitConverter.GetBytes(Mark).CopyTo(bytes, 0);
        System.BitConverter.GetBytes(before.w).CopyTo(bytes, 4);
        int last = 0;
        for (int k = 0; k < Many; k++)
        {
            int c = Cell(k, before.w), by = worn.Units(c) - before.Units(c), step = by - last;
            (bytes[8 + k], bytes[8 + Many + k], bytes[8 + 2 * Many + k]) = ((byte)step, (byte)(step >> 8), worn.Looks[c]);
            last = by;
        }
        using var to = new MemoryStream();
        using (var packed = new DeflateStream(to, CompressionLevel.Optimal, true)) packed.Write(bytes, 0, bytes.Length);
        return to.ToArray();
    }
}
