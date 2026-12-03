using UnityEngine;

// The hulls' sea asked at the start of each physics step (T93), before any boat's own step, so the worker threads work it out while the rest of the step runs; the first hull to step waits on it (Hull.AskEarly). A hull whose places moved in between asks the sea itself, so the answers are the same to the bit.
[DefaultExecutionOrder(-90)]
public class HullsAhead : MonoBehaviour
{
    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    static HullsAhead instance;

    public static void Begin()
    {
        if (instance != null || !Application.isPlaying) return;
        var go = new GameObject("Hulls' sea ahead");
        DontDestroyOnLoad(go);
        instance = go.AddComponent<HullsAhead>();
    }

    void FixedUpdate()
    {
        using var cost = Cost.Of("HullsAhead.FixedUpdate");
        Hull.AskEarly(theSea.InScene);
    }
}
