using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The city in the hollow kept whole in a file for play (-hollow), so the game works nothing of it out: its rock and its town as they are drawn and stood on, the light laid on every corner of both, the box of light for what moves, from where its lake is seen, its ladders, its people and their clothes; written as parts read apart on the workers, by the same writers as any kept town (TownPacked, TownCellKept, TownFile). The core's `hollow-keep <file>` writes it.
public sealed class HollowCell
{
    public TownCell town;
    public LaidCorner[][] near = Array.Empty<LaidCorner[]>(), rooms = Array.Empty<LaidCorner[]>();
    public LaidCorner[] plain = Array.Empty<LaidCorner>();

    public IEnumerable<(TownLot lot, LaidCorner[] light)> Near => town.near.Select((l, i) => (l, i < near.Length ? near[i] : null));
    public IEnumerable<(TownLot lot, LaidCorner[] light)> Rooms => town.rooms.Select((l, i) => (l, i < rooms.Length ? rooms[i] : null));

    public void Share(LaidCorner[] all)
    {
        if (all.Length == 0) return;
        int at = 0;
        LaidCorner[] Next(TownLot l)
        {
            var own = new LaidCorner[l.shape.vertices.Count];
            Array.Copy(all, at, own, 0, own.Length);
            at += own.Length;
            return own;
        }
        near = town.near.Select(Next).ToArray();
        rooms = town.rooms.Select(Next).ToArray();
        plain = town.plain != null ? Next(town.plain) : Array.Empty<LaidCorner>();
        if (at != all.Length) throw new InvalidOperationException($"the light is of {all.Length} corners and the cell has {at}");
    }
}

public sealed class HollowKept
{
    public const int Format = 4, Hours = TownKept.Hours;
    const string Says = "boat hollow";
    const int Head = 0, Folk = 1, Box = 2, First = 3, PerRock = 5, PerCell = TownCellKept.Splits + 1;

    public List<HollowRockPiece> rock;
    public List<HollowCell> cells;
    public List<string> looks = new();
    public List<ClimbLine> ladders = new();
    public IReadOnlyList<TownPerson>[] folk;
    public HollowWardrobe wardrobe;
    public DarkBox box;
    public LakeSeen lake;
    public string took;

    public void Write(string file)
    {
        var looks = cells.SelectMany(c => c.town.parts).SelectMany(p => p).Select(s => s.look).Distinct().OrderBy(l => l, StringComparer.Ordinal).ToList();
        var number = Enumerable.Range(0, looks.Count).ToDictionary(i => looks[i]);
        var parts = new byte[First + rock.Count * PerRock + cells.Count * PerCell + (wardrobe != null ? 1 : 0)][];
        LowWork.For(0, parts.Length, i =>
        {
            int r = i - First, c = r - rock.Count * PerRock;
            if (c == cells.Count * PerCell) parts[i] = wardrobe.Kept;
            else if (c >= 0 && c % PerCell == PerCell - 1) parts[i] = LaidKept.Packed(Lights(cells[c / PerCell]).ToArray());
            else if (c < 0 && r >= 0 && r % PerRock >= 3) parts[i] = LaidKept.Packed((r % PerRock == 3 ? rock[r / PerRock].near : rock[r / PerRock].far).light);
            else
            {
                var w = new TownPacked();
                if (c >= 0) TownCellKept.Write(w, cells[c / PerCell].town, c % PerCell, number);
                else if (r >= 0) Rock(w, rock[r / PerRock], r % PerRock);
                else Whole(w, i, looks);
                parts[i] = w.Packed();
            }
        });
        TownFile.Write(file, Says, Format, parts);
    }

    static IEnumerable<LaidCorner> Lights(HollowCell c) => c.near.Concat(c.rooms).Append(c.plain).SelectMany(l => l);

    static void Rock(TownPacked w, HollowRockPiece p, int part)
    {
        if (part == 0) TownWords.V(w, p.foot);
        var s = part == 0 ? p.near : part == 1 ? p.far : p.bed;
        w.Shape(s.at, s.way, s.made, s.tris);
        w.Say(s.edge.Length);
        foreach (float e in s.edge) w.Say(Mathf.RoundToInt(e * 1000f));
    }

    static void Rock(TownPacked.Read r, HollowRockPiece p, int part)
    {
        if (part == 0) p.foot = r.V();
        var s = part == 0 ? p.near : part == 1 ? p.far : p.bed;
        r.Shape(out s.at, out var way, out var made, out s.tris);
        s.way = way ?? Array.Empty<Vector3>();
        s.made = made ?? Array.Empty<Vector2>();
        s.edge = new float[r.Int()];
        for (int i = 0; i < s.edge.Length; i++) s.edge[i] = r.Int() / 1000f;
    }

