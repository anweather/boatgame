using System;

// The second net under a graphics card too slow for the game (#1647), once the clouds are light: which rung of PictureRungs the picture should be drawn on. Each second played is weighed by itself. Fifteen of them on end in which the card took over 22 ms of its own a picture bring it one rung down; a hundred and twenty under 12 ms bring it one rung up (under 6.5 ms where that gives back the four samples, which nearly double an Apple card's frame), but never again in a session in which it had to come down, so that it does not swing. A second whose pictures waited for the processor and not for the card is no slow one, and a card that does not say its time is judged by the whole picture's, where the processor was busy for less than half of it: the rest it waited for the card.
public sealed class PictureStepped
{
    public const float CardSlow = 0.022f, SlowFor = 15f, CardQuick = 0.012f, CardQuickForSamples = 0.0065f, QuickFor = 120f;
    const float CardFills = 0.8f, WaitedForTheCard = 0.5f, HitchCounts = 2f;

    float clock, card, processor, picture, slow, quick;
    int told;
    bool cameDown;

    public int Took(float whole, float ofItTheCard, float ofItTheProcessor, int rung, int first, int last)
    {
        clock += Math.Min(whole, HitchCounts);
        if (ofItTheCard <= 0f && ofItTheProcessor > 0f && ofItTheProcessor < whole * WaitedForTheCard) ofItTheCard = whole;
        if (ofItTheCard > 0f)
        {
            picture += whole;
            card += Math.Min(ofItTheCard, whole);
            processor += Math.Min(ofItTheProcessor, whole);
            told++;
        }
        if (clock < 1f) return rung;
        bool forTheCard = card >= processor || card >= CardFills * picture;
        slow = told > 0 && forTheCard && card / told > CardSlow ? slow + clock : 0f;
        quick = told > 0 && card / told < QuickEnoughFrom(rung) ? quick + clock : 0f;
        Weighed();
        if (slow >= SlowFor && rung < last)
        {
            cameDown = true;
            Forget();
            return rung + 1;
        }
        if (quick >= QuickFor && !cameDown && rung > first)
        {
            Forget();
            return rung - 1;
        }
        return rung;
    }

    public static float QuickEnoughFrom(int rung) => rung == PictureRungs.Filtered ? CardQuickForSamples : CardQuick;

    public void Forget()
    {
        slow = quick = 0f;
        Weighed();
    }

    void Weighed()
    {
        clock = card = processor = picture = 0f;
        told = 0;
    }
}
