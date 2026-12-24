using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

// What one person gets out of a boat in a wind (#1687), measured on the game's own hull, sail and oars (Handled) once and kept in ability.txt: where she goes over the ground wanted at each heading off the wind, how fast she turns, and how long she takes to gather or lose her way.
public sealed class Ability
{
    public static readonly float[] Offs = { 0f, 45f, 70f, 90f, 120f, 150f, 180f };
    public const float Gone = 0.37f, Round = 20f;

    public readonly Vector2[][] made = { new Vector2[Offs.Length], new Vector2[Offs.Length], new Vector2[Offs.Length] };
    public readonly float[] turns = new float[3], gathers = new float[3];

    public Vector2 Made(By by, float off)
    {
        off = Mathf.DeltaAngle(0f, off);
        float a = Mathf.Abs(off);
        int k = 0;
        while (k < Offs.Length - 2 && a > Offs[k + 1]) k++;
        var v = Vector2.Lerp(made[(int)by][k], made[(int)by][k + 1], (a - Offs[k]) / (Offs[k + 1] - Offs[k]));
        return off < 0f ? new Vector2(-v.x, v.y) : v;
    }

    static Vector2 Settled(bool ship, float wind, By by, float off)
    {
        var h = new Handled(ship, wind, by, off);
        h.Run(ship ? 80f : 30f, off);
        var from = h.At;
        h.Run(20f, off);
        return (h.At - from) / 20f;
    }

    static (float turns, float gathers) Changed(bool ship, float wind, By to)
    {
        float from = 120f, want = to == By.Sail ? 45f : to == By.Oars ? 0f : 120f;
        var h = new Handled(ship, wind, By.Sail, from);
        h.Run(ship ? 80f : 30f, from);
        h.Now(to);
        var start = h.Going;
        float t = 0f, round = -1f;
        var end = to == By.Lying ? Settled(ship, wind, By.Lying, from) : Vector2.zero;
        float first = Mathf.Abs(Mathf.DeltaAngle(h.Heading, want));
        while (t < 120f)
        {
            h.Tick(want);
            t += Handled.Dt;
            if (to == By.Lying)
            {
                if ((h.Going - end).magnitude < Gone * (start - end).magnitude) return (0f, t);
            }
            else if (round < 0f && Mathf.Abs(Mathf.DeltaAngle(h.Heading, want)) < Round) return ((first - Round) / t, -1f);
        }
        return to == By.Lying ? (0f, t) : ((first - Mathf.Abs(Mathf.DeltaAngle(h.Heading, want))) / t, -1f);
    }

    public static Dictionary<(bool ship, float wind), Ability> Measured(string kept, float[] winds)
    {
        var all = new Dictionary<(bool, float), Ability>();
        foreach (bool ship in new[] { false, true })
            foreach (float wind in winds) all[(ship, wind)] = new Ability();
        if (!File.Exists(kept)) File.WriteAllLines(kept, Rows(winds));
        foreach (var line in File.ReadAllLines(kept))
        {
            var w = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var a = all[(w[0] == "ship", N(w[1]))];
            int by = (int)Enum.Parse<By>(w[2]);
            if (w[3] == "turns") { a.turns[by] = N(w[4]); a.gathers[by] = N(w[5]); }
            else a.made[by][Array.IndexOf(Offs, N(w[3]))] = new Vector2(N(w[4]), N(w[5]));
        }
        foreach (var a in all.Values)
        {
            a.gathers[(int)By.Sail] = a.gathers[(int)By.Oars] = a.gathers[(int)By.Lying];
            float lies = a.made[(int)By.Lying][3].y;
            for (int k = 0; k < Offs.Length; k++) a.made[(int)By.Lying][k] = new Vector2(0f, lies);
        }
        return all;
    }

    static float N(string s) => float.Parse(s, CultureInfo.InvariantCulture);

    static string[] Rows(float[] winds)
    {
        var jobs = new List<Func<string>>();
        foreach (bool ship in new[] { true, false })
            foreach (float wind in winds)
                foreach (By by in Enum.GetValues<By>())
                {
                    string name = FormattableString.Invariant($"{(ship ? "ship" : "raft")} {wind:0.0} {by}");
                    jobs.Add(() => { var (t, g) = Changed(ship, wind, by); return FormattableString.Invariant($"{name} turns {t:0.00} {g:0.0}"); });
                    foreach (float off in by == By.Lying ? new[] { 0f, 90f, 180f } : Offs)
                        jobs.Add(() => { var v = Settled(ship, wind, by, off); return FormattableString.Invariant($"{name} {off:0} {v.x:0.00} {v.y:0.00}"); });
                }
        var rows = new string[jobs.Count];
        Parallel.ForEach(System.Collections.Concurrent.Partitioner.Create(0, jobs.Count, 1), new ParallelOptions { MaxDegreeOfParallelism = 4 }, r => rows[r.Item1] = jobs[r.Item1]());
        return rows;
    }
}
