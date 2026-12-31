using System.Text;
using UnityEngine;

// A person's body written as the small file PersonShape reads, for the tools that pack the people's figures.
public static class ShapeWritten
{
    public static byte[] Bytes(this PersonShape shape)
    {
        using var all = new System.IO.MemoryStream();
        using var w = new System.IO.BinaryWriter(all);
        w.Write(Encoding.ASCII.GetBytes(PersonShape.Stamp));
        w.Write((ushort)shape.points.Length);
        w.Write((ushort)shape.Triangles);
        w.Write((byte)shape.shapes.Count);
        void Put(Vector3 v, float grain)
        {
            for (int k = 0; k < 3; k++) w.Write((short)Mathf.Clamp(Mathf.RoundToInt(v[k] * grain), -32767, 32767));
        }
        foreach (var p in shape.points) Put(p, PersonShape.Grain);
        w.Write(shape.bones);
        w.Write(shape.weights);
        foreach (int c in shape.corners) w.Write((ushort)c);
        foreach (var c in shape.colours) w.Write(new[] { c.r, c.g, c.b });
        foreach (var p in shape.parts) w.Write((byte)p);
        foreach (int p in shape.planes) w.Write((ushort)p);
        foreach (var (title, (of, by)) in shape.shapes)
        {
            w.Write((byte)title.Length);
            w.Write(Encoding.ASCII.GetBytes(title));
            w.Write((ushort)of.Length);
            foreach (int i in of) w.Write((ushort)i);
            foreach (var v in by) Put(v, PersonShape.MoveGrain);
        }
        w.Flush();
        return all.ToArray();
    }
}
