using System.Collections.Generic;
using UnityEngine;

// The isle the town in the caps stands on, as an island of the played world (-cap-town): the cap landing's own ground (CapTownGround) with its rim let down to the sea bed's depth, its colours the town's picture; above the beach it lies a little under the town's own finer ground, which is drawn and walked on there (CapTownInWorld). No island plants, palms or rocks grow on it.
public sealed class CapTownIsle : IMadeGround
{
    public const float Middle = CapLandingGround.Span * 0.5f, Under = 0.6f, UnderFrom = 0.25f, UnderTo = 0.8f, RimFrom = 262f, RimTo = 296f, RimDeep = 28f, BareFrom = 1.2f;
    static readonly Color OpenSea = new(0.1f, 0.25f, 0.33f);

    readonly TestPalette palette = CapLandingGround.Colours;
    float peak;

    public static Vector3 Corner => new(IslandPlan.CapsIsleCentre.x - Middle, 0f, IslandPlan.CapsIsleCentre.y - Middle);

    public float Shape(Vector2 local, out float coral, out float rock, out float ashore)
    {
        float h = CapLandingGround.HeightAt(local.x + Middle, local.y + Middle);
        coral = 0f;
        rock = h > BareFrom ? 1f : 0f;
        ashore = h < 0f ? (h - 0.15f) / 0.17f : Mathf.Min(40f, h / 0.1f);
        h -= Under * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(UnderFrom, UnderTo, h));
        float past = Mathf.Max(Mathf.Abs(local.x), Mathf.Abs(local.y));
        return past <= RimFrom ? h : Mathf.Lerp(h, -RimDeep, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(RimFrom, RimTo, past)));
    }

    public MadeLook UnderAt(Vector2 local, out float sand)
    {
        sand = -MadeLooks.SandHeld;
        return GroundAt(local);
    }

    public MadeLook GroundAt(Vector2 local) => CapLandingGround.HeightAt(local.x + Middle, local.y + Middle) < -0.05f ? MadeLook.Sea : MadeLook.Beach;

    public Vector3 WayAt(Vector2 local) => Vector3.zero;

    public Color Look(MadeLook look) => look switch
    {
        MadeLook.Low or MadeLook.Mid or MadeLook.Field => palette.lush,
        MadeLook.High => palette.dry,
        MadeLook.Cliff => palette.rock,
        MadeLook.Road => palette.earth,
        MadeLook.Sea or MadeLook.Lake or MadeLook.River => OpenSea,
        _ => palette.sand,
    };

    public Color Look(MadeLook look, Vector2 local)
    {
        if (look != MadeLook.Beach) return Look(look);
        Color c = CapTownGround.The.ColourAt(local.x + Middle, local.y + Middle);
        c.a = 1f;
        return c;
    }

    public Color LookAt(Vector2 local) => Look(GroundAt(local), local);

    public Color Stone(IslandRocks.Kind kind) => palette.rock;

    public float Peak
    {
        get
        {
            if (peak > 0f) return peak;
            float high = 1f;
            foreach (float h in CapTownGround.The.heights) high = Mathf.Max(high, h);
            return peak = high;
        }
    }

    public IReadOnlyList<WornPath> WornPaths(int seed) => System.Array.Empty<WornPath>();
}
