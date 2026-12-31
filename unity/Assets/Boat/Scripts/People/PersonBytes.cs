// The numbers and letters of the people's packed files (PersonShape, PersonMove), read from their bytes, the low one first, by sums alone, so that what reads them runs in the browser too.
public static class PersonBytes
{
    public static int UShort(byte[] d, int at) => d[at] | d[at + 1] << 8;

    public static int Short(byte[] d, int at)
    {
        int whole = UShort(d, at);
        return whole < 32768 ? whole : whole - 65536;
    }

    public static int Int(byte[] d, int at) => UShort(d, at) | UShort(d, at + 2) << 16;

    public static float Float(byte[] d, int at)
    {
        int whole = Int(d, at), power = whole >> 23 & 255, share = whole & 0x7fffff;
        double size = (power == 0 ? share : share | 0x800000) * System.Math.Pow(2.0, (power == 0 ? 1 : power) - 150);
        return (float)(whole < 0 ? -size : size);
    }

    public static string Letters(byte[] d, int at, int count)
    {
        var letters = new char[count];
        for (int i = 0; i < count; i++) letters[i] = (char)d[at + i];
        return new string(letters);
    }
}
