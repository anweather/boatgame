// The castle island's maker (#1823). `e1823 above <folder>` draws it from above, before and after people; `e1823 page <folder>` writes what the page (tools/castle-page) draws and walks on.
using System;
using System.IO;
using System.Linq;
using UnityEngine;

public static class Program
{
    public static int Main(string[] args)
    {
        string folder = args[1];
        Directory.CreateDirectory(folder);
        var land = args[0] != "above" ? null : new CastleIsleLand();
        if (args[0] == "above") Drawn(land, folder);
        if (args[0] == "page") Page(folder);
        if (args[0] == "sheet") Sheet(folder);
        return 0;
    }

    static void Drawn(CastleIsleLand land, string folder)
    {
        var worn = land.worn;
        var p = Above.Of(worn.Height, 448f, 1000);
        foreach (var s in worn.streams.all) Above.Line(p, 448f, Enumerable.Range(0, s.many).Select(k => worn.Station(s, k)).ToArray(), 1, new Color(0.2f, 0.45f, 0.9f));
        p.Save(Path.Combine(folder, "before.png"));
        var middle = new Vector2(-70f, -40f);
        var q = Above.Of(v => land.Height(v + middle), 290f, 1200);
        foreach (var w in land.plan.ways)
        {
            Above.Line(q, 290f, w.at.Select(v => v - middle).ToArray(), 1, new Color(0.9f, 0.3f, 0.2f));
            Console.WriteLine($"{w.name}: {w.at.Length} m, {w.high[0]:0.0} to {w.high[^1]:0.0}, steepest {Enumerable.Range(1, w.high.Length - 1).Max(k => Mathf.Abs(w.high[k] - w.high[k - 1])):0.00}, dug or raised at most {w.at.Select((v, k) => Mathf.Abs(worn.Height(v) - w.high[k])).Max():0.0}");
        }
        foreach (float y in new[] { 180f, 140f, 100f, 60f, 20f, -20f, -60f, -100f, -140f, -180f }) Console.WriteLine($"{y,5}: " + string.Join(" ", Enumerable.Range(-13, 30).Select(i => $"{worn.Height(new Vector2(i * 20f, y)),4:0}")));
        q.Save(Path.Combine(folder, "after.png"));
    }

    static string Kinds(Packed p, CastleWoods woods)
    {
        var told = new System.Collections.Generic.List<string>();
        foreach (var kind in woods.all.GroupBy(s => (s.tree, s.shape)).OrderBy(g => g.Key))
        {
            string name = $"{kind.Key.tree}{kind.Key.shape}";
            var levels = Enumerable.Range(0, 3).Select(l => CastlePlants.Make(kind.Key.tree, kind.Key.shape, l)).ToArray();
            for (int l = 0; l < 3; l++) p.Plant($"{name}-{l}", levels[l]);
            p.Floats($"{name}-stands", kind.SelectMany(s => new[] { s.at.x, s.at.y, s.at.z, 1f, s.turn, s.size, s.tone, s.when }));
            Console.WriteLine($"{name}: {string.Join(", ", levels.Select(l => l.Triangles))} triangles, {kind.Count()} stand");
            float high = CastlePlants.High(kind.Key.tree), wide = CastlePlants.Wide(kind.Key.tree);
            told.Add($"{{\"name\":\"{name}\",\"levels\":[\"{name}-0\",\"{name}-1\",\"{name}-2\"],\"stands\":\"{name}-stands\",\"high\":{Packed.N(high)},\"reach\":{Packed.N(Mathf.Max(high * 0.6f, wide * 1.4f) + 1f)},\"upto\":[{string.Join(",", CastlePlants.Upto[(int)kind.Key.tree].Select(Packed.N))}]}}");
        }
        return string.Join(",", told);
    }

    static void Sheet(string folder)
    {
        var all = IslandSprayPaint.CastleIsle();
        int wide = IslandSprayPaint.Wide, high = IslandSprayPaint.High;
        var bytes = new byte[wide * high * 4];
        for (int c = 0; c < all.Length; c++)
        {
            var v = all[c];
            for (int k = 0; k < 4; k++) bytes[c * 4 + k] = (byte)Mathf.RoundToInt(255f * Mathf.Clamp01(k == 3 ? v.a : Mathf.Sqrt(Mathf.Max(0f, k == 0 ? v.r : k == 1 ? v.g : v.b))));
        }
        File.WriteAllBytes(Path.Combine(folder, "sheet.rgba"), bytes);
        Console.WriteLine($"the sheet: {wide} x {high}");
    }

    static void Page(string folder)
    {
        var isle = new CastleIsle();
        var p = new Packed();
        p.Heights("before", isle.land.before, CastleIsleLand.Wide);
        p.Heights("ground", isle.land.high, CastleIsleLand.Wide);
        p.Heights("feet", isle.land.feet, CastleIsleLand.Wide);
        foreach (var (name, shape) in isle.built.Concat(isle.waters)) p.Shape(name, shape);
        p.Part("cover", isle.cover.after);
        p.Part("coverbefore", isle.cover.before);
        p.Part("cover2", isle.cover.more);
        p.Floats("lamps", isle.lamps.SelectMany(l => new[] { l.at.x, l.at.y, l.at.z, l.reach }));
        string kinds = Kinds(p, isle.woods);
        p.Solids(isle.built.SelectMany(b => b.shape.solids));
        string ways = string.Join(",", isle.land.plan.ways.Select(w => $"{{\"name\":\"{w.name}\",\"half\":{Packed.N(w.half)},\"line\":[{string.Join(",", w.at.Select((v, k) => $"[{Packed.N(v.x)},{Packed.N(v.y)},{Packed.N(w.high[k])}]"))}]}}"));
        string places = string.Join(",", isle.land.plan.places.Select(q => $"{{\"name\":\"{q.name}\",\"why\":\"{q.why}\",\"at\":[{Packed.N(q.at.x)},{Packed.N(q.at.y)},{Packed.N(q.high)}]}}"));
        p.Save(folder, $"\"waters\":[{string.Join(",", isle.waters.Select(b => $"\"{b.name}\""))}],\"pond\":[{Packed.N(CastleIslePlan.PondAt.x)},{Packed.N(CastleIslePlan.WaterHigh)},{Packed.N(CastleIslePlan.PondAt.y)}],\"kinds\":[{kinds}],\"low\":{Packed.N(CastleIslePlan.Low)},\"built\":[{string.Join(",", isle.built.Select(b => $"\"{b.name}\""))}],\"ways\":[{ways}],\"places\":[{places}]");
    }
}
