// The sea as the game has it in play (the made islands with their homes, the near village handed in), one for every test that plays a voyage: a test by itself and a test after others play the same sea, and it is made once.
using System;

public static class SeaInPlay
{
    static readonly Lazy<IslandWorld> sea = new(() =>
    {
        var before = IslandWorld.Current;
        var made = new IslandWorld();
        IslandWorld.Use(made);
        NearIsleHanded.HandInLaid(made);
        MadeIslands.Use();
        IslandWorld.Use(before);
        return made;
    });

    public static IslandWorld Begins()
    {
        HomesLand.On = true;
        return IslandWorld.Use(sea.Value);
    }

    public static void Ends(IslandWorld before)
    {
        HomesLand.On = false;
        IslandWorld.Use(before);
    }
}
