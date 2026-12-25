using UnityEngine;

// Sits on a voice's tap (NetVoice) or on the sound check's stand-in voice: who it is, whether they are speaking, whether through the horn, how far it carries, how loud the voice is arriving (for checks), and the voice made NetVoice.LoudDb louder as it plays, so at arm's length it is heard over a storm.
public class VoiceMeter : MonoBehaviour
{
    public bool Speaking, horn;
    public float reach, full;
    public string Who;

    float sum, nextTake;
    int count;
    readonly object gate = new();

    public float Level { get; private set; }
    public float Quick { get; private set; }

    void Update()
    {
        using var cost = Cost.Of("VoiceMeter.Update");
        if (!GameClock.Reached(nextTake)) return;
        nextTake = GameClock.Time + 1f;
        lock (gate)
        {
            Level = count == 0 ? 0f : Mathf.Sqrt(sum / count);
            sum = 0f;
            count = 0;
        }
    }

    void OnAudioFilterRead(float[] data, int channels)
    {
        Quick = VoiceEar.Level(data);
        lock (gate)
        {
            for (int i = 0; i < data.Length; i++)
            {
                sum += data[i] * data[i];
                data[i] *= NetVoice.Loud;
            }
            count += data.Length;
        }
    }
}
