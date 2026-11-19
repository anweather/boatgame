using UnityEngine;

// On the listener, before the ears' meter (B104): with the head under water everything that reaches the ears, the world, the crew's voices and one's own sounds, goes about 12 dB quieter and muffled (Muffle), following the head's depth on the game clock and back as it comes up.
public class UnderEar : MonoBehaviour
{
    public static readonly Muffle Now = new();

    static volatile float heard;

    Dulling[] channels = new Dulling[0];
    int rate = 48000;

    void OnEnable()
    {
        Now.Reset();
        heard = 0f;
        rate = AudioSettings.outputSampleRate;
    }

    void Update()
    {
        using var cost = Cost.Of("UnderEar.Update");
        var s = Sailor.Mine;
        Now.Step(s != null && s.isActiveAndEnabled ? s.Under : 0f, GameClock.Step);
        heard = Now.Amount;
    }

    void OnAudioFilterRead(float[] data, int count)
    {
        if (count <= 0) return;
        if (channels.Length != count)
        {
            var made = new Dulling[count];
            for (int c = 0; c < count; c++) made[c] = new Dulling();
            channels = made;
        }
        int frames = data.Length / count;
        float to = heard;
        for (int c = 0; c < count; c++) channels[c].Run(data, c, count, frames, to, rate);
    }
}
