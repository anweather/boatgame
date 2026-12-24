using UnityEngine;

// What passes over or treads the grass handed to its shaders (K43, K45): the one writer of the rush of air under the great shadow (GrassWind.hlsl) and of the square the glowing tracks are trodden in with how bright they are (Tread.hlsl, the marks' own shader). Zero, and every blade stands as the wind has it.
public static class TreadShown
{
    static readonly int RushId = Shader.PropertyToID("_GreatRush"), RushSizeId = Shader.PropertyToID("_GreatRushSize"), RushWayId = Shader.PropertyToID("_GreatRushWay");
    static readonly int TexId = Shader.PropertyToID("_TreadTex"), RectId = Shader.PropertyToID("_TreadRect"), LightId = Shader.PropertyToID("_HoofLight");

    public static void Rushes(Vector2 centreOnGround, float strength, Vector2 way, Vector3 size)
    {
        Shader.SetGlobalVector(RushId, new Vector4(centreOnGround.x, centreOnGround.y, strength, 0f));
        Shader.SetGlobalVector(RushWayId, way);
        Shader.SetGlobalVector(RushSizeId, size);
    }

    public static void Trodden(Texture square, Vector2 corner, float side)
    {
        Shader.SetGlobalTexture(TexId, square);
        Shader.SetGlobalVector(RectId, new Vector4(corner.x, corner.y, 1f / side, 0f));
    }

    public static void Lit(float hoofs) => Shader.SetGlobalVector(LightId, new Vector4(hoofs, 0f, 0f, 0f));

    public static void Still() => Shader.SetGlobalVector(RushId, Vector4.zero);

    public static void Untrodden() => Shader.SetGlobalVector(RectId, Vector4.zero);
}
