using UnityEngine;

// The cirrus combed by the wind aloft (experiment #1491, off by default; -cirrus-combed turns it on): soft fibrous streaks along the steering wind (_CloudWindDir), gathered in bands and clumps, more and longer as the cover thickens ahead of a front, and a held sky's cirrus (a view's cirrus=) shown as held; SkyCommon.hlsl CombedCirrus reads it as _CirrusCombed.
public static class CirrusCombed
{
    public const string Flag = "-cirrus-combed";

    public static bool On = CommandLine.Has(Flag);

    static readonly int Id = Shader.PropertyToID("_CirrusCombed");

    public static void Set() => Shader.SetGlobalFloat(Id, On ? 1f : 0f);
}
