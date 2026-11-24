using UnityEngine;

// A hull the sea is not drawn inside (B301): a boat hands the sea its shape (a table of its half-width by length and height, in its own frame) and where it lies each frame; the sea's shader discards its surface, foam and wake inside it. One hull at a time; Off when the boat is stowed.
public static class SeaKeptOut
{
    static readonly int ToLocal = Shader.PropertyToID("_SeaKeptOutToLocal"), Size = Shader.PropertyToID("_SeaKeptOutSize"), Halves = Shader.PropertyToID("_SeaKeptOutHalf"), Most = Shader.PropertyToID("_SeaKeptOutHalfMost");

    public static void Shape(Texture2D halves, float most)
    {
        Shader.SetGlobalTexture(Halves, halves);
        Shader.SetGlobalFloat(Most, most);
    }

    public static void Lies(Matrix4x4 worldToLocal, float length, float bottom, float top)
    {
        Shader.SetGlobalMatrix(ToLocal, worldToLocal);
        Shader.SetGlobalVector(Size, new Vector4(length, bottom, top, 1f));
    }

    public static void Off() => Shader.SetGlobalVector(Size, Vector4.zero);
}
