using UnityEngine;

// Where each great city's look comes from in its biome (C31, D18, D37; out of the kit's CityLooks, C164): whether the stone, plant, ground, good or made thing a look is named for is in that biome's nature, and its colour there.
public static class CityLookSources
{
    public static Biome BiomeOf(string id) => System.Array.Find(Biomes.All, b => b.id == id);

    public static bool Has(string biome, LookSource source, string entry)
    {
        var n = Natures.All;
        foreach (var nature in n)
        {
            if (nature.biome != biome) continue;
            switch (source)
            {
                case LookSource.Stone: return nature.stones.Exists(s => s.name == entry);
                case LookSource.Plant: return nature.Plant(entry) != null && nature.Plant(entry).colour.a > 0f;
                case LookSource.Good: return nature.goods.ContainsKey(entry) && System.Array.IndexOf(BiomeOf(biome).goods, entry) >= 0;
                case LookSource.Made: return nature.made.ContainsKey(entry);
                default: return Ground(BiomeOf(biome), entry) != null;
            }
        }
        return false;
    }

    static GroundLook Ground(Biome b, string entry)
    {
        if (b == null) return null;
        foreach (var g in new[] { b.beach, b.low, b.mid, b.high, b.cliff, b.lake, b.road, b.hedge })
            if (g != null && g.name == entry) return g;
        foreach (var g in b.Crops)
            if (g.name == entry) return g;
        return null;
    }

    public static Color ColourOf(string biome, LookSource source, string entry)
    {
        var n = Natures.Of(biome);
        switch (source)
        {
            case LookSource.Stone: return n.stones.Find(s => s.name == entry).colour;
            case LookSource.Plant: return n.Plant(entry).colour;
            case LookSource.Good: return n.goods[entry];
            case LookSource.Made: return n.made[entry];
            default: return Ground(BiomeOf(biome), entry).colour;
        }
    }
}
