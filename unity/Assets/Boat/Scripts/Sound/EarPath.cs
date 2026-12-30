using UnityEngine;

// One sound on its way to two ears (-ears): the part of it that comes from a place, late and shaded at the far ear by a head 17.5 cm across, darker from behind, and the part that lies all round, a little different in each ear so it is not inside the head; each with its own loudness and dullness, moved sample by sample from one block to the next. On speakers the lag is left out and only the shade stays. Runs on the audio thread, asks for no memory once made.
public struct EarWant
{
    public float point, pointHz, wide, wideHz, smear, room;
    public Vector2 toward;

    public EarWant Times(float share)
    {
        var less = this;
        less.point *= share;
        less.wide *= share;
        return less;
    }

    public static EarWant Off => new() { pointHz = Farness.OpenHz, wideHz = Farness.OpenHz, toward = Vector2.up };

    public static EarWant From(Vector2 toward, float gain, float hz, float smear, float room) => new() { point = gain, pointHz = hz, wideHz = Farness.OpenHz, toward = toward, smear = smear, room = room };

    public static EarWant Round(float gain, float hz) => new() { wide = gain, wideHz = hz, pointHz = Farness.OpenHz, toward = Vector2.up };
}

public sealed class EarPath
{
    public const float HeadRadius = 0.0875f, BehindHz = 3000f, BehindDb = 9f, Pan = 0.7071f, NearestShade = 0.1f, LeansDb = 4f, LeansOnSpeakersDb = 13f;
    const int Held = 512, Mask = Held - 1, SmearHeld = 4096, SmearMask = SmearHeld - 1, Smears = 3;
    static readonly float[] smearSeconds = { 0.0113f, 0.0191f, 0.0307f }, roundSeconds = { 0.0031f, 0.0079f, 0.0043f, 0.0067f };

    readonly float[] ring = new float[Held], left = new float[SmearHeld], right = new float[SmearHeld];
    readonly float[][] smears = { new float[SmearHeld], new float[SmearHeld], new float[SmearHeld] };
    readonly float[] lag = new float[2], shade = new float[2], shadeIn = new float[2], shadeOut = new float[2];
    readonly int[] smearBack = new int[Smears], roundBack = new int[4];
    readonly float rate, leak, behindPole;
    readonly bool speakers;
    float point, wide, smear, behind, pointPole, widePole, leans, lowA, lowB, wideA, wideB, dark, room;
    int at;
    bool begun;

    public EarPath(int rate, bool speakers = false)
    {
        this.rate = rate;
        this.speakers = speakers;
        leak = 2f * Farness.SoundSpeed / HeadRadius / rate;
        behindPole = Muffle.Pole(BehindHz, rate);
        for (int i = 0; i < Smears; i++) smearBack[i] = (int)(smearSeconds[i] * rate);
        for (int i = 0; i < 4; i++) roundBack[i] = (int)(roundSeconds[i] * rate);
    }

    public bool Fits(int rate, bool speakers) => this.rate == rate && this.speakers == speakers;

    public void Forget()
    {
        System.Array.Clear(ring, 0, ring.Length);
        System.Array.Clear(left, 0, left.Length);
        System.Array.Clear(right, 0, right.Length);
        foreach (var s in smears) System.Array.Clear(s, 0, s.Length);
        for (int ear = 0; ear < 2; ear++) lag[ear] = shade[ear] = shadeIn[ear] = shadeOut[ear] = 0f;
        point = wide = smear = behind = pointPole = widePole = leans = lowA = lowB = wideA = wideB = dark = room = 0f;
        at = 0;
        begun = false;
    }

    public static float Lag(float off) => off <= 0f ? 0f : HeadRadius / Farness.SoundSpeed * (off + Mathf.Sin(off));

    public static float Shade(float fromEar) => Mathf.Lerp(NearestShade, 2f, 0.5f + 0.5f * Mathf.Cos(Mathf.Min(fromEar * 180f / 150f, Mathf.PI)));

