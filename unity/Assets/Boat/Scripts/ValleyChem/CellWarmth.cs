using System;
using Chem;
using CellSky = Chem.Sky;
using CellWeather = Chem.WeatherKind;
using CellWorld = Chem.World;

// The chemistry reading warmth (W22, D57; docs/design/studies/temperature-and-ice.md, section 5), beside the core and not in it (the core is the 5e game's, read only): its host hands in one temperature a chunk in degrees (Degrees, the chunk's column and row; nothing here knows where or when the world is), and between ticks (BetweenTicks), each awake chunk on its own turn of every FreezeEvery ticks of sim.json's snow (TurnOf: a share of the chunks a tick, so no one tick sweeps them all), its thin water (one or two of water, not other liquids) freezes below 0 and thaws above it, and their snow and snowbanks melt above it, each faster the further from 0 (the sim's freeze or thaw chance a PerDegrees off 0, never past every time), through the core's counted chance sites (freeze, melt), so the same seed and temperatures give the same cells. Then, while the world's own weather would snow in the coming tick and its awake chunks are on average at RainAbove or warmer, the stretch is held as rain instead (the core's WeatherSet, let go when it turns cold or the snow ends); a weather held by anything else is left alone. With no warmth handed in nothing here runs, and the core is as it was.
public sealed class CellWarmth
{
    public const double PerDegrees = 5, RainAbove = 1;

    readonly CellWorld world;
    readonly Func<int, int, double> degrees;
    bool holdingRain;

    public CellWarmth(CellWorld world, Func<int, int, double> degrees)
    {
        this.world = world ?? throw new ArgumentNullException(nameof(world));
        this.degrees = degrees ?? throw new ArgumentNullException(nameof(degrees));
    }

    public int Froze { get; private set; }
    public int Thawed { get; private set; }
    public int Melted { get; private set; }

    public static double Chance(double atFiveDegrees, double degreesOffZero) => Math.Min(1.0, atFiveDegrees * Math.Abs(degreesOffZero) / PerDegrees);

    public static bool Rains(double degrees) => degrees >= RainAbove;

    public void BetweenTicks()
    {
        Temper();
        Falls();
    }

    void Falls()
    {
        var sim = world.Rules.Sim;
        int next = world.Tick + 1;
        var natural = CellSky.Weather(sim, world.Seed, next);
        bool snows = natural.Kind == CellWeather.Snow;
        bool warm = AwakeMean(out double mean) && Rains(mean);
        if (holdingRain)
        {
            if (snows && warm && world.WeatherSet.HasValue) return;
            if (world.WeatherSet is { kind: CellWeather.Rain }) world.WeatherSet = null;
            holdingRain = false;
        }
        if (!snows || !warm || world.WeatherSet.HasValue) return;
        var (from, until) = SnowStretch(next);
        world.WeatherSet = (CellWeather.Rain, from, until);
        holdingRain = true;
    }

    void Temper()
    {
        var w = world.Rules.Sim.Weather;
        if (w.FreezeEvery <= 0) return;
        foreach (var (cx, cy) in world.ActiveChunks)
        {
            if (!TurnOf(cx, cy, world.Tick, w.FreezeEvery)) continue;
            double t = degrees(cx, cy);
            if (t == 0) continue;
            var cells = world.ChunkCells(cx, cy);
            double p = Chance(t < 0 ? w.FreezeChance : w.ThawChance, t);
            for (int i = 0; i < cells.Length; i++)
            {
                var c = cells[i];
                if (c.Water == 0 && c.Cover == null) continue;
                int x = (cx << Chunks.Shift) + (i & Chunks.Mask), y = (cy << Chunks.Shift) + (i >> Chunks.Shift);
                if (t < 0) Freeze(c, x, y, p);
                else
                {
                    Thaw(c, x, y, p);
                    Melt(c, x, y, p, w);
                }
            }
        }
    }

    public static bool TurnOf(int cx, int cy, int tick, int every) => ((cx * 7 + cy * 11 + tick) % every + every) % every == 0;

    static bool Thin(Cell c) => c.Water > 0 && c.Water <= 2 && c.Liquid == 0;

    void Freeze(Cell c, int x, int y, double p)
    {
        if (!Thin(c) || c.Frozen || !world.Chance.Happens(ChanceSite.Freeze, x, y, p)) return;
        c.Frozen = true;
        Froze++;
    }

    void Thaw(Cell c, int x, int y, double p)
    {
        if (!Thin(c) || !c.Frozen || !world.Chance.Happens(ChanceSite.Freeze, x, y, p)) return;
        c.Frozen = false;
        Thawed++;
    }

    void Melt(Cell c, int x, int y, double p, WeatherParams w)
    {
        if (c.Cover == null || (c.Cover != w.SnowCover && c.Cover != w.BankCover)) return;
        if (!world.Chance.Happens(ChanceSite.Melt, x, y, p)) return;
        Melted++;
        if (c.Cover == w.BankCover)
        {
            c.Cover = w.SnowCover;
            return;
        }
        c.Cover = null;
        if (c.Water > 0) return;
        c.Water = 1;
        c.Liquid = 0;
    }

    bool AwakeMean(out double mean)
    {
        double sum = 0;
        int n = 0;
        foreach (var (cx, cy) in world.ActiveChunks)
        {
            sum += degrees(cx, cy);
            n++;
        }
        mean = n > 0 ? sum / n : 0;
        return n > 0;
    }

    (int from, int until) SnowStretch(int tick)
    {
        var sim = world.Rules.Sim;
        int length = CellSky.Ticks(sim, sim.Weather.PeriodMinutes), period = tick / length, first = period, last = period;
        while (first > 0 && CellSky.KindOf(sim, world.Seed, first - 1) == CellWeather.Snow) first--;
        while (CellSky.KindOf(sim, world.Seed, last + 1) == CellWeather.Snow) last++;
        return (first * length, (last + 1) * length);
    }
}
