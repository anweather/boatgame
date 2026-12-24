using UnityEngine;

// The one place that says which moments have their words on a piece of the speaker's own cloth (WordsCloth) and not as letters in the air (D50, the user, 2026-12-23): a job somebody holds out to you, a line of the old song when it is found, the wright's word when the ship is paid for, and her name. Not more than one in ten minutes, never two at once; what comes too soon after another is said as any talk is.
public enum SpecialMoment { None, JobHeldOut, SongLineFound, ShipPaidFor, ShipNamed }

public static class SpecialMoments
{
    public const double Apart = 600.0;

    static double last = double.NegativeInfinity;

    public static SpecialMoment Now { get; private set; }

    public static bool Begins(SpecialMoment moment, double second)
    {
        if (moment == SpecialMoment.None || Now != SpecialMoment.None || second - last < Apart && second >= last) return false;
        (Now, last) = (moment, second);
        return true;
    }

    public static void Ends() => Now = SpecialMoment.None;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void Forget() => (Now, last) = (SpecialMoment.None, double.NegativeInfinity);

    public static SpecialMoment Of(TalkKind kind) => kind == TalkKind.Ask ? SpecialMoment.JobHeldOut : SpecialMoment.None;
}
