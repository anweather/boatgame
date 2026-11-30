using System.Collections.Generic;

// The meteors cast in play (D41), as plain sums: each cast is held as a fall onto its landing point (the reach applied, MeteorStrike.Landing) until its landing tick, then resolved against what lies there at that tick (MeteorStrike.Resolve with the host's IStrikeTargets) and handed back for the host to show: a ring wave into the sea, a splash, steam, the blow on a boat. A boat's heat goes to an IStrikeHeat, the patches' when they come (D38); until then NoPatchesYet takes it and keeps the sum.
public interface IStrikeHeat
{
    void Heat(int boat, int patch, double amount);
}

public sealed class NoPatchesYet : IStrikeHeat
{
    public double Taken { get; private set; }
    public int Patches { get; private set; }

    public void Heat(int boat, int patch, double amount)
    {
        Taken += amount;
        Patches++;
    }
}

public sealed class MeteorFlight
{
    public readonly MeteorCast Cast;
    public readonly MeteorFall Fall;
    public readonly bool Short;

    public MeteorFlight(MeteorCast cast, MeteorFall fall, bool isShort)
    {
        Cast = cast;
        Fall = fall;
        Short = isShort;
    }
}

public sealed class MeteorPlay
{
    public readonly StrikeSpell Spell;
    public readonly StrikeRules Rules;
    public readonly IStrikeHeat Heat;
    readonly List<MeteorFlight> flying = new List<MeteorFlight>();

    public MeteorPlay(StrikeSpell spell, StrikeRules rules, IStrikeHeat heat)
    {
        Spell = spell;
        Rules = rules;
        Heat = heat;
    }

    public IReadOnlyList<MeteorFlight> Flying => flying;

    public long TickAt(double world) => (long)System.Math.Floor(world * Spell.TicksPerSecond);

    public MeteorFlight Cast(MeteorCast cast, System.Func<double, double, double> groundY)
    {
        var (x, z, isShort) = MeteorStrike.Landing(cast, Rules);
        var flight = new MeteorFlight(cast, new MeteorFall(cast, x, groundY(x, z), z, Spell), isShort);
        flying.Add(flight);
        return flight;
    }

    public List<MeteorStrike> Land(long tick, IStrikeTargets targets)
    {
        var landed = new List<MeteorStrike>();
        for (int i = 0; i < flying.Count; i++)
        {
            if (flying[i].Fall.LandsAt > tick) continue;
            var strike = MeteorStrike.Resolve(flying[i].Cast, Spell, Rules, targets);
            foreach (var boat in strike.Boats)
                foreach (var patch in boat.Heat)
                    Heat.Heat(boat.Boat, patch.Patch, patch.Heat);
            landed.Add(strike);
            flying.RemoveAt(i);
            i--;
        }
        return landed;
    }
}
