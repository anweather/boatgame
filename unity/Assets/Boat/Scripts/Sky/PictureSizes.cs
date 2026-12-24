using System;

// How big the picture is drawn before it is spread over the screen (#1647), in hundredths of each side: whole, 85, 75 or 67. What the player chose in the menu stands; by itself (0) it is the size this graphics card was brought down to (PictureStepped), which another card does not take over, and at low detail never more than 75. High detail and a detail given on the command line, as the tools give it, draw it whole unless a size was chosen.
public static class PictureSizes
{
    public const int ByItself = 0, Whole = 100, LowDetail = 2;

    public static readonly int[] Steps = { Whole, 85, 75, 67 };

    public static int Known(int size) => Array.IndexOf(Steps, size) >= 0 ? size : ByItself;

    public static int StepOf(int size) => Math.Max(0, Array.IndexOf(Steps, size));

    public static int MenuPlace(int size) => Array.IndexOf(Steps, size) + 1;

    public static int AtMenuPlace(int place) => place <= 0 ? ByItself : Steps[Math.Min(place, Steps.Length) - 1];

    public static int Largest(int detail) => detail <= 0 ? LowDetail : 0;

    public static int StepByItself(int detail, bool detailGiven, int kept, string keptFor, string card)
    {
        bool stands = detail < 2 && !detailGiven && keptFor == card;
        return Math.Max(Largest(detail), stands ? StepOf(kept) : 0);
    }

    public static int Drawn(int chosen, int detail, bool detailGiven, int kept, string keptFor, string card) =>
        Known(chosen) != ByItself ? chosen : Steps[StepByItself(detail, detailGiven, kept, keptFor, card)];
}
