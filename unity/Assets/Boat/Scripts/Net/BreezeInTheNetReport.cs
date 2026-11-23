// What the two-player test report (NetSession, -net-report) says of the first breeze (B35), after the wind: blowing, let go at a time, or none; and after the clocks how many skip points have been jumped (the start's); registered here (R03).
using System.Globalization;
using UnityEngine;

public static class BreezeInTheNetReport
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Register()
    {
        NetTests.Reports(130, sb => sb.Append(" jumps=").Append((Castaway.Instance != null ? Castaway.Instance.Jumps : -1).ToString(CultureInfo.InvariantCulture)));
        NetTests.Reports(310, Breeze);
    }

    static void Breeze(System.Text.StringBuilder sb)
    {
        if (Sea.Instance == null) return;
        var cast = Castaway.Instance;
        double until = cast != null ? cast.BreezeUntil : double.NegativeInfinity;
        sb.Append(double.IsPositiveInfinity(until) ? "blowing" : double.IsNegativeInfinity(until) ? "none" : "until " + until.ToString("0.0", CultureInfo.InvariantCulture));
    }
}
