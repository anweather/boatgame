// When the game keeps itself (#1730), plain: every five minutes of play at a quiet moment (QuietMoment), at the latest after eight; at once after what one would hate to lose (KeepSoon), which waits a minute at most for its quiet moment; and never twice within a minute, a save the player made counted with the rest (Saved). While the game may not be kept (a load, a friend's world, the last one still being written) no time passes and what was asked is forgotten. Whether the moment is quiet is looked at only when it matters.
public sealed class KeepingTime
{
    public const float Every = 300f, AtTheLatest = 480f, Apart = 60f, AskedWaits = 60f;

    float since, askedSince = float.NaN;
    int heard;
    bool heardAny;

    public float Since => since;

    public bool Asked => !float.IsNaN(askedSince);

    public bool Step(float seconds, bool may, System.Func<bool> quiet, int asked)
    {
        bool anew = heardAny && asked != heard;
        heardAny = true;
        heard = asked;
        if (!may)
        {
            askedSince = float.NaN;
            return false;
        }
        seconds = System.Math.Max(0f, seconds);
        since += seconds;
        askedSince = Asked ? askedSince + seconds : anew ? 0f : float.NaN;
        if (since < Apart) return false;
        bool due = Asked || since >= Every, late = since >= AtTheLatest || askedSince >= AskedWaits;
        if (!late && !(due && quiet())) return false;
        Saved();
        return true;
    }

    public void Saved()
    {
        since = 0f;
        askedSince = float.NaN;
    }
}

public struct QuietMoment
{
    public const float WavePast = 0.2f, SquallHits = 0.3f, GustNear = 2f;

    public bool inTheAir, knockedDown, sliding, washingUp, overboardFar, underWater, freakWaveComing, landRaised;
    public float waveOver, squall, gustWarned, gustHolds;
    public double sinceGust;

    public bool GustHits => sinceGust > -gustWarned && sinceGust < gustHolds + GustNear;

    public bool Quiet => !(inTheAir || knockedDown || sliding || washingUp || overboardFar || underWater || freakWaveComing || landRaised || waveOver > WavePast || squall > SquallHits || GustHits);
}
