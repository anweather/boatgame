using UnityEngine;

// The wind of the islands cut in two handed to the sea in the played world (brief 421), only with -cut-isles; without it the sea asks nobody.
public static class CutWindInPlay
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Begin()
    {
        if (!CutSwitch.On || CutIslesHanded.Current is not { } isles) return;
        var winds = new CutWinds(isles);
        WindTurned.And((at, open, here) => Islands.Instance == null ? here : winds.At(Islands.Instance.seed, at, open, here, GameClock.Now));
    }
}
