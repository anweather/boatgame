// The switches the village's gift stands behind (#1655): -trade, for it is coins, and -somebody-knows, for the crew hears of it where it lands; with the made village, whose board it lies on. The same for the whole crew.
public static class VillageGiftSwitch
{
    public const string Trade = "-trade";

    public static bool On => HomeVillageLaid.Made && CommandLine.Has(Trade) && SomebodyKnowsSaid;

    static bool SomebodyKnowsSaid => CommandLine.Has("-somebody-knows");
}
