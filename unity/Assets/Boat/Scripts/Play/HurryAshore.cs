// A passage hurried while a crew mate waits on a beach (#1662): a mate ashore who sits is counted as one who sits aboard, so the crew sailing for them may hurry; a mate ashore on their feet, in the water or knocked down holds the game at its common pace, and with nobody aboard there is no passage to hurry. While one waits the passage keeps the open sea's top until land is 1 km off, where without them it eases from much further out. Plain sums the hurry's own Step is given; off unless started with -hurry-ashore, and nothing in play reads it yet.
public static class HurryAshore
{
    public const string Asked = "-hurry-ashore";
    public static readonly bool On = CommandLine.Has(Asked);

    public static bool Waits(bool ashore, bool seated, bool inWater, bool down) => ashore && seated && !inWater && !down;

    public static (int aboard, int seated) Counted(int aboard, int seated, int waitingAshore) =>
        aboard <= 0 ? (aboard, seated) : (aboard + waitingAshore, seated + waitingAshore);

    public static float TopFor(bool on, int waitingAshore, float landNear, float boatNear, float speed) =>
        on && waitingAshore > 0 && boatNear >= Hurry.BoatSlows && landNear > Hurry.NearLeast ? Hurry.OpenSea : Hurry.TopFor(landNear, boatNear, speed);

    public static bool Step(Hurry hurry, bool on, int players, int aboard, int seated, int waitingAshore, Hurry.Why reason, float realSeconds, float top)
    {
        var (counted, sitting) = on ? Counted(aboard, seated, waitingAshore) : (aboard, seated);
        return hurry.Step(players, counted, sitting, reason, realSeconds, top);
    }
}
