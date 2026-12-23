using UnityEngine;

// The clouds rimmed toward a low sun (experiment #1492, off by default; -cloud-rim <s> turns it on, s its strength, 1 when no number follows): looking toward a sun low in the sky a heap's thin edges, where little cloud stands between them and the sun, shine in a narrow forward lobe (RimLobe, RimThin) while its thick body, lit only by light scattered many times, goes dark (SkyCommon.hlsl RimBodyKept); whole with the sun low and gone as it climbs, as the gold's share (CloudGold.Share); the rim takes the sun's own colour, gold-white under -cloud-gold. SkyCommon.hlsl Clouds reads it as _CloudRim.
public static class CloudRim
{
    public const string Flag = "-cloud-rim";

    public const float RimLobe = 0.7f, RimGain = 1.0f, RimThin = 0.9f;

    public static float Strength(string[] args) => AllLooks.Strength(args, Flag);

    public static Vector4 Shown(float strength, float sunY) => new Vector4(strength * CloudGold.Share(sunY), RimLobe, RimGain, RimThin);
}
