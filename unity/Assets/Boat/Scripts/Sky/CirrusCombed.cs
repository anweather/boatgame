using System.Threading.Tasks;
using UnityEngine;

// The cirrus combed by the wind aloft (experiment #1491, off by default; -cirrus-combed turns it on): mares' tails of very different sizes in loose groups with open sky between, all swept the same way, more of them as the cover thickens ahead of a front, and a held sky's cirrus (a view's cirrus=) shown as held. Their shapes (CirrusWisps) are drawn off the main thread the first time the switch is on, which takes under a second; until then the old sheet shows. SkyCommon.hlsl CombedCirrus lays them across the sky.
public static class CirrusCombed
{
    public const string Flag = "-cirrus-combed";

    public static bool On = AllLooks.Strength(CommandLine.Given, Flag) > 0f;

    static readonly int Id = Shader.PropertyToID("_CirrusCombed"), WispsId = Shader.PropertyToID("_CirrusWisps");
    static Task<byte[]> drawing;
    static Texture2DArray wisps;

    public static void Set()
    {
        if (On && wisps == null) Draw();
        Shader.SetGlobalFloat(Id, On && wisps != null ? 1f : 0f);
    }

    static void Draw()
    {
        drawing ??= Task.Run(CirrusWisps.Texture);
        if (!drawing.IsCompleted) return;
        wisps = new Texture2DArray(CirrusWisps.Wide, CirrusWisps.High, CirrusWisps.Slices, TextureFormat.R8, true, true)
        {
            name = "Cirrus wisps", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear, anisoLevel = 8, hideFlags = HideFlags.HideAndDontSave
        };
        for (int slice = 0; slice < CirrusWisps.Slices; slice++) wisps.SetPixelData(drawing.Result, 0, slice, slice * CirrusWisps.Wide * CirrusWisps.High);
        wisps.Apply(true, true);
        drawing = null;
        Shader.SetGlobalTexture(WispsId, wisps);
    }
}
