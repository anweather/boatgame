using System.Collections.Generic;

// What a stop of the game is told as in the log (StopsSaid): how long, when, where, what the frame did, and the shaders' forms drawn that were not drawn when it last looked. A machine that is always slow is told of MostTold times and no more, and what is new is looked for LookEvery seconds apart at the nearest.
public sealed class StopLines
{
    public const int MostTold = 200, MostNamed = 12;
    public const float LookEvery = 5f;

    readonly HashSet<string> seen = new HashSet<string>();
    int told;
    float looked = -1f;

    public bool Tells => told < MostTold;

    public bool Looks(float now) => Tells && (looked < 0f || now - looked >= LookEvery);

    public List<string> New(List<string> drawn)
    {
        var fresh = new List<string>();
        for (int i = 0; i < drawn.Count; i++)
            if (seen.Add(drawn[i])) fresh.Add(drawn[i]);
        return fresh;
    }

    static string Whole(double of) => ((int)(of + 0.5)).ToString();

    public string Told(double ms, float now, string place, string did, List<string> fresh)
    {
        told++;
        string since = looked < 0f ? "since one could see" : "since " + Whole(looked) + " s";
        if (fresh != null) looked = now;
        string what = fresh == null ? "not looked at what was new" : fresh.Count == 0 ? "nothing seen that was not seen before, " + since : fresh.Count + " new to the eye " + since + ": ";
        for (int i = 0; fresh != null && i < fresh.Count && i < MostNamed; i++) what += (i > 0 ? "; " : "") + fresh[i];
        if (fresh != null && fresh.Count > MostNamed) what += "; and " + (fresh.Count - MostNamed) + " more";
        return "STOP " + Whole(ms) + " ms, " + Whole(now) + " s after the start, " + place + " " + did + "; " + what + (told == MostTold ? "; no more stops are told" : "");
    }
}