    void Whole(TownPacked w, int part, List<string> looks)
    {
        if (part == Folk) TownFolkKept.Write(w, folk);
        if (part == Box) Boxed(w);
        if (part != Head) return;
        w.Say(rock.Count);
        w.Say(cells.Count);
        w.Say(looks.Count);
        foreach (string l in looks) TownWords.Word(w, l);
        w.Say(ladders.Count);
        foreach (var l in ladders)
        {
            foreach (var v in new[] { l.foot, l.head, l.faces, l.before, l.past }) TownWords.V(w, v);
            w.Say(l.wide);
        }
    }

    void Boxed(TownPacked w)
    {
        w.Say(box != null ? 1 : 0);
        if (box == null) return;
        TownWords.V(w, box.low);
        TownWords.V(w, box.size);
        foreach (int v in new[] { box.across, box.up, box.deep }) w.Say(v);
        foreach (var c in box.Cells())
            foreach (var k in new[] { c.first, c.second, c.way, c.thrown }) w.Say(k.r | k.g << 8 | k.b << 16 | k.a << 24);
        w.Say(lake.bits.Length);
        foreach (int b in lake.bits) w.Say(b);
    }

    void Boxed(TownPacked.Read r)
    {
        if (r.Int() == 0) return;
        Vector3 low = r.V(), size = r.V();
        int across = r.Int(), up = r.Int(), deep = r.Int();
        var cells = new LaidCorner[across * up * deep];
        static Color32 C(int v) => new((byte)v, (byte)(v >> 8), (byte)(v >> 16), (byte)(v >> 24));
        for (int i = 0; i < cells.Length; i++) cells[i] = new LaidCorner { first = C(r.Int()), second = C(r.Int()), way = C(r.Int()), thrown = C(r.Int()) };
        box = new DarkBox(low, size, across, up, deep, cells);
        var bits = new int[r.Int()];
        for (int i = 0; i < bits.Length; i++) bits[i] = r.Int();
        lake = new LakeSeen(box, bits);
    }

    static ClimbLine Ladder(TownPacked.Read r)
    {
        Vector3 foot = r.V(), head = r.V(), faces = r.V(), before = r.V(), past = r.V();
        return new ClimbLine(foot, head, faces, r.Float(), before, past);
    }

    public static HollowKept Read(string file, Func<double> clock)
    {
        double began = clock();
        var (all, from, long_) = TownFile.Parts(file, Says, Format);
        TownPacked.Read Open(int part) => new(all, from[part], long_[part]);
        double opened = clock();
        var kept = new HollowKept();
        var h = Open(Head);
        kept.rock = Enumerable.Range(0, h.Int()).Select(_ => new HollowRockPiece()).ToList();
        kept.cells = Enumerable.Range(0, h.Int()).Select(_ => new HollowCell { town = new TownCell() }).ToList();
        var looks = Enumerable.Range(0, h.Int()).Select(_ => TownWords.Word(h)).ToArray();
        for (int n = h.Int(); n > 0; n--) kept.ladders.Add(Ladder(h));
        kept.looks = looks.ToList();
        int cellsFrom = First + kept.rock.Count * PerRock;
        var lights = new LaidCorner[kept.cells.Count][];
        var order = Enumerable.Range(1, long_.Length - 1).OrderByDescending(i => long_[i]).ToArray();
        LowWork.For(0, order.Length, k =>
        {
            int i = order[k], r = i - First, c = i - cellsFrom;
            if (c == kept.cells.Count * PerCell) kept.wardrobe = new HollowWardrobe(all.AsSpan(from[i], long_[i]).ToArray());
            else if (i == Folk) kept.folk = TownFolkKept.Read(Open(i));
            else if (i == Box) kept.Boxed(Open(i));
            else if (c >= 0 && c % PerCell == PerCell - 1) lights[c / PerCell] = LaidKept.Read(all, from[i], long_[i]);
            else if (c >= 0) TownCellKept.Read(Open(i), kept.cells[c / PerCell].town, c % PerCell, looks);
            else if (r % PerRock < 3) Rock(Open(i), kept.rock[r / PerRock], r % PerRock);
            else (r % PerRock == 3 ? kept.rock[r / PerRock].near : kept.rock[r / PerRock].far).light = LaidKept.Read(all, from[i], long_[i]);
        });
        double read = clock();
        LowWork.For(0, kept.cells.Count, i => kept.cells[i].town.Lot(looks.ToList()));
        for (int i = 0; i < kept.cells.Count; i++) kept.cells[i].Share(lights[i]);
        kept.took = FormattableString.Invariant($"file {opened - began:0.00} s, shapes and light {read - opened:0.00}, laid together {clock() - read:0.00}");
        return kept;
    }
}
