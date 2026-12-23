using UnityEngine;

// A roost up in alarm as one flock (experiment #1271, off by default; -alarm-flock turns it on): where each bird should be while a hawk stoops on its roost, in place of a ring of its own turned either way by the seed. The whole roost lifts as it sat, flies off sideways on the side away from the hawk, round one lap over the island's seaward side and back, each bird keeping its place among the others; they all leave together, and the turn begins with the birds nearest where the hawk comes from and crosses to the rest as fast as a turn crosses a real flock of starlings. Plain sums of the seed and the clock, as all of a bird's places are (Colony.cs, which asks it), so every player sees the same flock, its cries come from it, and the bodies fly after it as they fly after any place (Birds.cs).
public static class AlarmFlock
{
    public const string Flag = "-alarm-flock";

    public static bool On = CommandLine.Has(Flag);

    public const float Radius = 24f, Pace = 1.2f, Lifts = 1.5f, Over = 23f, Uneven = 4f, Crossing = 25f, HalfRoost = 16f;

    public static AlarmLap Lap(Colony roost, float hour, double clock)
    {
        var hawks = roost.hunter;
        int hawk = 0;
        float since = hawks.SinceStoop(0, clock);
        for (int i = 1; i < hawks.count; i++)
        {
            float s = hawks.SinceStoop(i, clock);
            if (s >= since) continue;
            since = s;
            hawk = i;
        }
        var stooped = hawks.At(hawk, Colony.hourStandsStill ? hour : hour - since / Colony.Hour, clock - since, 0f).at;
        var seaward = new Vector3(roost.roost.x - roost.island.centre.x, 0f, roost.roost.z - roost.island.centre.y);
        seaward = seaward.sqrMagnitude > 1f ? seaward.normalized : Vector3.forward;
        var off = new Vector3(seaward.z, 0f, -seaward.x);
        if (Vector3.Dot(off, roost.roost - stooped) < 0f) off = -off;
        return new AlarmLap { flown = true, since = since, off = off, seaward = seaward };
    }

    public static Vector3 Place(Colony roost, int bird, Vector3 spot, in AlarmLap lap)
    {
        var own = spot - roost.roost;
        float late = Mathf.Clamp(HalfRoost + own.x * lap.off.x + own.z * lap.off.z, 0f, HalfRoost * 2f) / Crossing;
        float speed = roost.kind.speed * Pace, flown = Mathf.Max(lap.since - Lifts, 0f);
        float turn = Mathf.Max(flown - late, 0f) * speed / Radius;
        var gone = lap.off * (Mathf.Min(flown, late) * speed + Mathf.Sin(turn) * Radius) + lap.seaward * ((1f - Mathf.Cos(turn)) * Radius);
        float up = Over + (Seeded.Unit(roost.seed, bird + 1, 18) * 2f - 1f) * Uneven;
        return roost.roost + new Vector3(own.x + gone.x, up, own.z + gone.z);
    }
}

public struct AlarmLap
{
    public bool flown;
    public float since;
    public Vector3 off, seaward;
}
