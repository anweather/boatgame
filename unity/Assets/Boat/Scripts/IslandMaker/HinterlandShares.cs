using System.Collections.Generic;
using UnityEngine;

// What a city's hinterland is given to (C95): each city's own shares of the land with the reason, turned to what the island's biome can bear: no farmland where nothing is sown, no woods where no tree stands.
public enum HinterlandUse
{
    City,
    Gardens,
    Farmland,
    Pasture,
    Woods,
    Quarry,
    Mine,
    Pans,
    Wrack,
    CapFields,
    BirdCliffs,
    Wild,
}

public sealed class HinterlandShares
{
    public string kind, why;
    public bool settlements, ryeBeds;
    public readonly Dictionary<HinterlandUse, float> shares = new();

    public float Of(HinterlandUse use) => shares.TryGetValue(use, out var s) ? s : 0f;

    public HinterlandShares Own(bool ryeBeds, bool settlements)
    {
        this.ryeBeds = ryeBeds;
        this.settlements = settlements;
        return this;
    }

    public static readonly string[] TreeWords = { "oak", "pine", "palm", "mangrove", "bamboo", "ohia", "birch", "cedar", "fig", "willow", "tree", "thicket", "date" };

    public static readonly HinterlandShares[] Kinds =
    {
        Kind("chalk", "it farms sheep and apples, wheat, barley, flax and hay, and sells grain to the cities that grow none (chalk/goods.md, region.md)", (HinterlandUse.Farmland, 0.40f), (HinterlandUse.Pasture, 0.30f), (HinterlandUse.Woods, 0.12f), (HinterlandUse.Quarry, 0.02f)).Own(ryeBeds: false, settlements: true),
        Kind("bone", "its trade is the whale; its own ground gives kelp, beach rye and sea kale and its hills are bone, and it buys grain and timber where its island grows none (bone/goods.md, materials.md)", (HinterlandUse.Gardens, 0.12f), (HinterlandUse.Farmland, 0.22f), (HinterlandUse.Pasture, 0.15f), (HinterlandUse.Woods, 0.10f), (HinterlandUse.Wrack, 0.10f), (HinterlandUse.Quarry, 0.03f)).Own(ryeBeds: true, settlements: true),
        Kind("cone", "fire, stone and glass: obsidian, pumice and sulphur, short ohia wood, fern-slope gardens; grain is bought (cone/goods.md, materials.md)", (HinterlandUse.Gardens, 0.20f), (HinterlandUse.Pasture, 0.10f), (HinterlandUse.Woods, 0.20f), (HinterlandUse.Quarry, 0.05f), (HinterlandUse.Mine, 0.03f)),
        Kind("giant", "goats on the weed meadow, thicket poles, nothing cut into the back (giant/goods.md, plan.md)", (HinterlandUse.Gardens, 0.10f), (HinterlandUse.Pasture, 0.40f), (HinterlandUse.Woods, 0.08f)),
        Kind("hulks", "it floats beside its island and buys food from the ground, stone and fuel from its own island and villages (hulks/materials.md, goods.md)", (HinterlandUse.Farmland, 0.35f), (HinterlandUse.Pasture, 0.20f), (HinterlandUse.Woods, 0.15f), (HinterlandUse.Quarry, 0.03f)),
        Kind("cliff", "eggs, guano and nets from the bird cliffs, turf gardens the guano feeds, scrub; grain and timber bought (rookery/goods.md, region.md)", (HinterlandUse.BirdCliffs, 0.15f), (HinterlandUse.Gardens, 0.15f), (HinterlandUse.Pasture, 0.20f), (HinterlandUse.Quarry, 0.02f)),
        Kind("grid", "salt from the pans in the low ground, dates and goats; grain, fruit and meat come by sea (salt/goods.md, materials.md)", (HinterlandUse.Pans, 0.30f), (HinterlandUse.Gardens, 0.10f), (HinterlandUse.Pasture, 0.10f)),
        Kind("stilt", "mangrove poles, tannin bark, nipa thatch, honey and crab; nothing is farmed on the mud (stilt/goods.md, materials.md)", (HinterlandUse.Gardens, 0.15f), (HinterlandUse.Woods, 0.35f)),
        Kind("caps", "spore flour, dyes and lantern caps from the cap fields, truffle boar in the wood; the rest bought (cap/goods.md, region.md)", (HinterlandUse.CapFields, 0.30f), (HinterlandUse.Gardens, 0.10f), (HinterlandUse.Woods, 0.20f)),
    };

    static HinterlandShares Kind(string kind, string why, params (HinterlandUse use, float share)[] uses)
    {
        var s = new HinterlandShares { kind = kind, why = why };
        foreach (var (use, share) in uses) s.shares[use] = share;
        return s;
    }

    public static HinterlandShares SharesOf(string kind)
    {
        foreach (var k in Kinds)
            if (k.kind == kind) return k;
        return Kinds[0];
    }

    public static bool Farmed(Biome b) => b.fields.Length > 0;

    public static bool Wooded(Biome b)
    {
        if (b.canopy > 0f) return true;
        foreach (var g in b.growth)
            foreach (var w in TreeWords)
                if (g.Contains(w)) return true;
        return false;
    }

    public static HinterlandShares For(CityTheme theme, Biome biome)
    {
        var want = SharesOf(theme.id);
        var s = new HinterlandShares { kind = want.kind, why = want.why, settlements = want.settlements, ryeBeds = want.ryeBeds };
        foreach (var kv in want.shares) s.shares[kv.Key] = kv.Value;
        if (!Farmed(biome)) Move(s, HinterlandUse.Farmland, HinterlandUse.Gardens);
        if (!Wooded(biome)) Move(s, HinterlandUse.Woods, HinterlandUse.Pasture);
        if (theme.uncut)
        {
            Move(s, HinterlandUse.Quarry, HinterlandUse.Wild);
            Move(s, HinterlandUse.Mine, HinterlandUse.Wild);
        }
        s.shares.Remove(HinterlandUse.Wild);
        return s;
    }

    static void Move(HinterlandShares s, HinterlandUse from, HinterlandUse to)
    {
        float v = s.Of(from);
        if (v <= 0f) return;
        s.shares.Remove(from);
        s.shares[to] = s.Of(to) + v;
    }
}
