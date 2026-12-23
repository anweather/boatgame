using System.Collections.Generic;
using UnityEngine;

// Who hears whom (#1663): the weather's loudness on the three days B64 measured, a voice's fall as the game has it and as DeckVoice would, the speaking horn's, and what the masts and sails leave in sight between two sailors on the ship.
public static class Hearing
{
    public static readonly (string name, float db)[] Winds = { ("still", -31.4f), ("fair", -29.3f), ("storm", -19.5f) };
    public const float HornNear = 12f, HornFar = 260f, Pixel = 60f * Mathf.Deg2Rad / 1080f, Arm = 0.62f;
    static readonly (float at, float gain)[] horn = { (HornNear / HornFar, 1f), (0.4f, 0.35f), (0.7f, 0.1f), (1f, 0f) };

    public static float Horn(float distance)
    {
        float x = distance / HornFar, gain = x <= horn[0].at ? 1f : 0f;
        for (int i = 1; i < horn.Length; i++)
            if (x > horn[i - 1].at && x <= horn[i].at) gain = Mathf.SmoothStep(horn[i - 1].gain, horn[i].gain, Mathf.InverseLerp(horn[i - 1].at, horn[i].at, x));
        return gain <= 0f ? float.NegativeInfinity : DeckVoice.SpokenDb + DeckVoice.LoudDb + 20f * Mathf.Log10(gain);
    }

    public static float Over(float far, float distance, int wind) => DeckVoice.HeardDb(far, distance) - Winds[wind].db;

    public static float Furthest(System.Func<float, float> heard, int wind)
    {
        float d = 1f;
        while (d < 400f && heard(d) > Winds[wind].db) d += 0.1f;
        return d;
    }

    public static bool InSight(Vector3 eye, Vector3 what, float sail)
    {
        foreach (var m in ShipPlan.Masts)
        {
            if ((m.z - eye.z) * (m.z - what.z) >= 0f) continue;
            var at = Vector3.Lerp(eye, what, (m.z - eye.z) / (what.z - eye.z));
            if (at.y > m.truck) continue;
            if (Mathf.Abs(at.x) < m.diameter * 0.5f) return false;
            if (sail <= 0f) continue;
            var (course, wide) = m.yards[0];
            float foot = Mathf.Lerp(course, ShipPlan.MainDeck + ShipPlan.SailFoot, sail);
            if (at.y > foot && at.y < course && Mathf.Abs(at.x) < wide * 0.5f) return false;
            if (at.y >= course && at.y < m.yards[1].high && Mathf.Abs(at.x) < m.yards[1].length * 0.5f) return false;
        }
        return true;
    }

    public static float InSightFrom(Vector3 eye, Vector3 feet, float high, float sail)
    {
        int seen = 0, all = 0;
        for (float x = -1.6f; x <= 1.61f; x += 0.2f, all++) if (InSight(eye, new Vector3(x, feet.y + high, feet.z), sail)) seen++;
        return seen / (float)all;
    }
}
