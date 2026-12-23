// How fast the ship goes as she is built today, measured in the game's own water as the study before measured the raft (../EveningsToTheShip/RaftTrial): her knots along her course at three winds and eight angles off the wind (QuickRun.SailsAt), and rowed straight into it, kept in docs/research/ship-to-the-door/ship-speeds.txt and read back as her made-good speed.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public static class ShipTrial
{
    const int ShipBoat = 3;
    const string Oars = "rowed straight into the wind";
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    static string File_ => Path.Combine(IslandsKeptInTheCore.Root(), "docs", "research", "ship-to-the-door", "ship-speeds.txt");

    public static void Measure()
    {
        var offs = QuickRun.ReachOffs;
        Directory.CreateDirectory(Path.GetDirectoryName(File_));
        var levels = RaftTrial.Levels;
        var knots = new float[levels.Length, offs.Length];
        var rowed = new float[5];
        Parallel.For(0, levels.Length * offs.Length + rowed.Length, k =>
        {
            int l = (k - rowed.Length) / offs.Length, o = (k - rowed.Length) % offs.Length;
            if (k < rowed.Length) rowed[k] = Once(k, () => Mathf.Max(0f, QuickRun.RowedStraightIntoTheWind(QuickRun.Oared.Ship, k).knots));
            else knots[l, o] = Once(k, () => QuickRun.SailsAt(ShipBoat, offs[o], levels[l]).knots);
        });
        var lines = new List<string> { "The ship's knots made good along her course, by ShipTrial; degrees off the wind: " + string.Join(" ", offs) };
        for (int l = 0; l < levels.Length; l++) lines.Add($"the ship|{levels[l]}|{string.Join(" ", Enumerable.Range(0, offs.Length).Select(o => knots[l, o].ToString("0.00", Inv)))}");
        lines.Add($"{Oars}|0 to 4|{string.Join(" ", rowed.Select(k => k.ToString("0.00", Inv)))}");
        File.WriteAllLines(File_, lines);
    }

    static float Once(int number, Func<float> measured)
    {
        var folder = Directory.CreateDirectory(Path.Combine(IslandsKeptInTheCore.Root(), ".cache", "ship-to-the-door", "speeds")).FullName;
        var file = Path.Combine(folder, $"{number}.txt");
        if (File.Exists(file)) return float.Parse(File.ReadAllText(file), Inv);
        float knots = measured();
        File.WriteAllText(file, knots.ToString("R", Inv));
        return knots;
    }

    static readonly Lazy<(Func<float, float, float> sails, float[] oars)> kept = new(() =>
    {
        float[] Of(string s) => s.Split(' ').Select(k => float.Parse(k, Inv) * Passage.MetresAKnot).ToArray();
        var f = File.ReadAllLines(File_).Skip(1).Select(l => l.Split('|')).ToList();
        return (BoatWay.MadeGood(f.Where(x => x[0] != Oars).Select(x => Of(x[2])).ToArray()), Of(f.First(x => x[0] == Oars)[2]));
    });

    public static float MetresASecond(float level, float off)
    {
        var oars = kept.Value.oars;
        int l = Mathf.Min((int)Mathf.Max(0f, level), oars.Length - 2);
        return Mathf.Max(Mathf.Lerp(oars[l], oars[l + 1], level - l), kept.Value.sails(level, off));
    }
}
