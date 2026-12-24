using UnityEngine;

// The giant bird's shadow handed to the shaders (K43, GreatShadow.hlsl): the one writer of where its middle lies on the sea, the way it goes, the sun's slope, how its wings stand and its outline's picture (RocSquare). With none passing the first number's w is 0 and every shader steps over it.
public static class GreatShadowShown
{
    static Texture2D outline;

    public static void Outline()
    {
        if (outline == null) outline = new Texture2D(RocSquare.Wide, RocSquare.Deep, TextureFormat.RHalf, false, true) { name = "Great shadow", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.DontSave };
        outline.SetPixelData(System.Array.ConvertAll(RocSquare.Cells, Mathf.FloatToHalf), 0);
        outline.Apply(false, false);
        Shader.SetGlobalTexture("_GreatShadowTex", outline);
        Shader.SetGlobalVector("_GreatShadowFrame", GreatShadowNumbers.Frame);
    }

    public static void Lies(GreatShadowNumbers now)
    {
        Shader.SetGlobalVector("_GreatShadow", now.at);
        Shader.SetGlobalVector("_GreatShadowWay", now.way);
        Shader.SetGlobalVector("_GreatShadowWings", now.wings);
    }
}
