using System;

// The second net under a graphics card too slow for the game (#1647), once the clouds are light: which step of PictureSizes the picture should be drawn at. Each second played is weighed by itself. Fifteen of them on end in which the card took over 22 ms of its own a picture bring it one step down; a hundred and twenty under 12 ms bring it one step up, but never again in a session in which it had to come down, so that it does not swing. A second whose pictures waited for the processor and not for the card is no slow one, and a card that does not say its time is left alone.
public sealed class PictureStepped
{
    public const float CardSlow = 0.022f, SlowFor = 15f, CardQuick = 0.012f, QuickFor = 120f;
    const float CardFills = 0.8f, HitchCounts = 2f;

    float clock, card, processor, picture, slow, quick;
    int told;
    bool cameDown;

    public int Took(float whole, float ofItTheCard, float ofItTheProcessor, int step, int largest)
    {
        clock += Math.Min(whole, HitchCounts);
        if (ofItTheCard > 0f)
        {
            picture += whole;
            card += Math.Min(ofItTheCard, whole);
            processor += Math.Min(ofItTheProcessor, whole);
            told++;
        }
        if (clock < 1f) return step;
        bool forTheCard = card >= processor || card >= CardFills * picture;
        slow = told > 0 && forTheCard && card / told > CardSlow ? slow + clock : 0f;
        quick = told > 0 && card / told < CardQuick ? quick + clock : 0f;
        Weighed();
        if (slow >= SlowFor && step < PictureSizes.Steps.Length - 1)
        {
            cameDown = true;
            Forget();
            return step + 1;
        }
        if (quick >= QuickFor && !cameDown && step > largest)
        {
            Forget();
            return step - 1;
        }
        return step;
    }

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
