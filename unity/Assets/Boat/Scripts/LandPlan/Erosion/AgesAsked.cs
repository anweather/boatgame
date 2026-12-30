using System;

// What the long ages are asked (#1770): an island's ground on a square grid, how much of it may be worn, where the rain falls, for how many years, and how hard its rock is. A cell is in 256ths of a metre, a height in WaterCuts.One to a metre, shares in 256ths; strand is how much of a beach each place belongs to, asked only where the dirt stays. Its rock lies in tilted beds, one hard in three, as lava and ash do, or level where the land says so, and what stands over capped is hard whatever its bed (a tableland's cap). Where widens is over nought a stream with widensFrom square metres of ground above it eats at its sides too, so its valley has a floor and its head opens to a bowl. How much higher than its hills are today the land stood when it was young (stoodOver, a share) is for whoever fills the ground.
public sealed class AgesAsked
{
    public const int FirstSoil = WaterCuts.One, LeastLand = WaterCuts.One / 2, LiesTo = 16, HardStands = 370, SoftStands = 235, Bed = 15 * WaterCuts.One, Across = 110;

    public int seed, wide, cell, levels = 4, years = 25000, soft = 60000, soil = 150000, slack = 200, creep = 5200, wanders = 3000, uneven = 230;
    public int hardStands = HardStands, softStands = SoftStands, bed = Bed, widens, widensFrom = 20000, capped = int.MaxValue;
    public double hardCuts = 0.35, stoodOver;
    public float hardShare = 0.34f;
    public bool level;
    public int[] ground, holds, rain, strand;
    public bool dirtStays;
    public int fromEast = 1, fromNorth;

    static readonly int[] Steps = { 24, 14, 9, 6 }, Share = { 48, 26, 18, 8 };

    public int StepsOf(int level) => Steps[Math.Min(level + 4 - levels, 3)];

    public int YearsOf(int level) => level == levels - 1 ? years - YearsBefore(level) : years * Share[Math.Min(level + 4 - levels, 3)] / 100;

    int YearsBefore(int level)
    {
        int sum = 0;
        for (int l = 0; l < level; l++) sum += YearsOf(l);
        return sum;
    }

    public double SoftnessAt(int height, int east, int north, out int stands)
    {
        double tilted = (double)height + (level ? 0.0 : east * 9.0 * TiltEast + north * 9.0 * TiltNorth) + 4000.0 * WaterCuts.One;
        int lies = (int)Math.Floor(tilted / bed);
        bool hard = height >= capped || Seeded.Unit(seed, lies, 1770) < hardShare;
        stands = hard ? hardStands : softStands;
        double here = Math.Floor(soft * (256.0 - uneven + 2.0 * uneven * Patch(east, north)) / 256.0);
        return hard ? Math.Floor(here * hardCuts) : here;
    }

    public void RainFrom(int east, int north)
    {
        (fromEast, fromNorth) = (east, north);
        rain = new int[wide * wide];
        double half = wide / 2, longest = WaterCuts.Root((double)east * east + (double)north * north);
        for (int c = 0; c < rain.Length; c++)
        {
            double toward = Math.Floor(((c % wide - half) * east + (c / wide - half) * north) * 430.0 / (half * longest));
            rain[c] = 256 + (int)Math.Max(-180.0, Math.Min(180.0, toward));
        }
    }

    double Patch(int east, int north)
    {
        int size = Across * 256, x = east / size, y = north / size;
        double u = Math.Floor((east - x * size) * 256.0 / size), v = Math.Floor((north - y * size) * 256.0 / size);
        double a = Grain(x, y) * (256.0 - u) + Grain(x + 1, y) * u, b = Grain(x, y + 1) * (256.0 - u) + Grain(x + 1, y + 1) * u;
        return Math.Floor((a * (256.0 - v) + b * v) / 65536.0) / 256.0;
    }

    int Grain(int x, int y) => (int)(Seeded.Grain(seed, x + 700, y + 900) * 256f);

    int TiltEast => (int)(Seeded.Unit(seed, 1, 1771) * 9f) - 4;

    int TiltNorth => (int)(Seeded.Unit(seed, 2, 1771) * 9f) - 4;
}
