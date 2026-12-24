using System.Collections.Generic;
using UnityEngine;

// What a worn gorge asks of a made island (#203, LandPlan/Gorge), answered as the game and the Editor load: the river, the falls and the bridge the island maker planned (GorgePlan), the ground as it lies without the river, the islands round it for the map in the cave, and the colours of its cliffs and turf. Only the biomes whose gorge somebody has looked at (LookedAt) are answered for.
public static class GorgesAnswered
{
    public static readonly string[] LookedAt = { "pines" };
    public static bool EveryBiome;

    static readonly Color Worn = new(0.46f, 0.37f, 0.22f);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
#if UNITY_EDITOR
    [UnityEditor.InitializeOnLoadMethod]
#endif
    public static void Fill() => GorgeHanded.AnsweredBy(For);

    public static GorgeGiven For(IslandPlan plan, int worldSeed)
    {
        if (HomesLand.Under(plan.made) is not { } ground || ground.shape.gorge is not { HasGorge: true } gorge) return null;
        var shape = ground.shape;
        if (!EveryBiome && System.Array.IndexOf(LookedAt, shape.recipe.biome.id) < 0) return null;
        var given = new GorgeGiven
        {
            seed = shape.recipe.seed, at = new List<Vector2>(), bed = new List<float>(), lip = gorge.falls, bridge = gorge.bridge, bridgeA = gorge.bridgeA, bridgeB = gorge.bridgeB, deckA = shape.Height(gorge.bridgeA), deckB = shape.Height(gorge.bridgeB),
            uncut = shape.WithoutRivers, cliff = shape.recipe.biome.Look(IslandGround.Cliff).colour, turf = Color.Lerp(shape.recipe.biome.Look(IslandGround.Mid).colour, Worn, 0.5f),
        };
        foreach (var r in gorge.river)
        {
            given.at.Add(r.at);
            given.bed.Add(r.bed);
        }
        foreach (var other in IslandLayout.All(worldSeed, IslandWorld.Current.HandMade(worldSeed)))
        {
            var toward = other.centre - plan.centre;
            if (toward.magnitude > 1f && toward.magnitude < GorgeThings.MapReaches) given.neighbours.Add((toward, other.recipe.radius));
        }
        return given;
    }
}
