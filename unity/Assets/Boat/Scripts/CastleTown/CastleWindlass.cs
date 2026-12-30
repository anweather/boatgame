using System.Collections.Generic;

// The crew's hands on the castle town's windlasses, as the machine that keeps the bridges hears of them (#1824): which gate, how many hands, and whether whoever holds it sees somebody on the leaf there, for the town stands only where somebody is near. A hand that waits for somebody to step off is still a hand: let go in between, the bridge would go the other way when it is counted again. A hand not heard of for two seconds has let go.
public sealed class CastleWindlass
{
    public const double SaysEvery = 0.5, KeptFor = 2.0;

    readonly Dictionary<int, (int gate, int hands, double at)> asked = new();

    public static int Says(int hands, bool somebodyOnIt) => somebodyOnIt ? -hands : hands;

    public void Hears(int who, int gate, int hands, double now) => asked[who] = (gate, System.Math.Clamp(hands, -2, 2), now);

    public void Into(int[] hands, double now)
    {
        foreach (var a in asked.Values)
            if (Holds(a, now) && a.gate < hands.Length) hands[a.gate] += System.Math.Abs(a.hands);
    }

    public bool Waits(int gate, double now)
    {
        foreach (var a in asked.Values)
            if (a.gate == gate && a.hands < 0 && Holds(a, now)) return true;
        return false;
    }

    static bool Holds((int gate, int hands, double at) a, double now) => a.gate >= 0 && now - a.at < KeptFor;
}
