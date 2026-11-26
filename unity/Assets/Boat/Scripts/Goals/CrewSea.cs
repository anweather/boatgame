using System.Collections.Generic;

// What a crew played by the core (PlayedCrew, K09) asks of the sea: the places it may call at, the way by sea between two of them in legs no longer than its boat can sail, and the first storm overhead on that way for a boat leaving at a time at a speed, from the weather's own plan (none on the home lane). The game, or a test, answers from the islands and the weather; the goals module knows no positions.
public readonly struct CrewStorm
{
    public readonly bool met;
    public readonly double after, lasts;

    public CrewStorm(double after, double lasts)
    {
        met = true;
        this.after = after;
        this.lasts = lasts;
    }
}

public interface ICrewSea : IAskWorld
{
    IReadOnlyList<int> Places { get; }
    float WayKm(int from, int to, float reachKm);
    CrewStorm Ahead(int from, int to, float reachKm, double leaves, float metresASecond);
}

public enum CrewPlays
{
    Everything,
    AsksOnly,
    TradeOnly,
}

public enum CrewTime
{
    Sailing,
    Ashore,
    Fishing,
    Waiting,
}

public enum CrewCosts
{
    ByWorldDay,
    ByPlayedMinutes,
    Lighter,
}

public sealed class CrewPace
{
    public float landMinutes = 2f, shipLandMinutes = 6f, callMinutes = 3f, loadMinutes = 1f;
    public float timberMinutes = 4f, resinMinutes = 2f, gatherMinutes = 2f, waterMinutes = 2f, soundMinutes = 4f;
    public float dayCatch = 21f, fishFromHour = 5f, fishToHour = 20f, startHour = 7f;
    public float signMinutes = 15f, waitMinutes = 5f, raftRideOutTimes = 3f, canoeRideOutTimes = 2f, shipRideOutTimes = 0.5f;
    public float hurryTimes = 4f, raftKg = 150f, canoeKg = 320f, shipKg = 6000f;
    public float leastBronzeAMinute = 0.5f, yardAsksTimes = 3f, startKitShare = 0.6f, leastMinutes = 5f, guessBronzeAMinute = 2f, kitShareOfHold = 0.5f;
    public int mostWaits = 12, mostAsks = 3, cargoMost = 20, storesDays = 4, players = 2, canoeHands, shipHands = 4;
    public int floatCoins = 60, floatAHand = 20, kitDearest = 4, dropAfterDays = 12, cityEveryDays = 6, lookAgainDays = 3, idleMostDays = 3, forgetDays = 6;
    public int lineEveryDays, holeEveryDays, sailEveryDays, mastEveryDays, wearHoursADay = Wear.HoursADay;
    public bool paidWhereDone, leaveUnsold = true, shipKitAtCity = true, pileAtHome = true, onTheWayToTheShip = true, oldestFirst = true;
    public CrewCosts costs = CrewCosts.Lighter;
    public float lighterTimes = 4f;

    public static readonly CrewPace Default = new();

    public float FishingMinutes(float dayMinutes) => (fishToHour - fishFromHour) / 24f * dayMinutes;

    public float FishEachMinutes(float dayMinutes) => FishingMinutes(dayMinutes) / dayCatch;
}
