using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

// A raft's passage behind an island by the table (#1183): the core's measured speeds off the wind (C70's), in the wind as it is at each place and moment, the wind shadow in it or not, under sail alone or with whichever of the sail and the oars is the faster; seconds for the way and what the wind was along it. The raft's own physics (RaftTrial) take a tenth of the time they tell, too long for an hour's sailing.
public static class RaftWay
{
    public const float Step = 5f, Oars = 2.86f * Passage.MetresAKnot, OarsAtOne = 2.51f * Passage.MetresAKnot, OarsAtTwo = 1.71f * Passage.MetresAKnot, OarsAtThree = 1.45f * Passage.MetresAKnot;
    static readonly float[] Levels = { 1f, 2f, 3f }, OarsBy = { Oars, OarsAtOne, OarsAtTwo, OarsAtThree, 0f };
    static readonly Lazy<Func<float, float, float>> sails = new(Read);

    static Func<float, float, float> Read()
    {
        var offs = QuickRun.ReachOffs;
        var all = File.ReadAllLines(Path.Combine(IslandsKeptInTheCore.Root(), "docs", "design", "studies", "C70", "speeds-seed1.txt")).Select(l => float.Parse(l) * Passage.MetresAKnot).ToArray();
        var rows = Enumerable.Range(0, Levels.Length).Select(l => all.Skip(l * offs.Length).Take(offs.Length).ToArray()).ToArray();
        return PassageStudy.MadeGoodTabled((level, off) =>
        {
            if (level < Levels[0]) return Passage.Between(offs, rows[0], off) * Mathf.Max(0f, level);
            for (int l = 1; l < Levels.Length; l++)
                if (level <= Levels[l]) return Mathf.Lerp(Passage.Between(offs, rows[l - 1], off), Passage.Between(offs, rows[l], off), level - Levels[l - 1]);
            return Passage.Between(offs, rows[^1], off);
        });
    }

    public static float Speed(Vector2 wind, Vector2 heading, bool oars)
    {
        float level = WeatherCells.Strength(wind.magnitude), sailed = sails.Value(level, Vector2.Angle(heading, -wind));
        int l = Mathf.Min((int)Mathf.Max(0f, level), OarsBy.Length - 2);
        return oars ? Mathf.Max(sailed, Mathf.Lerp(OarsBy[l], OarsBy[l + 1], level - l)) : sailed;
    }

    public struct Moment
    {
        public float t, wind, turn, speed, share, waves;
        public Vector2 at;
    }

    public static (float seconds, List<Moment> log) Go(IReadOnlyList<Vector2> points, SeaWeather w, WindShadow shadow, bool oars, double clock = 1000.0, float most = 14400f)
    {
        var gusts = new WindGusts();
        var log = new List<Moment>();
        var at = points[0];
        float t = 0f;
        for (int leg = 1; leg < points.Count; leg++)
            while ((points[leg] - at).magnitude > 1f && t < most)
            {
                gusts.Set(1, clock + t);
                float open = gusts.At(new Vector3(at.x, 0f, at.y), w.gusts), share = 1f, turn = 0f, waves = 1f;
                var wind = w.Wind * open;
                if (shadow != null)
                {
                    shadow.Blow(w.windToward, w.windStrength, 1f, clock + t);
                    wind = shadow.Wind(w.Wind, open, at);
                    (share, turn, _) = shadow.At(at);
                    waves = shadow.Waves(at);
                }
                var to = points[leg] - at;
                float speed = Mathf.Max(Speed(new Vector2(wind.x, wind.z), to.normalized, oars), 0.02f), step = Mathf.Min(Step, to.magnitude / speed);
                log.Add(new Moment { t = t, at = at, wind = wind.magnitude, turn = turn, speed = speed, share = share, waves = waves });
                at += to.normalized * (speed * step);
                t += step;
            }
        return (t, log);
    }
}
