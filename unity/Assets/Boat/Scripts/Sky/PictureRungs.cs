using System;

// The ladder a graphics card too slow for the game goes down (#1647), one rung at a time: the whole picture with four samples a pixel; the same with one sample and URP's edge filter; then that at 85, 75 and 67 hundredths of each side; a card that draws the full clouds gives those up after the last (CloudsNext). Where a card begins, how far it may go and what is drawn on a rung: what the player chose in the menu stands over the rung, for the edges and the size each by itself. A weak card (CloudsChoice) begins on the second rung, low detail at 75, high detail and a detail given on the command line, as the tools give it, on the first.
public static class PictureRungs
{
    public const int WithSamples = 0, Filtered = 1, LowDetail = 3, Unknown = -1, Samples = 4;

    public static readonly int Last = PictureSizes.Steps.Length;

    public readonly struct Drawn
    {
        public readonly int size, samples;
        public readonly bool filter;

        public Drawn(int size, int samples, bool filter)
        {
            this.size = size;
            this.samples = samples;
            this.filter = filter;
        }
    }

    public static (int first, int last) Range(int smoothing, int size, int detail)
    {
        bool sizeChosen = PictureSizes.Known(size) != PictureSizes.ByItself, edgesChosen = EdgeSmoothing.Known(smoothing) != EdgeSmoothing.ByItself;
        int last = sizeChosen ? Filtered : Last;
        int first = detail <= 0 ? LowDetail : edgesChosen ? Filtered : WithSamples;
        return (Math.Min(first, last), last);
    }

    public static int Standing(int smoothing, int size, int detail, bool detailGiven, bool weakCard, int kept, string keptFor, string card)
    {
        var (first, last) = Range(smoothing, size, detail);
        bool watched = detail < 2 && !detailGiven;
        int rung = !watched ? WithSamples : kept != Unknown && keptFor == card ? kept : weakCard ? Filtered : WithSamples;
        return Math.Clamp(rung, first, last);
    }

    public static Drawn On(int rung, int smoothing, int size, int aimed = PictureSizes.Whole)
    {
        int edges = EdgeSmoothing.Known(smoothing), chosen = PictureSizes.Known(size);
        bool samples = edges == EdgeSmoothing.On || edges == EdgeSmoothing.ByItself && rung == WithSamples;
        return new Drawn(chosen != PictureSizes.ByItself ? chosen : Math.Min(SizeOf(rung), aimed), samples ? Samples : 1, edges == EdgeSmoothing.ByItself && !samples);
    }

    public static bool CloudsNext(int rung, int last) => rung >= last;

    public static bool Sharpened(int size, int detail) => size < PictureSizes.Whole && detail > 0;

    public static int SizeOf(int rung) => PictureSizes.Steps[Math.Clamp(rung - Filtered, 0, PictureSizes.Steps.Length - 1)];
}
