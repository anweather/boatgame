using UnityEngine;

// The ways over the ship's deck of whoever sails along (-somebody-comes), found as the village's people's are, round her masts, stairs, hatch and all that lies there (DeckWays), and handed to PassengerWays as the game loads: that file runs in the browser too, where no ship is, and has them walk straight. Prepare finds all of them once, on a worker.
public static class PassengerDecks
{
    static readonly DeckWays decks = new();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void Fill() => PassengerWays.Round = decks.Way;

    public static void Prepare()
    {
        Fill();
        foreach (var seat in PassengerSeats.OnTheShip)
        {
            foreach (float side in new[] { -1f, 1f }) PassengerWays.FromThePort(side, seat);
            PassengerWays.OverTheDeck(seat, PassengerSeats.RailOf(seat));
        }
        foreach (var rail in PassengerSeats.AtTheRail)
            foreach (float side in new[] { -1f, 1f }) PassengerWays.FromThePort(side, rail);
    }
}
