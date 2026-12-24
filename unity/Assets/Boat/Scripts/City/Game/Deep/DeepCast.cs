using UnityEngine;

// Who lives in the city under the sea and what each is about (brief 361): the cast as its page chose it, and each person as they are just now: where, in which act and how far into it, what they feel and at whom they look.
public enum DeepFeeling { Calm, Glad, Afraid, Angry, Joke }

public enum DeepPose { Plain, QuarrelsGrower, QuarrelsHerder, Shakes, Awaits }

public struct DeepLying
{
    public Vector3 at;
    public float yaw, tilt;
}

public struct DeepErrand
{
    public Vector3 from, to;
    public float long_, off;
}

public struct DeepBow
{
    public int whose;
    public DeepOne one;
}

public sealed class DeepPerson
{
    public const int Feelings = 5;

    public int number, build, rests, line, act, was = -1;
    public DeepFeeling usual, feels;
    public DeepPose pose;
    public bool sits, hasBed, hasErrand, asleep, brings, shown, away, keeps, bare;
    public float off, from, aside, above, time, wasTime, share = 1f, eases = 0.7f, clock, far, mouth, headTurn, headUp;
    public string thing = "";
    public DeepLying day, bed, now;
    public DeepErrand errand;
    public Vector3 flow;
    public Vector3? gazes;
    public Vector4 beats;
    public readonly float[] much = new float[Feelings];

    public void Begins()
    {
        (act, now, feels, time, clock) = (rests, day, usual, off * 3.7f, off * 5f);
        for (int i = 0; i < Feelings; i++) much[i] = i == (int)usual ? 1f : 0f;
    }

    public void Does(int to, float over = 0.7f)
    {
        if (to == act || to < 0) return;
        (was, wasTime, act, time, share, eases) = (act, time, to, 0f, 0f, over);
    }

    public bool Beats => beats.y > 0.01f || beats.z > 0.01f;

    static float Comes(DeepFeeling f) => f switch { DeepFeeling.Calm => 0.9f, DeepFeeling.Glad => 2.2f, DeepFeeling.Afraid => 4.5f, DeepFeeling.Angry => 3.2f, _ => 5f };

    public void Goes(float dt)
    {
        time += dt;
        wasTime += dt;
        clock += dt;
        share = Mathf.Min(1f, share + dt / eases);
        float by = 1f - Mathf.Exp(-dt * Comes(feels));
        for (int i = 0; i < Feelings; i++) much[i] += ((i == (int)feels ? 1f : 0f) - much[i]) * by;
    }

    public void Looks(float turn, float up, float dt)
    {
        float by = 1f - Mathf.Exp(-dt * 5f);
        headTurn += (Mathf.Clamp(turn * 0.72f, -0.95f, 0.95f) - headTurn) * by;
        headUp += (Mathf.Clamp(up * 0.72f, -0.6f, 0.6f) - headUp) * by;
    }

    public float Crest => Mathf.Clamp(much[0] * 0.28f + much[1] * 0.02f + much[2] + much[4] * 0.2f - much[3] * 0.15f, -0.2f, 1f);

    public float Hands => much[0] * 0.45f + much[2] * 0.95f + much[4] * 0.3f;

    public float Opens => mouth + much[4] * 0.45f + much[2] * 0.35f + much[1] * 0.18f + much[3] * 0.1f;

    public float Brows => much[1] * 1.7f + much[4] * 1.9f - much[3] * 1.3f + much[2] * 0.5f;

    public float Lid => asleep ? 1f : 0.17f + much[4] * 0.45f + much[1] * 0.18f + (Mathf.Repeat(clock + off, 4.3f) < 0.16f ? 1f : 0f) - much[2] * 0.17f + much[3] * 0.12f;
}

public sealed class DeepCast
{
    public DeepPerson[] souls, carried, playing, walking, third;
    public DeepPerson feeder, driver, helper;
    public Vector3[] round, errands;
    public DeepBow[] bows;
    public Vector4[] pens;
}
