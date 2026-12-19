// The boat workbench's eye (C179, ModuleScenes' "BoatWorkbench"): the game camera with the workbench's eye on it (WorkbenchEye), which stands it round one vessel, and the frame meter that films what it sees (FrameMeter.Record, tools/measure/boats/workbench.mjs).
using UnityEngine;

public class WorkbenchEyePart : ScenePart
{
    public override int Order => 1500;

    public override bool Wanted => false;

    public override void Lay(SceneBuild scene)
    {
        var cam = new GameObject("Main Camera") { tag = "MainCamera" };
        var camera = cam.AddComponent<Camera>();
        camera.nearClipPlane = 0.1f;
        camera.farClipPlane = 60000f;
        camera.fieldOfView = 50f;
        cam.AddComponent<AudioListener>();
        cam.AddComponent<WorkbenchEye>();
        cam.AddComponent<FrameMeter>();
        cam.transform.position = BoatWorkbenchPlan.Middle + new Vector3(0f, 12f, -60f);
    }
}
