using UnityEngine;

// The sea of cloud seen from above (experiment #1490, on since D65; -cloud-sea <s> sets its strength, -not cloud-sea leaves it out): with the eye over the clouds' base the clouds below the horizon are traced too and laid over the sea (CloudPass.shader Over), their valleys shaded by less sky light low in a heap and their edges facing away from the sun darkened; SkyCommon.hlsl reads it as _CloudSea (Sky.cs sets it). From up there the kept picture is held against the new trace's grain (HeldFromAbove, the share of the blend a pixel not traced this frame takes): the clamp that keeps a cloud from smearing under a sailing eye left soft squares and specks along the towers. Whoever stands a mountain up through the clouds sets Sky.mountainStands, and the floor meets its rock where it lies; off, nothing of that is compiled in.
public static class CloudSea
{
    public const string Flag = "-cloud-sea";

    public static readonly float Strength = Asked(CommandLine.Given);

    public const float CeilingLeast = 0.5f, HeldFromAbove = 0.33f, BlendFromAbove = 0.06f, StruckBlend = 0.8f;

    public static bool SeenFrom(float eye, float cloudBase) => Strength > 0f && eye > cloudBase;

    public static float Untraced(bool light, bool above, bool struck = false) => light ? CloudsLight.UntracedShare : above ? struck ? 1f : HeldFromAbove : 0f;

    public static float Blend(bool light, bool above, float asked, bool struck = false) => above && !light ? struck ? StruckBlend : Mathf.Min(asked, BlendFromAbove) : asked;

    public static float Asked(string[] args) => AllLooks.Strength(args, Flag);
}
