// How the picture's edges are smoothed (B405, #1647): off, on (four samples a pixel) or by itself, which is the four samples until this graphics card turns out too slow for them and then one sample with URP's own edge filter after it (PictureRungs). The numbers are what the settings keep; 0 and 1 mean what they meant when there was only off and on.
public static class EdgeSmoothing
{
    public const int Off = 0, ByItself = 1, On = 2;

    static readonly int[] MenuOrder = { ByItself, On, Off };

    public const int LastMenuPlace = 2;

    public static int Known(int smoothing) => smoothing is Off or On ? smoothing : ByItself;

    public static int MenuPlace(int smoothing) => System.Array.IndexOf(MenuOrder, Known(smoothing));

    public static int AtMenuPlace(int place) => MenuOrder[System.Math.Clamp(place, 0, LastMenuPlace)];
}
