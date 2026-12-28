using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Where one stops on the way up to the city above the clouds in play: the harbour in the rain at the mountain's foot, whose houses and quay are the way up's own (WayUp, WayUpHarbour), and the two landings of the lift, each a shelf in the wall with a keeper's house, a wheel, a kettle on the embers and somebody at work. Everything is set by hand, in each stop's own metres from its corner; between them the stair (PeakStair) in squares that lap over one another (Reaches); its ground is PeakStopGround, what stands on it PeakStopWorks, where on the mountain it lies PeakSeats.
public sealed class PeakStop
{
    public string key;
    public int run = -1;
    public PeakSeats.Seat seat;
    public Func<IReadOnlyList<SettlementBuilding>> buildings;
    public (string name, Vector3[] line, float half)[] ways;
    public (Vector3 stand, Vector3 faces)? begins;
    public Vector2? quay;
    public Vector3[] eyes;
    public (string name, Vector3 at, float turn, PlacePose pose, float tall, Color cloth, bool old)[] folk;

    public int People => folk.Length;

    public Vector3 Corner => new(seat.corner.x, PeakMountain.Sea, seat.corner.y);

    public Vector3 Here(Vector3 town) => town - Corner;

    public SettlementPlan Settlement()
    {
        var plan = new SettlementPlan(key);
        plan.buildings.AddRange(buildings());
        foreach (var w in ways) plan.ways.Add((w.line.Select(p => new Vector2(p.x, p.z)).ToArray(), w.half));
        plan.pieces.AddRange(PeakStopWorks.Pieces(this));
        return plan;
    }

    public IEnumerable<PlacePerson> Folk(PlaceHour hour) => folk.Select((f, i) => new PlacePerson(f.at, f.turn, hour != PlaceHour.Noon && f.pose == PlacePose.Play ? PlacePose.Stand : f.pose, i, f.tall, f.cloth, f.old));
}

public static class PeakStops
{
    public const string HarbourKey = "peak-foot", LowKey = "peak-low-landing", HighKey = "peak-high-landing", StairKey = "peak-stair-";

    static readonly Color Felt = new(0.51f, 0.49f, 0.46f), Undyed = new(0.86f, 0.84f, 0.79f), Tawny = new(0.66f, 0.54f, 0.39f), Dun = new(0.27f, 0.22f, 0.19f), Deep = new(0.1f, 0.19f, 0.46f);

    static float Half => PeakSeats.LandingSize * 0.5f;

    static IReadOnlyList<SettlementBuilding> Keepers(string name, float high, int seed) => new[] { new SettlementBuilding(new Vector2(Half + 5.4f, Half + 5.2f), new Vector2(0f, -1f), 5.4f, 4.4f, high + 0.12f, 2.25f, 1f, PeakParts.Board, PeakParts.Slate, false, true, seed, new SettlementHousehold("home", name, true, CottageTrade.Labourer, Standing.Middle), VillageWalling.Plank, PeakHangingKit.LedgeHouse) };

    static PeakStop Landing(string key, PeakSeats.Seat seat, float high, string keeper, int seed, params (string, Vector3, float, PlacePose, float, Color, bool)[] folk)
    {
        Vector3 On(float x, float z) => new(Half + x, high, Half + z);
        return new PeakStop
        {
            key = key, seat = seat, buildings = () => Keepers(keeper, high, seed), begins = (On(0f, 0f), On(0f, -6f)),
            ways = new[] { ("the landing", new[] { On(5.4f, 1f), On(0f, 0f), On(-2.4f, -5f) }, 0.9f) },
            eyes = new[] { On(0f, 1f), On(-7f, 4f), On(6f, -6f) },
            folk = folk.Select(f => (f.Item1, On(f.Item2.x, f.Item2.z), f.Item3, f.Item4, f.Item5, f.Item6, f.Item7)).ToArray(),
        };
    }

