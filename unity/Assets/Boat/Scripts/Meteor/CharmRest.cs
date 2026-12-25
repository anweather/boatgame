using UnityEngine;

// A charm's rest after a cast, as one sees and hears it (the user, 24 December: "It took a minute for it to go ... more of a cooldown, it seems like"): the stone goes out the moment it is spent and lies dark and small in the palm; when it is good again it lights at once with a flash and a chime. A hand closed on it meanwhile gets a dead knock and one weak flicker of the stone (spent: wait); closed at a place that takes no such cast, a fizz (not here: aim elsewhere). No words and no bar.
public sealed class CharmRest
{
    public const string Dead = "Charm: dead", Calls = "Charm: calls the sea";
    public const float GoesOut = 0.4f, Dark = 0.12f, Small = 0.72f, Flashes = 0.5f, FlashMost = 1.6f, Flickers = 0.35f, FlickerMost = 0.4f;

    public enum Answer { Gathers, Spent, NotHere }

    float castAt = -100f, readyAt = -100f, askedAt = -100f;
    bool told = true;

    public float ReadyAt => readyAt;

    public bool Ready(float now) => now >= readyAt;

    public void Cast(float now, float rests)
    {
        (castAt, readyAt, askedAt) = (now, now + rests, -100f);
        told = false;
    }

    public bool GoodAgain(float now)
    {
        if (told || !Ready(now)) return false;
        return told = true;
    }

    public Answer Asked(float now, bool castable)
    {
        if (Ready(now)) return castable ? Answer.Gathers : Answer.NotHere;
        askedAt = now;
        return Answer.Spent;
    }

    public float Lit(float now)
    {
        if (!Ready(now))
        {
            float asked = (now - askedAt) / Flickers, flicker = asked is >= 0f and < 1f ? FlickerMost * Mathf.Sin(asked * Mathf.PI) : 0f;
            return Mathf.Max(Mathf.Lerp(1f, Dark, Mathf.Clamp01((now - castAt) / GoesOut)), flicker);
        }
        float since = (now - readyAt) / Flashes;
        return since < 1f ? Mathf.Lerp(FlashMost, 1f, since) : 1f;
    }

    public float Size(float now) => !Ready(now) ? Mathf.Lerp(1f, Small, Mathf.Clamp01((now - castAt) / GoesOut)) : Lit(now) > 1f ? 1f + (Lit(now) - 1f) * 0.5f : 1f;
}
