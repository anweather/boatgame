using UnityEngine;

// The heaped clouds made fluffier (experiment #1518, off by default; -cloud-fluff <s> turns it on, s its strength, 1 when no number follows): a fair sky's cloud gathered into fewer, larger, taller heaps, and billows at three sizes eat into a heap's outline (SkyCommon.hlsl Fluff, the larger also in the march toward the sun, so each lump is lit on its sunward side and shaded on the other) and the light inside the heap is shaded deeper; SkyCommon.hlsl reads it as _CloudFluff.
public static class CloudFluff
{
    public const string Flag = "-cloud-fluff";

    public static float Strength = Asked(CommandLine.Given);

    static readonly int Id = Shader.PropertyToID("_CloudFluff");

    public static float Asked(string[] args)
    {
        int at = System.Array.IndexOf(args, Flag);
        if (at < 0) return 0f;
        if (at + 1 < args.Length && float.TryParse(args[at + 1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float s)) return Mathf.Max(0f, s);
        return 1f;
    }

    public const float BlendKept = 0.6f;

    public const float CeilingLeast = 1f;

    public static float Blended(float blend) => Strength > 0f ? blend * BlendKept : blend;

    public static void Set() => Shader.SetGlobalFloat(Id, Strength);
}
