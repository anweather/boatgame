// The .NET build's own part of Breakers: how hard the sea breaks at many places, several at once (brief 671), as many as the processor's vectors hold, each place's sums taken in the same order with the same sine and cosine (SureTrig's), so the same bits as one place at a time (BreakersSideBySideTests). Unity has no such part and takes the places one at a time.
using System;
using System.Numerics;

public static partial class Breakers
{
    const int Iterations = 3;

    static partial void SideBySide(SeaWaves sea, UnityEngine.Vector3[] at, int n, float[] into, float strength, ref bool asked)
    {
        if (n < 2 || sea.windShadow != null || !Vector.IsHardwareAccelerated) return;
        asked = true;
        float fold = FoldAt(strength);
        if (fold <= 0f)
        {
            Array.Clear(into, 0, n);
            return;
        }
        int wide = Vector<float>.Count;
        Span<float> x = stackalloc float[wide], z = stackalloc float[wide];
        for (int from = 0; from < n; from += wide)
        {
            for (int k = 0; k < wide; k++)
            {
                var place = at[Math.Min(from + k, n - 1)];
                x[k] = place.x;
                z[k] = place.z;
            }
            Vector<float> placeX = new(x), placeZ = new(z);
            Rest(sea, placeX, placeZ, out var restX, out var restZ);
            var folds = Jacobian(sea, restX, restZ);
            for (int k = 0; k < wide && from + k < n; k++) into[from + k] = UnityEngine.Mathf.Clamp01((fold - folds[k]) / fold);
        }
    }

    static void Rest(SeaWaves sea, Vector<float> placeX, Vector<float> placeZ, out Vector<float> x0, out Vector<float> z0)
    {
        ReadOnlySpan<SeaWaves.Wave> waves = sea.waves;
        ReadOnlySpan<float> phase = sea.phase;
        (x0, z0) = (placeX, placeZ);
        for (int step = 0; step < Iterations; step++)
        {
            Vector<float> sideX = default, sideZ = default;
            for (int i = 0; i < sea.drawn; i++)
            {
                ref readonly var w = ref waves[i];
                var c = new Vector<float>(w.q * w.a) * SideBySideTrig.Cos(Angle(w, phase[i], x0, z0));
                sideX += new Vector<float>(w.dir.x) * c;
                sideZ += new Vector<float>(w.dir.y) * c;
            }
            x0 = placeX - sideX;
            z0 = placeZ - sideZ;
        }
    }

    static Vector<float> Jacobian(SeaWaves sea, Vector<float> x0, Vector<float> z0)
    {
        ReadOnlySpan<SeaWaves.Wave> waves = sea.waves;
        ReadOnlySpan<float> phase = sea.phase;
        Vector<float> jxx = Vector<float>.One, jxz = default, jzz = Vector<float>.One;
        for (int i = 0; i < sea.drawn; i++)
        {
            ref readonly var w = ref waves[i];
            var fold = new Vector<float>(w.q * w.a * w.k) * SideBySideTrig.Sin(Angle(w, phase[i], x0, z0));
            Vector<float> alongX = fold * new Vector<float>(w.dir.x), dirZ = new(w.dir.y);
            jxx -= alongX * new Vector<float>(w.dir.x);
            jxz -= alongX * dirZ;
            jzz -= fold * dirZ * dirZ;
        }
        return jxx * jzz - jxz * jxz;
    }

    static Vector<float> Angle(in SeaWaves.Wave w, float phase, Vector<float> x, Vector<float> z) =>
        new Vector<float>(w.k) * (new Vector<float>(w.dir.x) * x + new Vector<float>(w.dir.y) * z) - new Vector<float>(phase);
}
