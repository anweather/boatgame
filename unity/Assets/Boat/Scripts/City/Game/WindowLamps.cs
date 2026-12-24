using System.Collections.Generic;
using UnityEngine;

// A lidded lamp of somebody's own hung by their house (brief 331, -a-lamp-with-a-lid): at home the one that is lit for whoever is late (LampForTheLate), in the near village the one of somebody who answers three winks with three (WinkAnswer), seeing the crew's lamps as far as anybody sees a lamp. Every machine works both out from what it sees, so nothing of them is sent.
public sealed class WindowLamps : MonoBehaviour
{
    public const float Under = 0.42f, LooksEvery = 0.05f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Begin() => LidLamps.Wake(() => Shader.Find("Boat/Far Lights") is { } shader ? new Material(shader) { name = "Lidded lamps, far", hideFlags = HideFlags.DontSave } : null);

    LidLamp lamp;
    bool answers, seesOne;
    float since;
    WinkAnswer.State eyes = WinkAnswer.Begin;
    LampForTheLate.State late;

    public static void Hang(Transform root, IReadOnlyList<(Vector3 at, float wide)> lamps, Vector3 toward, bool answers)
    {
        if (!LidLamps.On || lamps.Count == 0) return;
        var best = lamps[0].at;
        foreach (var (at, _) in lamps)
            if ((at - toward).sqrMagnitude < (best - toward).sqrMagnitude) best = at;
        var go = new GameObject(answers ? "The lamp that answers" : "The lamp for the late");
        go.transform.SetParent(root, false);
        go.transform.position = best + Vector3.down * Under;
        var hung = go.AddComponent<WindowLamps>();
        hung.answers = answers;
        hung.lamp = LidLamp.Make(go, null);
        hung.lamp.Rests(false);
    }

    void Update()
    {
        using var cost = Cost.Of("WindowLamps.Update");
        since += GameClock.FrameTookSeconds;
        if (since < LooksEvery) return;
        var sky = SkyInScene.Handed;
        if (!sky.Here) return;
        bool dark = Torches.LitByTheVillage(sky.Hour);
        if (answers)
        {
            seesOne = dark && SeesOne(sky.InScene);
            eyes = WinkAnswer.Step(eyes, seesOne, since);
            lamp.Rests(dark && WinkAnswer.LidUp(eyes));
        }
        else
        {
            late = LampForTheLate.Step(late, dark, FarthestOut(), since);
            lamp.Rests(late.lit);
        }
        since = 0f;
    }

    bool SeesOne(Sky sky)
    {
        foreach (var other in LidLamp.All)
            if (other.Thing != null && other.Thing.Moved && other.Shows && LidLamps.Sees(seesOne, lamp.FlameAt, other.FlameAt, sky)) return true;
        return false;
    }

    float FarthestOut()
    {
        float far = LandCrew.Mine != null ? (LandCrew.Mine.transform.position - lamp.transform.position).magnitude : 0f;
        foreach (var c in Crews.Shared)
            if (Crews.Alive(c) && c.IsSpawned) far = Mathf.Max(far, (c.Feet - lamp.transform.position).magnitude);
        return far;
    }
}
