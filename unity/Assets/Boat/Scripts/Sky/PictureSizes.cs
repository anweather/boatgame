using System;

// How big the picture is drawn before it is spread over the screen (#1647), in hundredths of each side: whole, 85, 75 or 67, or by itself (0), which PictureRungs answers.
public static class PictureSizes
{
    public const int ByItself = 0, Whole = 100;

    public static readonly int[] Steps = { Whole, 85, 75, 67 };

    public static int Known(int size) => Array.IndexOf(Steps, size) >= 0 ? size : ByItself;

    public static int MenuPlace(int size) => Array.IndexOf(Steps, size) + 1;

    public static int AtMenuPlace(int place) => place <= 0 ? ByItself : Steps[Math.Min(place, Steps.Length) - 1];
}
