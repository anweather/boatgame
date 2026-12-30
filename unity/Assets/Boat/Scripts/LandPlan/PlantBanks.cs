using System.Collections.Generic;
using UnityEngine;

// What holds on an ordinary island's steep banks (#202), where nothing can stand: ledges, with turf on them where it rains; roots hanging out of a broken edge; moss in the hollows; now and then a streak of water where the slope above gathers it; and on the ice, icicles. A living hide has no earth, no roots and no stone to break: its flank holds the scales and the hair of its back. Each lies on the bank's own slope and looks down it. Past Holds a face is bare rock and stays so.
public static class PlantBanks
{
    public const float From = 0.72f, Full = 0.95f, Holds = 2.3f;

    public static bool Is(IslandPlant kind) => kind is IslandPlant.BankLedge or IslandPlant.HangingRoots or IslandPlant.BankMoss or IslandPlant.WetStreak or IslandPlant.Icicles or IslandPlant.HideScale or IslandPlant.GiantHair;

    static bool Green(string biome) => biome is "downs" or "birdmount" or "pines" or "palms" or "jungle" or "mangrove" or "organ" or PlantFields.ConeBiome or "moor" or "bamboo" or "glowmoss" or "fungus";

    static float Bank(PlantPlace at) => (at.Green || at.Steep) && at.wet < 0.5f ? PlantFields.Step(From, Full, at.slope) * PlantFields.Step(2f, 7f, at.ashore) : 0f;

    static PlantRule Held(IslandPlant kind, int shapes, float every, float share, float room, Vector2 size, System.Func<PlantPlace, float> where, int firstShape = 0) => new PlantRule
    {
        kind = kind, shapes = shapes, firstShape = firstShape, every = every, share = share, room = room, size = size, withSlope = 1f, downhill = true, onBanks = true, steepest = Holds, fromAWay = 1.4f, sunk = 0f, where = at => Bank(at) * where(at),
    };

    public static IEnumerable<PlantRule> Of(string biome)
    {
        if (biome == "ice")
        {
            yield return Held(IslandPlant.Icicles, 2, 3.4f, 0.85f, 0.9f, new Vector2(0.7f, 1.5f), at => 0.25f + 0.75f * PlantFields.Step(0.42f, 0.56f, at.bed));
            yield break;
        }
        if (biome == PlantFields.GiantBiome)
        {
            yield return Held(IslandPlant.HideScale, 3, 5f, 0.8f, 1.1f, new Vector2(0.6f, 1.5f), at => 0.22f + 0.78f * PlantFields.Step(0.46f, 0.56f, at.glade));
            yield return Held(IslandPlant.GiantHair, 2, 2.6f, 0.85f, 0.35f, new Vector2(0.65f, 1.35f), at => PlantFields.Step(0.48f, 0.58f, at.wide));
            yield break;
        }
        if (Green(biome))
        {
            yield return Held(IslandPlant.WetStreak, 2, 17f, 0.6f, 1f, new Vector2(0.9f, 1.7f), at => PlantFields.Step(0.42f, 0.56f, at.glade));
            yield return Held(IslandPlant.BankLedge, 2, 6.2f, 0.7f, 0.9f, new Vector2(0.75f, 1.6f), at => 0.3f + 0.7f * PlantFields.Step(0.44f, 0.58f, at.bed));
            yield return Held(IslandPlant.HangingRoots, 1, 6.5f, 0.6f, 0.8f, new Vector2(0.75f, 1.4f), at => PlantFields.Step(0.6f, 0.44f, at.bed));
            yield return Held(IslandPlant.BankMoss, 2, 3.1f, 0.85f, 0f, new Vector2(0.8f, 1.7f), at => PlantFields.Step(0.4f, 0.54f, at.glade + 0.1f * at.hollow));
            yield break;
        }
        yield return Held(IslandPlant.BankLedge, 2, 6.4f, 0.7f, 0.9f, new Vector2(0.75f, 1.7f), at => 0.35f + 0.65f * PlantFields.Step(0.44f, 0.58f, at.bed), 2);
        if (biome is "rust" or "ashgarden" or "dryreef" or "whalefall") yield return Held(IslandPlant.HangingRoots, 1, 7f, 0.6f, 0.8f, new Vector2(0.75f, 1.4f), at => PlantFields.Step(0.56f, 0.44f, at.glade), 1);
    }
}
