using System;

// The clouds made light for a weak graphics card (#1647): on at the menu's low detail, on a machine whose graphics card is weak (CloudsChoice) or with -clouds-light. Each frame traces one pixel in sixteen of the clouds' half-size picture, not one in four, and gathers it over sixteen frames; the march's steps are longer (StepScale) and a ray may look at the clouds only so many times (StepsMost). CloudFeature sets it; CloudPass.shader and SkyCommon.hlsl Clouds read it. Their march asks the card for several places of a ray at once (Together, Shaders/CloudsTogether.hlsl) while every look is drawn and the eye is under the clouds; -clouds-together 0 puts the march of a step at a time back, 2 gives the full clouds the new one too. That march takes its short steps longer the deeper it is in a cloud (Few), each ray's start spread evenly among its neighbours'; -clouds-steps 56 puts the shorter ones back.
public static class CloudsLight
{
    public const string Flag = "-clouds-light";

    public const string TogetherFlag = "-clouds-together";

    public const string StepsFlag = "-clouds-steps";

    public const int Sparse = 4;
    public const float StepScale = 0.7f, StepsMost = 56f, Blend = 0.2f, RaysBlend = 0.15f, UntracedShare = 0.1f;

    public readonly struct Steps
    {
        public readonly float scale, most, first, grows, even;

        public Steps(float scale, float most, float first, float grows, float even)
        {
            this.scale = scale;
            this.most = most;
            this.first = first;
            this.grows = grows;
            this.even = even;
        }
    }

    public static readonly Steps Full = new(1f, 0f, 1f, 0.07f, 0f), Many = new(StepScale, StepsMost, 1f, 0.07f, 0f), Few = new(0.5f, 28f, 0.65f, 0.2f, 1f);

    public static readonly float StepsAsked = CommandLine.Strength(CommandLine.Given, StepsFlag, Few.most);

    public static Steps Taken(float asked, bool light, bool together) => !light ? Full : together && asked < Many.most ? Few : Many;

    static readonly int[] Order = { 0, 10, 2, 8, 5, 15, 7, 13, 1, 11, 3, 9, 4, 14, 6, 12 };

    public static bool Asked = CommandLine.Has(Flag);

    public const float ForNone = 0f, ForTheLight = 1f, ForBoth = 2f;

    public static readonly float TogetherFor = CommandLine.Strength(CommandLine.Given, TogetherFlag, ForTheLight, ForBoth);

    public static bool Chosen, FullByCard;

    public static bool On => Asked || Chosen;

    public static float ReflectedStepsMost(float stepScale) => On ? StepsMost * stepScale / StepScale : 0f;

    public static bool Together(float asked, bool light, string looks, float fluff, float eye, float cloudBase) =>
        asked >= (light ? ForTheLight : ForBoth) && looks == SkyLooks.All && fluff == 1f && eye < cloudBase;

    public static void Choose(int detail, bool detailGiven, bool keptLight, string vendor, string card, int megabytes)
    {
        bool byCard = detail == 1 && !detailGiven;
        Chosen = detail == 0 || byCard && (keptLight || CloudsChoice.LightOn(vendor, card, megabytes));
        FullByCard = byCard && !Chosen;
    }

    public static (int x, int y) Turn(int frame)
    {
        int at = Order[(frame % Order.Length + Order.Length) % Order.Length];
        return (at % Sparse, at / Sparse);
    }
}
