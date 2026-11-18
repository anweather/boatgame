// Seeing past the sail (B77): aboard, this player's own view draws the sail see-through where it is near the eye
// and near the view's middle (Shaders/SailSeeThrough.hlsl); every other camera, and every other player, sees it whole.
using UnityEngine;
using UnityEngine.Rendering;

public static class SailSeeThrough
{
    public const float ClearFrom = 3.5f;
    public const float WholeFrom = 7f;
    public const float MiddleClear = 0.2f;
    public const float MiddleWhole = 0.55f;
    public const float MostLeftOut = 0.8f;

    public static bool On = true;

    static readonly int Near = Shader.PropertyToID("_SailSeeThrough");
    static readonly int Middle = Shader.PropertyToID("_SailSeeThroughMiddle");

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Hook()
    {
        RenderPipelineManager.beginCameraRendering -= ForCamera;
        RenderPipelineManager.beginCameraRendering += ForCamera;
        Application.quitting -= Unhook;
        Application.quitting += Unhook;
        Shader.SetGlobalVector(Middle, new Vector4(MiddleClear, MiddleWhole, 0f, 0f));
    }

    static void Unhook()
    {
        RenderPipelineManager.beginCameraRendering -= ForCamera;
        Shader.SetGlobalVector(Near, Vector4.zero);
    }

    public static bool Sees(Camera camera) =>
        On && Application.isPlaying && camera != null && camera == Camera.main && camera.cameraType == CameraType.Game
        && Sailor.Mine != null && Sailor.Mine.Aboard;

    static void ForCamera(ScriptableRenderContext context, Camera camera)
    {
        Shader.SetGlobalVector(Near, new Vector4(Sees(camera) ? 1f : 0f, ClearFrom, WholeFrom, MostLeftOut));
    }
}
