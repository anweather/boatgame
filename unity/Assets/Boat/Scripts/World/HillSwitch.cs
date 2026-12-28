// Whether the sleeping hills stand in the world, and which way (brief 407): -sleeping-hill, off; near after it puts the city's hill at its near place, beach begins the game on its beach, near-beach does both. Every copy of the game in a crew is to be started alike.
public static class HillSwitch
{
    public const string Asked = "-sleeping-hill", Near = "near", Beach = "beach", NearBeach = "near-beach";

    public static readonly bool On = CommandLine.Has(Asked), IsNear = CommandLine.After(Asked) is Near or NearBeach, OnTheBeach = CommandLine.After(Asked) is Beach or NearBeach;
}
