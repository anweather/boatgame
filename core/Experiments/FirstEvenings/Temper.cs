// The three kinds of crew that play the first evenings (careful, greedy, wandering) as the numbers they choose by, the minutes everything ashore takes one player or two (PlayedCrew's CrewPace where it has the number; the start's from D16 and B22), and the rules an evening is played on, so a mend is one changed field.
public sealed class Temper
{
    public string name;
    public int mostAsks = 2, floatCoins = 20, novelty = 20;
    public float slack = 1.1f, farKm = 60f, leastRate = 0.5f;
    public bool heedsSigns = true, trades, works, climbs, banks;

    public static readonly Temper Careful = new() { name = "careful", mostAsks = 2, floatCoins = 40, novelty = 20, slack = 1.3f, farKm = 12f, banks = true };
    public static readonly Temper Greedy = new() { name = "greedy", mostAsks = 4, floatCoins = 10, novelty = 5, slack = 1f, leastRate = 0.8f, heedsSigns = false, trades = true };
    public static readonly Temper Wandering = new() { name = "wandering", mostAsks = 2, floatCoins = 20, novelty = 90, slack = 1.1f, leastRate = 0.3f, works = true, climbs = true };

    public static readonly Temper[] All = { Careful, Greedy, Wandering };

    public static Temper Named(string name) => System.Array.Find(All, t => t.name == name);
}

public static class Ashore
{
    static readonly CrewPace crew = CrewPace.Default;
    public const double Minute = 60.0;
    public const float RaftBuiltByOne = 14f, RaftBuiltByTwo = 8f, FirstCrossing = 6f, NewMast = 3f, HomeHill = 5f, Hilltop = 8f, RestTimes = 4f, CoastingShare = 0.5f;

    public static double Shared(double minutes, int players) => minutes / System.Math.Max(1, players) * Minute;

    public static double Land(AskBoat boat) => (boat == AskBoat.Ship ? crew.shipLandMinutes : crew.landMinutes) * Minute;

    public static double Call => crew.callMinutes * Minute;

    public static double Load => crew.loadMinutes * Minute;

    public static double Gather(string good, int count, int players) => Shared(count * (good == ShipPrice.Timber ? crew.timberMinutes : good == ShipPrice.Resin ? crew.resinMinutes : crew.gatherMinutes), players);

    public static double Fish(int count, int players) => Shared(count * crew.FishEachMinutes(GameDay.Minutes), players);

    public static double Water => crew.waterMinutes * Minute;

    public static double Sound(int casts) => casts * crew.soundMinutes * Minute;

    public static float Kg(AskBoat boat) => boat == AskBoat.Raft ? crew.raftKg : boat == AskBoat.Canoe ? crew.canoeKg : crew.shipKg;

    public static bool FishBite(float hour) => hour >= crew.fishFromHour && hour < crew.fishToHour;

    public static double UntilFishBite(float hour) => ((crew.fishFromHour - hour + 24f) % 24f) / 24.0 * GameDay.Seconds;
}

public sealed class EveningRules
{
    public string name = "as built";
    public AskPace pace = AskPace.Default;
    public ShipPrice price = ShipPrice.Default;
    public PaceSettings weather = PaceSettings.Default;

    public static readonly EveningRules AsBuilt = new();
}
