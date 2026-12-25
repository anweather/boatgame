using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

// Experiment #1459: a sea fog with a top, how much of the frame it takes from each height, which masts, hills and islands stand over it for tops of 12 to 100 m, and drawn views from the raft's deck, the home hill and the forest island's slopes. dotnet run -c Release --project core/Experiments/E1459 -- <folder>
public static class Program
{
    public const float RaftEye = 1.8f, WheelEye = 6.7f, NestEye = 14.9f, Standing = 1.7f, See = 40f, BankAcross = 3600f, WalkSpeed = 1.5f, RowedKnots = 4.79f, Knot = 0.5144f;
    static readonly float[] Tops = { 100f, 60f, 30f, 20f, 12f };
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
    static readonly StringWriter log = new();

    static void Say(FormattableString s) => Say(s.ToString(Inv));

    static void Say(string s)
    {
        Console.WriteLine(s);
        log.WriteLine(s);
    }

    public static void Main(string[] args)
    {
        string folder = args.Length > 0 ? args[0] : "e1459";
        Directory.CreateDirectory(folder);
        Say("# #1459: a sea fog with a top, the numbers");
        Say("");
        ClosedForm();
        Told();
        Heights();
        Climb();
        var views = new Views(1);
        views.Measure(Say, Tops);
        views.Sheet(Path.Combine(folder, "sheet-heights.png"));
        views.TopsSheet(Path.Combine(folder, "sheet-shallow.png"));
        File.WriteAllText(Path.Combine(folder, "numbers.md"), log.ToString());
    }

    static void ClosedForm()
    {
        float worst = 0f, worstLeft = 0f;
        foreach (float top in Tops)
            foreach (float bank in new[] { float.PositiveInfinity, BankAcross })
            {
                var fog = new FogTopTrial(top, See, Vector2.zero, bank);
                foreach (float eye in new[] { 1.8f, 15f, 23f, 80f, 150f })
                    foreach (float end in new[] { 0f, 10f, 50f, 90f, 140f })
                        foreach (float far in new[] { 30f, 300f, 3000f, 9000f })
                        {
                            Vector3 a = new(200f, eye, 0f), b = new(200f + far, end, 0f);
                            float sum = 0f, length = (b - a).magnitude;
                            const int steps = 20000;
                            for (int i = 0; i < steps; i++)
                            {
                                var p = Vector3.Lerp(a, b, (i + 0.5f) / steps);
                                if (new Vector2(p.x, p.z).magnitude < bank) sum += fog.Thickness(p.y);
                            }
                            sum *= length / steps;
                            float along = fog.Along(a, b);
                            worst = Mathf.Max(worst, Mathf.Abs(along - sum) / Mathf.Max(sum, 1f));
                            worstLeft = Mathf.Max(worstLeft, Mathf.Abs(fog.Left(along) - fog.Left(sum)));
                        }
            }
        Say($"The closed form against 20,000 steps along the same line, 1,000 lines: at most {100f * worst:0.00}% off in the length of fog, {worstLeft:0.0000} off in what is left of a shape.");
        Say("");
    }

    static string Metres(float m) => float.IsPositiveInfinity(m) ? "clear" : m >= 1000f ? (m / 1000f).ToString("0.0", Inv) + " km" : m.ToString("0", Inv) + " m";

    static void Told()
    {
        Say("## How far off a dark shape is lost (5% left), the eye and the shape at one height");
        Say("");
        Say("| fog's top | raft's deck 1.8 m | ship's wheel 6.7 m | ship's crow's nest 14.9 m | home hill 23 m | 80 m up | 150 m up |");
        Say("|---|---|---|---|---|---|---|");
        foreach (float top in Tops.Prepend(float.PositiveInfinity))
        {
            var fog = new FogTopTrial(top, See, Vector2.zero, float.PositiveInfinity);
            Say($"| {(float.IsInfinity(top) ? "none (today)" : top.ToString("0", Inv) + " m")} | {string.Join(" | ", new[] { RaftEye, WheelEye, NestEye, 23f, 80f, 150f }.Select(h => Metres(fog.ToldAt(h, h))))} |");
        }
        Say("");
    }

