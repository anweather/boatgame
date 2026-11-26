// The village games' tests' one helper: a round on a game post with its players tied in and held to the third knock, playing from the time it gives.
public static class VillageRounds
{
    public const double HeldAt = 10.0;

    public static GameRound Playing(params int[] players)
    {
        var round = new GameRound();
        foreach (int p in players) round.Strike(p);
        foreach (int p in players) round.Hold(p, HeldAt);
        for (int k = 0; k < GameRound.CountTo; k++) round.Step(HeldAt + k * GameRound.KnockEvery);
        return round;
    }

    public static GameRound PlayingLetGo(params int[] players)
    {
        var round = Playing(players);
        foreach (int p in players) round.Let(p);
        return round;
    }

    public static double Start => HeldAt + (GameRound.CountTo - 1) * GameRound.KnockEvery;
}
