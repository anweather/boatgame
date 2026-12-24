using System.IO;
using System.IO.Compression;
using System.Text;

// A long text of the crew's as it is sent to the others: the chart and the asks grow with every shore and every job, a letter of a text takes two bytes on the way, and one call of the network carries 64 KB at most and throws over it, so after some three hundred kilometres sailed a friend's chart would stand still for good. Packed small, a text ten times as long still goes.
public static class TextPacked
{
    public const int CarriedAtMost = 64 * 1024 - 256;

    public static byte[] Pack(string text)
    {
        var letters = Encoding.UTF8.GetBytes(text ?? "");
        using var into = new MemoryStream();
        using (var packs = new DeflateStream(into, CompressionLevel.Fastest, true)) packs.Write(letters, 0, letters.Length);
        return into.ToArray();
    }

    public static string Open(byte[] told)
    {
        if (told == null || told.Length == 0) return "";
        using var opens = new DeflateStream(new MemoryStream(told), CompressionMode.Decompress);
        using var read = new StreamReader(opens, Encoding.UTF8);
        return read.ReadToEnd();
    }
}
