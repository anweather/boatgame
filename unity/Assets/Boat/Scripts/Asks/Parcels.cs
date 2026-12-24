// The parcel between two villages (#1728, D25): asked for at one's board, put in the hand that closes on its token, and given by laying it on the other's mat, where it is paid at once out of the chest of the village that sent it. Laid back on the mat it came from it is given back, and its token hangs free. One village has one parcel on its way at a time. Lost in the sea, it is owned up to by closing on its token with no parcel by to give back: the ask is over, nothing is paid and nothing is held against anybody. It is wet once it has been in the sea, or has lain out in the rain with no roof over it (RainWets), and is paid all the same. Which two people it goes between is Drawn/ParcelKin's to say.
public static class Parcels
{
    public const string Good = CarryAsk.Carried;

    public const float ARain = 0.3f;

    public static bool RainWets(float rain, bool inAHand, bool underARoof) => rain > ARain && !inAHand && !underARoof;

    public static bool Is(Ask ask) => ask != null && ask.archetype == CarryAsk.Kind;
}