    static void Heights()
    {
        Say("## Which islands stand over the fog");
        Say("");
        Say("The peak and a standing eye over the fog's top, of the made world's islands, seeds 1 to 3 (the hand-made home and forest islands apart). \"Others in sight\": from such a summit, the other islands whose tops stand over the fog, inside 20 km and over the 2,000 km world's curve, as if the fog lay everywhere.");
        Say("");
        Say("| fog's top | islands over it | others over it in sight from one, median | with none | from a random point at sea, the nearest one over it, median | rowing there |");
        Say("|---|---|---|---|---|---|");
        var worlds = new[] { 1, 2, 3 }.Select(s => (seed: s, isles: IslandLayout.All(s).ToList())).ToList();
        foreach (float top in Tops)
        {
            int over = 0, all = 0;
            var others = new List<int>();
            var nearest = new List<float>();
            foreach (var (seed, isles) in worlds)
            {
                all += isles.Count;
                var high = isles.Where(i => i.recipe.peak + Standing > top).ToList();
                over += high.Count;
                foreach (var h in high)
                    others.Add(high.Count(o => o != h && Shows(h.recipe.peak + Standing, o.recipe.peak, World.Distance(h.centre, o.centre), top)));
                for (int k = 0; k < 2000; k++)
                {
                    var at = new Vector2(World.West + World.Around * Seeded.Unit(seed, k, 1459), 100000f * (Seeded.Unit(seed, k, 1460) - 0.5f));
                    if (isles.Any(i => World.Distance(i.centre, at) < i.recipe.Reach)) continue;
                    nearest.Add(high.Min(i => Mathf.Max(0f, World.Distance(i.centre, at) - i.recipe.radius)));
                }
            }
            float near = Median(nearest);
            Say($"| {top:0} m | {over} of {all} ({100f * over / all:0}%) | {Median(others.Select(o => (float)o).ToList()):0} | {100f * others.Count(o => o == 0) / others.Count:0}% | {near / 1000f:0.0} km | {near / (RowedKnots * Knot) / 60f:0} min |");
        }
        Say("");
    }

    static bool Shows(float eye, float peak, float far, float top)
    {
        float past = Mathf.Max(0f, far - Mathf.Sqrt(2f * Views.WorldRadius * eye));
        return far < 20000f && peak - Mathf.Max(top, past * past / (2f * Views.WorldRadius)) > 0f;
    }

    public static float Median(List<float> v)
    {
        v.Sort();
        return v.Count == 0 ? float.NaN : v[v.Count / 2];
    }

    static void Climb()
    {
        var pace = PaceSettings.Default;
        Say("## The climb against the fog's length");
        Say("");
        Say("| seed | home hill m | its path m | walked up in | forest island's peak m | walked up in, at the home path's slope | fogs at home in 40 days | how long one lies, median (shortest, longest) |");
        Say("|---|---|---|---|---|---|---|---|");
        var rows = new string[3];
        Parallel.For(1, 4, seed =>
        {
            var home = IslandPlan.Home(seed);
            var forest = IslandPlan.Forest(seed);
            var fogs = WeatherKinds.Spells(Fog.Weather, seed, home.DockHead, 0.0, 40 * pace.DaySeconds, pace);
            var lie = fogs.Where(f => !double.IsNaN(f.goes)).Select(f => (float)(f.goes - f.comes)).ToList();
            float high = forest.tall.highest, slope = home.path.grade;
            rows[seed - 1] = FormattableString.Invariant($"| {seed} | {home.path.top.y:0} | {home.path.length:0} | {home.path.length / WalkSpeed / 60f:0.0} min | {high:0} | {high / slope / WalkSpeed / 60f:0.0} min | {fogs.Count} | {Median(lie) / 60f:0.0} min ({lie.Min() / 60f:0.0}, {lie.Max() / 60f:0.0}) |");
        });
        foreach (var r in rows) Say(r);
        Say("");
    }
}
