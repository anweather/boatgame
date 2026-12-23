// The asks' pace (K17, the user's ruling of 2026-11-25): every time in the goals module is seconds of play (the world's clock), a board's day is the game's day (20 minutes of play), and an ask pays by the minutes it takes in the slowest boat that can do it, about a bronze a minute; work only the ship can do, past the canoe's reach, pays its rate times farRate. Deadlines are minutes of play: a ferry's is the crossing twice over in that boat and a little more, a race's twice the way there and back, from when it is taken (#1641), a feast's the fish's own keeping (Goods).
public sealed class AskPace
{
    public float dayMinutes = GameDay.Minutes, bronzeAMinute = 1f, farRate = 4f;
    public float raftMetresASecond = BoatPace.Raft, canoeMetresASecond = BoatPace.Canoe, shipMetresASecond = BoatPace.Ship;
    public float raftReachKm = 8f, canoeReachKm = 25f;
    public float ferryTimes = 2f, ferrySpareMinutes = 10f, raceTimes = 2f;
    public bool onDelivery = true;
    public int nearMost = 12, nearAsks = 3;
    public float nearKm = 8f, gatherMinutes = 2f, canoeStandingTimes = 2f;
    public int deliveredStanding = 1;

    public static readonly AskPace Default = new();

    public double DaySeconds => dayMinutes * 60.0;

    public AskBoat SlowestThatCan(float km) => km <= raftReachKm ? AskBoat.Raft : km <= canoeReachKm ? AskBoat.Canoe : AskBoat.Ship;

    public float ReachKm(AskBoat boat) => boat == AskBoat.Raft ? raftReachKm : boat == AskBoat.Canoe ? canoeReachKm : float.PositiveInfinity;

    public float MetresASecond(AskBoat boat) => boat == AskBoat.Raft ? raftMetresASecond : boat == AskBoat.Canoe ? canoeMetresASecond : shipMetresASecond;

    public double Seconds(float km) => km * 1000.0 / MetresASecond(SlowestThatCan(km));

    public double Minutes(float km) => Seconds(km) / 60.0;

    public float Rate(float km) => bronzeAMinute * (SlowestThatCan(km) == AskBoat.Ship ? farRate : 1f);

    public int Pays(float km) => (int)(Minutes(km) * Rate(km));
}
