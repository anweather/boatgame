// #1286: a jury rig against the whole rig, the oars and drifting, on the raft, the village canoe and the ship at wind levels 1, 2 and 3: the way made at each heading, the best angle held, the time home, and whether a gust takes the rig.
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public static class Program
{
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
    static readonly float[] Winds = { 1f, 2f, 3f }, HomeOffs = { 180f, 90f, 0f };
    const float Km = 3f;

    static float[] Offs(Rig rig) => rig switch
    {
        Rig.Whole => new[] { 45f, 60f, 90f, 135f, 180f },
        Rig.Jury => new[] { 60f, 70f, 80f, 90f, 110f, 135f, 180f },
        Rig.JuryAndOars => new[] { 0f, 45f, 70f, 90f, 135f, 180f },
        Rig.Rowed => new[] { 0f, 45f, 90f, 135f, 180f },
        _ => new[] { 90f, 180f },
    };

    static string Name(Rig r) => r switch { Rig.Whole => "whole rig", Rig.Jury => "jury rig", Rig.JuryAndOars => "jury rig and the oars left", Rig.Rowed => "rowed, no sail", _ => "adrift" };
    static string F(string f, params object[] a) => string.Format(Inv, f, a);
    static void Say(string s) => System.Console.WriteLine(s);

    public static void Main(string[] args)
    {
        string what = args.Length > 0 ? args[0] : "ways", folder = args.Length > 1 ? args[1] : ".";
        Directory.CreateDirectory(folder);
        if (what == "gusts") Gusts(folder);
        else Ways(folder, args.Length > 2 ? args[2].Split(',').Select(int.Parse).ToArray() : new[] { 0, 1, 2 });
    }

    static void Ways(string folder, int[] boats)
    {
        var runs = (from b in boats from w in Winds from r in (Rig[])System.Enum.GetValues(typeof(Rig)) from o in Offs(r) select new JuryTrial { boat = b, wind = w, rig = r, off = o }).ToArray();
        Parallel.ForEach(System.Collections.Concurrent.Partitioner.Create(runs.Reverse(), System.Collections.Concurrent.EnumerablePartitionerOptions.NoBuffering), r => r.Run());
        var csv = new StringBuilder("boat,wind,rig,off,knots,along,upwind,across,apparent,strain_most,heel_most,set,broke_at,over\n");
        foreach (var r in runs)
            csv.Append(F("\"{0}\",{1:0},{2},{3:0},{4:0.00},{5:0.00},{6:0.00},{7:0.00},{8:0},{9:0.00},{10:0},{11:0.00},{12:0},{13}\n", JuryTrial.Boats[r.boat], r.wind, r.rig, r.off, r.Speed, r.along, r.upwind, r.across, r.apparent, r.strainMost, r.heelMost, r.setAtEnd, r.brokeAt, r.over ? 1 : 0));
        File.WriteAllText(Path.Combine(folder, "ways-" + string.Join("", boats) + ".csv"), csv.ToString());
        foreach (int b in boats)
        {
            Say("\n## " + JuryTrial.Boats[b]);
            foreach (float w in Winds)
            {
                Say(F("\nwind level {0:0}: knots over the sea at each heading off the wind (knots made good to windward)\n", w));
                foreach (var g in runs.Where(r => r.boat == b && r.wind == w).GroupBy(r => r.rig))
                    Say("- " + Name(g.Key) + ": " + string.Join("; ", g.Select(r => F("{0:0}: {1:0.0} ({2:+0.0;-0.0;0.0}){3}{4}", r.off, r.Speed, r.upwind, r.brokeAt >= 0f ? " BROKE" : "", r.over ? " OVER" : ""))));
            }
            Say(F("\nhome from {0:0} km, minutes, and the headings that did it\n", Km));
            Say("| wind | home lies | " + string.Join(" | ", ((Rig[])System.Enum.GetValues(typeof(Rig))).Select(Name)) + " |");
            Say("|---|---|---|---|---|---|---|");
            foreach (float w in Winds)
                foreach (float home in HomeOffs)
                {
                    var cells = runs.Where(r => r.boat == b && r.wind == w).GroupBy(r => r.rig).Select(g =>
                    {
                        var ways = g.Select(r => (new Vector2(r.across, r.upwind), F("{0:0}", r.off))).ToList();
                        var (hours, how) = WaysHome.Quickest(ways, home, Km);
                        return float.IsInfinity(hours) ? "never" : F("{0:0} ({1})", hours * 60f, how);
                    });
                    Say(F("| {0:0} | {1} | ", w, home == 180f ? "downwind" : home == 90f ? "across" : "upwind") + string.Join(" | ", cells) + " |");
                }
        }
    }

    static void Gusts(string folder)
    {
        var runs = (from b in new[] { 0, 1, 2 } from w in new[] { 2f, 3f, 3.5f } from o in new[] { 90f, 180f } select new JuryTrial { boat = b, wind = w, rig = Rig.Jury, off = o, gusts = 0.15f, seconds = b == 2 ? 90f : 150f }).ToArray();
        Parallel.ForEach(System.Collections.Concurrent.Partitioner.Create(runs.Reverse(), System.Collections.Concurrent.EnumerablePartitionerOptions.NoBuffering), r => r.Run());
        Say(F("the jury mast's strength: {0}", string.Join(", ", new[] { 0, 1, 2 }.Select(b => F("{0} {1:0} N m", JuryTrial.Boats[b], JuryTrial.JuryStrength(JuryTrial.DesignOf(b, Rig.Jury)))))));
        Say("| boat | wind level | off the wind | knots | most strain on the jury mast | taken by a gust |");
        Say("|---|---|---|---|---|---|");
        foreach (var r in runs)
            Say(F("| {0} | {1:0.0} | {2:0} | {3:0.0} | {4:0.00} | {5} |", JuryTrial.Boats[r.boat], r.wind, r.off, r.Speed, r.strainMost, r.brokeAt >= 0f ? F("at {0:0} s", r.brokeAt) : "no"));
        foreach (float w in new[] { 2f, 3f, 4f })
        {
            float speed = SeaWeather.Table(SeaWeather.Speeds, w), most = speed * WindGusts.Peak(0.15f);
            Say(F("caught square across at wind level {0:0}: strain {1:0.00} steady ({2:0} m/s), {3:0.00} in the usual gusts ({4:0.0} m/s)", w, speed * speed / (JuryTrial.HoldsWind * JuryTrial.HoldsWind), speed, most * most / (JuryTrial.HoldsWind * JuryTrial.HoldsWind), most));
        }
    }
}
