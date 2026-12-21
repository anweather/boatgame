using System.Globalization;
using UnityEngine;

// The clouds' shine at a low sun and the cirrus combed by the wind aloft, each an experiment behind its own switch, off by default (#1490, #1491, #1492): -cloud-silver <s> a forward lobe that rims thin cloud toward the sun in silver, -cloud-powder <s> the thin edges facing away from the sun darkened, -cloud-valleys <s> less sky light low in the cloud so the valleys between tops shade, -cirrus-combed streaks the cirrus along the wind aloft with hooked ends; SkyCommon.hlsl reads them as _CloudShine.
public static class CloudShine
{
    public const string SilverFlag = "-cloud-silver", PowderFlag = "-cloud-powder", ValleysFlag = "-cloud-valleys", CombedFlag = "-cirrus-combed";
    public const float SilverByDefault = 0.04f, PowderByDefault = 0.6f, ValleysByDefault = 0.7f;

    public static Vector4 Shown = new(Given(SilverFlag, SilverByDefault), Given(PowderFlag, PowderByDefault), Given(ValleysFlag, ValleysByDefault), CommandLine.Has(CombedFlag) ? 1f : 0f);

    static readonly int Id = Shader.PropertyToID("_CloudShine");

    public static void Set() => Shader.SetGlobalVector(Id, Shown);

    static float Given(string name, float asked)
    {
        var args = CommandLine.Given;
        int at = System.Array.IndexOf(args, name);
        if (at < 0) return 0f;
        if (at + 1 < args.Length && float.TryParse(args[at + 1], NumberStyles.Float, CultureInfo.InvariantCulture, out float f)) return f;
        return asked;
    }
}
