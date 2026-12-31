// The .NET build's sea sixteen places at a time, where the processor has vectors that wide (brief 671): SeaWavesSideBySide's sums and its sure sine and cosine (SideBySideTrig) line for line in Vector512, so the same bits as eight at a time and as one (SeaSampleManyTests asks all three). The long tests of the ship and the boats spend half their time here.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.Intrinsics;

public sealed partial class SeaWaves
{
    const int Sixteen = 16;

    public static bool SixteenAtOnce = Vector512.IsHardwareAccelerated;

    void SampleSixteen(UnityEngine.Vector3[] places, int n, float[] height, UnityEngine.Vector3[] velocity, float level, ReadOnlySpan<FlatWave> waves, ReadOnlySpan<float> phase)
    {
        Span<float> x = stackalloc float[Sixteen], z = stackalloc float[Sixteen];
        for (int from = 0; from < n; from += Sixteen)
        {
            for (int k = 0; k < Sixteen; k++)
            {
                var place = places[Math.Min(from + k, n - 1)];
                x[k] = place.x;
                z[k] = place.z;
            }
            Vector512<float> placeX = Vector512.Create((ReadOnlySpan<float>)x), placeZ = Vector512.Create((ReadOnlySpan<float>)z), x0 = placeX, z0 = placeZ;
            for (int step = 0; step < 4; step++)
            {
                SidesOf(waves, phase, x0, z0, out var sideX, out var sideZ);
                x0 = placeX - sideX;
                z0 = placeZ - sideZ;
            }
            HeightsOf(waves, phase, x0, z0, out var up, out var toX, out var toY, out var toZ);
            if (drifts) FlowsOf(waves, phase, placeX, placeZ, out toX, out toZ);
            for (int k = 0; k < Sixteen && from + k < n; k++)
            {
                height[from + k] = level + up.GetElement(k);
                velocity[from + k] = new UnityEngine.Vector3(toX.GetElement(k), toY.GetElement(k), toZ.GetElement(k));
            }
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void SidesOf(ReadOnlySpan<FlatWave> waves, ReadOnlySpan<float> phase, Vector512<float> x, Vector512<float> z, out Vector512<float> sideX, out Vector512<float> sideZ)
    {
        Vector512<float> sumX = default, sumZ = default;
        for (int i = 0; i < waves.Length && i < phase.Length; i++)
        {
            ref readonly var w = ref waves[i];
            var c = SixteenTrig.Cos(Angle(w, phase[i], x, z));
            sumX += Vector512.Create(w.sideX) * c;
            sumZ += Vector512.Create(w.sideZ) * c;
        }
        sideX = sumX;
        sideZ = sumZ;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void HeightsOf(ReadOnlySpan<FlatWave> waves, ReadOnlySpan<float> phase, Vector512<float> x, Vector512<float> z, out Vector512<float> up, out Vector512<float> toX, out Vector512<float> toY, out Vector512<float> toZ)
    {
        Vector512<float> sumUp = default, sumX = default, sumY = default, sumZ = default;
        for (int i = 0; i < waves.Length && i < phase.Length; i++)
        {
            ref readonly var w = ref waves[i];
            SixteenTrig.Both(Angle(w, phase[i], x, z), out var s, out var c);
            sumUp += Vector512.Create(w.up) * s;
            sumX += Vector512.Create(w.flowX) * s;
            sumZ += Vector512.Create(w.flowZ) * s;
            sumY -= Vector512.Create(w.flowDown) * c;
        }
        up = sumUp;
        toX = sumX;
        toY = sumY;
        toZ = sumZ;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void FlowsOf(ReadOnlySpan<FlatWave> waves, ReadOnlySpan<float> phase, Vector512<float> x, Vector512<float> z, out Vector512<float> toX, out Vector512<float> toZ)
    {
        Vector512<float> sumX = default, sumZ = default;
        for (int i = 0; i < waves.Length && i < phase.Length; i++)
        {
            ref readonly var w = ref waves[i];
            var s = SixteenTrig.Sin(Angle(w, phase[i], x, z)) + Vector512.Create(StokesShare * w.up * w.k);
            sumX += Vector512.Create(w.flowX) * s;
            sumZ += Vector512.Create(w.flowZ) * s;
        }
        toX = sumX;
        toZ = sumZ;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static Vector512<float> Angle(in FlatWave w, float phase, Vector512<float> x, Vector512<float> z) =>
        Vector512.Create(w.k) * (Vector512.Create(w.dirX) * x + Vector512.Create(w.dirZ) * z) - Vector512.Create(phase);
}

public static class SixteenTrig
{
    const double TwoOverPi = 6.36619772367581382433e-01, Pio2A = 1.57079632673412561417e+00, Pio2B = 6.07710050630396597660e-11, Pio2C = 2.02226624871116645580e-21;
    const double Doubt = 2.8421709430404007e-14, Rounder = 6755399441055744.0;
    const double S1 = -1.66666666666666324348e-01, S2 = 8.33333333332248946124e-03, S3 = -1.98412698298579493134e-04, S4 = 2.75573137070700676789e-06, S5 = -2.50507602534068634195e-08, S6 = 1.58969099521155010221e-10;
    const double C1 = 4.16666666666666019037e-02, C2 = -1.38888888888741095749e-03, C3 = 2.48015872894767294178e-05, C4 = -2.75573143513906633035e-07, C5 = 2.08757232129817482790e-09, C6 = -1.13596475577881948265e-11;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector512<float> Cos(Vector512<float> f) => Turned(f, 1);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector512<float> Sin(Vector512<float> f) => Turned(f, 0);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Both(Vector512<float> f, out Vector512<float> sin, out Vector512<float> cos)
    {
        var (low, high) = Vector512.Widen(f);
        SinAndCosOf(low, out var sinLow, out var cosLow);
        SinAndCosOf(high, out var sinHigh, out var cosHigh);
        sin = Sure(f, 0, sinLow, sinHigh);
        cos = Sure(f, 1, cosLow, cosHigh);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static Vector512<float> Turned(Vector512<float> f, long quarters)
    {
        var (low, high) = Vector512.Widen(f);
        return Sure(f, quarters, SinOf(low, quarters), SinOf(high, quarters));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static Vector512<float> Sure(Vector512<float> f, long quarters, Vector512<double> low, Vector512<double> high)
    {
        Vector512<double> offLow = Vector512.Abs(low) * Vector512.Create(Doubt), offHigh = Vector512.Abs(high) * Vector512.Create(Doubt);
        var least = Vector512.Narrow(low - offLow, high - offHigh);
        var most = Vector512.Narrow(low + offLow, high + offHigh);
        bool sure = Vector512.EqualsAll(least, most) && Vector512.LessThanOrEqualAll(Vector512.Abs(f), Vector512.Create(SureTrig.Farthest)) && !Vector512.EqualsAny(f, Vector512<float>.Zero);
        return sure ? least : OneByOne(f, quarters);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static Vector512<double> SinOf(Vector512<double> x, long quarters)
    {
        Parts(x, out var s, out var c, out var turns);
        return Of(turns + Vector512.Create(quarters), s, c);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static void SinAndCosOf(Vector512<double> x, out Vector512<double> sin, out Vector512<double> cos)
    {
        Parts(x, out var s, out var c, out var turns);
        sin = Of(turns, s, c);
        cos = Of(turns + Vector512<long>.One, s, c);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static void Parts(Vector512<double> x, out Vector512<double> s, out Vector512<double> c, out Vector512<long> turns)
    {
        var big = x * Vector512.Create(TwoOverPi) + Vector512.Create(Rounder);
        var n = big - Vector512.Create(Rounder);
        var r = x - n * Vector512.Create(Pio2A) - n * Vector512.Create(Pio2B) - n * Vector512.Create(Pio2C);
        var z = r * r;
        var v = z * r;
        var h = Vector512.Create(0.5) * z;
        var w = Vector512<double>.One - h;
        s = r + v * (Vector512.Create(S1) + z * (Vector512.Create(S2) + z * (Vector512.Create(S3) + z * (Vector512.Create(S4) + z * (Vector512.Create(S5) + z * Vector512.Create(S6))))));
        c = w + (Vector512<double>.One - w - h + z * (z * (Vector512.Create(C1) + z * (Vector512.Create(C2) + z * (Vector512.Create(C3) + z * (Vector512.Create(C4) + z * (Vector512.Create(C5) + z * Vector512.Create(C6))))))));
        turns = big.AsInt64();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static Vector512<double> Of(Vector512<long> q, Vector512<double> s, Vector512<double> c)
    {
        var odd = Vector512.Equals(q & Vector512<long>.One, Vector512<long>.One);
        return (Vector512.ConditionalSelect(odd.AsDouble(), c, s).AsInt64() ^ (Vector512.ShiftLeft(q, 62) & Vector512.Create(long.MinValue))).AsDouble();
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static Vector512<float> OneByOne(Vector512<float> f, long quarters)
    {
        Span<float> each = stackalloc float[Vector512<float>.Count];
        for (int i = 0; i < each.Length; i++) each[i] = quarters == 1 ? SureTrig.Cos(f.GetElement(i)) : SureTrig.Sin(f.GetElement(i));
        return Vector512.Create((ReadOnlySpan<float>)each);
    }
}
