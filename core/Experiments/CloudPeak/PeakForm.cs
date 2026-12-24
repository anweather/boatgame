// The shape of the mountain the game holds, in numbers one can hold against real ones: how wide it is at each height as seen from the south south west, how far its land reaches, and its heights every ten metres as floats in a file for a picture: cloud-peak form <file>.
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public static class PeakForm
{
    const float Out = 3000f, Step = 10f;

    public static void Write(string file)
    {
        var mountain = new PeakMountain();
        int n = (int)(2f * Out / Step) + 1;
        var high = new float[n * n];
        Vector2 At(int i, int j) => new Vector2(i * Step - Out, j * Step - Out) + Vector2.one * 110f;
        Parallel.For(0, n, j =>
        {
            for (int i = 0; i < n; i++) high[j * n + i] = mountain.Height(At(i, j).x, At(i, j).y) - PeakMountain.Sea;
        });
        PeakDrawn.Raw(file, high);
        foreach (float from in new[] { 200f, 290f })
        {
            var right = new Vector2(-Mathf.Cos(from * Mathf.Deg2Rad), Mathf.Sin(from * Mathf.Deg2Rad));
            var said = new List<string>();
            foreach (float level in new[] { 1f, 500f, 1000f, 1500f, 1900f, 2300f, 2700f })
            {
                float lo = float.MaxValue, hi = float.MinValue;
                for (int j = 0; j < n; j++)
                    for (int i = 0; i < n; i++)
                        if (high[j * n + i] >= level) (lo, hi) = (Mathf.Min(lo, Vector2.Dot(At(i, j), right)), Mathf.Max(hi, Vector2.Dot(At(i, j), right)));
                said.Add($"{level:0} m: {hi - lo:0}");
            }
            Console.WriteLine($"seen from {from:0}: {string.Join(", ", said)}");
        }
        float reach = 0f, top = 0f, wet = float.MinValue;
        for (int k = 0; k < high.Length; k++)
        {
            var at = At(k % n, k / n);
            if (high[k] > 0f) reach = Mathf.Max(reach, (at - PeakMountain.Middle).magnitude);
            top = Mathf.Max(top, high[k]);
            if (Mathf.Max(Mathf.Abs(at.x - 110f), Mathf.Abs(at.y - 110f)) > 2890f) wet = Mathf.Max(wet, high[k]);
        }
        Console.WriteLine($"top {top:0} m, land within {reach:0} m of its middle, the square's edge at {wet:0.0} m");
    }
}
