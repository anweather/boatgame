// The dangers a hurried passage looks ahead for (B496, C70: "only real dangers"): land and shoals by the islands' heights, and the sea's own the islands' plan does not hold, the drifting ice (every solid piece IceDrift lays, with IceMargin round it), the ice wall's face and a whirlpool's pull (Whirlpool.Reach), and the sea's dangers that come and go (SeaDangers, R46: a cast iceberg with IceMargin round it, a rogue wave within its reach); Look gathers the ice, the whirlpools and those round the boat as the seed, the world's clock and the sea's list lay them, At names the danger at a place, and Ahead walks the boat's heading as far as the land's look ahead (Hurry.Ahead, scaled by her speed), the first danger met its reason.
using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class HurryDangers
{
    public const float IceMargin = 10f, LooksBeyond = 100f, Corridor = 60f, TurnedOver = 10f;

    public readonly List<IceDrift.Piece> Ice = new();
    public readonly List<Whirlpool> Pools = new();
    public readonly List<SeaDangers.Danger> Passing = new();
    readonly List<IceDrift.Piece> found = new();
    int seed;

    public Vector2 LookedFrom { get; private set; }
    public Vector2 LookedAlong { get; private set; }

    public void Look(int seed, Vector2 at, float far, double world) => Look(seed, at, Vector2.zero, far, world);

    public bool TurnedFrom(Vector2 heading) => LookedAlong == Vector2.zero || heading.sqrMagnitude > 1e-6f && Vector2.Angle(LookedAlong, heading) > TurnedOver;

    public void Look(int seed, Vector2 at, Vector2 along, float far, double world)
    {
        this.seed = seed;
        LookedFrom = at;
        LookedAlong = along.sqrMagnitude > 1e-6f ? along.normalized : Vector2.zero;
        Ice.Clear();
        float reach = far + LooksBeyond;
        var inWorld = World.Of(at);
        if (IceWall.Line - inWorld.y < IceDrift.FirstFrom + reach)
            for (var layer = IceDrift.Layer.Big; layer <= IceDrift.Layer.Fine; layer++)
            {
                found.Clear();
                IceDrift.Near(seed, inWorld, world, reach, layer, null, found, null);
                foreach (var p in found)
                    if (IceDrift.Solid(p) && IceDrift.Shown(p.clear) >= 0.5f && NearTheLine(p, inWorld, reach)) Ice.Add(InScene(p));
            }
        Whirlpools.Near(seed, inWorld, reach, Pools);
        foreach (var w in Pools) w.centre = World.InScene(w.centre);
        SeaDangers.Near(at, reach, world, Passing);
    }

    static IceDrift.Piece InScene(IceDrift.Piece p)
    {
        p.x -= World.By.x;
        p.z -= World.By.y;
        return p;
    }

    bool NearTheLine(in IceDrift.Piece p, Vector2 at, float reach)
    {
        if (LookedAlong == Vector2.zero) return true;
        var off = World.Offset(at, new Vector2(p.x, p.z));
        float along = Mathf.Clamp(Vector2.Dot(off, LookedAlong), 0f, reach);
        return (off - LookedAlong * along).magnitude <= p.size * 0.5f + IceMargin + Corridor;
    }

    public Hurry.Why At(Vector2 place, Func<Vector2, float> height)
    {
        if (height != null && height(place) > Hurry.Shallow) return Hurry.Why.Land;
        if (IceWall.Off(seed, World.Of(place)) <= 0f) return Hurry.Why.Wall;
        foreach (var p in Ice)
            if (World.Distance(place, new Vector2(p.x, p.z)) <= p.size * 0.5f + IceMargin) return Hurry.Why.Ice;
        foreach (var w in Pools)
            if (World.Distance(place, w.centre) <= Whirlpool.Reach) return Hurry.Why.Whirlpool;
        foreach (var d in Passing)
        {
            bool ice = d.kind == SeaDangers.Kind.Ice;
            if (World.Distance(place, d.at) <= d.reach + (ice ? IceMargin : 0f)) return ice ? Hurry.Why.Ice : Hurry.Why.Rogue;
        }
        return Hurry.Why.None;
    }

    public Hurry.Why Ahead(Func<Vector2, float> height, Vector2 at, Vector2 heading, float speed) => Hurry.DangerAhead(p => At(p, height), at, heading, speed);
}
