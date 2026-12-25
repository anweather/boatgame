using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using UnityEngine;

// The town in the caps kept in a file: making it whole (CapTownMade) takes most of a minute in the game and some seconds outside it, so what was made (its ground, its light, each cell's shapes and its people) is written as parts that can be read apart, a corner's place in sixteen bits on one lattice for every shape, a millimetre apart, so corners that meet still meet, and its normal in eight, and read again on the workers in about a second. The core's `cap-town-keep <file>` writes it.
public static class CapTownKept
{
    public const int Format = 6;
    public const float Fine = 0.001f, Across = 65000f;
    const string Says = "boat cap town";

    public static void Write(CapTownMade town, string file)
    {
        var parts = new List<byte[]> { Part(w => Ground(w, CapTownGround.The)), Part(w => Light(w, town.light)) };
        parts.AddRange(town.cells.Select(c => Part(w => Cell(w, c))));
        int cells = parts.Count;
        foreach (var hour in town.folk.Keys) parts.Add(Part(w => Folk(w, town.folk[hour])));
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(file)));
        using var to = new BinaryWriter(File.Create(file + ".part"));
        to.Write(Says);
        to.Write(Format);
        to.Write(cells - 2);
        to.Write(town.folk.Count);
        foreach (var hour in town.folk.Keys) to.Write((int)hour);
        to.Write(town.looks.Count);
        foreach (string look in town.looks) to.Write(look);
        foreach (var p in parts) to.Write(p.Length);
        foreach (var p in parts) to.Write(p);
        to.Close();
        if (File.Exists(file)) File.Delete(file);
        File.Move(file + ".part", file);
    }

    public sealed class CapTownOpened
    {
        public readonly byte[] all;
        public readonly int cells;
        public readonly CapHour[] hours;
        public readonly List<string> looks = new();
        readonly int[] from, long_;

        public CapTownOpened(string file)
        {
            all = File.ReadAllBytes(file);
            using var r = new BinaryReader(new MemoryStream(all));
            if (r.ReadString() != Says || r.ReadInt32() != Format) throw new InvalidDataException($"{file} is not a town in the caps of format {Format}");
            cells = r.ReadInt32();
            hours = new CapHour[r.ReadInt32()];
            for (int i = 0; i < hours.Length; i++) hours[i] = (CapHour)r.ReadInt32();
            for (int n = r.ReadInt32(); n > 0; n--) looks.Add(r.ReadString());
            long_ = new int[2 + cells + hours.Length];
            from = new int[long_.Length];
            for (int i = 0; i < long_.Length; i++) long_[i] = r.ReadInt32();
            int at = (int)r.BaseStream.Position;
            for (int i = 0; i < long_.Length; i++)
            {
                from[i] = at;
                at += long_[i];
            }
        }

        BinaryReader Part(int i) => new(new MemoryStream(all, from[i], long_[i], false));

        public CapTownGround Ground()
        {
            using var r = Part(0);
            int across = r.ReadInt32();
            return new CapTownGround(TestGrounds.Of(CapLanding.Key), across, Values<float>(r), Values<Color32>(r), Values<Color32>(r));
        }

        public CapTownLight Light()
        {
            using var r = Part(1);
            var canopies = Values<Vector4>(r);
            var lamps = new CanopyLamp[r.ReadInt32()];
            for (int i = 0; i < lamps.Length; i++) lamps[i] = new CanopyLamp(V(r), r.ReadSingle(), V(r), r.ReadInt32(), (CanopyLampKind)r.ReadInt32());
            var rooms = new CapTownRoom[r.ReadInt32()];
            for (int i = 0; i < rooms.Length; i++)
            {
                rooms[i] = new CapTownRoom { middle = V(r), half = V(r), turn = r.ReadSingle(), number = r.ReadInt32(), fire = Maybe(r), lamp = Maybe(r) };
                rooms[i].doors.AddRange(Values<Vector3>(r));
            }
            var corner = new Vector2(r.ReadSingle(), r.ReadSingle());
            return new CapTownLight(canopies, lamps, rooms, new CanopyLampGrid(corner, r.ReadInt32(), r.ReadInt32(), Values<float>(r)));
        }

        public CapTownMade.CapTownCell Cell(int i)
        {
            using var r = Part(2 + i);
            var c = new CapTownMade.CapTownCell { at = new Vector2Int(r.ReadInt32(), r.ReadInt32()), foot = V(r) };
            Skins(r, c.at, c.glows);
            Skins(r, c.at, c.farGlows);
            Lots(r, c.at, c.near);
            Lots(r, c.at, c.rooms);
            var far = new List<CapTownLot>();
            Lots(r, c.at, far);
            c.plain = far.Find(l => l.shape.part == Plain);
            c.skyline = far.Find(l => l.shape.part != Plain);
            return c;
        }

        public CapFolkMade Folk(int i)
        {
            using var r = Part(2 + cells + i);
            var still = Laid(r);
            var standing = new CapFolk[r.ReadInt32()];
            for (int k = 0; k < standing.Length; k++) standing[k] = One(r);
            var walkers = new CapFolkMade.CapFolkWalker[r.ReadInt32()];
            for (int k = 0; k < walkers.Length; k++)
            {
                var w = walkers[k] = new CapFolkMade.CapFolkWalker { stroll = CapStroll.Of(One(r), CapLanding.Plan), steps = new CapFolkLaid[CapFolkMade.Phases] };
                for (int s = 0; s < w.steps.Length; s++) w.steps[s] = Laid(r);
            }
            return new CapFolkMade(still, standing, walkers);
        }
    }

    static byte[] Part(Action<BinaryWriter> write)
    {
        var to = new MemoryStream();
        using (var w = new BinaryWriter(to, Encoding.UTF8, true)) write(w);
        return to.ToArray();
    }

    static void Values<T>(BinaryWriter w, IReadOnlyCollection<T> values) where T : struct
    {
        w.Write(values.Count);
        w.Write(MemoryMarshal.AsBytes<T>(values.ToArray()));
    }

    static T[] Values<T>(BinaryReader r) where T : struct
    {
        var values = new T[r.ReadInt32()];
        var into = MemoryMarshal.AsBytes<T>(values);
        int read = 0;
        while (read < into.Length)
        {
            int n = r.Read(into.Slice(read));
            if (n <= 0) throw new EndOfStreamException();
            read += n;
        }
        return values;
    }

    static void V(BinaryWriter w, Vector3 v)
    {
        w.Write(v.x);
        w.Write(v.y);
        w.Write(v.z);
    }

    static Vector3 V(BinaryReader r) => new(r.ReadSingle(), r.ReadSingle(), r.ReadSingle());

    static void Maybe(BinaryWriter w, Vector3? v)
    {
        w.Write(v.HasValue);
        if (v is { } there) V(w, there);
    }

    static Vector3? Maybe(BinaryReader r) => r.ReadBoolean() ? V(r) : null;

    static void Ground(BinaryWriter w, CapTownGround g)
    {
        w.Write(g.across);
        Values(w, g.heights);
        Values(w, g.colours);
        Values(w, g.turf);
    }

    static void Light(BinaryWriter w, CapTownLight l)
    {
        Values(w, l.canopies);
        w.Write(l.lamps.Count);
        foreach (var lamp in l.lamps)
        {
            V(w, lamp.at);
            w.Write(lamp.reach);
            V(w, lamp.colour);
            w.Write(lamp.room);
            w.Write((int)lamp.kind);
        }
        w.Write(l.rooms.Count);
        foreach (var room in l.rooms)
        {
            V(w, room.middle);
            V(w, room.half);
            w.Write(room.turn);
            w.Write(room.number);
            Maybe(w, room.fire);
            Maybe(w, room.lamp);
            Values(w, room.doors);
        }
        w.Write(l.grid.corner.x);
        w.Write(l.grid.corner.y);
        w.Write(l.grid.across);
        w.Write(l.grid.along);
        Values(w, l.grid.cells);
    }

    static void Cell(BinaryWriter w, CapTownMade.CapTownCell c)
    {
        w.Write(c.at.x);
        w.Write(c.at.y);
        V(w, c.foot);
        Skins(w, c.glows);
        Skins(w, c.farGlows);
        Lots(w, c.near, _ => "");
        Lots(w, c.rooms, _ => "");
        Lots(w, new[] { c.plain, c.skyline }.Where(l => l != null).ToList(), l => l == c.plain ? Plain : "");
    }

    const string Plain = "plain";

    static void Lots(BinaryWriter w, List<CapTownLot> lots, Func<CapTownLot, string> level)
    {
        w.Write(lots.Count);
        foreach (var l in lots)
        {
            w.Write(level(l));
            Skin(w, l.shape);
            Values(w, l.colours);
        }
    }

    static void Lots(BinaryReader r, Vector2Int at, List<CapTownLot> into)
    {
        for (int n = r.ReadInt32(); n > 0; n--)
        {
            var lot = new CapTownLot(Skin(r, at, r.ReadString()));
            lot.colours.AddRange(Values<byte>(r));
            into.Add(lot);
        }
    }

    static void Skins(BinaryWriter w, List<KitMesh.Skin> skins)
    {
        w.Write(skins.Count);
        foreach (var s in skins) Skin(w, s);
    }

    static void Skin(BinaryWriter w, KitMesh.Skin s)
    {
        w.Write(s.look);
        w.Write(s.soft.Count > 0 ? s.soft[0].from : -1);
        Shape(w, s.vertices, s.normals, s.triangles);
    }

    static KitMesh.Skin Skin(BinaryReader r, Vector2Int at, string part = null)
    {
        var s = new KitMesh.Skin(r.ReadString(), part, at);
        int soft = r.ReadInt32();
        Shape(r, s.vertices, s.normals, s.triangles);
        if (soft >= 0) s.soft.Add((soft, s.triangles.Count));
        return s;
    }

    static void Skins(BinaryReader r, Vector2Int at, List<KitMesh.Skin> into)
    {
        for (int n = r.ReadInt32(); n > 0; n--) into.Add(Skin(r, at));
    }

    static void Folk(BinaryWriter w, CapFolkMade folk)
    {
        Laid(w, folk.still);
        w.Write(folk.standing.Count);
        foreach (var f in folk.standing) One(w, f);
        w.Write(folk.walkers.Count);
        foreach (var walker in folk.walkers)
        {
            One(w, walker.stroll.folk);
            foreach (var step in walker.steps) Laid(w, step);
        }
    }

    static void One(BinaryWriter w, CapFolk f)
    {
        V(w, f.at);
        w.Write(f.turn);
        w.Write((int)f.pose);
        w.Write(f.child);
        w.Write(f.number);
    }

    static CapFolk One(BinaryReader r) => new(V(r), r.ReadSingle(), (CapPose)r.ReadInt32(), r.ReadBoolean(), r.ReadInt32());

    static void Laid(BinaryWriter w, CapFolkLaid laid)
    {
        Shape(w, laid.vertices, laid.normals, laid.triangles);
        Values(w, laid.uvs.Select(u => (byte)Mathf.FloorToInt(u.x * CapFolkLaid.Looks.Length)).ToArray());
    }

    static CapFolkLaid Laid(BinaryReader r)
    {
        var laid = new CapFolkLaid();
        Shape(r, laid.vertices, laid.normals, laid.triangles);
        foreach (byte look in Values<byte>(r)) laid.uvs.Add(new Vector2((look + 0.5f) / CapFolkLaid.Looks.Length, 0.5f));
        return laid;
    }

    static void Shape(BinaryWriter w, List<Vector3> corners, List<Vector3> normals, List<int> triangles)
    {
        Vector3 lo = corners.Count > 0 ? corners[0] : Vector3.zero, hi = lo;
        foreach (var p in corners) (lo, hi) = (Vector3.Min(lo, p), Vector3.Max(hi, p));
        var span = hi - lo;
        float apart = Fine, widest = Mathf.Max(span.x, Mathf.Max(span.y, span.z));
        while (widest >= apart * Across) apart *= 2f;
        int Lattice(float v) => Mathf.RoundToInt(v / apart);
        var (x0, y0, z0) = (Lattice(lo.x), Lattice(lo.y), Lattice(lo.z));
        w.Write(apart);
        w.Write(x0);
        w.Write(y0);
        w.Write(z0);
        var placed = new ushort[corners.Count * 3];
        var turned = new sbyte[corners.Count * 3];
        static sbyte Eighth(float v) => (sbyte)Mathf.RoundToInt(Mathf.Clamp(v, -1f, 1f) * 127f);
        for (int i = 0; i < corners.Count; i++)
        {
            Vector3 p = corners[i], n = normals[i];
            (placed[i * 3], placed[i * 3 + 1], placed[i * 3 + 2]) = ((ushort)(Lattice(p.x) - x0), (ushort)(Lattice(p.y) - y0), (ushort)(Lattice(p.z) - z0));
            (turned[i * 3], turned[i * 3 + 1], turned[i * 3 + 2]) = (Eighth(n.x), Eighth(n.y), Eighth(n.z));
        }
        Values(w, placed);
        Values(w, turned);
        if (corners.Count <= 65536) Values(w, triangles.Select(t => (ushort)t).ToArray());
        else Values(w, triangles);
    }

    static void Shape(BinaryReader r, List<Vector3> corners, List<Vector3> normals, List<int> triangles)
    {
        float apart = r.ReadSingle();
        int x0 = r.ReadInt32(), y0 = r.ReadInt32(), z0 = r.ReadInt32();
        var placed = Values<ushort>(r);
        var turned = Values<sbyte>(r);
        int n = placed.Length / 3;
        corners.Capacity = normals.Capacity = n;
        for (int i = 0, k = 0; i < n; i++, k += 3)
        {
            corners.Add(new Vector3((x0 + placed[k]) * apart, (y0 + placed[k + 1]) * apart, (z0 + placed[k + 2]) * apart));
            normals.Add(new Vector3(turned[k], turned[k + 1], turned[k + 2]).normalized);
        }
        if (n > 65536)
        {
            triangles.AddRange(Values<int>(r));
            return;
        }
        var small = Values<ushort>(r);
        triangles.Capacity = small.Length;
        foreach (ushort t in small) triangles.Add(t);
    }
}
