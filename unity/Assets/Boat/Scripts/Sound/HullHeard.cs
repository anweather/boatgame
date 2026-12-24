using System.Collections.Generic;
using UnityEngine;

// The water against a hull, heard (-ears): eight places round its waterline, each watched for how fast the sea climbs and leaves it there. Water that climbs a side strikes it (a lap, a slap, a blow by how hard), water that leaves drains from between the logs and then drips; nothing is played by a clock or by chance (D2).
public enum EarSound { Lap, Slap, Blow, Suck, Drip, Groan, Knock, Mast, Yard, Block, Oar, Frame, Crack, Fill, Crest }

public struct EarShot
{
    public EarSound sound;
    public Vector3 at;
    public float loud, pitch;
    public double when;
    public int count;
}

public sealed class EarShots
{
    public readonly List<EarShot> due = new();
    static readonly float[] apart = { 0.4f, 0.4f, 0.7f, 1.4f, 0.8f, 0.25f, 0.5f, 0.5f, 0.5f, 0.5f, 0.5f, 0.28f, 0.12f, 0.5f, 0.8f };
    readonly double[] last = new double[apart.Length];
    readonly List<EarShot> later = new();
    readonly int[] counts = new int[System.Enum.GetValues(typeof(EarSound)).Length];

    public int Heard(EarSound sound) => counts[(int)sound];

    public void Add(EarSound sound, Vector3 at, float loud, float pitch, double now, float after = 0f)
    {
        if (loud < Faintest || now + after - last[(int)sound] < apart[(int)sound] && last[(int)sound] > 0.0) return;
        last[(int)sound] = now + after;
        int count = counts[(int)sound]++;
        later.Add(new EarShot { sound = sound, at = at, loud = Mathf.Min(loud, 1f), pitch = pitch * Unlike(count), when = now + after, count = count });
    }

    public void Take(double now)
    {
        due.Clear();
        for (int i = later.Count - 1; i >= 0; i--)
        {
            if (later[i].when > now) continue;
            due.Add(later[i]);
            later.RemoveAt(i);
        }
    }

    public const float Faintest = 0.012f, UnlikeBy = 0.09f;

    public static float Unlike(int count) => 1f + UnlikeBy * (2f * Seeded.Unit(222, count) - 1f);
}

public sealed class HullHeard
{
    public const int Places = 8, Bow = 6, Stern = 7;
    public const float LapFrom = 0.22f, SlapFrom = 0.75f, BlowFrom = 1.9f, SuckFrom = 0.45f, AgainAfter = 1.6f, SuckAgainAfter = 3.3f;
    public const float Remembers = 20f, Smooths = 0.04f, Rearms = 0.03f, FullAt = 3.2f, StandsOut = 0.8f, Forgets = 9f, DripsUnder = 0.16f;

    readonly float[] mean = new float[Places], rel = new float[Places], speed = new float[Places], hardest = new float[Places], falling = new float[Places], lowest = new float[Places], usual = new float[Places], usualFall = new float[Places];
    readonly double[] struck = new double[Places], sucked = new double[Places];
    readonly bool[] armed = new bool[Places];
    bool known;

    public float Moving { get; private set; }

    public float Over(int place) => rel[place];

    public float Climbing(int place) => speed[place];

    public static Vector3[] PlacesOf(float length, float beam, float waterline)
    {
        float x = beam * 0.5f, z = length * 0.42f;
        return new[]
        {
            new Vector3(-x, waterline, z), new Vector3(x, waterline, z), new Vector3(-x, waterline, 0f), new Vector3(x, waterline, 0f),
            new Vector3(-x, waterline, -z), new Vector3(x, waterline, -z), new Vector3(0f, waterline, length * 0.5f), new Vector3(0f, waterline, -length * 0.5f),
        };
    }

    public void Forget() => known = false;

