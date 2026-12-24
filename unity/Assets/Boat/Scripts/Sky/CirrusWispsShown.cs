using System.Threading.Tasks;
using UnityEngine;

// Hands the combed cirrus (CirrusCombed) its drawings: the wisps' texture array drawn once on a worker (CirrusWisps) and given to the sky's shaders, the look on only when they are there.
public static class CirrusWispsShown
{
    static readonly int Id = Shader.PropertyToID("_CirrusCombed"), WispsId = Shader.PropertyToID("_CirrusWisps");
    static Task<byte[]> drawing;
    static Texture2DArray wisps;

    public static void Set()
    {
        if (CirrusCombed.On && wisps == null) Draw();
        Shader.SetGlobalFloat(Id, CirrusCombed.On && wisps != null ? 1f : 0f);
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
