using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

// The boat's own way after a mate goes over (#1687), sailed on the game's whole boat and kept in paths.txt, a row a run: under sail at her course till she is turned back, then by oars or by sail for where they fell, or let lie with the sail down; where she is every four seconds for five minutes, from where they fell, the wind blowing toward +y.
public sealed record Run(bool ship, float wind, By back, float after, float off);

public static class Paths
{
    public const float Every = 4f, For = 300f, Loses = 1.1f, Keeps = 1.15f, Quiet = 0.6f;
    public static readonly float[] Winds = { 2f, 3f, 4f }, Afters = { 2f, 5f, 10f, 20f }, Courses = { 70f, 90f, 110f, 130f, 150f, 170f };

    public static float Beside(bool ship) => ship ? BoatDesign.Ship.beam * 0.5f + 1f : 2.5f;

    static IEnumerable<Run> Runs()
    {
        foreach (float wind in Winds)
            foreach (bool ship in new[] { true, false })
                foreach (float off in Courses)
                {
                    foreach (float after in Afters) yield return new Run(ship, wind, By.Oars, after, off);
                    if (off is not (90f or 130f or 170f)) continue;
                    yield return new Run(ship, wind, By.Sail, 5f, off);
                    yield return new Run(ship, wind, By.Lying, 5f, off);
                }
    }

    static string Key(Run r) => FormattableString.Invariant($"{(r.ship ? "ship" : "raft")} {r.wind:0} {r.back} {r.after:0} {r.off:0}");

    public static Dictionary<Run, Vector2[]> Sailed(string file, Dictionary<(bool ship, float wind), Ability> able)
    {
        var kept = new Dictionary<string, Vector2[]>();
        if (File.Exists(file))
            foreach (var line in File.ReadAllLines(file))
            {
                int at = line.IndexOf(':');
                var n = line[(at + 1)..].Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(s => float.Parse(s, CultureInfo.InvariantCulture)).ToArray();
                kept[line[..at]] = Enumerable.Range(0, n.Length / 2).Select(i => new Vector2(n[2 * i], n[2 * i + 1])).ToArray();
            }
        var left = Runs().Where(r => !kept.ContainsKey(Key(r))).ToArray();
        var one = new object();
        int done = 0;
        if (left.Length > 0) Parallel.ForEach(Partitioner.Create(0, left.Length, 1), new ParallelOptions { MaxDegreeOfParallelism = 4 }, k =>
        {
            var r = left[k.Item1];
            var path = Sail(r, able[(r.ship, r.wind)]);
            lock (one)
            {
                kept[Key(r)] = path;
                File.AppendAllText(file, Key(r) + ":" + string.Concat(path.Select(p => FormattableString.Invariant($" {p.x:0.0} {p.y:0.0}"))) + "\n");
                Console.WriteLine($"{++done} of {left.Length}");
            }
        });
        if (left.Length > 0) File.WriteAllLines(file, File.ReadAllLines(file).OrderBy(l => l, StringComparer.Ordinal));
        return Runs().ToDictionary(r => r, r => kept[Key(r)]);
    }

    static Vector2[] Sail(Run r, Ability a)
    {
        var h = new Handled(r.ship, r.wind, By.Sail, r.off);
        h.Run(r.ship ? 80f : 30f, r.off);
        var fell = h.At;
        var by = By.Sail;
        float want = r.off, next = r.after;
        var path = new List<Vector2>();
        for (int i = 0; path.Count <= Mathf.RoundToInt(For / Every); i++)
        {
            float t = i * Handled.Dt;
            if (t >= path.Count * Every - 1e-3f) path.Add(h.At - fell);
            if (t >= next)
            {
                next = t + 0.25f;
                var to = fell - h.At;
                var now = Wanted(a, r.back, by, to, h.Going);
                if (now != by) h.Now(by = now);
                if (by != By.Lying) want = Course(a, by, want, to);
            }
            h.Tick(want);
        }
        return path.ToArray();
    }

    static By Wanted(Ability a, By back, By now, Vector2 to, Vector2 going)
    {
        var lying = a.Made(By.Lying, 90f);
        if (back == By.Lying) return By.Lying;
        if (lying.magnitude > Loses) return back;
        float d = to.magnitude, closing = Vector2.Dot(going - lying, to / Mathf.Max(d, 0.1f));
        if (now == By.Lying && d < 25f && closing > 0f) return By.Lying;
        return closing > 0f && d < Mathf.Max(closing * a.gathers[(int)By.Lying] * Quiet, 8f) ? By.Lying : back;
    }

    static float Course(Ability a, By by, float now, Vector2 to)
    {
        var way = to.normalized;
        float best = Vector2.Dot(a.Made(by, now), way), at = now;
        best = best > 0f ? best * Keeps : best + 0.1f;
        for (float off = -180f; off < 180f; off += 10f)
        {
            float v = Vector2.Dot(a.Made(by, off), way);
            if (v <= best) continue;
            best = v;
            at = off;
        }
        return at;
    }
}
