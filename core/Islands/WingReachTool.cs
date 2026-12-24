using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// How far one gets under a wing of sailcloth from the Lip of the city above the clouds (brief 412), flown in the game's own rules by a pilot who does what the page's friend does (WingPilot), round the mountain as it stands and in its cloud: `wing-reach` prints how far and how long by the way one goes and the wind of the day, and `wing-reach isles <seed ...>` which islands of a world lie in the ring, which of them each wind lets one come down on, and where a crew does well to lie.
[PlaceTool("wing-reach")]
public static class WingReachTool
{
    const float Beyond = 40f;
    static readonly TownSpot Spot = TownSpots.Of(PeakHanging.Key).Value;
    static readonly PlaceMountain Peak = PlaceRocks.Mountain(Spot);
    static Vector2 Axis => Spot.centre + Peak.off;

    public readonly struct Came
    {
        public readonly Vector2 at;
        public readonly float minutes;
        public readonly WingComesDown how;

        public Came(Vector2 at, float minutes, WingComesDown how) => (this.at, this.minutes, this.how) = (at, minutes, how);
    }

    public static Came Flown(Vector2 to, Vector2 wind, float hour, bool far, Func<Vector2, float> isles = null)
    {
        var place = PeakHangingGround.Wings;
        Vector2 corner = Spot.centre - Vector2.one * Spot.size * 0.5f;
        float Ground(float x, float z)
        {
            var off = new Vector2(x, z) - Spot.centre;
            if (Mathf.Abs(off.x) < Spot.size * 0.5f + Beyond && Mathf.Abs(off.y) < Spot.size * 0.5f + Beyond) return float.MinValue;
            float land = (off - Peak.off).magnitude < Peak.reach ? Peak.high(off - Peak.off) : -100f;
            return isles != null ? Mathf.Max(land, isles(new Vector2(x, z))) : land;
        }
        var day = new WingDay { hour = hour, wind = wind, overcast = 0.9f, humidity = 0.6f, wall = corner + place.wall, intoWall = place.intoWall, mountain = Axis, reach = Peak.reach, ground = Ground };
        var f = new WingFlight(new Vector3(corner.x + 22f, 20.03f - Spot.sea, corner.y + place.stand.z), -Mathf.PI * 0.5f, 5f, day.Air)
        {
            surface = (x, z) => Mathf.Max(0f, Ground(x, z)), water = (x, z) => Ground(x, z) < 0f, clear = WingDay.Sees(hour),
        };
        var pilot = new WingPilot { to = to, glides = far, looks = true };
        for (int t = 0; t < 60 * 2400 && f.Flies; t++) f.Goes(WingFlight.Tick, pilot.Wishes(f, WingFlight.Tick));
        return new Came(new Vector2(f.wing.at.x, f.wing.at.z), f.Aloft / 60f, f.Ended);
    }

    static Vector2 Way(float degrees) => new(Mathf.Sin(degrees * Mathf.Deg2Rad), Mathf.Cos(degrees * Mathf.Deg2Rad));

    static readonly string[] Named = { "north", "north-east", "east", "south-east", "south", "south-west", "west", "north-west" };
    static readonly (string name, float speed)[] Winds = { ("none", 0f), ("light, 4 m/s", 4f), ("fresh, 8 m/s", 8f), ("strong, 13 m/s", 13f) };

    public static int Run(string[] args)
    {
        if (args.Length > 1 && args[1] == "isles") return Isles(args.Skip(2).Select(int.Parse).DefaultIfEmpty(1).ToArray());
        Console.WriteLine("The wind blows towards the east. How far from the Lip one comes down, km, and in how many minutes:");
        Console.WriteLine("| one goes | " + string.Join(" | ", Winds.Select(w => w.name)) + " |");
        Console.WriteLine("|---|" + string.Concat(Winds.Select(_ => "---|")));
        var rows = new string[Named.Length];
        LowWork.For(0, Named.Length, k => rows[k] = $"| {Named[k]} | " + string.Join(" | ", Winds.Select(w =>
        {
            var came = Flown(Spot.centre + Way(45f * k) * 30000f, new Vector2(w.speed, 0f), 16f, true);
            return FormattableString.Invariant($"{(came.at - Spot.centre).magnitude / 1000f:0.0} in {came.minutes:0}{(came.how is WingComesDown.InTheTrees ? " (the slope)" : "")}");
        })) + " |");
        foreach (string r in rows) Console.WriteLine(r);
        return 0;
    }

    static int Isles(int[] seeds)
    {
        foreach (int seed in seeds)
        {
            var near = new List<IslandPlan>();
            IslandPlan.Near(seed, Spot.centre, 14000f, near);
            near = near.Where(p => !Spot.Crowded(p)).OrderBy(p => (p.centre - Spot.centre).magnitude).ToList();
            Console.WriteLine($"\nWorld {seed}: {near.Count} islands within 14 km");
            Console.WriteLine("| island | from the peak, km | way | half as wide, m | " + string.Join(" | ", Winds.Take(3).SelectMany(w => w.speed == 0f ? new[] { "no wind" } : new[] { w.name + " with one", w.name + " against" })) + " |");
            Console.WriteLine("|---|---|---|---|" + string.Concat(Enumerable.Repeat("---|", 5)));
            var rows = new string[near.Count];
            LowWork.For(0, near.Count, k => rows[k] = Row(near[k]));
            foreach (string r in rows) Console.WriteLine(r);
        }
        return 0;
    }

    static string Row(IslandPlan p)
    {
        var off = p.centre - Spot.centre;
        var way = off.normalized;
        string Said(Vector2 wind)
        {
            var came = Flown(p.centre, wind, 16f, false, q => (q - p.centre).magnitude < p.half * 1.5f ? p.Height(q) : -100f);
            float left = Mathf.Max(0f, (came.at - p.centre).magnitude - p.half);
            return left <= 0f && came.how is (WingComesDown.OnItsFeet or WingComesDown.InTheTrees) ? FormattableString.Invariant($"on it, {came.minutes:0} min") : left < 400f ? FormattableString.Invariant($"beside it, {came.minutes:0} min") : FormattableString.Invariant($"{left / 1000f:0.0} km short");
        }
        var cells = new List<string> { Said(Vector2.zero) };
        foreach (var w in Winds.Skip(1).Take(2)) cells.AddRange(new[] { Said(way * w.speed), Said(way * -w.speed) });
        return FormattableString.Invariant($"| {p.kind} | {off.magnitude / 1000f:0.0} | {Named[Mathf.RoundToInt(Mathf.Repeat(Mathf.Atan2(off.x, off.y) * Mathf.Rad2Deg, 360f) / 45f) % 8]} | {p.half:0} | ") + string.Join(" | ", cells) + " |";
    }
}
