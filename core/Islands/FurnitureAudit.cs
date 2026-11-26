// The island tool's audit of the great cities' furniture by shape (C33): `furniture` lists, for each kind of furniture, each city's piece, its nearest piece of the same kind in another city and their likeness with the looks taken away (KitLikeness), a reskin where it reaches the bound; then each city's pieces no other city has, and the count of reskins.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

public static class FurnitureAudit
{
    public static int Run(string[] args)
    {
        if (args.Length > 1 && args[1] == "bounds")
        {
            foreach (var c in KitBuildings.All)
                foreach (var f in c.furniture)
                {
                    var r = KitBuildings.Furniture(c.id, f.name);
                    r.Footprint(out var lo, out var hi);
                    if (lo.x < -0.02f || lo.z < -0.02f || lo.y < -0.02f || hi.x > r.frontage + 0.02f || hi.z > r.depth + 0.02f)
                        Console.WriteLine($"{c.id} {f.name} {r.frontage:0.00} x {r.depth:0.00}: {lo} to {hi}");
                }
            return 0;
        }
        Console.WriteLine(Table());
        return 0;
    }

    public static string Table()
    {
        var sb = new StringBuilder();
        var all = KitBuildings.All.SelectMany(c => c.furniture.Select(f => (c, f, r: KitBuildings.Furniture(c.id, f.name)))).ToList();
        var shapes = all.ToDictionary(x => (x.c.id, x.f.name), x => KitLikeness.Of(x.r));
        int reskins = 0, pieces = 0;
        sb.AppendLine($"Likeness with the looks taken away (1 the same shape, 0 nothing alike); a reskin at {KitLikeness.Bound:0.00} or more.");
        sb.AppendLine("| Kind | City | Piece | Solids | Size (m) | Nearest of its kind elsewhere | Likeness | Shape |");
        sb.AppendLine("|---|---|---|---|---|---|---|---|");
        foreach (var kind in FurnitureKind.Common)
            foreach (var x in all.Where(x => x.f.Kind == kind))
            {
                var others = all.Where(o => o.f.Kind == kind && o.c.id != x.c.id).ToList();
                if (others.Count == 0) continue;
                var near = others.Select(o => (o, l: KitLikeness.Between(shapes[(x.c.id, x.f.name)], shapes[(o.c.id, o.f.name)]))).OrderByDescending(p => p.l).First();
                bool reskin = near.l >= KitLikeness.Bound;
                pieces++;
                if (reskin) reskins++;
                x.r.Footprint(out var lo, out var hi);
                sb.AppendLine($"| {kind} | {x.c.id} | {x.f.name} | {shapes[(x.c.id, x.f.name)].solids} | {hi.x - lo.x:0.0} x {hi.z - lo.z:0.0} x {hi.y:0.0} | {near.o.c.id} {near.o.f.name} | {near.l:0.00} | {(reskin ? "reskin" : "its own")} |");
            }
        sb.AppendLine();
        sb.AppendLine($"{reskins} of {pieces} pieces of the common kinds have a piece of their kind elsewhere at {KitLikeness.Bound:0.00} or more.");
        sb.AppendLine();
        sb.AppendLine("| City | Pieces no other city has |");
        sb.AppendLine("|---|---|");
        foreach (var c in KitBuildings.All)
        {
            var own = c.furniture.Where(f => !all.Any(o => o.c.id != c.id && o.f.Kind == f.Kind)).Select(f => f.name);
            sb.AppendLine($"| {c.id} | {string.Join(", ", own)} |");
        }
        return sb.ToString();
    }
}
