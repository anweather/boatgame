using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The two ways to the city in the cave kept whole in a file for play (-hollow-ways, Towns/hollow-ways.town), as the city is (HollowKept), so that the game works nothing of them out: their rock near and far with the light laid on it, what is stood on, what can be seen from where, their water, what people left in them, and the box of light for what moves; written as parts read apart on the workers. The core's `hollow-ways-keep <file>` writes it.
public sealed class WaysKept
{
    public const int Format = 1;
    const string Says = "boat hollow ways";
    const int Head = 0, Box = 1, Seen = 2, First = 3, PerPiece = 5, PerCell = TownCellKept.Splits + 1;

    public List<WaysPiece> rock = new();
    public List<WaysWater> water = new();
    public List<HollowCell> cells = new();
    public List<string> looks = new();
    public DarkBox box;
    public WaysSeen seen;
    public string took;

    public void Handed()
    {
        foreach (var p in rock) p.Handed();
        cells.Clear();
        water.Clear();
    }

    public void Write(string file)
    {
        looks = cells.SelectMany(c => c.town.parts).SelectMany(p => p).Select(s => s.look).Distinct().OrderBy(l => l, StringComparer.Ordinal).ToList();
        var number = Enumerable.Range(0, looks.Count).ToDictionary(i => looks[i]);
        int waterFrom = First + rock.Count * PerPiece, cellsFrom = waterFrom + water.Count;
        var parts = new byte[cellsFrom + cells.Count * PerCell][];
        LowWork.For(0, parts.Length, i =>
        {
            int r = i - First, c = i - cellsFrom;
            var w = new TownPacked();
            if (i == Head)
            {
                foreach (int n in new[] { rock.Count, water.Count, cells.Count, looks.Count }) w.Say(n);
                foreach (string l in looks) TownWords.Word(w, l);
            }
            else if (i == Box) Boxed(w);
            else if (i == Seen) Sees(w);
            else if (c >= 0 && c % PerCell == PerCell - 1)
            {
                var own = cells[c / PerCell];
                parts[i] = LaidKept.Packed(own.near.Concat(own.rooms).Append(own.plain).SelectMany(l => l).ToArray());
                return;
            }
            else if (c >= 0) TownCellKept.Write(w, cells[c / PerCell].town, c % PerCell, number);
            else if (i >= waterFrom) Runs(w, water[i - waterFrom]);
            else if (r % PerPiece >= 3)
            {
                parts[i] = LaidKept.Packed((r % PerPiece == 3 ? rock[r / PerPiece].near : rock[r / PerPiece].far).light);
                return;
            }
            else Rock(w, rock[r / PerPiece], r % PerPiece);
            parts[i] = w.Packed();
        });
        TownFile.Write(file, Says, Format, parts);
    }

    public PassageShape Shape(HollowWays ways, IEnumerable<HollowRockPiece> city = null)
    {
        var at = new List<Vector3>();
        var tris = new List<int>();
        void Add(Vector3 foot, (Vector3[] corners, int[] own) stood)
        {
            int first = at.Count;
            foreach (var c in stood.corners) at.Add(HollowWays.ToWays(c + foot));
            foreach (int t in stood.own) tris.Add(first + t);
        }
        foreach (var p in rock) Add(p.foot, p.Stood());
        foreach (var p in city ?? Enumerable.Empty<HollowRockPiece>())
            if (HollowWays.Mouths.Any(m => (HollowWays.ToHall(m.at) - p.foot).magnitude < CityOpened.Near)) Add(p.foot, p.Stood());
        return new PassageShape(ways.rock, at.ToArray(), tris.ToArray());
    }

    static WaysPart Of(WaysPiece p, int part) => part == 0 ? p.near : part == 1 ? p.far : p.bed;

