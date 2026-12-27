using UnityEngine;

// The shell in the corner while this player's microphone is in play (MicShell), drawn with OnGUI over the game and the menu alike, made as the scene loads: it asks the session (IPlayTogether.Mic) and draws one small texture, or nothing.
public sealed class MicShown : MonoBehaviour
{
    readonly Texture2D[] shells = new Texture2D[2];
    MicIs was;
    float changed;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        var go = new GameObject("The shell in the corner");
        DontDestroyOnLoad(go);
        go.AddComponent<MicShown>();
    }

    void Awake() => useGUILayout = false;

    void OnGUI()
    {
        using var cost = Cost.Of("MicShown.OnGUI");
        if (Event.current.type != EventType.Repaint) return;
        var mic = Peers.Session != null ? Peers.Session.Mic : MicIs.Off;
        if (mic != was) (was, changed) = (mic, GameClock.RealFrameTime);
        if (mic == MicIs.Off) return;
        bool open = mic == MicIs.Open;
        float scale = Mathf.Max(1f, Screen.height / 1080f), size = MicShell.Size * scale, off = MicShell.FromTheCorner * scale;
        var at = new Vector2(off + size * 0.5f, Screen.height - off - size * 0.5f);
        var shell = shells[open ? 1 : 0] ??= Made(open);
        float alpha = MicShell.Alpha(open, GameClock.RealFrameTime - changed);
        GUI.color = new Color(0f, 0f, 0f, alpha * 0.5f);
        ScreenMarks.Round(at + Vector2.one * scale, size, shell);
        GUI.color = ScreenMarks.Warm(alpha);
        ScreenMarks.Round(at, size, shell);
        GUI.color = Color.white;
    }

    void OnDestroy()
    {
        foreach (var s in shells)
            if (s != null) Destroy(s);
    }

    static Texture2D Made(bool open)
    {
        const int n = MicShell.Dots;
        var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { hideFlags = HideFlags.DontSave, wrapMode = TextureWrapMode.Clamp };
        var px = new Color32[n * n];
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++) px[y * n + x] = new Color(1f, 1f, 1f, MicShell.Covers(open, (x + 0.5f) / n, (y + 0.5f) / n));
        t.SetPixels32(px);
        t.Apply(false, true);
        return t;
    }
}
