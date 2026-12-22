using UnityEngine;

// The sea of cloud seen from above (experiment #1490, off by default; -cloud-sea <s> turns it on, s its strength, 1 when no number follows): with the eye over the clouds' base the clouds below the horizon are traced too and laid over the sea (CloudPass.shader Over), their valleys shaded by less sky light low in a heap and their edges facing away from the sun darkened; SkyCommon.hlsl reads it as _CloudSea.
public static class CloudSea
{
    public const string Flag = "-cloud-sea";

    public static float Strength = Asked(CommandLine.Given);

    public const float CeilingLeast = 0.5f;

    static readonly int Id = Shader.PropertyToID("_CloudSea");

    public static float Asked(string[] args)
    {
        int at = System.Array.IndexOf(args, Flag);
        if (at < 0) return 0f;
        if (at + 1 < args.Length && float.TryParse(args[at + 1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float s)) return Mathf.Max(0f, s);
        return 1f;
    }

    public static void Set() => Shader.SetGlobalFloat(Id, Strength);
}
