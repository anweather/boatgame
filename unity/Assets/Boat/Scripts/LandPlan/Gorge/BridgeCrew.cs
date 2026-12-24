// Who is on a rope bridge, told from where everybody's feet are (#203): how far along and how far to the side each stands, how fast they lean, and whether they have just come down on it from a leap; plain, so the same feet make the same loads on every machine.
using System.Collections.Generic;
using UnityEngine;

public sealed class BridgeCrew
{
    public const float On = 0.35f, Leapt = 0.45f, LandsFor = 0.1f;

    struct Was
    {
        public float side, high, landed;
    }

    readonly Dictionary<int, Was> before = new(), now = new();
    public readonly List<BridgeLoad> loads = new();

    public void Begin()
    {
        loads.Clear();
        now.Clear();
    }

    public void Take(RopeBridge bridge, int who, Vector3 feet, float dt)
    {
        if (!bridge.Over(feet, out float along, out float side)) return;
        float high = feet.y - bridge.Place(along, side, 0f).y;
        bool known = before.TryGetValue(who, out var was);
        float landed = known && was.high > Leapt && high <= On ? LandsFor : known ? Mathf.Max(0f, was.landed - dt) : 0f;
        float highest = high > On ? Mathf.Max(high, known ? was.high : 0f) : high;
        now[who] = new Was { side = side, high = highest, landed = landed };
        if (high > On || high < -On) return;
        float sideways = known && dt > 1e-4f ? Mathf.Clamp((side - was.side) / dt, -2f, 2f) : 0f;
        loads.Add(new BridgeLoad { along = along, side = side, sideways = sideways, lands = landed > 0f });
    }

    public void End()
    {
        before.Clear();
        foreach (var (who, was) in now) before[who] = was;
    }
}
