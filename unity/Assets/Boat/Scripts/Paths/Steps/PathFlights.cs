using System;
using System.Collections.Generic;
using UnityEngine;

// Where a path that is there already gets steps (704): the parts of it that climb more than a foot likes to slide on, cut into flights of a few metres with a bare landing between, never in a sharp turn (a hairpin is a landing by itself) nor where whoever asks says the ground is not free. Each flight is a short path of its own, ready for StepsLaid. No dice: its cuts are a fixed hash of the path's seed.
public struct PathFlight
{
    public WornPath path;
    public Vector2 middle;
    public float from, to, climbs;
    public int up;
}

public static class PathFlights
{
    public const float Every = 0.5f, Steep = 0.21f, Sheer = 0.95f, LeastClimb = 0.55f, Shortest = 1.6f, LongestLeast = 6f, LongestMost = 13f, LandingLeast = 1.6f, LandingMost = 3.4f, TurnsWithin = 1.2f, SharpFrom = 0.86f, LedIn = 1.8f;
    const int Salt = 7040;

    public static List<PathFlight> Of(WornPath path, Func<Vector2, float> ground, Func<Vector2, bool> free)
    {
        var flights = new List<PathFlight>();
        if (path.Area || path.line.Count < 2) return flights;
        var line = StepsWay.Evenly(path.line, Every);
        var up = new int[line.Count];
        for (int i = 0; i < line.Count; i++) up[i] = Climbs(line, i, ground, free);
        for (int i = 0; i < line.Count; i++)
        {
            if (up[i] == 0) continue;
            float longest = Mathf.Lerp(LongestLeast, LongestMost, Seeded.Unit(path.seed + Salt, i, 1)) / Every;
            int to = i;
            while (to + 1 < line.Count && up[to + 1] == up[i] && to + 1 - i <= longest) to++;
            bool cut = to + 1 < line.Count && up[to + 1] == up[i];
            Laid(path, line, i, to, up[i], ground, flights);
            i = cut ? to + Mathf.CeilToInt(Mathf.Lerp(LandingLeast, LandingMost, Seeded.Unit(path.seed + Salt, i, 2)) / Every) : to;
        }
        return flights;
    }

    static int Climbs(List<Vector2> line, int i, Func<Vector2, float> ground, Func<Vector2, bool> free)
    {
        int a = Mathf.Max(i - 1, 0), b = Mathf.Min(i + 1, line.Count - 1), turn = Mathf.CeilToInt(TurnsWithin / Every), c = Mathf.Max(i - turn, 0), d = Mathf.Min(i + turn, line.Count - 1);
        float slope = (ground(line[b]) - ground(line[a])) / Mathf.Max((line[b] - line[a]).magnitude, 1e-3f);
        if (Mathf.Abs(slope) < Steep || Mathf.Abs(slope) > Sheer || !free(line[i])) return 0;
        if (c < i && d > i && Vector2.Dot((line[i] - line[c]).normalized, (line[d] - line[i]).normalized) < SharpFrom) return 0;
        return slope > 0f ? 1 : -1;
    }

    static void Laid(WornPath path, List<Vector2> line, int from, int to, int up, Func<Vector2, float> ground, List<PathFlight> into)
    {
        float climbs = Mathf.Abs(ground(line[to]) - ground(line[from]));
        if (climbs < LeastClimb || (to - from) * Every < Shortest) return;
        int led = Mathf.CeilToInt(LedIn / Every), a = Mathf.Max(from - led, 0), b = Mathf.Min(to + led, line.Count - 1);
        var own = new WornPath { wear = path.wear, ground = path.ground, seed = path.seed + from * 17, maker = path.maker };
        for (int i = a; i <= b; i++)
        {
            own.line.Add(line[i]);
            path.From(line[i], out float wide);
            own.halfWide.Add(wide);
        }
        into.Add(new PathFlight { path = own, middle = line[(from + to) / 2], from = from * Every, to = to * Every, climbs = climbs, up = up });
    }
}
