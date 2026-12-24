using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// How a sound comes to the ears round the corners of a cave, in play (the city in the cave and the two ways to it): the cave's open places as points, which of them see each other asked of the rock once; then for where the ears are the shortest open way to every sound that was asked for, how many metres that is, how dull and how much softer its corners and its narrows leave it, and from which side it comes in at last. All of the asking of the rock is done away from the game's own thread, again when the ears have moved; whoever asks meanwhile has the last answer, and for a place never asked before that of the one a step beside it, or nothing. In the hall's own metres.
public sealed class WaysHeard
{
    public readonly struct Point
    {
        public readonly Vector3 at;
        public readonly float sees;
        public readonly int run;

        public Point(Vector3 at, float sees, int run) => (this.at, this.sees, this.run) = (at, sees, run);
    }

    sealed class Told
    {
        public readonly Dictionary<(int x, int y, int z), double[]> of = new();
        public Vector3 ear;
    }

    public const float NarrowSees = 24f, HallSees = 120f, Again = 0.7f, Touch = 0.06f, NarrowUnder = 2.4f, TurnLoses = 0.75f, TurnDulls = 0.16f, FarDulls = 0.0014f, NarrowLoses = 0.006f, DullMost = 0.8f, Ahead = 6f;

    readonly Func<float, float, float, float> open;
    readonly Point[] points;
    readonly List<(int to, float far)>[] joined;
    readonly float[] wide;
    readonly Dictionary<(int x, int y, int z), (Vector3 at, List<(int point, float far)> sees)> sources = new();
    readonly HashSet<(int x, int y, int z)> asked = new();
    readonly List<Vector3> waiting = new();
    Task<Told> telling;
    Told told;

    public int Points => points.Length;

    public WaysHeard(Func<float, float, float, float> open, IEnumerable<Point> places)
    {
        this.open = open;
        points = new List<Point>(places).ToArray();
        joined = new List<(int, float)>[points.Length];
        wide = Array.ConvertAll(points, p => open(p.at.x, p.at.y, p.at.z));
        var found = new List<(int to, float far)>[points.Length];
        LowWork.For(0, points.Length, i =>
        {
            joined[i] = new();
            found[i] = new();
            for (int k = i + 1; k < points.Length; k++)
            {
                float far = Vector3.Distance(points[i].at, points[k].at);
                bool next = points[i].run == points[k].run;
                if (next ? k == i + 1 : far <= Mathf.Min(points[i].sees, points[k].sees) && Sees(points[i].at, points[k].at)) found[i].Add((k, far));
            }
        });
        for (int i = 0; i < points.Length; i++)
            foreach (var (k, far) in found[i])
            {
                joined[i].Add((k, far));
                joined[k].Add((i, far));
            }
    }

    public static IEnumerable<Point> Along(Vector3[] line, float sees, float apart, int run)
    {
        var last = line[0];
        yield return new Point(last, sees, run);
        for (int i = 1; i < line.Length; i++)
        {
            float far = Vector3.Distance(last, line[i]);
            if (far < apart * 0.5f && i + 1 < line.Length) continue;
            int between = Mathf.FloorToInt(far / apart);
            for (int k = 1; k <= between; k++) yield return new Point(Vector3.Lerp(last, line[i], k / (between + 1f)), sees, run);
            last = line[i];
            yield return new Point(last, sees, run);
        }
    }

    bool Sees(Vector3 from, Vector3 to)
    {
        var way = to - from;
        float far = way.magnitude, gone = 0f;
        if (far < Touch) return true;
        way /= far;
        for (int k = 0; k < 300 && gone < far; k++)
        {
            var p = from + way * gone;
            float free = open(p.x, p.y, p.z);
            if (free < Touch) return gone > far - 0.6f;
            gone += Mathf.Max(free * 0.8f, 0.05f);
        }
        return gone >= far;
    }

    static (int x, int y, int z) Key(Vector3 at) => (Mathf.RoundToInt(at.x), Mathf.RoundToInt(at.y), Mathf.RoundToInt(at.z));

    static float Turn(Vector3 a, Vector3 b, Vector3 c) => Mathf.Clamp01((1f - Vector3.Dot((b - a).normalized, (c - b).normalized)) * 0.5f);

