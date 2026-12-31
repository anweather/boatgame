using System.Collections.Generic;
using UnityEngine;

// The crickets of a warm night (-ears), many and none for long: one in most ten metres of ground, each at its own place and its own pitch (3.6 to 5.6 kHz, the warmer the night the higher), singing for four to twenty seconds and then still for longer, so no pitch goes on; the loudest eight that sing now are heard, no two at one pitch, and one stops as somebody walks up to it. Plain sums on the clock and the seed, the same on every machine.
public sealed class NightSingers : IRemembersTime
{
    public const string Clip = "crickets", One = "one cricket";
    public const int Most = 8, Round = 3;
    public const float Cell = 10f, Lives = 0.75f, Least = 4f, Longest = 20f, RestLeast = 32f, RestMost = 62f, Eases = 0.35f, Follows = 0.12f, Near = 4f, Far = 42f, HushWithin = 5f, HushFor = 9f, Loud = 0.2f, Apart = 90f, SilentUnder = 1e-4f;
    public const float ClipHz = 4996f, LowHz = 3600f, HighHz = 5600f, Rms = 0.1f;

    readonly List<LivedBed> found = new();
    Vector3 was;
    double movedAt = double.NegativeInfinity, last;

    public NightSingers() => WentBack.Tells(this);

    public void ClockWentBack(double was, double now) => (movedAt, last) = (double.NegativeInfinity, now);

    static float U(int seed, int cell, int k, int salt) => Seeded.Unit(seed, cell, k, 23100 + salt);

    static int CellKey(int x, int z) => unchecked((x & 0x7fff) << 15 | z & 0x7fff);

    static float Spread(int seed, int cell) => Mathf.Repeat((cell >> 15) * 0.618034f + (cell & 0x7fff) * 0.7548777f + U(seed, 0, 0, 12), 1f);

    static float Cycle(int seed, int cell) => Longest + Mathf.Lerp(RestLeast, RestMost, U(seed, cell, 0, 1));

    public static float Sings(int seed, int cell, double clock)
    {
        float round = Cycle(seed, cell);
        double at = clock / round + U(seed, cell, 0, 2);
        int k = (int)(System.Math.Floor(at) % 1000003);
        float into = (float)(at - System.Math.Floor(at)) * round, lasts = Mathf.Lerp(Least, Longest, U(seed, cell, k, 3));
        return into > lasts ? 0f : Mathf.Clamp01(Mathf.Min(into, lasts - into) / Eases);
    }

    public static int Turn(int seed, int cell, double clock) => (int)(System.Math.Floor(clock / Cycle(seed, cell) + U(seed, cell, 0, 2)) % 1000003);

    public static float Hz(int seed, int cell, float warmth, int turn = 0) => Mathf.Lerp(LowHz, HighHz, Mathf.Clamp01(Mathf.Lerp(0f, 0.3f, warmth) + 0.62f * Spread(seed, cell) + 0.08f * U(seed, cell, turn, 11)));

    public static bool Gone(string key, Dictionary<string, float> wants, float heard) => key.StartsWith("cricket") && heard < SilentUnder && !(wants.TryGetValue(key, out float loud) && loud > 0f);

    public static float Warmth(float hour) => 1f - 0.75f * Mathf.InverseLerp(18f, 29f, hour < 12f ? hour + 24f : hour);

    public void Hear(int seed, Vector3 ear, double clock, float hour, float loud, List<LivedBed> into)
    {
        if ((ear - was).magnitude > 0.25f * (float)System.Math.Max(0.02, clock - last)) movedAt = clock;
        (was, last) = (ear, clock);
        if (loud <= 0f) return;
        found.Clear();
        int cx = Mathf.FloorToInt(ear.x / Cell), cz = Mathf.FloorToInt(ear.z / Cell);
        for (int x = cx - Round; x <= cx + Round; x++)
            for (int z = cz - Round; z <= cz + Round; z++)
            {
                int cell = CellKey(x, z);
                if (U(seed, cell, 0, 5) > Lives) continue;
                float sings = Sings(seed, cell, clock);
                if (sings <= 0f) continue;
                var at = new Vector3((x + 0.1f + 0.8f * U(seed, cell, 0, 6)) * Cell, ear.y - 1.2f + 2.5f * U(seed, cell, 0, 7) * U(seed, cell, 0, 8), (z + 0.1f + 0.8f * U(seed, cell, 0, 9)) * Cell);
                float metres = (at - ear).magnitude;
                if (metres < HushWithin && clock - movedAt < HushFor) continue;
                found.Add(new LivedBed { clip = Clip, key = $"cricket {x} {z} {Turn(seed, cell, clock)}", at = at, pitch = Hz(seed, cell, Warmth(hour), Turn(seed, cell, clock)) / ClipHz, loud = loud * Loud * sings * (0.6f + 0.4f * U(seed, cell, 0, 10)) * LivingHeard.Fall(Near, Far, metres) });
            }
        found.Sort((a, b) => b.loud.CompareTo(a.loud));
        int first = into.Count;
        foreach (var one in found)
        {
            if (into.Count - first >= Most) break;
            bool alone = true;
            for (int i = first; i < into.Count; i++) alone &= Mathf.Abs(into[i].pitch - one.pitch) * ClipHz > Apart;
            if (alone) into.Add(one);
        }
    }

    public static float[] Cricket(float[] night)
    {
        var one = night;
        for (int pass = 0; pass < 3; pass++) one = Banded(one, ClipHz, 14f);
        float k = Rms / Mathf.Max(1e-6f, Noise.Rms(one));
        for (int i = 0; i < one.Length; i++) one[i] = PartsMixer.Soft(one[i] * k);
        return one;
    }

    static float[] Banded(float[] x, float hz, float sharp)
    {
        float w = 2f * Mathf.PI * hz / Noise.Rate, a = Mathf.Sin(w) / (2f * sharp), b0 = a / (1f + a), a1 = -2f * Mathf.Cos(w) / (1f + a), a2 = (1f - a) / (1f + a);
        var y = new float[x.Length];
        float x1 = 0f, x2 = 0f, y1 = 0f, y2 = 0f;
        for (int turn = 0; turn < 2; turn++)
            for (int i = turn == 0 ? Mathf.Max(0, x.Length - Noise.Rate / 5) : 0; i < x.Length; i++)
            {
                float v = b0 * (x[i] - x2) - a1 * y1 - a2 * y2;
                (x2, x1, y2, y1) = (x1, x[i], y1, v);
                if (turn == 1) y[i] = v;
            }
        return y;
    }
}
