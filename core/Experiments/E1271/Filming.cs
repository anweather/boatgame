// Is the alarm really in the films asked of the game? Reads tools/views/near/e1271-alarm-flock-views.txt as the game reads it and says, for each film, when in it the hawk stoops, how many of the roost go up, what the eye stands on and how much of the flock and the hawk its picture holds, flown as today and on the one lap.
using System;
using System.Globalization;
using System.IO;
using UnityEngine;

public static class Filming
{
    public const string File = "tools/views/near/e1271-alarm-flock-views.txt";
    public const float Wide = 16f / 9f, FlockWithin = 110f;

    public static void Say(Action<string> say)
    {
        var c = Program.Terns();
        say($"the hawk of the {c.count} terns at {c.roost.x:0.0},{c.roost.y:0.0},{c.roost.z:0.0} stoops each time the world's clock is a whole number of {c.hunter.Hunt:0.0000} s");
        foreach (var v in ViewList.Parse(System.IO.File.ReadAllText(File)))
        {
            double from = v.clock.Value * 3600.0;
            int which = (int)Math.Ceiling(from / c.hunter.Hunt);
            double stoop = Program.Stoop(c, which);
            var at = v.place.Split(':')[1].Split(',');
            var eye = new Vector3(Number(at[0]), Number(at[1]), Number(at[2]));
            float ground = c.island.Height(new Vector2(eye.x, eye.z));
            say($"{v.name}: {v.film:0} s at {v.hour} h from {from:0.00} s, stoop {which} {stoop - from:0.0} s into it, {Facts.Up(c, v.hour, stoop + 5.0)} birds up; the eye {eye.y - Mathf.Max(ground, 0f):0.0} m over {(ground > 0f ? $"ground {ground:0.0} m high" : $"the sea, {-ground:0} m deep")}, {(eye - c.roost).magnitude:0} m from the roost");
            say($"  in its picture (-1 to 1 each way): today {Seen(c, Steered.Today, v, eye, stoop, from)}; on the one lap {Seen(c, Steered.OneLap, v, eye, stoop, from)}");
        }
    }

    static float Number(string s) => float.Parse(s, CultureInfo.InvariantCulture);

    static string Seen(Colony c, Steered steered, ViewSpec v, Vector3 eye, double stoop, double from)
    {
        var r = new Roost(c, steered) { catches = false, heldAt = v.hour };
        float yaw = Number(v.yaw) * Mathf.Deg2Rad, pitch = v.pitch * Mathf.Deg2Rad, half = Mathf.Tan(v.fov * 0.5f * Mathf.Deg2Rad);
        var ahead = new Vector3(Mathf.Sin(yaw) * Mathf.Cos(pitch), Mathf.Sin(pitch), Mathf.Cos(yaw) * Mathf.Cos(pitch));
        var right = Vector3.Cross(Vector3.up, ahead).normalized;
        var up = Vector3.Cross(ahead, right);
        Vector2 On(Vector3 p)
        {
            var d = p - eye;
            float z = Mathf.Max(Vector3.Dot(d, ahead), 0.1f);
            return new Vector2(Vector3.Dot(d, right) / z / half / Wide, Vector3.Dot(d, up) / z / half);
        }
        bool In(Vector2 p) => Mathf.Abs(p.x) < 1f && Mathf.Abs(p.y) < 1f;
        int birds = 0, held = 0, hawk = 0, frames = 0;
        var least = Vector2.one * 9f;
        var most = Vector2.one * -9f;
        for (double clock = stoop - 20.0; clock < from + v.film.Value; clock += Program.Dt)
        {
            r.Step(clock, Program.Dt);
            if (clock < stoop + 2.0) continue;
            frames++;
            if (In(On(r.hawkAt))) hawk++;
            for (int i = 0; i < c.count; i++)
            {
                if (!r.up[i] || r.plan[i].doing != BirdDoing.Alarmed || (r.at[i] - c.roost).magnitude > FlockWithin) continue;
                var p = On(r.at[i]);
                birds++;
                if (In(p)) held++;
                least = Vector2.Min(least, p);
                most = Vector2.Max(most, p);
            }
        }
        return $"{100f * held / Mathf.Max(birds, 1):0}% of the birds near the roost, from {least.x:0.0} to {most.x:0.0} across and {least.y:0.0} to {most.y:0.0} up, and the hawk {100f * hawk / frames:0}% of the time";
    }
}
