// One alarm kept as shots: where every bird and the hawk are, how each flies and how it leans, a shot a thirtieth of a second.
using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class Shot
{
    public float s, alarm;
    public Vector3[] at, going, push;
    public bool[] sits, up;
    public Vector3 hawk, hawkGoing;
}

public static class Film
{
    public const int Every = 2;

    public static List<Shot> Of(Roost r, double stoop, float from, float to)
    {
        var shots = new List<Shot>();
        var was = new Vector3[r.Count];
        int steps = (int)Math.Round((to - from) / Program.Dt);
        for (int k = 0; k < steps; k++)
        {
            float s = from + k * Program.Dt;
            Array.Copy(r.going, was, was.Length);
            r.Step(stoop + s, Program.Dt);
            if (k % Every != 0) continue;
            var push = new Vector3[r.Count];
            for (int i = 0; i < r.Count; i++) push[i] = (r.going[i] - was[i]) * (1f / Program.Dt);
            shots.Add(new Shot
            {
                s = s,
                alarm = r.alarm,
                at = (Vector3[])r.at.Clone(),
                going = (Vector3[])r.going.Clone(),
                push = push,
                sits = (bool[])r.sits.Clone(),
                up = (bool[])r.up.Clone(),
                hawk = r.hawkAt,
                hawkGoing = r.hawkGoing,
            });
        }
        return shots;
    }
}
