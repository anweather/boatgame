using System.Globalization;
using UnityEngine;

// Where the last boat is and what he in it does (-last-boat), as the machine that keeps the world says it and every other hears it: how far the evening is, what he does and since when on the world's clock, from where to where and how fast, and how long after his first call his wife stood by her lamp (listens; nought till she does). Where he is at any moment is a sum of these alone (At), so a friend, one who comes late and a save all have the same boat. Its text is what is sent and kept.
public enum LastEvening { Not, Out, In, Over }

public enum BoatDoes { Lost, One, Seeks, Comes, Breaks, Backs, Refuses, Inside, Ashore }

public sealed class LastBoatSaid
{
    public const int Version = 2, Fields = 16;
    public const float Turns = 0.8f;

    public LastEvening evening;
    public BoatDoes does;
    public int day = -1, tries;
    public bool helped;
    public double since, until, doing, leg;
    public Vector2 from, to;
    public float pace, faces, facedAt, listens;

    public bool Out => evening == LastEvening.Out;

    public bool TellsOf(int day) => evening == LastEvening.Over && helped && day > this.day;

    float Along(double clock) => Mathf.Min((float)System.Math.Max(0.0, clock - leg) * pace, (to - from).magnitude);

    public Vector2 At(double clock) => (to - from).sqrMagnitude < 1e-6f ? from : from + (to - from).normalized * Along(clock);

    public bool Arrived(double clock) => (to - from).magnitude - Along(clock) < 0.05f;

    public float Facing(double clock)
    {
        float most = Turns * (float)System.Math.Max(0.0, clock - leg);
        return facedAt + Mathf.Clamp(Mathf.DeltaAngle(facedAt * Mathf.Rad2Deg, faces * Mathf.Rad2Deg) * Mathf.Deg2Rad, -most, most);
    }

    static string N(double v) => v.ToString("0.###", CultureInfo.InvariantCulture);

    public string Text => evening == LastEvening.Not ? "" : string.Join(" ", N(Version), N((int)evening), N((int)does), N(day), N(tries), N(helped ? 1 : 0), N(since), N(until), N(doing), N(leg), N(from.x), N(from.y), N(to.x), N(to.y), N(pace), N(faces), N(facedAt), N(listens));

    public static LastBoatSaid Read(string text)
    {
        if (string.IsNullOrEmpty(text)) return new LastBoatSaid();
        var w = text.Split(' ');
        if (w.Length != Fields + 2) return null;
        var n = new double[w.Length];
        for (int i = 0; i < w.Length; i++)
            if (!double.TryParse(w[i], NumberStyles.Float, CultureInfo.InvariantCulture, out n[i]) || double.IsNaN(n[i]) || double.IsInfinity(n[i])) return null;
        if (n[0] != Version || n[1] < 0 || n[1] > (int)LastEvening.Over || n[2] < 0 || n[2] > (int)BoatDoes.Ashore) return null;
        return new LastBoatSaid
        {
            evening = (LastEvening)(int)n[1], does = (BoatDoes)(int)n[2], day = (int)n[3], tries = (int)n[4], helped = n[5] > 0.5, since = n[6], until = n[7], doing = n[8], leg = n[9],
            from = new((float)n[10], (float)n[11]), to = new((float)n[12], (float)n[13]), pace = (float)n[14], faces = (float)n[15], facedAt = (float)n[16], listens = (float)n[17],
        };
    }
}