    public double[] Comes(Vector3 at)
    {
        var key = Key(at);
        if (asked.Add(key)) waiting.Add(at);
        if (told == null) return null;
        return told.of.TryGetValue(key, out var come) ? come : Beside(key);
    }

    double[] Beside((int x, int y, int z) key)
    {
        for (int x = -1; x <= 1; x++)
            for (int y = -1; y <= 1; y++)
                for (int z = -1; z <= 1; z++)
                    if (told.of.TryGetValue((key.x + x, key.y + y, key.z + z), out var come)) return come;
        return null;
    }

    public void Step(Vector3 ear)
    {
        if (telling != null)
        {
            if (!telling.IsCompleted) return;
            told = telling.Result;
            telling = null;
        }
        if (told != null && waiting.Count == 0 && (told.ear - ear).sqrMagnitude < Again * Again) return;
        var fresh = waiting.ToArray();
        waiting.Clear();
        telling = Task.Run(() => Tell(ear, fresh));
    }

    public void Wait()
    {
        if (telling == null) return;
        told = telling.Result;
        telling = null;
    }

    List<(int point, float far)> Seen(Vector3 at)
    {
        var sees = new List<(int point, float far)>();
        for (int i = 0; i < points.Length; i++)
        {
            float far = Vector3.Distance(at, points[i].at);
            if (far <= points[i].sees && Sees(points[i].at, at)) sees.Add((i, far));
        }
        return sees;
    }

    Told Tell(Vector3 ear, Vector3[] fresh)
    {
        foreach (var at in fresh) sources[Key(at)] = (at, Seen(at));
        int n = points.Length;
        var cost = new float[n];
        var toward = new int[n];
        var done = new bool[n];
        Array.Fill(cost, float.MaxValue);
        Array.Fill(toward, -1);
        foreach (var (i, far) in Seen(ear)) cost[i] = far;
        while (true)
        {
            int at = -1;
            for (int i = 0; i < n; i++) if (!done[i] && cost[i] < float.MaxValue && (at < 0 || cost[i] < cost[at])) at = i;
            if (at < 0) break;
            done[at] = true;
            foreach (var (to, far) in joined[at])
            {
                if (cost[at] + far >= cost[to]) continue;
                (cost[to], toward[to]) = (cost[at] + far, at);
            }
        }
        var whole = new Told { ear = ear };
        foreach (var (key, (at, sees)) in sources)
        {
            if (Vector3.Distance(at, ear) < HallSees && Sees(ear, at))
            {
                whole.of[key] = Come(ear, at, Vector3.Distance(at, ear), 0f, 0f, at);
                continue;
            }
            int first = -1;
            float least = float.MaxValue;
            foreach (var (point, far) in sees)
                if (cost[point] < float.MaxValue && cost[point] + far < least) (least, first) = (cost[point] + far, point);
            if (first >= 0) whole.of[key] = Round(ear, at, first, least, toward);
        }
        return whole;
    }

    double[] Round(Vector3 ear, Vector3 at, int first, float metres, int[] toward)
    {
        float turned = 0f, narrow = 0f;
        var before = at;
        int here = first;
        while (true)
        {
            int after = toward[here];
            var next = after < 0 ? ear : points[after].at;
            turned += Turn(before, points[here].at, next);
            if (wide[here] < NarrowUnder) narrow += Vector3.Distance(points[here].at, next) * (1f - wide[here] / NarrowUnder);
            if (after < 0) return Come(ear, points[here].at, metres, turned, narrow, points[here].at);
            (before, here) = (points[here].at, after);
        }
    }

    static double[] Come(Vector3 ear, Vector3 from, float metres, float turned, float narrow, Vector3 corner)
    {
        var way = corner - ear;
        float far = way.magnitude;
        var at = far > 0.3f && turned > 0f ? ear + way / far * Mathf.Max(far, Ahead) : from;
        return new double[] { metres, Mathf.Min(DullMost, TurnDulls * turned + FarDulls * metres), Mathf.Exp(-TurnLoses * turned - NarrowLoses * narrow), at.x, at.y, at.z };
    }
}
