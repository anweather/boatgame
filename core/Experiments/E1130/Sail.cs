// Experiment #1130's sailing: boats under sail as the core's sailing studies sail them (every boat off a fresh wind's sea, the raft in the scripted run's swell, the ship on her three courses), with the sea's drift as the command line sets it (-sea-drift).
using UnityEngine;

public static partial class Program
{
    static void SailPart()
    {
        Say("## Under sail, the sea's drift " + (SeaWaves.DriftsByDefault ? "on" : "off"));
        Say("");
        Say("Every boat off a level 2 wind and its sea, every sail set, steered (B285's reach):");
        Say("");
        Say("| boat | off the wind | knots | leeway, degrees | to windward, knots | heel |");
        Say("|---|---|---|---|---|---|");
        var offs = new[] { 45f, 60f, 90f, 135f, 180f };
        var reaches = new QuickRun.Reach[4 * offs.Length];
        System.Threading.Tasks.Parallel.For(0, reaches.Length, j => reaches[j] = QuickRun.SailsAt(j / offs.Length, offs[j % offs.Length]));
        foreach (var r in reaches) Say(string.Format(Inv, "| {0} | {1:0} | {2:0.00} | {3:0.0} | {4:+0.00;-0.00;0.00} | {5:0.0} |", r.boat, r.off, r.knots, r.leeway, r.toWindward, r.heel));
        Say("");
        Say("The raft in the scripted run's swell, sail trimmed, wind level 1 toward +z (m/s down the wind, across it):");
        Say("");
        Say("| way | down | across | heading |");
        Say("|---|---|---|---|");
        var ways = new QuickRun.Way[QuickRun.Ways.Length];
        System.Threading.Tasks.Parallel.For(0, ways.Length, j => ways[j] = QuickRun.Sailed(j, 60f));
        foreach (var w in ways) Say(string.Format(Inv, "| {0} | {1:0.000} | {2:0.000} | {3:0.0} |", w.name, w.down, w.across, w.heading));
        Say("");
        Say("The ship on her courses in the scripted run's swell, wind level 2:");
        Say("");
        Say("| course | knots | leeway, degrees | heel |");
        Say("|---|---|---|---|");
        var ship = new QuickRun.ShipWay[QuickRun.ShipCourses.Length];
        System.Threading.Tasks.Parallel.For(0, ship.Length, j => ship[j] = QuickRun.ShipSailed(BoatDesign.Ship, j));
        foreach (var s in ship) Say(string.Format(Inv, "| {0} | {1:0.00} | {2:0.0} | {3:0.0} |", s.course, s.knots, s.leeway, s.heel));
        Say("");
    }
}
