using UnityEngine;
using UnityEngine.Rendering;

// A hull the sea is not drawn inside (B301): a boat hands the sea its shape (a table of its half-width by length and height, in its own frame) and where it lies each frame; the sea's shader discards its surface, foam and wake inside it. One hull at a time; Off when the boat is stowed. The discard is compiled into the sea only for a camera within InsideSeenWithin of the hull, chosen as each camera begins to draw (F29): a shader that can discard costs an Apple GPU its hidden-surface removal over the whole sea, even where nothing is discarded.
public static class SeaKeptOut
{
    static readonly int ToLocal = Shader.PropertyToID("_SeaKeptOutToLocal"), Size = Shader.PropertyToID("_SeaKeptOutSize"), Halves = Shader.PropertyToID("_SeaKeptOutHalf"), Most = Shader.PropertyToID("_SeaKeptOutHalfMost");

    public static void Shape(Texture2D halves, float most)
    {
        Shader.SetGlobalTexture(Halves, halves);
        Shader.SetGlobalFloat(Most, most);
    }

    public const float InsideSeenWithin = 300f;
    static readonly GlobalKeyword Kept = GlobalKeyword.Create("SEA_KEPT_OUT");

    public static bool InsideSeen(Vector3 eye, Vector3 hull) => (eye - hull).sqrMagnitude < InsideSeenWithin * InsideSeenWithin;

    static bool lying, watching;
    static Vector3 hull;

    public static void Lies(Matrix4x4 worldToLocal, float length, float bottom, float top)
    {
        Shader.SetGlobalMatrix(ToLocal, worldToLocal);
        Shader.SetGlobalVector(Size, new Vector4(length, bottom, top, 1f));
        hull = worldToLocal.inverse.GetColumn(3);
        lying = true;
        if (watching) return;
        RenderPipelineManager.beginCameraRendering += Begins;
        watching = true;
    }

    public static void Off()
    {
        Shader.SetGlobalVector(Size, Vector4.zero);
        Shader.SetKeyword(Kept, false);
        lying = false;
    }

    static void Begins(ScriptableRenderContext context, Camera camera) => Shader.SetKeyword(Kept, lying && InsideSeen(camera.transform.position, hull));
}
