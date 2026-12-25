using System;
using System.Collections.Generic;

// Where a cast meteor lands and what it does there (D41; the user: "I want meteors. I also want to be able to cast a meteor into the ocean. And from a boat. And onto a boat from the land or from another boat."), as plain sums with no engine and no draw. The aim is a point fixed in the world, not on the deck: the rock falls from the sky onto it the spell's fall after the cast (the chemistry rules' meteors.fallTicks), so the caster's deck moving under it changes nothing but where the boats are when it lands, and a point past the rules' reach falls short, at the reach along the line to it. What lies there at the landing tick, asked of the host (IStrikeTargets), decides: a boat that holds the point (the caster's own, if she sailed under it; a smaller ring goes into the sea from her, the user: "Smaller ring too"), else the chemistry cells (handed to the core's own meteor cast, unchanged) or the sea (a splash, a puff of steam and a ring wave). The burst stands on the deck where it lands (the boat's deck there), else on the sea or the ground. Every boat with patches inside the burst, a sphere round its middle, takes its heat on each patch open to it (none under another: a deck below, her hold), in the patches' units, and a blow at the patch nearest its middle; the boat it lands on is torn too: each patch within the tearing radius of its middle (the rules' tear, by its material's share: the deck where it lands, her side where it reaches over the rail) breaks.
public readonly struct StrikeSpell
{
    public readonly string Id;
    public readonly int Radius, Power, Push, FallTicks, TicksPerSecond;

    public StrikeSpell(string id, int radius, int power, int push, int fallTicks, int ticksPerSecond)
    {
        Id = id;
        Radius = radius;
        Power = power;
        Push = push;
        FallTicks = fallTicks;
        TicksPerSecond = ticksPerSecond;
    }
}

public readonly struct MeteorCast
{
    public readonly double FromX, FromZ, AimX, AimZ;
    public readonly long Tick;
    public readonly int Charge;

    public MeteorCast(double fromX, double fromZ, double aimX, double aimZ, long tick, int charge = 1)
    {
        FromX = fromX;
        FromZ = fromZ;
        AimX = aimX;
        AimZ = aimZ;
        Tick = tick;
        Charge = Math.Max(1, charge);
    }
}

public enum StrikeOn
{
    Sea,
    Cells,
    Boat,
}

public readonly struct CellsCast
{
    public readonly string Spell;
    public readonly int X, Y, Dir, Charge;
    public readonly long Tick;

    public CellsCast(string spell, int x, int y, int charge, long tick)
    {
        Spell = spell;
        X = x;
        Y = y;
        Dir = 0;
        Charge = charge;
        Tick = tick;
    }
}

public readonly struct Splash
{
    public readonly double X, Z, Radius, Height;
    public readonly long Tick, Ticks;

    public Splash(double x, double z, long tick, double radius, double height, long ticks)
    {
        X = x;
        Z = z;
        Tick = tick;
        Radius = radius;
        Height = height;
        Ticks = ticks;
    }
}

public readonly struct SteamPuff
{
    public readonly double X, Z, Radius, Amount;
    public readonly long Tick, LifeTicks;

    public SteamPuff(double x, double z, long tick, double radius, double amount, long lifeTicks)
    {
        X = x;
        Z = z;
        Tick = tick;
        Radius = radius;
        Amount = amount;
        LifeTicks = lifeTicks;
    }
}

public readonly struct PatchHeat
{
    public readonly int Patch;
    public readonly double Heat, Distance;

    public PatchHeat(int patch, double heat, double distance)
    {
        Patch = patch;
        Heat = heat;
        Distance = distance;
    }
}

public readonly struct Blow
{
    public readonly double AtX, AtY, AtZ, X, Y, Z;

    public Blow((double x, double y, double z) at, (double x, double y, double z) impulse)
    {
        (AtX, AtY, AtZ) = at;
        (X, Y, Z) = impulse;
    }

    public double Size => Math.Sqrt(X * X + Y * Y + Z * Z);
}

public sealed class BoatStruck
{
    public readonly int Boat;
    public readonly IReadOnlyList<PatchHeat> Heat;
    public readonly Blow Blow;
    public readonly IReadOnlyList<int> Torn;

    public BoatStruck(int boat, IReadOnlyList<PatchHeat> heat, Blow blow, IReadOnlyList<int> torn = null)
    {
        Boat = boat;
        Heat = heat;
        Blow = blow;
        Torn = torn ?? Array.Empty<int>();
    }
}

public sealed class MeteorStrike
{
    public StrikeOn On { get; private set; }
    public double X { get; private set; }
    public double Z { get; private set; }
    public double Y { get; private set; }
    public long LandsAt { get; private set; }
    public bool Short { get; private set; }
    public int Boat { get; private set; } = -1;
    public double BurstRadius { get; private set; }
    public CellsCast Cells { get; private set; }
    public Splash Splash { get; private set; }
    public SteamPuff Steam { get; private set; }
    public WaveGroup Wave { get; private set; }
    public IReadOnlyList<BoatStruck> Boats { get; private set; } = Array.Empty<BoatStruck>();

    public static (double x, double z, bool isShort) Landing(MeteorCast cast, StrikeRules rules)
    {
        double dx = cast.AimX - cast.FromX, dz = cast.AimZ - cast.FromZ;
        double far = Math.Sqrt(dx * dx + dz * dz);
        if (far <= rules.Reach) return (cast.AimX, cast.AimZ, false);
        return (cast.FromX + dx * rules.Reach / far, cast.FromZ + dz * rules.Reach / far, true);
    }

