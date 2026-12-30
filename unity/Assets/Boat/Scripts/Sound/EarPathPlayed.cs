using UnityEngine;

// A sound's own way to the two ears, on its AudioSource (-ears): the source plays flat, and its samples are laid for each ear by EarPath as EarsHeard last asked, with its share for the room handed to the listener's RoomPlayed. Unity's thin side: no sums here.
[RequireComponent(typeof(AudioSource))]
public class EarPathPlayed : MonoBehaviour
{
    public float near, far, steep = 1f;
    public Voice voice;
    public AudioSource source;
    public float longer, longerWanted, round, roundWanted;
    public bool shot, echoed, ofTheBoat;
    public EarWant echo;
    public AllRound bed;

    EarPath path, spare, heard;
    EarWant want = EarWant.Off;
    readonly object gate = new();
    float[] mono = new float[0], room = new float[0];

    void Awake()
    {
        source = GetComponent<AudioSource>();
        path = new EarPath(AudioSettings.outputSampleRate, NewSounds.EarsOnSpeakers);
    }

    public void Ask(EarWant asked)
    {
        lock (gate) want = asked;
    }

    public void Again()
    {
        int rate = AudioSettings.outputSampleRate;
        EarPath fresh;
        lock (gate) fresh = spare != null && spare != heard && spare.Fits(rate, NewSounds.EarsOnSpeakers) ? spare : null;
        if (fresh == null) fresh = new EarPath(rate, NewSounds.EarsOnSpeakers);
        else fresh.Forget();
        lock (gate) (path, spare) = (fresh, path);
    }

    void OnAudioFilterRead(float[] data, int channels)
    {
        int frames = data.Length / channels;
        if (mono.Length != frames)
        {
            mono = new float[frames];
            room = new float[frames];
        }
        EarWant now;
        EarPath by;
        lock (gate)
        {
            now = want;
            by = heard = path;
        }
        if (by == null) return;
        float whole = 1f / (channels * EarPath.Pan);
        for (int i = 0; i < frames; i++)
        {
            float sum = 0f;
            for (int c = 0; c < channels; c++) sum += data[i * channels + c];
            mono[i] = sum * whole;
            room[i] = 0f;
        }
        System.Array.Clear(data, 0, data.Length);
        by.Add(mono, frames, data, channels, now, room);
        RoomPlayed.Send(room, frames);
        lock (gate) heard = null;
    }
}
