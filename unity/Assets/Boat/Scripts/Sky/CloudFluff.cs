// The heaped clouds made fluffier (experiment #1518, on since D65; -cloud-fluff <s> sets its strength, -not cloud-fluff leaves it out): a fair sky's cloud gathered into fewer, larger, taller heaps, and billows at three sizes eat into a heap's outline (SkyCommon.hlsl Fluff, the larger also in the march toward the sun, so each lump is lit on its sunward side and shaded on the other) and the light inside the heap is shaded deeper; SkyCommon.hlsl reads it as _CloudFluff (Sky.cs sets it).
public static class CloudFluff
{
    public const string Flag = "-cloud-fluff";

    public static float Strength = Asked(CommandLine.Given);

    public static float Asked(string[] args) => AllLooks.Strength(args, Flag, most: 1f);

    public const float BlendKept = 0.6f;

    public const float CeilingLeast = 1f;

    public static float FreshSoft => Strength > 0f ? 1f : 0f;

    public static float Blended(float blend) => Strength > 0f ? blend * BlendKept : blend;
}
