using System;

// What was not known yet after a leap and is known now comes in over some seconds and never at once (brief 638): a jump, a loaded save or an hour moved leaves the fog and the calm of the new place unplanned for up to a second, and then the wind fell, the waves sank and the fog stood there between two pictures. While something is missing the share is nought, what is shown stays what it was; from then on it grows to one over Over seconds, easing in and out, and from there on what is shown is what is, to the bit.
public struct ComesLate
{
    public const float Over = 4f;

    float missing;

    public float Share => 1f - missing * missing * (3f - 2f * missing);

    public bool Coming => missing > 0f;

    public void Misses() => missing = 1f;

    public void Step(float seconds) => missing = Math.Max(0f, missing - Math.Max(0f, seconds) / Over);
}
