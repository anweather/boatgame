using System.Collections.Generic;
using System.IO;
using UnityEngine;

// A dark place's box of light as a file has it (DarkBox): where it lies, which of its cells lie within its walls, its light packed as a town's corners are (LaidKept); and a mark of what it was laid from (Mark), sums a test holds beside the place as it is now, so that a file older than a wall, a window or a lamp is found. Two processors round the last digit differently, so a mark is held to SameMark and not to the bit.
public static class DarkBoxKept
{
    public const int MarkLong = 48;
    public const float SameMark = 0.1f;
    const int Holes = 1, Lamps = 2, Firsts = 4;

    public static void Put(BinaryWriter w, DarkBox box)
    {
        foreach (var v in new[] { box.low, box.size })
            for (int k = 0; k < 3; k++) w.Write(v[k]);
        foreach (int n in new[] { box.across, box.up, box.deep }) w.Write((ushort)n);
        w.Write(box.Indoors != null);
        if (box.Indoors is { } indoors)
        {
            var within = new byte[(box.Count + 7) / 8];
            for (int i = 0; i < box.Count; i++)
                if (indoors[i]) within[i >> 3] |= (byte)(1 << (i & 7));
            w.Write(within);
        }
        var light = LaidKept.Packed(box.Cells());
        w.Write(light.Length);
        w.Write(light);
    }

    public static DarkBox Take(BinaryReader r)
    {
        Vector3 low = new(r.ReadSingle(), r.ReadSingle(), r.ReadSingle()), size = new(r.ReadSingle(), r.ReadSingle(), r.ReadSingle());
        int across = r.ReadUInt16(), up = r.ReadUInt16(), deep = r.ReadUInt16(), count = across * up * deep;
        bool[] within = null;
        if (r.ReadBoolean())
        {
            var bits = r.ReadBytes((count + 7) / 8);
            within = new bool[count];
            for (int i = 0; i < count; i++) within[i] = (bits[i >> 3] >> (i & 7) & 1) != 0;
        }
        var light = r.ReadBytes(r.ReadInt32());
        var cells = LaidKept.Read(light, 0, light.Length);
        if (cells.Length != count) throw new InvalidDataException($"a box of {count} cells with light for {cells.Length}");
        return new DarkBox(low, size, across, up, deep, cells, within);
    }

    public static float[] Mark(LaidPlace place)
    {
        var sums = new double[MarkLong];
        double Place(Vector3 p) => p.x * 1.0 + p.y * 1.7 + p.z * 2.3;
        int faces = place.tris.Length / 3;
        for (int f = 0; f < faces; f++)
        {
            int into = Firsts + (int)((long)f * (MarkLong - Firsts) / faces);
            for (int c = 0; c < 3; c++)
            {
                int corner = place.tris[f * 3 + c];
                sums[into] += (1.0 + 0.1 * c) * Place(place.at[corner]) + Place(place.white[corner]);
            }
        }
        foreach (var h in place.holes) sums[Holes] += Place(h.at) + h.across.magnitude + h.along.magnitude;
        foreach (var l in place.lamps) sums[Lamps] += Place(l.at) * LaidLight.Bright(l.colour) + LaidLight.Bright(l.colour) + l.group;
        return System.Array.ConvertAll(sums, s => (float)s);
    }

    public static float Off(IReadOnlyList<float> a, IReadOnlyList<float> b)
    {
        float most = 0f;
        for (int k = 0; k < MarkLong; k++) most = Mathf.Max(most, Mathf.Abs(a[k] - b[k]));
        return most;
    }
}
