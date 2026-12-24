using UnityEngine;

// The room round the ears, on the listener before the dulling under water and the meter (-ears): what each sound has sent the room since the last block (EarPathPlayed), played back as the room's echoes and tail (RoomEcho) over all that is heard. Unity's thin side: no sums here.
public class RoomPlayed : MonoBehaviour
{
    static readonly object gate = new();
    static float[] sent = new float[4096];

    RoomEcho echo;
    float[] taken = new float[0];

    public void Now(RoomMade room) => echo?.Now(room);

    void Awake() => echo = new RoomEcho(AudioSettings.outputSampleRate);

    public static void Send(float[] room, int frames)
    {
        lock (gate)
        {
            if (sent.Length < frames) sent = new float[frames];
            for (int i = 0; i < frames; i++) sent[i] += room[i];
        }
    }

    void OnAudioFilterRead(float[] data, int channels)
    {
        int frames = data.Length / channels;
        if (taken.Length != frames) taken = new float[frames];
        lock (gate)
        {
            if (sent.Length < frames) sent = new float[frames];
            System.Array.Copy(sent, taken, frames);
            System.Array.Clear(sent, 0, sent.Length);
        }
        echo?.Run(taken, frames, data, channels);
    }
}
