using UnityEngine;

// The sound made again when the speakers change (a headset pulled out or put in, a screen with speakers of its own): Unity then loses every sound a script made and stops all that plays, which is all of this game's, and leaves it to the game to give them back. A moment after the last change every loop is given to its voice again from the samples kept (LoopsHeld) and the short sounds get new clips (OneShots). With -ears only, as the friends' build plays.
public sealed class SoundAgain : MonoBehaviour
{
    const float Settles = 0.5f;

    float from = float.PositiveInfinity;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (!NewSounds.Ears) return;
        var again = new GameObject("Sound again");
        DontDestroyOnLoad(again);
        again.AddComponent<SoundAgain>();
    }

    void OnEnable() => AudioSettings.OnAudioConfigurationChanged += Changed;

    void OnDisable() => AudioSettings.OnAudioConfigurationChanged -= Changed;

    void Changed(bool byTheSpeakers)
    {
        from = GameClock.RealSeconds + Settles;
        if (byTheSpeakers) Voices.RoomForAll();
    }

    void Update()
    {
        using var cost = Cost.Of("SoundAgain.Update");
        if (GameClock.RealSeconds < from) return;
        from = float.PositiveInfinity;
        OneShots.Again();
        Debug.Log($"SOUND the speakers changed: {LoopsHeld.GivenAgain()} loops given again");
    }
}
