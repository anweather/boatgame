using UnityEngine;

// The wind of the tilted islands handed to the sea in the played world (brief 441), only with -tilt-isles; without it the sea asks nobody.
public static class TiltWindInPlay
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Begin()
    {
        if (!TiltSwitch.On || TiltIslesHanded.Current is not { } isles) return;
        var winds = new TiltWinds(isles);
        WindTurned.And((at, open, here) => Islands.Instance == null ? here : winds.At(Islands.Instance.seed, at, here));
    }
}
