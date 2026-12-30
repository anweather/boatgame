using System.Globalization;
using UnityEngine;

// What a sea lion on a beach is doing (#1782), as the machine that keeps the world says it and every other hears it: what, since when on the world's clock, from where to where and how fast, after whom, how far it was reared then. Where it is at any moment is a sum of these alone (At), so a friend, one who comes late and a save all have the same animal; its text is what is sent and kept. Places are metres from the island's middle, which the island's own number says (CentreOf), so a host who has sailed away still knows where on the sea they are.
public enum SeaLionDoes { Away, Watches, Comes, Sleeps, Wakes, Chases, Shoves, Blows, Returns, Sniffs, Eats, Leaves }

public struct SeaLionSaid
{
    public const int Version = 1, Fields = 23;
    public const float Turns = 2.7f, Rears = 1.5f;

    public SeaLionDoes does;
    public long island, day;
    public double since, until;
    public Vector2 from, to, bed, sea, raft;
    public float pace, facing, rear, went, wary;
    public int who, thing, roused, took;

    public bool Here => does != SeaLionDoes.Away;
    public bool Ashore => does is not (SeaLionDoes.Away or SeaLionDoes.Watches);

    public static Vector2 CentreOf(long island) => new((int)(island >> 32), unchecked((int)island));

    float Along(double clock) => Mathf.Min((float)System.Math.Max(0.0, clock - since) * pace, (to - from).magnitude);

    public Vector2 At(double clock) => (to - from).sqrMagnitude < 1e-6f ? from : from + (to - from).normalized * Along(clock);

    public float Went(double clock) => went + Along(clock);

    public bool Arrived(double clock) => (to - from).magnitude - Along(clock) < 0.02f;

    public bool Moves(double clock) => pace > 0f && !Arrived(clock);

    public float Facing(double clock, Vector2 toward)
    {
        if (toward.sqrMagnitude < 1e-4f) return facing;
        float off = Mathf.DeltaAngle(facing * Mathf.Rad2Deg, Mathf.Atan2(toward.x, toward.y) * Mathf.Rad2Deg) * Mathf.Deg2Rad, most = Turns * (float)System.Math.Max(0.0, clock - since);
        return facing + Mathf.Clamp(off, -most, most);
    }

    public float Facing(double clock) => Facing(clock, to - from);

    public static float Reared(SeaLionDoes does, float wary) => does switch
    {
        SeaLionDoes.Sleeps => wary > 0.3f ? 0.45f * wary : 0f,
        SeaLionDoes.Wakes or SeaLionDoes.Watches => 1f,
        SeaLionDoes.Shoves => 0.8f,
        SeaLionDoes.Blows => 0.85f,
        SeaLionDoes.Chases => 0.62f,
        SeaLionDoes.Sniffs or SeaLionDoes.Eats => 0.3f,
        _ => 0.7f,
    };

    public float Reared(double clock) => Mathf.MoveTowards(rear, Reared(does, wary), Rears * (float)System.Math.Max(0.0, clock - since));

    static string N(double v) => v.ToString("0.##", CultureInfo.InvariantCulture);

    static string M(float v) => v.ToString("0.##", CultureInfo.InvariantCulture);

    static string M(Vector2 v) => M(v.x) + " " + M(v.y);

    public string Text => string.Join(" ", Version.ToString(CultureInfo.InvariantCulture), ((int)does).ToString(CultureInfo.InvariantCulture), island.ToString(CultureInfo.InvariantCulture), day.ToString(CultureInfo.InvariantCulture), N(since), N(until),
        M(from), M(to), M(bed), M(sea), M(raft), M(pace), M(facing), M(rear), M(went), M(wary), $"{who} {thing} {roused} {took}");

    static bool Whole(string word, out long n)
    {
        n = 0;
        bool below = word.Length > 1 && word[0] == '-';
        for (int i = below ? 1 : 0; i < word.Length; i++)
        {
            if (word[i] < '0' || word[i] > '9') return false;
            n = n * 10 - (word[i] - '0');
        }
        if (!below) n = -n;
        return word.Length > 0;
    }

    public static bool Read(string text, out SeaLionSaid said)
    {
        said = default;
        var w = (text ?? "").Split(' ');
        if (w.Length != Fields + 2 || w[0] != Version.ToString(CultureInfo.InvariantCulture)) return false;
        var n = new double[w.Length];
        for (int i = 0; i < w.Length; i++)
            if (!double.TryParse(w[i], NumberStyles.Float, CultureInfo.InvariantCulture, out n[i]) || double.IsNaN(n[i]) || double.IsInfinity(n[i])) return false;
        if (n[1] < 0 || n[1] > (int)SeaLionDoes.Leaves || !Whole(w[2], out long island)) return false;
        Vector2 V(int i) => new((float)n[i], (float)n[i + 1]);
        said = new SeaLionSaid
        {
            does = (SeaLionDoes)(int)n[1], island = island, day = (long)n[3], since = n[4], until = n[5], from = V(6), to = V(8), bed = V(10), sea = V(12), raft = V(14),
            pace = (float)n[16], facing = (float)n[17], rear = (float)n[18], went = (float)n[19], wary = (float)n[20], who = (int)n[21], thing = (int)n[22], roused = (int)n[23], took = (int)n[24],
        };
        return true;
    }
}
