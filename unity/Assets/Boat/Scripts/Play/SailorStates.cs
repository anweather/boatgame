// What a player is doing as the session sends it (NetSailor's look.w): ashore or aboard, swimming, hanging on, diving, flying or under a wing of sailcloth; only the middle three are in the water (B332: flying was counted as in the water).
public static class SailorStates
{
    public const int Ashore = 0, Swimming = 1, Hanging = 2, Diving = 3, Flying = 4, UnderAWing = 5;

    public static int Of(bool flying, bool diving, bool hanging, bool swimming) => flying ? Flying : diving ? Diving : hanging ? Hanging : swimming ? Swimming : Ashore;

    public static bool InWater(int state) => state >= Swimming && state <= Diving;

    public static bool OffEveryBoat(int state) => state != Ashore;
}
