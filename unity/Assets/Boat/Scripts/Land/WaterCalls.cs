using System.Collections.Generic;
using UnityEngine;

// What a crew mate in the water calls to those aboard (#1693), as plain sums over what they can see from there: the boat still running off is asked to come round, one lying with nobody at the oars to row, one under oars is told on which side they are, a heavy one coming on too fast to ease; nothing while they hang on, dive, or swim about by a boat that rides at anchor, made fast or in shallow water. A call every few seconds, slower as they tire; an arm up on the crests while they call. The game shows it (City/Game/WaterCallsShown), the network's sailor raises the arm.
public enum WaterCall { None, Round, Row, Here, Easy }

public struct WaterSeen
{
    public Vector2 mate, boat, forward, going;
    public float halfLong, halfWide;
    public bool sails, oarsPulled, canRow;
}

public static class WaterCalls
{
    public const float BeginsAt = 20f, EndsAt = 6f, CarriesFor = 150f, ReadWithin = 60f, FirstAfter = 1.5f, Every = 4f, WearyEvery = 8f;
    public const float RunsAt = 1.5f, EasyWithin = 45f, EasyOver = 1.8f, HeavyFrom = 6f, ReadsFrom = 10f, GrownMost = 5f;

    public static readonly HashSet<int> Calling = new();

    public static float Gap(in WaterSeen s)
    {
        var f = s.forward.normalized;
        var d = s.mate - s.boat;
        float ahead = Mathf.Max(0f, Mathf.Abs(Vector2.Dot(d, f)) - s.halfLong), aside = Mathf.Max(0f, Mathf.Abs(Vector2.Dot(d, new Vector2(f.y, -f.x))) - s.halfWide);
        return new Vector2(aside, ahead).magnitude;
    }

    public static bool Calls(bool calling, float gap) => gap > (calling ? EndsAt : BeginsAt) && gap < CarriesFor;

    public static WaterCall Of(in WaterSeen s)
    {
        var to = s.mate - s.boat;
        float gap = Gap(s), speed = s.going.magnitude, closing = Vector2.Dot(s.going, to.normalized);
        if (gap <= EndsAt) return WaterCall.None;
        if (s.halfLong > HeavyFrom && gap < EasyWithin && closing > EasyOver) return WaterCall.Easy;
        if (closing < speed * 0.5f && speed > RunsAt && !s.oarsPulled) return s.sails || !s.canRow ? WaterCall.Round : WaterCall.Row;
        if (!s.sails && !s.oarsPulled && s.canRow) return WaterCall.Row;
        return WaterCall.Here;
    }

    public static string Side(in WaterSeen s)
    {
        var f = s.forward.normalized;
        var d = (s.mate - s.boat).normalized;
        float ahead = Vector2.Dot(d, f), right = Vector2.Dot(d, new Vector2(f.y, -f.x));
        return ahead > 0.87f ? "Ahead of you!" : ahead < -0.87f ? "Behind you!" : right > 0f ? "On your right!" : "On your left!";
    }

    public static string Words(WaterCall call, in WaterSeen s) => call switch
    {
        WaterCall.Round => "Here! Come round!",
        WaterCall.Row => "Row! Row!",
        WaterCall.Here => "Here! " + Side(s),
        WaterCall.Easy => "Easy! Easy!",
        _ => "",
    };

    public static float Next(float weariness) => Mathf.Lerp(Every, WearyEvery, weariness);

    public static bool ArmUp(bool calling, float waterOverLevel) => calling && waterOverLevel >= 0f;

    public static float Grown(float metres) => Mathf.Clamp(metres / ReadsFrom, 1f, GrownMost);
}
