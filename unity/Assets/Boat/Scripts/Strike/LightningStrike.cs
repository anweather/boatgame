using System;
using System.Collections.Generic;

// A lightning charm's bolt (X24, docs/design/spells/lightning.md; the user, 2026-11-30): aimed where the caster looks, up to the rules' reach along the line to it; it gathers for gatherTicks (the black cloud and the glow on what it will take: its warning, D24) and strikes at the cast's tick plus those. It takes the tallest thing standing standsOver or more over the sea within strikingDistance of the aim (a masthead, a sailor standing on a canoe, a berg), the nearest the aim of two as tall (to the centimetre), then the lower kind, id and part; else the ground if the aim is over land, else the water at the aim. Fixed by the geometry at the strike's tick, never a roll (D2). In the water the charge spreads: within knockDown a body in it is knocked down, out to jolt it is jolted, its hands opening (InWater); on a mast anyone on it more than throwsDownOver over the deck is thrown down, and anyone within sideFlash of its foot knocked down by the side flash. Thunder comes at the speed of sound. Every number is strikes.json's lightning block; the knock-down's reach is the chemistry core's own conduct flood on its cells (ConductDisc). Plain sums: the keeper resolves it, every peer rebuilds the same bolt from what it struck.
public enum BoltOn
{
    Water,
    Mast,
    Body,
    Ground,
}

public enum WaterHarm
{
    None,
    Jolted,
    KnockedDown,
}

public readonly struct TallThing
{
    public readonly BoltOn Kind;
    public readonly int Id, Part;
    public readonly double X, Top, Z;

    public TallThing(BoltOn kind, int id, int part, double x, double top, double z)
    {
        Kind = kind;
        Id = id;
        Part = part;
        X = x;
        Top = top;
        Z = z;
    }
}

public sealed class LightningBolt
{
    public MeteorCast Cast { get; set; }
    public double AimX { get; set; }
    public double AimZ { get; set; }
    public bool Short { get; set; }
    public BoltOn On { get; set; }
    public int Id { get; set; } = -1;
    public int Part { get; set; } = -1;
    public double X { get; set; }
    public double Top { get; set; }
    public double Z { get; set; }
    public long StrikesAt { get; set; }

    public int Code => (int)On + 8 * Math.Max(0, Part);

    public static (BoltOn on, int part) OfCode(int code) => ((BoltOn)(code & 7), code >> 3);
}

public static class LightningStrike
{
    public const double SoundSpeed = 343.0, CrackWithin = 2500.0;

    public static (double x, double z, bool isShort) Aim(MeteorCast cast, StrikeRules rules)
    {
        double dx = cast.AimX - cast.FromX, dz = cast.AimZ - cast.FromZ;
        double far = Math.Sqrt(dx * dx + dz * dz);
        if (far <= rules.LightningReach) return (cast.AimX, cast.AimZ, false);
        return (cast.FromX + dx * rules.LightningReach / far, cast.FromZ + dz * rules.LightningReach / far, true);
    }

    public static long StrikeTick(MeteorCast cast, StrikeRules rules) => cast.Tick + (long)rules.LightningGatherTicks;

    public static LightningBolt Resolve(MeteorCast cast, StrikeRules rules, IReadOnlyList<TallThing> tall, bool aimOverLand)
    {
        var (x, z, isShort) = Aim(cast, rules);
        var bolt = new LightningBolt { Cast = cast, AimX = x, AimZ = z, Short = isShort, StrikesAt = StrikeTick(cast, rules), On = aimOverLand ? BoltOn.Ground : BoltOn.Water, X = x, Z = z };
        int best = -1;
        double reach2 = rules.LightningStrikingDistance * rules.LightningStrikingDistance;
        for (int i = 0; i < tall.Count; i++)
        {
            var t = tall[i];
            double d2 = (t.X - x) * (t.X - x) + (t.Z - z) * (t.Z - z);
            if (t.Top < rules.LightningStandsOver || d2 > reach2) continue;
            if (best < 0 || Taller(t, tall[best], x, z)) best = i;
        }
        if (best < 0) return bolt;
        var hit = tall[best];
        bolt.On = hit.Kind;
        bolt.Id = hit.Id;
        bolt.Part = hit.Part;
        bolt.X = hit.X;
        bolt.Top = hit.Top;
        bolt.Z = hit.Z;
        return bolt;
    }

    static long Centimetres(double m) => (long)Math.Round(m * 100.0);

    static bool Taller(TallThing a, TallThing b, double x, double z)
    {
        long ta = Centimetres(a.Top), tb = Centimetres(b.Top);
        if (ta != tb) return ta > tb;
        long da = Centimetres(Math.Sqrt((a.X - x) * (a.X - x) + (a.Z - z) * (a.Z - z))), db = Centimetres(Math.Sqrt((b.X - x) * (b.X - x) + (b.Z - z) * (b.Z - z)));
        if (da != db) return da < db;
        if (a.Kind != b.Kind) return a.Kind < b.Kind;
        if (a.Id != b.Id) return a.Id < b.Id;
        return a.Part < b.Part;
    }

    public static WaterHarm InWater(double distance, StrikeRules rules) =>
        distance <= rules.LightningKnockDown ? WaterHarm.KnockedDown : distance <= rules.LightningJolt ? WaterHarm.Jolted : WaterHarm.None;

    public static bool ThrowsDown(double overDeck, StrikeRules rules) => overDeck > rules.LightningThrowsDownOver;

    public static bool SideFlash(double fromFoot, StrikeRules rules) => fromFoot <= rules.LightningSideFlash;

    public static double ThunderSeconds(double distance) => distance / SoundSpeed;

    public static bool Cracks(double distance) => distance < CrackWithin;

    public static double ConductDisc(int conductLimit, double cellMetres) => Math.Sqrt(conductLimit * cellMetres * cellMetres / Math.PI);
}
