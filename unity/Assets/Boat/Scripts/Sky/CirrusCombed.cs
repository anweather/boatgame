using System.Threading.Tasks;
using UnityEngine;

// The cirrus combed by the wind aloft (experiment #1491, drawn anew in #1518, off by default; -cirrus-combed turns it on): fine curved threads of ice in loose bands high over the weather, none on a fair day, more of them through the day before a front till they are a veil, and a held sky's cirrus (a view's cirrus=) shown as held. Their threads (CirrusWisps) are drawn off the main thread the first time the switch is on; until then the old sheet shows. CombedCirrus.hlsl lays them across the sky.
public static class CirrusCombed
{
    public const string Flag = "-cirrus-combed";

    public static bool On = AllLooks.Strength(CommandLine.Given, Flag) > 0f;

    static readonly int Id = Shader.PropertyToID("_CirrusCombed"), WispsId = Shader.PropertyToID("_CirrusWisps");
    static Task<byte[]> drawing;
    static Texture2D wisps;

    public static void Set()
    {
        if (On && wisps == null) Draw();
        Shader.SetGlobalFloat(Id, On && wisps != null ? 1f : 0f);
    }

    static void Draw()
    {
        drawing ??= Task.Run(CirrusWisps.Texture);
        if (!drawing.IsCompleted) return;
        wisps = new Texture2D(CirrusWisps.Wide, CirrusWisps.High, TextureFormat.RG16, true, true)
        {
            name = "Cirrus wisps", wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Trilinear, anisoLevel = 8, hideFlags = HideFlags.HideAndDontSave
        };
        wisps.SetPixelData(drawing.Result, 0);
        wisps.Apply(true, true);
        drawing = null;
        Shader.SetGlobalTexture(WispsId, wisps);
    }
}
