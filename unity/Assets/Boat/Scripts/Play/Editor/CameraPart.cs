// The camera's scene part (R02): the main camera, its near plane close (the view is inside a body, beside hulls and logs) and its far plane past the flat sea's corner, the listener, and the overview camera that follows the helm's boat.
using UnityEngine;

public class CameraPart : ScenePart
{
    public override int Order => 1200;

    public override void Lay(SceneBuild scene)
    {
        var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
        var cam = camGo.AddComponent<Camera>();
        cam.nearClipPlane = 0.05f;
        cam.farClipPlane = Reach.CameraFar;
        camGo.AddComponent<AudioListener>();
        var overview = camGo.AddComponent<BoatCamera>();
        overview.helm = scene.Get<Helm>("helm");
        camGo.transform.SetPositionAndRotation(new Vector3(0f, 5f, -16f), Quaternion.Euler(12f, 0f, 0f));
        scene.Put("camera", cam);
        scene.Put("overview", overview);
    }
}
