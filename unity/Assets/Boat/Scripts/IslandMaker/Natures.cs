using System.Collections.Generic;

// Each biome's life (D37): its plants in layers, each naming the plants it grows with; its stone and sand by where they lie and how they break; its animals by role, every hunter with the animals it eats and the sign that warns of it; and the creatures out of myth, kept here as the people tell of them, each marked met (the roc by its shadow, the raptor pack and the long-necked grazer on the one island of dinosaurs, the unicorn by its tracks, the sleeping giant under its city) or told of and never met (the user, 2026-12-22). Read by IslandNature.For to give an island its own share, which holds no creature of myth but the giant.
public static class Natures
{
    public const string Roc = "roc", Raptors = "raptor pack", LongNeck = "long-necked grazer", Unicorn = "unicorn", Giant = "the giant";

    static readonly Dictionary<string, Nature> byId = ById();

    public static Nature Of(string id) => byId.TryGetValue(id, out var n) ? n : byId["palms"];

    public static IEnumerable<Nature> All => byId.Values;

    static Dictionary<string, Nature> ById()
    {
        var all = new Dictionary<string, Nature>();
        foreach (var n in new[]
        {
            NaturesOfWarmSeas.Palms(),
            NaturesOfWarmSeas.Downs(),
            NaturesOfWarmSeas.Jungle(),
            NaturesOfWarmSeas.Thorn(),
            NaturesOfWarmSeas.Mangrove(),
            NaturesOfHighGround.Pines(),
            NaturesOfHighGround.Moor(),
            NaturesOfHighGround.Ice(),
            NaturesOfHighGround.Cone(),
            NaturesOfHighGround.Organ(),
            NaturesOfWarmSeas.Bamboo(),
            NaturesOfStrangeIslands.Fungus(),
            NaturesOfStrangeIslands.Salt(),
            NaturesOfStrangeIslands.Whalefall(),
            NaturesOfStrangeIslands.Glass(),
            NaturesOfStrangeIslands.Rust(),
            NaturesOfWarmSeas.Dryreef(),
            NaturesOfStrangeIslands.Geode(),
            NaturesOfStrangeIslands.Giant(),
            NaturesOfHighGround.Ashgarden(),
            NaturesOfStrangeIslands.Glowmoss(),
            NaturesOfHighGround.Birdmount(),
        }) all[n.biome] = n;
        return all;
    }
}
