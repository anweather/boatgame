using UnityEngine;

// The castle island by the clock (#1823), only with -castle-isle: at dusk its paper windows and lanterns begin to glow (CastleInWorld.Darkens) and its lamps are lit as a village's are (HomeVillageLamps), till the morning.
public sealed class CastleIsleLit : MonoBehaviour
{
    public const float LooksEvery = 0.25f, LampWide = 0.24f;

    ICastleStanding isle;
    Transform laidOn;
    float nextLook;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (!CastleIsleSwitch.On) return;
        var go = new GameObject("The castle island by the clock");
        DontDestroyOnLoad(go);
        go.AddComponent<CastleIsleLit>();
    }

    void Update()
    {
        using var cost = Cost.Of("CastleIsleLit.Update");
        if (!GameClock.Reached(nextLook)) return;
        nextLook = GameClock.Next(LooksEvery);
        if (isle is not Object there || there == null) isle = FindFirstObjectByType<CastleInWorld>();
        var root = isle?.Root;
        if (root == null) return;
        isle.Darkens(CastleDusk.Dark(SkyInScene.Handed.Hour));
        if (root == laidOn) return;
        laidOn = root;
        HomeVillageLamps.Hang(root, isle.Lamps.ConvertAll(l => (root.TransformPoint(l), LampWide))).litBy = () => CastleDusk.Dark(SkyInScene.Handed.Hour) > CastleDusk.Lit;
    }
}
