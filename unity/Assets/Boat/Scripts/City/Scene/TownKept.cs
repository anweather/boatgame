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
    const int Head = 0, Heights = 1, Colours = 2, Turf = 3, Far = 4, FarColours = 5, Stones = 6, Grows = 7, Lamps = 8, Folk = 9, Hands = 10, Cells = 11, PerCell = 3;
    static readonly TownPart[][] Split = { new[] { TownPart.Near }, new[] { TownPart.Rooms, TownPart.Glows, TownPart.Fringe, TownPart.Bare }, new[] { TownPart.FarGlows, TownPart.Plain, TownPart.Skyline } };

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

    static void V(TownPacked w, Vector3 v)
    {
        w.Say(v.x);
        w.Say(v.y);
        w.Say(v.z);
    }

    static void Word(TownPacked w, string s)
    {
        w.Say(s.Length);
        foreach (char c in s) w.Say(c);
    }

    static string Word(TownPacked.Read r)
    {
        var s = new char[r.Int()];
        for (int i = 0; i < s.Length; i++) s[i] = (char)r.Int();
        return new string(s);
    }

    static void C(TownPacked w, Color c)
    {
        w.Say(c.r);
        w.Say(c.g);
        w.Say(c.b);
        w.Say(c.a);
    }

    static Color C(TownPacked.Read r) => new(r.Float(), r.Float(), r.Float(), r.Float());

    public void Write(string file)
    {
        var looks = cells.SelectMany(c => c.parts).SelectMany(p => p).Select(s => s.look).Distinct().OrderBy(l => l, StringComparer.Ordinal).ToList();
        var number = Enumerable.Range(0, looks.Count).ToDictionary(i => looks[i]);
        var parts = new byte[Cells + cells.Count * PerCell][];
        LowWork.For(0, parts.Length, i =>
        {
            var w = new TownPacked();
            if (i >= Cells) Cell(w, cells[(i - Cells) / PerCell], (i - Cells) % PerCell, number);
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
                Word(w, key);
                foreach (float v in new[] { land.size, land.sea, land.from.x, land.from.y, land.farFrom, land.farStep }) w.Say(v);
                foreach (int v in new[] { land.across, land.along, land.farAcross, land.granite ? 1 : 0, land.littered ? 1 : 0 }) w.Say(v);
                var p = land.palette;
                foreach (var c in new[] { p.lush, p.dry, p.seeding, p.earth, p.wet, p.shingle, p.bed, p.rock, p.snow, p.sand }) C(w, c);
                foreach (var v in new[] { start.stand, start.berth, start.post }) V(w, v);
                w.Say(start.yaw);
                w.Say(start.berthYaw);
                w.Say(start.eyes.Length);
                foreach (var e in start.eyes) V(w, e);
                w.Say(looks.Count);
                foreach (string l in looks) Word(w, l);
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
                w.Say(land.scatter.stones.Count);
                foreach (var s in land.scatter.stones)
                {
                    Centimetres(w, s.at);
                    foreach (float v in new[] { s.size, s.flat, s.tone, s.deep }) w.Say(Fine(v));
                    w.Say(Mathf.RoundToInt(s.turn * 100f));
                    w.Say(Mathf.RoundToInt(s.tilt * 100f));
                    w.Say(s.shape * 8 + (s.laid ? 1 : 0) + (s.dark ? 2 : 0) + (s.worn ? 4 : 0));
                }
                break;
            case Grows:
                w.Say(land.scatter.tufts.Count);
                foreach (var t in land.scatter.tufts)
                {
                    Centimetres(w, t.at);
                    foreach (float v in new[] { t.wide, t.high, t.tone }) w.Say(Fine(v));
                    w.Say(Mathf.RoundToInt(t.turn * 100f));
                    w.Say((int)t.kind);
                }
                w.Say(land.scatter.trees.Count);
                foreach (var t in land.scatter.trees)
                {
                    Centimetres(w, t.foot);
                    foreach (float v in new[] { t.height, t.crown, t.girth, t.tone, t.clear, t.lean }) w.Say(Fine(v));
                    w.Say(Mathf.RoundToInt(t.turn * 100f));
                    w.Say((int)t.kind);
                    w.Say((int)t.species);
                }
                break;
            case Lamps:
                w.Say(lamps.glows.Length);
                foreach (var g in lamps.glows)
                {
                    Word(w, g.look);
                    w.Say(g.share);
                    w.Say(g.lights);
                    w.Say(g.burns ? 1 : 0);
                }
                w.Say(lamps.canopies.Count);
                foreach (var c in lamps.canopies)
                {
                    V(w, new Vector3(c.x, c.y, c.z));
                    w.Say(c.w);
                }
                w.Say(lamps.lamps.Count);
                foreach (var l in lamps.lamps)
                {
                    V(w, l.at);
                    w.Say(l.reach);
                    V(w, l.colour);
                    w.Say(l.room);
                    w.Say((int)l.kind);
                }
                w.Say(lamps.rooms.Count);
                foreach (var r in lamps.rooms)
                {
                    V(w, r.middle);
                    V(w, r.half);
                    w.Say(r.turn);
                    w.Say(r.fireMost);
                    w.Say(r.number);
                    Maybe(w, r.fire);
                    Maybe(w, r.lamp);
                    w.Say(r.doors.Count);
                    foreach (var d in r.doors) V(w, d);
                }
                break;
            case Folk:
                foreach (var hour in folk)
                {
                    w.Say(hour.Count);
                    foreach (var f in hour) Person(w, f);
                }
                break;
            case Hands:
                TownHandsKept.Write(w, hands);
                break;
        }
    }

    static int Fine(float v) => Mathf.RoundToInt(v * 1000f);

    static void Centimetres(TownPacked w, Vector3 v)
    {
        w.Say(Mathf.RoundToInt(v.x * 100f));
        w.Say(Mathf.RoundToInt(v.y * 100f));
        w.Say(Mathf.RoundToInt(v.z * 100f));
    }

    static Vector3 Centimetres(TownPacked.Read r) => new(r.Int() * 0.01f, r.Int() * 0.01f, r.Int() * 0.01f);

    static void Maybe(TownPacked w, Vector3? v)
    {
        w.Say(v.HasValue ? 1 : 0);
        if (v is { } there) V(w, there);
    }

    static Vector3? Maybe(TownPacked.Read r) => r.Int() == 1 ? r.V() : null;

    static void Person(TownPacked w, TownPerson f)
    {
        V(w, f.who.at);
        w.Say(f.who.turn);
        w.Say(f.who.tall);
        w.Say((int)f.who.pose);
        w.Say(f.who.number);
        w.Say(f.who.old ? 1 : 0);
        w.Say(f.who.cloth.HasValue ? 1 : 0);
        if (f.who.cloth is { } c) C(w, c);
        w.Say(f.path?.Length ?? 0);
        if (f.path == null) return;
        w.Say(f.along);
        foreach (var p in f.path) Centimetres(w, p);
    }

    static TownPerson Person(TownPacked.Read r)
    {
        var at = r.V();
        float turn = r.Float(), tall = r.Float();
        var pose = (PersonPose)r.Int();
        int number = r.Int();
        bool old = r.Int() == 1;
        Color? cloth = r.Int() == 1 ? C(r) : null;
        var who = new PlacePerson(at, turn, pose, number, tall, cloth, old);
        var path = new Vector3[r.Int()];
        if (path.Length == 0) return new TownPerson(who);
        float along = r.Float();
        for (int i = 0; i < path.Length; i++) path[i] = Centimetres(r);
        return new TownPerson(who, path, along);
    }

    static void Cell(TownPacked w, TownCell c, int split, Dictionary<string, int> looks)
    {
        if (split == 0)
        {
            w.Say(c.at.x);
            w.Say(c.at.y);
            V(w, c.foot);
        }
        foreach (var part in Split[split])
        {
            w.Say(c.Of(part).Count);
            foreach (var s in c.Of(part))
            {
                w.Say(looks[s.look]);
                w.Say(s.soft.Count > 0 ? s.soft[0].from : -1);
                w.Shape(s.vertices, s.normals, s.uvs, s.triangles);
            }
        }
        if (split == PerCell - 1) w.Shape(c.solid, null, null, c.solidTriangles);
    }

    static void Cell(TownPacked.Read r, TownCell c, int split, string[] looks)
    {
        if (split == 0)
        {
            c.at = new Vector2Int(r.Int(), r.Int());
            c.foot = r.V();
        }
        foreach (var part in Split[split])
        {
            int n = r.Int();
            for (int i = 0; i < n; i++)
            {
                var s = new KitMesh.Skin(looks[r.Int()]);
                int soft = r.Int();
                r.Shape(out var corners, out var normals, out var uvs, out var triangles);
                s.vertices.AddRange(corners);
                s.normals.AddRange(normals);
                if (uvs != null) s.uvs.AddRange(uvs);
                s.triangles.AddRange(triangles);
                if (soft >= 0) s.soft.Add((soft, triangles.Length));
                c.Of(part).Add(s);
            }
        }
        if (split == PerCell - 1) r.Shape(out c.solid, out _, out _, out c.solidTriangles);
    }

    public static TownKept Read(string file, Func<double> clock, bool handed = false)
    {
        double began = clock();
        var said = new List<string>();
        void Took(string what) { lock (said) said.Add(FormattableString.Invariant($"{what} {clock() - began:0.00}")); }
        var all = File.ReadAllBytes(file);
        int[] from, long_;
        using (var r = new BinaryReader(new MemoryStream(all)))
        {
            if (r.ReadString() != Says || r.ReadInt32() != Format) throw new InvalidDataException($"{file} is not a town of format {Format}");
            long_ = new int[r.ReadInt32()];
            from = new int[long_.Length];
            for (int i = 0; i < long_.Length; i++) long_[i] = r.ReadInt32();
            int at = (int)r.BaseStream.Position;
            for (int i = 0; i < long_.Length; at += long_[i++]) from[i] = at;
        }
        TownPacked.Read Open(int part) => new(all, from[part], long_[part]);
        Took("file");
        var h = Open(Head);
        var kept = new TownKept { key = Word(h) };
        float size = h.Float(), sea = h.Float();
        var window = new Vector2(h.Float(), h.Float());
        float farFrom = h.Float(), farStep = h.Float();
        int across = h.Int(), along = h.Int(), farAcross = h.Int();
        bool granite = h.Int() == 1, littered = h.Int() == 1;
        var c = new Color[10];
        for (int i = 0; i < c.Length; i++) c[i] = C(h);
        kept.start = new TownStart { stand = h.V(), berth = h.V(), post = h.V(), yaw = h.Float(), berthYaw = h.Float() };
        kept.start.eyes = new Vector3[h.Int()];
        for (int i = 0; i < kept.start.eyes.Length; i++) kept.start.eyes[i] = h.V();
        var looks = new string[h.Int()];
        for (int i = 0; i < looks.Length; i++) looks[i] = Word(h);
        float[] Lifted(int[] v, float apart)
        {
            var up = new float[v.Length];
            for (int i = 0; i < v.Length; i++) up[i] = v[i] * apart;
            return up;
        }
        Color32[] Coloured(int part, int wide, int deep, params int[] channels)
        {
            var r = Open(part);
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
                    colours = Coloured(part, across, along, 0, 1, 2, 3);
                    break;
                case Turf:
                    turf = Coloured(part, across, along, 0, 1, 3);
                    break;
                case Far:
                    farHeights = Lifted(Open(part).Grid(farAcross, farAcross), Low);
                    break;
                case FarColours:
                    farColours = Coloured(part, farAcross, farAcross, 0, 1, 2);
                    break;
                case Stones:
                    Lain(Open(part), scatter);
                    break;
                case Grows:
                    Grown(Open(part), scatter);
                    break;
                case Lamps:
                    kept.lamps = Lit(Open(part));
                    Took("light");
                    break;
                case Folk:
                    var r = Open(part);
                    kept.folk = new IReadOnlyList<TownPerson>[Hours];
                    for (int i = 0; i < Hours; i++)
                    {
                        var hour = new TownPerson[r.Int()];
                        for (int p = 0; p < hour.Length; p++) hour[p] = Person(r);
                        kept.folk[i] = hour;
                    }
                    break;
                case Hands:
                    kept.hands = TownHandsKept.Read(Open(part));
                    break;
                default:
                    Cell(Open(part), cells[(part - Cells) / PerCell], (part - Cells) % PerCell, looks);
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

    static void Lain(TownPacked.Read r, TestGroundScatter into)
    {
        int n = r.Int();
        into.stones.Capacity = n;
        for (int i = 0; i < n; i++)
        {
            var at = Centimetres(r);
            float size = r.Int() * 0.001f, flat = r.Int() * 0.001f, tone = r.Int() * 0.001f, deep = r.Int() * 0.001f, turn = r.Int() * 0.01f, tilt = r.Int() * 0.01f;
            int said = r.Int();
            into.stones.Add(new TestStone(at, size, flat, turn, tone, said >> 3, deep, tilt, (said & 1) != 0, (said & 2) != 0, (said & 4) != 0));
        }
    }

    static void Grown(TownPacked.Read r, TestGroundScatter into)
    {
        int n = r.Int();
        for (int i = 0; i < n; i++)
        {
            var at = Centimetres(r);
            float wide = r.Int() * 0.001f, high = r.Int() * 0.001f, tone = r.Int() * 0.001f, turn = r.Int() * 0.01f;
            into.tufts.Add(new TestTuft(at, wide, high, turn, tone, (TestTuftKind)r.Int()));
        }
        n = r.Int();
        for (int i = 0; i < n; i++)
        {
            var foot = Centimetres(r);
            float height = r.Int() * 0.001f, crown = r.Int() * 0.001f, girth = r.Int() * 0.001f, tone = r.Int() * 0.001f, clear = r.Int() * 0.001f, lean = r.Int() * 0.001f, turn = r.Int() * 0.01f;
            into.trees.Add(new TestTree(foot, height, crown, girth, lean, turn, tone, (TestTreeKind)r.Int(), (TestSpecies)r.Int(), clear));
        }
    }

    static TownLamps Lit(TownPacked.Read r)
    {
        var glows = new PlaceGlow[r.Int()];
        for (int i = 0; i < glows.Length; i++) glows[i] = new PlaceGlow(Word(r), r.Float(), r.Float(), r.Int() == 1);
        var canopies = new Vector4[r.Int()];
        for (int i = 0; i < canopies.Length; i++) canopies[i] = new Vector4(r.Float(), r.Float(), r.Float(), r.Float());
        var lamps = new CanopyLamp[r.Int()];
        for (int i = 0; i < lamps.Length; i++) lamps[i] = new CanopyLamp(r.V(), r.Float(), r.V(), r.Int(), (CanopyLampKind)r.Int());
        var rooms = new TownRoom[r.Int()];
        for (int i = 0; i < rooms.Length; i++)
        {
            var room = rooms[i] = new TownRoom { middle = r.V(), half = r.V(), turn = r.Float(), fireMost = r.Float(), number = r.Int(), fire = Maybe(r), lamp = Maybe(r) };
            int doors = r.Int();
            for (int k = 0; k < doors; k++) room.doors.Add(r.V());
        }
        return new TownLamps(glows, canopies, lamps, rooms);
    }
}
