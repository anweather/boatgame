using System;
using UnityEngine;

// What the rain that fell on a place in the last hours does to the ground that drains there (#1748): half of it runs off, each patch of ground as late as its water needs to come down (Catchment.late, a share a minute), a quarter of that seeping slowly out of the soil. All of it follows from the world's clock and the weather's own past, sampled at whole steps, so every machine has the same water whenever it began to look; nothing is kept or sent. From a flow come a stream's depth in its bed, how brown it is, how a ford is met (#1749), a thin fall's width, and how far the brown water stands out from the mouth.
public static class RunOff
{
    public const float FullRain = 75f, Runs = 0.5f, Seeps = 0.25f, SeepsFor = 600f, DryFlow = 5e-8f;
    public const float ThreadFrom = 0.0015f, ThreadWhole = 0.008f, ThreadWide = 8f, ThreadPower = 0.35f;
    public const float Rubs = 0.0458f, LeastSlope = 0.004f, Ankle = 0.12f, Knee = 0.45f, Waist = 0.95f;
    public const float LitterAt = 2f, WholeBrownAt = 9f;
    public const float FanDeep = 0.5f, FanThins = 10f, FanFades = 2400f, FanDrift = 0.12f, FanBack = 5400f, FanLeast = 25f, FanMost = 600f, FanPlainTo = 2400f, FanSeenTo = 3000f;

    public static float PerMetre => FullRain / 3.6e6f * Runs;

    public static float Flow(Catchment of, RainPast past, double now)
    {
        float quick = 0f;
        for (int k = 0; k < of.late.Length; k++)
            if (of.late[k] > 0f) quick += of.late[k] * past.Mean(now - (k + 1) * Catchment.Bin, now - k * Catchment.Bin);
        return of.drains * (DryFlow + PerMetre * ((1f - Seeps) * quick + Seeps * past.Seeping(now)));
    }

    public static float Times(float flow, float drains) => flow / (drains * DryFlow);

    public static float Depth(float flow, float wide, float slope) => Mathf.Pow(flow * Rubs / (wide * Mathf.Sqrt(Mathf.Max(slope, LeastSlope))), 0.6f);

    public static float Speed(float flow, float wide, float slope) => flow / Mathf.Max(wide * Depth(flow, wide, slope), 1e-4f);

    public static float Brown(float times) => Smooth(LitterAt, WholeBrownAt, times);

    public static float Shown(float flow) => Smooth(ThreadFrom, ThreadWhole, flow);

    public static float Wide(float flow) => ThreadWide * Mathf.Pow(Mathf.Max(flow, 0f), ThreadPower);

    public static FordState Ford(float depth) => depth < Ankle ? FordState.Dry : depth < Knee ? FordState.Wet : depth < Waist ? FordState.ToTheKnee : FordState.Wait;

    public static float Hinders(float depth) => 1f - 0.65f * Smooth(Ankle, Waist, depth);

    public static float Rumble(float flow, float times) => Smooth(LitterAt, WholeBrownAt * 2f, times) * Mathf.Clamp01(0.25f + 0.32f * Mathf.Log10(1f + 9f * flow));

    public static float FanSeen(float off) => 1f - Smooth(FanPlainTo, FanSeenTo, off);

    public static Fan FanOf(Catchment of, RainPast past, double now)
    {
        float brown = 0f, left = 0f;
        double middle = 0.0;
        for (double t = now - FanBack; t < now; t += 60.0)
        {
            float flow = Flow(of, past, t), runs = 60f * flow * Brown(Times(flow, of.drains));
            if (runs <= 0f) continue;
            float age = (float)(now - t), stays = Mathf.Exp(-age / FanFades);
            brown += runs;
            left += runs * stays;
            middle += runs * stays * age;
        }
        if (left <= 0f) return default;
        float reach = Mathf.Sqrt(2f * FanThins * brown / (Mathf.PI * FanDeep));
        return new Fan(Mathf.Min(reach, FanMost), Smooth(0.1f, 0.6f, left / brown) * Smooth(FanLeast * 0.6f, FanLeast * 1.4f, reach), FanDrift * (float)(middle / left));
    }

    static float Smooth(float from, float to, float at)
    {
        float t = Mathf.Clamp01((at - from) / (to - from));
        return t * t * (3f - 2f * t);
    }
}

public enum FordState { Dry, Wet, ToTheKnee, Wait }

public readonly struct Fan
{
    public readonly float reach, strength, drifted;

    public Fan(float reach, float strength, float drifted) => (this.reach, this.strength, this.drifted) = (reach, strength, drifted);
}

public sealed class Catchment
{
    public const float Bin = 60f;

    public readonly float drains;
    public readonly float[] late;
    public readonly Vector2 middle;

    public Catchment(float drains, float[] late, Vector2 middle) => (this.drains, this.late, this.middle) = (drains, late, middle);
}

public sealed class RainPast
{
    public const float Step = 30f, Memory = 7200f;
    public const int Steps = (int)(Memory / Step);

    readonly long last;
    readonly float[] rain = new float[Steps + 1];
    readonly double[] fallen = new double[Steps + 2];
    readonly float[] seeps = new float[Steps + 2];

    RainPast(long last, Func<double, float> weather, RainPast had)
    {
        this.last = last;
        float keeps = Mathf.Exp(-Step / RunOff.SeepsFor);
        for (int k = 0; k <= Steps; k++)
        {
            long step = last - Steps + k, held = had == null ? -1 : step - (had.last - Steps);
            rain[k] = held >= 0 && held <= Steps ? had.rain[held] : step < 0 ? 0f : Mathf.Clamp01(weather(step * (double)Step));
            fallen[k + 1] = fallen[k] + rain[k] * Step;
            seeps[k + 1] = seeps[k] * keeps + rain[k] * (1f - keeps);
        }
    }

    public static long StepOf(double now) => (long)Math.Floor(now / Step);

    public static RainPast At(double now, Func<double, float> weather, RainPast had = null) => had != null && had.last == StepOf(now) ? had : new RainPast(StepOf(now), weather, had);

    double Fallen(double at)
    {
        double k = at / Step - (last - Steps);
        if (k <= 0.0) return 0.0;
        if (k >= Steps + 1) return fallen[Steps + 1];
        int i = (int)k;
        return fallen[i] + (fallen[i + 1] - fallen[i]) * (k - i);
    }

    public float Mean(double from, double to) => (float)((Fallen(to) - Fallen(from)) / (to - from));

    public float Seeping(double at)
    {
        double k = at / Step - (last - Steps);
        if (k <= 0.0) return 0f;
        int i = Math.Min((int)k, Steps);
        return Mathf.Lerp(seeps[i], seeps[i + 1], (float)Math.Min(k - i, 1.0));
    }
}
