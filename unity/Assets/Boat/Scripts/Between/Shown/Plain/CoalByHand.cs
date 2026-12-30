// The hot coal carried by hands (-between-two): from a fire to a cold beacon with nothing to carry it in. A hand holds it two breaths and must be empty for longer before it can again, so it goes from hand to hand and from friend to friend; on the ground it dies, and then another glows in the fire. Each machine counts how hot every hand is from who holds the coal, so nothing of it is sent; each player's own machine says when that player cannot hold it, the keeper when it is dead and when the beacon burns.
using System.Collections.Generic;
using UnityEngine;

public sealed class CoalByHand
{
    public const float Burns = 0.44f, Cools = 0.135f, Dies = 1.8f, TooHot = 0.5f, Sore = 0.3f, LightsWithin = 1.5f, LightsUnder = 2.5f, Shakes = 0.035f, ShakesFast = 41f;

    public static readonly SharedKind Kind = new() { reach = 1.75f, lies = 0.08f, fresh = 1f };

    public readonly SharedThing coal;
    readonly BetweenTwo things;
    readonly Vector3 beacon;
    readonly Dictionary<int, float[]> heat = new();

    public int Burnt { get; private set; }

    public CoalByHand(BetweenTwo things, Vector3 fire, Vector3 beacon)
    {
        (this.things, this.beacon) = (things, beacon);
        coal = things.Adds(Kind, fire, fire);
    }

    public bool Lit => coal.stays;

    public bool InTheFire => !coal.Held && !coal.flies && !coal.stays && !coal.Sunk && coal.a == coal.homeA;

    public float Heat(int who, int hand) => heat.TryGetValue(who, out var both) ? both[hand] : 0f;

    public bool May(SharedThing x, int hand) => x != coal || Heat(things.Me, hand) < TooHot;

    public Vector3 Trembles(int who, int hand, double now)
    {
        float how = Mathf.Clamp01((Heat(who, hand) - Sore) / (1f - Sore)) * Shakes, t = (float)(now % 1000.0) * ShakesFast + who * 2f;
        return new Vector3(Mathf.Sin(t), Mathf.Sin(t * 1.31f), Mathf.Sin(t * 0.83f)) * how;
    }

    public void Step(double now, float dt, in HandsOfOne me, Vector3 ahead)
    {
        var g = coal.grips[0];
        if (g.Held && !heat.ContainsKey(g.who)) heat[g.who] = new float[2];
        foreach (var (who, both) in heat)
            for (int h = 0; h < 2; h++) both[h] = Mathf.Clamp01(both[h] + (g.who == who && g.hand == h ? Burns : -Cools) * dt);
        if (g.Held && g.who == things.Me && Heat(g.who, g.hand) >= 1f && things.LetGo(coal, me.Palm(g.hand), ahead * 1.2f + Vector3.up * 2.4f, now)) Burnt++;
        if (!things.Keeps || Lit || InTheFire || coal.Sunk) return;
        var off = coal.a - beacon;
        if (new Vector2(off.x, off.z).magnitude < LightsWithin && Mathf.Abs(off.y) < LightsUnder)
        {
            things.Lays(coal, beacon, beacon);
            return;
        }
        if (coal.Held || coal.flies) return;
        coal.mark -= dt / Dies;
        if (coal.mark <= 0f) things.Home(coal);
    }
}
