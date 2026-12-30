using System.Collections.Generic;
using UnityEngine;

// The castle island's own sounds in play (#1823), only with -castle-isle and only while it stands near: ten times a second the plain rules (CastleHeard) say what is heard since the last time, and each is asked for by its name at its place, where the sound module dulls it by hill and wall. Its clips are made when the island first stands.
public sealed class CastleIsleHeard : MonoBehaviour
{
    public const float AsksEvery = 0.1f, Longest = 1f;

    readonly List<CastleHeard.Heard> heard = new();
    CastleInWorld isle;
    CastleHeard rules;
    float nextAsk, nextLook;
    double till;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (!CastleIsleSwitch.On) return;
        var go = new GameObject("The castle island by ear");
        DontDestroyOnLoad(go);
        go.AddComponent<CastleIsleHeard>();
    }

    void Update()
    {
        using var cost = Cost.Of("CastleIsleHeard.Update");
        if (!GameClock.Reached(nextAsk)) return;
        nextAsk = GameClock.Next(AsksEvery);
        if (isle == null)
        {
            if (!GameClock.Reached(nextLook)) return;
            nextLook = GameClock.Next(Longest);
            isle = FindFirstObjectByType<CastleInWorld>();
        }
        var root = isle != null ? isle.Root : null;
        var eye = Camera.main;
        double now = GameClock.World;
        if (root == null || eye == null || !Sounds.Answered || isle.Heard == null)
        {
            till = now;
            return;
        }
        if (rules != isle.Heard)
        {
            rules = isle.Heard;
            foreach (string name in CastleHeard.Names) Sounds.Ready(name);
            till = now;
        }
        if (now <= till || now - till > Longest)
        {
            till = now;
            return;
        }
        heard.Clear();
        var sky = SkyInScene.Handed;
        float hour = sky.Hour, before = hour - (float)((now - till) / GameDay.Seconds * 24.0);
        rules.Now(till, now, before, hour, eye.transform.position - root.position, WindOverLand.Now.magnitude, heard);
        till = now;
        foreach (var h in heard) Sounds.Once(h.name, h.at + root.position, h.loud, h.pitch, h.near, h.far, h.late);
    }
}
