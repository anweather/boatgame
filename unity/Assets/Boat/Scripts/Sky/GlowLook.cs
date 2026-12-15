// The glow (X36): how bright light spills into the air round what is past white (a fire's core, the sun, lightning), Unity's bloom set from these numbers by GlowShown; only what is past white glows, so a white cloud or a sunlit sail does not.
public static class GlowLook
{
    public const float Threshold = 1.2f, Intensity = 0.25f, Scatter = 0.5f;

    public const int MostSteps = 6;

    public const string Off = "-no-glow";

    public static bool Wanted(string[] args) => System.Array.IndexOf(args, Off) < 0;
}
