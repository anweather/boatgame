using UnityEngine;

// The cirrus combed by the wind aloft (experiment #1491, off by default; -cirrus-combed turns it on): the cirrus streaked along the steering wind (_CloudWindDir) into long fibres with hooked ends, longer and fuller as its cover thickens ahead of a front, and a held sky's cirrus (a view's cirrus=) shown as held; SkyCommon.hlsl CirrusCover reads it as _CirrusCombed.
public static class CirrusCombed
{
    public const string Flag = "-cirrus-combed";

    public static bool On = CommandLine.Has(Flag);

    static readonly int Id = Shader.PropertyToID("_CirrusCombed");

    public static void Set() => Shader.SetGlobalFloat(Id, On ? 1f : 0f);
}
