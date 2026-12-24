using UnityEngine;

// The open sea and its wind heard by their state (-ears): four seas, each its own recording and not one turned up, and a still one that is nearly nothing; crests that break near, one at a time, from where they break; a big wave heard coming from the side it comes from; the wind less in a trough than on a crest, its gusts heard over the wave tops, then in the rigging, then in the ears.
public static class OpenSeaHeard
{
    public const int Seas = 4;
    static readonly float[] stateAt = { 1.2f, 2.6f, 4f, 5.4f };
    static readonly float[] stateLoud = { 0.11f, 0.3f, 0.64f, 1f };

    public static float Share(int sea, float strength)
    {
        float s = Mathf.Clamp(strength, stateAt[0], stateAt[Seas - 1]);
        float x = s <= stateAt[sea]
            ? sea == 0 ? 1f : Mathf.Clamp01((s - stateAt[sea - 1]) / (stateAt[sea] - stateAt[sea - 1]))
            : sea == Seas - 1 ? 1f : Mathf.Clamp01((stateAt[sea + 1] - s) / (stateAt[sea + 1] - stateAt[sea]));
        return Mathf.Sin(0.5f * Mathf.PI * x);
    }

    public static float Loud(int sea, float strength, float hs)
    {
        float woken = Mathf.Clamp01(0.4f + 0.1f * hs + 0.9f * Mathf.InverseLerp(0.15f, stateAt[0], strength));
        return Share(sea, strength) * stateLoud[sea] * woken;
    }

    public const float BehindTheEars = 7f;

    public static float InTheEars(float air) => Truly.Volume("ears", Truly.Wind(air) - BehindTheEars) / (SeaByEar.Played * NewSounds.Unlifted) * Mathf.InverseLerp(0.4f, 2f, air);

    public static float EarsPitch(float air) => 0.86f + 0.0085f * Mathf.Min(air, 40f);

    public static float InTheRigging(float air) => 0.62f * Mathf.Pow(Mathf.Clamp01((air - 5f) / 30f), 1.2f);

    public static float RiggingPitch(float air) => Mathf.Clamp(0.55f + air / 36f, 0.55f, 1.6f);

    public static float OverTheTops(float air) => 0.5f * Mathf.Pow(Mathf.Clamp01((air - 4f) / 28f), 1.3f);

    public const float TroughKeeps = 0.62f, TroughFrom = 1.2f;

    public static float Exposed(float over, float hs)
    {
        float deep = Mathf.InverseLerp(TroughFrom, TroughFrom + 2f, hs);
        float up = Mathf.Clamp01(0.5f + over / Mathf.Max(hs, 0.1f));
        return Mathf.Lerp(1f, Mathf.Lerp(TroughKeeps, 1.08f, up), deep);
    }

    public const float ComingAhead = 3.2f, ComingFrom = 1.5f;

    public static float Coming(float here, float ahead, float hs)
    {
        if (hs < ComingFrom) return 0f;
        float rises = (ahead - here) / hs;
        return Mathf.InverseLerp(ComingFrom, ComingFrom + 4f, hs) * Mathf.Pow(Mathf.Clamp01((rises - 0.15f) / 0.7f), 1.3f);
    }
}

public sealed class CrestsHeard
{
    public const float Apart = 11f, BreaksPast = 0.3f, QuietUnder = 0.08f, AgainAfter = 5f, NextAfter = 0.8f, SameWithin = 24f, SameFor = 3.5f;
    public const int Across = 7, Cells = Across * Across, EachStep = 6;

    readonly Vector3[] asked = new Vector3[EachStep];
    readonly float[] breaks = new float[EachStep];
    readonly int[] cellOf = new int[EachStep];
    readonly long[] key = new long[Cells];
    readonly double[] broke = new double[Cells];
    readonly bool[] quiet = new bool[Cells];
    int next;
    double last = -10;
    Vector3 lastAt;

    public delegate void BreakingAsked(Vector3[] at, int n, float[] into);

    public void Step(Vector3 ear, Vector3 crestVelocity, float hs, BreakingAsked breakingMany, double now, EarShots shots)
    {
        int bx = Mathf.FloorToInt(ear.x / Apart), bz = Mathf.FloorToInt(ear.z / Apart);
        for (int n = 0; n < EachStep; n++)
        {
            int c = next;
            next = (next + 1) % Cells;
            int x = bx - Across / 2 + Wrapped(c % Across - bx + Across / 2), z = bz - Across / 2 + Wrapped(c / Across - bz + Across / 2);
            long k = ((long)x << 32) ^ (uint)z;
            if (key[c] != k)
            {
                key[c] = k;
                quiet[c] = false;
                broke[c] = now - AgainAfter;
            }
            cellOf[n] = c;
            float jx = Seeded.Unit(2223, x, z), jz = Seeded.Unit(2224, x, z);
            asked[n] = new Vector3((x + 0.2f + 0.6f * jx) * Apart, 0f, (z + 0.2f + 0.6f * jz) * Apart);
        }
        breakingMany(asked, EachStep, breaks);
        for (int n = 0; n < EachStep; n++)
        {
            int c = cellOf[n];
            if (breaks[n] < QuietUnder) quiet[c] = true;
            if (!quiet[c] || breaks[n] < BreaksPast || now - broke[c] < AgainAfter || now - last < NextAfter) continue;
            quiet[c] = false;
            broke[c] = now;
            if (now - last < SameFor && (asked[n] - lastAt).magnitude < SameWithin) continue;
            last = now;
            lastAt = asked[n];
            float tall = Mathf.Clamp01(hs / 6f);
            shots.Add(EarSound.Crest, asked[n] + crestVelocity * 0.4f, Mathf.Clamp01(0.35f + 0.65f * tall) * (0.6f + 0.4f * Mathf.Clamp01(breaks[n])), 1.15f - 0.4f * tall, now);
        }
    }

    static int Wrapped(int v) => (v % Across + Across) % Across;
}
