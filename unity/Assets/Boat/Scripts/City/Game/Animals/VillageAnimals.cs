// Whether the people of the home village and of the ordinary islands keep their animals (#99): asked for on the command line, off; every copy of the game in a crew is to be started alike, and with -people and -home-village-made, whose people and places they live among (the farms' with -island-homes).
public static class VillageAnimals
{
    public const string Asked = "-village-animals";

    public static bool On { get; set; } = CommandLine.Has(Asked);
}
