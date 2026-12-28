// What a crew does and meets at each of the three cities, and for how long: the guess of docs/design/studies/three-cities-in-the-voyage.md, from the makers' briefs, shared by both players of the voyage (TheVoyage and PlayedVoyage). And how nights at sea are counted: a midnight that passes while a boat is under way.
public static class ThreeVisits
{
    public const double HollowAgain = 300.0;

    public static readonly (double seconds, string doing, string met)[] Hollow =
    {
        (180.0, "looking for who makes the smoke", "a sea cave that breathes warm air"),
        (240.0, "diving through and going on by torch", "a torch's flame that leans one way"),
        (300.0, "going through the dark", "a hall so wide that the torch shows no wall"),
        (300.0, "going through the dark", "the ledge, and a town's lamps twice, once in black water"),
        (360.0, "going down into the hollow", "everybody moving with one spot of sun"),
        (420.0, "walking the hollow", "a lamp with a lid, to talk with over the water"),
        (180.0, "going out by the water gate", "a green cove nobody sees from the sea"),
    };

    public static readonly (double seconds, string doing, string met)[] PeakUp =
    {
        (300.0, "climbing through the wood", "the wood drips: this is the cloud"),
        (360.0, "climbing in the grey", "somebody heard long before they are seen"),
        (360.0, "climbing in the grey", "out: gold, and a sea of cloud"),
        (300.0, "going up the bare ridge", "a town that hangs over nothing"),
        (420.0, "walking the peak", "water in split bamboo along every street"),
        (420.0, "walking the peak", "a small kite, given, that knows tomorrow's wind"),
    };

    public static readonly (double seconds, string doing, string met)[] PeakDown =
    {
        (240.0, "standing on the Lip", "the weather from above, lit from inside"),
        (180.0, "going down in the basket", "the grey again, and the harbour"),
    };

    public static readonly (double seconds, string doing, string met)[] Deep =
    {
        (300.0, "letting the bell down", "a hand on the bell's rim that is not a friend's"),
        (360.0, "sitting in a bell of air", "a town that hangs on the wall under the sea"),
        (300.0, "being carried through the town", "a market in two shafts of sun"),
        (360.0, "walking on nothing with them", "their skin when they see a flame for the first time"),
        (300.0, "being shown where the ships lie", "a ship upside down, and people in her windows"),
        (300.0, "heaving the bell up", "the lamp stays below"),
    };
}

public static class NightCount
{
    static double Days(double world, PaceSettings pace) => world / pace.DaySeconds + pace.startHour / 24.0;

    public static int Between(double from, double to, PaceSettings pace) => (int)(System.Math.Floor(Days(to, pace)) - System.Math.Floor(Days(from, pace)));
}
