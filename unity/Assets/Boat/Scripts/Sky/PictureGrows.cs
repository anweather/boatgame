using System;

// The first minute on a machine that has never chosen its picture (#1647): it begins at two thirds of each side, so nobody's first steps stutter, and grows to what the graphics card carries within seconds. Every two and a half seconds played, the middle one of the card's times says by the dots what a bigger picture would take; the biggest that stays under six tenths of what PictureStepped calls slow is wanted, and drawn as soon as nobody can see the change (the view turning), or after a few seconds all the same. Three looks on end that want nothing more settle it. A card that tells no times gets the picture it had before this rule. Never smaller: that is PictureStepped's.
public sealed class PictureGrows
{
    public const float Carries = 0.6f * PictureStepped.CardSlow, LooksEvery = 2.5f, SeenAfter = 6f, WarmsUpFor = 0.4f, SamplesCost = 1.5f;
    public const int SettlesAfter = 3, SilentFor = 2;
    const int Most = 512, Nothing = -1;
    const float HitchCounts = 0.1f;

    readonly float[] times = new float[Most];
    int told, quiet, silent, wanted = Nothing;
    float clock, waited, warm;

    public bool Settled { get; private set; }

    public int Took(float whole, float ofItTheCard, bool nobodySees, int rung, int first, bool weakCard)
    {
        if (Settled) return rung;
        if (wanted != Nothing)
        {
            waited += whole;
            return nobodySees || waited >= SeenAfter ? Drawn(wanted) : rung;
        }
        if (warm < WarmsUpFor)
        {
            warm += whole;
            return rung;
        }
        clock += Math.Min(whole, HitchCounts);
        if (ofItTheCard > 0f && told < Most) times[told++] = ofItTheCard;
        if (clock < LooksEvery) return rung;
        return Looked(rung, Math.Max(first, weakCard ? PictureRungs.Filtered : PictureRungs.WithSamples));
    }

    int Looked(int rung, int top)
    {
        if (told == 0 && ++silent >= SilentFor)
        {
            Settled = true;
            return top;
        }
        int biggest = told == 0 ? rung : BiggestFor(Middle(), rung, top);
        if (biggest < rung) (wanted, quiet) = (biggest, 0);
        else if (told > 0 && ++quiet >= SettlesAfter) Settled = true;
        Again();
        return rung;
    }

    int Drawn(int rung)
    {
        wanted = Nothing;
        waited = warm = 0f;
        Again();
        return rung;
    }

    float Middle()
    {
        Array.Sort(times, 0, told);
        return times[told / 2];
    }

    public static int BiggestFor(float card, int rung, int top)
    {
        for (int bigger = top; bigger < rung; bigger++)
            if (card * Dots(bigger) / Dots(rung) <= Carries) return bigger;
        return rung;
    }

    static float Dots(int rung)
    {
        float side = PictureRungs.SizeOf(rung) * 0.01f;
        return side * side * (rung == PictureRungs.WithSamples ? SamplesCost : 1f);
    }

    public void Again()
    {
        clock = 0f;
        told = 0;
    }
}
