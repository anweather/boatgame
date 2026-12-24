using UnityEngine;

// On the listener with -ears, after the dulling under water and before the ears' meter: the mix's lift and its soft ceiling (SoftCeiling), Unity's thin side.
public sealed class EarCeiling : MonoBehaviour
{
    volatile SoftCeiling ceiling;
    int channels, rate = 48000;

    public float Gain => ceiling?.Gain ?? 1f;

    void OnEnable() => rate = AudioSettings.outputSampleRate;

    void OnAudioFilterRead(float[] data, int count)
    {
        if (count <= 0) return;
        if (ceiling == null || channels != count)
        {
            channels = count;
            ceiling = new SoftCeiling(rate, count);
        }
        ceiling.Run(data, data.Length / count);
    }
}
