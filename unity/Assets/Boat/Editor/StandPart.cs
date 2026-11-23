// A module scene's own view (R06): a camera standing still at a place, looking at another, with nothing of the player's or the helm's; never in the sailing test (Wanted false), laid only by a module scene's list (ModuleScenes).
using UnityEngine;

public class StandPart : ScenePart
{
    readonly Vector3 at, toward;

    public StandPart() : this(new Vector3(0f, 5f, -16f), Vector3.zero) { }

    public StandPart(Vector3 at, Vector3 toward)
    {
        this.at = at;
        this.toward = toward;
    }

    public static StandPart Facing(Vector2 middle, float off, float up) => new(new Vector3(middle.x, up, middle.y - off), new Vector3(middle.x, 0f, middle.y));

    public override int Order => 1200;

    public override bool Wanted => false;

    public override void Lay(SceneBuild scene)
    {
        var go = new GameObject("Main Camera") { tag = "MainCamera" };
        var cam = go.AddComponent<Camera>();
        cam.nearClipPlane = 0.05f;
        cam.farClipPlane = Reach.CameraFar;
        go.AddComponent<AudioListener>();
        go.transform.SetPositionAndRotation(at, Quaternion.LookRotation(toward - at, Vector3.up));
        scene.Put("camera", cam);
    }
}
