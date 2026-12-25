// E1134's console program: runs the canoe's sail as the game's sums and as a Verlet cloth side by side in three cases (drawing, luffing, let go), prints every table of the answer, times both, hitches the cloth's frame, and draws the pictures.
using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using UnityEngine;

public static class Program
{
    static readonly CultureInfo C = CultureInfo.InvariantCulture;
    const float SteadyFrom = Rig.WarmUp, SteadyTo = Rig.GustFrom, GustyTo = Rig.End;

    public static void Main(string[] args)
    {
        string folder = args.Length > 0 ? args[0] : "docs/research/experiments/1134-cloth-sail";
        Directory.CreateDirectory(folder);
        Say($"canoe sail {Rig.Wide:0.00} m wide, {Rig.Tall:0.00} m tall, foot {Rig.Foot:0.00} m, luff {Rig.Luff:0.00} m off the mast; luffing sheet {Rig.Luffing().SheetLength:0.00} m, drawing sheet {Rig.Drawing().SheetLength:0.00} m");

        var cases = new[] { Rig.Drawing(), Rig.Luffing(), Rig.LetGo() };
        var runs = new Run[cases.Length];
        for (int c = 0; c < cases.Length; c++) runs[c] = Run.Go(cases[c]);

        Say("");
        Say("| case | sail | wind | belly, mean (cm) | flog at the leech, rms (cm) | its pace (Hz) | folds travel aft (m/s, match) | swing with the roll, whole sail (cm, lag) | at the leech (cm) |");
        Say("|---|---|---|---|---|---|---|---|---|");
        foreach (var run in runs)
            foreach (bool isCloth in new[] { false, true })
                foreach (bool gusty in new[] { false, true })
                    Say(Row(run, isCloth, gusty));

        Say("");
        Say("flogging over the whole sail, rms of every other point (cm), steady | gusting (sums; cloth):");
        foreach (var run in runs)
            Say($"  {run.rig.name}: {100f * run.SailFlog(false, SteadyFrom, SteadyTo):0.0} | {100f * run.SailFlog(false, SteadyTo, GustyTo):0.0}; {100f * run.SailFlog(true, SteadyFrom, SteadyTo):0.0} | {100f * run.SailFlog(true, SteadyTo, GustyTo):0.0}");
        Say("");
        Say("the cloth cut full (spare cloth along its chord), steady: whole-sail flog (cm), leech flog, pace, travel; belly (cm); mean stretch");
        foreach (var rig in new[] { Rig.Luffing(), Rig.LetGo() })
            foreach (float cut in new[] { 0f, 0.03f, 0.06f, 0.1f })
            {
                var r = Run.Go(rig, cut: cut, until: SteadyTo);
                Say($"  {rig.name}, {100f * cut:0}%: {100f * r.SailFlog(true, SteadyFrom, SteadyTo):0.0}; {Flog(r, true)}; {100f * Run.Mean(r.MeanSide(true, SteadyFrom, SteadyTo)):0.0}; {100f * r.AverageStretch(SteadyFrom, SteadyTo):0.0}%");
            }
        Say("");
        Say("cloth seams: mean stretch, worst stretch, lowest point (m), broken:");
        foreach (var run in runs)
            Say($"  {run.rig.name}: {100f * run.AverageStretch(SteadyFrom, GustyTo):0.00}%, {100f * run.WorstStretch(SteadyFrom, GustyTo):0.0}%, {run.LowestPoint(true, SteadyFrom, GustyTo):0.00}, {run.broken}");

        Say("");
        Say("the luffing cloth by its wind, steady (sums | cloth): flog rms (cm), pace (Hz), folds travel aft (m/s)");
        foreach (float wind in new[] { 3f, 6f, 10f })
        {
            var r = Run.Go(Rig.Luffing().At(wind), until: SteadyTo);
            Say($"  {wind:0} m/s: {Flog(r, false)} | {Flog(r, true)}");
        }
        Say("the let-go cloth by its wind, steady:");
        foreach (float wind in new[] { 3f, 6f, 10f })
        {
            var r = Run.Go(Rig.LetGo().At(wind), until: SteadyTo);
            Say($"  {wind:0} m/s: {Flog(r, false)} | {Flog(r, true)}");
        }
        Say("");
        Say("without the roll (steady wind, mast still): flog rms, pace, travel");
        foreach (var rig in cases)
        {
            var r = Run.Go(rig.At(rig.speed, 0f), until: SteadyTo);
            Say($"  {rig.name}: {Flog(r, false)} | {Flog(r, true)}");
        }
        Say("");
        Say("the cloth's weight (kg/m2), luffing, steady: flog rms, pace, travel; swing with the roll at the leech (cm)");
        foreach (float density in new[] { 0.15f, 0.3f, 0.6f, 1.2f })
        {
            var r = Run.Go(Rig.Luffing(), density: density, until: SteadyTo);
            var (leechSwing, _) = Run.AtRoll(r.Side(true, SailShape.Across, Run.Mid, SteadyFrom, SteadyTo), r.times[r.Frame(SteadyFrom)]);
            Say($"  {density:0.00}: {Flog(r, true)}; {100f * leechSwing:0.0}");
        }
        Say("");
        Say("the cloth's bending ties (share of a pass), luffing, steady: flog rms, pace, travel");
        foreach (float bend in new[] { 0f, 0.1f, 0.3f })
        {
            var r = Run.Go(Rig.Luffing(), bend: bend, until: SteadyTo);
            Say($"  {bend:0.0}: {Flog(r, true)}");
        }

        Say("");
        Say("| passes | cost a step (us) | drawing: mean / worst stretch | luffing: mean / worst stretch | luffing flog |");
        Say("|---|---|---|---|---|");
        Say($"| sums, with the mesh turned to the world | {CostOfSums():0.0} | | | |");
        Say($"| sums, SailShape.Shape alone | {CostOfShape():0.0} | | | |");
        foreach (int passes in new[] { 2, 4, 8, 16, 32 })
        {
            var d = Run.Go(Rig.Drawing(), passes, until: SteadyTo);
            var l = Run.Go(Rig.Luffing(), passes, until: SteadyTo);
            Say($"| {passes} | {CostOfCloth(passes):0.0} | {100f * d.AverageStretch(SteadyFrom, SteadyTo):0.0}% / {100f * d.WorstStretch(SteadyFrom, SteadyTo):0}% | {100f * l.AverageStretch(SteadyFrom, SteadyTo):0.0}% / {100f * l.WorstStretch(SteadyFrom, SteadyTo):0}% | {Flog(l, true)} |");
        }

        Say("");
        Say("a hitched frame at 10 s, gusting wind after 16 s: fastest point (m/s) and worst stretch, before / at the hitch / 1, 10, 60 frames on; broken");
        foreach (var rig in cases)
            foreach (float hitch in new[] { 0.1f, 0.25f, 0.5f })
                foreach (int passes in new[] { 4, 8 })
                foreach (bool split in new[] { false, true })
                {
                    var r = Run.Go(rig, passes, hitchAt: 10f, hitch: hitch, until: 13f, split: split);
                    int h = r.Frame(10f + hitch * 0.5f);
                    while (h > 0 && r.times[h] - r.times[h - 1] < hitch * 0.5f) h--;
                    string At(int f) => $"{r.fastest[f]:0.0} m/s {100f * r.stretchMost[f]:0}%";
                    Say($"  {rig.name}, {hitch:0.00} s, {passes} passes{(split ? ", split" : "")}: {At(h - 1)} / {At(h)} / {At(h + 1)} / {At(h + 10)} / {At(h + 60)}; worst after {100f * r.WorstStretch(r.times[h], 13f):0}%; {(r.broken ? "BROKEN" : "held")}");
                }

        var one = Run.Go(Rig.Luffing(), until: SteadyTo);
        var two = Run.Go(Rig.Luffing(), until: SteadyTo);
        Say("");
        Say($"the same run twice, its cloth's fingerprint: {one.Fingerprint():X} and {two.Fingerprint():X} ({(one.Fingerprint() == two.Fingerprint() ? "the same" : "DIFFERENT")})");

        Pictures.Strip(runs, Path.Combine(folder, "frames"));
        Pictures.SpaceTime(runs, Path.Combine(folder, "folds-over-time.png"));
        foreach (var run in runs) Pictures.Clip(run, Path.Combine(folder, $"clip-{run.rig.name}.png"), 8f, 4f, 12);
        var hitched = Run.Go(Rig.LetGo(), 8, hitchAt: 10f, hitch: 0.25f, until: 13f);
        Pictures.Strip(hitched, Path.Combine(folder, "hitch-let-go.png"), 9.9f, 6, 0.1f);
    }

