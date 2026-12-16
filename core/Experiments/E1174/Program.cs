// E1174: would a sail that lifts and stalls make the trim a thing to find? `dotnet run --project core/Experiments/E1174 -c Release -- <check|sweep|speeds|ship|draw> <folder>`.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

var inv = CultureInfo.InvariantCulture;
string mode = args.Length > 0 ? args[0] : "check";
string folder = args.Length > 1 ? args[1] : "docs/research/experiments/1174-sail-stall";
Directory.CreateDirectory(folder);

float[] Sheets(int boat)
{
    float min = boat == 0 ? 38f : 12f;
    var list = new List<float> { min };
    for (float s = (float)Math.Ceiling(min / 5f + 0.01f) * 5f; s <= 85f; s += 5f) list.Add(s);
    list.Add(88f);
    return list.ToArray();
}

string Row(TrialRun r) => string.Format(inv, "{0},{1:0},{2},{3:0},{4:0.0},{5},{6:0.0},{7:0.000},{8:0.00},{9:0.00},{10:0.00},{11:0.00},{12:0.000},{13:0.000},{14:0.0},{15:0.0},{16}",
    r.boat, r.off, r.push, r.sheet, r.drives, r.trim, r.trimAngle, r.knots, r.heel, r.heelMost, r.leeway, r.toWindward, r.lift, r.drag, r.alpha, r.boom, r.over ? 1 : 0);
const string Head = "boat,off,push,sheet,drives,trim,trimAngle,knots,heel,heelMost,leeway,toWindward,lift,drag,alpha,boom,over";

void RunAll(List<TrialRun> runs, string file)
{
    var done = 0;
    Parallel.ForEach(runs, new ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount }, r =>
    {
        Trials.Run(r);
        int k = System.Threading.Interlocked.Increment(ref done);
        Console.WriteLine(string.Format(inv, "{0}/{1} {2}", k, runs.Count, Row(r)));
    });
    File.WriteAllLines(Path.Combine(folder, file), new[] { Head }.Concat(runs.Select(Row)));
}

switch (mode)
{
    case "check":
    {
        var runs = new List<TrialRun>();
        foreach (int boat in new[] { 0, 2 })
            foreach (float off in new[] { 40f, 90f, 180f })
            {
                runs.Add(new TrialRun { boat = boat, off = off, trim = Trim.BestSheet, gameSail = true, settle = 60f, measured = 120f });
                runs.Add(new TrialRun { boat = boat, off = off, trim = Trim.BestSheet, push = SailPush.Flat, settle = 60f, measured = 120f });
            }
        RunAll(runs, "check.csv");
        foreach (int boat in new[] { 0, 2 })
            foreach (float off in new[] { 40f, 90f, 180f })
            {
                float speeds = QuickRun.SailsAt(boat, off).knots;
                var g = runs.First(r => r.boat == boat && r.off == off && r.gameSail);
                var f = runs.First(r => r.boat == boat && r.off == off && !r.gameSail);
                Console.WriteLine(string.Format(inv, "{0} {1:0}: QuickRun.SailsAt {2:0.00} kn, game sail here {3:0.00}, trial flat {4:0.00}", Trials.Boats[boat], off, speeds, g.knots, f.knots));
            }
        break;
    }
    case "sweep":
    {
        var runs = new List<TrialRun>();
        foreach (int boat in new[] { 0, 2 })
            foreach (float off in new[] { 40f, 60f, 90f, 135f, 180f })
                foreach (var push in new[] { SailPush.Flat, SailPush.Polar })
                    foreach (float sheet in Sheets(boat))
                        runs.Add(new TrialRun { boat = boat, off = off, push = push, sheet = sheet, trim = Trim.Held });
        RunAll(runs, "sweep.csv");
        break;
    }
    case "speeds":
    {
        var runs = new List<TrialRun>();
        foreach (int boat in new[] { 0, 2 })
            foreach (float off in new[] { 40f, 60f, 90f, 135f, 180f })
            {
                runs.Add(new TrialRun { boat = boat, off = off, push = SailPush.Flat, trim = Trim.BestSheet, settle = 60f, measured = 120f });
                foreach (float drives in new[] { 4f, 3f, 2f, 1.5f, 1f })
                    runs.Add(new TrialRun { boat = boat, off = off, push = SailPush.Polar, drives = drives, trim = Trim.BestSheet, settle = 60f, measured = 120f });
            }
        RunAll(runs, "speeds.csv");
        break;
    }
    case "ship":
    {
        var runs = new List<TrialRun>();
        foreach (float off in new[] { 40f, 60f, 90f, 135f, 180f })
        {
            runs.Add(new TrialRun { boat = 3, off = off, push = SailPush.Flat, trim = Trim.BestSheet, settle = 240f, measured = 180f });
            foreach (float drives in new[] { 4f, 2f, 1f })
                runs.Add(new TrialRun { boat = 3, off = off, push = SailPush.Polar, drives = drives, trim = Trim.BestSheet, settle = 240f, measured = 180f });
        }
        RunAll(runs, "ship.csv");
        break;
    }
    case "angle":
    {
        var runs = new List<TrialRun>();
        foreach (int boat in new[] { 0, 2 })
            foreach (float off in new[] { 40f, 60f, 90f })
                foreach (float a in new[] { 8f, 12f, 16f, 20f, 24f, 30f })
                    foreach (var push in new[] { SailPush.Flat, SailPush.Polar })
                        runs.Add(new TrialRun { boat = boat, off = off, push = push, trim = Trim.AtAngle, trimAngle = a });
        RunAll(runs, "angle.csv");
        break;
    }
    case "draw":
        Pictures.Draw(folder);
        break;
    default:
        Console.Error.WriteLine("check, sweep, speeds, ship, angle or draw");
        return 2;
}
return 0;
