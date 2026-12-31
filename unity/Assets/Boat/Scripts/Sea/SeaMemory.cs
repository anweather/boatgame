using UnityEngine;

// The sea's memory of the wind (D12) as plain sums: each wave's energy mixed between what the weather of the last minutes would raise, a tick at a time (the pasts the sea is handed), or eased toward the sea the wind set by hand raises; Sea keeps one and mixes it each time the waves move. While the world runs fast, as with all asleep, a tick is TicksAsleep long, or every picture would remember twice.
public sealed class SeaMemory
{
    public const double Tick = 1.0;
    public const long TicksAsleep = 16;
    public const float AsleepFrom = 8f;

    public interface IPasts
    {
        double Ahead { get; }
        float Runs { get; }
        void Remember(long tick, float[] into);
    }

    public readonly float[] energy = new float[SeaWaves.BankSize], target = new float[SeaWaves.BankSize], scratch = new float[SeaWaves.BankSize];
    public readonly SeaWeather[] pasts = new SeaWeather[SeaWaves.Lags.Length];
    float[] tickNow = new float[SeaWaves.BankSize], tickNext = new float[SeaWaves.BankSize];
    long mixedTick, mixedEvery = 1;
    readonly float[] before = new float[SeaWaves.BankSize];
    ComesLate late;
    public SeaWeather mixedWeather;
    SeaWeather targetWeather;
    public int mixedSeed;
    int targetSeed;
    public bool settled, remembered, mixedFlat, hasTarget;

    public void KnowsMore()
    {
        remembered = false;
        late.Misses();
        System.Array.Copy(energy, before, energy.Length);
    }

    public void Mix(SeaWaves waves, int seed, SeaWeather weather, bool hasPast, double now, double advancedTo, bool playing, IPasts past)
    {
        if (mixedSeed != seed)
        {
            settled = remembered = false;
            late = default;
        }
        waves.Bank(seed);
        if (hasPast)
        {
            double world = now + past.Ahead;
            long every = past.Runs >= AsleepFrom ? TicksAsleep : 1;
            if (every != mixedEvery) remembered = false;
            mixedEvery = every;
            long tick = (long)System.Math.Floor(world / (Tick * every)) * every;
            if (remembered && world / Tick > mixedTick - 0.1 && world / Tick < mixedTick + every + 0.1) tick = mixedTick;
            if (!remembered || tick != mixedTick)
            {
                if (remembered && tick == mixedTick + every) (tickNow, tickNext) = (tickNext, tickNow);
                else past.Remember(tick, tickNow);
                past.Remember(tick + every, tickNext);
                mixedTick = tick;
                remembered = true;
            }
            float f = (float)((world / Tick - tick) / every);
            for (int i = 0; i < energy.Length; i++) energy[i] = Mathf.Max(0f, Mathf.LerpUnclamped(tickNow[i], tickNext[i], f));
            if (late.Coming)
            {
                late.Step(double.IsNaN(advancedTo) ? 0f : Mathf.Abs((float)(now - advancedTo)));
                for (int i = 0; i < energy.Length; i++) energy[i] = Mathf.Lerp(before[i], energy[i], late.Share);
            }
            hasTarget = false;
        }
        else
        {
            remembered = false;
            if (!hasTarget || targetSeed != seed || !Same(targetWeather, weather))
            {
                waves.WindSea(weather, target);
                targetWeather = weather;
                targetSeed = seed;
                hasTarget = true;
            }
            float dt = Mathf.Abs((float)(now - advancedTo));
            float k = settled && playing && dt < 1f ? 1f - Mathf.Exp(-dt / 3f) : 1f;
            for (int i = 0; i < energy.Length; i++) energy[i] += (target[i] - energy[i]) * k;
        }
        mixedSeed = seed;
        mixedWeather = weather;
        settled = true;
    }

    public static bool Same(in SeaWeather a, in SeaWeather b) =>
        a.windStrength == b.windStrength && a.seaBelow == b.seaBelow && a.gusts == b.gusts && a.windToward == b.windToward && a.swellHeight == b.swellHeight
        && a.swellLength == b.swellLength && a.swellToward == b.swellToward;
}
