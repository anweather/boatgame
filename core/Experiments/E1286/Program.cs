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
        Rig.Whole => new[] { 60f, 90f, 135f, 180f },
        Rig.Jury => new[] { 60f, 70f, 80f, 90f, 135f, 180f },
        Rig.JuryAndOars => new[] { 0f, 70f, 90f, 180f },
        Rig.Rowed => new[] { 0f, 90f, 180f },
        _ => new[] { 180f },
    };

    static string Name(Rig r) => r switch { Rig.Whole => "whole rig", Rig.Jury => "jury rig", Rig.JuryAndOars => "jury rig and the oars left", Rig.Rowed => "rowed, no sail", _ => "adrift" };
    static string F(string f, params object[] a) => string.Format(Inv, f, a);
    static void Say(string s) => System.Console.WriteLine(s);

    static int[] Whole(string s) => s.Split(',').Select(int.Parse).ToArray();

    public static void Main(string[] args)
    {
        string what = args.Length > 0 ? args[0] : "home", folder = args.Length > 1 ? args[1] : ".";
        Directory.CreateDirectory(folder);
        if (what == "strengths") Strengths();
        else if (what == "home") Home(folder, args.Skip(2).ToArray());
        else Ways(folder, args.Length > 2 ? Whole(args[2]) : new[] { 0, 1, 2 }, args.Length > 3 ? args[3].Split(',').Select(x => float.Parse(x, Inv)).ToArray() : Winds, args.Length > 4 ? float.Parse(args[4], Inv) : 0f);
    }

    static void Ways(string folder, int[] boats, float[] winds, float gusts)
    {
        var runs = (from b in boats from w in winds from r in (Rig[])System.Enum.GetValues(typeof(Rig)) where gusts <= 0f || r != Rig.Whole && r != Rig.Adrift from o in Offs(r) where gusts <= 0f || r != Rig.Jury || o != 60f select new JuryTrial { boat = b, wind = w, rig = r, off = o, gusts = gusts, seconds = gusts > 0f && b < 2 ? 120f : 0f }).ToArray();
        Parallel.ForEach(System.Collections.Concurrent.Partitioner.Create(runs.Reverse(), System.Collections.Concurrent.EnumerablePartitionerOptions.NoBuffering), r => r.Run());
        var csv = new StringBuilder("boat,wind,rig,off,knots,along,upwind,across,apparent,strain_most,heel_most,set,broke_at,over\n");
        foreach (var r in runs)
            csv.Append(F("{0},{1:0.0},{2},{3:0},{4:0.00},{5:0.00},{6:0.00},{7:0.00},{8:0},{9:0.00},{10:0},{11:0.00},{12:0},{13}\n", JuryTrial.Boats[r.boat], r.wind, r.rig, r.off, r.Speed, r.along, r.upwind, r.across, r.apparent, r.strainMost, r.heelMost, r.setAtEnd, r.brokeAt, r.over ? 1 : 0));
        string name = Path.Combine(folder, "ways-" + string.Join("", boats) + "-" + string.Join("-", winds.Select(w => F("{0:0.0}", w))) + (gusts > 0f ? "-gusts" : "") + ".csv");
        File.WriteAllText(name, csv.ToString());
        Say(name);
    }

    sealed class Way
    {
        public string boat;
        public Rig rig;
        public float wind, off, knots, upwind, across, strain, broke;
        public bool over;
        public bool Holds => broke < 0f && !over;
    }

    static void Home(string folder, string[] files)
    {
        var kept = new Dictionary<(string, float, Rig, float), Way>();
        foreach (string file in files)
            foreach (string line in File.ReadAllLines(Path.Combine(folder, file)).Skip(1))
            {
                var c = line.Replace("\"", "").Split(',');
                float N(int i) => float.Parse(c[i], Inv);
                var way = new Way { boat = c[0], wind = N(1), rig = (Rig)System.Enum.Parse(typeof(Rig), c[2]), off = N(3), knots = N(4), upwind = N(6), across = N(7), strain = N(9), broke = N(12), over = c[13] == "1" };
                kept[(way.boat, way.wind, way.rig, way.off)] = way;
            }
        foreach (var boat in kept.Values.GroupBy(w => w.boat))
        {
            var rigs = boat.Select(w => w.rig).Distinct().OrderBy(r => r).ToArray();
            Say("\n### " + boat.Key + "\n\nKnots over the sea at each heading off the wind (knots made good to windward):\n");
            foreach (var g in boat.GroupBy(w => (w.wind, w.rig)).OrderBy(g => g.Key))
                Say(F("- level {0:0.0}, {1}: ", g.Key.wind, Name(g.Key.rig)) + string.Join("; ", g.OrderBy(w => w.off).Select(w => F("{0:0}: {1:0.0} ({2:+0.0;-0.0;0.0}){3}{4}", w.off, w.knots, w.upwind, w.broke >= 0f ? F(" the mast broke at {0:0} s", w.broke) : "", w.over ? " she went over" : ""))));
            Say(F("\nHome from {0:0} km, minutes (the headings that did it):\n", Km));
            Say("| wind | home lies | " + string.Join(" | ", rigs.Select(Name)) + " | jury rig, then rowed |");
            Say("|---|---|" + string.Concat(Enumerable.Repeat("---|", rigs.Length + 1)));
            foreach (var wind in boat.GroupBy(w => w.wind).OrderBy(g => g.Key))
                foreach (float home in HomeOffs)
                {
                    string Cell(System.Func<Way, bool> of)
                    {
                        var (hours, how) = WaysHome.Quickest(wind.Where(w => w.Holds && of(w)).Select(w => (new Vector2(w.across, w.upwind), (w.rig == Rig.Rowed ? "rowed " : "") + F("{0:0}", w.off))).ToList(), home, Km);
                        return float.IsInfinity(hours) ? "never" : F("{0:0} ({1})", hours * 60f, how);
                    }
                    Say(F("| {0:0.0} | {1} | ", wind.Key, home == 180f ? "downwind" : home == 90f ? "across" : "upwind") + string.Join(" | ", rigs.Select(r => Cell(w => w.rig == r))) + " | " + Cell(w => w.rig == Rig.Jury || w.rig == Rig.Rowed) + " |");
                }
        }
    }

    static void Strengths()
    {
        Say(F("the jury mast's strength: {0}", string.Join(", ", new[] { 0, 1, 2 }.Select(b => F("{0} {1:0} N m", JuryTrial.Boats[b], JuryTrial.JuryStrength(JuryTrial.DesignOf(b, Rig.Jury)))))));
        foreach (float w in new[] { 1f, 2f, 2.5f, 3f, 4f })
        {
            float speed = SeaWeather.Table(SeaWeather.Speeds, w), most = speed * WindGusts.Peak(0.15f);
            Say(F("caught square across at wind level {0:0.0}: strain {1:0.00} steady ({2:0} m/s), {3:0.00} in the usual gusts ({4:0.0} m/s)", w, speed * speed / (JuryTrial.HoldsWind * JuryTrial.HoldsWind), speed, most * most / (JuryTrial.HoldsWind * JuryTrial.HoldsWind), most));
        }
    }
}
