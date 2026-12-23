using UnityEngine;

// How somebody's line is made heard: as it was, a hum made from numbers (HumMade); with -ears one of three ways, kept apart by -ears-voices until the user's ear has chosen: that hum bettered, nonsense in real people's syllables (SpokenNonsense), or the hum's chest under the nonsense's mouth. All three say the same line in the same melody and time.
public static class VoicesMade
{
    public const int Hummed = 1, Spoken = 2, Joined = 3;
    public const float Crosses = 620f;

    public static float[] Of(HumLine line) => NewSounds.Ears ? Of(line, NewSounds.Voices) : HumMade.Of(line);

    public static float[] Of(HumLine line, int way)
    {
        var bits = SpokenBits.Here;
        if (way == Hummed || bits == null) return HumMade.Bettered(line);
        if (way != Joined) return SpokenNonsense.Of(bits, line);
        float[] chest = HumMade.Bettered(line), mouth = SpokenNonsense.Of(bits, line);
        float k = Noise.Pass(Crosses), low = 0f, low2 = 0f, high = 0f, high2 = 0f;
        var data = new float[Mathf.Min(chest.Length, mouth.Length)];
        for (int i = 0; i < data.Length; i++)
        {
            Noise.Low(ref low, chest[i], k);
            Noise.Low(ref low2, low, k);
            Noise.Low(ref high, mouth[i], k);
            Noise.Low(ref high2, high, k);
            data[i] = low2 + mouth[i] - high2;
        }
        return data.Length > 0 ? HumMade.Levelled(data, line) : data;
    }
}
