using UnityEngine;

// The coals of the kit's fires told how they glow (EmberLight): how much the day takes of it, and how far the fires nearest the eye have burnt down (EmberBook).
public sealed class EmbersShown : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        var go = new GameObject("Embers") { hideFlags = HideFlags.DontSave };
        DontDestroyOnLoad(go);
        go.AddComponent<EmbersShown>();
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("EmbersShown.LateUpdate");
        var cam = Camera.main;
        if (cam == null) return;
        EmberLight.Show(cam.transform.position, GameClock.Now, SkyInScene.Handed.Here ? Torches.Daylight(SkyInScene.Handed.Hour) : 0f);
    }
}
