using System;

// The net under the choice of clouds (CloudsChoice, #1647): whether the pictures have stayed slow. Each second played is weighed by itself, over 33 ms a picture on average is slow, and one good second begins the count again. A picture the graphics card did not take at least half of is the processor's doing, which no lighter cloud would mend; a card whose time is not known is given the whole picture's.
public sealed class SlowPictures
{
    public const float Slow = 0.033f, ForSeconds = 20f, CardsShare = 0.5f;

    float clock, card, slow;
    int pictures;

    public bool Took(float picture, float ofItTheCard)
    {
        clock += picture;
        card += ofItTheCard > 0f ? Math.Min(ofItTheCard, picture) : picture;
        pictures++;
        if (clock < 1f) return false;
        slow = clock / pictures > Slow && card >= clock * CardsShare ? slow + clock : 0f;
        clock = card = 0f;
        pictures = 0;
        return slow >= ForSeconds;
    }

    public void Forget()
    {
        clock = card = slow = 0f;
        pictures = 0;
    }
}
