using System.Globalization;
using UnityEngine;

// A city's or a town's doors between friends, joined to the network and the clock (KeptDoors holds the rule): a hand's push goes to the host, the host's word to everybody, and what the host keeps is told again every few seconds for whoever comes late.
public static class CityDoorsTold
{
    public static readonly KeptDoors Kept = new();

    public static ISharedDoors Held
    {
        get => Kept.Held;
        set => Kept.Held = value;
    }

    public static void Asked(Vector2 city, int doorway, bool open, int under)
    {
        if (!Kept.KeepsWhatIsAsked(city, doorway, open, under)) return;
        Shared.Send.DoorSwung(city, doorway, open, under);
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "CITY DOOR {0} swung {1} by a crew member at the city by ({2:0}, {3:0}), kept by the host, whose doors there are not made ({4} kept)", doorway, open ? "open" : "shut", city.x, city.y, Kept.Count));
    }

    public static void TellKeptAgain()
    {
        if (Shared.Together && Shared.Keeper) Kept.TellAgain(GameClock.Now, k => Shared.Send.DoorSwung(k.city, k.doorway, k.open, k.under));
    }
}
