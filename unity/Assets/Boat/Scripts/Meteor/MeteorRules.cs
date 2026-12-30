using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

// The meteors' plain rules in play (D41, X23; Meteors plays them): the spell's and the strike's rules read from their files and warmed, one cast of each kind played through out of sight so that its methods are compiled before play needs them (Unity's Mono compiles a method at its first call and at nothing else, #1796), a rogue wave running written as a line and read back for a player joining, and the flights that land this tick.
public static class MeteorRules
{
    public static (StrikeSpell spell, StrikeRules rules) Read(string folder)
    {
        var spell = MeteorSpell.FromRules(File.ReadAllText(Path.Combine(folder, MeteorSpell.SpellsFile)), File.ReadAllText(Path.Combine(folder, MeteorSpell.SimFile)));
        var rules = StrikeRules.FromJson(File.ReadAllText(Path.Combine(folder, StrikeRules.FileName)));
        return (spell, rules);
    }

    public static (StrikeSpell spell, StrikeRules rules) Warmed((StrikeSpell spell, StrikeRules rules) read)
    {
        var cast = new MeteorCast(0.0, 0.0, 0.0, 100.0, 0);
        MeteorStrike.Landing(cast, read.rules);
        RogueWave.Focus(cast, read.rules);
        RogueWave.Of(cast, read.rules, read.spell.TicksPerSecond).HeightAt(0.0, 0.0, 6.0);
        LightningStrike.Aim(cast, read.rules);
        LightningStrike.StrikeTick(cast, read.rules);
        var berg = Iceberg.Of(cast, read.rules, read.spell.TicksPerSecond);
        System.Linq.Enumerable.Count(berg.Outline(berg.X, berg.Z));
        foreach (StrikeOn on in System.Enum.GetValues(typeof(StrikeOn))) PlayedOnce(read, on);
        LightningStrike.Resolve(cast, read.rules, new List<TallThing>(), false);
        return read;
    }

    sealed class Rehearsal : IStrikeTargets
    {
        readonly StrikeOn on;
        readonly IStruckBoat[] boats;

        public Rehearsal(StrikeOn on, IStruckBoat boat) => (this.on, boats) = (on, on == StrikeOn.Boat ? new[] { boat } : new IStruckBoat[0]);

        public IReadOnlyList<IStruckBoat> Boats => boats;

        public double SurfaceAt(double x, double z) => 0.0;

        public StrikeGround GroundAt(double x, double z) => on == StrikeOn.Cells ? StrikeGround.Cells(0, 0) : StrikeGround.Sea;
    }

    public static MeteorStrike PlayedOnce((StrikeSpell spell, StrikeRules rules) read, StrikeOn on)
    {
        var deck = new Patches();
        deck.AddGrid("a deck", PatchMaterial.Plank, new Vector3(-2f, 0.5f, -2f), Vector3.right * 0.5f, Vector3.forward * 0.5f, 9, 9);
        deck.Finish();
        var play = new MeteorPlay(read.spell, read.rules, new StrikePatches(_ => deck));
        var cast = new MeteorCast(-30.0, 0.0, 0.0, 0.0, 0);
        var flight = play.Cast(cast, (_, _) => 0.0);
        var (x, z) = ((float)flight.Fall.ToX, (float)flight.Fall.ToZ);
        flight.Fall.At(1.0);
        Landings(play, flight.Fall.LandsAt, new List<(double x, double z, double reach)>());
        Contains(play.Flying, flight);
        var boat = new PatchedBoat(0, deck, new PatchWeather(deck), p => new Vector3(p.x + x, p.y, p.z + z), p => new Vector3(p.x - x, p.y, p.z - z), _ => true, 0.5f, _ => true);
        var strike = play.Land(flight.Fall.LandsAt, new Rehearsal(on, boat))[0];
        play.Rebuilt(cast, on, 0);
        if (strike.Wave == null) return strike;
        var ring = new RingRise(strike.Wave);
        double soon = (strike.LandsAt + 6.0) / read.spell.TicksPerSecond;
        ring.FlowAt(strike.X + 10.0, strike.Z, soon);
        ring.SteepnessAt(strike.X + 10.0, strike.Z, soon);
        ring.Drawn(soon, out _, out _);
        return strike;
    }

    public static string RunningLine(Vector3 from, Vector3 aim, long tick, int on, ulong fate) =>
        string.Join(" ", new[] { from.x, from.y, from.z, aim.x, aim.y, aim.z }.Select(f => f.ToString("R", System.Globalization.CultureInfo.InvariantCulture))) + $" {tick} {on} {fate}";

    public static bool RunningOf(string line, out Vector3 from, out Vector3 aim, out long tick, out int on, out ulong fate)
    {
        from = aim = Vector3.zero;
        tick = 0;
        on = 0;
        fate = 0UL;
        var p = line.Split(' ');
        if (p.Length != 8 && p.Length != 9) return false;
        float F(int i) => float.Parse(p[i], System.Globalization.CultureInfo.InvariantCulture);
        from = new Vector3(F(0), F(1), F(2));
        aim = new Vector3(F(3), F(4), F(5));
        tick = long.Parse(p[6], System.Globalization.CultureInfo.InvariantCulture);
        on = int.Parse(p[7], System.Globalization.CultureInfo.InvariantCulture);
        fate = p.Length > 8 ? ulong.Parse(p[8], System.Globalization.CultureInfo.InvariantCulture) : 0UL;
        return true;
    }

    public static bool Contains(IReadOnlyList<MeteorFlight> flying, MeteorFlight one)
    {
        for (int i = 0; i < flying.Count; i++)
            if (flying[i] == one) return true;
        return false;
    }

    public static bool Landings(MeteorPlay play, long tick, List<(double x, double z, double reach)> landings)
    {
        landings.Clear();
        foreach (var flight in play.Flying)
        {
            if (flight.Fall.LandsAt > tick) continue;
            var (x, z, _) = MeteorStrike.Landing(flight.Cast, play.Rules);
            landings.Add((x, z, MeteorStrike.BurstRadiusOf(play.Spell, flight.Cast.Charge, play.Rules)));
        }
        return landings.Count > 0;
    }
}
