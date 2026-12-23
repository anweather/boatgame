// Hands the ordinary islands' homes (IslandHomes) every island of a world, laid out round the islands made by hand as the made islands themselves are, and their sites as the game grants them (nobody lives by the Evening Door when it stands), which the island maker by itself cannot see; asked for once by whoever draws, tests or plays them.
public static class IslandHomesHanded
{
    public static void Fill()
    {
        if (IslandHomes.Islands != null) return;
        IslandHomes.Islands = seed => IslandLayout.All(seed, IslandWorld.Current.HandMade(seed));
        IslandHomes.Sites = (seed, placed) => WorldSites.Make(seed, placed, eveningDoor: IslandWorld.Current.Options.eveningDoor);
    }
}