    static void Rock(TownPacked w, WaysPiece p, int part)
    {
        if (part == 0)
        {
            TownWords.V(w, p.foot);
            w.Say(p.size);
        }
        var s = Of(p, part);
        w.Shape(s.at, s.way.Length > 0 ? s.way : null, null, s.tris);
        for (int c = 0; c < 8; c++)
        {
            int was = 0;
            for (int i = 0; i < s.look.Length; i++)
            {
                int now = Channel(c < 4 ? s.look[i] : s.work[i], c & 3) >> 2;
                w.Say(now - was);
                was = now;
            }
        }
    }

    static byte Channel(Color32 c, int k) => k == 0 ? c.r : k == 1 ? c.g : k == 2 ? c.b : c.a;

    static void Rock(TownPacked.Read r, WaysPiece p, int part)
    {
        if (part == 0)
        {
            p.foot = r.V();
            p.size = r.Float();
        }
        var s = Of(p, part);
        r.Shape(out s.at, out var way, out _, out s.tris);
        if (way == null) return;
        s.way = way;
        var bytes = new byte[8][];
        for (int c = 0; c < 8; c++)
        {
            bytes[c] = new byte[s.at.Length];
            int was = 0;
            for (int i = 0; i < bytes[c].Length; i++)
            {
                was += r.Int();
                bytes[c][i] = (byte)(was << 2 | was >> 4);
            }
        }
        (s.look, s.work) = (new Color32[s.at.Length], new Color32[s.at.Length]);
        for (int i = 0; i < s.at.Length; i++) (s.look[i], s.work[i]) = (new Color32(bytes[0][i], bytes[1][i], bytes[2][i], bytes[3][i]), new Color32(bytes[4][i], bytes[5][i], bytes[6][i], bytes[7][i]));
    }

    static readonly float[] Fine = { 100f, 1000f, 100f, 20f, 10f, 50f, 50f, 100f, 100f, 100f, 100f };

    static float Of(in WaterCorner c, int k) => k switch { 0 => c.at.x, 1 => c.at.y, 2 => c.at.z, 3 => c.uv.x, 4 => c.uv.y, 5 => c.uv.z, 6 => c.uv.w, 7 => c.more.x, 8 => c.more.y, 9 => c.more.z, _ => c.more.w };

    static void Runs(TownPacked w, WaysWater s)
    {
        TownWords.V(w, s.foot);
        w.Say(s.corners.Length);
        w.Say(s.tris.Length);
        for (int k = 0; k < Fine.Length; k++)
        {
            int was = 0;
            foreach (var c in s.corners)
            {
                int now = Mathf.RoundToInt(Of(c, k) * Fine[k]);
                w.Say(now - was);
                was = now;
            }
        }
        int before = 0;
        foreach (int t in s.tris)
        {
            w.Say(t - before);
            before = t;
        }
    }

    static void Runs(TownPacked.Read r, WaysWater s)
    {
        s.foot = r.V();
        (s.corners, s.tris) = (new WaterCorner[r.Int()], new int[r.Int()]);
        var rows = new float[Fine.Length][];
        for (int k = 0; k < rows.Length; k++)
        {
            rows[k] = new float[s.corners.Length];
            for (int i = 0, was = 0; i < rows[k].Length; i++) rows[k][i] = (was += r.Int()) / Fine[k];
        }
        for (int i = 0; i < s.corners.Length; i++) s.corners[i] = new WaterCorner { at = new Vector3(rows[0][i], rows[1][i], rows[2][i]), uv = new Vector4(rows[3][i], rows[4][i], rows[5][i], rows[6][i]), more = new Vector4(rows[7][i], rows[8][i], rows[9][i], rows[10][i]) };
        for (int t = 0, was = 0; t < s.tris.Length; t++) s.tris[t] = was += r.Int();
    }

    void Boxed(TownPacked w)
    {
        TownWords.V(w, box.low);
        TownWords.V(w, box.size);
        foreach (int v in new[] { box.across, box.up, box.deep }) w.Say(v);
        foreach (var c in box.Cells())
            foreach (var k in new[] { c.first, c.second, c.way, c.thrown }) w.Say(k.r | k.g << 8 | k.b << 16 | k.a << 24);
    }

