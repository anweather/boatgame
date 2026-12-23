// Hands the ordinary islands' homes (IslandHomes) every island of a world, laid out round the islands made by hand as the made islands themselves are, which the island maker by itself cannot see; asked for once by whoever draws, tests or plays them.
public static class IslandHomesHanded
{
    public static void Fill() => IslandHomes.Islands ??= seed => IslandLayout.All(seed, IslandWorld.Current.HandMade(seed));
}
