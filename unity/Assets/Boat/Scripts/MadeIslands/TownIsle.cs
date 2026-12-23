using System.Collections.Generic;
using UnityEngine;

// The isle any place of the list stands on, as an island of the played world (-town): the place's own ground as it was kept (TownLand), its rim let down to the sea bed, its colours the place's; where the town's finer ground is drawn and walked on it lies a little under that. No island plants, palms or rocks grow on it: the place's own stand there.
public sealed class TownIsle : IMadeGround
{
    public const float BareFrom = 1.2f;
    static readonly Color OpenSea = new(0.1f, 0.25f, 0.33f);

    public readonly TownLand land;
    readonly float middle;

    public TownIsle(TownLand land)
    {
        this.land = land;
        middle = land.size * 0.5f;
        Peak = Mathf.Max(1f, land.Peak);
    }

    public float Peak { get; }

    public float Shape(Vector2 local, out float coral, out float rock, out float ashore)
    {
        float x = local.x + middle, z = local.y + middle, h = land.Height(x, z) - land.sea;
        coral = 0f;
        rock = h > BareFrom ? 1f : 0f;
        ashore = h < 0f ? (h - 0.15f) / 0.17f : Mathf.Min(40f, h / 0.1f);
        return land.UnderAt(x, z) - land.sea;
    }

    public MadeLook UnderAt(Vector2 local, out float sand)
    {
        sand = -MadeLooks.SandHeld;
        return GroundAt(local);
    }

    public MadeLook GroundAt(Vector2 local) => land.Height(local.x + middle, local.y + middle) < land.sea - 0.05f ? MadeLook.Sea : MadeLook.Beach;

    public Vector3 WayAt(Vector2 local) => Vector3.zero;

    public Color Look(MadeLook look) => look switch
    {
        MadeLook.Low or MadeLook.Mid or MadeLook.Field => land.palette.lush,
        MadeLook.High => land.palette.dry,
        MadeLook.Cliff => land.palette.rock,
        MadeLook.Road => land.palette.earth,
        MadeLook.Sea or MadeLook.Lake or MadeLook.River => OpenSea,
        _ => land.palette.sand,
    };

    public Color Look(MadeLook look, Vector2 local)
    {
        if (look != MadeLook.Beach) return Look(look);
        Color c = land.ColourAt(local.x + middle, local.y + middle);
        c.a = 1f;
        return c;
    }

    public Color LookAt(Vector2 local) => Look(GroundAt(local), local);

    public Color Stone(IslandRocks.Kind kind) => land.palette.rock;

    public IReadOnlyList<WornPath> WornPaths(int seed) => System.Array.Empty<WornPath>();
}
