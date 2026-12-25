using System;

// The last net under a slow graphics card, the clouds' (CloudsChoice, #1647), asked once the picture is as small as it may be (CloudsWatched): whether the graphics card has stayed slow. Each second played is weighed by itself: a card that took over 16 ms of its own a picture cannot give sixty a second, and one good second begins the count again. What the processor or the screen waits for is not counted, since lighter clouds would not mend it. A card that does not say its time is judged by the whole picture, which waits for the screen too, so only past 33 ms.
public sealed class SlowPictures
{
    public const float CardSlow = 0.016f, PictureSlow = 0.033f, ForSeconds = 20f;

    float clock, card, slow;
    int pictures, told;

    public bool Took(float picture, float ofItTheCard)
    {
        clock += picture;
        pictures++;
        if (ofItTheCard > 0f)
        {
            card += Math.Min(ofItTheCard, picture);
            told++;
        }
        if (clock < 1f) return false;
        bool slowly = told > 0 ? card / told > CardSlow : clock / pictures > PictureSlow;
        slow = slowly ? slow + clock : 0f;
        Weighed();
        return slow >= ForSeconds;
    }

    public void Forget()
    {
        slow = 0f;
        Weighed();
    }

    void Weighed()
    {
        clock = card = 0f;
        pictures = told = 0;
    }
}
