using UnityEngine;
using UnityEngine.Rendering;

// Third person (B244): one's own camera draws from behind its body, for the picture only. Sailor puts the camera at the eyes as ever, so what is looked at, taken hold of and aimed at is the eyes'; just before the camera draws, it is moved to where Sailor.DrawnFrom says, and put back at the eyes once it has drawn.
public static class ThirdPersonView
{
    static Camera moved;
    static Vector3 eyesAt;
    static Quaternion eyesTurn;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Hook()
    {
        RenderPipelineManager.beginCameraRendering -= Before;
        RenderPipelineManager.beginCameraRendering += Before;
        RenderPipelineManager.endCameraRendering -= After;
        RenderPipelineManager.endCameraRendering += After;
        Application.quitting -= Unhook;
        Application.quitting += Unhook;
    }

    static void Unhook()
    {
        RenderPipelineManager.beginCameraRendering -= Before;
        RenderPipelineManager.endCameraRendering -= After;
    }

    public static bool Draws(Camera camera)
    {
        var me = Sailor.Mine;
        return Application.isPlaying && camera != null && camera.cameraType == CameraType.Game && me != null && me.isActiveAndEnabled && me.view == camera && me.ThirdPersonNow;
    }

    static void Before(ScriptableRenderContext context, Camera camera)
    {
        if (moved != null || !Draws(camera)) return;
        var t = camera.transform;
        eyesAt = t.position;
        eyesTurn = t.rotation;
        moved = camera;
        t.SetPositionAndRotation(Sailor.Mine.DrawnFrom, eyesTurn);
    }

    static void After(ScriptableRenderContext context, Camera camera)
    {
        if (camera != moved) return;
        camera.transform.SetPositionAndRotation(eyesAt, eyesTurn);
        moved = null;
    }

    public static Vector3 DrawnAt(Camera camera) => moved == camera ? camera.transform.position : Draws(camera) ? Sailor.Mine.DrawnFrom : camera.transform.position;

    public static Vector3 Seen(Camera camera, Vector3 world)
    {
        if (moved == camera || !Draws(camera)) return camera.WorldToScreenPoint(world);
        var t = camera.transform;
        Vector3 at = t.position;
        var turn = t.rotation;
        t.SetPositionAndRotation(Sailor.Mine.DrawnFrom, turn);
        var seen = camera.WorldToScreenPoint(world);
        t.SetPositionAndRotation(at, turn);
        return seen;
    }
}
