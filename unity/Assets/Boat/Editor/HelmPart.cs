// The helm's scene part (R02): the helm with the boats at the start, the debug panel, the frame meter (F3, and the benchmark of a build), the measurer of a stretch of play (Probe), the menu (Esc) and the hurrying of the game.
using UnityEditor;
using UnityEngine;

public class HelmPart : ScenePart
{
    public override int Order => 1100;

    public override void Lay(SceneBuild scene)
    {
        var helmGo = new GameObject("Helm");
        var helm = helmGo.AddComponent<Helm>();
        helm.boats = scene.Get<Boat[]>("boats");
        helmGo.AddComponent<HelmHud>().helm = helm;
        helmGo.AddComponent<FrameMeter>();
        helmGo.AddComponent<Probe>();
        helmGo.AddComponent<PauseMenu>();
        helmGo.AddComponent<Hurrying>();
        PlayerSettings.enableFrameTimingStats = true;
        scene.Put("helm", helm);
    }
}
