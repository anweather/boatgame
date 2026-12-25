using UnityEngine;

// Puts the most pictures a second (PicturePace) to Unity, asked again twice a second: the menu open or not, the computer on its battery or not, the player's own number. Not in the Editor, nor in a run with fixed frames or a folder of its own, as every tool's is, nor where something else has set a limit of its own.
public sealed class PicturePaced : MonoBehaviour
{
    float next;
    int put = PicturePace.AllItCan;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (Application.isEditor || !GameFolder.PlayersOwn) return;
        var go = new GameObject("Pictures a second");
        DontDestroyOnLoad(go);
        go.AddComponent<PicturePaced>();
    }

    void Update()
    {
        using var cost = Cost.Of("PicturePaced.Update");
        if (GameClock.FramesFixed || GameClock.RealFrameTime < next || Application.targetFrameRate != put) return;
        next = GameClock.RealFrameTime + 0.5f;
        int most = PicturePace.Most(Settings.Pictures, PauseMenu.Open, SystemInfo.batteryStatus == BatteryStatus.Discharging);
        if (most == put) return;
        Application.targetFrameRate = put = most;
    }
}
