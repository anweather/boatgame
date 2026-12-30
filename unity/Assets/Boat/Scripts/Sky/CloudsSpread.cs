// Over how many frames the full clouds are worked out: one dot in four of their half-size picture a frame while frames are slow, one in nine once they come quicker than Quick, back to four when they take longer than Slow. The clouds are worked out no more often a second than they are for whoever plays at sixty frames, and the share of the card that went into doing it twice as often is saved. The dots between take their light from the last ones as before (Between: less a round than in the round of four, for what they take is spread wider). Under frames a tool holds to a fixed length it stays at four, so a picture taken so is the one it was.
public sealed class CloudsSpread
{
    public const int Few = 2, Many = 3;
    public const float Quick = 1f / 72f, Slow = 1f / 58f, Between = 0.05f;
    const float Settles = 0.5f, LongestCounted = 0.1f;

    static readonly int[] Order = { 0, 4, 8, 1, 5, 6, 2, 3, 7 };

    float took = Slow;

    public int Side { get; private set; } = Few;

    public int Next(float seconds, bool held)
    {
        if (held)
        {
            took = Slow;
            return Side = Few;
        }
        float counted = seconds < LongestCounted ? seconds : LongestCounted;
        took += (counted - took) * counted / Settles;
        if (Side == Few && took < Quick) Side = Many;
        else if (Side == Many && took > Slow) Side = Few;
        return Side;
    }

    public static (int x, int y) Turn(int frame)
    {
        int at = Order[(frame % Order.Length + Order.Length) % Order.Length];
        return (at % Many, at / Many);
    }
}
