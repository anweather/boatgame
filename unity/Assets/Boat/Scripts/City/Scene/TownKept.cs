using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

// Any place of the list kept whole in a file for play (-town), so the game works nothing of it out again: its ground and isle (TownLand), its light (TownLamps), its cells of shapes and what a body meets (TownCell), its people by the hour (TownPerson), what hands can do in it (TownHands, TownHandsKept), where a player begins and the raft lies (TownStart); written as parts that are read apart on the workers, each packed small (TownPacked), every look once by name and then by number. The core's `town-keep <place> <file>` writes it.
public sealed class TownKept
{
    public const int Format = 2, Hours = 3;
    const string Says = "boat town";
    const int Head = 0, Heights = 1, Colours = 2, Turf = 3, Far = 4, FarColours = 5, Stones = 6, Grows = 7, Lamps = 8, Folk = 9, Hands = 10, Cells = 11, PerCell = TownCellKept.Splits;

    public string key;
    public TownLand land;
    public TownLamps lamps;
    public List<TownCell> cells;
    public TownStart start;
    public IReadOnlyList<TownPerson>[] folk;
    public List<TownLand.Piece> ground;
    public List<string> looks;
    public string took;
    public TownHands hands = new();
    public TownLeaves leaves;

    public void Write(string file)
    {
        var looks = cells.SelectMany(c => c.parts).SelectMany(p => p).Select(s => s.look).Distinct().OrderBy(l => l, StringComparer.Ordinal).ToList();
        var number = Enumerable.Range(0, looks.Count).ToDictionary(i => looks[i]);
        var parts = new byte[Cells + cells.Count * PerCell][];
        LowWork.For(0, parts.Length, i =>
        {
            var w = new TownPacked();
            if (i >= Cells) TownCellKept.Write(w, cells[(i - Cells) / PerCell], (i - Cells) % PerCell, number);
            else Part(w, i, looks);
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

    const float High = 0.002f, Low = 0.01f;

    static int[] Said(float[] v, float apart) => v.Select(h => (int)Math.Round(h / (double)apart)).ToArray();

    static int[] Channel(Color32[] c, int k) => c.Select(p => (int)(k == 0 ? p.r : k == 1 ? p.g : k == 2 ? p.b : p.a)).ToArray();

    void Part(TownPacked w, int part, List<string> looks)
    {
        switch (part)
        {
            case Head:
                TownWords.Word(w, key);
                foreach (float v in new[] { land.size, land.sea, land.from.x, land.from.y, land.farFrom, land.farStep }) w.Say(v);
                foreach (int v in new[] { land.across, land.along, land.farAcross, land.granite ? 1 : 0, land.littered ? 1 : 0 }) w.Say(v);
                var p = land.palette;
                foreach (var c in new[] { p.lush, p.dry, p.seeding, p.earth, p.wet, p.shingle, p.bed, p.rock, p.snow, p.sand }) TownWords.C(w, c);
                foreach (var v in new[] { start.stand, start.berth, start.post }) TownWords.V(w, v);
                w.Say(start.yaw);
                w.Say(start.berthYaw);
                w.Say(start.eyes.Length);
                foreach (var e in start.eyes) TownWords.V(w, e);
                w.Say(looks.Count);
                foreach (string l in looks) TownWords.Word(w, l);
                break;
            case Heights:
                w.Grid(Said(land.heights, High), land.across);
                break;
            case Colours:
                for (int k = 0; k < 4; k++) w.Grid(Channel(land.colours, k), land.across);
                break;
            case Turf:
                foreach (int k in new[] { 0, 1, 3 }) w.Grid(Channel(land.turf, k), land.across);
                break;
            case Far:
                w.Grid(Said(land.farHeights, Low), land.farAcross);
                break;
            case FarColours:
                for (int k = 0; k < 3; k++) w.Grid(Channel(land.farColours, k), land.farAcross);
                break;
            case Stones:
                TownScatterKept.WriteStones(w, land.scatter);
                break;
            case Grows:
                TownScatterKept.WriteGrows(w, land.scatter);
                break;
            case Lamps:
                TownLampsKept.Write(w, lamps);
                break;
            case Folk:
                TownFolkKept.Write(w, folk);
                break;
            case Hands:
                TownHandsKept.Write(w, hands);
                break;
        }
    }

    static (byte[] all, int[] from, int[] length) Parts(string file)
    {
        var all = File.ReadAllBytes(file);
        int[] from, length;
        using (var r = new BinaryReader(new MemoryStream(all)))
        {
            if (r.ReadString() != Says || r.ReadInt32() != Format) throw new InvalidDataException($"{file} is not a town of format {Format}");
            length = new int[r.ReadInt32()];
            from = new int[length.Length];
            for (int i = 0; i < length.Length; i++) length[i] = r.ReadInt32();
            int at = (int)r.BaseStream.Position;
            for (int i = 0; i < length.Length; at += length[i++]) from[i] = at;
        }
        return (all, from, length);
    }

    static float[] Lifted(int[] v, float apart)
    {
        var up = new float[v.Length];
        for (int i = 0; i < v.Length; i++) up[i] = v[i] * apart;
        return up;
    }

    static Color32[] Coloured(TownPacked.Read r, int wide, int deep, params int[] channels)
    {
        var into = new Color32[wide * deep];
        if (Array.IndexOf(channels, 3) < 0) for (int i = 0; i < into.Length; i++) into[i].a = 255;
        foreach (int k in channels)
        {
            var v = r.Grid(wide, deep);
            for (int i = 0; i < v.Length; i++)
                if (k == 0) into[i].r = (byte)v[i];
                else if (k == 1) into[i].g = (byte)v[i];
                else if (k == 2) into[i].b = (byte)v[i];
                else into[i].a = (byte)v[i];
        }
        return into;
    }

    public static TownKept Read(string file, Func<double> clock, bool handed = false)
    {
        double began = clock();
        var said = new List<string>();
        void Took(string what) { lock (said) said.Add(FormattableString.Invariant($"{what} {clock() - began:0.00}")); }
        var (all, from, long_) = Parts(file);
        TownPacked.Read Open(int part) => new(all, from[part], long_[part]);
        Took("file");
        var h = Open(Head);
        var kept = new TownKept { key = TownWords.Word(h) };
        float size = h.Float(), sea = h.Float();
        var window = new Vector2(h.Float(), h.Float());
        float farFrom = h.Float(), farStep = h.Float();
        int across = h.Int(), along = h.Int(), farAcross = h.Int();
        bool granite = h.Int() == 1, littered = h.Int() == 1;
        var c = new Color[10];
        for (int i = 0; i < c.Length; i++) c[i] = TownWords.C(h);
        kept.start = new TownStart { stand = h.V(), berth = h.V(), post = h.V(), yaw = h.Float(), berthYaw = h.Float() };
        kept.start.eyes = new Vector3[h.Int()];
        for (int i = 0; i < kept.start.eyes.Length; i++) kept.start.eyes[i] = h.V();
        var looks = new string[h.Int()];
        for (int i = 0; i < looks.Length; i++) looks[i] = TownWords.Word(h);
        float[] heights = null, farHeights = null;
        Color32[] colours = null, turf = null, farColours = null;
        var scatter = new TestGroundScatter();
        var cells = Enumerable.Range(0, (long_.Length - Cells) / PerCell).Select(_ => new TownCell()).ToList();
        var order = Enumerable.Range(1, long_.Length - 1).OrderByDescending(i => long_[i]).ToArray();
        LowWork.For(0, order.Length, k =>
        {
            int part = order[k];
            switch (part)
            {
                case Heights:
                    heights = Lifted(Open(part).Grid(across, along), High);
                    break;
                case Colours:
                    colours = Coloured(Open(part), across, along, 0, 1, 2, 3);
                    break;
                case Turf:
                    turf = Coloured(Open(part), across, along, 0, 1, 3);
                    break;
                case Far:
                    farHeights = Lifted(Open(part).Grid(farAcross, farAcross), Low);
                    break;
                case FarColours:
                    farColours = Coloured(Open(part), farAcross, farAcross, 0, 1, 2);
                    break;
                case Stones:
                    TownScatterKept.ReadStones(Open(part), scatter);
                    break;
                case Grows:
                    TownScatterKept.ReadGrows(Open(part), scatter);
                    break;
                case Lamps:
                    kept.lamps = TownLampsKept.Read(Open(part));
                    Took("light");
                    break;
                case Folk:
                    kept.folk = TownFolkKept.Read(Open(part));
                    break;
                case Hands:
                    kept.hands = TownHandsKept.Read(Open(part));
                    break;
                default:
                    TownCellKept.Read(Open(part), cells[(part - Cells) / PerCell], (part - Cells) % PerCell, looks);
                    break;
            }
        });
        Took("cells");
        kept.cells = cells;
        kept.looks = TownCell.Looks(looks);
        if (handed) kept.leaves = new TownLeaves(kept.hands, cells);
        LowWork.For(0, cells.Count, i => cells[i].Lot(kept.looks));
        Took("lots");
        kept.land = new TownLand(kept.key, size, sea, new TestPalette(c[0], c[1], c[2], c[3], c[4], c[5], c[6], c[7], c[8], c[9]), granite, littered, window, across, along, heights, colours, turf, farFrom, farStep, farAcross, farHeights, farColours, scatter);
        kept.ground = kept.land.Pieces();
        Took("ground");
        kept.took = string.Join(", ", said);
        return kept;
    }
}
