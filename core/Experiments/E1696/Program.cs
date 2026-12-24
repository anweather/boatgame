// What the wheel, the bow and the crow's nest see of a reef (#1696), without Unity: `dotnet run -c Release --project core/Experiments/E1696 -- hidden` (what the ship hides of the water ahead of her), `runs` (how much water she needs to turn or stop), `ways` (the ways in used for the pictures), `reefs [seeds]` (the made islands' reefs), `land <folder> <home|bare> [<x> <z>]` (a beach for the sea bench, its coral drawn as from an eye there), `hull <folder> <stem x> <stem z> <yaw> [<sail set, 0 to 1>]` (the ship for the sea bench), `depths <file> <x> <z> <side> <step>` (the home reef's depths as floats).
using System;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

public static class Program
{
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    static float N(string s) => float.Parse(s, Inv);

    public static int Main(string[] args)
    {
        switch (args.FirstOrDefault())
        {
            case "hidden":
                Console.WriteLine(Hidden());
                return 0;
            case "runs":
                Console.WriteLine(ShipRuns.Table());
                return 0;
            case "ways":
                Console.WriteLine(WaysIn.Json());
                return 0;
            case "reefs":
                Console.WriteLine(MadeReefs.Table(args.Skip(1).Select(int.Parse).DefaultIfEmpty(1).ToArray()));
                return 0;
            case "land":
                BeachLand.eyeOverReef = args.Length > 4 ? new Vector2(N(args[3]), N(args[4])) : null;
                return BeachLand.Make(args[1], args[2], 1);
            case "hull":
                ShipSeen.Write(args[1], new Vector2(N(args[2]), N(args[3])), N(args[4]), args.Length > 5 ? N(args[5]) : 0f);
                return 0;
            case "depths":
                WaysIn.Depths(args[1], N(args[2]), N(args[3]), N(args[4]), N(args[5]));
                return 0;
        }
        Console.Error.WriteLine("say hidden, runs, ways, reefs, land, hull or depths");
        return 1;
    }

    static string Hidden()
    {
        var rigs = new (string said, float set, float braced)[] { ("sails furled", 0f, 0f), ("half sail, yards square", 0.5f, 0f), ("half sail, yards braced 37", 0.5f, 37f), ("full sail, yards square", 1f, 0f), ("full sail, yards braced 37", 1f, 37f) };
        var far = new[] { 10f, 20f, 40f, 60f, 80f, 100f, 150f };
        var text = new System.Text.StringBuilder("The share of the water within 25 m either side of her course that each eye sees, by how far ahead of her stem (m):\n");
        text.AppendLine("eye, rig: " + string.Join(" ", far.Select(f => f.ToString("0", Inv).PadLeft(4))));
        foreach (var (rig, set, braced) in rigs)
        {
            var all = ShipSeen.Hull.Concat(ShipSeen.Sails(set, braced)).ToArray();
            foreach (var (eye, at) in ShipSeen.Eyes)
                text.AppendLine($"{eye}, {rig}: " + string.Join(" ", far.Select(f => (100f * ShipSeen.Share(all, at, f, 25f)).ToString("0", Inv).PadLeft(4))));
        }
        text.AppendLine("\nThe share each eye sees of the water 60 to 100 m from it, by degrees off the bow (port and starboard together, 5 degrees each):");
        var bearings = Enumerable.Range(0, 19).Select(k => k * 5f).ToArray();
        text.AppendLine("eye, rig: " + string.Join(" ", bearings.Select(b => b.ToString("0", Inv).PadLeft(4))));
        foreach (var (rig, set, braced) in rigs)
        {
            var all = ShipSeen.Hull.Concat(ShipSeen.Sails(set, braced)).ToArray();
            foreach (var (eye, at) in ShipSeen.Eyes)
                text.AppendLine($"{eye}, {rig}: " + string.Join(" ", bearings.Select(b => (100f * ShipSeen.ShareAt(all, at, b)).ToString("0", Inv).PadLeft(4))));
        }
        return text.ToString();
    }
}