    public static string Row(Run run, bool isCloth, bool gusty)
    {
        float from = gusty ? SteadyTo : SteadyFrom, to = gusty ? GustyTo : SteadyTo;
        var leech = run.Side(isCloth, SailShape.Across, Run.Mid, from, to);
        var flog = Run.Quick(leech);
        var mean = run.MeanSide(isCloth, from, to);
        var (swing, lag) = Run.AtRoll(mean, run.times[run.Frame(from)]);
        var (leechSwing, _) = Run.AtRoll(leech, run.times[run.Frame(from)]);
        var (speed, match) = run.Travel(isCloth, from, to);
        string travel = float.IsInfinity(speed) ? "none" : $"{speed.ToString("0.0", C)} ({match.ToString("0.00", C)})";
        return $"| {run.rig.name} | {(isCloth ? "cloth" : "sums")} | {(gusty ? "gusting" : "steady")} | {F(100f * Run.Mean(mean), "0.0")} | {F(100f * Run.Rms(flog), "0.0")} | {F(Run.Peak(flog), "0.0")} | {travel} | {F(100f * swing, "0.0")} ({F(lag, "0")}°) | {F(100f * leechSwing, "0.0")} |";
    }

    static string Flog(Run r, bool isCloth)
    {
        var flog = Run.Quick(r.Side(isCloth, SailShape.Across, Run.Mid, SteadyFrom, SteadyTo));
        var (speed, match) = r.Travel(isCloth, SteadyFrom, SteadyTo);
        string travel = float.IsInfinity(speed) ? "none" : $"{F(speed, "0.0")} ({F(match, "0.00")})";
        return $"{F(100f * Run.Rms(flog), "0.0")} cm, {F(Run.Peak(flog), "0.0")} Hz, {travel}";
    }

