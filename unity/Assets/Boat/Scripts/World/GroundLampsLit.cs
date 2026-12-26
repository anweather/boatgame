using System.Collections.Generic;
using UnityEngine;

// The lamps' light on the ground (GroundLamps): whoever hangs a lamp with a light of Unity's own names it once (Hang; one beside a city's paving with its light fitted to it, GroundLamps.FittedTo), and those burning nearest the eye are held in the fires' slots nobody needs (FireLights.Lamps), so the ground, its grass and the rock by a lamp are lit as the paving and the posts are. By day, and with no lamp near, nothing is held.
[DefaultExecutionOrder(600)]
public sealed class GroundLampsLit : MonoBehaviour
{
    static readonly List<(Light light, LampFit fit)> hung = new();

    readonly int[] nearest = new int[FireLights.Slots + 1];
    readonly (Light light, LampFit fit)[] picked = new (Light, LampFit)[FireLights.Slots + 1];
    readonly float[] away = new float[FireLights.Slots + 1];
    readonly Vector4[] at = new Vector4[FireLights.Slots], of = new Vector4[FireLights.Slots];
    int found;
    float nextPick;

    public static void Hang(Light light) => Hang(light, GroundLamps.Usual);

    public static void Hang(Light light, LampFit fit) => hung.Add((light, fit));

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Begin() => DontDestroyOnLoad(new GameObject("Lamps on the ground").AddComponent<GroundLampsLit>().gameObject);

    void Pick(Vector3 eye)
    {
        found = 0;
        hung.RemoveAll(l => l.light == null);
        for (int i = 0; i < hung.Count; i++)
            if (hung[i].light.isActiveAndEnabled) found = GroundLamps.Put(nearest, away, found, i, (hung[i].light.transform.position - eye).magnitude);
        for (int k = 0; k < found; k++) picked[k] = hung[nearest[k]];
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("GroundLampsLit.LateUpdate");
        if (hung.Count == 0) return;
        var cam = Camera.main;
        if (cam == null) return;
        var eye = cam.transform.position;
        if (GameClock.Reached(nextPick))
        {
            nextPick = GameClock.Next(GroundLamps.PicksEvery);
            Pick(eye);
        }
        int free = FireLights.Free(eye), lit = 0;
        float next = found > free && picked[free].light != null ? (picked[free].light.transform.position - eye).magnitude : GroundLamps.Within;
        for (int k = 0; k < found && lit < free; k++)
        {
            var (lamp, fit) = picked[k];
            if (lamp == null || !lamp.isActiveAndEnabled) continue;
            var p = lamp.transform.position;
            var light = lamp.color.linear * (lamp.intensity * fit.bright * GroundLamps.Share((p - eye).magnitude, next));
            at[lit] = new Vector4(p.x, p.y, p.z, lamp.range * fit.reaches);
            of[lit++] = new Vector4(light.r, light.g, light.b, 0f);
        }
        FireLights.Lamps(at, of, lit, eye);
    }

    void OnDestroy() => FireLights.Lamps(at, of, 0, Vector3.zero);
}