    public void Add(float[] mono, int count, float[] into, int channels, EarWant want, float[] roomInto = null)
    {
        float across = Mathf.Clamp(want.toward.x, -1f, 1f), ahead = want.toward.y;
        float side = Mathf.Asin(across), farLag = Lag(Mathf.Abs(side)) * rate;
        float toLagLeft = speakers || across <= 0f ? 0f : farLag, toLagRight = speakers || across >= 0f ? 0f : farLag;
        float shadeLeft = Shade(Mathf.PI * 0.5f + side), shadeRight = Shade(Mathf.PI * 0.5f - side);
        float lean = Mathf.Pow(10f, across * (speakers ? LeansOnSpeakersDb : LeansDb) / 40f);
        float toBehind = 1f - Mathf.Pow(10f, -BehindDb * Mathf.Clamp01(-ahead) / 20f);
        float toPointPole = Muffle.Pole(want.pointHz, (int)rate), toWidePole = Muffle.Pole(want.wideHz, (int)rate);
        float toPoint = want.point * Pan, toWide = want.wide * Pan;
        if (!begun)
        {
            begun = true;
            point = 0f;
            wide = 0f;
            lag[0] = toLagLeft;
            lag[1] = toLagRight;
            shade[0] = shadeLeft;
            shade[1] = shadeRight;
            leans = lean;
            behind = toBehind;
            pointPole = toPointPole;
            widePole = toWidePole;
            smear = want.smear;
        }
        if (point <= 0f && wide <= 0f && toPoint <= 0f && toWide <= 0f)
        {
            room = want.room;
            return;
        }
        float each = 1f / count;
        float dPoint = (toPoint - point) * each, dWide = (toWide - wide) * each, dSmear = (want.smear - smear) * each, dBehind = (toBehind - behind) * each;
        float dPointPole = (toPointPole - pointPole) * each, dWidePole = (toWidePole - widePole) * each, dRoom = (want.room - room) * each, dLeans = (lean - leans) * each;
        float dLagL = (toLagLeft - lag[0]) * each, dLagR = (toLagRight - lag[1]) * each, dShadeL = (shadeLeft - shade[0]) * each, dShadeR = (shadeRight - shade[1]) * each;
        bool smears_ = smear > 0f || want.smear > 0f, rounds = wide > 0f || toWide > 0f;
        float a0 = 1f / (1f + leak * 0.5f), feed = (1f - leak * 0.5f) * a0;
        for (int i = 0; i < count; i++)
        {
            point += dPoint;
            wide += dWide;
            smear += dSmear;
            behind += dBehind;
            pointPole += dPointPole;
            widePole += dWidePole;
            room += dRoom;
            leans += dLeans;
            float x = mono[i];
            lowA += (x - lowA) * pointPole;
            lowB += (lowA - lowB) * pointPole;
            float placed = lowB;
            if (smears_)
            {
                float s = placed;
                for (int k = 0; k < Smears; k++)
                {
                    float old = smears[k][(at - smearBack[k]) & SmearMask], fed = s + 0.6f * old;
                    smears[k][at & SmearMask] = fed;
                    s = old - 0.6f * fed;
                }
                placed += (s - placed) * smear;
            }
            dark += (placed - dark) * behindPole;
            placed -= (placed - dark) * behind;
            ring[at & Mask] = placed;
            lag[0] += dLagL;
            lag[1] += dLagR;
            shade[0] += dShadeL;
            shade[1] += dShadeR;
            float outL = 0f, outR = 0f;
            for (int ear = 0; ear < 2; ear++)
            {
                float back = lag[ear];
                int whole = (int)back;
                float part = back - whole;
                float late = ring[(at - whole) & Mask] * (1f - part) + ring[(at - whole - 1) & Mask] * part;
                float high = shade[ear];
                float heard = ((high + leak * 0.5f) * late + (leak * 0.5f - high) * shadeIn[ear]) * a0 + feed * shadeOut[ear];
                shadeIn[ear] = late;
                shadeOut[ear] = heard;
                if (ear == 0) outL = heard;
                else outR = heard;
            }
            outL *= point / leans;
            outR *= point * leans;
            if (rounds)
            {
                wideA += (x - wideA) * widePole;
                wideB += (wideA - wideB) * widePole;
                outL += wide * Apart(left, wideB, roundBack[0], roundBack[1]);
                outR += wide * Apart(right, wideB, roundBack[2], roundBack[3]);
            }
            if (roomInto != null) roomInto[i] += placed * point * room;
            into[i * channels] += outL;
            if (channels > 1) into[i * channels + 1] += outR;
            at++;
        }
        point = toPoint;
        wide = toWide;
        if (wide <= 0f) wideA = wideB = 0f;
    }

    float Apart(float[] held, float x, int one, int two)
    {
        float old = held[(at - one) & 2047], fed = x + 0.45f * old;
        held[at & 2047] = fed;
        float s = old - 0.45f * fed;
        float older = held[2048 + ((at - two) & 2047)], feds = s - 0.45f * older;
        held[2048 + (at & 2047)] = feds;
        return older + 0.45f * feds;
    }
}
