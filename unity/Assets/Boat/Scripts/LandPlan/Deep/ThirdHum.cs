using UnityEngine;

// One player's own hum in the city under the sea (brief 390): a hand closed on nothing lies on one's breastbone and hums for as long as it is closed and the breath lasts, as high as one looks; the throat slides to the note and is drawn in when it is nearly right (ThirdNote). A hand that was closed on something, or already closed when one came into the water, hums nothing until it opens. What of it goes to the others: how high, how loud, since when, which hand.
public sealed class ThirdHum : IRemembersTime
{
    public const float Comes = 0.05f, Goes = 0.09f, Heard = 0.05f;

    bool on, spent, wasHeld;

    public float ratio = 1f, loud, breath = 1f;
    public double since = double.MinValue;
    public int hand = 1;

    public ThirdHum() => WentBack.Tells(this);

    public void ClockWentBack(double was, double now) => since -= was - now;

    public bool Closed => on;

    public bool Sounds => loud > Heard;

    public void Step(float dt, double clock, bool held, int which, bool free, bool under, float looksUp, System.Func<float, float> drawn)
    {
        bool closes = held && !wasHeld && free && under;
        wasHeld = held;
        if (closes) Begins(clock, which);
        else if (!held || !under) on = spent = false;
        bool hums = on && !spent;
        breath = ThirdNote.Breath(breath, hums, dt);
        if (hums && breath <= 0f) spent = true;
        float wanted = drawn(ThirdNote.OfLook(looksUp));
        if (closes && loud < 0.02f) ratio = wanted;
        ratio = ThirdNote.Slides(ratio, wanted, dt);
        loud += ((hums ? ThirdNote.BreathLoud(breath) : 0f) - loud) * (1f - Mathf.Exp(-dt / (hums ? Comes : Goes)));
    }

    void Begins(double clock, int which)
    {
        (on, spent, hand) = (true, breath < ThirdNote.BreathBegins, which);
        if (!spent) since = clock;
    }
}
