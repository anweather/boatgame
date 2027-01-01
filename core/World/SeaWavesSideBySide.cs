// The .NET build's own part of SeaWaves: SampleMany's places worked out several at once, as many as the processor's vectors hold, each place's sums taken in the same order with the same sine and cosine (SureTrig's), so the same bits as one place at a time (SeaSampleManyTests); the long tests of the ship and the boats are mostly this sum. Unity has no such part and takes the places one at a time.
using System;
using System.Numerics;
using System.Runtime.CompilerServices;

public sealed partial class SeaWaves
{
    partial void SampleSideBySide(UnityEngine.Vector3[] places, int n, float[] height, UnityEngine.Vector3[] velocity, float level, ref bool sampled)
    {
        if (n == 0 || bend != null || storms != null || windShadow != null || !Vector.IsHardwareAccelerated) return;
        float seam = SeamShare(atX + places[0].x);
        for (int p = 0; p < n; p++)
        {
            float here = SeamShare(atX + places[p].x);
            if (here > 0f && here < 1f || here != seam) return;
        }
        sampled = true;
        var waves = new ReadOnlySpan<FlatWave>(flat, 0, count);
        var phase = new ReadOnlySpan<float>(seam <= 0f ? phaseHere : phaseAcross, 0, count);
        if (SixteenAtOnce && n > Vector<float>.Count)
        {
            SampleSixteen(places, n, height, velocity, level, waves, phase);
            return;
        }
        int wide = Vector<float>.Count;
        Span<float> x = stackalloc float[wide], z = stackalloc float[wide];
        for (int from = 0; from < n; from += wide)
        {
            for (int k = 0; k < wide; k++)
            {
                var place = places[Math.Min(from + k, n - 1)];
                x[k] = place.x;
                z[k] = place.z;
            }
            Vector<float> placeX = new(x), placeZ = new(z), x0 = placeX, z0 = placeZ;
            for (int step = 0; step < 4; step++)
            {
                SidesOf(waves, phase, x0, z0, out var sideX, out var sideZ);
                x0 = placeX - sideX;
                z0 = placeZ - sideZ;
            }
            HeightsOf(waves, phase, x0, z0, out var up, out var toX, out var toY, out var toZ);
            if (drifts) FlowsOf(waves, phase, placeX, placeZ, out toX, out toZ);
            for (int k = 0; k < wide && from + k < n; k++)
            {
                height[from + k] = level + up[k];
                velocity[from + k] = new UnityEngine.Vector3(toX[k], toY[k], toZ[k]);
            }
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void SidesOf(ReadOnlySpan<FlatWave> waves, ReadOnlySpan<float> phase, Vector<float> x, Vector<float> z, out Vector<float> sideX, out Vector<float> sideZ)
    {
        Vector<float> sumX = default, sumZ = default;
        for (int i = 0; i < waves.Length && i < phase.Length; i++)
        {
            ref readonly var w = ref waves[i];
            var c = SideBySideTrig.Cos(Angle(w, phase[i], x, z));
            sumX += new Vector<float>(w.sideX) * c;
            sumZ += new Vector<float>(w.sideZ) * c;
        }
        sideX = sumX;
        sideZ = sumZ;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void HeightsOf(ReadOnlySpan<FlatWave> waves, ReadOnlySpan<float> phase, Vector<float> x, Vector<float> z, out Vector<float> up, out Vector<float> toX, out Vector<float> toY, out Vector<float> toZ)
    {
        Vector<float> sumUp = default, sumX = default, sumY = default, sumZ = default;
        for (int i = 0; i < waves.Length && i < phase.Length; i++)
        {
            ref readonly var w = ref waves[i];
            SideBySideTrig.Both(Angle(w, phase[i], x, z), out var s, out var c);
            sumUp += new Vector<float>(w.up) * s;
            sumX += new Vector<float>(w.flowX) * s;
            sumZ += new Vector<float>(w.flowZ) * s;
            sumY -= new Vector<float>(w.flowDown) * c;
        }
        up = sumUp;
        toX = sumX;
        toY = sumY;
        toZ = sumZ;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void FlowsOf(ReadOnlySpan<FlatWave> waves, ReadOnlySpan<float> phase, Vector<float> x, Vector<float> z, out Vector<float> toX, out Vector<float> toZ)
    {
        Vector<float> sumX = default, sumZ = default;
        for (int i = 0; i < waves.Length && i < phase.Length; i++)
        {
            ref readonly var w = ref waves[i];
            var s = SideBySideTrig.Sin(Angle(w, phase[i], x, z)) + new Vector<float>(StokesShare * w.up * w.k);
            sumX += new Vector<float>(w.flowX) * s;
            sumZ += new Vector<float>(w.flowZ) * s;
        }
        toX = sumX;
        toZ = sumZ;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static Vector<float> Angle(in FlatWave w, float phase, Vector<float> x, Vector<float> z) =>
        new Vector<float>(w.k) * (new Vector<float>(w.dirX) * x + new Vector<float>(w.dirZ) * z) - new Vector<float>(phase);
}

public static class SideBySideTrig
{
    const double TwoOverPi = 6.36619772367581382433e-01, Pio2A = 1.57079632673412561417e+00, Pio2B = 6.07710050630396597660e-11, Pio2C = 2.02226624871116645580e-21;
    const double Doubt = 2.8421709430404007e-14, Rounder = 6755399441055744.0;
    const double S1 = -1.66666666666666324348e-01, S2 = 8.33333333332248946124e-03, S3 = -1.98412698298579493134e-04, S4 = 2.75573137070700676789e-06, S5 = -2.50507602534068634195e-08, S6 = 1.58969099521155010221e-10;
    const double C1 = 4.16666666666666019037e-02, C2 = -1.38888888888741095749e-03, C3 = 2.48015872894767294178e-05, C4 = -2.75573143513906633035e-07, C5 = 2.08757232129817482790e-09, C6 = -1.13596475577881948265e-11;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector<float> Cos(Vector<float> f) => Turned(f, 1);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector<float> Sin(Vector<float> f) => Turned(f, 0);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Both(Vector<float> f, out Vector<float> sin, out Vector<float> cos)
    {
        Vector.Widen(f, out var low, out var high);
        SinAndCosOf(low, out var sinLow, out var cosLow);
        SinAndCosOf(high, out var sinHigh, out var cosHigh);
        sin = Sure(f, 0, sinLow, sinHigh);
        cos = Sure(f, 1, cosLow, cosHigh);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static Vector<float> Turned(Vector<float> f, long quarters)
    {
        Vector.Widen(f, out var low, out var high);
        return Sure(f, quarters, SinOf(low, quarters), SinOf(high, quarters));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static Vector<float> Sure(Vector<float> f, long quarters, Vector<double> low, Vector<double> high)
    {
        var least = Vector.Narrow(low - Vector.Abs(low) * new Vector<double>(Doubt), high - Vector.Abs(high) * new Vector<double>(Doubt));
        var most = Vector.Narrow(low + Vector.Abs(low) * new Vector<double>(Doubt), high + Vector.Abs(high) * new Vector<double>(Doubt));
        var sure = Vector.Equals(least, most) & Vector.LessThanOrEqual(Vector.Abs(f), new Vector<float>(SureTrig.Farthest)) & ~Vector.Equals(f, Vector<float>.Zero);
        return Vector.EqualsAll(sure, Vector<int>.AllBitsSet) ? least : OneByOne(f, quarters);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static Vector<double> SinOf(Vector<double> x, long quarters)
    {
        Parts(x, out var s, out var c, out var turns);
        return Of(turns + new Vector<long>(quarters), s, c);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static void SinAndCosOf(Vector<double> x, out Vector<double> sin, out Vector<double> cos)
    {
        Parts(x, out var s, out var c, out var turns);
        sin = Of(turns, s, c);
        cos = Of(turns + Vector<long>.One, s, c);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static void Parts(Vector<double> x, out Vector<double> s, out Vector<double> c, out Vector<long> turns)
    {
        var big = x * new Vector<double>(TwoOverPi) + new Vector<double>(Rounder);
        var n = big - new Vector<double>(Rounder);
        var r = x - n * new Vector<double>(Pio2A) - n * new Vector<double>(Pio2B) - n * new Vector<double>(Pio2C);
        var z = r * r;
        var v = z * r;
        var h = new Vector<double>(0.5) * z;
        var w = Vector<double>.One - h;
        s = r + v * (new Vector<double>(S1) + z * (new Vector<double>(S2) + z * (new Vector<double>(S3) + z * (new Vector<double>(S4) + z * (new Vector<double>(S5) + z * new Vector<double>(S6))))));
        c = w + (Vector<double>.One - w - h + z * (z * (new Vector<double>(C1) + z * (new Vector<double>(C2) + z * (new Vector<double>(C3) + z * (new Vector<double>(C4) + z * (new Vector<double>(C5) + z * new Vector<double>(C6))))))));
        turns = Vector.AsVectorInt64(big);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static Vector<double> Of(Vector<long> q, Vector<double> s, Vector<double> c)
    {
        var odd = Vector.Equals(q & Vector<long>.One, Vector<long>.One);
        return Vector.AsVectorDouble(Vector.AsVectorInt64(Vector.ConditionalSelect(odd, c, s)) ^ (Vector.ShiftLeft(q, 62) & new Vector<long>(long.MinValue)));
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static Vector<float> OneByOne(Vector<float> f, long quarters)
    {
        Span<float> each = stackalloc float[Vector<float>.Count];
        for (int i = 0; i < each.Length; i++) each[i] = quarters == 1 ? SureTrig.Cos(f[i]) : SureTrig.Sin(f[i]);
        return new Vector<float>(each);
    }
}
