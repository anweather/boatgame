using UnityEngine;

// A line of the old song as whoever sings it hands it over (behind -song-in-pieces): which line, whose mouth (HumMouth, the one they talk with) or the whole fire's, sung, hummed, or only the breath drawn before a line that does not come; and where the sound is, wherever it goes. The sound module makes it heard; with nobody to make it, nothing is.
public enum SungAs { Alone, TheFire, Hummed, BreathOnly }

public sealed class SungLine
{
    public int line;
    public SungAs how;
    public HumMouth mouth;
    public bool old, child;
    public float loud = 1f;

    public int Who => how is SungAs.TheFire or SungAs.BreathOnly ? -1 : mouth.seed;
}

public static class SungHere
{
    public interface IAnswer
    {
        void Sings(SungLine line, System.Func<Vector3> from, float since);

        void Hush();
    }

    static IAnswer answer;

    public static void AnsweredBy(IAnswer by) => answer = by;

    public static void Sings(SungLine line, System.Func<Vector3> from, float since) => answer?.Sings(line, from, since);

    public static void Hush() => answer?.Hush();
}
