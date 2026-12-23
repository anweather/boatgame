using System.Collections.Generic;
using UnityEngine;

// What lies on an ordinary island's beaches (#202), by the island's own kind: two strewings (shell, pebble, sea glass, clinker, coral, bone and the rest, IslandPlantShapes' lists), the one big thing its storms leave, and the sand's tone, which the dune grass's circles are drawn in. All of it lies thick on the side the weather comes from and thin in the lee, so what lies on a beach says which side of the island a crew has landed on. The sand itself and the line of weed on it are the ground's (LandLook) and -beach's.
public static class PlantBeaches
{
    enum Lies { Shells, PinkShells, Grey, Dark, Glass, Clinker, Coral, Bone, SaltPlates, Crystal, Iron, Barnacles, Nuts, Caps, Ice, Culms }

    enum Big { Trunk, Branch, Rib, Reef, Floe, Culms, Plates, Rock }

    enum Tone { White, Pale, Gold, Grey, Dark, Black, Lilac, Red, None }

    static (Lies most, Lies some, Big big, Tone tone) On(string biome) => biome switch
    {
        "downs" => (Lies.Grey, Lies.Shells, Big.Trunk, Tone.Pale),
        "thorn" => (Lies.Shells, Lies.Nuts, Big.Branch, Tone.Gold),
        "birdmount" => (Lies.Dark, Lies.Shells, Big.Trunk, Tone.White),
        "pines" => (Lies.Grey, Lies.Nuts, Big.Trunk, Tone.Grey),
        "palms" => (Lies.PinkShells, Lies.Coral, Big.Branch, Tone.Pale),
        "jungle" => (Lies.Nuts, Lies.PinkShells, Big.Trunk, Tone.Gold),
        "mangrove" => (Lies.Shells, Lies.Nuts, Big.Branch, Tone.Grey),
        "organ" => (Lies.Dark, Lies.Grey, Big.Trunk, Tone.Dark),
        PlantFields.ConeBiome => (Lies.Clinker, Lies.Dark, Big.Rock, Tone.Black),
        "moor" => (Lies.Grey, Lies.Shells, Big.Trunk, Tone.Dark),
        PlantFields.SaltBiome => (Lies.SaltPlates, Lies.Shells, Big.Plates, Tone.White),
        "ice" => (Lies.Ice, Lies.Grey, Big.Floe, Tone.None),
        "glass" => (Lies.Glass, Lies.Dark, Big.Trunk, Tone.Black),
        "ashgarden" => (Lies.Clinker, Lies.Shells, Big.Branch, Tone.Dark),
        "rust" => (Lies.Iron, Lies.Dark, Big.Rock, Tone.Red),
        "whalefall" => (Lies.Bone, Lies.Shells, Big.Rib, Tone.White),
        PlantFields.GiantBiome => (Lies.Barnacles, Lies.Shells, Big.Trunk, Tone.Grey),
        "dryreef" => (Lies.Coral, Lies.PinkShells, Big.Reef, Tone.White),
        "fungus" => (Lies.Caps, Lies.Shells, Big.Branch, Tone.Lilac),
        "glowmoss" => (Lies.Shells, Lies.Grey, Big.Trunk, Tone.Pale),
        "bamboo" => (Lies.Culms, Lies.Grey, Big.Culms, Tone.Pale),
        "geode" => (Lies.Crystal, Lies.Grey, Big.Rock, Tone.Lilac),
        _ => (Lies.Shells, Lies.Grey, Big.Trunk, Tone.Pale),
    };

    static float Thick(PlantPlace at) => 0.22f + 0.78f * at.weather;

    static float Drift(PlantPlace at) => Mathf.Max(0.22f * PlantFields.Step(2f, 5f, at.ashore), Mathf.Max(PlantFields.Band(1f, 3f, 9f, 15f, at.ashore) * PlantFields.Step(0.32f, 0.5f, at.bed + 0.15f * at.weather), 0.85f * PlantFields.Step(0.38f, 0.52f, at.glade) * PlantFields.Step(0.38f, 0.5f, at.bed)));

    public static float Strewn(PlantPlace at) => at.Beach ? Thick(at) * Drift(at) : 0f;

    static PlantRule Lying(Lies what, float every, float share) => new PlantRule
    {
        kind = (int)what < 8 ? IslandPlant.Strewn : IslandPlant.StrewnMore, firstShape = (int)what % 8, every = every, share = share, size = new Vector2(0.75f, 1.35f), withSlope = 1f, fromAWay = 0f, sunk = 0f, lowest = 0.4f, where = Strewn,
    };

    public static IEnumerable<PlantRule> Of(string biome)
    {
        var (most, some, big, tone) = On(biome);
        yield return new PlantRule { kind = IslandPlant.StormLeft, firstShape = (int)big, every = big == Big.Floe ? 9f : 14f, share = 0.88f, room = 1.7f, size = new Vector2(0.7f, 1.35f), withSlope = 1f, fromAWay = 1.6f, sunk = 0.06f, steepest = 0.5f, lowest = 0.5f, where = at => at.Beach ? (0.12f + 0.88f * at.weather) * PlantFields.Band(1f, 4f, 26f, 60f, at.ashore) : 0f };
        if (tone != Tone.None)
            yield return new PlantRule { kind = IslandPlant.DuneGrass, firstShape = (int)tone, every = 3.6f, share = 0.85f, room = 0.5f, size = new Vector2(0.75f, 1.35f), combed = true, withSlope = 1f, fromAWay = 0.7f, sunk = 0f, steepest = 0.5f, lowest = 1f, group = 2, groupReach = 2.6f, where = at => at.Beach ? PlantFields.Step(6f, 12f, at.ashore) * (0.12f + 0.88f * PlantFields.Step(0.4f, 0.54f, at.glade + 0.08f * at.weather)) : 0f };
        yield return Lying(most, 2.3f, 0.9f);
        yield return Lying(some, 3.4f, 0.7f);
    }
}
