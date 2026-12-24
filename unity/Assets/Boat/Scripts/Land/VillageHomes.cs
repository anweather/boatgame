using System.Collections.Generic;
using UnityEngine;

// The village's homes as a face (C149): left empty the village is its six old huts (HutPlan.Of); filled (City/Game/HomeVillageDrawn, the starting village laid again fresh) it gives the round huts play walks into, rests in and shelters under, the walk-in hut at index 2, and the other homes' rooms (the long houses: the box of each room, its doorway, its sleeping places and its hearth or lamp, which the village lights at night) and the flat stones to sit on (#638), while Village.HomesDrawn draws everything else of the new village under the village's own object. The land names nothing of the island maker or the city; only the filler does.
public static class VillageHomes
{
    public static IVillageHomes Laid;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void Reset() => Laid = null;
}

public readonly struct BonfireLight
{
    public readonly float reach, bright, up, wide;
    public readonly Color colour;

    public BonfireLight(float reach, float bright, float up, float wide, Color colour)
    {
        this.reach = reach;
        this.bright = bright;
        this.up = up;
        this.wide = wide;
        this.colour = colour;
    }

    public static readonly BonfireLight TightPool = new(8f, 5.5f, 0.7f, 1f, new Color(1f, 0.4f, 0.12f)), WholeGathering = new(18f, 29f, 1.4f, 2.2f, new Color(1f, 0.48f, 0.185f));
}

public interface IVillageHomes
{
    void Ahead(int seed) { }

    IReadOnlyList<HutPlan.Hut> Huts(int seed);

    IReadOnlyList<VillageRoom> Rooms(int seed);

    IReadOnlyList<SeatStone> Stones(int seed);

    bool CoversTheLoom { get; }

    bool InPlaceOfTheOld { get; }

    BonfireLight Bonfire { get; }
}

public sealed class VillageRoom
{
    public Vector3 floor;
    public float turn, halfWide, halfDeep, high, wall;
    public Vector3 fire, door;
    public bool hearth, lamp;
    public readonly List<(Vector3 at, float facing)> beds = new();

    public Vector3 Local(Vector3 p)
    {
        var d = p - floor;
        float a = turn * Mathf.Deg2Rad, c = Mathf.Cos(a), s = Mathf.Sin(a);
        return new Vector3(d.x * c - d.z * s, d.y, d.x * s + d.z * c);
    }

    public bool Inside(Vector3 p)
    {
        var l = Local(p);
        return Mathf.Abs(l.x) < halfWide && Mathf.Abs(l.z) < halfDeep && l.y > -0.3f && l.y < high;
    }

    public float Reach => Mathf.Sqrt(halfWide * halfWide + halfDeep * halfDeep) + 0.2f;
}
