using UnityEngine;

// The nearest great city to home (K17, D34), for the weather's home lane (HomeLane, the world's face INearestCity, handed over by HomeLaneFilled): the islands laid out as play lays them (IslandLayout, round the home island, the wreck's cay, the forest island and the valley isle's place), the great cities granted as play grants them (WorldSites), and the one nearest the home island's middle (Nth: the nth nearest, for the passages to the first four, B365). Where the cities lie is known at once (WorldSites.CityCentres); their own islands, made land first, are laid for whoever asks next (LayTheRest), and the sky's first look does not wait for them (710).
public sealed class NearestCity : INearestCity
{
    public bool Nth(int worldSeed, Vector2 home, int nth, out Vector2 city)
    {
        var sites = WorldSites.Make(worldSeed, IslandLayout.All(worldSeed, IslandWorld.Current.HandMade(worldSeed)));
        var all = new System.Collections.Generic.List<Vector2>();
        foreach (var key in sites.cityKeys) all.Add(sites.CentreOf(key));
        all.Sort((a, b) => World.Distance(a, home).CompareTo(World.Distance(b, home)));
        city = nth >= 1 && nth <= all.Count ? all[nth - 1] : home;
        return nth >= 1 && nth <= all.Count;
    }

    public bool Find(int worldSeed, Vector2 home, out Vector2 city)
    {
        city = home;
        float best = float.MaxValue;
        foreach (var at in WorldSites.CityCentres(worldSeed, IslandLayout.All(worldSeed, IslandWorld.Current.HandMade(worldSeed))))
        {
            float d = World.Distance(at, home);
            if (d >= best) continue;
            best = d;
            city = at;
        }
        return best < float.MaxValue;
    }

    public void LayTheRest(int worldSeed) => WorldSites.Make(worldSeed, IslandLayout.All(worldSeed, IslandWorld.Current.HandMade(worldSeed)));
}
