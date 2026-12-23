using System.Collections.Generic;
using UnityEngine;

// What is heard of the legends, where and at which moment of the world's clock (K43, K45): the hush as the birds fall silent, the rush as the shadow comes nearest the ears, one bird before all the rest; a drip where the unicorn drank, a few times while the rings are there, and once in the night a breath, far on along its way.
public static class LegendHeard
{
    public struct Heard
    {
        public string name;
        public double moment;
        public Vector2 at;
        public float volume, near, far;
    }

    public const float RushPeak = 3.4f, RushWithin = 260f, HushReach = 900f, BreathOn = 60f;

    public static double Nearest(RocPassing p, Vector2 ear) => p.over + Vector2.Dot(ear - p.overAt, p.way) / p.speed;

    public static IEnumerable<Heard> Of(RocPassing p, RocIsland roc, Vector2 ear)
    {
        yield return new Heard { name = "Legend: hush", moment = p.silent, at = roc.top, volume = 0.9f, near = 160f, far = HushReach };
        double nearest = Nearest(p, ear);
        var at = p.CentreAtSea(nearest);
        float off = (at - ear).magnitude;
        if (off < RushWithin && nearest > p.begins && nearest < p.ends)
            yield return new Heard { name = "Legend: rush", moment = nearest - RushPeak, at = Vector2.Lerp(ear, at, 0.5f), volume = 0.95f * Mathf.InverseLerp(RushWithin, 60f, off), near = 60f, far = 400f };
        yield return new Heard { name = "Legend: first bird", moment = p.rises - LegendSettings.Default.firstBirdBefore, at = roc.top, volume = 0.75f, near = 60f, far = HushReach };
    }

    public static IEnumerable<Heard> Of(HoofTrack track, Vector2 ear, float pace)
    {
        var drank = track.trail.At(track.drinksAt);
        double drink = track.begins + track.drinksAt / pace;
        for (int k = 1; k <= 9; k++)
            yield return new Heard { name = "Legend: drip", moment = drink + 4.0 + 11.0 * k + 23.0 * Seeded.Unit((int)track.night, k, 1635), at = drank, volume = 0.3f, near = 2f, far = 40f };
        yield return new Heard { name = "Legend: breath", moment = track.layFrom + BreathOn, at = track.trail.At(track.trail.length), volume = 0.4f, near = 12f, far = 260f };
    }
}
