// A hull's fins pushed by the water with the sea asked once for all their feet, and not at all for those the water does not run past.
using System;
using UnityEngine;

public sealed class FinsAtOnce
{
    readonly Fin[] fins;
    readonly Vector3[] feet;
    readonly float[] sea;

    public FinsAtOnce(Fin[] fins)
    {
        this.fins = fins;
        feet = new Vector3[fins.Length];
        sea = new float[fins.Length];
    }

    public void Apply(IBody body, Vector3 water, Action<Vector3[], int, float[]> seaHeightsAt)
    {
        int n = 0;
        foreach (var f in fins)
        {
            if (!f.Works(body, water)) continue;
            feet[n] = f.Foot(body);
            n++;
        }
        if (n == 0) return;
        seaHeightsAt(feet, n, sea);
        n = 0;
        foreach (var f in fins)
        {
            if (!f.Works(body, water)) continue;
            f.Push(body, water, f.WetShare(body, sea[n]));
            n++;
        }
    }
}
