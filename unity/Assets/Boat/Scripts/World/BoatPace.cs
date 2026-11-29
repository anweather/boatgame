// The boats' fair-weather pace (the curator's ruling of 2026-11-26, from K17's numbers): each kind of boat a crew sails and how fast it makes its way in fair weather, the boats' own data in the world module, so the goals (an ask's minutes and pay) and the player (the chart's cord, a day's sail by the crew's slowest boat) read the same numbers without either reaching the other.
public enum AskBoat
{
    Raft,
    Canoe,
    Ship,
}

public static class BoatPace
{
    public const float Raft = 1.7f, Canoe = 2.6f, Ship = 4.8f;

    public static float MetresASecond(AskBoat boat) => boat == AskBoat.Raft ? Raft : boat == AskBoat.Canoe ? Canoe : Ship;

    public static AskBoat Slower(AskBoat a, AskBoat b) => MetresASecond(a) <= MetresASecond(b) ? a : b;
}
