using System.Collections.Generic;
using UnityEngine;

// The shades by lamplight handed to the shaders once a frame, last of all that moves (-shade-by-lamplight, #1739; LampShades chooses, Shaders/LampShade.hlsl draws): the lamps are the game's own lights that have no shadow of their own (Burns), the fires and lamps of the rooms near the view (IndoorLight) and the lamps of a town (CanopyLight). While no lamp has a shade near the eye, and always at low detail, the word is off and nothing of it is compiled in.
[DefaultExecutionOrder(30000)]
public sealed class LampShadesShown : MonoBehaviour
{
    public const float RoomReach = 7f, FromLight = 0.02f;

    static readonly int AtId = Shader.PropertyToID("_ShadeLampAt"), OfId = Shader.PropertyToID("_ShadeLampOf"), AId = Shader.PropertyToID("_ShadeShapeA"), BId = Shader.PropertyToID("_ShadeShapeB"), CId = Shader.PropertyToID("_ShadeShapeC"), BrightId = Shader.PropertyToID("_ShadeLampBright"), WaysId = Shader.PropertyToID("_ShadeWays");
    static readonly List<Light> burning = new();

    readonly List<LampShades.Lamp> lamps = new();
    readonly LampShades.Drawn drawn = new();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (!LampShades.Switched) return;
        var go = new GameObject("Shades by lamplight") { hideFlags = HideFlags.DontSave };
        DontDestroyOnLoad(go);
        go.AddComponent<LampShadesShown>();
    }

    public static void Burns(Light light)
    {
        if (LampShades.Switched) burning.Add(light);
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("LampShadesShown.LateUpdate");
        var cam = Camera.main;
        lamps.Clear();
        if (cam != null && Settings.Detail > 0 && LampShades.Any) Gather(cam.transform.position);
        drawn.lamps = drawn.shapes = 0;
        if (lamps.Count > 0) LampShades.Lay(lamps, cam.transform.position, (float)(GameClock.Now % 1000.0), drawn);
        LooksCompiled.LampShade(drawn.lamps > 0);
        if (drawn.lamps == 0) return;
        Shader.SetGlobalVectorArray(AtId, drawn.at);
        Shader.SetGlobalVectorArray(OfId, drawn.of);
        Shader.SetGlobalVectorArray(AId, drawn.a);
        Shader.SetGlobalVectorArray(BId, drawn.b);
        Shader.SetGlobalVectorArray(CId, drawn.c);
        Shader.SetGlobalVector(BrightId, new Vector4(drawn.bright[0], drawn.bright[1], drawn.bright[2], drawn.bright[3]));
        Shader.SetGlobalVectorArray(WaysId, drawn.ways);
    }

    void Gather(Vector3 eye)
    {
        for (int i = burning.Count - 1; i >= 0; i--)
        {
            var light = burning[i];
            if (light == null) burning.RemoveAt(i);
            else if (light.isActiveAndEnabled && light.shadows == LightShadows.None && light.intensity > FromLight) lamps.Add(new LampShades.Lamp(light.transform.position, light.range, light.intensity));
        }
        IndoorLight.Burning(lamps, RoomReach);
        CanopyLight.Burning(lamps, eye, LampShades.Seen);
    }

    void OnDestroy() => LooksCompiled.LampShade(false);
}