    static double CostOfSums()
    {
        var a = new SumsSail(Rig.Luffing());
        for (int k = 0; k < 600; k++) a.Step(k * Run.Dt, Run.Dt);
        var from = Process.GetCurrentProcess().TotalProcessorTime;
        const int N = 6000;
        for (int k = 0; k < N; k++) a.Step(10f + k * Run.Dt, Run.Dt);
        return (Process.GetCurrentProcess().TotalProcessorTime - from).TotalMilliseconds * 1000.0 / N;
    }

    static double CostOfShape()
    {
        var points = new Vector3[SailShape.Points];
        var hang = new SailShape.Hang().Even(Rig.Wide, Rig.Tall, Rig.Foot, 0f, Rig.Luff);
        var from = Process.GetCurrentProcess().TotalProcessorTime;
        const int N = 6000;
        for (int k = 0; k < N; k++) SailShape.Shape(points, false, 0.3f, 1f, 0.5f, k * Run.Dt, hang, false, SumsSail.MatStrip);
        return (Process.GetCurrentProcess().TotalProcessorTime - from).TotalMilliseconds * 1000.0 / N;
    }

    static double CostOfCloth(int passes)
    {
        var b = new ClothSail(Rig.Luffing(), passes, 0.3f);
        for (int k = 0; k < 600; k++) b.Step(k * Run.Dt, Run.Dt);
        var from = Process.GetCurrentProcess().TotalProcessorTime;
        const int N = 6000;
        for (int k = 0; k < N; k++) b.Step(10f + k * Run.Dt, Run.Dt);
        return (Process.GetCurrentProcess().TotalProcessorTime - from).TotalMilliseconds * 1000.0 / N;
    }

    static string F(float v, string f) => v.ToString(f, C);

    public static void Say(string s) => Console.WriteLine(s);
}
