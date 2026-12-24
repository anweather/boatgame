using UnityEngine;

// The wind of the ring with one gap handed to the sea in the played world (brief 440), only with -ring-isles, after whoever else turns the wind (CutWindInPlay); without it the sea asks nobody.
public static class RingWindInPlay
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (!RingSwitch.On || RingIslesHanded.Current is not { } isles) return;
        var winds = new RingWinds(isles);
        var before = WindTurned.By;
        WindTurned.By = (at, open, here) =>
        {
            if (before != null) here = before(at, open, here);
            return Islands.Instance == null ? here : winds.At(Islands.Instance.seed, at, open, here, GameClock.Now);
        };
    }
}
