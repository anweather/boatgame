using UnityEngine;

// The camera's culling for a bent world (F27): every thing is drawn lower by the world's drop at its distance (Air.hlsl's WorldBent), so a thing standing just over the top of the view where the world is flat can be drawn inside it; the frustum Unity culls by is raised at its top by the angle the drop brings a thing down at the far plane, so nothing drawn in view is culled. A flat world culls by the camera's own frustum.
public static class BentCulling
{
    public static float Lift(IWorldShape shape, float far) => far > 0f ? Mathf.Atan(shape.Drop(far, 0f) / far) : 0f;

    public static void Cull(Camera cam, IWorldShape shape)
    {
        if (cam == null || cam.orthographic) return;
        float lift = Lift(shape, cam.farClipPlane);
        if (lift <= 0f)
        {
            cam.ResetCullingMatrix();
            return;
        }
        float n = cam.nearClipPlane, f = cam.farClipPlane;
        float half = Mathf.Deg2Rad * cam.fieldOfView * 0.5f;
        float down = Mathf.Tan(half), up = Mathf.Tan(Mathf.Min(half + lift, 1.5f)), side = down * cam.aspect;
        cam.cullingMatrix = Matrix4x4.Frustum(-n * side, n * side, -n * down, n * up, n, f) * cam.worldToCameraMatrix;
    }
}
