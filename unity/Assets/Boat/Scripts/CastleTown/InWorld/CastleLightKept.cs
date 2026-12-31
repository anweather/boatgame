using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// The light of the castle town's rooms as it is kept in the game's files (Resources/CastleLight/rooms.bytes), for it is the same in every game: each laid room's box (CastleRoomLight, DarkBox) packed as a town's corners are (LaidKept), with which of its cells lie within its walls, and a mark of what it was laid from (Mark: its faces, panes and flames, in order), by which a test finds a file older than the rooms. Written by core/Experiments/E1824 (light). A file that has another place for a room (Fits) is not used, and the light is then laid as the town stands.
public sealed class CastleLightKept
{
    public const string Folder = "CastleLight", File = "rooms";
    public const float Near = 0.02f;
    public const int MarkLong = 48;
    public const float SameMark = 0.1f;
    const int Sign = 0x314C4843;

    public sealed class One
    {
        public byte number;
        public string name;
        public Vector3 low, size;
        public float[] mark;
        internal byte[] light;
        internal int across, up, deep;
        internal byte[] indoors;

        public DarkBox Box()
        {
            var cells = LaidKept.Read(light, 0, light.Length);
            var within = new bool[cells.Length];
            for (int i = 0; i < within.Length; i++) within[i] = (indoors[i >> 3] >> (i & 7) & 1) != 0;
            return new DarkBox(low, size, across, up, deep, cells, within);
        }
    }

    readonly Dictionary<byte, One> rooms = new();

    public int Count => rooms.Count;

    public One Of(CastleRoom room) => rooms.TryGetValue(room.number, out var one) && one.name == room.name && Holds(one, room) ? one : null;

    static bool Holds(One one, CastleRoom room)
    {
        var (low, high) = CastleRoomLight.Bounds(room);
        return (one.low - low).magnitude < Near && (one.low + one.size - high).magnitude < Near;
    }

    public bool Fits(IReadOnlyList<CastleRoom> all)
    {
        foreach (var r in all)
            if (r.laid && Of(r) == null) return false;
        return true;
    }

    public static byte[] Write(IReadOnlyList<CastleRoom> all, IReadOnlyList<CastleFace> faces, Action<CastleRoom, DarkBox> told = null)
    {
        var to = new MemoryStream();
        using var w = new BinaryWriter(to);
        w.Write(Sign);
        foreach (var r in all)
        {
            if (!r.laid) continue;
            var its = CastleRoomLight.LitBy(r, faces);
            var box = CastleRoomLight.Lay(r, its);
            told?.Invoke(r, box);
            w.Write(r.number);
            w.Write(r.name);
            foreach (var v in new[] { box.low, box.size })
                for (int k = 0; k < 3; k++) w.Write(v[k]);
            foreach (int n in new[] { box.across, box.up, box.deep }) w.Write((ushort)n);
            foreach (float m in Mark(r, its)) w.Write(m);
            var within = new byte[(box.Count + 7) / 8];
            for (int i = 0; i < box.Count; i++)
                if (box.Indoors[i]) within[i >> 3] |= (byte)(1 << (i & 7));
            w.Write(within);
            var light = LaidKept.Packed(box.Cells());
            w.Write(light.Length);
            w.Write(light);
        }
        w.Write((byte)0);
        return to.ToArray();
    }

    public static CastleLightKept Read(byte[] from)
    {
        using var r = new BinaryReader(new MemoryStream(from));
        if (r.ReadInt32() != Sign) throw new FormatException("not the light of the castle town's rooms");
        var kept = new CastleLightKept();
        for (byte number = r.ReadByte(); number != 0; number = r.ReadByte())
        {
            var one = new One { number = number, name = r.ReadString() };
            one.low = new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle());
            one.size = new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle());
            (one.across, one.up, one.deep) = (r.ReadUInt16(), r.ReadUInt16(), r.ReadUInt16());
            one.mark = new float[MarkLong];
            for (int k = 0; k < MarkLong; k++) one.mark[k] = r.ReadSingle();
            one.indoors = r.ReadBytes((one.across * one.up * one.deep + 7) / 8);
            one.light = r.ReadBytes(r.ReadInt32());
            kept.rooms[number] = one;
        }
        return kept;
    }

    public static float[] Mark(CastleRoom room, IReadOnlyList<CastleFace> its)
    {
        var sums = new double[MarkLong];
        var from = room.low;
        double Place(Vector3 p) => (p.x - from.x) * 1.0 + (p.y - from.y) * 1.7 + (p.z - from.z) * 2.3;
        const int things = 4;
        for (int i = 0; i < its.Count; i++)
        {
            var f = its[i];
            sums[things + (int)((long)i * (MarkLong - things) / its.Count)] += Place(f.a) + 1.1 * Place(f.b) + 1.2 * Place(f.c) + (f.triangle ? 0.0 : 1.3 * Place(f.d)) + (f.tint.r + 2.0 * f.tint.g + 3.0 * f.tint.b) / 255.0;
        }
        foreach (var p in room.panes) sums[0] += Place(p.at) + p.across.magnitude + p.along.magnitude;
        foreach (var l in room.flames) sums[l.allDay ? 1 : 2] += Place(l.at) * l.strong + l.strong;
        if (room.beside != null)
            foreach (var l in room.beside.flames) sums[3] += Place(l.at) * l.strong + (l.allDay ? 1.0 : 2.0);
        return Array.ConvertAll(sums, s => (float)s);
    }

    public static float Off(float[] a, float[] b)
    {
        float most = 0f;
        for (int k = 0; k < MarkLong; k++) most = Mathf.Max(most, Mathf.Abs(a[k] - b[k]));
        return most;
    }
}
