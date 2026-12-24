// The ship wants two pairs of eyes (#1711), without Unity: `dotnet run -c Release --project core/Experiments/E1711 -- seen` (the share of the water ahead each eye sees), `bays` (twenty crews into ten bays), `story` (one such way in), `thinned` (how much of the ship's cloth SailSeeThrough leaves out from the wheel and the nest), `by <plain|made> <eye> <ahead> <sail set> [<braced>] [<up> <aside>]` (what hides the rest).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public static class Program
{
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    static float N(string s) => float.Parse(s, Inv);

    public static int Main(string[] args)
    {
        switch (args.FirstOrDefault())
        {
            case "seen":
                Console.WriteLine(Table());
                return 0;
            case "bays":
                Console.WriteLine(Bays.Table());
                return 0;
            case "story":
                Console.WriteLine(Bays.Story());
                return 0;
            case "thinned":
                Console.WriteLine(Thinned());
                return 0;
            case "by":
                var by = new SortedDictionary<string, int>();
                float set = N(args[4]), braced = args.Length > 5 ? N(args[5]) : 0f;
                var ship = args[1] == "made" ? Seen.Made(set, braced) : Seen.Plain(set, braced);
                var eye = Seen.Eyes.First(e => e.name == args[2]).at + (args.Length > 7 ? new Vector3(N(args[7]), N(args[6]), 0f) : Vector3.zero);
                Console.WriteLine($"{Seen.Share(ship, eye, N(args[3]), by):0.00}: " + string.Join(", ", by.OrderByDescending(p => p.Value).Select(p => $"{p.Key} {p.Value}")));
                return 0;
        }
        Console.Error.WriteLine("say seen, bays, story, thinned or by");
        return 1;
    }

    static string Thinned()
    {
        float Smooth(float a, float b, float x)
        {
            float t = Mathf.Clamp01((x - a) / (b - a));
            return t * t * (3f - 2f * t);
        }
        var lines = new List<string>();
        foreach (var (name, eye) in Seen.Eyes)
            foreach (float pitch in new[] { 0f, 10f, 30f, 60f })
                foreach (float braced in new[] { 0f, 37f })
                {
                    float most = 0f, near = float.MaxValue;
                    var look = Quaternion.Euler(-pitch, 0f, 0f);
                    foreach (var f in Seen.Cloth(1f, braced))
                    {
                        var p = Quaternion.Inverse(look) * (f.a - eye);
                        if (p.z <= 0.1f) continue;
                        float half = Mathf.Tan(30f * Mathf.Deg2Rad) * p.z, middle = new Vector2(p.x, p.y).magnitude / (2f * half);
                        float left = 0.8f * (1f - Smooth(3.5f, 7f, p.z)) * (1f - Smooth(0.2f, 0.55f, middle));
                        near = Mathf.Min(near, p.z);
                        most = Mathf.Max(most, left);
                    }
                    lines.Add(string.Format(Inv, "{0}, looking up {1:0} degrees, braced {2:0}: at most {3:0}% left out, the nearest cloth ahead {4:0.0} m", name, pitch, braced, most * 100f, near));
                }
        return string.Join("\n", lines);
    }

    static string Table()
    {
        var rigs = new (string said, float set, float braced)[] { ("sails in", 0f, 0f), ("half sail, square", 0.5f, 0f), ("half sail, braced 37", 0.5f, 37f), ("full sail, square", 1f, 0f), ("full sail, braced 37", 1f, 37f) };
        var looks = new (string said, Func<float, float, List<Seen.Face>> of)[] { ("as she is drawn now", Seen.Made), ("her plain parts", Seen.Plain) };
        var far = new[] { 20f, 40f, 60f, 80f, 100f, 150f };
        var lines = new string[looks.Length * rigs.Length];
        foreach (var (_, of) in looks) of(1f, 0f);
        Parallel.For(0, lines.Length, i =>
        {
            var (look, of) = looks[i / rigs.Length];
            var (rig, set, braced) = rigs[i % rigs.Length];
            var ship = of(set, braced);
            lines[i] = string.Join("\n", Seen.Eyes.Select(e => $"{look}; {rig}; {e.name}: " + string.Join(" ", far.Select(f => (100f * Seen.Share(ship, e.at, f)).ToString("0", Inv).PadLeft(4)))));
        });
        return "Percent of the water within 25 m either side of her course each eye sees, by metres ahead of her stem: " + string.Join(" ", far.Select(f => f.ToString("0", Inv).PadLeft(4))) + "\n" + string.Join("\n", lines);
    }
}
