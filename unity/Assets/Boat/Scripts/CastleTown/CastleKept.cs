using System.Collections.Generic;
using System.IO;
using UnityEngine;

// The castle town's people as they are kept in the game's files (#1824, Resources/CastleFolk/ways.bytes): each as the plan has them (CastlePerson), with their way from their door and, for those who go to and fro all day, the round they walk, in half centimetres; and its beasts with the free spots about them. Written by core/Experiments/E1824 (folk) whenever the town's people or houses change; a test holds it to the plan.
public static class CastleKept
{
    public const string Folder = "CastleFolk", File = "ways";
    public const float Fine = 50f;
    const int Mark = 0x31574643;

    public static byte[] Write(IReadOnlyList<CastlePerson> all, IReadOnlyList<CastleBeast> beasts)
    {
        var to = new MemoryStream();
        using var w = new BinaryWriter(to);
        w.Write(Mark);
        w.Write(all.Count);
        foreach (var p in all)
        {
            w.Write((byte)p.role);
            w.Write(p.act);
            w.Write(p.room ?? "");
            foreach (float v in new[] { p.at.x, p.at.y, p.high, p.turn, p.phase, p.pace, p.from, p.to }) w.Write(v);
            w.Write(p.indoors);
            Line(w, p.way);
            Line(w, p.walks);
        }
        w.Write(beasts.Count);
        foreach (var b in beasts)
        {
            w.Write((byte)b.kind);
            foreach (float v in new[] { b.at.x, b.at.y, b.at.z, b.turn }) w.Write(v);
            w.Write(b.lies);
            Line(w, new List<Vector3>(b.spots));
        }
        return to.ToArray();
    }

    static void Line(BinaryWriter w, List<Vector3> line)
    {
        w.Write((ushort)(line?.Count ?? 0));
        if (line == null) return;
        foreach (var p in line)
            for (int k = 0; k < 3; k++) w.Write((short)Mathf.RoundToInt(p[k] * Fine));
    }

    public static (List<CastlePerson> folk, List<CastleBeast> beasts) Read(byte[] from)
    {
        using var r = new BinaryReader(new MemoryStream(from));
        if (r.ReadInt32() != Mark) throw new System.FormatException("not the castle town's people");
        var all = new List<CastlePerson>(r.ReadInt32());
        for (int k = all.Capacity; k > 0; k--)
        {
            var p = new CastlePerson { role = (CastleRole)r.ReadByte(), act = r.ReadString(), room = r.ReadString() };
            (p.at.x, p.at.y, p.high, p.turn, p.phase, p.pace, p.from, p.to) = (r.ReadSingle(), r.ReadSingle(), r.ReadSingle(), r.ReadSingle(), r.ReadSingle(), r.ReadSingle(), r.ReadSingle(), r.ReadSingle());
            p.indoors = r.ReadBoolean();
            p.way = Line(r);
            p.walks = Line(r);
            all.Add(p);
        }
        var beasts = new List<CastleBeast>(r.ReadInt32());
        for (int k = beasts.Capacity; k > 0; k--) beasts.Add(new CastleBeast { kind = (CastleBeastKind)r.ReadByte(), at = new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle()), turn = r.ReadSingle(), lies = r.ReadBoolean(), spots = Line(r)?.ToArray() ?? new Vector3[0] });
        return (all, beasts);
    }

    static List<Vector3> Line(BinaryReader r)
    {
        int many = r.ReadUInt16();
        if (many == 0) return null;
        var line = new List<Vector3>(many);
        for (; many > 0; many--) line.Add(new Vector3(r.ReadInt16(), r.ReadInt16(), r.ReadInt16()) / Fine);
        return line;
    }
}
