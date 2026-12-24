using UnityEngine;

// What a singer on a quay sings as the evening goes on (behind -song-in-pieces), by the second since they began: the line they have, with its words, then the next one of the tune hummed, then a rest, and over again, so that whoever comes by hears soon enough that there is more of it. In the city nearest home the shipwright does the same over a plank.
public static class QuaySong
{
    public const float Rests = 5f, From = 17.4f, To = 23f;

    public static bool At(float hour) => hour >= From && hour < To;

    static int Hums(int line) => (line + 1) % OldSong.Lines.Length;

    static float Takes(int line) => FireSong.Breath + FireSong.LineSeconds(line);

    public static float Round(int line) => Takes(line) + Rests * 0.5f + Takes(Hums(line)) + Rests;

    public static (int round, bool sung, int line, float from, float to) Now(int own, float since)
    {
        int round = Mathf.FloorToInt(since / Round(own));
        float starts = round * Round(own), hum = starts + Takes(own) + Rests * 0.5f;
        return since < hum ? (round, true, own, starts, starts + Takes(own)) : (round, false, Hums(own), hum, hum + Takes(Hums(own)));
    }

    public static float Mouth(int own, float since)
    {
        var n = Now(own, since);
        return n.sung ? FireSong.Mouth(n.line, since - n.from - FireSong.Breath) : 0f;
    }
}
