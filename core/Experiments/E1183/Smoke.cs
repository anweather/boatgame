using System;
using System.Collections.Generic;
using UnityEngine;

// The home village's cooking smoke for #1183's pictures: the game's own puffs (VillageFires: how they rise, drift and spread, carried by the wind at the fire) as places and sizes in the world at one moment, one line a puff, oldest first, for docs/research/experiments/1183-lee-of-a-high-island/smoke.py to lay over a bench picture.
public static class Smoke
{
    const float Lasts = 30f, Rise = 3f, APerSecond = 6.5f, Spreads = 10f, Carried = 0.8f, CarriedMost = 7f;
    static readonly (float at, float v)[] Rising = { (0f, 1f), (0.1f, 0.75f), (0.3f, 0.35f), (1f, 0.12f) }, Drifting = { (0f, 0.08f), (0.12f, 0.35f), (0.35f, 0.85f), (1f, 1f) };

    static float On((float at, float v)[] curve, float t)
    {
        for (int i = 1; i < curve.Length; i++)
            if (t <= curve[i].at) return Mathf.Lerp(curve[i - 1].v, curve[i].v, (t - curve[i - 1].at) / (curve[i].at - curve[i - 1].at));
        return curve[^1].v;
    }

    public static void Say(SeaRound sea, float toward, float level, double now, bool lee)
    {
        var way = IslandPlan.Compass(toward);
        var w = RaftTrial.Blowing(level, way);
        var shadow = sea.Near(sea.home.centre);
        shadow.Blow(way, level, 1f, now);
        var gusts = new WindGusts();
        gusts.Set(1, now);
        foreach (var fire in new[] { sea.home.village, sea.home.village + new Vector2(22f, 14f) })
        {
            var at = new Vector3(fire.x, 6f, fire.y);
            float open = gusts.At(at, w.gusts);
            var wind = Vector3.ClampMagnitude((lee ? shadow.Wind(w.Wind, open, fire) : w.Wind * open) * Carried, CarriedMost);
            for (int i = (int)(Lasts * APerSecond) - 1; i >= 0; i--)
            {
                float age = i / APerSecond;
                var p = at;
                for (float t = 0f; t < age; t += 0.1f) p += (wind * On(Drifting, t / Lasts) + Vector3.up * (Rise * On(Rising, t / Lasts))) * 0.1f;
                float stir = 0.15f * age;
                p += new Vector3(Seeded.Unit(i, 1) - 0.5f, 0.5f * (Seeded.Unit(i, 2) - 0.5f), Seeded.Unit(i, 3) - 0.5f) * stir;
                Console.WriteLine($"{p.x:0.00} {p.y:0.00} {p.z:0.00} {Mathf.Lerp(1f, Spreads, age / Lasts):0.00} {age / Lasts:0.000}");
            }
        }
    }
}
