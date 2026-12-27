using System;

// The clouds made light for a weak graphics card (#1647): on at the menu's low detail, on a machine whose graphics card is weak (CloudsChoice), for the rest of a session in which the card stayed slow with the smallest picture (CloudsWatched, Settings.CloudsSlowThisSession: never kept) or with -clouds-light. Each frame traces one pixel in sixteen of the clouds' half-size picture, not one in four, and gathers it over sixteen frames; the march's steps are longer (StepScale) and a ray may look at the clouds only so many times (StepsMost: at 56 the last steps of a long look through thin cloud were some thirteen times as long, and stood in it as level stripes; the reflection keeps 56, ReflectedMost). CloudFeature sets it; CloudPass.shader and SkyCommon.hlsl Clouds read it.
public static class CloudsLight
{
    public const string Flag = "-clouds-light";

    public const int Sparse = 4;
    public const float StepScale = 0.7f, StepsMost = 72f, ReflectedMost = 56f, Blend = 0.2f, RaysBlend = 0.15f, UntracedShare = 0.1f;

    static readonly int[] Order = { 0, 10, 2, 8, 5, 15, 7, 13, 1, 11, 3, 9, 4, 14, 6, 12 };

    public static bool Asked = CommandLine.Has(Flag);

    public static bool Chosen, FullByCard;

    public static bool On => Asked || Chosen;

    public static float ReflectedStepsMost(float stepScale) => On ? ReflectedMost * stepScale / StepScale : 0f;

    public static void Choose(int detail, bool detailGiven, bool slowThisSession, string vendor, string card, int megabytes)
    {
        bool byCard = detail == 1 && !detailGiven;
        Chosen = detail == 0 || byCard && (slowThisSession || CloudsChoice.LightOn(vendor, card, megabytes));
        FullByCard = byCard && !Chosen;
    }

    public static (int x, int y) Turn(int frame)
    {
        int at = Order[(frame % Order.Length + Order.Length) % Order.Length];
        return (at % Sparse, at / Sparse);
    }
}
