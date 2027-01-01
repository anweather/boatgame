// Lays the plank walk out for its page (brief 700): the cliff's skin, the walk in its three forms, the steps up from the landing, a boat, how far each place at sea lies from rock for the surf, and the floors, boards and places its rules need. Usage: plankmade <folder>.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public static class PlankMade
{
    const float Long = 78f, MapFrom = -90f, MapWide = 288f;
    const int MapSide = 576;

    static string N(float v) => v.ToString("0.####", CultureInfo.InvariantCulture);
    static string V(Vector3 v) => $"[{N(v.x)},{N(v.y)},{N(v.z)}]";
    static string V(Vector2 v) => $"[{N(v.x)},{N(v.y)}]";

    static readonly MemoryStream bin = new();
    static readonly List<string> told = new();

    public static int Main(string[] args)
    {
        Directory.CreateDirectory(args[0]);
        var rock = new SeaCliff();
        var line = SeaCliff.Line();
        var walk = new PlankWalk(line, rock, Long, SeaCliff.High, 7);
        var feet = new PlankFeet();
        feet.Lay(walk);
        var steps = new ShoulderSteps(line, rock, walk, feet);
        (feet.shoreFrom, feet.shoreEvery, feet.shore) = (line.from, 0.5f, Enumerable.Range(0, line.at.Length).Select(k => Enumerable.Range(0, 7).Max(j => rock.Face(line.from + 0.5f * k, -1f + 0.2f * j))).ToArray());
        var skin = new CliffSkin(rock, line, walk);
        Skin("cliff", skin);
        int n = PlankShape.Stretches(walk);
        for (int k = 0; k < n; k++)
        {
            Pieces($"near{k}", PlankShape.Near(walk, k));
            Pieces($"middle{k}", PlankShape.Middle(walk, k));
        }
        Pieces("far", PlankShape.Far(walk));
        Pieces("steps", steps.pieces);
        Pieces("boat", RowingBoat.Made());
        Surf(line, feet);
        File.WriteAllBytes(Path.Combine(args[0], "plank.bin"), bin.ToArray());
        File.WriteAllText(Path.Combine(args[0], "plank.json"), Said(walk, feet, steps, n));
        Console.WriteLine($"cliff {skin.tris.Count / 3} triangles; walk near {Enumerable.Range(0, n).Sum(k => PlankShape.Near(walk, k).tris.Count / 3)}, middle {Enumerable.Range(0, n).Sum(k => PlankShape.Middle(walk, k).tris.Count / 3)}, far {PlankShape.Far(walk).tris.Count / 3}; {walk.beams.Count} beams ({walk.beams.Count(b => b.Propped)} propped), {walk.boards.Count} boards, {walk.pins.Count} pins, {walk.holes.Count} old holes; niche {walk.niche.along:0.0}, footholds {walk.footholds[0].from:0.0} and {walk.footholds[^1].to:0.0}, floors {feet.floors.Count}; {bin.Length / 1048576f:0.0} MB");
        return 0;
    }

    static void Part(string name, byte[] bytes, int count)
    {
        while (bin.Length % 4 != 0) bin.WriteByte(0);
        told.Add($"\"{name}\":{{\"from\":{bin.Length},\"bytes\":{bytes.Length},\"count\":{count}}}");
        bin.Write(bytes);
    }

    static sbyte S(float v) => (sbyte)Mathf.RoundToInt(Mathf.Clamp(v, -1f, 1f) * 127f);
    static byte B(float v) => (byte)Mathf.RoundToInt(Mathf.Clamp01(v) * 255f);

    static void Tris(string name, List<int> tris) => Part(name + "Tris", tris.SelectMany(BitConverter.GetBytes).ToArray(), tris.Count);

    static void Skin(string name, CliffSkin skin)
    {
        var s = new MemoryStream();
        var w = new BinaryWriter(s);
        for (int k = 0; k < skin.at.Count; k++)
        {
            Vector3 p = skin.at[k], m = skin.normal[k];
            Vector4 l = skin.look[k];
            w.Write(p.x); w.Write(p.y); w.Write(p.z);
            w.Write(S(m.x)); w.Write(S(m.y)); w.Write(S(m.z)); w.Write((sbyte)0);
            w.Write(B(l.x)); w.Write(B(l.y)); w.Write(B(l.z)); w.Write(B(l.w));
        }
        Part(name, s.ToArray(), skin.at.Count);
        Tris(name, skin.tris);
    }

    static void Pieces(string name, PlankPieces p)
    {
        var s = new MemoryStream();
        var w = new BinaryWriter(s);
        for (int k = 0; k < p.at.Count; k++)
        {
            Vector3 a = p.at[k], m = p.normal[k].normalized;
            w.Write(a.x); w.Write(a.y); w.Write(a.z);
            w.Write(S(m.x)); w.Write(S(m.y)); w.Write(S(m.z)); w.Write((sbyte)0);
            w.Write(B(p.tint[k].r)); w.Write(B(p.tint[k].g)); w.Write(B(p.tint[k].b)); w.Write(B(p.more[k].w));
            foreach (float v in new[] { p.more[k].x, p.more[k].y, p.more[k].z, 0f, p.sinks[k].x, p.sinks[k].y, p.sinks[k].z, p.sinks[k].w }) w.Write((Half)v);
        }
        Part(name, s.ToArray(), p.at.Count);
        Tris(name, p.tris);
    }

    static void Surf(PlankLine line, PlankFeet feet)
    {
        var rocks = new List<(Vector2 at, float wide)>();
        for (float s = line.from; s < line.To; s += 0.6f)
        {
            var p = line.Place(s, 0f, feet.Shore(s));
            rocks.Add((new Vector2(p.x, p.z), 0f));
        }
        foreach (var (at, wide) in new[] { (new Vector2(118f, 34f), 7f), (new Vector2(141f, 12f), 11f), (new Vector2(96f, 58f), 4.2f), (new Vector2(42f, 52f), 3.4f), (new Vector2(-3f, 41f), 2.6f) }) rocks.Add((at, wide * 0.9f));
        var map = new byte[MapSide * MapSide];
        Parallel.For(0, MapSide, j =>
        {
            for (int i = 0; i < MapSide; i++)
            {
                var p = new Vector2(MapFrom + (i + 0.5f) * MapWide / MapSide, MapFrom + (j + 0.5f) * MapWide / MapSide);
                float least = 99f;
                foreach (var (at, wide) in rocks) least = Mathf.Min(least, (p - at).magnitude - wide);
                map[j * MapSide + i] = B(Mathf.Sqrt(Mathf.Clamp01(least / 32f)));
            }
        });
        Part("surf", map, map.Length);
    }

    static string Said(PlankWalk walk, PlankFeet feet, ShoulderSteps steps, int stretches)
    {
        var line = walk.line;
        Vector3 E(float s, float side, float up) => line.Place(s, walk.Tread(s) + up, Mathf.Lerp(walk.Inner(s), walk.Outer(s), side));
        Vector3 at(float s, float y, float off) => line.Place(s, y, off);
        const float eye = 1.6f;
        float niche = walk.niche.along, end = walk.length, bench = walk.rock.Face(niche, walk.niche.up + 0.4f) - walk.niche.deep;
        var places = new (string name, Vector3 eye, Vector3 at, bool boat)[]
        {
            ("Where it begins", at(-2.2f, walk.Tread(0f) + eye, steps.OffAt(-2.2f, walk.Tread(0f)) + 0.65f), E(9f, 0.4f, 0.7f), false),
            ("On the boards", E(5.5f, 0.55f, eye), E(15f, 0.75f, 0.5f), false),
            ("Straight down", E(16.2f, 0.62f, eye), E(17f, 0.72f, 0f), false),
            ("The niche", line.Place(niche + 0.25f, walk.niche.up + 1.2f, bench + 0.45f), line.Place(niche + 5f, walk.niche.up - 1f, 30f), false),
            ("Before the corner", E(46.5f, 0.5f, eye), E(55f, 0.8f, 1.0f), false),
            ("Round the corner", E(59f, 0.6f, eye), line.Place(90f, 25f, 14f), false),
            ("The bell", E(end - 6.2f, 0.7f, eye), walk.bell + new Vector3(0f, -0.9f, 0f), false),
            ("In the hollow", line.Place(walk.hollow.along - 0.1f, walk.hollow.up + 1.5f, walk.rock.Face(walk.hollow.along, walk.hollow.up + 0.4f) - 2.5f), line.Place(walk.hollow.along + 0.5f, walk.hollow.up + 1.05f, 20f), false),
            ("From the boat", new Vector3(62f, 2.1f, 118f), new Vector3(34f, 31f, 0f), true),
            ("The landing", steps.landing + new Vector3(0f, eye, 0f), line.Place(10f, 24f, 0f), false),
        };
        var s = new StringBuilder("{");
        s.AppendJoin(",", told);
        s.Append($",\"stretches\":{stretches},\"length\":{N(walk.length)},\"map\":[{N(MapFrom)},{N(MapWide)},{MapSide}],\"places\":[").AppendJoin(",", places.Select(p => $"{{\"name\":\"{p.name}\",\"eye\":{V(p.eye)},\"at\":{V(p.at)},\"boat\":{(p.boat ? "true" : "false")}}}"));
        s.Append("],\"line\":{\"from\":").Append(N(line.from)).Append(",\"at\":[").AppendJoin(",", line.at.Select(V)).Append("],\"seaward\":[").AppendJoin(",", line.seaward.Select(V));
        s.Append("]},\"floors\":[").AppendJoin(",", feet.floors.Select(f => $"[{V(f.a)},{V(f.b)},{V(f.c)},{V(f.d)},{N(f.from)},{N(f.to)},{(f.open ? 1 : 0)},{(f.landing ? 1 : 0)}]"));
        s.Append($"],\"shore\":{{\"from\":{N(feet.shoreFrom)},\"every\":{N(feet.shoreEvery)},\"face\":[").AppendJoin(",", feet.shore.Select(N));
        s.Append("]},\"boards\":[").AppendJoin(",", walk.boards.Select(b => $"[{V(b.a)},{V(b.b)},{V(b.wideA)},{V(b.wideB)},{N(b.thick)},{N(b.own)},{N(b.from)},{N(b.to)},{N(b.offA)},{N(b.offB)},{(int)b.kind},{b.first},{b.last}]"));
        s.Append("],\"beams\":[").AppendJoin(",", walk.beams.Select(b => N(b.along)));
        s.Append("],\"pebbles\":[").AppendJoin(",", walk.pebbles.Select(p => { var q = line.Near(p); return $"[{N(q.x)},{N(q.y)},{N(p.y)}]"; }));
        s.Append("],\"pins\":[").AppendJoin(",", walk.pins.Select(p => V(p.at)));
        s.Append($"],\"bell\":{V(walk.bell)},\"hollow\":{V(line.Place(walk.hollow.along, walk.hollow.up, walk.rock.Face(walk.hollow.along, walk.hollow.up + 0.4f) - 1.4f))},\"lamp\":{V(line.Place(walk.hollow.along - 0.68f, walk.hollow.up + 0.72f, walk.rock.Face(walk.hollow.along, walk.hollow.up + 0.4f) - 0.98f))},\"landing\":{V(steps.landing)}");
        s.Append(",\"way\":[").AppendJoin(",", steps.way.Select(V)).Append(",").AppendJoin(",", Enumerable.Range(0, (int)(end / 0.5f)).Select(k => V(E(k * 0.5f, 0.55f, 0f)))).Append("]}");
        return s.ToString();
    }
}
