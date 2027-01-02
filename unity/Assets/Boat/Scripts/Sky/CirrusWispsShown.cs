using System.Threading.Tasks;
using UnityEngine;

// Hands the combed cirrus (CirrusCombed) its drawings: the threads' one repeating tile drawn once on a worker (CirrusWisps) and given to the sky's shaders, the look on only when they are there.
public static class CirrusWispsShown
{
    static readonly int Id = Shader.PropertyToID("_CirrusCombed"), WispsId = Shader.PropertyToID("_CirrusWisps");
    static Task<byte[]> drawing;
    static Texture2D wisps;

    public static void Set()
    {
        if (CirrusCombed.On && wisps == null) Draw();
        Shader.SetGlobalFloat(Id, CirrusCombed.On && wisps != null ? 1f : 0f);
    }

    static void Draw()
    {
        if (drawing == null) Shader.SetGlobalTexture(WispsId, Texture2D.blackTexture);
        drawing ??= LowWork.Run(CirrusWisps.Texture);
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
