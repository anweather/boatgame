using System.IO;

// The file a town is kept in (TownKept, HollowKept): what it is, the number of its layout, how long each part is, and the parts one after another, so that they are read apart on the workers; written beside itself first, so a file cut short is never taken for a whole one.
public static class TownFile
{
    public static void Write(string file, string says, int format, byte[][] parts)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(file)));
        using (var to = new BinaryWriter(File.Create(file + ".part")))
        {
            to.Write(says);
            to.Write(format);
            to.Write(parts.Length);
            foreach (var p in parts) to.Write(p.Length);
            foreach (var p in parts) to.Write(p);
        }
        if (File.Exists(file)) File.Delete(file);
        File.Move(file + ".part", file);
    }

    public static (byte[] all, int[] from, int[] length) Parts(string file, string says, int format)
    {
        var all = File.ReadAllBytes(file);
        int[] from, length;
        using (var r = new BinaryReader(new MemoryStream(all)))
        {
            if (r.ReadString() != says || r.ReadInt32() != format) throw new InvalidDataException($"{file} is not a {says} of format {format}");
            length = new int[r.ReadInt32()];
            from = new int[length.Length];
            for (int i = 0; i < length.Length; i++) length[i] = r.ReadInt32();
            int at = (int)r.BaseStream.Position;
            for (int i = 0; i < length.Length; at += length[i++]) from[i] = at;
        }
        return (all, from, length);
    }
}
