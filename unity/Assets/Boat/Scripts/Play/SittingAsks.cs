using UnityEngine;

// What tells one who sits to let time pass from one who only sits and looks (#1667): a body that sits and keeps its look still for a few seconds asks, and one who lies back asks at once; one who looks about has not asked. Looking about in the first moments after it is taken back, and the next asking of the same sitting waits twice as long. Whoever sat down at a friend's asking has said so already. Something that comes to them (a hunter, a voice, a sail that comes near while they sit, not one that was there) rouses them: they ask no more until they have got up and sat down again. Counted in real seconds; plain sums, a thing a body.
public sealed class SittingAsks
{
    public const float StillFor = 5f, LiesFor = 1.5f, LooksAbout = 8f, TakesBackWithin = 3f, LongestStill = 20f, AnswerHolds = 2f, SailNear = 200f;

    public bool Asks { get; private set; }
    public bool Roused { get; private set; }
    public float Still { get; private set; }

    float asked, wants = StillFor, yaw, pitch, answered, sailWas = float.NaN;
    bool sat, answers;

    public void Answers() => answered = AnswerHolds;

    public void Rouses()
    {
        if (!Asks) return;
        Asks = false;
        Roused = true;
    }

    public bool SailComes(float nearest)
    {
        bool came = nearest < SailNear && sailWas >= SailNear;
        sailWas = nearest;
        return came;
    }

    public bool Step(bool seated, bool lies, float lookYaw, float lookPitch, float realSeconds)
    {
        realSeconds = Mathf.Max(0f, realSeconds);
        bool saysYes = answered > 0f;
        answered = Mathf.Max(0f, answered - realSeconds);
        if (!seated)
        {
            Asks = sat = answers = Roused = false;
            Still = asked = 0f;
            wants = StillFor;
            sailWas = float.NaN;
            return false;
        }
        bool looks = !sat || Mathf.Abs(Mathf.DeltaAngle(yaw, lookYaw)) > LooksAbout || Mathf.Abs(pitch - lookPitch) > LooksAbout;
        if (looks)
        {
            yaw = lookYaw;
            pitch = lookPitch;
        }
        sat = true;
        if (Roused) return false;
        if (saysYes)
        {
            answered = 0f;
            Asks = answers = true;
        }
        if (Asks)
        {
            asked += realSeconds;
            if (!looks || lies || answers || asked >= TakesBackWithin) return true;
            Asks = false;
            Still = asked = 0f;
            wants = Mathf.Min(LongestStill, wants * 2f);
            return false;
        }
        Still = looks && !lies ? 0f : Still + realSeconds;
        if (Still < (lies ? LiesFor : wants)) return false;
        asked = 0f;
        return Asks = true;
    }
}