    public static readonly PeakStop[] All =
    {
        new()
        {
            key = HarbourKey, seat = PeakSeats.Harbour, buildings = () => WayUp.Buildings, quay = new Vector2(97f, 44f),
            ways = WayUp.Lanes.Select(l => (l.name, l.line, l.half)).Concat(new[]
            {
                ("the first steps", new Vector3[] { new(84f, 1.8f, 53f), new(84f, 1.8f, 55.6f), new(84f, 5.4f, 62.9f), new(84f, 5.4f, 64.6f) }, 1.1f),
                ("the second steps", new Vector3[] { new(89.6f, 5.4f, 64.8f), new(89.6f, 5.4f, 66.4f), new(89.6f, 9.7f, 74f), new(89.6f, 9.7f, 76f) }, 1f),
                ("to the basket", new Vector3[] { new(114f, 1.8f, 53.5f), new(118.4f, 1.8f, 53.6f) }, 0.9f),
            }).ToArray(),
            eyes = new Vector3[] { new(97f, 1.8f, 44f), new(114f, 1.8f, 55f), new(84f, 1.8f, 52f), new(76f, 5.4f, 65f), new(95f, 9.7f, 76f) },
            folk = new (string, Vector3, float, PlacePose, float, Color, bool)[]
            {
                ("Hask", new(114.6f, 1.8f, 50.6f), 90f, PlacePose.Stand, 1.76f, Felt, false), ("Bram", new(72f, 1.8f, 50.4f), 90f, PlacePose.Carry, 1.66f, Tawny, false), ("Marn", new(100.4f, 1.8f, 43.4f), 180f, PlacePose.Squat, 1.68f, Undyed, false),
                ("Wenna", new(70.4f, 5.4f, 65.2f), 200f, PlacePose.Work, 1.64f, Dun, false), ("Aldo", new(80.2f, 5.4f, 65.4f), 186f, PlacePose.Stand, 1.74f, Felt, true), ("Rikke", new(73.2f, 1.8f, 55.2f), 100f, PlacePose.Stand, 1.68f, Tawny, false),
                ("Torv", new(74.6f, 1.8f, 55f), 280f, PlacePose.Stand, 1.8f, Dun, false), ("Oddny", new(97.8f, 9.7f, 76.4f), 190f, PlacePose.Stand, 1.62f, Undyed, true), ("Sel", new(78.4f, 9.7f, 76.4f), 130f, PlacePose.Wave, 1.7f, Felt, false),
                ("Pip", new(88.6f, 1.8f, 46.2f), 30f, PlacePose.Play, 1.15f, Deep, false), ("Fen", new(90.2f, 1.8f, 47f), 250f, PlacePose.Play, 1.1f, Deep, false),
            },
        },
        Landing(LowKey, PeakSeats.LowLanding, PeakSeats.LowHigh, "the lower keeper's house", 611,
            ("the lower keeper", new(-5.6f, 0f, -5f), 150f, PlacePose.Work, 1.72f, Felt, false), ("Ulla", new(7.8f, 0f, 0.4f), 250f, PlacePose.Squat, 1.62f, Tawny, false), ("Old Beck", new(1f, 0f, 1.6f), 190f, PlacePose.Stand, 1.68f, Undyed, true), ("the brake hand, who calls up", new(-4f, 0f, -7.2f), 188f, PlacePose.Reach, 1.78f, Dun, false), ("who waits with the baskets", new(6.2f, 0f, -4.6f), 235f, PlacePose.Stand, 1.63f, Felt, false)),
        Landing(HighKey, PeakSeats.HighLanding, PeakSeats.HighHigh, "the upper keeper's house", 733,
            ("the upper keeper", new(-5.4f, 0f, -4.4f), 120f, PlacePose.Work, 1.7f, Felt, false), ("Joss", new(7.6f, 0f, 0.2f), 240f, PlacePose.Squat, 1.74f, Dun, false), ("a girl with a lamp", new(1.2f, 0f, 1.8f), 200f, PlacePose.Wave, 1.4f, Deep, false), ("the brake hand, who calls up", new(-1.4f, 0f, -7.4f), 180f, PlacePose.Reach, 1.72f, Tawny, false), ("who waits with the baskets", new(8.8f, 0f, -4.4f), 230f, PlacePose.Stand, 1.7f, Undyed, true)),
    };

    static readonly (string who, PlacePose pose, float tall, Color cloth, bool old)[] Met =
    {
        ("a carrier who rests", PlacePose.Stand, 1.66f, Tawny, false), ("who cuts ferns", PlacePose.Squat, 1.62f, Undyed, false), ("a carrier who comes down", PlacePose.Carry, 1.7f, Tawny, false), ("who mends the steps", PlacePose.Work, 1.74f, Felt, false),
        ("one who waves", PlacePose.Wave, 1.6f, Dun, false), ("an old climber", PlacePose.Stand, 1.68f, Undyed, true), ("who sweeps the steps", PlacePose.Work, 1.58f, Dun, false), ("a net keeper", PlacePose.Reach, 1.76f, Undyed, false),
    };

    static PeakStop Reach(int run)
    {
        var (seat, leg, from, to) = PeakStair.Runs[run];
        var spots = PeakStair.Legs[leg].Skip(from).Take(to - from + 1).Select(s => (at: s.at - new Vector3(seat.corner.x, 0f, seat.corner.y), s.along, s.half)).ToArray();
        int rest = Array.FindIndex(spots, spots.Length / 2, s => s.half > PeakStair.Half);
        var by = spots[rest < 0 ? spots.Length / 2 : rest];
        var met = Met[run % Met.Length];
        var stand = by.at + new Vector3(by.along.z, 0f, -by.along.x) * (by.half - 0.45f);
        return new PeakStop
        {
            key = StairKey + (run + 1), run = run, seat = seat, buildings = () => Array.Empty<SettlementBuilding>(), begins = (spots[1].at, spots[Mathf.Min(8, spots.Length - 1)].at),
            ways = new[] { ("the stair", spots.Where((_, i) => i % 3 == 0 || i == spots.Length - 1).Select(s => s.at).ToArray(), PeakStair.Half - 0.3f) },
            eyes = new[] { 0.1f, 0.5f, 0.9f }.Select(t => spots[(int)(t * (spots.Length - 1))].at).ToArray(),
            folk = new[] { (met.who, stand, Mathf.Atan2(-by.along.x, -by.along.z) * Mathf.Rad2Deg, met.pose, met.tall, met.cloth, met.old) },
        };
    }

    static readonly Lazy<PeakStop[]> reaches = new(() => Enumerable.Range(0, PeakStair.Runs.Length).Select(Reach).ToArray());

    public static PeakStop[] Reaches => reaches.Value;

    public const int Squares = 8;

    public static IEnumerable<string> Keys => All.Select(s => s.key).Concat(Enumerable.Range(1, Squares).Select(n => StairKey + n));

    public static IEnumerable<PeakStop> Everywhere => All.Concat(Reaches);

    public static PeakStop Of(string key) => Everywhere.FirstOrDefault(s => s.key == key);
}