    public void Step(float[] depth, Vector3[] flow, Vector3[] local, Vector3[] world, bool logs, double now, float dt, EarShots shots)
    {
        if (!known)
        {
            known = true;
            for (int i = 0; i < Places; i++)
            {
                mean[i] = depth[i];
                rel[i] = speed[i] = hardest[i] = falling[i] = lowest[i] = usual[i] = usualFall[i] = 0f;
                struck[i] = sucked[i] = now;
                armed[i] = true;
            }
            return;
        }
        float moving = 0f;
        for (int i = 0; i < Places; i++)
        {
            mean[i] += (depth[i] - mean[i]) * (1f - Mathf.Exp(-dt / Remembers));
            float was = rel[i];
            rel[i] = depth[i] - mean[i];
            speed[i] += ((rel[i] - was) / dt - speed[i]) * (1f - Mathf.Exp(-dt / Smooths));
            moving += Mathf.Abs(speed[i]);
            usual[i] *= Mathf.Exp(-dt / Forgets);
            usualFall[i] *= Mathf.Exp(-dt / Forgets);
            Strike(i, flow[i], local[i], world[i], now, shots);
            Drain(i, world[i], logs, now, shots);
        }
        Moving = Mathf.Lerp(Moving, moving / Places, 1f - Mathf.Exp(-dt / 0.3f));
    }

    void Strike(int i, Vector3 flow, Vector3 local, Vector3 world, double now, EarShots shots)
    {
        lowest[i] = Mathf.Min(lowest[i], rel[i]);
        if (!armed[i] && rel[i] < hardest[i] - Rearms - 0.25f * Mathf.Abs(hardest[i]) && speed[i] <= 0f)
        {
            armed[i] = true;
            lowest[i] = rel[i];
        }
        if (!armed[i] || rel[i] < 0f || rel[i] - lowest[i] < Rearms) return;
        var outward = new Vector3(local.x, 0f, i >= Bow ? local.z : 0f).normalized;
        float closing = Mathf.Max(speed[i], 0f) + 0.45f * Mathf.Max(0f, -Vector3.Dot(flow, outward));
        if (speed[i] < LapFrom * 0.5f || closing < LapFrom || now - struck[i] < AgainAfter) return;
        armed[i] = false;
        hardest[i] = rel[i];
        lowest[i] = rel[i];
        bool heard = closing > usual[i] * StandsOut;
        usual[i] = Mathf.Max(usual[i], closing);
        if (!heard) return;
        struck[i] = now;
        float hard = Mathf.Clamp01(closing / FullAt);
        var sound = closing < SlapFrom ? EarSound.Lap : closing < BlowFrom ? EarSound.Slap : EarSound.Blow;
        shots.Add(sound, world, LoudOf(closing), 1.12f - 0.3f * hard, now);
        if (sound == EarSound.Lap && Moving < DripsUnder) Drips(i, world, now, shots);
    }

    public static float LoudOf(float closing) => Mathf.Pow(Mathf.Clamp01(closing / FullAt), 1.15f);

    void Drain(int i, Vector3 world, bool logs, double now, EarShots shots)
    {
        if (!armed[i] && rel[i] > hardest[i]) hardest[i] = rel[i];
        falling[i] = Mathf.Max(falling[i] * 0.995f, -speed[i]);
        if (falling[i] < SuckFrom || -speed[i] > falling[i] * 0.6f || now - sucked[i] < SuckAgainAfter) return;
        float left = falling[i];
        falling[i] = 0f;
        bool heard = left > usualFall[i] * StandsOut;
        usualFall[i] = Mathf.Max(usualFall[i], left);
        if (!heard) return;
        sucked[i] = now;
        shots.Add(EarSound.Suck, world, (logs ? 0.75f : 0.35f) * Mathf.Pow(Mathf.Clamp01(left / 1.6f), 0.9f), 1.15f - 0.25f * Mathf.Clamp01(left / 1.6f), now, 0.05f);
        if (Moving < DripsUnder) Drips(i, world, now, shots);
    }

    static void Drips(int i, Vector3 world, double now, EarShots shots)
    {
        for (int k = 0; k < 1 + i % 2; k++) shots.Add(EarSound.Drip, world, 0.07f * (1f - 0.3f * k), 0.85f + 0.07f * ((i + 2 * k) % 4), now, 0.9f + 1.3f * k + 0.11f * i);
    }
}