    void Boxed(TownPacked.Read r)
    {
        Vector3 low = r.V(), size = r.V();
        int across = r.Int(), up = r.Int(), deep = r.Int();
        var kept = new LaidCorner[across * up * deep];
        static Color32 C(int v) => new((byte)v, (byte)(v >> 8), (byte)(v >> 16), (byte)(v >> 24));
        for (int i = 0; i < kept.Length; i++) kept[i] = new LaidCorner { first = C(r.Int()), second = C(r.Int()), way = C(r.Int()), thrown = C(r.Int()) };
        box = new DarkBox(low, size, across, up, deep, kept);
    }

    void Sees(TownPacked w)
    {
        w.Say(seen.at.Length);
        for (int i = 0; i < seen.at.Length; i++)
        {
            TownWords.V(w, seen.at[i]);
            w.Say(seen.city[i] ? 1 : 0);
            w.Say(seen.pieces[i].Length);
            int was = 0;
            foreach (int p in seen.pieces[i])
            {
                w.Say(p - was);
                was = p;
            }
        }
    }

    void Sees(TownPacked.Read r)
    {
        int n = r.Int();
        var (at, pieces, city) = (new Vector3[n], new int[n][], new bool[n]);
        for (int i = 0; i < n; i++)
        {
            at[i] = r.V();
            city[i] = r.Int() == 1;
            pieces[i] = new int[r.Int()];
            for (int k = 0, was = 0; k < pieces[i].Length; k++) pieces[i][k] = was += r.Int();
        }
        seen = new WaysSeen(at, pieces, city);
    }

    public static WaysKept Read(string file, Func<double> clock)
    {
        double began = clock();
        var (all, from, long_) = TownFile.Parts(file, Says, Format);
        TownPacked.Read Open(int part) => new(all, from[part], long_[part]);
        var kept = new WaysKept();
        var h = Open(Head);
        kept.rock = Enumerable.Range(0, h.Int()).Select(_ => new WaysPiece()).ToList();
        kept.water = Enumerable.Range(0, h.Int()).Select(_ => new WaysWater()).ToList();
        kept.cells = Enumerable.Range(0, h.Int()).Select(_ => new HollowCell { town = new TownCell() }).ToList();
        var looks = Enumerable.Range(0, h.Int()).Select(_ => TownWords.Word(h)).ToArray();
        kept.looks = looks.ToList();
        int waterFrom = First + kept.rock.Count * PerPiece, cellsFrom = waterFrom + kept.water.Count;
        var lights = new LaidCorner[kept.cells.Count][];
        var order = Enumerable.Range(1, long_.Length - 1).OrderByDescending(i => long_[i]).ToArray();
        LowWork.For(0, order.Length, k =>
        {
            int i = order[k], r = i - First, c = i - cellsFrom;
            if (i == Box) kept.Boxed(Open(i));
            else if (i == Seen) kept.Sees(Open(i));
            else if (c >= 0 && c % PerCell == PerCell - 1) lights[c / PerCell] = LaidKept.Read(all, from[i], long_[i]);
            else if (c >= 0) TownCellKept.Read(Open(i), kept.cells[c / PerCell].town, c % PerCell, looks);
            else if (i >= waterFrom) Runs(Open(i), kept.water[i - waterFrom]);
            else if (r % PerPiece < 3) Rock(Open(i), kept.rock[r / PerPiece], r % PerPiece);
            else Of(kept.rock[r / PerPiece], r % PerPiece - 3).light = LaidKept.Read(all, from[i], long_[i]);
        });
        for (int i = 0; i < kept.cells.Count; i++)
        {
            kept.cells[i].town.Lot(looks.ToList());
            kept.cells[i].Share(lights[i]);
        }
        kept.took = FormattableString.Invariant($"{clock() - began:0.00} s");
        return kept;
    }
}
