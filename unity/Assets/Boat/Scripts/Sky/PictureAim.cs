using System;

// The first steps of the ladder (PictureRungs), taken to hold the screen's own rate up to MostRate a second and not only to keep the card from being slow: the picture a little smaller on each side, never under the smallest of Sizes (96, 92 and 88 in the hundred were measured at 3840x2160 and save nothing), with everything else as it is. Each second played is weighed by itself; SlowFor of them on end in which the card alone took longer than a picture may ask for the biggest size that fits with a little room (the card's time taken to go by the dots), QuickFor on end in which the next bigger one would fit with more room ask for that one. What is asked is drawn only while nobody can see it change (the view turning fast), however long that takes, so a player who stands and looks sees no step. A size that had to be left again soon after it was gone back to is not tried again for a while, twice as long each time, so that nothing swings. Seconds the processor held are no reason for a smaller picture.
public sealed class PictureAim
{
    public const float MostRate = 120f, SlowFor = 3f, QuickFor = 12f, RoomDown = 0.95f, RoomUp = 0.85f, SoonAgain = 60f, BarredFirst = 120f;
    public static readonly int[] Sizes = { PictureSizes.Whole, 85 };
    const float HitchCounts = 0.25f;

    float clock, card, processor, slow, quick, played, wentUp = float.NegativeInfinity, barredTill = float.NegativeInfinity, bars = BarredFirst;
    int told, place, wanted, barred = -1;

    public int Size => Sizes[place];

    public int Wanted => Sizes[wanted];

    public bool Smallest => place == Sizes.Length - 1;

    public void Begin(int size)
    {
        place = Math.Max(0, Array.IndexOf(Sizes, size));
        Forget();
    }

    public static float Takes(float screenRate, int mostAsked)
    {
        float rate = screenRate > 0f ? Math.Min(screenRate, MostRate) : MostRate;
        return 1f / (mostAsked > 0 ? Math.Min(rate, mostAsked) : rate);
    }

    public bool Took(float whole, float ofItTheCard, float ofItTheProcessor, float may, bool nobodySees)
    {
        played += Math.Min(whole, HitchCounts);
        clock += Math.Min(whole, HitchCounts);
        if (ofItTheCard > 0f && whole < HitchCounts)
        {
            card += ofItTheCard;
            processor += ofItTheProcessor;
            told++;
        }
        if (clock >= 1f) Weigh(may);
        if (wanted == place || !nobodySees) return false;
        if (wanted < place) wentUp = played;
        else if (played - wentUp < SoonAgain) Bar();
        place = wanted;
        Forget();
        return true;
    }

    void Bar()
    {
        barred = place;
        barredTill = played + bars;
        bars *= 2f;
    }

    void Weigh(float may)
    {
        float mean = told > 0 ? card / told : 0f;
        bool slowNow = told > 0 && mean > may && card >= processor, quickNow = told > 0 && place > 0 && Grown(mean, place - 1) < may * RoomUp && !(barred >= place - 1 && played < barredTill);
        slow = slowNow ? slow + clock : 0f;
        quick = quickNow ? quick + clock : 0f;
        clock = card = processor = 0f;
        told = 0;
        if (slow >= SlowFor) wanted = Fits(mean, may);
        else if (quick >= QuickFor) wanted = place - 1;
        else if (!slowNow && !quickNow) wanted = place;
    }

    float Grown(float mean, int to)
    {
        float side = Sizes[to] / (float)Sizes[place];
        return mean * side * side;
    }

    int Fits(float mean, float may)
    {
        for (int to = place; to < Sizes.Length; to++)
            if (to > place && Grown(mean, to) <= may * RoomDown) return to;
        return Sizes.Length - 1;
    }

    public void Forget()
    {
        slow = quick = clock = card = processor = 0f;
        told = 0;
        wanted = place;
    }
}
