// One row of a town's own night (#1671; docs/research/experiments/1671-town-lights/): which places of its plan are lit (from: its ways of some kinds, its buildings or its street things by name, its great building), how far apart along a way and how high over the ground, the light's colour (its brightness in it) and size, how it moves (NightMove: its brightness falling by depth and coming back each period seconds of the 20 minute day, neighbours apart by ripple of a turn, lifted by lift metres), and when it goes out (a share of the dark, from outFrom at the lowest light to outTo at the highest; 1 never). Plain data: CityNightLights lays it.
using UnityEngine;

public enum NightFrom
{
    Ways,
    Buildings,
    Things,
    Great,
}

public readonly struct NightMove
{
    public readonly float depth, period, ripple, lift;
    public readonly bool climbs, apart;

    public NightMove(float depth, float period, float ripple = 0f, float lift = 0f, bool climbs = false, bool apart = false)
    {
        this.depth = depth;
        this.period = period;
        this.ripple = ripple;
        this.lift = lift;
        this.climbs = climbs;
        this.apart = apart;
    }

    public static readonly NightMove Still = default;
}

public sealed class NightRow
{
    public string name = "";
    public NightFrom from;
    public string[] of = System.Array.Empty<string>();
    public Color colour = Color.white;
    public float every = 20f, over = 2f, size = 1f, outFrom = 1f, outTo = 1f;
    public int along = 1, most = 400;
    public bool doubled, onlyHere;
    public NightMove move;
}
