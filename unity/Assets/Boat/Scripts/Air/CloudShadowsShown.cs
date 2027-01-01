using UnityEngine;

// The clouds' shadows handed to the shaders (R15, CloudShadow.hlsl): the one writer of the sky's picture of how much of the sun gets through the clouds round the view (_CloudShadowTex, _CloudShadowRect) and over the view itself (_CloudShadowHere), and how far the eye is over the clouds, by which their shadows fade (_CloudShadowOver); the sky makes the picture and hands it here.
public static class CloudShadowsShown
{
    public static readonly int TexId = Shader.PropertyToID("_CloudShadowTex"), RectId = Shader.PropertyToID("_CloudShadowRect"), HereId = Shader.PropertyToID("_CloudShadowHere"), OverId = Shader.PropertyToID("_CloudShadowOver");

    public static void Picture(Texture shadows, Vector4 rect)
    {
        Shader.SetGlobalTexture(TexId, shadows);
        Shader.SetGlobalVector(RectId, rect);
    }

    public static void Here(float through) => Shader.SetGlobalFloat(HereId, through);

    public static void Over(float share) => Shader.SetGlobalFloat(OverId, share);

    public static void None() => Shader.SetGlobalVector(RectId, Vector4.zero);
}
