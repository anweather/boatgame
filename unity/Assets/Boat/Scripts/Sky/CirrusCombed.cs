using System.Threading.Tasks;
using UnityEngine;

// The cirrus combed by the wind aloft (experiment #1491, off by default; -cirrus-combed turns it on): mares' tails of very different sizes in loose groups with open sky between, all swept the same way, more of them as the cover thickens ahead of a front, and a held sky's cirrus (a view's cirrus=) shown as held. Their shapes (CirrusWisps for those high up, CirrusFalls for those seen from the side, low in the sky) are drawn off the main thread the first time the switch is on, which takes under a second; until then the old sheet shows. SkyCommon.hlsl CombedCirrus lays them across the sky.
public static class CirrusCombed
{
    public const string Flag = "-cirrus-combed";

    public static bool On = CommandLine.Has(Flag);

    static readonly int Id = Shader.PropertyToID("_CirrusCombed"), WispsId = Shader.PropertyToID("_CirrusWisps"), FallsId = Shader.PropertyToID("_CirrusFalls");
    static Task<byte[]> drawing, drawingFalls;
    static Texture2D wisps, falls;

    public static void Set()
    {
        if (On && wisps == null) Draw();
        Shader.SetGlobalFloat(Id, On && wisps != null ? 1f : 0f);
    }

    static void Draw()
    {
        drawing ??= Task.Run(CirrusWisps.Texture);
        drawingFalls ??= Task.Run(CirrusFalls.Texture);
        if (!drawing.IsCompleted || !drawingFalls.IsCompleted) return;
        falls = Made("Cirrus falls", CirrusFalls.Columns * CirrusFalls.Wide, CirrusFalls.Rows * CirrusFalls.High, TextureFormat.RG16, drawingFalls.Result);
        wisps = Made("Cirrus wisps", CirrusWisps.Columns * CirrusWisps.Wide, CirrusWisps.Rows * CirrusWisps.High, TextureFormat.R8, drawing.Result);
        drawing = drawingFalls = null;
        Shader.SetGlobalTexture(FallsId, falls);
        Shader.SetGlobalTexture(WispsId, wisps);
    }

    static Texture2D Made(string name, int wide, int high, TextureFormat format, byte[] drawn)
    {
        var made = new Texture2D(wide, high, format, true, true)
        {
            name = name, wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear, anisoLevel = 8, hideFlags = HideFlags.HideAndDontSave
        };
        made.SetPixelData(drawn, 0);
        made.Apply(true, true);
        return made;
    }
}
