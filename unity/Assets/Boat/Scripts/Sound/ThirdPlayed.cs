using System.Threading.Tasks;
using UnityEngine;

// The third note's throats on the listener (-the-third-note, brief 390), after the dulling under water (UnderEar), whose own water ThirdVoices lays on each of them. Unity's thin side: takes what the city tells the ears (ThirdEar) once a frame, and has the town's hum made on a worker before its hour.
public sealed class ThirdPlayed : MonoBehaviour
{
    public const string Flag = "-the-third-note";

    volatile ThirdVoices voices;
    Task<float[]> town;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Asked()
    {
        if (CommandLine.Has(Flag)) new GameObject("The third note, heard") { hideFlags = HideFlags.DontSave }.AddComponent<ThirdListener>();
    }

    void Awake() => voices = new ThirdVoices(AudioSettings.outputSampleRate);

    void Update()
    {
        using var cost = Cost.Of("ThirdPlayed.Update");
        var told = ThirdEar.Now;
        voices.ear.Takes(told);
        if (town == null && told.townSoon) town = LowWork.Run(ThirdVoices.TownHummed);
        if (voices.town == null && town is { IsCompleted: true, IsFaulted: false }) voices.town = town.Result;
    }

    void OnAudioFilterRead(float[] data, int channels)
    {
        if (channels > 0) voices?.Run(data, channels);
    }
}
