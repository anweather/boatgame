using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

// The people of the city under the sea as the game would draw them at one of the bench's eyes (DeepFolk, DeepFolkTold, DeepHeld, DeepFishes, brief 361), for DeepBenchTool: their builds' corners, faces and rows of bones as plain numbers, once each, and a row of numbers a person for each draw. Without the people's file beside the city's nobody is there.
sealed class DeepBenchFolk
{
    const float When = 12f, Settles = 3f;

    readonly DeepKept kept;
    readonly DeepFolkKept folk;
    readonly DeepHeld held;
    readonly string folder;
    readonly float hour;
    readonly HashSet<string> levels = new();

    public DeepBenchFolk(string town, DeepKept kept, string folder, float hour)
    {
        (this.kept, this.folder, this.hour) = (kept, folder, hour);
        string file = Path.ChangeExtension(town, ".folk");
        if (!File.Exists(file)) return;
        folk = DeepFolkKept.Read(file);
        held = new DeepHeld(folk, kept);
        DeepBenchTool.Write(Path.Combine(folder, "looks.f32"), folk.looks);
        foreach (var b in folk.builds) DeepBenchTool.Write(Path.Combine(folder, b.name + "-bones.f32"), b.bones.Select(CrowdBake.Whole));
    }

    public IReadOnlyList<DeepExtra> Held => held == null ? Array.Empty<DeepExtra>() : held.all;

    public object Looks => folk == null ? null : new[] { folk.columns, folk.looks.Length / folk.columns / 4 };

    public object Builds => folk?.builds.Select(b => new { b.name, wide = folk.bones * 2, b.rows, neck = new[] { b.neck.x, b.neck.y, b.neck.z, 0f }, levels = Enumerable.Range(0, 3).Where(k => levels.Contains($"{b.name}-{k}")) });

    public object[] At(DeepEyes.Eye e, string id)
    {
        if (folk == null) return Array.Empty<object>();
        float h = DeepHours.OfTheClock(hour);
        var there = new DeepFolk(folk, kept.solid);
        there.Goes(When - Settles, 0.01f, h, e.from, Vector3.zero);
        there.Goes(When, Settles, h, e.from, (e.to - e.from).normalized);
        held.Of(there.about);
        DeepFishes.All(held, there.Pens, When, h, e.from);
        int box = kept.BoxOf(e.from);
        return there.about.Where(p => p.far < DeepFolk.FolkTo && kept.Sees(box, kept.BoxOf(p.now.at + DeepFolk.Turned(p.now) * Vector3.up * 0.84f)))
            .GroupBy(p => (p.build, level: DeepFolkTold.Level(folk.builds[p.build], p.far), held: DeepFolkTold.Holds(folk.builds[p.build], p)))
            .Select(g => Draw(g.Key.build, g.Key.level, g.Key.held, g, id)).ToArray();
    }

    object Draw(int build, int level, bool holds, IEnumerable<DeepPerson> some, string id)
    {
        var b = folk.builds[build];
        string shape = $"{b.name}-{level}", name = $"{id}-{shape}-{(holds ? "holds" : "bare")}";
        if (levels.Add(shape)) Shape(b.levels[level], shape);
        var rows = some.SelectMany(p => Row(b, p)).ToArray();
        DeepBenchTool.Write(Path.Combine(folder, name + ".places"), rows);
        return new { name, shape, build = b.name, many = rows.Length / 40, tris = holds ? b.levels[level].ends : b.levels[level].body, shades = level < 2 };
    }

    static IEnumerable<float> Row(DeepFolkKept.Build b, DeepPerson p)
    {
        var m = Matrix4x4.TRS(DeepTurned.Way(p.now.at), Quaternion.AngleAxis(DeepTurned.Half, Vector3.up) * DeepFolk.Turned(p.now), Vector3.one);
        var t = DeepFolkTold.Of(b, p);
        var flow = DeepTurned.Way(t.flow);
        return new[] { m.GetColumn(0), m.GetColumn(1), m.GetColumn(2), m.GetColumn(3), t.now, t.was, t.says, t.feels, t.turns, new Vector4(flow.x, flow.y, flow.z, 0f) }.SelectMany(v => new[] { v.x, v.y, v.z, v.w });
    }

    void Shape(DeepFolkKept.Level l, string shape)
    {
        var v = new List<float>();
        for (int i = 0; i < l.corners; i++)
        {
            int o = i * DeepFolkKept.CornerBytes;
            for (int c = 0; c < 4; c++) v.Add(BitConverter.ToInt16(l.at, o + c * 2) / 32767f);
            for (int c = 8; c < 28; c++) v.Add(c is >= 12 and < 20 or >= 24 ? l.at[o + c] / 255f : Mathf.Max((sbyte)l.at[o + c] / 127f, -1f));
        }
        DeepBenchTool.Write(Path.Combine(folder, shape + ".bin"), v);
        DeepBenchTool.Write(Path.Combine(folder, shape + "-tris.bin"), Enumerable.Range(0, l.ends).Select(i => (int)BitConverter.ToUInt16(l.faces, i * 2)).ToList());
    }
}
