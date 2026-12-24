// The wall of fog as the sky looks for it each frame while a bank is about (Sky.FogWall): two ways of sixteen steps from the eye, each asked whether its fog is planned and how thick it is, over nine days at home's dock and four places at sea; the sum says whether a mend has moved a single answer.
using System;
using System.Collections.Generic;
using UnityEngine;

public static class FogAbout
{
    static readonly float[] Steps = { 80f, 160f, 250f, 350f, 470f, 600f, 750f, 900f, 1050f, 1200f, 1500f, 1900f, 2400f, 3000f, 3700f, Fog.BankSeenFrom };

    public static void Time(Timed timed)
    {
        const int Seed = 1;
        var pace = PaceSettings.Default;
        var dock = IslandPlan.Home(Seed).DockHead;
        var moments = new List<(Vector2 at, double when)>();
        int looked = 0;
        foreach (var at in new[] { dock, dock + new Vector2(9000f, 2000f), dock + new Vector2(-14000f, 7000f), dock + new Vector2(3000f, -21000f), dock + new Vector2(30000f, 16000f) })
            for (int k = 0; k < 40; k++, looked++)
            {
                double when = pace.DaySeconds * (1.0 + 8.0 * k / 40.0);
                var here = Fog.At(Seed, at, when, pace);
                if (here.fog < 0.5f && (here.haze > 0f || Fog.Coming(Seed, at, when, pace, Fog.BankSeenFrom))) moments.Add((at, when));
            }
        Console.WriteLine($"fog about at {moments.Count} of {looked} moments");
        ulong sum = 17;
        void Look(int k, bool summed)
        {
            var (at, when) = moments[k % moments.Count];
            for (int w = 0; w < 2; w++)
            {
                float a = (k * 2 + w) % 32 * Mathf.PI / 16f;
                var way = new Vector2(Mathf.Sin(a), Mathf.Cos(a));
                foreach (float s in Steps)
                {
                    if (!Fog.Known(Seed, at + way * s, when, pace, 0f)) Fog.PlanAround(Seed, at + way * s, when, pace, 0f);
                    float f = Ask(Seed, at + way * s, when, pace);
                    if (summed) sum = unchecked((sum ^ (uint)BitConverter.SingleToInt32Bits(f)) * 1099511628211UL);
                    if (f >= 0.5f) break;
                }
            }
        }
        for (int k = 0; k < moments.Count * 16; k++) Look(k, true);
        Console.WriteLine($"the fog there sums to {sum:x}");
        timed.Row("the wall of fog looked for, a bank about", 1, k => Look(k % (moments.Count * 16), false));
        timed.Row("the wind at a place, with its fog and calms", 1, k => Timed.Kept = Fog.At(Seed, dock, pace.DaySeconds * 2.0 + k % 1000 * 0.016, pace).ease);
    }

    static float Ask(int seed, Vector2 at, double when, in PaceSettings pace) => Fog.AtKnown(seed, at, when, pace, 0f).fog;
}
