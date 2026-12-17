// E1175: would tell-tales let a player read the trim by eye? `dotnet run --project core/Experiments/E1175 -c Release -- <heading|sheet|luff|draw> <folder>`.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

var inv = CultureInfo.InvariantCulture;
string mode = args.Length > 0 ? args[0] : "heading";
string folder = args.Length > 1 ? args[1] : "docs/research/experiments/1175-tell-tales";
Directory.CreateDirectory(folder);

string Row(TrialRun r) => string.Format(inv, "{0},{1:0},{2:0},{3:0.000},{4:0.000},{5:0.0},{6:0.0},{7:0.0},{8:0.000},{9:0.000},{10:0.000},{11:0.000},{12:0.000},{13:0.0}",
    r.boat, r.off, r.sheet, r.knots, r.toWindward, r.alpha, r.alphaLow, r.alphaHigh, r.streaming, r.windwardLifts, r.leeLifts, r.slack, r.luffing, r.changesPerMinute);
const string Head = "boat,off,sheet,knots,toWindward,alpha,alphaLow10,alphaHigh90,streaming,windwardLifts,leeLifts,slack,luffing,changesPerMinute";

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

float[] Headings() => new float[] { 30, 35, 40, 45, 50, 55, 60, 65, 70, 80, 90, 100, 110, 120, 135, 150, 165, 180 };

float[] Sheets(int boat)
{
    float min = boat == 0 ? 38f : 12f;
    var list = new List<float>();
    for (float s = min; s < 88f; s += 3f) list.Add(s);
    list.Add(88f);
    return list.ToArray();
}

switch (mode)
{
    case "heading":
    {
        var runs = new List<TrialRun>();
        foreach (int boat in new[] { 0, 2, 3 })
            foreach (float off in Headings())
                runs.Add(new TrialRun { boat = boat, off = off });
        RunAll(runs, "heading.csv");
        break;
    }
    case "sheet":
    {
        var runs = new List<TrialRun>();
        foreach (int boat in new[] { 0, 2 })
            foreach (float off in new[] { 60f, 90f, 135f })
                foreach (float sheet in Sheets(boat))
                    runs.Add(new TrialRun { boat = boat, off = off, sheet = sheet, settle = 40f, measured = 40f });
        RunAll(runs, "sheet.csv");
        break;
    }
    case "luff":
    {
        var runs = new List<TrialRun>();
        foreach (int boat in new[] { 0, 2, 3 })
            runs.Add(new TrialRun { boat = boat, luffFrom = 90f, luffTo = 15f, luffRate = 0.5f, settle = 60f, measured = 170f, keepTrace = true });
        Parallel.ForEach(runs, r => Trials.Run(r));
        var lines = new List<string> { "boat,t,off,alpha,speed,toWindward,reading,luffing" };
        foreach (var r in runs)
            foreach (var m in r.trace)
                lines.Add(string.Format(inv, "{0},{1:0.00},{2:0.0},{3:0.0},{4:0.00},{5:0.00},{6},{7}", r.boat, m.t, m.off, m.alpha, m.speed, m.toWindward, m.reading, m.luffing ? 1 : 0));
        File.WriteAllLines(Path.Combine(folder, "luff.csv"), lines);
        foreach (var r in runs) Console.WriteLine(Luff.Said(r));
        break;
    }
    case "draw":
        Pictures.Draw(folder);
        break;
    default:
        Console.WriteLine("heading | sheet | luff | draw");
        break;
}
