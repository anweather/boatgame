using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using UnityEngine;

// The city under the sea for play (-the-deep, brief 361): `deep-keep <file>` makes it whole, writes it, reads it again and says whether it is the same, with what it weighs.
[PlaceTool("deep-keep")]
public static class DeepTool
{
    static string N(FormattableString s) => FormattableString.Invariant(s);

    public static DeepMade Make(Action<string> says)
    {
        var made = new DeepMade(new DeepField(new DeepTown()), says);
        made.Water();
        return made;
    }

    public static int Run(string[] args)
    {
        var clock = Stopwatch.StartNew();
        void Says(string what) => Console.WriteLine(N($"{clock.Elapsed.TotalSeconds,6:0.0} s  {what}"));
        var made = Make(Says);
        DeepKept.Write(made, args[1]);
        Says("written");
        DeepKept kept = null;
        for (int i = 0; i < 3; i++) Says((kept = DeepKept.Read(args[1], () => clock.Elapsed.TotalSeconds)).took);
        if (Differs(made, kept) is { } why)
        {
            Console.WriteLine("NOT the same read again: " + why);
            return 1;
        }
        foreach (var by in kept.pieces.GroupBy(p => p.part)) Console.WriteLine(N($"  {by.Key}: {by.Count()} pieces, {by.Sum(p => p.corners.Length):n0} corners, {by.Sum(p => p.faces.Length / 3):n0} triangles"));
        long card = kept.pieces.Sum(p => p.corners.Length * 28L + p.faces.Length * (p.corners.Length > 65535 ? 4L : 2L)), grids = kept.solid.rock.Length + kept.solid.homes.Sum(h => (long)h.d.Length), ones = kept.things.Sum(t => (long)t.ones.Length);
        Console.WriteLine(N($"  things: {kept.things.Length} shapes, {ones:n0} laid; on the card {card / 1e6:0} MB, the solid's grids {grids / 1e6:0} MB, the sight {kept.sight.Length / 1e6:0.0} MB, the things {ones * 64 / 1e6:0.0} MB"));
        return 0;
    }

    public static string Differs(DeepMade made, DeepKept kept)
    {
        var solid = DeepSolidMade.Of(made);
        if (kept.pieces.Count != made.meshes.Count + 2) return "pieces";
        for (int i = 0; i < made.meshes.Count; i++)
        {
            var (a, b) = (DeepPiece.Of(made.meshes[i], made.sight), kept.pieces[i]);
            if (a.corners.Length != b.corners.Length || !a.faces.SequenceEqual(b.faces) || !a.boxes.SequenceEqual(b.boxes) || a.part != b.part || a.met != b.met) return made.meshes[i].name;
            for (int c = 0; c < a.corners.Length; c++)
                if ((a.corners[c].at - b.corners[c].at).magnitude > 0.004f || !a.corners[c].colour.Equals(b.corners[c].colour) || !a.corners[c].light.Equals(b.corners[c].light) || !a.corners[c].what.Equals(b.corners[c].what)) return $"{made.meshes[i].name}, corner {c}";
        }
        if (!solid.rock.SequenceEqual(kept.solid.rock) || !solid.far.SequenceEqual(kept.solid.far)) return "the solid";
        for (int h = 0; h < solid.homes.Length; h++) if (!solid.homes[h].d.SequenceEqual(kept.solid.homes[h].d)) return $"house {h}'s solid";
        if (kept.things.Sum(t => t.ones.Length) != made.things.Sum(t => t.Value.Count) || !kept.air.SequenceEqual(made.air)) return "what lies there, or the water";
        return kept.souls.Length == made.souls.Count ? null : "the people";
    }
}
