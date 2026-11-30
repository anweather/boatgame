using System;

// The rock seen falling (D24: harm shows before it lands; D41: the spell's fall, meteors.fallTicks, 1.83 s): from high over the far side of its landing point, away from the caster, straight down a steep line onto the point, reaching it at the strike's landing tick. Fixed by the cast alone, so every machine draws it the same.
public readonly struct MeteorFall
{
    public const double High = 260.0, Beyond = 70.0;

    public readonly double FromX, FromY, FromZ, ToX, ToY, ToZ;
    public readonly long CastTick, LandsAt;
    public readonly int TicksPerSecond;

    public MeteorFall(MeteorCast cast, double x, double groundY, double z, StrikeSpell spell)
    {
        double dx = x - cast.FromX, dz = z - cast.FromZ;
        double far = Math.Sqrt(dx * dx + dz * dz);
        double ox = far > 1e-6 ? dx / far : 1.0, oz = far > 1e-6 ? dz / far : 0.0;
        ToX = x;
        ToY = groundY;
        ToZ = z;
        FromX = x + ox * Beyond;
        FromY = groundY + High;
        FromZ = z + oz * Beyond;
        CastTick = cast.Tick;
        LandsAt = cast.Tick + spell.FallTicks;
        TicksPerSecond = spell.TicksPerSecond;
    }

    public double Seconds => (LandsAt - CastTick) / (double)TicksPerSecond;

    public double Share(double tick) => LandsAt <= CastTick ? 1.0 : Math.Clamp((tick - CastTick) / (LandsAt - CastTick), 0.0, 1.0);

    public bool Falling(double tick) => tick >= CastTick && tick < LandsAt;

    public (double x, double y, double z) At(double tick)
    {
        double s = Share(tick);
        if (s >= 1.0) return (ToX, ToY, ToZ);
        return (FromX + (ToX - FromX) * s, FromY + (ToY - FromY) * s, FromZ + (ToZ - FromZ) * s);
    }

    public (double x, double y, double z) Way
    {
        get
        {
            double dx = ToX - FromX, dy = ToY - FromY, dz = ToZ - FromZ;
            double length = Math.Sqrt(dx * dx + dy * dy + dz * dz);
            return (dx / length, dy / length, dz / length);
        }
    }

    public double Speed => Math.Sqrt((ToX - FromX) * (ToX - FromX) + (ToY - FromY) * (ToY - FromY) + (ToZ - FromZ) * (ToZ - FromZ)) / Seconds;
}
