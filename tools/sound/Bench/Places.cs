using System;
using System.Collections.Generic;
using UnityEngine;

// The ten places where the ears stand (brief 221), as the game would find them: what is there and where in metres (x to the right, z ahead), the weather and the hour it opens with, and nothing that sounds: what is heard is worked out by the game's rules in Hearing.
public sealed class Place
{
    public string id, title, stands, ground = "";
    public float hour, wind, waves, rain, gusts = 0.15f, through, strain, shoreAhead = -1f, breakers = 9f, indoors, colony = -1f, lightning, reach = 6f, deep = 100f, turn;
    public (Vector2 at, float size, bool hearth)[] fires = Array.Empty<(Vector2, float, bool)>();
    public List<PlantedPiece> plants = new();
    public string town;
    public Vector3 townEar;

    static PlantedPiece Plant(IslandPlant kind, float x, float z, float size = 1f) => new() { kind = kind, at = new Vector3(x, 0f, z), size = size };

    static List<PlantedPiece> Wood(IslandPlant kind, int count, float within, float clear, int seed)
    {
        var all = new List<PlantedPiece>();
        for (int i = 0; i < count; i++)
        {
            float far = Mathf.Lerp(clear, within, Mathf.Sqrt(Seeded.Unit(seed, i, 1))), way = Seeded.Unit(seed, i, 2) * Mathf.PI * 2f;
            all.Add(Plant(kind, Mathf.Sin(way) * far, Mathf.Cos(way) * far, 0.8f + 0.4f * Seeded.Unit(seed, i, 3)));
        }
        return all;
    }

    static List<PlantedPiece> Palms() => new() { Plant(IslandPlant.FanTree, -4f, -6f), Plant(IslandPlant.FanTree, 3f, -9f), Plant(IslandPlant.FanTree, 9f, -7f), Plant(IslandPlant.FanTree, -11f, -12f) };

    static List<PlantedPiece> HillWood()
    {
        var all = Wood(IslandPlant.HillTree, 26, 34f, 4f, 5);
        all.AddRange(Wood(IslandPlant.FanTree, 6, 20f, 5f, 6));
        return all;
    }

    static (Vector2, float, bool)[] HomeFires => new[] { (new Vector2(0.4f, 2.3f), 1f, true), (new Vector2(-16f, 9f), 0.6f, true), (new Vector2(19f, -8f), 0.6f, true) };

    public static readonly Place[] All =
    {
        new() { id = "oar", title = "At the steering oar, an hour out, a breeze", stands = "On the raft's stern, sailing at 3 m/s with 8 m/s of wind over the left shoulder", hour = 10f, wind = 8f, waves = 1.2f, through = 3f, strain = 0.35f, ground = "boards", reach = 2.5f },
        new() { id = "anchor", title = "The raft at anchor, a still night", stands = "On the raft's deck, nobody speaking, the land 300 m off", hour = 1f, wind = 1.5f, waves = 0.3f, shoreAhead = 300f, ground = "boards", reach = 2.5f, turn = 90f },
        new() { id = "beach", title = "The beach where one wakes, dawn", stands = "On the sand 14 m from where the waves break, palms behind", hour = 5.8f, wind = 3f, waves = 0.5f, shoreAhead = 14f, ground = "sand", reach = 30f, colony = 120f, deep = -1.5f, plants = Palms() },
        new() { id = "fire", title = "Home by the fire at dusk", stands = "Two steps from the fire, two more burning by other houses, the shore 45 m off", hour = 19.2f, wind = 2.5f, waves = 0.5f, shoreAhead = 45f, ground = "sand", reach = 25f, deep = -3f, fires = HomeFires, turn = 0f },
        new() { id = "wood", title = "Under palms and the hill's trees when a gust comes", stands = "In the middle of a wood of 26 trees and 6 palms, 7 m/s of gusty wind", hour = 14f, wind = 7f, waves = 0.8f, gusts = 0.95f, ground = "sand", reach = 30f, deep = -30f, plants = HillWood() },
        new() { id = "market", title = "A great town, the market at noon", stands = "Between the stalls of the town in the caps", hour = 12f, wind = 3f, waves = 0.4f, town = "cap-landing", townEar = new Vector3(297f, 10.4f, 187f), ground = "tuff", reach = 60f, deep = -5f },
        new() { id = "lane", title = "A great town, a lane at night", stands = "In a lane of the same town, an hour after midnight", hour = 1f, wind = 2f, waves = 0.3f, town = "cap-landing", townEar = new Vector3(300f, 11f, 236f), ground = "tuff", reach = 60f, deep = -10f },
        new() { id = "roof", title = "Inside a home, rain on the roof", stands = "On the floor by the hearth, the door shut", hour = 20.5f, wind = 6f, waves = 0.7f, rain = 0.8f, shoreAhead = 45f, indoors = 1f, ground = "boards", reach = 2f, deep = -3f, fires = new[] { (new Vector2(0f, 1.8f), 0.5f, true) } },
        new() { id = "gale", title = "The deck in a gale", stands = "At the mast, 17 m/s of wind, the mast at eight tenths of its strength", hour = 15f, wind = 17f, waves = 3f, rain = 0.4f, gusts = 0.8f, through = 5f, strain = 0.8f, ground = "boards", reach = 2.5f },
        new() { id = "storm", title = "The great storm from the deck", stands = "At the mast, 24 m/s of wind, heavy rain, lightning about", hour = 23f, wind = 24f, waves = 4.5f, rain = 1f, gusts = 0.95f, through = 6f, strain = 0.9f, lightning = 26f, ground = "boards", reach = 2.5f },
        new() { id = "below", title = "Below deck at night, people asleep", stands = "In a hammock, sailing slowly in a breeze", hour = 2f, wind = 6f, waves = 0.9f, through = 2f, strain = 0.3f, ground = "boards", reach = 3f },
        new() { id = "arch", title = "Under the arch of the Evening Door", stands = "Drifting under the arch, rock 40 m off on both sides", hour = 18.5f, wind = 4f, waves = 0.8f, shoreAhead = 40f, ground = "boards", reach = 2.5f, turn = 90f },
    };

    public static Place Of(string id) => Array.Find(All, p => p.id == id) ?? throw new ArgumentException($"no place {id}: {string.Join(", ", Array.ConvertAll(All, p => p.id))}");
}