    public static double BurstRadiusOf(StrikeSpell spell, int charge, StrikeRules rules) => (spell.Radius + charge - 1 + 0.5) * rules.CellMetres;

    public static double MiddleHeat(StrikeSpell spell, int charge, StrikeRules rules) => spell.Power * charge * rules.PatchHeatPerCoreHeat * rules.BurstHeatSeconds;

    public static MeteorStrike Resolve(MeteorCast cast, StrikeSpell spell, StrikeRules rules, IStrikeTargets targets)
    {
        var (x, z, isShort) = Landing(cast, rules);
        long lands = cast.Tick + spell.FallTicks;
        var strike = new MeteorStrike { X = x, Z = z, LandsAt = lands, Short = isShort, BurstRadius = BurstRadiusOf(spell, cast.Charge, rules) };
        foreach (var boat in targets.Boats)
        {
            if (!boat.Holds(x, z, lands)) continue;
            strike.On = StrikeOn.Boat;
            strike.Boat = boat.Id;
            strike.Y = boat.DeckAt(x, z, lands);
            strike.Wave = strike.Ring(spell, cast.Charge, rules, rules.WaveBoatShare);
            break;
        }
        if (strike.On != StrikeOn.Boat)
        {
            strike.Y = targets.SurfaceAt(x, z);
            var ground = targets.GroundAt(x, z);
            if (ground.Kind == StrikeGroundKind.Cells)
            {
                strike.On = StrikeOn.Cells;
                strike.Cells = new CellsCast(spell.Id, ground.CellX, ground.CellY, cast.Charge, lands);
            }
            else
            {
                strike.On = StrikeOn.Sea;
                strike.IntoTheSea(spell, cast.Charge, rules);
            }
        }
        strike.Boats = strike.BoatsInTheBurst(spell, cast.Charge, rules, targets);
        return strike;
    }

    void IntoTheSea(StrikeSpell spell, int charge, StrikeRules rules)
    {
        int tps = spell.TicksPerSecond;
        int side = 2 * (spell.Radius + charge - 1) + 1;
        Splash = new Splash(X, Z, LandsAt, BurstRadius, rules.SplashHeight * charge, (long)Math.Round(rules.SplashSeconds * tps));
        Steam = new SteamPuff(X, Z, LandsAt, BurstRadius, side * side * rules.SteamLevel, (long)Math.Round(rules.SteamSeconds * tps));
        Wave = Ring(spell, charge, rules, 1.0);
    }

    WaveGroup Ring(StrikeSpell spell, int charge, StrikeRules rules, double share) =>
        new WaveGroup(X, Z, LandsAt, spell.TicksPerSecond, rules.WaveHeight * charge * share, rules.WaveLength, BurstRadius, rules.WaveRingLengths, rules.WaveFadeSeconds, rules.WaveEndsBelow);

    List<BoatStruck> BoatsInTheBurst(StrikeSpell spell, int charge, StrikeRules rules, IStrikeTargets targets)
    {
        var struck = new List<BoatStruck>();
        double middle = MiddleHeat(spell, charge, rules);
        double blowMiddle = spell.Push * charge * rules.BlowPerPush;
        foreach (var boat in targets.Boats)
        {
            var heat = new List<PatchHeat>();
            var torn = new List<int>();
            bool landedOn = On == StrikeOn.Boat && boat.Id == Boat;
            int nearest = -1;
            double nearestD = double.MaxValue;
            (double x, double y, double z) nearestAt = default;
            for (int i = 0; i < boat.PatchCount; i++)
            {
                var p = boat.PatchAt(i, LandsAt);
                double d = DistanceTo(p);
                if (landedOn && d <= rules.TearRadiusOf(boat.MaterialOf(i))) torn.Add(i);
                if (d > BurstRadius || boat.Sheltered(i)) continue;
                heat.Add(new PatchHeat(i, middle * Share(d, rules.BurstEdgeShare), d));
                if (d < nearestD)
                {
                    nearest = i;
                    nearestD = d;
                    nearestAt = p;
                }
            }
            if (nearest < 0) continue;
            struck.Add(new BoatStruck(boat.Id, heat, new Blow(nearestAt, BlowAt(nearestAt, nearestD, blowMiddle * Share(nearestD, rules.BlowEdgeShare))), torn));
        }
        return struck;
    }

    public double DistanceTo((double x, double y, double z) p)
    {
        double dx = p.x - X, dy = p.y - Y, dz = p.z - Z;
        return Math.Sqrt(dx * dx + dy * dy + dz * dz);
    }

    double Share(double d, double edgeShare) => 1.0 - (1.0 - edgeShare) * d / BurstRadius;

    (double x, double y, double z) BlowAt((double x, double y, double z) at, double d, double size)
    {
        double side = d / BurstRadius;
        double ox = d > 1e-9 ? (at.x - X) / d : 0.0, oz = d > 1e-9 ? (at.z - Z) / d : 0.0;
        double vx = ox * side, vy = -(1.0 - side), vz = oz * side;
        double length = Math.Sqrt(vx * vx + vy * vy + vz * vz);
        return (vx / length * size, vy / length * size, vz / length * size);
    }
}
