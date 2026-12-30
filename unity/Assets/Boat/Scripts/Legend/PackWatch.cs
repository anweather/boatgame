using System.Collections.Generic;
using UnityEngine;

// The pack on its hunt as every machine of a crew draws it (K44, D19): the machine that masters the place steps the hunt (PackRush) and tells the others a few times a second what the pack is about and where each of the three is; each draws them a little behind that, between the last two tellings, so all see the same rush within a step of one another. A telling is a row of small numbers (Write, Read).
public struct PackTold
{
    public const int Size = 34;

    public double clock;
    public PackDoing doing;
    public float since;
    public int clicker;
    public Vector2 at0, at1, at2;
    public float turn0, turn1, turn2;
    public int prey;
    public int knocks;

    public Vector2 At(int k) => k == 0 ? at0 : k == 1 ? at1 : at2;

    public float Turn(int k) => k == 0 ? turn0 : k == 1 ? turn1 : turn2;

    public static PackTold Of(PackRush rush, double clock, int clicker, int prey)
    {
        float T(int k) => Mathf.Atan2(rush.heading[k].x, rush.heading[k].y);
        return new PackTold { clock = clock, doing = rush.Doing, since = rush.Since, clicker = clicker, prey = prey, knocks = -1, at0 = rush.at[0], at1 = rush.at[1], at2 = rush.at[2], turn0 = T(0), turn1 = T(1), turn2 = T(2) };
    }

    public byte[] Write()
    {
        var b = new byte[Size];
        int i = 0;
        void Put(byte[] from)
        {
            foreach (byte x in from) b[i++] = x;
        }
        Put(System.BitConverter.GetBytes(clock));
        b[i++] = (byte)doing;
        b[i++] = (byte)(clicker + 1);
        b[i++] = (byte)(prey + 1);
        b[i++] = (byte)(knocks + 1);
        Put(System.BitConverter.GetBytes(since));
        for (int k = 0; k < 3; k++)
        {
            Put(System.BitConverter.GetBytes((short)Mathf.Clamp(Mathf.RoundToInt(At(k).x * 20f), short.MinValue, short.MaxValue)));
            Put(System.BitConverter.GetBytes((short)Mathf.Clamp(Mathf.RoundToInt(At(k).y * 20f), short.MinValue, short.MaxValue)));
            Put(System.BitConverter.GetBytes((short)Mathf.RoundToInt(Mathf.DeltaAngle(0f, Turn(k) * Mathf.Rad2Deg) * Mathf.Deg2Rad * 10000f)));
        }
        return b;
    }

    public static bool Read(byte[] b, out PackTold told)
    {
        told = default;
        if (b == null || b.Length != Size || b[8] > (byte)PackDoing.Leaving) return false;
        told.clock = System.BitConverter.ToDouble(b, 0);
        told.doing = (PackDoing)b[8];
        told.clicker = b[9] - 1;
        told.prey = b[10] - 1;
        told.knocks = b[11] - 1;
        told.since = System.BitConverter.ToSingle(b, 12);
        Vector2 At(int k) => new(System.BitConverter.ToInt16(b, 16 + k * 6) / 20f, System.BitConverter.ToInt16(b, 18 + k * 6) / 20f);
        float Turn(int k) => System.BitConverter.ToInt16(b, 20 + k * 6) / 10000f;
        (told.at0, told.at1, told.at2) = (At(0), At(1), At(2));
        (told.turn0, told.turn1, told.turn2) = (Turn(0), Turn(1), Turn(2));
        return !double.IsNaN(told.clock) && !float.IsNaN(told.since);
    }
}

public sealed class PackWatch
{
    public const float Behind = 0.45f, Every = 0.2f, Ahead = 8f, Walks = 0.3f;

    readonly List<PackTold> told = new();
    readonly List<Vector2>[] walked = { new(), new(), new() };
    readonly List<float>[] gone = { new(), new(), new() };
    readonly Trail[] trails = new Trail[RaptorPack.Count];
    double clicked = double.MinValue;
    int clicker = -1;

    public Vector3? prey;

    public PackTold Last => told.Count > 0 ? told[told.Count - 1] : default;

    public void Told(PackTold t)
    {
        if (told.Count > 0 && t.clock <= Last.clock) return;
        if (told.Count == 0 || t.clock - Last.clock > 5.0 || Last.doing == PackDoing.Hunting) Forget();
        told.Add(t);
        if (told.Count > 12) told.RemoveAt(0);
        if (t.clicker >= 0)
        {
            clicker = t.clicker;
            clicked = t.clock;
        }
        for (int k = 0; k < trails.Length; k++)
        {
            var line = walked[k];
            float far = line.Count > 0 ? (t.At(k) - line[line.Count - 1]).magnitude : 0f;
            line.Add(t.At(k));
            gone[k].Add((gone[k].Count > 0 ? gone[k][gone[k].Count - 1] : 0f) + far);
            var way = new Vector2(Mathf.Sin(t.Turn(k)), Mathf.Cos(t.Turn(k)));
            trails[k] = new Trail(new List<Vector2>(line) { t.At(k) + way * Ahead });
        }
    }

    public void Forget()
    {
        told.Clear();
        clicked = double.MinValue;
        for (int k = 0; k < trails.Length; k++)
        {
            walked[k].Clear();
            gone[k].Clear();
        }
    }

    public bool Has(double clock) => told.Count > 1 && Last.doing != PackDoing.Hunting && clock - Last.clock < 4.0;

    public bool After(int sailor, double clock) => Has(clock) && Last.prey == sailor && Last.doing is (PackDoing.Clicking or PackDoing.Silent or PackDoing.Rushing);

    public PackDoing Doing => Last.doing;

    public RaptorActs.Now Of(int k, double clock)
    {
        double at = clock - Behind;
        int b = told.Count - 1;
        while (b > 1 && told[b - 1].clock > at) b--;
        PackTold was = told[b - 1], now = told[b];
        float t = Mathf.Clamp01((float)((at - was.clock) / (now.clock - was.clock)));
        int on = gone[k].Count - told.Count + b;
        float from = gone[k][on - 1], to = gone[k][on], here = Mathf.Lerp(from, to, t), speed = (to - from) / (float)(now.clock - was.clock);
        float turn = was.Turn(k) + Mathf.DeltaAngle(was.Turn(k) * Mathf.Rad2Deg, now.Turn(k) * Mathf.Rad2Deg) * Mathf.Deg2Rad * t;
        bool still = now.doing is PackDoing.Clicking or PackDoing.Silent;
        return new RaptorActs.Now
        {
            at = trails[k].At(here),
            heading = new Vector2(Mathf.Sin(turn), Mathf.Cos(turn)),
            speed = speed,
            walking = speed > Walks,
            gone = here,
            trail = trails[k],
            low = still ? speed > Walks ? 1f : 0.55f : 0f,
            rush = now.doing == PackDoing.Rushing ? 1f : 0f,
            sinceClick = clicker == k ? Mathf.Max(0f, (float)(at - clicked)) : 9f,
            looksAt = now.doing == PackDoing.Leaving ? null : prey,
        };
    }
}
