using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

// The city under the sea kept whole in one file for play (-the-deep, brief 361), as any town of the list is (TownKept, TownPacked): its pieces lit once, what grows and lies there, the table of sight, the water's own light and the solid a body swims against, so that the game works none of it out again. Written by the core's deep-keep, read on the workers.
public sealed class DeepKept
{
    public const int Format = 1, Solids = 8;
    const string Says = "boat deep";
    const int Head = 0, Air = 1, ToAir = 2, Sight = 3, Homes = 4, Folk = 5, Rock = 6, Things = Rock + Solids;

    public DeepSolid solid;
    public Vector3 sightLo;
    public int sx, sy, sz;
    public byte[] sight, air;
    public int[] airs;
    public List<DeepPiece> pieces;
    public DeepThings[] things;
    public (Vector3 at, Vector3 light)[] lamps;
    public DeepSoul[] souls;
    public string took;

    public static void Write(DeepMade made, string file)
    {
        var solid = DeepSolidMade.Of(made);
        var pieces = made.meshes.Append(made.bell).Append(made.ship).ToList();
        var shapes = made.things.Keys.OrderBy(k => k, StringComparer.Ordinal).ToList();
        var parts = new byte[Things + shapes.Count + pieces.Count][];
        LowWork.For(0, parts.Length, i =>
        {
            var w = new TownPacked();
            if (i >= Things + shapes.Count) WritePiece(w, DeepPiece.Of(pieces[i - Things - shapes.Count], made.sight));
            else if (i >= Things) DeepThings.Of(shapes[i - Things], made.things[shapes[i - Things]]).Write(w);
            else if (i >= Rock) w.Grid(Slab(solid, i - Rock), solid.nx);
            else Part(w, i, made, solid, shapes.Count);
            parts[i] = w.Packed();
        });
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(file)));
        using (var to = new BinaryWriter(File.Create(file + ".part")))
        {
            to.Write(Says);
            to.Write(Format);
            to.Write(parts.Length);
            foreach (var p in parts) to.Write(p.Length);
            foreach (var p in parts) to.Write(p);
        }
        if (File.Exists(file)) File.Delete(file);
        File.Move(file + ".part", file);
    }

    static (int from, int to) SlabOf(int nz, int s) => (nz * s / Solids, nz * (s + 1) / Solids);

    static int[] Slab(DeepSolid solid, int s)
    {
        var (from, to) = SlabOf(solid.nz, s);
        int wide = solid.nx * solid.ny;
        var v = new int[(to - from) * wide];
        for (int i = 0; i < v.Length; i++) v[i] = solid.rock[from * wide + i];
        return v;
    }

    static void Part(TownPacked w, int part, DeepMade made, DeepSolid solid, int shapes)
    {
        switch (part)
        {
            case Head:
                w.Say(shapes);
                DeepSolidMade.WriteHead(w, solid);
                TownWords.V(w, DeepRock.Lo);
                foreach (int n in new[] { made.sight.nx, made.sight.ny, made.sight.nz, made.airs.x, made.airs.y, made.airs.z }) w.Say(n);
                w.Say(made.light.lamps.Count);
                foreach (var (at, light) in made.light.lamps)
                {
                    TownWords.V(w, at);
                    TownWords.V(w, light);
                }
                break;
            case Air:
                w.Grid(made.air.Select(b => (int)b).ToArray(), 4);
                break;
            case ToAir:
                w.Grid(solid.far.Select(b => (int)b).ToArray(), solid.ax);
                break;
            case Sight:
                w.Grid(made.sight.Told(out _, out _).Select(b => (int)b).ToArray(), 1);
                break;
            case Homes:
                DeepSolidMade.WriteHomes(w, solid);
                break;
            case Folk:
                w.Say(made.souls.Count);
                foreach (var s in made.souls)
                {
                    TownWords.Word(w, s.pose);
                    w.Say(s.family);
                    TownWords.V(w, s.at);
                    w.Say(s.turn);
                    w.Say(s.size);
                }
                break;
        }
    }

    static int[] Bytes(DeepPiece p, Func<DeepCorner, int> of) => p.corners.Select(of).ToArray();

    static readonly Func<DeepCorner, int>[] Said =
    {
        c => c.colour.r, c => c.colour.g, c => c.colour.b, c => c.colour.a, c => c.light.r, c => c.light.g, c => c.light.b, c => c.light.a, c => c.what.r, c => c.what.g,
    };

    static void WritePiece(TownPacked w, DeepPiece p)
    {
        foreach (int v in new[] { (int)p.part, p.home, p.alone ? 1 : 0, p.met, p.boxes.Length }) w.Say(v);
        foreach (int b in p.boxes) w.Say(b);
        var foot = new Vector3(Mathf.Floor(p.lo.x), Mathf.Floor(p.lo.y), Mathf.Floor(p.lo.z));
        TownWords.V(w, foot);
        w.Shape(p.corners.Select(c => c.at - foot).ToArray(), p.corners.Select(c => Turned(c.way)).ToArray(), null, p.faces);
        foreach (var of in Said) w.Grid(Bytes(p, of), 1);
    }

    static Vector3 Turned(uint way) => new Vector3((sbyte)way, (sbyte)(way >> 8), (sbyte)(way >> 16)) / 127f;

    static DeepPiece ReadPiece(TownPacked.Read r)
    {
        var p = new DeepPiece { part = (DeepPart)r.Int(), home = r.Int(), alone = r.Int() == 1, met = r.Int(), boxes = new int[r.Int()], lo = Vector3.one * 1e6f, hi = Vector3.one * -1e6f };
        for (int i = 0; i < p.boxes.Length; i++) p.boxes[i] = r.Int();
        var foot = r.V();
        r.Shape(out var at, out var ways, out _, out p.faces);
        int n = at.Length;
        var c = p.corners = new DeepCorner[n];
        for (int i = 0; i < n; i++)
        {
            c[i].at = at[i] + foot;
            c[i].way = DeepCorner.Way(ways[i]);
            c[i].what.a = 255;
            p.lo = Vector3.Min(p.lo, c[i].at);
            p.hi = Vector3.Max(p.hi, c[i].at);
        }
        var told = new int[Said.Length][];
        for (int k = 0; k < told.Length; k++) told[k] = r.Grid(1, n);
        for (int i = 0; i < n; i++)
        {
            c[i].colour = new Color32((byte)told[0][i], (byte)told[1][i], (byte)told[2][i], (byte)told[3][i]);
            c[i].light = new Color32((byte)told[4][i], (byte)told[5][i], (byte)told[6][i], (byte)told[7][i]);
            c[i].what = new Color32((byte)told[8][i], (byte)told[9][i], 0, 255);
        }
        return p;
    }

    void ReadHead(TownPacked.Read r, out int shapes)
    {
        shapes = r.Int();
        solid = DeepSolidMade.ReadHead(r);
        sightLo = r.V();
        (sx, sy, sz) = (r.Int(), r.Int(), r.Int());
        airs = new[] { r.Int(), r.Int(), r.Int() };
        lamps = new (Vector3, Vector3)[r.Int()];
        for (int i = 0; i < lamps.Length; i++) lamps[i] = (r.V(), r.V());
    }

    static byte[] Eights(int[] v)
    {
        var b = new byte[v.Length];
        for (int i = 0; i < b.Length; i++) b[i] = (byte)v[i];
        return b;
    }

    static DeepSoul[] ReadFolk(TownPacked.Read r)
    {
        var all = new DeepSoul[r.Int()];
        for (int i = 0; i < all.Length; i++) all[i] = new DeepSoul { pose = TownWords.Word(r), family = r.Int(), at = r.V(), turn = r.Float(), size = r.Float() };
        return all;
    }

    void ReadSlab(TownPacked.Read r, int s)
    {
        var (from, to) = SlabOf(solid.nz, s);
        int wide = solid.nx * solid.ny;
        var v = r.Grid(solid.nx, solid.ny * (to - from));
        for (int i = 0; i < v.Length; i++) solid.rock[from * wide + i] = (sbyte)v[i];
    }

    public static DeepKept Read(string file, Func<double> clock)
    {
        double began = clock();
        var all = File.ReadAllBytes(file);
        int[] from, long_;
        using (var r = new BinaryReader(new MemoryStream(all)))
        {
            if (r.ReadString() != Says || r.ReadInt32() != Format) throw new InvalidDataException($"{file} is not the deep's, format {Format}: write it again with the core's deep-keep");
            long_ = new int[r.ReadInt32()];
            from = new int[long_.Length];
            for (int i = 0; i < long_.Length; i++) long_[i] = r.ReadInt32();
            int at = (int)r.BaseStream.Position;
            for (int i = 0; i < long_.Length; at += long_[i++]) from[i] = at;
        }
        TownPacked.Read Open(int part) => new(all, from[part], long_[part]);
        var kept = new DeepKept();
        kept.ReadHead(Open(Head), out int shapes);
        double head = clock();
        kept.things = new DeepThings[shapes];
        var pieces = new DeepPiece[long_.Length - Things - shapes];
        var order = Enumerable.Range(1, long_.Length - 1).OrderByDescending(i => long_[i]).ToArray();
        LowWork.For(0, order.Length, k =>
        {
            int part = order[k];
            if (part >= Things + shapes) pieces[part - Things - shapes] = ReadPiece(Open(part));
            else if (part >= Things) kept.things[part - Things] = DeepThings.Read(Open(part));
            else if (part >= Rock) kept.ReadSlab(Open(part), part - Rock);
            else kept.ReadPart(Open(part), part);
        });
        kept.pieces = pieces.ToList();
        kept.took = FormattableString.Invariant($"file {head - began:0.00}, all {clock() - began:0.00} s, {pieces.Length} pieces, {all.Length / 1e6:0.0} MB");
        return kept;
    }

    void ReadPart(TownPacked.Read r, int part)
    {
        if (part == Air) air = Eights(r.Grid(4, airs[0] * airs[1] * airs[2]));
        else if (part == ToAir) solid.far = Eights(r.Grid(solid.ax, solid.ay * solid.az));
        else if (part == Sight) sight = Eights(r.Grid(1, sx * sy * sz * ((sx * sy * sz + 7) / 8)));
        else if (part == Homes) DeepSolidMade.ReadHomes(r, solid);
        else souls = ReadFolk(r);
    }

    public int BoxOf(Vector3 p)
    {
        int On(float v, float lo, int n) => Mathf.Clamp(Mathf.FloorToInt((v - lo) / DeepSight.Box), 0, n - 1);
        return (On(p.z, sightLo.z, sz) * sy + On(p.y, sightLo.y, sy)) * sx + On(p.x, sightLo.x, sx);
    }

    public bool Sees(int box, int other) => (sight[box * ((sx * sy * sz + 7) / 8) + other / 8] & 1 << (other & 7)) != 0;

    public bool Sees(int box, DeepPiece p)
    {
        foreach (int b in p.boxes) if (Sees(box, b)) return true;
        return p.boxes.Length == 0 || p.part >= DeepPart.Bell;
    }

    public Vector4 AirAt(Vector3 p)
    {
        int On(float v, float lo, int n) => Mathf.Clamp(Mathf.FloorToInt((v - lo) / DeepMade.Big), 0, n - 1);
        int i = ((On(p.z, sightLo.z, airs[2]) * airs[1] + On(p.y, sightLo.y, airs[1])) * airs[0] + On(p.x, sightLo.x, airs[0])) * 4;
        float Lamp(int k) => air[i + k] / 255f * (air[i + k] / 255f) * 4f;
        return new Vector4(Lamp(0), Lamp(1), Lamp(2), air[i + 3] / 255f);
    }
}
