// Whether the cliff city's own face is broken rock (662): -city-rock beside -broken-cliffs and -cliffs-in-layers, off by default. The face the birds' mountain stands out of the sea with then is great plain faces of pale stone over deep hollows (LayerPage.PaleBeds, RockMasses.Faced; 670), with trees and bushes on it (FaceGrowth); every gallery, stair, square and house keeps the ground it stands on. Without the switch the face is the plain ground it was and nothing of this is asked.
using System;

public static class CityRockSwitch
{
    public const string Asked = "-city-rock";

    public static bool On => OnIn(CommandLine.Given);

    public static bool OnIn(string[] args) => args != null && Array.IndexOf(args, Asked) >= 0;
}
