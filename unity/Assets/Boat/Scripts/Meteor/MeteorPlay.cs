using System.Collections.Generic;

// The meteors cast in play (D41), as plain sums: each cast is held as a fall onto its landing point (the reach applied, MeteorStrike.Landing) until its landing tick, then resolved against what lies there at that tick (MeteorStrike.Resolve with the host's IStrikeTargets) and handed back for the host to show: a ring wave into the sea, a splash, steam, the blow on a boat. A boat's harm goes to an IStrikePatches (StrikePatches): the patches the strike tore break and those its burst reached take its heat (D38), first the tearing, then the heat. Playing together (D19) the keeper alone resolves a strike and sends what it landed on; every other peer rebuilds it from that (Rebuilt, against HeardTargets: the boat named holding the point, or the ground the keeper said), which gives the same ring wave, splash and steam, as they are sums of the landing point and tick alone.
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
    public readonly IStrikePatches Patches;
    readonly List<MeteorFlight> flying = new List<MeteorFlight>();

    public MeteorPlay(StrikeSpell spell, StrikeRules rules, IStrikePatches patches)
    {
        Spell = spell;
        Rules = rules;
        Patches = patches;
    }

    public IReadOnlyList<MeteorFlight> Flying => flying;

    public readonly List<MeteorCast> LandedCasts = new List<MeteorCast>();

    public long TickAt(double world) => (long)System.Math.Floor(world * Spell.TicksPerSecond);

    public MeteorFlight Cast(MeteorCast cast, System.Func<double, double, double> groundY)
    {
        var (x, z, isShort) = MeteorStrike.Landing(cast, Rules);
        var flight = new MeteorFlight(cast, new MeteorFall(cast, x, groundY(x, z), z, Spell), isShort);
        flying.Add(flight);
        return flight;
    }

    public MeteorFlight Heard(MeteorCast cast)
    {
        for (int i = 0; i < flying.Count; i++)
        {
            var f = flying[i].Cast;
            if (f.Tick != cast.Tick || f.FromX != cast.FromX || f.FromZ != cast.FromZ || f.AimX != cast.AimX || f.AimZ != cast.AimZ) continue;
            var found = flying[i];
            flying.RemoveAt(i);
            return found;
        }
        return null;
    }

    public MeteorStrike Rebuilt(MeteorCast cast, StrikeOn on, int boat)
    {
        Heard(cast);
        return MeteorStrike.Resolve(cast, Spell, Rules, new HeardTargets(on, boat));
    }

    public List<MeteorStrike> Land(long tick, IStrikeTargets targets)
    {
        var landed = new List<MeteorStrike>();
        LandedCasts.Clear();
        for (int i = 0; i < flying.Count; i++)
        {
            if (flying[i].Fall.LandsAt > tick) continue;
            var strike = MeteorStrike.Resolve(flying[i].Cast, Spell, Rules, targets);
            foreach (var boat in strike.Boats)
            {
                foreach (int patch in boat.Torn) Patches.Tear(boat.Boat, patch);
                foreach (var patch in boat.Heat) Patches.Heat(boat.Boat, patch.Patch, patch.Heat);
            }
            landed.Add(strike);
            LandedCasts.Add(flying[i].Cast);
            flying.RemoveAt(i);
            i--;
        }
        return landed;
    }
}

public sealed class HeardTargets : IStrikeTargets
{
    sealed class Named : IStruckBoat
    {
        public int Id { get; set; }
        public bool Holds(double x, double z, long tick) => true;
        public int PatchCount => 0;
        public (double x, double y, double z) PatchAt(int patch, long tick) => (0, 0, 0);
        public double DeckAt(double x, double z, long tick) => 0;
        public bool Sheltered(int patch) => false;
        public string MaterialOf(int patch) => "";
    }

    readonly StrikeOn on;
    readonly IStruckBoat[] boats;

    public HeardTargets(StrikeOn on, int boat)
    {
        this.on = on;
        boats = on == StrikeOn.Boat ? new IStruckBoat[] { new Named { Id = boat } } : new IStruckBoat[0];
    }

    public IReadOnlyList<IStruckBoat> Boats => boats;

    public double SurfaceAt(double x, double z) => 0;

    public StrikeGround GroundAt(double x, double z) => on == StrikeOn.Cells ? StrikeGround.Cells((int)System.Math.Floor(x / 1.5), (int)System.Math.Floor(z / 1.5)) : StrikeGround.Sea;
}
