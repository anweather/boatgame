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
    public const float RaftBuiltByOne = 14f, RaftBuiltByTwo = 8f, FirstCrossing = 6f, NewMast = 3f, HomeHill = 5f, Hilltop = 8f, RestTimes = 4f, CoastingShare = 1f / 1.2f;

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
    public bool marketCapsPay, stormsStopTheHurry, homeLane, canoeKitKept, shipOnly, oneSomewhereNew, withinReach;
    public float landShare = 1f, choreShare = 1f;
    public string[] notOffered = System.Array.Empty<string>();
    public int daysApart, reserveMilli = Economy.ReserveMilli;

    public bool BoardAsBuilt => notOffered.Length == 0 && daysApart == 0 && !oneSomewhereNew && !withinReach;

    static readonly AskPace LongerRace = new() { raceTimes = 2f };
    static readonly string[] NoRuleYet = { "raise", "hunt", "weather" };

    public static readonly EveningRules AsBuilt = new();

    public static readonly EveningRules[] Mends =
    {
        AsBuilt,
        new() { name = "a storm's signs stop the hurry", stormsStopTheHurry = true },
        new() { name = "a trade ship from the city calls at the village", homeLane = true },
        new() { name = "the village keeps the first canoe's timber and resin", canoeKitKept = true },
        new() { name = "both: the trade ship and the timber kept", homeLane = true, canoeKitKept = true },
        new() { name = "no ask the game cannot do", notOffered = NoRuleYet },
        new() { name = "nor an ask past the boat's reach", notOffered = NoRuleYet, withinReach = true },
        new() { name = "a race's time twice the fair pace's, not 1.15", pace = LongerRace },
        new() { name = "no ask hung again within three days", daysApart = 3 },
        new() { name = "the board mended: those four together", pace = LongerRace, notOffered = NoRuleYet, withinReach = true, daysApart = 3 },
        new() { name = "the hurry eases for land at half the distance", landShare = 0.5f },
        new() { name = "the first ask leads somewhere new in reach", oneSomewhereNew = true },
        new() { name = "one ask near by, not three", pace = new AskPace { nearAsks = 1 } },
        new() { name = "jobs on the asker's own shore pay half", choreShare = 0.5f },
        new() { name = "the three mends: the storm's stop, the trade ship and timber, the board", pace = LongerRace, stormsStopTheHurry = true, homeLane = true, canoeKitKept = true, notOffered = NoRuleYet, withinReach = true, daysApart = 3 },
    };
}
